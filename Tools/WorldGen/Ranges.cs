namespace WorldGen;

/// <summary>
/// Turns the traced mountain lines into whole mountain systems: a wandering main crest with massifs and passes, a steep and
/// a gentle side, spurs that branch, parallel ridges with valleys between, foothills, and loose ends that break up.
/// The result is an uplift field; the erosion then cuts the valleys into it.
/// </summary>
public static class Ranges
{
    public const int W = 2048, H = 1024;       // 4 km cells
    const float Km = 4f;

    /// <summary>How the mountains of one land are built.</summary>
    struct Style { public float Height, Sigma, SpurLen, SpurStep, SpurHeight, Parallel, Foothills, Rough; }

    static readonly Style Alpine = new() { Height = 1.0f, Sigma = 17f, SpurLen = 108f, SpurStep = 36f, SpurHeight = 0.70f, Parallel = 1.25f, Foothills = 1.0f, Rough = 1.0f };
    static readonly Style Frost = new() { Height = 1.05f, Sigma = 16f, SpurLen = 98f, SpurStep = 31f, SpurHeight = 0.78f, Parallel = 1.1f, Foothills = 0.7f, Rough = 1.2f };
    static readonly Style Dry = new() { Height = 0.72f, Sigma = 19f, SpurLen = 100f, SpurStep = 38f, SpurHeight = 0.80f, Parallel = 1.5f, Foothills = 1.2f, Rough = 0.8f };
    static readonly Style Sand = new() { Height = 0.66f, Sigma = 17f, SpurLen = 84f, SpurStep = 40f, SpurHeight = 0.62f, Parallel = 1.5f, Foothills = 1.4f, Rough = 0.8f };
    static readonly Style Fire = new() { Height = 0.88f, Sigma = 13f, SpurLen = 88f, SpurStep = 21f, SpurHeight = 0.72f, Parallel = 0.9f, Foothills = 0.5f, Rough = 1.4f };

    static readonly Style Black = new() { Height = 1.0f, Sigma = 9f, SpurLen = 74f, SpurStep = 19f, SpurHeight = 0.74f, Parallel = 0.9f, Foothills = 0.8f, Rough = 1.5f };

    /// <summary>Nothing is drawn in the dark land, but it needs its own bones: broken black ridges (world km).</summary>
    public static readonly RangeLine[] Dark =
    {
        new() { Id = "dark-edge", Height = 0.62f, Pts = new[] { (7230f, 4080f), (7340f, 3960f), (7500f, 3905f), (7610f, 3790f) } },
        new() { Id = "dark-edge-2", Height = 0.70f, Pts = new[] { (7700f, 3800f), (7830f, 3690f), (7940f, 3560f), (8050f, 3500f), (8185f, 3370f) } },
        new() { Id = "dark-inner", Height = 0.55f, Pts = new[] { (7650f, 4085f), (7790f, 3990f), (7860f, 3880f), (8010f, 3830f), (8185f, 3700f) } },
        new() { Id = "dark-isle", Height = 0.50f, Pts = new[] { (7230f, 3700f), (7310f, 3650f), (7350f, 3570f), (7400f, 3500f) } },
        new() { Id = "dark-isle-west", Height = 0.42f, Pts = new[] { (6880f, 3930f), (6950f, 3870f), (7020f, 3830f) } },
        new() { Id = "dark-isle-north", Height = 0.42f, Pts = new[] { (7290f, 3420f), (7340f, 3360f), (7385f, 3335f) } },
    };

    struct P { public float X, Y, H, S; }      // point, crest height, half-width (sigma, km)

    static Style At(Layers l, float x, float y)
    {
        float a = l.At(Region.Temperate, x, y), k = l.At(Region.DarkLand, x, y), f = l.At(Region.Snow, x, y) + l.At(Region.TundraIsles, x, y) + l.At(Region.CraterIsle, x, y);
        float d = l.At(Region.Steppe, x, y), s = l.At(Region.Desert, x, y), v = l.At(Region.Ash, x, y);
        float Mix(Func<Style, float> g) => a * g(Alpine) + f * g(Frost) + d * g(Dry) + s * g(Sand) + v * g(Fire) + k * g(Black);
        return new Style { Height = Mix(t => t.Height), Sigma = Mix(t => t.Sigma), SpurLen = Mix(t => t.SpurLen), SpurStep = Mix(t => t.SpurStep), SpurHeight = Mix(t => t.SpurHeight), Parallel = Mix(t => t.Parallel), Foothills = Mix(t => t.Foothills), Rough = Mix(t => t.Rough) };
    }

    public static Grid Build(Layers l, int seed)
    {
        var sum = new Grid(W, H);
        var nz = new Noise(seed + 61);
        int k = 0;
        foreach (var r in l.Ranges.Concat(Dark))
        {
            var rng = new Random(seed * 7919 + 131 * k + 5);
            if (r.Id == "north-block") Massif(sum, l, r, nz, rng, k); else System_(sum, l, r, nz, rng, k);
            k++;
        }
        k = 0;
        foreach (var (x, y) in l.Hills)
        {
            var rng = new Random(seed * 104729 + 17 * k++);
            if (Lands.DuneHill(l, x, y)) continue;                     // these are dunes, not rock
            bool dry = l.At(Region.Desert, x, y) > 0.5f;
            // a drawn hill symbol stands for a patch of downs some 100 km long
            for (int j = 0; j < (dry ? 7 : 6); j++)
            {
                float a = 0.35f * F(rng) + (j % 2 == 0 ? 0f : 2.6f), L = 20f + 26f * R(rng);
                float cx = x + 46f * F(rng), cy = y + 26f * F(rng);
                float h = (dry ? 0.13f : 0.10f) * (0.5f + 0.8f * R(rng));
                Ridge(sum, Walk(nz, cx, cy, a, L, h, h * 0.4f, 9f + 5f * R(rng), 8f, 100 + k * 10 + j));
            }
        }
        for (int i = 0; i < sum.D.Length; i++) sum.D[i] = MathF.Cbrt(sum.D[i]);
        return sum;
    }

    static float R(Random r) => (float)r.NextDouble();
    static float F(Random r) => (float)r.NextDouble() * 2f - 1f;

    /// <summary>The traced line, rounded off, wandering, in 6 km steps.</summary>
    static List<(float x, float y)> Centre(RangeLine r, Noise nz, int id, float wander)
    {
        var p = r.Pts.ToList();
        for (int pass = 0; pass < 3; pass++)
        {
            var n = new List<(float x, float y)> { p[0] };
            for (int i = 0; i + 1 < p.Count; i++)
            {
                n.Add((0.75f * p[i].x + 0.25f * p[i + 1].x, 0.75f * p[i].y + 0.25f * p[i + 1].y));
                n.Add((0.25f * p[i].x + 0.75f * p[i + 1].x, 0.25f * p[i].y + 0.75f * p[i + 1].y));
            }
            n.Add(p[^1]); p = n;
        }
        var o = new List<(float x, float y)>();
        float carry = 0, s = 0;
        for (int i = 0; i + 1 < p.Count; i++)
        {
            float dx = p[i + 1].x - p[i].x, dy = p[i + 1].y - p[i].y, len = MathF.Sqrt(dx * dx + dy * dy);
            if (len < 1e-3f) continue;
            for (float t = carry; t < len; t += 6f)
            {
                float off = wander * (17f * nz.Fbm(s / 120f + id * 13.7f, id * 3.1f, 2) + 7f * nz.Perlin(s / 37f, id * 5.3f + 40f));
                o.Add((p[i].x + dx * t / len - dy / len * off, p[i].y + dy * t / len + dx / len * off));
                s += 6f; carry = t + 6f - len;
            }
        }
        return o;
    }

    static void System_(Grid sum, Layers l, RangeLine r, Noise nz, Random rng, int id)
    {
        var c = Centre(r, nz, id, 1.35f);
        int n = c.Count;
        float total = n * 6f;
        float steep = rng.Next(2) == 0 ? -1f : 1f;                     // the side that falls off sharply
        // passes: a few deep saddles, unevenly spaced
        var saddles = new List<(float at, float deep, float wide)>();
        for (float s = 50f + 70f * R(rng); s < total - 40f; s += 75f + 110f * R(rng)) saddles.Add((s, 0.35f + 0.4f * R(rng), 8f + 9f * R(rng)));
        var main = new P[n];
        for (int i = 0; i < n; i++)
        {
            float s = i * 6f; var st = At(l, c[i].x, c[i].y);
            float h = 0.80f + 1.05f * nz.Fbm(s / 115f + 7.7f * id, 50f + id, 2);         // massifs and lower stretches
            foreach (var (at, deep, wide) in saddles) h *= 1f - deep * MathF.Exp(-(s - at) * (s - at) / (2 * wide * wide));
            float end = MathF.Min(s, total - s);
            h *= 0.3f + 0.7f * M.Smooth(0f, 70f, end);
            float w = st.Sigma * r.Width * (0.9f + 1.1f * nz.Fbm(s / 90f - 3f * id, 90f + id, 2)) * (0.65f + 0.35f * M.Smooth(0f, 60f, end));
            main[i] = new P { X = c[i].x, Y = c[i].y, H = Math.Clamp(h, 0.16f, 1.2f) * r.Height * st.Height, S = MathF.Max(5f, w) };
        }
        Ridge(sum, main);

        float Dir(int i) { int a = Math.Max(0, i - 2), b = Math.Min(n - 1, i + 2); return MathF.Atan2(c[b].y - c[a].y, c[b].x - c[a].x); }
        int sub = 0;
        // spurs on both sides, longer on the gentle one; many of them fork
        for (int side = -1; side <= 1; side += 2)
        {
            bool sharp = side == steep;
            for (float s = 10f + 20f * R(rng); s < total - 6f;)
            {
                int i = Math.Min(n - 1, (int)(s / 6f)); var st = At(l, c[i].x, c[i].y);
                s += st.SpurStep * (0.55f + 1.0f * R(rng)) * (sharp ? 0.9f : 1f);
                float len = st.SpurLen * r.Width * (0.45f + 0.95f * R(rng)) * (sharp ? 0.55f : 1.15f) * (0.5f + 0.5f * MathF.Min(1f, main[i].H / (r.Height * st.Height)));
                float ang = Dir(i) + side * (0.75f + 0.75f * R(rng)) * (1f) + (R(rng) < 0.35f ? side * 0.5f : 0f);
                float h0 = main[i].H * st.SpurHeight * (0.75f + 0.45f * R(rng));
                var sp = Walk(nz, c[i].x, c[i].y, ang, len, h0, h0 * 0.16f, st.Sigma * 0.62f, st.Sigma * 0.5f, id * 97 + sub++);
                Ridge(sum, sp);
                int forks = R(rng) < 0.75f ? (R(rng) < 0.4f ? 2 : 1) : 0;
                for (int q = 0; q < forks; q++)
                {
                    var at = sp[(int)(sp.Length * (0.3f + 0.4f * R(rng)))];
                    Ridge(sum, Walk(nz, at.X, at.Y, ang + (q == 0 ? 1f : -1f) * (0.6f + 0.5f * R(rng)), len * (0.3f + 0.3f * R(rng)), at.H * 0.8f, at.H * 0.2f, st.Sigma * 0.5f, st.Sigma * 0.42f, id * 97 + sub++));
                }
            }
        }
        // ridges that run alongside, with a high valley between them and the main crest
        for (int side = -1; side <= 1; side += 2)
            for (float s = 40f * R(rng); s < total - 50f;)
            {
                int i = Math.Min(n - 1, (int)(s / 6f)); var st = At(l, c[i].x, c[i].y);
                float len = 70f + 120f * R(rng), off = side * (46f + 34f * R(rng)) * (0.6f + 0.4f * r.Width) * (side == steep ? 0.85f : 1.1f), slant = 14f * F(rng);
                if (R(rng) < 0.62f * st.Parallel)
                {
                    int m = Math.Min((int)(len / 6f), n - i);
                    if (m > 5)
                    {
                        var pr = new P[m];
                        float hh = st.Height * r.Height * (0.36f + 0.42f * R(rng));
                        for (int j = 0; j < m; j++)
                        {
                            float t = j / (float)(m - 1), a = Dir(i + j), o = off + slant * (t - 0.5f) * 2f + 7f * nz.Fbm(j / 7f + id, side * 9f + s, 2);
                            float swell = MathF.Sin(MathF.PI * M.Clamp01(0.08f + 0.84f * t));
                            pr[j] = new P { X = c[i + j].x - MathF.Sin(a) * o, Y = c[i + j].y + MathF.Cos(a) * o, H = hh * swell * (0.8f + 0.5f * nz.Perlin(j / 4.3f, id + s)), S = st.Sigma * (0.45f + 0.25f * swell) };
                        }
                        Ridge(sum, pr);
                    }
                }
                s += len * 0.75f + 30f + 60f * R(rng);
            }
        // foothills: short low ridges, roughly in line with the range, thinning out
        var mid = At(l, c[n / 2].x, c[n / 2].y);
        int hills = (int)(total / 17f * mid.Foothills);
        for (int q = 0; q < hills; q++)
        {
            int i = rng.Next(n); float side = R(rng) < 0.6f ? -steep : steep;
            float far = (60f + 95f * R(rng) * R(rng) + 10f * R(rng)) * (0.6f + 0.4f * r.Width), a = Dir(i) + 0.5f * F(rng);
            float h = r.Height * mid.Height * (0.06f + 0.20f * R(rng)) * (1f - 0.004f * far);
            Ridge(sum, Walk(nz, c[i].x - MathF.Sin(Dir(i)) * far * side, c[i].y + MathF.Cos(Dir(i)) * far * side, a, 18f + 38f * R(rng), h, h * 0.4f, 6.5f + 3f * R(rng), 6f, id * 97 + sub++));
        }
        // beyond the ends the range goes on for a while in pieces
        for (int e = 0; e < 2; e++)
        {
            float a = e == 0 ? Dir(0) + MathF.PI : Dir(n - 1); var at = c[e == 0 ? 0 : n - 1];
            float px = at.x, py = at.y;
            for (int q = 0; q < 3; q++)
            {
                float gap = 15f + 16f * R(rng), len = 22f + 26f * R(rng); a += 0.35f * F(rng);
                px += MathF.Cos(a) * gap + 12f * F(rng); py += MathF.Sin(a) * gap + 12f * F(rng);
                float h = r.Height * mid.Height * (0.34f - 0.09f * q) * (0.6f + 0.6f * R(rng));
                Ridge(sum, Walk(nz, px, py, a, len, h, h * 0.4f, 9f, 7f, id * 97 + sub++));
                px += MathF.Cos(a) * len; py += MathF.Sin(a) * len;
            }
        }
    }

    /// <summary>A compact highland: summits scattered inside the traced shape, joined by crests, with ridges running out on all sides.</summary>
    static void Massif(Grid sum, Layers l, RangeLine r, Noise nz, Random rng, int id)
    {
        float x0 = r.Pts.Min(p => p.x), x1 = r.Pts.Max(p => p.x), y0 = r.Pts.Min(p => p.y), y1 = r.Pts.Max(p => p.y);
        float cx = (x0 + x1) / 2f + 14f, cy = (y0 + y1) / 2f - 8f, rx = (x1 - x0) / 2f + 8f, ry = (y1 - y0) / 2f + 18f;
        var st = At(l, cx, cy);
        // the high floor the summits stand on
        Ridge(sum, new[] { new P { X = cx - rx * 0.35f, Y = cy + ry * 0.3f, H = 0.30f, S = 62f }, new P { X = cx + rx * 0.35f, Y = cy - ry * 0.25f, H = 0.36f, S = 66f } });
        var tops = new List<P>();
        for (int tries = 0; tries < 600 && tops.Count < 13; tries++)
        {
            float a = 6.2832f * R(rng), q = MathF.Sqrt(R(rng)), x = cx + rx * q * MathF.Cos(a), y = cy + ry * q * MathF.Sin(a);
            if (tops.Any(t => (t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y) < 74f * 74f)) continue;
            tops.Add(new P { X = x, Y = y, H = r.Height * (1.12f - 0.42f * q) * (0.78f + 0.4f * R(rng)), S = st.Sigma * (1.0f + 0.5f * R(rng)) });
        }
        int sub = 0;
        for (int i = 0; i < tops.Count; i++)
            foreach (int j in Enumerable.Range(0, tops.Count).Where(j => j != i).OrderBy(j => (tops[i].X - tops[j].X) * (tops[i].X - tops[j].X) + (tops[i].Y - tops[j].Y) * (tops[i].Y - tops[j].Y)).Take(2))
            {
                if (j < i && R(rng) < 0.6f) continue;
                float dx = tops[j].X - tops[i].X, dy = tops[j].Y - tops[i].Y, len = MathF.Sqrt(dx * dx + dy * dy);
                int m = Math.Max(3, (int)(len / 6f)); var p = new P[m]; float seedOff = 31f * i + 7f * j;
                for (int k = 0; k < m; k++)
                {
                    float t = k / (float)(m - 1), bow = MathF.Sin(MathF.PI * t), off = 20f * bow * nz.Fbm(t * 2.2f + seedOff, 3f, 2) + 10f * bow * nz.Perlin(t * 5f, seedOff);
                    p[k] = new P { X = tops[i].X + dx * t - dy / len * off, Y = tops[i].Y + dy * t + dx / len * off, H = M.Lerp(tops[i].H, tops[j].H, t) * (1f - 0.42f * bow), S = M.Lerp(tops[i].S, tops[j].S, t) * (1f - 0.35f * bow) };
                }
                Ridge(sum, p);
            }
        foreach (var t in tops)
        {
            int arms = 3 + rng.Next(3); float a0 = 6.2832f * R(rng), outA = MathF.Atan2((t.Y - cy) / ry, (t.X - cx) / rx);
            float q = MathF.Sqrt((t.X - cx) * (t.X - cx) / (rx * rx) + (t.Y - cy) * (t.Y - cy) / (ry * ry));
            for (int k = 0; k < arms; k++)
            {
                float a = q > 0.5f ? outA + 1.1f * F(rng) : a0 + k * 6.2832f / arms + 0.5f * F(rng), len = (45f + 60f * R(rng)) * (0.6f + 0.6f * q);
                var sp = Walk(nz, t.X, t.Y, a, len, t.H * 0.8f, t.H * 0.12f, st.Sigma * 0.68f, st.Sigma * 0.5f, 9000 + id * 97 + sub++);
                Ridge(sum, sp);
                if (R(rng) < 0.7f) { var at = sp[sp.Length / 2]; Ridge(sum, Walk(nz, at.X, at.Y, a + (R(rng) < 0.5f ? 0.8f : -0.8f), len * 0.5f, at.H * 0.8f, at.H * 0.2f, st.Sigma * 0.5f, st.Sigma * 0.4f, 9000 + id * 97 + sub++)); }
            }
        }
        for (int q = 0; q < 46; q++)
        {
            float a = 6.2832f * R(rng), far = 1.18f + 0.5f * R(rng) * R(rng), x = cx + rx * far * MathF.Cos(a), y = cy + ry * far * MathF.Sin(a);
            float h = 0.07f + 0.17f * R(rng) * (1.9f - far);
            Ridge(sum, Walk(nz, x, y, a + 1.57f + 0.6f * F(rng), 20f + 36f * R(rng), h, h * 0.4f, 7f + 3f * R(rng), 6f, 9000 + id * 97 + sub++));
        }
    }

    /// <summary>A ridge that starts somewhere and wanders off in a direction, sinking on its way with knobs and dips.</summary>
    static P[] Walk(Noise nz, float x, float y, float ang, float len, float h0, float h1, float s0, float s1, int id)
    {
        int n = Math.Max(3, (int)(len / 5f));
        var p = new P[n];
        float bend = 1.1f * nz.Perlin(id * 1.37f, 200.5f);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)(n - 1);
            p[i] = new P { X = x, Y = y, H = M.Lerp(h0, h1, t) * (1f + 0.35f * nz.Perlin(i / 3.1f, id * 2.71f + 300f)), S = M.Lerp(s0, s1, t) };
            float a = ang + bend * t + 0.75f * nz.Perlin(i / 4.7f + 9f, id * 1.91f + 400f);
            x += MathF.Cos(a) * 5f; y += MathF.Sin(a) * 5f;
        }
        return p;
    }

    /// <summary>Adds one ridge. Within a ridge the highest part counts; ridges that meet add up gently (cubes are summed).</summary>
    static void Ridge(Grid sum, P[] p)
    {
        float m = p.Max(q => q.S) * 3.2f;
        int xa = Math.Max(0, (int)((p.Min(q => q.X) - m) / Km)), xb = Math.Min(W - 1, (int)((p.Max(q => q.X) + m) / Km));
        int ya = Math.Max(0, (int)((p.Min(q => q.Y) - m) / Km)), yb = Math.Min(H - 1, (int)((p.Max(q => q.Y) + m) / Km));
        if (xb < xa || yb < ya) return;
        int w = xb - xa + 1; var best = new float[w * (yb - ya + 1)];
        for (int k = 0; k + 1 < p.Length; k++)
        {
            var a = p[k]; var b = p[k + 1]; float vx = b.X - a.X, vy = b.Y - a.Y, vv = MathF.Max(1e-4f, vx * vx + vy * vy), reach = 3.2f * MathF.Max(a.S, b.S);
            int x0 = Math.Max(xa, (int)((MathF.Min(a.X, b.X) - reach) / Km)), x1 = Math.Min(xb, (int)((MathF.Max(a.X, b.X) + reach) / Km));
            int y0 = Math.Max(ya, (int)((MathF.Min(a.Y, b.Y) - reach) / Km)), y1 = Math.Min(yb, (int)((MathF.Max(a.Y, b.Y) + reach) / Km));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float X = (x + 0.5f) * Km - a.X, Y = (y + 0.5f) * Km - a.Y, t = M.Clamp01((X * vx + Y * vy) / vv);
                    float dx = X - vx * t, dy = Y - vy * t, s = a.S + (b.S - a.S) * t;
                    float v = MathF.Max(0f, a.H + (b.H - a.H) * t) * MathF.Exp(-(dx * dx + dy * dy) / (2f * s * s));
                    int i = (y - ya) * w + x - xa; if (v > best[i]) best[i] = v;
                }
        }
        for (int y = ya; y <= yb; y++) for (int x = xa; x <= xb; x++) { float v = best[(y - ya) * w + x - xa]; sum.D[y * W + x] += v * v * v; }
    }
}
