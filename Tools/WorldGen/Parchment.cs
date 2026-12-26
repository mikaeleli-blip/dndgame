namespace WorldGen;

/// <summary>
/// The hand-drawn map that is shown when the camera is far away: watercolour and ink on old paper.
/// First the wash (land and sea colours, coast, water lines: ParchmentWash), then the rivers, then every sign from north to south
/// so the nearer ones stand in front (placed by ParchmentPlan, drawn by ParchmentSymbols), then the show pieces (ParchmentDecor),
/// last the paper itself with its stains and worn edges. Pen and brush are in ParchmentInk,
/// the calm coastline that all of it follows in ParchmentCoast.
/// </summary>
public static partial class Bake
{
    enum Kind : byte { Peak, Mesa, Volcano, Hill, Dune, Ripple, Grass, Crack, Broadleaf, Fir, SnowFir, Acacia, Dead, Snag, Palm }
    struct Mark { public Kind K; public Region R; public float X, Y, W, H; public uint Seed; public Ink.Col C; }

    public static void Parchment(World w, string outDir, int seed)
    {
        Log.Info("Baking: parchment map");
        int W = Cfg.W, H = Cfg.H;
        var nz = new Noise(seed + 777);
        var shore = PaperCoast(w);                               // km to the drawn coast: + on dry land, - in sea and lakes
        var shoreSoft = shore.Downsample(2).GaussBlur(4f);       // rounder, for the outer water lines
        Log.Info("  shore distances");

        var rivers = MapRivers(w, shore, nz);
        var plan = new Planner(w, shore, nz, rivers);
        var marks = plan.Place();
        Log.Info($"  {plan.Volcanoes} volcanoes, {rivers.Count} rivers, {marks.Count} signs");

        var pix = Wash(w, shore, shoreSoft, plan, nz);
        var bare = (byte[])pix.Clone();
        Log.Info("  wash");

        // several pens, each on its own columns of the sheet; all go through the same list, so the picture does not depend on their number
        int pens = Math.Clamp(Environment.ProcessorCount * 2, 2, 16);
        Parallel.For(0, pens, p =>
        {
            var ink = new Ink(pix, bare, W, H, W * p / pens, W * (p + 1) / pens);
            foreach (var r in rivers) DrawRiver(ink, r);
            Crater(ink, w, shore);
            Cliffs(ink, w, shore);
            foreach (var m in marks)
            {
                float reach = MathF.Max(m.W, m.H) * 1.3f + 4;
                if (m.X + reach >= ink.X0 && m.X - reach <= ink.X1) Draw(ink, m);
            }
            Showpieces(ink, w, shore, nz);
        });
        Log.Info("  signs drawn");
        Paper(pix, nz);
        File.WriteAllBytes(Path.Combine(outDir, "parchment.rgb"), pix);
        Log.Info("  parchment done");
    }

    static void Draw(Ink k, in Mark m)
    {
        switch (m.K)
        {
            case Kind.Peak: Sign.Peak(k, m.X, m.Y, m.W, m.H, RockOf(m.R), m.Seed); break;
            case Kind.Mesa: Sign.Mesa(k, m.X, m.Y, m.W, m.H, Sign.Dry, m.Seed); break;
            case Kind.Volcano: Sign.Volcano(k, m.X, m.Y, m.W, m.H, Sign.Basalt, true, m.Seed); break;
            case Kind.Hill: Sign.Hill(k, m.X, m.Y, m.W, m.H, RockOf(m.R), m.C, m.Seed); break;
            case Kind.Dune: Sign.Dune(k, m.X, m.Y, m.W, m.H, m.Seed); break;
            case Kind.Ripple: Sign.Ripple(k, m.X, m.Y, m.W, m.Seed); break;
            case Kind.Grass: Sign.Grass(k, m.X, m.Y, m.H, m.C, m.Seed); break;
            case Kind.Crack: Sign.Crack(k, m.X, m.Y, m.W, m.C, m.Seed); break;
            case Kind.Broadleaf: Sign.Broadleaf(k, m.X, m.Y, m.H, m.C, m.Seed); break;
            case Kind.Fir: Sign.Fir(k, m.X, m.Y, m.H, m.C, false, m.Seed); break;
            case Kind.SnowFir: Sign.Fir(k, m.X, m.Y, m.H, m.C, true, m.Seed); break;
            case Kind.Acacia: Sign.Acacia(k, m.X, m.Y, m.H, m.C, m.Seed); break;
            case Kind.Dead: Sign.Dead(k, m.X, m.Y, m.H, m.C, m.Seed); break;
            case Kind.Snag: Sign.Snag(k, m.X, m.Y, m.H, m.C, m.Seed); break;
            case Kind.Palm: Sign.Palm(k, m.X, m.Y, m.H, m.Seed); break;
        }
    }

    static Sign.Rock RockOf(Region r) => r switch
    {
        Region.Snow or Region.TundraIsles => Sign.Snowy,
        Region.Ash or Region.DarkLand or Region.CraterIsle => Sign.Basalt,
        Region.Steppe or Region.Desert => Sign.Dry,
        _ => Sign.Stone,
    };

    // ==================================================================== rivers

    sealed class MapRiver { public V2[] P; public float[] W; public int Dry; public bool Side; }       // Dry: points up to the shore

    /// <summary>The rivers of the drawing (along the real river of the world where it runs close by), and a few long side rivers.</summary>
    static List<MapRiver> MapRivers(World w, Grid shore, Noise nz)
    {
        var res = new List<MapRiver>();
        int id = 0;
        foreach (var l in w.Layers.RiverLines)
        {
            id++;
            var guide = l.Pts.Select(p => new V2(p.x, p.y)).ToArray();
            var path = RealCourse(w, guide) ?? Wander(guide, nz, id);
            // it ends where the open water begins; if it stops short, on to the water, so the mouth is open
            for (int i = path.Count / 2; i < path.Count; i++) if (shore.Bilinear(path[i].X, path[i].Y) <= -3) { path.RemoveRange(i + 1, path.Count - i - 1); break; }
            for (int i = 0; i < 90 && shore.Bilinear(path[^1].X, path[^1].Y) > -3; i++)
            {
                V2 b = path[^1], d = b - path[Math.Max(0, path.Count - 8)];
                V2 g = new(shore.Bilinear(b.X - 8, b.Y) - shore.Bilinear(b.X + 8, b.Y), shore.Bilinear(b.X, b.Y - 8) - shore.Bilinear(b.X, b.Y + 8));     // the short way to the water
                d = d * (0.8f / (d.Len + 1e-5f)) + g * (1f / (g.Len + 1e-5f)); path.Add(b + d * (4f / (d.Len + 1e-5f)));
            }
            var river = Taper(path, 3.6f, 9f + 5f * l.Size);
            while (river.Dry > 2 && (path[river.Dry - 1] - path[^1]).Len < 9f) river.Dry--;
            res.Add(river);
        }
        // side rivers: long, strong, and they must end in a drawn river or in water
        int side = 0;
        foreach (var r in w.RiverList.Where(r => r.X.Count > 110).OrderByDescending(r => r.Q[^1]))
        {
            if (side >= 5) break;
            int n = r.X.Count, from = 0;
            while (from < n - 1 && r.Q[from] < 160f) from++;
            if (n - from < 110 || r.Q[^1] < 400f) continue;
            V2 end = new(r.X[^1], r.Y[^1]);
            bool toWater = shore.Bilinear(end.X, end.Y) < 4f;
            float dEnd = 1e9f, dMid = 1e9f;
            foreach (var o in res)
                foreach (var p in o.P)
                {
                    dEnd = MathF.Min(dEnd, (p - end).Len);
                    for (int k = 0; k < 4; k++) { int j = from + (n - 1 - from) * k / 5; dMid = MathF.Min(dMid, (p - new V2(r.X[j], r.Y[j])).Len); }
                }
            if (!(toWater || dEnd < 14f) || dMid < 170f || toWater && dEnd < 300f) continue;
            var path = new List<V2>();
            for (int i = from; i < n; i++) path.Add(new V2(r.X[i], r.Y[i]));
            path = Smooth(path, 60);
            // a good side river has some length and bends; the rest would only look like scratches
            float len = 0; for (int i = 1; i < path.Count; i++) len += (path[i] - path[i - 1]).Len;
            if (len < 330f || (path[^1] - path[0]).Len > 0.84f * len) continue;
            int wood = 0; foreach (var p in path) if (w.Layers.ForestAt(p.X, p.Y) > 0.3f) wood++;
            if (wood > 0.4f * path.Count || end.Y < 700) continue;             // it would cut a wood in two; the north keeps to its drawn rivers
            var sr = Taper(path, 1.2f, 4.2f); sr.Side = true; res.Insert(0, sr); side++;
        }
        return res;
    }

    /// <summary>The course of a real river that follows the drawn line, or null.</summary>
    static List<V2> RealCourse(World w, V2[] guide)
    {
        Span<V2> buf = stackalloc V2[256]; int n = Ink.Spline(guide, buf, false, 12f);
        River best = null; float bestHit = 0.72f;
        foreach (var r in w.RiverList)
        {
            if (r.X.Count < 40) continue;
            int hit = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < r.X.Count; j += 3)
                    if (MathF.Abs(r.X[j] - buf[i].X) < 26 && MathF.Abs(r.Y[j] - buf[i].Y) < 26) { hit++; break; }
            if (hit / (float)n > bestHit) { bestHit = hit / (float)n; best = r; }
        }
        if (best == null) return null;
        int a = Near(best, guide[0]), b = Near(best, guide[^1]), end = best.X.Count - 1;
        if ((new V2(best.X[end], best.Y[end]) - guide[^1]).Len < 90) b = end;
        if (b - a < 20) return null;
        var p = new List<V2>();
        for (int i = a; i <= b; i++) p.Add(new V2(best.X[i], best.Y[i]));
        return Smooth(p, 90);           // the tight meanders of the terrain would look like a worm at this width

        static int Near(River r, V2 p)
        {
            int k = 0; float d = 1e9f;
            for (int i = 0; i < r.X.Count; i++) { float e = (new V2(r.X[i], r.Y[i]) - p).Len; if (e < d) { d = e; k = i; } }
            return k;
        }
    }

    static List<V2> Smooth(List<V2> p, int times)
    {
        for (; times > 0; times--)
        {
            var q = new List<V2>(p);
            for (int i = 1; i < p.Count - 1; i++) q[i] = (p[i - 1] + p[i] * 2f + p[i + 1]) * 0.25f;
            p = q;
        }
        return p;
    }

    /// <summary>Gives the few points of a drawn line the bends of a river.</summary>
    static List<V2> Wander(V2[] guide, Noise nz, int id)
    {
        Span<V2> buf = stackalloc V2[256]; int n = Ink.Spline(guide, buf, false, 5f);
        var res = new List<V2>(); float s = 0;
        for (int i = 0; i < n; i++)
        {
            V2 d = buf[Math.Min(n - 1, i + 2)] - buf[Math.Max(0, i - 2)];
            if (i > 0) s += (buf[i] - buf[i - 1]).Len;
            float ease = MathF.Min(1, MathF.Min(i, n - 1 - i) / 8f);
            res.Add(buf[i] + d.Normal * (ease * (15f * nz.Perlin(s / 58f, id * 7.3f) + 6f * nz.Perlin(s / 21f, id * 3.1f + 50))));
        }
        return res;
    }

    static MapRiver Taper(List<V2> p, float w0, float w1)
    {
        var w = new float[p.Count];
        for (int i = 0; i < w.Length; i++) { float t = i / (w.Length - 1f); w[i] = (w0 + (w1 - w0) * MathF.Pow(t, 0.8f)) * (1 + 0.07f * MathF.Sin(i * 0.31f)); }
        return new MapRiver { P = p.ToArray(), W = w, Dry = w.Length };
    }

    static void DrawRiver(Ink k, MapRiver r)
    {
        // piece by piece, a long river has a big box around it. The ink edge over the whole length first, then the water
        const int L = 24;
        Span<float> w = stackalloc float[L + 1];
        for (int pass = 0; pass < 2; pass++)
            for (int a = 0, end = pass == 0 ? r.Dry : r.P.Length; a < end - 1; a += L)
            {
                int n = Math.Min(L + 1, end - a);
                for (int i = 0; i < n; i++) w[i] = pass == 0 ? r.W[a + i] : MathF.Max(0, r.W[a + i] - 3.7f);
                k.Line(r.P.AsSpan(a, n), w[..n], pass == 0 ? (r.Side ? new(78, 112, 128) : new(34, 62, 92)) : new(108, 164, 192));
            }
    }

    // ==================================================================== crater, cliffs, show pieces

    static void Crater(Ink k, World w, Grid shore)
    {
        var c = w.Layers.Landmarks.FirstOrDefault(l => l.Kind == "volcano-crater");
        if (c == null) return;
        var r = new Rng(4711); var ink = Sign.Basalt.Ink;
        Span<V2> q = stackalloc V2[3];
        V2 On(float a, float rr) => new(c.X + MathF.Cos(a) * rr, c.Y + MathF.Sin(a) * rr);
        // the outer shore of the ring in every direction, seen from the middle of its water
        float Lip(float a)
        {
            for (float t = c.RingRadius; t < c.RingRadius + 45; t += 1) { V2 p = On(a, t); if (shore.Bilinear(p.X, p.Y) > 6) return t; }
            return c.RingRadius + 21;
        }
        for (float a = 0; a < 6.283f; a += 0.07f)       // a soft glaze on the side away from the light
        {
            float dark = M.Smooth(-0.1f, 0.9f, (MathF.Cos(a) + MathF.Sin(a)) * 0.7f); if (dark < 0.05f) continue;
            for (int j = 0; j < 5; j++) { q[0] = On(a, Lip(a) + 5); q[1] = On(a, Lip(a) + 21 + 13 * j); if (shore.Bilinear(q[1].X, q[1].Y) > 6) k.Stroke(q[..2], 9, 10, 5, new(196, 172, 148), 0.16f * dark, Ink.Mode.Multiply); }
        }
        // the outer wall of the ring: strokes that run down and away from the water, long and dense in the shade
        for (int ring = 0; ring < 3; ring++)
            for (float a = 0; a < 6.283f; a += r.R(0.035f, 0.065f) / (1 + 0.3f * ring))
            {
                float dark = M.Smooth(-0.9f, 0.9f, (MathF.Cos(a) + MathF.Sin(a)) * 0.7f);
                float r0 = Lip(a) + 4 + ring * 24 + r.R(-7, 7), l = (20 + 26 * dark) * r.R(0.7f, 1.2f), da = r.R(-0.03f, 0.03f);
                bool skip = r.P(0.55f - 0.5f * dark + 0.12f * ring);
                q[0] = On(a, r0); q[1] = On(a + da * 0.5f, r0 + l * 0.5f); q[2] = On(a + da, r0 + l);
                if (skip || shore.Bilinear(q[0].X, q[0].Y) < 6 || shore.Bilinear(q[2].X, q[2].Y) < 8) continue;
                k.Stroke(q, 1.4f + 1.6f * dark, 1.3f + 0.8f * dark, 0.4f, ink, 0.8f);
            }
        // the crest, a jagged line just outside the water
        V2 last = default; bool has = false;
        for (int i = 0; i <= 120; i++)
        {
            V2 p = On(i / 120f * 6.283f, Lip(i / 120f * 6.283f) + 2.5f + (i % 2 == 0 ? 2.5f : -2.5f) * r.R(0.3f, 1f));
            bool dry = shore.Bilinear(p.X, p.Y) > 5;
            if (dry && has) { q[0] = last; q[1] = p; k.Stroke(q[..2], 1.9f, 2.2f, 1.9f, ink, 0.85f, Ink.Mode.Paint, false); }
            last = p; has = dry;
        }
        float isle = Math.Clamp(shore.Bilinear(c.X, c.Y), 16, 40);       // the young cone fits its islet
        Sign.Volcano(k, c.X, c.Y + 0.6f * isle, 1.95f * isle, 1.65f * isle, Sign.Basalt, true, 99);
    }

    static void Cliffs(Ink k, World w, Grid shore)
    {
        Span<V2> q = stackalloc V2[3];
        foreach (var c in w.Layers.Landmarks)
        {
            if (c.Kind != "cliffs") continue;
            var done = new List<V2>(); var r = new Rng((uint)c.X);
            for (int y = (int)c.Y - 170; y < c.Y + 170; y += 2)
                for (int x = (int)c.X - 110; x < c.X + 110; x += 2)
                {
                    float s = shore.At(x, y);
                    if (s < 1f || s > 3.5f) continue;
                    V2 p = new(x, y); bool near = false;
                    foreach (var o in done) if ((o - p).Len < 7.5f) { near = true; break; }
                    if (near) continue;
                    V2 g = new(shore.At(x + 6, y) - shore.At(x - 6, y), shore.At(x, y + 6) - shore.At(x, y - 6)); float l = g.Len;
                    if (l < 4 || g.X > 0) continue;             // the cliffs face the strait in the east
                    done.Add(p); g = g * (1 / l); float len = r.R(13, 22);
                    q[0] = p + g * len; q[1] = p + g * (len * 0.5f) + new V2(0, 1); q[2] = p;
                    k.Stroke(q, 2.6f, 2f, 1.2f, Sign.Basalt.Ink, 0.9f);
                }
        }
    }

    static readonly V2 Rose = new(415, 3270);
    const float RoseR = 250;
    // kind: r = ship with striped sails, w = ship with plain sails, s = sea serpent
    static readonly (char kind, float x, float y, float s, int flip)[] Pieces =
    {
        ('s', 7560, 620, 470, -1), ('r', 6330, 3480, 215, 1), ('w', 3560, 3060, 190, -1), ('r', 640, 700, 200, 1), ('w', 6170, 1330, 170, 1),
    };

    static void Showpieces(Ink k, World w, Grid shore, Noise nz)
    {
        // little waves, far from every coast and from the other pieces
        for (int gy = 0; gy < Cfg.H / 120; gy++)
            for (int gx = 0; gx < Cfg.W / 190; gx++)
            {
                if (nz.Rand(gx + 70, gy - 31) > 0.5f) continue;
                float x = (gx + 0.15f + 0.7f * nz.Rand(gx, gy + 500)) * 190, y = (gy + 0.15f + 0.7f * nz.Rand(gx + 900, gy)) * 120;
                if (x < 120 || y < 120 || x > Cfg.W - 120 || y > Cfg.H - 120 || shore.Bilinear(x, y) > -95 || (new V2(x, y) - Rose).Len < RoseR * 1.2f) continue;
                bool taken = false; foreach (var p in Pieces) if (MathF.Abs(p.x - x) < p.s * 0.8f && y > p.y - p.s * 1.1f && y < p.y + p.s * 0.3f) taken = true;
                if (!taken) Sign.Wave(k, x, y, 34 + 14 * nz.Rand(gx, gy), new(58, 98, 114), 0.7f, (uint)(gx * 977 + gy * 31 + 5));
            }
        Decor.Compass(k, Rose.X, Rose.Y, RoseR);
        foreach (var p in Pieces)
            if (p.kind == 's') Decor.Serpent(k, p.x, p.y, p.s, p.flip, 7);
            else Decor.Ship(k, p.x, p.y, p.s, p.flip, p.kind == 'r', (uint)p.x);
        foreach (var l in w.Layers.Landmarks)
        {
            if (l.Kind != "town") continue;
            float Coast(float x) { float y = l.Y - 60; while (y < Cfg.H - 1 && shore.Bilinear(x, y) > 2) y++; return y; }
            float mid = MathF.Max(Coast(l.X - 24), Coast(l.X + 24)), quay = MathF.Min(MathF.Min(Coast(l.X - 60), Coast(l.X + 60)), mid) + 3;
            Decor.Town(k, l.X, quay, mid - quay);
        }
    }
}
