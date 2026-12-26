namespace WorldGen;

public static class Cfg
{
    public const int W = 8192, H = 4096;       // world size in km; 1 heightmap pixel = 1 km
    public const float LatNorth = 67f;         // latitude of the top (north) edge
    public const float LatSouth = 30f;         // latitude of the bottom (south) edge
    public const float MinH = -6000f, MaxH = 7000f; // uint16 height encoding range (metres)
    public static float Latitude(float y) => LatNorth + (LatSouth - LatNorth) * (y / H);
}

/// <summary>High-resolution (8192 x 4096) coastline and lakes: the drawn shape, with the detail a real coast has.</summary>
public sealed class Coast
{
    public Grid Sdf;       // km to coastline: + on land (lakes count as land), - at sea
    public byte[] Land;    // 1 = land or lake, 0 = ocean
    public byte[] Lake;    // lake id (0 = none)
    public int LakeCount;

    /// <summary>0 = soft sandy shore, 1 = rocky and broken.</summary>
    public static float Rocky(Layers l, Noise nz, float x, float y)
    {
        if (l == null) return 0.5f;
        float n = nz.Fbm(x / 330f + 5f, y / 330f - 8f, 3);
        float r = l.At(Region.Snow, x, y) * 1.0f + l.At(Region.TundraIsles, x, y) * 0.85f + l.At(Region.Ash, x, y) * 0.8f + l.At(Region.CraterIsle, x, y) * 0.6f
                + l.At(Region.Temperate, x, y) * 0.42f + l.At(Region.Steppe, x, y) * 0.3f + l.At(Region.Desert, x, y) * 0.12f + l.At(Region.DarkLand, x, y) * 0.95f;
        return M.Clamp01(r + 0.9f * n);
    }

    public static Coast Build(SourceMap s, int seed, Layers layers = null)
    {
        int W = Cfg.W, H = Cfg.H;
        float f = (float)s.W / W;                 // source px per km
        float kmPerSrc = (float)W / s.W;
        var nz = new Noise(seed + 101);

        int n = s.W * s.H;
        var landOrLake = new bool[n];
        var lakeIn = new bool[n];
        for (int i = 0; i < n; i++) { landOrLake[i] = s.Land[i] || s.LakeId[i] > 0; lakeIn[i] = s.LakeId[i] > 0; }
        var sdfSrc = Edt.Signed(landOrLake, s.W, s.H);
        var lakeSdfSrc = Edt.Signed(lakeIn, s.W, s.H);
        var room = Room(sdfSrc, kmPerSrc);

        // lake ids spread a few pixels outward so every high-res lake pixel finds its id
        var idSpread = (int[])s.LakeId.Clone();
        for (int pass = 0; pass < 8; pass++)
        {
            var next = (int[])idSpread.Clone();
            for (int y = 1; y < s.H - 1; y++)
                for (int x = 1; x < s.W - 1; x++)
                {
                    int i = y * s.W + x;
                    if (next[i] != 0) continue;
                    int v = idSpread[i - 1];
                    if (v == 0) v = idSpread[i + 1]; if (v == 0) v = idSpread[i - s.W]; if (v == 0) v = idSpread[i + s.W];
                    next[i] = v;
                }
            idSpread = next;
        }

        var c = new Coast { Sdf = new Grid(W, H), Land = new byte[W * H], Lake = new byte[W * H], LakeCount = s.LakeCount };
        var raw = c.Sdf;
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float wx = 2.2f * nz.Fbm(x / 45f, y / 45f, 3);
                float wy = 2.2f * nz.Fbm(x / 45f + 77.7f, y / 45f - 31.3f, 3);
                float sx = (x + 0.5f + wx) * f, sy = (y + 0.5f + wy) * f;
                float d = sdfSrc.Bilinear(sx, sy) * kmPerSrc, d0 = d;
                float ad = MathF.Abs(d);
                float fine = 0, coarse = 0;
                if (ad < 45f)
                {
                    float rk = Rocky(layers, nz, x, y);
                    // narrow straits, thin capes and the crater's ring keep their drawn form
                    float free = M.Smooth(5f, 17f, room.Bilinear((x + 0.5f) / 4f, (y + 0.5f) / 4f));
                    fine = 0.55f * nz.Fbm(x / 2.9f + 5.1f, y / 2.9f, 3) * (0.5f + 0.7f * rk);
                    coarse = 1.1f * (0.7f + 1.3f * rk) * nz.Fbm(x / 11f, y / 11f, 4) * (0.4f + 0.6f * free);
                    float bays = (3.5f + 7.5f * rk) * nz.Fbm(x / 52f + 9f, y / 52f - 14f, 3) * free;
                    d += (fine + coarse) * (1f - M.Smooth(7f, 16f, ad)) + bays * (1f - M.Smooth(12f, 30f, ad));

                    // fjords and drowned valleys: thin winding inlets into the rocky coasts
                    float fj = layers == null ? 0 : M.Clamp01(1.15f * layers.At(Region.Snow, x, y) + 0.6f * layers.At(Region.TundraIsles, x, y) + 0.45f * layers.At(Region.DarkLand, x, y) + 1.4f * (rk - 0.62f) * layers.At(Region.Temperate, x, y));
                    if (fj > 0.02f && d0 > -8f && d0 < 34f)
                    {
                        float qx = x + 5f * nz.Fbm(x / 17f, y / 17f + 40f, 2), qy = y + 5f * nz.Fbm(x / 17f - 30f, y / 17f, 2);
                        float a = MathF.Abs(nz.Perlin(qx / 33f + 71f, qy / 33f - 19f)) * 33f;       // about km from the line where the noise is zero
                        float reach = 9f + 24f * M.Clamp01(0.5f + 0.9f * nz.Fbm(x / 70f - 60f, y / 70f, 2));
                        float half = 3.6f * (1f - M.Smooth(0f, reach, d0));                          // narrower inland, then gone
                        d = MathF.Min(d, M.Lerp(d, (a - half) * 0.8f, fj * free > 0.35f ? 1f : 0f));
                    }
                    if (d0 < -1.5f && d0 > -26f && free > 0.3f)
                    {
                        // skerries: crumbs of rock off the rocky coasts
                        float swarm = M.Smooth(0.52f, 0.85f, rk + 0.35f * nz.Fbm(x / 60f + 33f, y / 60f, 2));
                        float sk = (nz.Perlin(x / 5.2f - 3f, y / 5.2f + 90f) + 0.45f * nz.Perlin(x / 2.3f, y / 2.3f - 50f) - 0.62f - 0.026f * -d0) * 5f;
                        if (swarm > 0.2f) d = MathF.Max(d, sk + (swarm - 1f) * 2f);
                        // bars and spits: thin strips of sand lying along the soft coasts, with gaps
                        float soft = M.Smooth(0.36f, 0.16f, rk) * free;
                        float line = 6.5f + 2.5f * nz.Fbm(x / 90f + 8f, y / 90f + 61f, 2);
                        float gaps = nz.Fbm(x / 48f - 17f, y / 48f + 23f, 2) + 0.22f * nz.Perlin(x / 9f, y / 9f + 7f);
                        float bar = 1.15f * M.Smooth(0.10f, 0.26f, gaps) - MathF.Abs(-d0 - line * (1f - 0.8f * M.Smooth(0.42f, 0.30f, gaps + 0.1f)));
                        if (soft > 0.5f && gaps > 0.12f) d = MathF.Max(d, bar);
                    }
                }
                raw.D[i] = d;
                c.Land[i] = (byte)(d > 0 ? 1 : 0);
                if (d > 0)
                {
                    float l0 = lakeSdfSrc.Bilinear(sx, sy) * kmPerSrc;
                    if (l0 > -12f)
                    {
                        int si = Math.Clamp((int)sy, 0, s.H - 1) * s.W + Math.Clamp((int)sx, 0, s.W - 1);
                        int id = idSpread[si];
                        bool big = id > 0 && s.LakeArea[id] > 3000;
                        float ld = l0 + (big ? (1.3f * coarse + fine + 5f * nz.Fbm(x / 40f - 9f, y / 40f + 14f, 3)) * (1f - M.Smooth(8f, 20f, MathF.Abs(l0))) : 0.5f * (coarse + fine));
                        if (ld > 0 && id > 0) c.Lake[i] = (byte)id;
                    }
                }
            }
        });
        CleanUp(c);
        Redistance(c);
        int lakePx = 0, landPx = 0;
        for (int i = 0; i < W * H; i++) { if (c.Lake[i] != 0) lakePx++; if (c.Land[i] != 0) landPx++; }
        Log.Info($"Coast 8K: land {landPx / (float)(W * H) * 100:F1}% ({landPx:N0} km²), lakes {lakePx:N0} km²");
        return c;
    }

    /// <summary>How much room there is round a point, on 4 km cells: the smaller of how far land and sea reach nearby (km).</summary>
    static Grid Room(Grid sdf, float km)
    {
        const int w = Cfg.W / 4, h = Cfg.H / 4, r = 6;
        var small = sdf.Resample(w, h);
        Grid MaxFilter(Func<float, float> pick)
        {
            var a = new Grid(w, h); var b = new Grid(w, h);
            Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float m = 0; for (int i = -r; i <= r; i++) m = MathF.Max(m, pick(small.At(x + i, y))); a.D[y * w + x] = m; } });
            Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float m = 0; for (int i = -r; i <= r; i++) m = MathF.Max(m, a.At(x, y + i)); b.D[y * w + x] = m; } });
            return b;
        }
        var land = MaxFilter(v => v); var sea = MaxFilter(v => -v);
        for (int i = 0; i < land.D.Length; i++) land.D[i] = MathF.Min(land.D[i], sea.D[i]) * km;
        return land.GaussBlur(2f);
    }

    /// <summary>Closed-off scraps of sea become land, and specks of land under 4 km² vanish.</summary>
    static void CleanUp(Coast c)
    {
        int W = Cfg.W, H = Cfg.H;
        var seen = new bool[W * H];
        var stack = new Stack<int>(1 << 16);
        var part = new List<int>();
        for (int s = 0; s < W * H; s++)
        {
            if (seen[s]) continue;
            byte kind = c.Land[s];
            int limit = kind != 0 ? 4 : 3000;
            part.Clear(); int area = 0; bool edge = false;
            seen[s] = true; stack.Push(s);
            while (stack.Count > 0)
            {
                int i = stack.Pop(), x = i % W, y = i / W;
                area++; if (area <= limit) part.Add(i);
                if (x == 0 || y == 0 || x == W - 1 || y == H - 1) edge = true;
                void Go(int j) { if (!seen[j] && c.Land[j] == kind) { seen[j] = true; stack.Push(j); } }
                if (x > 0) Go(i - 1); if (x < W - 1) Go(i + 1); if (y > 0) Go(i - W); if (y < H - 1) Go(i + W);
            }
            if (area >= limit || edge) continue;
            foreach (int i in part) { c.Land[i] = (byte)(1 - kind); c.Lake[i] = 0; c.Sdf.D[i] = kind != 0 ? -0.6f : 0.6f; }
        }
    }

    /// <summary>The bent field is no longer a distance: measure again, but keep its smooth zero line close to the shore.</summary>
    static void Redistance(Coast c)
    {
        int W = Cfg.W, H = Cfg.H;
        var land = new bool[W * H];
        for (int i = 0; i < land.Length; i++) land[i] = c.Land[i] != 0;
        var exact = Edt.Signed(land, W, H);
        var raw = c.Sdf;
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float e = exact.D[i], ae = MathF.Abs(e);
                if (ae > 3f) continue;
                float gx = 0.5f * (raw.At(x + 1, y) - raw.At(x - 1, y)), gy = 0.5f * (raw.At(x, y + 1) - raw.At(x, y - 1));
                float v = raw.D[i] / MathF.Max(0.45f, MathF.Sqrt(gx * gx + gy * gy));
                v = e > 0 ? Math.Clamp(v, 0.02f, ae + 0.7f) : Math.Clamp(v, -ae - 0.7f, -0.02f);
                exact.D[i] = M.Lerp(v, e, M.Smooth(1f, 3f, ae));
            }
        });
        c.Sdf = exact;
    }
}
