namespace WorldGen;

public enum Biome : byte
{
    Ocean = 0, Lake = 1, Glacier = 2, Tundra = 3, BorealForest = 4, TemperateForest = 5, TemperateRainforest = 6,
    Grassland = 7, Steppe = 8, Mediterranean = 9, Desert = 10, SubtropicalForest = 11, Savanna = 12, Wetland = 13,
    Alpine = 14, Beach = 15
}

/// <summary>Bakes the HD colour map (albedo), the detail splat map, the biome map and the parchment map.</summary>
public static partial class Bake
{
    struct C3 { public float r, g, b; public C3(float r, float g, float b) { this.r = r; this.g = g; this.b = b; } }
    static C3 L(C3 a, C3 b, float t) => new(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t);
    static C3 Mul(C3 a, float k) => new(a.r * k, a.g * k, a.b * k);

    // palette (sRGB) — natural, slightly muted, like a painted satellite map
    static readonly C3 GrassLush = new(94, 112, 70), GrassTemp = new(118, 124, 88), GrassDry = new(152, 146, 106);
    static readonly C3 Steppe = new(170, 158, 118), Sand = new(212, 190, 148), DesertRock = new(168, 134, 102);
    static readonly C3 TundraC = new(124, 124, 106), ForestDec = new(52, 72, 48), ForestCon = new(38, 56, 48);
    static readonly C3 ForestMed = new(80, 88, 60), ForestSub = new(48, 72, 46), Rock = new(128, 124, 118), RockDark = new(92, 90, 88);
    static readonly C3 Snow = new(238, 242, 248), BeachC = new(216, 202, 164), Marsh = new(74, 90, 62), RiverC = new(64, 92, 100);
    static readonly C3 SeabedShallow = new(178, 170, 140), SeabedMid = new(112, 122, 110), SeabedDeep = new(48, 60, 70);

    public static void Run(World w, string outDir, int seed)
    {
        int W = Cfg.W, H = Cfg.H;
        var h = w.Height;
        var cl = w.Climate;
        var nz = new Noise(seed + 4242);
        string tex = Path.Combine(outDir, "Textures");
        string sa = Path.Combine(outDir, "StreamingAssets", "World");
        Directory.CreateDirectory(tex); Directory.CreateDirectory(sa);

        Log.Info("Baking: ambient occlusion");
        var land = h.Clone();
        for (int i = 0; i < land.D.Length; i++) if (land.D[i] < 0) land.D[i] = 0;
        var b3 = land.GaussBlur(2.5f);
        var b12 = land.GaussBlur(10f);
        var b40 = land.GaussBlur(36f);
        var riverNear = w.RiverCover.GaussBlur(2.5f);

        Log.Info("Baking: albedo, splat and biomes");
        var albedo = new byte[W * H * 3];
        var splat = new byte[(W / 2) * (H / 2) * 4];
        var biome = new byte[(W / 2) * (H / 2)];
        var forest8 = new Grid(W, H);
        var biome8 = new byte[W * H];
        Parallel.For(0, H, y =>
        {
            float lat = Cfg.Latitude(y + 0.5f);
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float z = h.D[i];
                float cx = (x + 0.5f) / cl.Km, cy = (y + 0.5f) / cl.Km;
                float tsea = cl.TSea.Bilinear(cx, cy), amp = cl.TAmp.Bilinear(cx, cy), P = cl.Precip.Bilinear(cx, cy);
                float zl = MathF.Max(z, 0f);
                float T = tsea - 0.0065f * zl;
                float Tsum = T + amp;
                float pet = MathF.Max(160f, 360f + 42f * T);
                float AI = P / pet;
                float dzx = (h.At(x + 1, y) - h.At(x - 1, y)) / 2000f;
                float dzy = (h.At(x, y + 1) - h.At(x, y - 1)) / 2000f;
                float slope = MathF.Sqrt(dzx * dzx + dzy * dzy);
                float sdf = w.Coast.Sdf.D[i];
                bool isLake = w.Coast.Lake[i] != 0;
                C3 col;
                float forest = 0, rock = 0, snow = 0;
                Biome bio;
                float macroVar = 0.06f * nz.Fbm(x / 140f, y / 140f, 3) + 0.035f * nz.Fbm(x / 18f + 3f, y / 18f, 3);

                if (z < 0 || isLake)
                {
                    float depth = isLake ? w.LakeDepth.D[i] : -z;
                    col = L(SeabedShallow, SeabedMid, M.Smooth(5f, 60f, depth));
                    col = L(col, SeabedDeep, M.Smooth(60f, 1500f, depth));
                    bio = isLake ? Biome.Lake : Biome.Ocean;
                }
                else
                {
                    // ---- aridity, jittered so biome edges wander naturally instead of tracing climate contours
                    float AIj = AI * (1f + 0.22f * nz.Fbm(x / 85f + 31f, y / 85f - 17f, 4) + 0.06f * nz.Fbm(x / 12f, y / 12f, 3));
                    float hot = M.Smooth(18f, 26f, T);

                    // ---- desert ground: gravel plains (reg), rocky plateaus (hamada) on higher/rougher ground,
                    //      sand seas (erg) in the basins (from the relief step), a few salt pans
                    float sand = w.Sand != null ? w.Sand.D[i] : 0f;
                    float rough = M.Clamp01(M.Smooth(0.03f, 0.14f, slope) + 0.6f * M.Smooth(250f, 900f, zl - b40.D[i] * 0.5f));
                    rough = M.Clamp01(rough + 0.25f * nz.Fbm(x / 60f - 4f, y / 60f + 7f, 3));
                    C3 reg = L(new C3(200, 178, 138), new C3(204, 176, 132), hot);
                    C3 hamada = L(new C3(160, 134, 104), new C3(158, 124, 94), hot);
                    C3 dune = L(new C3(226, 204, 158), new C3(230, 196, 146), hot);
                    C3 g = L(reg, hamada, rough * 0.85f);
                    g = L(g, dune, sand);
                    float salt = M.Smooth(0.003f, 0.0008f, slope) * M.Smooth(-20f, 60f, b40.D[i] - zl) * M.Smooth(0.35f, 0.6f, nz.Fbm(x / 22f, y / 22f, 3));
                    g = L(g, new C3(226, 222, 208), salt * 0.7f * (1f - M.Smooth(0.06f, 0.18f, AI)) * (1f - sand));
                    g = Mul(g, 0.965f + 0.07f * M.Clamp01(0.5f + nz.Fbm(x / 9f, y / 9f, 3)));

                    // ---- a long, soft ramp: desert → semi-desert scrub → steppe → dry grass → meadow → lush
                    g = L(g, new C3(182, 166, 126), M.Smooth(0.10f, 0.26f, AIj));     // semi-desert
                    g = L(g, Steppe, M.Smooth(0.20f, 0.40f, AIj));
                    g = L(g, GrassDry, M.Smooth(0.34f, 0.62f, AIj));
                    g = L(g, GrassTemp, M.Smooth(0.55f, 0.95f, AIj));
                    g = L(g, GrassLush, M.Smooth(0.95f, 1.6f, AIj));
                    // scattered shrubs darken semi-arid ground a little (fine grain, no blotches)
                    float shrub = M.Smooth(0.12f, 0.3f, AIj) * (1f - M.Smooth(0.55f, 0.9f, AIj));
                    g = Mul(g, 1f - 0.08f * shrub * M.Clamp01(0.5f + nz.Fbm(x / 3f + 5f, y / 3f, 2)));
                    float warm = M.Smooth(12f, 19f, T);
                    g = L(g, new C3(g.r * 1.05f + 5, g.g * 1.02f + 2, g.b * 0.92f), warm * 0.5f);
                    // Mediterranean coasts: an olive tint, smooth
                    float med = M.Smooth(13f, 17f, T) * M.Smooth(0.25f, 0.45f, AIj) * (1f - M.Smooth(0.8f, 1.15f, AIj)) * M.Smooth(160f, 30f, sdf);
                    g = L(g, new C3(122, 124, 86), med * 0.35f);
                    float tundra = 1f - M.Smooth(7.5f, 10.5f, Tsum);
                    g = L(g, TundraC, tundra);
                    // wetlands on flat, low, wet ground near rivers and coasts
                    float wet = M.Smooth(0.004f, 0.0012f, slope) * M.Smooth(90f, 15f, zl) * M.Smooth(0.85f, 1.3f, AI)
                                * M.Clamp01(riverNear.D[i] * 3f + M.Smooth(12f, 2f, sdf)) * M.Smooth(-0.1f, 0.25f, nz.Fbm(x / 12f, y / 12f, 3));
                    g = L(g, Marsh, wet * 0.8f);

                    // ---- forests: canopy can only be as dense as the climate allows, so dry country gets
                    //      open woodland that fades out gradually instead of dark patches next to sand
                    float cover = M.Smooth(0.42f, 1.05f, AIj) * M.Smooth(9.5f, 12.5f, Tsum);
                    float regional = nz.Fbm(x / 320f + 70f, y / 320f - 30f, 3);
                    float fN = 0.65f * nz.Fbm(x / 45f, y / 45f, 4) + 0.25f * nz.Fbm(x / 9f + 9f, y / 9f, 3) + 0.1f * nz.Perlin(x / 2f, y / 2f);
                    float steep = M.Smooth(0.45f, 0.95f, slope);
                    float hills = 0.14f * M.Smooth(0.015f, 0.1f, slope) - 0.1f * M.Smooth(0.004f, 0.0006f, slope);
                    float gallery = riverNear.D[i] * (1f - cover) * M.Smooth(0.25f, 0.5f, AI) * 1.2f;
                    float fc = cover;
                    forest = M.Smooth(0.4f, 0.66f, cover * 0.55f + 0.5f * regional + 0.42f * fN + hills - steep * 0.5f + gallery);
                    forest *= 0.3f + 0.7f * MathF.Max(cover, gallery);
                    if (cover < 0.02f && gallery < 0.05f) forest = 0;
                    forest *= 1f - wet * 0.6f;
                    float conifer = MathF.Max(1f - M.Smooth(2f, 8.5f, T), M.Smooth(900f, 1700f, zl) * 0.8f);
                    C3 fcCol = L(ForestDec, ForestCon, conifer);
                    float medi = warm * (1f - M.Smooth(0.9f, 1.4f, AI));
                    fcCol = L(fcCol, ForestMed, medi);
                    fcCol = L(fcCol, ForestSub, M.Smooth(17f, 20f, T) * M.Smooth(1.1f, 1.6f, AI));
                    fcCol = Mul(fcCol, 0.92f + 0.16f * M.Clamp01(0.5f + nz.Perlin(x / 2.3f, y / 2.3f)));
                    col = L(g, fcCol, forest);

                    // ---- bare rock on steep slopes, above the tree line and in deserts
                    float alpine = M.Smooth(8f, 3f, Tsum) * 0.6f;
                    float desertRock = (1f - M.Smooth(0.2f, 0.45f, AI)) * M.Smooth(0.15f, 0.4f, slope);
                    rock = MathF.Max(M.Smooth(0.42f, 0.85f, slope), MathF.Max(alpine, desertRock));
                    C3 rc = L(Rock, RockDark, M.Clamp01(0.5f + 0.8f * nz.Fbm(x / 7f, y / 7f, 3)));
                    rc = L(rc, new C3(150, 122, 96), (1f - M.Smooth(0.3f, 0.6f, AI)) * 0.7f);
                    col = L(col, rc, rock * (1f - forest * 0.7f));

                    // ---- snow and ice
                    float sn = 1f - M.Smooth(-0.5f, 3.2f, Tsum + 2.2f * nz.Fbm(x / 10f, y / 10f, 3));
                    sn *= 1f - 0.6f * M.Smooth(0.8f, 1.4f, slope);
                    snow = M.Clamp01(sn);
                    col = L(col, Snow, snow);

                    // ---- beaches
                    float beach = M.Smooth(1.8f, 0.4f, sdf) * M.Smooth(8f, 2f, zl) * M.Smooth(0.06f, 0.02f, slope);
                    col = L(col, BeachC, beach * 0.85f);

                    // ---- rivers (mid-zoom; close-up rivers are drawn as geometry)
                    col = L(col, RiverC, w.RiverCover.D[i] * 0.85f);

                    // ---- ambient occlusion: valleys darker, crests a touch brighter
                    float cav = (b3.D[i] - zl) / 220f + (b12.D[i] - zl) / 700f + (b40.D[i] - zl) / 2200f;
                    float ao = 1f - 0.22f * M.Clamp01(cav) + 0.07f * M.Clamp01(-cav);
                    col = Mul(col, ao);

                    bio = Classify(T, Tsum, AI, zl, slope, forest, wet, beach, snow);
                }
                col = Mul(col, 1f + macroVar);
                int o = i * 3;
                albedo[o] = (byte)Math.Clamp((int)col.r, 0, 255);
                albedo[o + 1] = (byte)Math.Clamp((int)col.g, 0, 255);
                albedo[o + 2] = (byte)Math.Clamp((int)col.b, 0, 255);
                forest8.D[i] = forest;
                biome8[i] = (byte)bio;
                if ((x & 1) == 0 && (y & 1) == 0)
                {
                    // splat (half res), rows SOUTH-first is handled by the PNG being top-down: Unity flips on import
                    int si = ((y >> 1) * (W >> 1) + (x >> 1));
                    splat[si * 4] = (byte)(forest * 255);
                    splat[si * 4 + 1] = (byte)(rock * 255);
                    splat[si * 4 + 2] = (byte)(snow * 255);
                    splat[si * 4 + 3] = (byte)((w.Sand != null ? w.Sand.D[i] : 0f) * 255);   // sand seas (dune detail in the shader)
                    biome[si] = (byte)bio;
                }
            }
        });
        // shoreline: water texels next to land take the land colour, so bilinear filtering never puts a blocky
        // sandy fringe on the land side; the shader draws the true (smooth) shore from the distance field
        {
            var isWater = new bool[W * H];
            for (int i = 0; i < W * H; i++) isWater[i] = h.D[i] < 0 || w.Coast.Lake[i] != 0;
            var filled = new bool[W * H];
            for (int i = 0; i < W * H; i++) filled[i] = !isWater[i];
            for (int pass = 0; pass < 4; pass++)
            {
                var next = (bool[])filled.Clone();
                Parallel.For(1, H - 1, y =>
                {
                    for (int x = 1; x < W - 1; x++)
                    {
                        int i = y * W + x;
                        if (filled[i]) continue;
                        int r = 0, g = 0, b = 0, n = 0;
                        foreach (int j in new[] { i - 1, i + 1, i - W, i + W, i - W - 1, i - W + 1, i + W - 1, i + W + 1 })
                            if (filled[j]) { r += albedo[j * 3]; g += albedo[j * 3 + 1]; b += albedo[j * 3 + 2]; n++; }
                        if (n == 0) continue;
                        albedo[i * 3] = (byte)(r / n); albedo[i * 3 + 1] = (byte)(g / n); albedo[i * 3 + 2] = (byte)(b / n);
                        next[i] = true;
                    }
                });
                filled = next;
            }
        }
        File.WriteAllBytes(Path.Combine(outDir, "albedo.rgb"), albedo);
        IO.WritePng(Path.Combine(tex, "splat.png"), splat, W / 2, H / 2, 4);
        // biome map for the simulation: 4096 x 2048, rows south-first
        var bs = new byte[biome.Length];
        int bw = W / 2, bh = H / 2;
        for (int y = 0; y < bh; y++) Array.Copy(biome, y * bw, bs, (bh - 1 - y) * bw, bw);
        File.WriteAllBytes(Path.Combine(sa, "biome.u8"), bs);

    }

    /// <summary>Sand-sea (erg) mask, shared with the relief step so dunes and sand colour line up.</summary>
    public static float Erg(Noise nz, float x, float y, float hot, float AI) =>
        M.Smooth(-0.05f, 0.25f, nz.Fbm(x / 260f + 50f, y / 260f - 9f, 3) + 0.35f * hot * (1f - M.Smooth(0.03f, 0.12f, AI)));

    static Biome Classify(float T, float Tsum, float AI, float z, float slope, float forest, float wet, float beach, float snow)
    {
        if (snow > 0.6f && Tsum < 1f) return Biome.Glacier;
        if (beach > 0.5f) return Biome.Beach;
        if (wet > 0.5f) return Biome.Wetland;
        if (Tsum < 10f) return Tsum < 6f && z > 600f ? Biome.Alpine : Biome.Tundra;
        if (forest > 0.5f)
        {
            if (T < 4f) return Biome.BorealForest;
            if (T > 17f) return AI > 1.1f ? Biome.SubtropicalForest : Biome.Mediterranean;
            if (AI > 1.8f) return Biome.TemperateRainforest;
            if (T > 13f && AI < 1.1f) return Biome.Mediterranean;
            return Biome.TemperateForest;
        }
        if (AI < 0.22f) return Biome.Desert;
        if (AI < 0.5f) return T > 17f ? Biome.Savanna : Biome.Steppe;
        if (T > 14f && AI < 0.9f) return Biome.Mediterranean;
        return Biome.Grassland;
    }
}
