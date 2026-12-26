namespace WorldGen;

public static partial class Bake
{
    static readonly V2[] WoodEdge = { new(7100, 4118), new(7170, 4090), new(7430, 3985), new(7737, 3820), new(7860, 3690), new(7960, 3560), new(8060, 3425), new(8192, 3330) };

    /// <summary>The wall of dead wood in the dark land, as it was drawn: km behind its front (minus = the bare shore and the islets before it).</summary>
    static float DarkWood(float x, float y, Noise nz)
    {
        float best = 1e9f, sign = -1;
        for (int i = 0; i + 1 < WoodEdge.Length; i++)
        {
            V2 a = WoodEdge[i], v = WoodEdge[i + 1] - a, p = new V2(x, y) - a;
            V2 d = p - v * M.Clamp01((p.X * v.X + p.Y * v.Y) / (v.X * v.X + v.Y * v.Y));
            if (d.Len < best) { best = d.Len; sign = v.X * p.Y - v.Y * p.X > 0 ? 1 : -1; }
        }
        return best * sign + 26f * nz.Fbm(x / 90f + 3, y / 90f, 3);
    }

    /// <summary>Decides where every sign of the parchment map stands: ranges, hills, dunes, forests and small things.</summary>
    sealed class Planner
    {
        const int C = 8;                          // km per cell of the "taken" sheet
        const int GW = Cfg.W / C, GH = Cfg.H / C;
        readonly World w; readonly Layers l; readonly Grid shore; readonly Noise nz; readonly Rng seedRng = new(1);
        readonly bool[] taken = new bool[GW * GH];         // under a mountain, hill or show piece
        readonly bool[] wet = new bool[GW * GH];           // on or right beside a river
        readonly List<Mark> marks = new();
        Rng rng = new(20261);

        public Planner(World w, Grid shore, Noise nz, List<MapRiver> rivers)
        {
            this.w = w; l = w.Layers; this.shore = shore; this.nz = nz;
            foreach (var r in rivers)
                for (int i = 0; i < r.P.Length; i++)
                {
                    float d = 7 + r.W[i];
                    for (float y = r.P[i].Y - d; y <= r.P[i].Y + d; y += 5) for (float x = r.P[i].X - d; x <= r.P[i].X + d; x += 5) Set(wet, x, y);
                }
            foreach (var m in l.Landmarks)
                if (m.Kind == "town") Block(m.X, m.Y + 10, 92, 100);
                else if (m.Kind == "oasis") Block(m.X, m.Y + 50, 84, 104);
                else if (m.Kind == "volcano-crater") Block(m.X, m.Y + 125, 135, 250);
        }

        static void Set(bool[] g, float x, float y) { int i = (int)(x / C), j = (int)(y / C); if (i >= 0 && j >= 0 && i < GW && j < GH) g[j * GW + i] = true; }
        static bool Get(bool[] g, float x, float y) { int i = (int)(x / C), j = (int)(y / C); return i < 0 || j < 0 || i >= GW || j >= GH || g[j * GW + i]; }
        void Block(float x, float yBase, float half, float h)
        {
            for (float y = yBase - h; y <= yBase; y += 6) for (float xx = x - half; xx <= x + half; xx += 6) Set(taken, xx, y);
        }

        /// <summary>The land a point belongs to, with a wandering border.</summary>
        public Region RegionAt(float x, float y)
        {
            float wx = x + 40f * nz.Fbm(x / 170f, y / 170f, 2), wy = y + 40f * nz.Fbm(x / 170f + 31f, y / 170f - 12f, 2);
            int best = 1; float v = -1;
            for (int r = 1; r < Layers.Regions; r++) { float a = l.Weight[r].Bilinear(wx / 8f, wy / 8f); if (a > v) { v = a; best = r; } }
            return (Region)best;
        }
        float Dry(float x, float y) => shore.Bilinear(x, y);

        public List<Mark> Place()
        {
            Mountains();
            HillsAndDunes();
            Forests();
            Ground();
            marks.Sort((a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));
            return marks;
        }

        void Add(Kind k, Region r, float x, float y, float ww, float h, Ink.Col c = default) => marks.Add(new Mark { K = k, R = r, X = x, Y = y, W = ww, H = h, C = c, Seed = rng.Next() });

        // ---------------------------------------------------------------- ranges
        public readonly List<(float x, float y, float r)> Massif = new();       // for the tint under the ranges

        public int Volcanoes;

        /// <summary>The clearest calderas of the relief in the ash land: a rim that stands above both its inside and the country around it.</summary>
        List<V2> Calderas(int count)
        {
            var h = w.Height.Downsample(4).Blur(1, 1);
            var found = new List<(float s, V2 p)>();
            float Around(float x, float y, float r, bool least)
            {
                float sum = 0, min = 1e9f;
                for (int i = 0; i < 16; i++) { float v = h.Bilinear((x + r * MathF.Cos(i * 0.3927f)) / 4f, (y + r * MathF.Sin(i * 0.3927f)) / 4f); sum += v; min = MathF.Min(min, v); }
                return least ? min : sum / 16;
            }
            for (float y = 60; y < Cfg.H - 60; y += 4)
                for (float x = 60; x < Cfg.W - 60; x += 4)
                {
                    if (l.At(Region.Ash, x, y) < 0.8f || Dry(x, y) < 95 || Dry(x, y - 130) < 10) continue;
                    float rim = Around(x, y, 13, false), dip = Around(x, y, 13, true) - Around(x, y, 6, false), rise = rim - Around(x, y, 46, false);
                    if (dip > 0 && rise > 120) found.Add((dip + 0.25f * rise, new V2(x, y)));
                }
            var res = new List<V2>();
            foreach (var (_, p) in found.OrderByDescending(f => f.s))
                if (res.Count < count && res.All(q => MathF.Abs(q.X - p.X) > 230 || MathF.Abs(q.Y - p.Y) > 200)) res.Add(p);
            foreach (var p in res) Log.Info($"  volcano at {p.X:F0}, {p.Y:F0}");
            return res;
        }

        void Mountains()
        {
            var all = new List<(float x, float y, float w, float h)>();
            bool Free(float x, float y, float ww, float h, float kx, float ky)
            {
                foreach (var o in all)
                {
                    float dx = (x - o.x) / (kx * (ww + o.w) * 0.5f), dy = (y - o.y) / (ky * (h + o.h) * 0.5f);
                    if (dx * dx + dy * dy < 1) return false;
                }
                return true;
            }
            bool Oasis(float x, float y, float ww, float h) => l.Landmarks.Any(m => m.Kind == "oasis" && MathF.Abs(m.X - x) < 70 + ww * 0.4f && y > m.Y - 60 && y - h < m.Y + 40);
            void Peak(float x, float y, float ww, float h, float t)
            {
                var r = RegionAt(x, y - h * 0.3f);
                float roll = rng.F();
                Kind k = Kind.Peak;
                if (r == Region.Desert && roll < 0.6f && h > 62 && !marks.Any(m => m.K == Kind.Mesa && MathF.Abs(m.X - x) < 0.62f * (m.W + ww) && MathF.Abs(m.Y - y) < 0.8f * (m.H + h) * 0.7f)) { k = Kind.Mesa; ww *= 1.15f; h *= 0.72f; }
                else if (r is Region.Desert or Region.Steppe) { h *= 0.9f; ww *= 1.06f; }
                all.Add((x, y, ww, h));
                Add(k, r, x, y, ww, h);
                Massif.Add((x, y - 0.25f * h, ww * 0.75f));
                // the body, narrower towards the top, is closed to everything else
                for (float v = 0; v < 0.95f; v += 0.08f) for (float u = -1; u <= 1; u += 0.12f) Set(taken, x + u * ww * 0.5f * (1 - v), y - v * h);
            }
            // the smoking mountains first: they keep their place free
            foreach (var c in Calderas(2))
            {
                const float ww = 194, h = 130; float x = c.X, y = c.Y + 0.62f * h;
                all.Add((x, y - 6, ww * 1.25f, h * 1.5f)); Add(Kind.Volcano, Region.Ash, x, y, ww, h); Massif.Add((x, y - 0.25f * h, ww * 0.8f)); Volcanoes++;
                Block(x, y + 8, ww * 0.52f, h * 0.55f); Block(x, y - h * 0.4f, ww * 0.3f, h * 0.75f); Block(x + 0.25f * h, y - h, 0.42f * h, 0.95f * h);
            }
            foreach (var range in l.Ranges)
            {
                var pts = range.Pts.Select(p => new V2(p.x, p.y)).ToArray();
                var buf = new V2[400]; int n = Ink.Spline(pts, buf, false, 7f);
                float len = 0; var s = new float[n];
                for (int i = 1; i < n; i++) { len += (buf[i] - buf[i - 1]).Len; s[i] = len; }
                // the main row: the biggest in the middle, small at both ends
                V2 last = new(-1e6f, 0); float lw = 1, lh = 1;
                for (int i = 0; i < n; i++)
                {
                    float t = s[i] / len, env = MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * (0.04f + 0.92f * t))), 0.6f);
                    float h = 158f * MathF.Min(1.08f, range.Height) * (0.42f + 0.58f * env) * rng.R(0.82f, 1.12f), ww = h * rng.R(1.0f, 1.28f);
                    float x = buf[i].X + rng.R(-7, 7), y = buf[i].Y + 0.36f * h;
                    float dx = (x - last.X) / (0.56f * 0.5f * (ww + lw)), dy = (y - last.Y) / (0.46f * 0.5f * (h + lh));
                    if (dx * dx + dy * dy < 1 || Dry(x, y - 4) < 8 || Dry(x - ww * 0.4f, y) < 2 || Dry(x + ww * 0.4f, y) < 2) continue;
                    if (!Free(x, y, ww, h, 0.45f, 0.3f) || Oasis(x, y, ww, h)) continue;
                    Peak(x, y, ww, h, t); last = new(x, y); lw = ww; lh = h;
                }
                // lower ones on both sides, wider where the range is wide
                int tries = (int)(len / 5f * range.Width);
                for (int j = 0; j < tries; j++)
                {
                    int i = rng.I(1, n - 2); float t = s[i] / len, env = MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * (0.03f + 0.94f * t))), 0.6f);
                    float o = rng.R(-1, 1), side = o * 96f * range.Width;
                    V2 nrm = (buf[Math.Min(n - 1, i + 2)] - buf[Math.Max(0, i - 2)]).Normal;
                    float core = range.Width > 1.2f ? MathF.Max(0, MathF.Abs(o) - 0.45f) / 0.55f : MathF.Abs(o);
                    float h = 132f * MathF.Min(1.08f, range.Height) * (0.42f + 0.5f * env) * (1f - 0.55f * core) * rng.R(0.8f, 1.1f), ww = h * rng.R(1.05f, 1.4f);
                    float x = buf[i].X + nrm.X * side, y = buf[i].Y + nrm.Y * side + 0.36f * h;
                    if (h < 34 || Dry(x, y - 4) < 14 || Dry(x - ww * 0.4f, y) < 4 || Dry(x + ww * 0.4f, y) < 4) continue;
                    if (Get(wet, x, y - 0.2f * h) || Get(wet, x - ww * 0.3f, y) || Get(wet, x + ww * 0.3f, y)) continue;
                    if (!Free(x, y, ww, h, 0.62f, 0.5f) || Oasis(x, y, ww, h)) continue;
                    Peak(x, y, ww, h, t);
                }
            }
        }

        // ---------------------------------------------------------------- hills and dunes

        static Ink.Col HillTint(Region r) => r switch
        {
            Region.Snow or Region.TundraIsles => new(250, 252, 252),
            Region.Steppe => new(236, 222, 150), Region.Desert => new(248, 222, 152),
            Region.Ash or Region.DarkLand or Region.CraterIsle => new(168, 158, 152),
            _ => new(214, 220, 158),
        };

        bool Open(float x, float y, float half, float h, float inland)
        {
            if (Dry(x, y) < inland || Dry(x - half, y) < inland * 0.6f || Dry(x + half, y) < inland * 0.6f || Dry(x, y - h) < inland * 0.6f) return false;
            for (float u = -1; u <= 1.01f; u += 0.5f)
                for (float v = 0; v <= 1.01f; v += 0.5f)
                    if (Get(taken, x + u * half, y - v * h) || Get(wet, x + u * half, y - v * h)) return false;
            return true;
        }

        bool TryHill(float x, float y, float ww, float h, bool block = true)
        {
            if (!Open(x, y, ww * 0.5f, h, 12)) return false;
            var r = RegionAt(x, y);
            Add(r == Region.Desert ? Kind.Dune : Kind.Hill, r, x, y, r == Region.Desert ? ww * 1.3f : ww, r == Region.Desert ? h * 1.1f : h, HillTint(r));
            if (block) Block(x, y - 1, ww * 0.42f, h * 0.7f);
            return true;
        }

        void HillsAndDunes()
        {
            // the drawn hills: a bigger one with one or two at its side
            foreach (var (hx, hy) in l.Hills)
            {
                TryHill(hx, hy + 12, rng.R(84, 104), rng.R(30, 38));
                TryHill(hx + rng.R(52, 74), hy + 12 + rng.R(12, 20), rng.R(60, 76), rng.R(21, 27));
                if (rng.P(0.6f)) TryHill(hx - rng.R(56, 76), hy + 12 + rng.R(10, 24), rng.R(50, 66), rng.R(17, 23));
            }
            // dune fields in the desert, in long loose rows
            for (int gy = 0; gy < Cfg.H / 62; gy++)
                for (int gx = 0; gx < Cfg.W / 150; gx++)
                {
                    float x = (gx + 0.5f * (gy % 2) + 0.7f * nz.Rand(gx, gy + 77)) * 150, y = (gy + 0.8f * nz.Rand(gx + 77, gy)) * 62;
                    if (y >= Cfg.H || x >= Cfg.W || l.At(Region.Desert, x, y) < 0.72f) continue;
                    float field = nz.Fbm(x / 420f + 3, y / 260f, 3);
                    if (field < 0.02f) continue;
                    float s = 0.75f + 0.5f * M.Smooth(0.02f, 0.4f, field) + 0.15f * nz.Rand(gx, gy);
                    if (!Open(x, y, 62 * s, 34 * s, 16)) continue;
                    Add(Kind.Dune, Region.Desert, x, y, 124 * s * rng.R(0.85f, 1.35f), 32 * s * rng.R(0.75f, 1.15f)); Block(x, y - 1, 52 * s, 24 * s);
                }
            // low hills where the land rises, beside the ranges
            var up = w.Height.Downsample(8).GaussBlur(3f);
            for (int gy = 0; gy < Cfg.H / 64; gy++)
                for (int gx = 0; gx < Cfg.W / 104; gx++)
                {
                    float x = (gx + 0.1f + 0.8f * nz.Rand(gx - 9, gy + 7)) * 104, y = (gy + 0.1f + 0.8f * nz.Rand(gx + 17, gy - 90)) * 64;
                    if (y >= Cfg.H || Dry(x, y) < 20 || l.At(Region.Desert, x, y) > 0.4f) continue;
                    if (nz.Rand(gx + 5, gy + 5) > 0.5f * M.Smooth(200f, 600f, up.Bilinear(x / 8f, y / 8f)) || l.ForestAt(x, y) > 0.2f) continue;
                    TryHill(x, y, 50 + 34 * nz.Rand(gx, gy), 17 + 13 * nz.Rand(gx, gy));
                }
        }

        // ---------------------------------------------------------------- trees

        static Ink.Col Mix(Ink.Col a, Ink.Col b, float t) => new(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t);

        void Tree(Region r, float x, float y, float v)
        {
            float f = rng.F(), size = rng.R(0.86f, 1.14f);
            switch (r)
            {
                case Region.Snow or Region.TundraIsles:
                    Add(Kind.SnowFir, r, x, y, 26, 46 * size, Mix(new(238, 244, 246), new(204, 222, 228), f)); break;
                case Region.Ash:
                    Add(Kind.Dead, r, x, y, 34, 44 * size, new(44, 36, 36)); break;
                case Region.DarkLand:
                    // nearly black firs shoulder to shoulder, dead ones pale as bone between them
                    if (f < 0.6f) Add(Kind.Fir, r, x, y, 28, 58 * size, Mix(new(50, 46, 44), new(76, 66, 56), rng.F()));
                    else if (f < 0.84f) Add(Kind.Snag, r, x, y, 26, 60 * size, Mix(new(132, 114, 94), new(98, 82, 70), rng.F()));
                    else Add(Kind.Dead, r, x, y, 34, 50 * size, Mix(new(138, 120, 98), new(104, 86, 74), rng.F()));
                    break;
                case Region.CraterIsle:
                    if (f < 0.5f) Add(Kind.Dead, r, x, y, 30, 38 * size, new(60, 48, 42)); break;
                case Region.Steppe:
                    if (f < 0.72f) Add(Kind.Acacia, r, x, y, 42, 37 * size, Mix(new(160, 164, 82), new(186, 172, 86), rng.F()));
                    else Add(Kind.Broadleaf, r, x, y, 32, 32 * size, Mix(new(160, 164, 84), new(178, 164, 82), rng.F()));
                    break;
                case Region.Desert:
                    if (f < 0.5f) Add(Kind.Acacia, r, x, y, 40, 34 * size, new(170, 160, 86)); break;
                default:
                    // firs keep together, more of them in the north; leafy woods between, with a warm crown here and there
                    float fir = nz.Fbm(x / 210f + 9, y / 210f, 2) + 0.55f * (1500f - y) / 1500f + 0.34f * (v - 0.5f);
                    if (fir + rng.R(-0.12f, 0.12f) > 0.2f) Add(Kind.Fir, r, x, y, 25, 47 * size, Mix(new(96, 128, 90), new(120, 146, 98), f));
                    else Add(Kind.Broadleaf, r, x, y, 34, 39 * size, f > 0.975f ? new(186, 172, 96) : Mix(new(122, 154, 82), new(160, 178, 98), f));
                    break;
            }
        }

        void Forests()
        {
            foreach (var m in l.Landmarks)
            {
                if (m.Kind != "oasis") continue;
                int k = 0;
                for (int i = 0; i < 60 && k < 11; i++)
                {
                    float a = rng.R(0, 6.283f), d = rng.R(22, 56), x = m.X + MathF.Cos(a) * d * 1.25f, y = m.Y + MathF.Sin(a) * d * 0.8f + 8;
                    if (Dry(x, y) < 5 || y > m.Y + 10 && MathF.Abs(x - m.X) < 28) continue;
                    bool near = false; foreach (var o in marks) if (o.K == Kind.Palm && MathF.Abs(o.X - x) < 15 && MathF.Abs(o.Y - y) < 9) near = true;
                    if (near) continue;
                    Add(Kind.Palm, Region.Desert, x, y, 40, rng.R(36, 48)); k++;
                }
            }
            const float SX = 25, SY = 17;
            for (int gy = 0; gy < Cfg.H / SY; gy++)
                for (int gx = 0; gx < Cfg.W / SX; gx++)
                {
                    float x = (gx + 0.5f * (gy & 1) + 0.6f * (nz.Rand(gx, gy) - 0.5f)) * SX, y = (gy + 0.7f * (nz.Rand(gx + 3000, gy) - 0.5f)) * SY;
                    if (x < Border + 12 || x > Cfg.W - Border - 12 || y < Border + 45 || y > Cfg.H - Border - 4) continue;
                    if (Dry(x, y) < 9 || Dry(x, y - 26) < 3) continue;
                    if (Get(taken, x, y) || Get(taken, x - 10, y - 8) || Get(taken, x + 10, y - 8) || Get(wet, x, y) || Get(wet, x, y - 14)) continue;
                    var r = RegionAt(x, y);
                    float f = l.ForestAt(x, y), c = nz.Rand(gx - 500, gy + 40), v = nz.Rand(gx + 41, gy - 8);
                    if (r == Region.DarkLand)
                    {
float wood = DarkWood(x, y, nz);
                        if (c < (wood > 0 ? 0.98f : wood > -34 ? 0.1f : 0f)) Tree(r, x, y, v);
                        continue;
                    }
                    float keep = r switch { Region.Ash => 0.52f, Region.Steppe => 0.5f, Region.Desert => 0.4f, _ => 0.97f };
                    if (f > 0.34f + 0.3f * v) { if (c < keep) Tree(r, x, y, v); }
                    else if (c < (r switch { Region.Temperate => 0.011f, Region.Steppe => 0.014f, Region.Ash => 0.012f, Region.Snow => 0.008f, Region.CraterIsle => 0.02f, _ => 0.002f }) * (f > 0.05f ? 5 : 1))
                        Tree(r, x, y, v);
                }
        }

        // ---------------------------------------------------------------- grass, cracks, wind lines

        void Ground()
        {
            const float S = 58;
            for (int gy = 0; gy < Cfg.H / S; gy++)
                for (int gx = 0; gx < Cfg.W / S; gx++)
                {
                    float x = (gx + nz.Rand(gx + 61, gy)) * S, y = (gy + nz.Rand(gx, gy + 61)) * S, c = nz.Rand(gx - 61, gy - 61);
                    if (x < Border + 20 || x > Cfg.W - Border - 20 || y < Border + 20 || y > Cfg.H - Border - 20) continue;
                    if (Dry(x, y) < 12 || Get(taken, x, y) || Get(wet, x, y)) continue;
                    var r = RegionAt(x, y);
                    if (r != Region.DarkLand && l.ForestAt(x, y) > 0.25f) continue;
                    switch (r)
                    {
                        case Region.Steppe: if (c < 0.5f) Add(Kind.Grass, r, x, y, 14, 15, new(128, 108, 44)); break;
                        case Region.Temperate: if (c < 0.2f) Add(Kind.Grass, r, x, y, 12, 12, new(92, 116, 58)); break;
                        case Region.Desert: if (c < 0.34f) Add(Kind.Ripple, r, x, y, 40 + 34 * nz.Rand(gx, gy), 8); break;
                        case Region.Ash or Region.DarkLand: if (c < 0.3f) Add(Kind.Crack, r, x, y, 26, 8, new(44, 36, 38)); break;
                        case Region.TundraIsles: if (c < 0.22f) Add(Kind.Grass, r, x, y, 12, 11, new(130, 126, 108)); break;
                        case Region.CraterIsle: if (c < 0.22f) Add(Kind.Crack, r, x, y, 22, 8, new(96, 78, 64)); break;
                    }
                }
        }
    }
}
