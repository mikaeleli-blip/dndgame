namespace WorldGen;

public static partial class Bake
{
    const int Border = 44;                       // width of the bare paper and the frame around the map
    static readonly C3 InkC = new(54, 40, 32), PaperC = new(228, 210, 172);

    /// <summary>The colours each land is washed with: two that run into each other, a third in patches, and what a forest floor adds.</summary>
    static readonly (C3 a, C3 b, C3 c, C3 forest)[] LandWash =
    {
        (new(200, 190, 160), new(200, 190, 160), new(200, 190, 160), new(160, 160, 130)),
        (new(240, 243, 243), new(214, 226, 234), new(229, 233, 240), new(196, 212, 220)),     // Snow
        (new(224, 219, 203), new(204, 209, 200), new(214, 206, 184), new(186, 194, 186)),     // TundraIsles
        (new(150, 145, 141), new(121, 117, 117), new(142, 130, 122), new(110, 105, 104)),     // Ash
        (new(182, 193, 130), new(157, 179, 113), new(200, 200, 142), new(132, 158, 98)),      // Temperate
        (new(221, 206, 136), new(204, 193, 118), new(226, 202, 130), new(188, 180, 106)),      // Steppe
        (new(238, 211, 148), new(229, 194, 124), new(241, 217, 158), new(214, 188, 114)),     // Desert
        (new(108, 98, 102), new(82, 75, 84), new(104, 82, 80), new(80, 72, 78)),             // DarkLand
        (new(214, 198, 172), new(190, 172, 150), new(202, 178, 148), new(176, 166, 142)),     // CraterIsle
    };

    static C3 MulC(C3 a, C3 b, float t) => new(a.r * (1 - t + t * b.r / 255f), a.g * (1 - t + t * b.g / 255f), a.b * (1 - t + t * b.b / 255f));

    /// <summary>Everything under the signs: land and sea in watercolour, the coast in ink, the lines along the water.</summary>
    static byte[] Wash(World w, Grid shore, Grid shoreSoft, Planner plan, Noise nz)
    {
        int W = Cfg.W, H = Cfg.H; const int F = 4; int gw = W / F, gh = H / F;
        var lay = w.Layers;
        // stone colour under the ranges
        var massif = new Grid(gw, gh);
        foreach (var (mx, my, mr) in plan.Massif)
        {
            float r = mr / F * 1.5f, cx = mx / F, cy = my / F;
            for (int y = Math.Max(0, (int)(cy - r)); y < Math.Min(gh, cy + r); y++)
                for (int x = Math.Max(0, (int)(cx - r)); x < Math.Min(gw, cx + r); x++)
                {
                    float d = ((x - cx) * (x - cx) + (y - cy) * (y - cy)) / (r * r);
                    if (d < 1) massif[x, y] = MathF.Max(massif[x, y], (1 - d) * (1 - d));
                }
        }
        var forest = lay.Forest.Downsample(2).GaussBlur(2.5f);
        var R = new Grid(gw, gh); var G = new Grid(gw, gh); var B = new Grid(gw, gh); var bloom = new Grid(gw, gh);
        Parallel.For(0, gh, y =>
        {
            Span<float> wt = stackalloc float[Layers.Regions];
            for (int x = 0; x < gw; x++)
            {
                float X = (x + 0.5f) * F, Y = (y + 0.5f) * F;
                // broad blooms, some with a harder edge where a wet wash dried
                float n1 = nz.Fbm(X / 330f, Y / 330f, 4), n2 = nz.Fbm(X / 150f + 40, Y / 150f - 7, 4), n3 = nz.Fbm(X / 85f - 20, Y / 85f + 60, 4);
                float ring = MathF.Abs(n3 + 0.12f); bloom[x, y] = 0.5f * n2 + 0.35f * n1 - 0.10f * MathF.Exp(-ring * ring / 0.0009f) * M.Smooth(-0.1f, 0.25f, n1);
                float wx = X + 46f * nz.Fbm(X / 170f, Y / 170f, 2) + 24f * nz.Fbm(X / 42f, Y / 42f, 3), wy = Y + 46f * nz.Fbm(X / 170f + 31f, Y / 170f - 12f, 2) + 24f * nz.Fbm(X / 42f + 9, Y / 42f + 5, 3);
                float sum = 0;
                for (int r = 1; r < Layers.Regions; r++) { float v = lay.Weight[r].Bilinear(wx / 8f, wy / 8f); v = v * v * v; wt[r] = v; sum += v; }
                float mix = M.Smooth(-0.3f, 0.3f, n1), patch = 0.6f * M.Smooth(0.04f, 0.3f, n2), fo = 0.85f * M.Smooth(0.1f, 0.7f, forest.Bilinear(x + 0.5f + 3 * n3, y + 0.5f));
                C3 c = default;
                for (int r = 1; r < Layers.Regions; r++)
                {
                    if (wt[r] <= 0.0001f * sum) continue;
                    var p = LandWash[r]; float k = wt[r] / sum, ff = r == (int)Region.DarkLand ? fo * 0.3f : fo;
                    C3 o = L(L(L(p.a, p.b, mix), p.c, patch), p.forest, ff);
                    c = new(c.r + o.r * k, c.g + o.g * k, c.b + o.b * k);
                }
                float ms = M.Clamp01(massif[x, y] * (1 + 0.6f * n3)) * 0.42f;
                float warm = (wt[(int)Region.Snow] + wt[(int)Region.Ash]) / sum;
                c = L(c, L(new C3(206, 186, 142), new C3(c.r * 0.93f, c.g * 0.94f, c.b * 0.97f), warm), ms);
                R[x, y] = c.r; G[x, y] = c.g; B[x, y] = c.b;
            }
        });
        // lines along the water: distance, width, strength
        var lines = new (float d, float w, float a)[] { (10.5f, 1.5f, 0.72f), (21.5f, 1.35f, 0.58f), (34.5f, 1.25f, 0.46f), (50f, 1.15f, 0.35f), (68f, 1.05f, 0.25f), (89f, 1f, 0.16f) };
        var pix = new byte[W * H * 3];
        C3 shallow = new(184, 209, 200), sea = new(136, 174, 177), deep = new(104, 146, 158), line = new(48, 84, 102);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float d = shore.D[i], gx = (x + 0.5f) / F, gy = (y + 0.5f) / F, bl = bloom.Bilinear(gx, gy);
                float grain = nz.Perlin(x / 2.7f, y / 2.7f) * 0.6f + nz.Perlin(x / 7.3f, y / 7.3f) * 0.4f;      // pigment that settled in the paper
                C3 c;
                if (d > 0)
                {
                    c = new(R.Bilinear(gx, gy), G.Bilinear(gx, gy), B.Bilinear(gx, gy));
                    c = Mul(c, 1f + 0.10f * bl + 0.018f * grain);
                    // colour gathers along the edge of the wash
                    float pool = 0.34f * MathF.Exp(-d / 4.5f) + 0.16f * MathF.Exp(-d / (20f + 10f * bl));
                    c = MulC(c, new C3(188, 158, 128), pool);
                }
                else
                {
                    float e = -d;
                    bool lake = w.Coast.Lake[i] != 0;
                    float t = M.Smooth(0f, 70f, e + 20f * bl), t2 = lake ? 0 : M.Smooth(60f, 420f, e + 160f * bl);
                    c = L(L(shallow, sea, t), deep, t2);
                    c = Mul(c, 1f + 0.12f * bl + 0.022f * grain);
                    // the paper shows right at the shore, then the lines
                    c = L(c, new C3(222, 224, 204), 0.45f * MathF.Exp(-e / 7f));
                    if (e < 98 && e > 6)
                    {
                        float soft = -shoreSoft.Bilinear((x + 0.5f) * 0.5f, (y + 0.5f) * 0.5f), mixS = M.Smooth(8f, 40f, e);
                        float D = e + (soft - e) * mixS + 1.6f * nz.Perlin(x / 33f, y / 33f);
                        float sx = shoreSoft.Bilinear((x + 3.5f) * 0.5f, (y + 0.5f) * 0.5f) - shoreSoft.Bilinear((x - 2.5f) * 0.5f, (y + 0.5f) * 0.5f);
                        float sy = shoreSoft.Bilinear((x + 0.5f) * 0.5f, (y + 3.5f) * 0.5f) - shoreSoft.Bilinear((x + 0.5f) * 0.5f, (y - 2.5f) * 0.5f);
                        float slope = MathF.Sqrt(sx * sx + sy * sy) / 6f;                 // flat where two shores meet: no blots there
                        float ax = shore.At(x + 3, y) - shore.At(x - 3, y), ay = shore.At(x, y + 3) - shore.At(x, y - 3),
                            clean = M.Lerp(1f, M.Smooth(0.45f, 0.8f, slope), mixS) * M.Smooth(0.55f, 0.85f, MathF.Sqrt(ax * ax + ay * ay) / 6f), pen = nz.Perlin(x / 47f + 90, y / 47f);
                        foreach (var (ld, lw, la) in lines)
                        {
                            float hw = lw * (1f + 0.35f * pen) * 0.5f, v = hw + 0.5f - MathF.Abs(D - ld);
                            if (v <= 0) continue;
                            float gap = ld < 15 ? 1 : M.Smooth(-0.5f - 0.0f * ld, -0.25f, pen + 0.35f - ld * 0.004f);
                            c = L(c, line, MathF.Min(1, v) * la * clean * gap);
                        }
                    }
                }
                // the coast itself
                float cw = 1.75f + 0.55f * nz.Perlin(x / 26f, y / 26f), cv = cw + 0.5f - MathF.Abs(d - 0.4f);
                if (cv > 0) c = L(c, InkC, 0.94f * MathF.Min(1, cv));
                Put(pix, i, c);
            }
        });
        Rays(pix, w, shore);
        return pix;
    }

    static void Put(byte[] pix, int i, C3 c)
    {
        pix[i * 3] = (byte)Math.Clamp(c.r + 0.5f, 0, 255); pix[i * 3 + 1] = (byte)Math.Clamp(c.g + 0.5f, 0, 255); pix[i * 3 + 2] = (byte)Math.Clamp(c.b + 0.5f, 0, 255);
    }

    /// <summary>The faint sailing lines that run from the compass rose over the open sea.</summary>
    static void Rays(byte[] pix, World w, Grid shore)
    {
        int W = Cfg.W, H = Cfg.H;
        for (int k = 0; k < 32; k++)
        {
            float a = k * 6.28319f / 32, ca = MathF.Cos(a), sa = MathF.Sin(a); bool steep = MathF.Abs(sa) > MathF.Abs(ca);
            float hw = k % 4 == 0 ? 0.95f : 0.65f, al = k % 4 == 0 ? 0.34f : 0.24f, norm = steep ? MathF.Abs(sa) : MathF.Abs(ca);
            int n = steep ? H : W;
            for (int s = 0; s < n; s++)
            {
                float t = steep ? (s + 0.5f - Rose.Y) / sa : (s + 0.5f - Rose.X) / ca;
                if (t < RoseR * 0.8f) continue;
                float o = steep ? Rose.X + t * ca : Rose.Y + t * sa;
                for (int q = (int)o - 2; q <= (int)o + 2; q++)
                {
                    if (q < 0 || q >= (steep ? W : H)) continue;
                    float v = MathF.Min(1, hw + 0.5f - MathF.Abs(q + 0.5f - o) * norm); if (v <= 0) continue;
                    int i = steep ? s * W + q : q * W + s; float d = -shore.D[i];
                    if (d < 6 || w.Coast.Lake[i] != 0) continue;
                    v *= al * M.Smooth(20f, 110f, d);
                    Put(pix, i, L(new C3(pix[i * 3], pix[i * 3 + 1], pix[i * 3 + 2]), new C3(66, 70, 70), v));
                }
            }
        }
    }

    // ==================================================================== the paper

    static void Paper(byte[] pix, Noise nz)
    {
        int W = Cfg.W, H = Cfg.H; const int F = 4; int gw = W / F, gh = H / F;
        // tone: soft stains, a few drying rings, the folds, the worn dark rim
        var tone = new Grid(gw, gh);
        var rings = new (float x, float y, float r)[] { (1180, 3560, 250), (6950, 1010, 330), (3010, 260, 190), (7480, 2560, 210), (4700, 2350, 280) };
        float[] fx = { W / 4f, W / 2f, 3 * W / 4f }; float fy = H / 2f;
        Parallel.For(0, gh, y =>
        {
            for (int x = 0; x < gw; x++)
            {
                float X = (x + 0.5f) * F, Y = (y + 0.5f) * F;
                float t = 1.005f + 0.075f * nz.Fbm(X / 640f + 7, Y / 640f, 4) + 0.04f * nz.Fbm(X / 95f, Y / 95f + 3, 4);
                foreach (var (rx, ry, rr) in rings)
                {
                    float d = MathF.Sqrt((X - rx) * (X - rx) + (Y - ry) * (Y - ry)); if (d > rr * 1.4f) continue;
                    float q = d / rr + 0.16f * nz.Fbm(X / 120f + rx, Y / 120f, 3);
                    t -= 0.022f * (1 - M.Smooth(0.9f, 1.0f, q)) + 0.03f * MathF.Exp(-(q - 0.97f) * (q - 0.97f) / 0.0006f);
                }
                foreach (float f in fx) t += Fold(X - f - 5 * nz.Perlin(Y / 260f, f), nz.Perlin(Y / 70f, f + 9));
                t += Fold(Y - fy - 5 * nz.Perlin(X / 260f, 5.5f), nz.Perlin(X / 70f, 77));
                float e = MathF.Min(MathF.Min(X, W - X), MathF.Min(Y, H - Y)), en = nz.Fbm(X / 130f, Y / 130f, 4);
                t -= 0.13f * MathF.Exp(-e / (210f + 130f * en)) + 0.20f * MathF.Exp(-e / (20f + 16f * en));
                tone[x, y] = t;
            }
        });
        static float Fold(float d, float wear)
        {
            // one side catches the light, the other lies in shade, the crease itself is rubbed pale
            if (MathF.Abs(d) > 90) return 0;
            float s = 0.020f * MathF.Exp(-MathF.Abs(d) / 26f) * (d < 0 ? 1 : -1);
            return s + (0.022f + 0.022f * wear) * MathF.Exp(-d * d / 7f);
        }
        // fibres: short bent hairs, some pale, some dark
        var fib = new sbyte[W * H];
        var r = new Rng(909);
        for (int k = 0; k < 26000; k++)
        {
            float x = r.F() * W, y = r.F() * H, a = r.R(0, 6.283f), b = r.R(-0.05f, 0.05f); int n = r.I(10, 38); sbyte v = (sbyte)(r.P(0.55f) ? -r.I(5, 11) : r.I(5, 11));
            for (int j = 0; j < n; j++)
            {
                x += MathF.Cos(a); y += MathF.Sin(a); a += b;
                int px = (int)x, py = (int)y; if (px < 0 || py < 0 || px >= W - 1 || py >= H - 1) break;
                fib[py * W + px] = v; float fr = x - px; if (fr > 0.5f) fib[py * W + px + 1] = (sbyte)(v / 2); else fib[(py + 1) * W + px] = (sbyte)(v / 2);
            }
        }
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                C3 c = new(pix[i * 3], pix[i * 3 + 1], pix[i * 3 + 2]);
                float e = MathF.Min(MathF.Min(x + 0.5f, W - x - 0.5f), MathF.Min(y + 0.5f, H - y - 0.5f));
                if (e < Border + 1) c = Frame(c, x + 0.5f, y + 0.5f, e, nz);
                float tooth = 0.014f * nz.Perlin(x / 1.9f + 300, y / 1.9f) + 0.012f * (nz.Rand(x, y) - 0.5f);
                float t = tone.Bilinear((x + 0.5f) / F, (y + 0.5f) / F) + tooth + fib[i] * 0.0042f, dark = MathF.Max(0, 1 - t);
                // darker paper is also browner
                Put(pix, i, new C3(c.r * t, c.g * (t - 0.10f * dark), c.b * (t - 0.32f * dark - 0.018f)));
            }
        });
    }

    /// <summary>The frame: bare paper outside, an ink line, a band of light and dark bars, a second line.</summary>
    static C3 Frame(C3 map, float x, float y, float e, Noise nz)
    {
        float wob = 0.5f * nz.Perlin(x / 40f, y / 40f); e += wob;
        C3 c = L(PaperC, map, M.Clamp01(e - Border + 0.5f));
        float In(float a, float b) => MathF.Min(M.Clamp01(e - a + 0.5f), M.Clamp01(b - e + 0.5f));
        bool side = MathF.Min(x, Cfg.W - x) < MathF.Min(y, Cfg.H - y);
        float s = side ? y : x, n = side ? Cfg.H : Cfg.W; const float bar = 128;
        float u = MathF.Abs(s - n / 2) / bar; bool dark = ((int)u & 1) == 0;
        if (dark) c = L(c, new C3(112, 78, 54), 0.85f * In(27, 36));
        float dl = MathF.Abs(u - MathF.Round(u)) * bar; c = L(c, InkC, 0.9f * In(26, 37) * M.Clamp01(1.2f - dl));
        c = L(c, InkC, 0.92f * MathF.Max(In(20f, 22f), MathF.Max(In(25.4f, 27f), In(36f, 37.4f))));
        return L(c, InkC, 0.95f * In(Border - 3f, Border));
    }
}
