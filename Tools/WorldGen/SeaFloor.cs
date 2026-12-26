namespace WorldGen;

/// <summary>
/// The sea bed. Its shape comes from how much land lies around (not from the distance to the shore), bent by broad noise:
/// wide shelves in bays, narrow ones off capes and cliffs, shallow enclosed seas, a cut-up shelf edge, deep plains, trenches and seamounts.
/// </summary>
public sealed class SeaFloor
{
    const int W = 1024, H = 512;
    readonly Grid near, wide, enclosed, extra;
    readonly Noise nz; readonly Layers layers;

    // (x, y) km, west of the Ash land and between the continent and the dark isles
    static readonly (float x, float y)[][] Trenches =
    {
        new[] { (640f, 620f), (470f, 1050f), (400f, 1600f), (380f, 2250f), (470f, 2900f), (640f, 3480f), (900f, 3930f) },
        new[] { (5950f, 4096f), (6090f, 3760f), (6290f, 3480f), (6560f, 3270f), (6900f, 3130f), (7420f, 3040f), (7760f, 2820f) },
        new[] { (2480f, 40f), (2900f, 70f), (3240f, 230f), (3420f, 480f) },
    };

    public SeaFloor(Coast coast, Layers l, int seed)
    {
        nz = new Noise(seed + 900); layers = l;
        var land = new Grid(W, H);
        Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { int s = 0; for (int j = 0; j < 8; j++) for (int i = 0; i < 8; i++) s += coast.Land[(y * 8 + j) * Cfg.W + x * 8 + i]; land[x, y] = s / 64f; } });
        near = land.GaussBlur(75f / 8f); wide = land.GaussBlur(210f / 8f);
        // how many of 24 directions meet land within 850 km
        enclosed = new Grid(W / 2, H / 2);
        Parallel.For(0, H / 2, y =>
        {
            for (int x = 0; x < W / 2; x++)
            {
                float hit = 0;
                for (int a = 0; a < 24; a++)
                {
                    float ca = MathF.Cos(a * 0.2618f), sa = MathF.Sin(a * 0.2618f);
                    for (float r = 1.5f; r < 53f; r += 1.4f)
                    {
                        float px = (x + ca * r) * 2 + 1, py = (y + sa * r) * 2 + 1;
                        if (px < 0 || py < 0 || px >= W || py >= H) break;
                        if (land[(int)px, (int)py] > 0.5f) { hit += 1f - 0.35f * r / 53f; break; }
                    }
                }
                enclosed[x, y] = hit / 24f;
            }
        });
        enclosed = enclosed.GaussBlur(3f);
        // trenches, seamounts and volcanic chains
        extra = new Grid(W * 2, H * 2);
        var rng = new Random(seed + 77);
        foreach (var t in Trenches)
            for (int y = 0; y < extra.H; y++) for (int x = 0; x < extra.W; x++)
            {
                float X = x * 4f + 2f + 34f * nz.Fbm(x / 60f, y / 60f, 3), Y = y * 4f + 2f + 34f * nz.Fbm(x / 60f + 50f, y / 60f, 3), best = 1e9f, along = 0;
                for (int k = 0; k + 1 < t.Length; k++)
                {
                    float vx = t[k + 1].x - t[k].x, vy = t[k + 1].y - t[k].y, u = M.Clamp01(((X - t[k].x) * vx + (Y - t[k].y) * vy) / (vx * vx + vy * vy));
                    float d = MathF.Sqrt(M2(X - t[k].x - vx * u) + M2(Y - t[k].y - vy * u)); if (d < best) { best = d; along = (k + u) / (t.Length - 1); }
                }
                if (best < 170f) extra[x, y] -= MathF.Sin(MathF.PI * M.Clamp01(along * 0.9f + 0.05f)) * (1750f * MathF.Exp(-best * best / (2 * 19f * 19f)) - 420f * MathF.Exp(-M2(best - 62f) / (2 * 26f * 26f)));
            }
        for (int k = 0; k < 46; k++)
        {
            float x = Cfg.W * (float)rng.NextDouble(), y = Cfg.H * (float)rng.NextDouble(), a = 6.28f * (float)rng.NextDouble(); int n = rng.Next(1, 7);
            for (int j = 0; j < n; j++)
            {
                float top = 900f + 2100f * (float)rng.NextDouble(), r = 9f + top / 130f;
                for (int v = Math.Max(0, (int)((y - 3 * r) / 4)); v < Math.Min(extra.H, (y + 3 * r) / 4); v++) for (int u = Math.Max(0, (int)((x - 3 * r) / 4)); u < Math.Min(extra.W, (x + 3 * r) / 4); u++)
                    { float d = MathF.Sqrt(M2(u * 4 + 2 - x) + M2(v * 4 + 2 - y)); extra[u, v] = MathF.Max(extra[u, v], top * MathF.Exp(-1.3f * d / r)); }
                x += (45f + 30f * (float)rng.NextDouble()) * MathF.Cos(a); y += (45f + 30f * (float)rng.NextDouble()) * MathF.Sin(a); a += 0.5f * ((float)rng.NextDouble() - 0.5f);
            }
        }
    }

    static float M2(float v) => v * v;

    /// <summary>Metres below the sea (positive) at a point d km from the shore. cliff = 0..1 deep water right at the shore.</summary>
    public float Depth(float x, float y, float d, float cliff)
    {
        float broad = nz.Fbm(x / 430f + 4f, y / 430f, 4), mid = nz.Fbm(x / 95f - 6f, y / 95f + 3f, 4);
        float c = 0.62f * near.Bilinear(x / 8f, y / 8f) + 0.5f * wide.Bilinear(x / 8f, y / 8f) + 0.15f * broad + 0.05f * mid;
        float en = M.Smooth(0.50f, 0.80f, enclosed.Bilinear(x / 16f, y / 16f) + 0.05f * broad);
        // the shelf edge is ragged
        float edge = M.Smooth(0.08f, 0.18f, c) * (1f - M.Smooth(0.32f, 0.45f, c));
        c += edge * 0.05f * nz.Eroded(x / 40f + 80f, y / 40f, 5, 0.55f, 0.6f);
        float shelf = 30f + 115f * M.Smooth(0.52f, 0.28f, c) + 45f * mid;
        float open = shelf + 1500f * M.Smooth(0.30f, 0.16f, c) + 2350f * M.Smooth(0.20f, 0.015f, c);
        float deep = M.Smooth(900f, 3200f, open);
        open += deep * (420f * nz.Fbm(x / 260f - 7f, y / 260f + 2f, 4) + 170f * nz.Fbm(x / 46f, y / 46f, 4)) - deep * MathF.Max(0f, Lands.On(extra, x, y)) - MathF.Min(0f, Lands.On(extra, x, y)) * M.Smooth(250f, 1500f, open);
        // enclosed seas: tens to a few hundred metres, with banks and basins
        float basin = 62f + 260f * M.Smooth(0.36f, 0.10f, c) + 120f * M.Smooth(0.05f, 0.40f, broad) * M.Smooth(0.40f, 0.15f, c) + 55f * mid + 14f * nz.Fbm(x / 28f, y / 28f, 3);
        float bank = M.Smooth(0.20f, 0.48f, nz.Fbm(x / 170f + 60f, y / 170f - 30f, 4)) * M.Smooth(12f, 40f, d);
        basin = M.Lerp(basin, 16f, 0.85f * bank); 
        float v = M.Lerp(open, MathF.Min(open, MathF.Max(9f, basin)), en);
        v = M.Lerp(v, MathF.Min(v, 22f), 0.8f * bank * (1f - en) * M.Smooth(500f, 150f, v));
        // the first kilometres: flat sands in some places, a quick drop in others
        float steep = MathF.Exp(1.25f + 2.6f * nz.Fbm(x / 150f + 21f, y / 150f, 3) + 0.7f * nz.Fbm(x / 22f, y / 22f, 2));
        steep = M.Lerp(steep, 60f, M.Clamp01(cliff));
        d *= Math.Clamp(1f + 1.1f * nz.Fbm(x / 48f + 7f, y / 48f - 5f, 3), 0.45f, 1.8f);
        float ramp = 1.5f + steep * d + 0.35f * d * d;
        v = MathF.Max(3f, v);
        return MathF.Max(1.5f, v * ramp / (v + ramp));
    }
}
