namespace WorldGen;

/// <summary>The hand-drawn map that is shown when the camera is far away.</summary>
public static partial class Bake
{
    // ==================================================================== parchment

    public static void Parchment(World w, string outDir, int seed)
    {
        Log.Info("Baking: parchment map");
        int W = Cfg.W, H = Cfg.H;
        var nz = new Noise(seed + 777);
        var h = w.Height;
        var sdf = w.Coast.Sdf;
        var lakeOut = new bool[W * H];
        for (int i = 0; i < W * H; i++) lakeOut[i] = w.Coast.Lake[i] == 0;
        var lakeDist = Edt.DistanceTo(lakeOut, W, H);            // inside lakes: km to shore
        var lakeIn = new bool[W * H];
        for (int i = 0; i < W * H; i++) lakeIn[i] = w.Coast.Lake[i] != 0;
        var lakeOutDist = Edt.DistanceTo(lakeIn, W, H);          // outside lakes: km to nearest lake

        // ink layers: rivers and mountain glyphs (coverage + tone)
        var riverInk = new Grid(W, H);
        foreach (var r in w.RiverList)
            for (int i = 0; i < r.X.Count - 1; i++)
            {
                float q = 0.5f * (r.Q[i] + r.Q[i + 1]);
                if (q < 350f) continue;
                float hw = 0.7f + 0.9f * M.Smooth(350f, 5000f, q);
                Seg(riverInk, r.X[i], r.Y[i], r.X[i + 1], r.Y[i + 1], hw);
            }
        var glyphInk = new Grid(W, H);
        var glyphShade = new Grid(W, H);
        var hs = w.Height.Downsample(2).GaussBlur(4f);            // 2 km grid, smoothed (warped space)
        var cands = new List<(float x, float y, float s)>();
        const float step = 21f;
        for (float gy = step * 0.5f; gy < H; gy += step)
            for (float gx = step * 0.5f; gx < W; gx += step)
            {
                int ix = (int)(gx / step), iy = (int)(gy / step);
                float jx = gx + (nz.Rand(ix, iy) - 0.5f) * step * 0.9f;
                float jy = gy + (nz.Rand(ix + 911, iy - 37) - 0.5f) * step * 0.9f;
                if (jx < 30 || jy < 30 || jx > W - 30 || jy > H - 30) continue;
                float e = hs.Bilinear(jx / 2f, jy / 2f);
                float prob = M.Smooth(1150f, 2600f, e) * 0.8f;
                if (nz.Rand(ix - 400, iy + 222) > prob) continue;
                if (sdf.Bilinear(jx, jy) < 12f) continue;
                float s = 24f + 24f * M.Smooth(1300f, 4300f, e);
                cands.Add((jx, jy, s));
            }
        cands.Sort((a, b) => a.y.CompareTo(b.y));   // draw north → south so nearer glyphs overlap
        foreach (var (gx, gy, s) in cands) Glyph(glyphInk, glyphShade, gx, gy, s, nz);
        Log.Info($"  {cands.Count} mountain glyphs");

        var pix = new byte[W * H * 3];
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float d = sdf.D[i];
                float grain = (nz.Rand(x, y) - 0.5f) * 10f + 5f * nz.Perlin(x / 3.1f, y / 3.1f);
                float stain = 14f * nz.Fbm(x / 260f + 5f, y / 260f, 4) + 6f * nz.Fbm(x / 40f, y / 40f, 3);
                C3 col;
                bool lake = w.Coast.Lake[i] != 0;
                if (d <= 0)
                {
                    // ocean: deep cloudy blue with a teal glow hugging the coasts
                    float od = -d;
                    float cloud = 0.16f * nz.Fbm(x / 230f, y / 230f, 5) + 0.06f * nz.Fbm(x / 45f, y / 45f, 3);
                    C3 deep = new(36, 62, 78);
                    deep = Mul(deep, 1f + cloud);
                    C3 teal = new(78, 148, 158);
                    float glow = MathF.Exp(-od / 34f) * 0.9f + MathF.Exp(-od / 140f) * 0.22f;
                    col = L(deep, teal, M.Clamp01(glow));
                    float ink = 1f - M.Smooth(0.9f, 2.0f, od);
                    col = L(col, new C3(62, 52, 38), ink * 0.9f);
                }
                else
                {
                    C3 paper = new(228, 214, 178);
                    col = new C3(paper.r + stain, paper.g + stain * 0.95f, paper.b + stain * 0.8f);
                    // slight darkening just inside the coast, like ink bleeding into paper
                    col = Mul(col, 1f - 0.08f * MathF.Exp(-d / 6f));
                    float ink = 1f - M.Smooth(0.9f, 2.0f, d);
                    col = L(col, new C3(62, 52, 38), ink * 0.9f);
                    if (lake)
                    {
                        float ld = lakeDist.D[i];
                        C3 lc = L(new C3(96, 160, 166), new C3(64, 118, 132), M.Smooth(5f, 60f, ld));
                        col = L(lc, new C3(62, 52, 38), (1f - M.Smooth(0.8f, 1.9f, ld)) * 0.85f);
                    }
                    else
                    {
                        float lo = lakeOutDist.D[i];
                        col = L(col, new C3(62, 52, 38), (1f - M.Smooth(0.5f, 1.5f, lo)) * 0.85f);
                        // mountains: shaded side then ink strokes
                        col = L(col, new C3(150, 128, 96), glyphShade.D[i] * 0.55f);
                        col = L(col, new C3(78, 62, 44), glyphInk.D[i] * 0.92f);
                        col = L(col, new C3(58, 92, 112), riverInk.D[i] * 0.85f);
                    }
                }
                col = new C3(col.r + grain, col.g + grain, col.b + grain * 0.9f);
                // aged edges
                float edge = MathF.Min(MathF.Min(x, W - 1 - x), MathF.Min(y, H - 1 - y));
                col = Mul(col, 0.72f + 0.28f * M.Smooth(0f, 180f, edge + 25f * nz.Fbm(x / 50f, y / 50f, 3)));
                int o = i * 3;
                pix[o] = (byte)Math.Clamp((int)col.r, 0, 255);
                pix[o + 1] = (byte)Math.Clamp((int)col.g, 0, 255);
                pix[o + 2] = (byte)Math.Clamp((int)col.b, 0, 255);
            }
        });
        File.WriteAllBytes(Path.Combine(outDir, "parchment.rgb"), pix);
    }

    /// <summary>Antialiased thick line segment, max-blended into a coverage grid.</summary>
    static void Seg(Grid g, float x0, float y0, float x1, float y1, float hw)
    {
        int xa = (int)MathF.Floor(MathF.Min(x0, x1) - hw - 1), xb = (int)MathF.Ceiling(MathF.Max(x0, x1) + hw + 1);
        int ya = (int)MathF.Floor(MathF.Min(y0, y1) - hw - 1), yb = (int)MathF.Ceiling(MathF.Max(y0, y1) + hw + 1);
        float vx = x1 - x0, vy = y1 - y0, l2 = vx * vx + vy * vy + 1e-6f;
        for (int y = Math.Max(0, ya); y <= Math.Min(g.H - 1, yb); y++)
            for (int x = Math.Max(0, xa); x <= Math.Min(g.W - 1, xb); x++)
            {
                float px = x + 0.5f - x0, py = y + 0.5f - y0;
                float t = M.Clamp01((px * vx + py * vy) / l2);
                float dx = px - vx * t, dy = py - vy * t;
                float d = MathF.Sqrt(dx * dx + dy * dy);
                float c = M.Clamp01(hw + 0.5f - d);
                int i = y * g.W + x;
                if (c > g.D[i]) g.D[i] = c;
            }
    }

    /// <summary>A hand-inked mountain: two strokes meeting at a peak, right flank shaded with hatching.</summary>
    static void Glyph(Grid ink, Grid shade, float cx, float cy, float s, Noise nz)
    {
        float lean = (nz.Rand((int)cx, (int)cy) - 0.5f) * 0.2f * s;
        float tx = cx + lean, ty = cy - 0.78f * s;          // peak (north is up)
        float lx = cx - 0.55f * s, ly = cy;                  // left foot
        float rx = cx + 0.6f * s, ry = cy;                   // right foot
        float mx = cx + 0.1f * s, my = cy;                   // shadow base
        float hw = MathF.Max(0.6f, 0.045f * s);
        // erase what is behind (glyphs drawn north → south): fill the body with "paper" by lowering earlier ink
        int xa = (int)(lx - 2), xb = (int)(rx + 2), ya = (int)(ty - 2), yb = (int)(cy + 2);
        for (int y = Math.Max(0, ya); y <= Math.Min(ink.H - 1, yb); y++)
            for (int x = Math.Max(0, xa); x <= Math.Min(ink.W - 1, xb); x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                int i = y * ink.W + x;
                if (InTri(px, py, tx, ty, lx, ly, rx, ry)) { ink.D[i] = 0; shade.D[i] = 0; }
                if (InTri(px, py, tx, ty, mx, my, rx, ry))
                {
                    // hatching on the shaded flank
                    float hatch = 0.55f + 0.45f * MathF.Sin((px + py * 0.35f) * 6.2832f / MathF.Max(2.2f, s * 0.11f));
                    shade.D[i] = MathF.Max(shade.D[i], 0.45f + 0.55f * hatch);
                }
            }
        Seg(ink, lx, ly, tx, ty, hw);
        Seg(ink, tx, ty, rx, ry, hw);
        Seg(ink, tx, ty, mx + 0.08f * s, my - 0.05f * s, hw * 0.6f);
    }

    static bool InTri(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
    {
        float d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
        float d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
        float d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
        bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(neg && pos);
    }
}
