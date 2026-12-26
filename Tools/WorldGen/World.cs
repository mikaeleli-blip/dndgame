using System.Globalization;
using System.Text;

namespace WorldGen;

public sealed class World
{
    public Grid Height;              // 8K metres: land terrain, ocean seabed (<0), lakes = flat lake surface
    public Grid LakeDepth;           // 8K metres of water in lakes (0 elsewhere)
    public float[] LakeLevel;        // per lake id
    public Coast Coast;
    public Climate Climate;
    public List<River> RiverList;
    public Grid RiverCover;
    public Grid Sand;                // 8K 0..1 sand-sea (erg) cover, shared by relief and colour
    public Grid Macro;
    public Layers Layers;

    public static World Build(SourceMap src, Coast coast, Grid macro, int seed, string outDir, Lands lands, Grid desertMask = null)
    {
        var w = new World { Coast = coast, Macro = macro, Layers = lands.Layers };
        int W = Cfg.W, H = Cfg.H;
        var nz = new Noise(seed + 900);

        // ---------------------------------------------------------------- 8K elevation: ground detail, sand seas, sea floor
        var h = Ground.Build(macro, coast, lands, seed, out w.Sand);

        // ---------------------------------------------------------------- climate (coarse) & rivers
        w.Climate = Climate.Build(h, coast.Land, 2048, 1024, seed, desertMask);
        var drain = RebuildDrainage(macro, coast);
        var (rivers, _) = Rivers.Extract(macro, drain.d, drain.outlet, w.Climate, coast);
        Rivers.ToWorld(rivers, coast);
        w.RiverList = rivers;
        Log.Info("Carving river valleys");
        w.RiverCover = Rivers.Carve(h, rivers, coast.Lake);

        // ---------------------------------------------------------------- lakes: flat surfaces at the spill level
        Log.Info("Filling lakes");
        w.LakeLevel = new float[coast.LakeCount + 1];
        var ringMin = new float[coast.LakeCount + 1];
        Array.Fill(ringMin, float.MaxValue);
        var lakeArea = new int[coast.LakeCount + 1];
        for (int y = 1; y < H - 1; y++)
            for (int x = 1; x < W - 1; x++)
            {
                int i = y * W + x;
                int id = coast.Lake[i];
                if (id == 0) continue;
                lakeArea[id]++;
                void Ring(int j) { if (coast.Lake[j] == 0) ringMin[id] = MathF.Min(ringMin[id], coast.Land[j] != 0 ? h.D[j] : 0f); }
                Ring(i - 1); Ring(i + 1); Ring(i - W); Ring(i + W);
            }
        var lakeMask = new bool[W * H];
        for (int i = 0; i < W * H; i++) lakeMask[i] = coast.Lake[i] == 0;
        var distIn = Edt.DistanceTo(lakeMask, W, H);   // km to shore for lake pixels
        w.LakeDepth = new Grid(W, H);
        for (int id = 1; id <= coast.LakeCount; id++) w.LakeLevel[id] = ringMin[id] == float.MaxValue ? 1f : MathF.Max(0.5f, ringMin[id] - 0.5f);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                int id = coast.Lake[i];
                if (id == 0) continue;
                float maxDepth = 25f + 110f * MathF.Log10(1f + lakeArea[id] / 300f);
                float dep = MathF.Min(maxDepth, 2f + 9f * distIn.D[i]) * (0.8f + 0.4f * M.Clamp01(0.5f + 0.5f * nz.Fbm(x / 30f, y / 30f, 3)));
                h.D[i] = w.LakeLevel[id];
                w.LakeDepth.D[i] = dep;
            }
        });
        w.Height = h;
        var (mn, mx) = h.MinMax();
        Log.Info($"Final 8K height range {mn:F0} .. {mx:F0} m");
        return w;
    }

    static readonly Noise warpNoise = new Noise(31337);

    /// <summary>
    /// Smooth domain warp applied when the 2 km macro relief is resampled to 8K. It bends the straight
    /// grid-aligned valleys of the erosion model into natural curves (rivers are warped identically).
    /// </summary>
    public static (float wx, float wy) Warp(float x, float y)
    {
        float wx = 7f * warpNoise.Fbm(x / 60f, y / 60f, 3) + 3.4f * warpNoise.Fbm(x / 13f + 3.3f, y / 13f, 2) + 1.1f * warpNoise.Perlin(x / 4.5f + 1.7f, y / 4.5f);
        float wy = 7f * warpNoise.Fbm(x / 60f - 41.7f, y / 60f + 12.9f, 3) + 3.4f * warpNoise.Fbm(x / 13f - 8.1f, y / 13f + 5.5f, 2) + 1.1f * warpNoise.Perlin(x / 4.5f - 9.2f, y / 4.5f + 4.4f);
        return (wx, wy);
    }

    /// <summary>The macro drainage (same tree the stream-power used) for river tracing.</summary>
    static (Drainage d, bool[] outlet) RebuildDrainage(Grid macro, Coast coast)
    {
        int w = macro.W, hh = macro.H, fac = Cfg.W / w;
        var outlet = new bool[w * hh];
        for (int y = 0; y < hh; y++)
            for (int x = 0; x < w; x++)
            {
                int s = 0;
                for (int j = 0; j < fac; j++) for (int i = 0; i < fac; i++) s += coast.Land[(y * fac + j) * Cfg.W + x * fac + i];
                outlet[y * w + x] = s * 2 < fac * fac;
            }
        for (int x = 0; x < w; x++) { outlet[x] = true; outlet[(hh - 1) * w + x] = true; }
        for (int y = 0; y < hh; y++) { outlet[y * w] = true; outlet[y * w + w - 1] = true; }
        return (Drainage.Build(macro.D, outlet, w, hh), outlet);
    }

    // ==================================================================== cache: the finished world, for the baking stages

    public void Save(string dir)
    {
        Directory.CreateDirectory(dir);
        void G(string n, Grid g) => IO.WriteFloats(Path.Combine(dir, n + ".f32"), g);
        G("height", Height); G("lakedepth", LakeDepth); G("rivercover", RiverCover); G("sand", Sand); G("macro", Macro); G("sdf", Coast.Sdf);
        File.WriteAllBytes(Path.Combine(dir, "land.u8"), Coast.Land); File.WriteAllBytes(Path.Combine(dir, "lake.u8"), Coast.Lake);
        foreach (var (n, g) in Climate.All()) G("clim_" + n, g);
        using var bw = new BinaryWriter(File.Create(Path.Combine(dir, "rivers.bin")));
        bw.Write(LakeLevel.Length); foreach (var v in LakeLevel) bw.Write(v);
        bw.Write(RiverList.Count);
        foreach (var r in RiverList) { bw.Write(r.X.Count); for (int i = 0; i < r.X.Count; i++) { bw.Write(r.X[i]); bw.Write(r.Y[i]); bw.Write(r.Q[i]); } }
    }

    public static World Load(string dir, Layers layers)
    {
        int W = Cfg.W, H = Cfg.H;
        Grid G(string n, int w, int h) => IO.ReadFloats(Path.Combine(dir, n + ".f32"), w, h);
        var world = new World
        {
            Layers = layers, Height = G("height", W, H), LakeDepth = G("lakedepth", W, H), RiverCover = G("rivercover", W, H), Sand = G("sand", W, H), Macro = G("macro", 4096, 2048),
            Coast = new Coast { Sdf = G("sdf", W, H), Land = File.ReadAllBytes(Path.Combine(dir, "land.u8")), Lake = File.ReadAllBytes(Path.Combine(dir, "lake.u8")) },
            Climate = new Climate { W = 2048, H = 1024, Km = 4 }, RiverList = new List<River>(),
        };
        world.Climate.Fill(n => G("clim_" + n, 2048, 1024));
        using var br = new BinaryReader(File.OpenRead(Path.Combine(dir, "rivers.bin")));
        world.LakeLevel = new float[br.ReadInt32()]; for (int i = 0; i < world.LakeLevel.Length; i++) world.LakeLevel[i] = br.ReadSingle();
        world.Coast.LakeCount = world.LakeLevel.Length - 1;
        int n = br.ReadInt32();
        for (int k = 0; k < n; k++) { var r = new River(); int m = br.ReadInt32(); for (int i = 0; i < m; i++) { r.X.Add(br.ReadSingle()); r.Y.Add(br.ReadSingle()); r.Q.Add(br.ReadSingle()); } world.RiverList.Add(r); }
        Log.Info("World loaded from " + dir);
        return world;
    }

    // ==================================================================== export

    public void Export(string outDir, int seed)
    {
        int W = Cfg.W, H = Cfg.H;
        string sa = Path.Combine(outDir, "StreamingAssets", "World");
        string tex = Path.Combine(outDir, "Textures");
        Directory.CreateDirectory(sa); Directory.CreateDirectory(tex);

        // height: uint16, rows SOUTH-first (Unity texture order), split in 4 bands of 1024 rows
        Log.Info("Writing heightmap");
        var bytes = new byte[W * H * 2];
        float scale = 65535f / (Cfg.MaxH - Cfg.MinH);
        Parallel.For(0, H, y =>
        {
            int dstRow = H - 1 - y;
            for (int x = 0; x < W; x++)
            {
                int v = (int)MathF.Round((Height.D[y * W + x] - Cfg.MinH) * scale);
                v = Math.Clamp(v, 0, 65535);
                int o = (dstRow * W + x) * 2;
                bytes[o] = (byte)v; bytes[o + 1] = (byte)(v >> 8);
            }
        });
        int bandBytes = W * 1024 * 2;
        for (int b = 0; b < H / 1024; b++)
            File.WriteAllBytes(Path.Combine(sa, $"height_{b}.r16"), bytes[(b * bandBytes)..((b + 1) * bandBytes)]);

        // lake depth (8-bit, 2 m steps) as PNG, top-down
        var ld = new byte[W * H];
        for (int i = 0; i < W * H; i++) ld[i] = (byte)Math.Clamp((int)MathF.Ceiling(LakeDepth.D[i] / 2f), 0, 255);
        IO.WritePng(Path.Combine(tex, "lakedepth.png"), ld, W, H, 1);

        // shoreline distance fields (smooth coasts at any zoom): R = coast (+land), G = lakes (+inside), 0.1 km steps around 128
        {
            var lakeIn = new bool[W * H];
            for (int i = 0; i < W * H; i++) lakeIn[i] = Coast.Lake[i] != 0;
            var lsdf = Edt.Signed(lakeIn, W, H);
            var wpx = new byte[W * H * 3];
            Parallel.For(0, H, y =>
            {
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    wpx[i * 3] = (byte)Math.Clamp((int)MathF.Round(128f + Coast.Sdf.D[i] * 10f), 0, 255);
                    wpx[i * 3 + 1] = (byte)Math.Clamp((int)MathF.Round(128f + lsdf.D[i] * 10f), 0, 255);
                }
            });
            IO.WritePng(Path.Combine(tex, "water.png"), wpx, W, H, 3);
        }

        Rivers.WriteJson(Path.Combine(sa, "rivers.json"), RiverList);

        // climate for the simulation (1024 x 512, 8 km cells), float32 rows SOUTH-first
        void WriteClim(string name, Grid g)
        {
            var c = g.Resample(1024, 512);
            var fl = new float[c.D.Length];
            for (int y = 0; y < 512; y++) Array.Copy(c.D, y * 1024, fl, (511 - y) * 1024, 1024);
            var bb = new byte[fl.Length * 4];
            Buffer.BlockCopy(fl, 0, bb, 0, bb.Length);
            File.WriteAllBytes(Path.Combine(sa, name), bb);
        }
        WriteClim("climate_tsea.f32", Climate.TSea);
        WriteClim("climate_tamp.f32", Climate.TAmp);
        WriteClim("climate_precip.f32", Climate.Precip);
        WriteClim("climate_ocean.f32", Climate.Ocean);
        WriteClim("climate_monsoon.f32", Climate.Monsoon);
        WriteClim("climate_pcos.f32", Climate.PCos);
        WriteClim("climate_psin.f32", Climate.PSin);

        var ci = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append("{\n");
        sb.Append($"  \"widthKm\": {W}, \"heightKm\": {H},\n");
        sb.Append($"  \"heightmap\": {{ \"width\": {W}, \"height\": {H}, \"bands\": {H / 1024}, \"minMetres\": {Cfg.MinH.ToString(ci)}, \"maxMetres\": {Cfg.MaxH.ToString(ci)}, \"rowOrder\": \"south-first\" }},\n");
        sb.Append($"  \"latitudeNorth\": {Cfg.LatNorth.ToString(ci)}, \"latitudeSouth\": {Cfg.LatSouth.ToString(ci)},\n");
        sb.Append($"  \"seaLevel\": 0, \"seed\": {seed},\n");
        sb.Append($"  \"climateGrid\": {{ \"width\": 1024, \"height\": 512, \"rowOrder\": \"south-first\" }},\n");
        sb.Append("  \"lakes\": [");
        for (int i = 1; i < LakeLevel.Length; i++) { if (i > 1) sb.Append(','); sb.Append(LakeLevel[i].ToString("F1", ci)); }
        sb.Append("]\n}\n");
        File.WriteAllText(Path.Combine(sa, "world.json"), sb.ToString());
    }
}
