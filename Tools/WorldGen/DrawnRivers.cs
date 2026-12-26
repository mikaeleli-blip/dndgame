namespace WorldGen;

/// <summary>One of the big rivers of the drawing, as a finished course from its spring to a little way out at sea (or into the lake).</summary>
public sealed class DrawnRiver
{
    public string Id;
    public float Size;
    public bool FromLake, ToLake;
    public int LakeIn, LakeOut;          // lake ids it comes from / runs into (0 = none)
    public float[] X, Y, S;              // km, S = km from the spring
    public float MouthS;                 // S where it meets the drawn shore
    public float FullS;                  // S where the river has all its water (the head of the estuary, or the mouth)
    public float MouthQ;                 // m³/s
    /// <summary>Side arms of a delta: points and their share of the water.</summary>
    public List<((float x, float y)[] pts, float share)> Arms = new();
    public float Length => S[^1];
}

/// <summary>
/// The rivers of the drawing. Their courses follow the drawn lines with natural bends on top, valleys are pressed into the
/// relief along them, and the drainage is made to follow them, so that every other river joins in a natural way.
/// </summary>
public static class DrawnRivers
{
    enum Mouth { Plain, Delta, Estuary }
    static Mouth KindOf(string id) => id switch
    {
        "lake-outlet" or "central" or "east" or "east-arc-south" => Mouth.Delta,
        "great-steppe-river" or "north-east" or "west" or "north-west" => Mouth.Estuary,
        _ => Mouth.Plain,
    };

    static Coast tracedFor; static List<DrawnRiver> traced;

    /// <summary>The courses for this coast (worked out once).</summary>
    public static List<DrawnRiver> Of(Layers layers, Coast coast)
    {
        if (ReferenceEquals(tracedFor, coast)) return traced;
        var res = new List<DrawnRiver>();
        int k = 0;
        foreach (var line in layers.RiverLines) res.Add(Trace(line, layers, coast, 100 + 17 * k++));
        foreach (var r in res) Log.Info($"Drawn river {r.Id,-19} {r.MouthS,5:F0} km, {r.MouthQ,5:F0} m³/s");
        tracedFor = coast; traced = res;
        return res;
    }

    static float Sq(float v) => v * v;
    static float Dist(float ax, float ay, float bx, float by) => MathF.Sqrt(Sq(ax - bx) + Sq(ay - by));

    static (float gx, float gy) Inland(Coast c, float x, float y, float step)
    {
        float gx = c.Sdf.Bilinear(x + step, y) - c.Sdf.Bilinear(x - step, y), gy = c.Sdf.Bilinear(x, y + step) - c.Sdf.Bilinear(x, y - step);
        float l = MathF.Sqrt(gx * gx + gy * gy) + 1e-6f;
        return (gx / l, gy / l);
    }

    static (float x, float y, int id) NearestLake(Coast c, float x, float y, float within)
    {
        float best = within * within; (float, float, int) r = (x, y, 0);
        int R = (int)within;
        for (int j = Math.Max(0, (int)y - R); j <= Math.Min(Cfg.H - 1, (int)y + R); j++)
            for (int i = Math.Max(0, (int)x - R); i <= Math.Min(Cfg.W - 1, (int)x + R); i++)
            {
                int id = c.Lake[j * Cfg.W + i]; if (id == 0) continue;
                float d = Sq(i + 0.5f - x) + Sq(j + 0.5f - y);
                if (d < best) { best = d; r = (i + 0.5f, j + 0.5f, id); }
            }
        return r;
    }

    static int LakeAt(Coast c, float x, float y) => c.Lake[Math.Clamp((int)y, 0, Cfg.H - 1) * Cfg.W + Math.Clamp((int)x, 0, Cfg.W - 1)];

    static DrawnRiver Trace(RiverLine line, Layers layers, Coast coast, int seed)
    {
        var r = new DrawnRiver { Id = line.Id, Size = line.Size, FromLake = line.From == "lake", ToLake = line.To == "lake" };
        r.MouthQ = 9000f * MathF.Pow(line.Size / 1.4f, 2.1f);
        var p = line.Pts.ToList();

        // ---- the spring: inside the range it was drawn from, or a few km out in the lake
        if (r.FromLake)
        {
            var (lx, ly, id) = NearestLake(coast, p[0].x, p[0].y, 120);
            r.LakeIn = id;
            while (p.Count > 2 && LakeAt(coast, p[1].x, p[1].y) == id) p.RemoveAt(0);
            if (id != 0) p[0] = LakeAt(coast, p[0].x, p[0].y) == id ? p[0] : (lx, ly);
        }
        else
        {
            float best = 1e9f, cx = 0, cy = 0;
            foreach (var g in layers.Ranges)
                for (int k = 0; k + 1 < g.Pts.Length; k++)
                {
                    var (ax, ay) = g.Pts[k]; var (bx, by) = g.Pts[k + 1];
                    float vx = bx - ax, vy = by - ay, t = M.Clamp01(((p[0].x - ax) * vx + (p[0].y - ay) * vy) / (vx * vx + vy * vy));
                    float d = Dist(p[0].x, p[0].y, ax + vx * t, ay + vy * t);
                    if (d < best) { best = d; cx = ax + vx * t; cy = ay + vy * t; }
                }
            // stop just short of the crest line, so that the river starts on its own side of the mountains
            const float below = 13f;
            if (best > below + 6f) p.Insert(0, (cx + (p[0].x - cx) / best * below, cy + (p[0].y - cy) / best * below));
        }

        // ---- the mouth: the first shore the end of the line reaches
        if (r.ToLake)
        {
            var (lx, ly, id) = NearestLake(coast, p[^1].x, p[^1].y, 150);
            r.LakeOut = id;
            if (LakeAt(coast, p[^1].x, p[^1].y) == 0) p.Add((lx, ly));
        }
        else
        {
            while (p.Count > 2 && coast.Sdf.Bilinear(p[^2].x, p[^2].y) < 0) p.RemoveAt(p.Count - 1);
            var (x, y) = p[^1];
            float sd = coast.Sdf.Bilinear(x, y);
            if (sd > 0)
            {
                for (int k = 0; k < 200 && sd > -1f; k++) { var (gx, gy) = Inland(coast, x, y, 3f); x -= gx; y -= gy; sd = coast.Sdf.Bilinear(x, y); }
                if (Dist(x, y, p[^1].x, p[^1].y) > 14f) p.Add((x, y)); else p[^1] = (x, y);
            }
            else
            {
                float a = 0, b = 1; var (qx, qy) = p[^2];
                for (int k = 0; k < 20; k++) { float m = (a + b) / 2; if (coast.Sdf.Bilinear(qx + (x - qx) * m, qy + (y - qy) * m) > 0) a = m; else b = m; }
                p[^1] = (qx + (x - qx) * b, qy + (y - qy) * b);
            }
        }

        // ---- a round line through the points, kept off the shore until the mouth
        var (bx0, by0) = Curve.Spline(p, 1f);
        Curve.Smooth(bx0, by0, 9f);
        for (int pass = 0; pass < 3; pass++)
        {
            for (int i = 0; i < bx0.Length; i++)
            {
                float toEnd = bx0.Length - 1 - i, want = 16f * M.Smooth(12f, 60f, toEnd);
                float sd = coast.Sdf.Bilinear(bx0[i], by0[i]);
                if (sd < want) { var (gx, gy) = Inland(coast, bx0[i], by0[i], 6f); bx0[i] += gx * (want - sd); by0[i] += gy * (want - sd); }
            }
            Curve.Smooth(bx0, by0, 5f);
        }

        // ---- wandering and meanders
        var room = new float[bx0.Length];
        for (int i = 0; i < room.Length; i++) room[i] = M.Smooth(3f, 26f, coast.Sdf.Bilinear(bx0[i], by0[i])) * (r.FromLake ? M.Smooth(0f, 25f, i) : 0.35f + 0.65f * M.Smooth(0f, 60f, i));
        Curve.Wander(bx0, by0, room, 9f, seed);
        // an estuary is a long quiet reach
        if (!r.ToLake && KindOf(r.Id) == Mouth.Estuary) for (int i = 0; i < room.Length; i++) room[i] *= 0.12f + 0.88f * M.Smooth(45f, 95f, room.Length - 1 - i);
        var (mx, my) = Curve.Meander(bx0, by0, room, width: 0.9f + 0.6f * line.Size, belt: 5f + 6f * line.Size, steps: 300, seed + 1);
        var X = mx.ToList(); var Y = my.ToList();

        // ---- out to sea, so that a delta can grow along it
        r.MouthS = Curve.Along(X, Y)[^1];
        {
            int n = X.Count, back = Math.Min(n - 1, 12);
            float dx = X[^1] - X[n - 1 - back], dy = Y[^1] - Y[n - 1 - back], l = MathF.Sqrt(dx * dx + dy * dy) + 1e-6f; dx /= l; dy /= l;
            if (!r.ToLake) { var (gx, gy) = Inland(coast, X[^1], Y[^1], 8f); dx = 0.4f * dx - 0.6f * gx; dy = 0.4f * dy - 0.6f * gy; l = MathF.Sqrt(dx * dx + dy * dy) + 1e-6f; dx /= l; dy /= l; }
            for (int k = 0; k < (r.ToLake ? 6 : 34); k++) { X.Add(X[^1] + dx); Y.Add(Y[^1] + dy); }
        }
        r.X = X.ToArray(); r.Y = Y.ToArray();
        Curve.Resample(ref r.X, ref r.Y, 0.7f);
        r.S = Curve.Along(r.X, r.Y);
        r.FullS = !r.ToLake && KindOf(r.Id) == Mouth.Estuary ? r.MouthS - Reach(r.Size) : r.MouthS;
        if (!r.ToLake && KindOf(r.Id) == Mouth.Delta) AddArms(r, coast, seed);
        return r;
    }

    public static (float x, float y, float dx, float dy) At(DrawnRiver r, float s)
    {
        int i = Math.Clamp(Array.BinarySearch(r.S, s) is var b && b < 0 ? ~b : b, 1, r.S.Length - 1);
        float t = M.Clamp01((s - r.S[i - 1]) / MathF.Max(1e-5f, r.S[i] - r.S[i - 1]));
        int a = Math.Max(0, i - 6), e = Math.Min(r.S.Length - 1, i + 6);
        float dx = r.X[e] - r.X[a], dy = r.Y[e] - r.Y[a], l = MathF.Sqrt(dx * dx + dy * dy) + 1e-6f;
        return (M.Lerp(r.X[i - 1], r.X[i], t), M.Lerp(r.Y[i - 1], r.Y[i], t), dx / l, dy / l);
    }

    // ==================================================================== mouths

    /// <summary>How far an estuary reaches inland (km).</summary>
    static float Reach(float size) => 34f + 30f * size;

    static void AddArms(DrawnRiver r, Coast coast, int seed)
    {
        var nz = new Noise(seed + 5);
        float reach = 10f + 10f * r.Size;                       // how far the delta pushes the shore out
        (float back, float turn, float share)[] arms = { (28f * r.Size, 0.62f, 0.17f), (21f * r.Size, -0.66f, 0.14f), (9f * r.Size, 0.5f, 0.09f), (5f * r.Size, -0.55f, 0.06f) };
        foreach (var (back, turn, share) in arms)
        {
            var (x, y, dx, dy) = At(r, r.MouthS - back);
            var (ex, ey, _, _) = At(r, r.MouthS + 8f);
            float vx = ex - x, vy = ey - y, l = MathF.Sqrt(vx * vx + vy * vy) + 1e-6f; vx /= l; vy /= l;
            float ca = MathF.Cos(turn), sa = MathF.Sin(turn);
            float wx = vx * ca - vy * sa, wy = vx * sa + vy * ca, len = back + reach * 0.95f;
            var pts = new List<(float, float)> { (x, y) };
            for (float s = 1.2f; s < len + 6f; s += 1.2f)
            {
                float t = M.Smooth(0f, 9f, s);               // leave along the river, then turn away
                float px = M.Lerp(dx, wx, t), py = M.Lerp(dy, wy, t), pl = MathF.Sqrt(px * px + py * py);
                float bend = 1.1f * M.Smooth(6f, 20f, s) * nz.Fbm(s / 11f, turn * 9f, 2);
                float c = MathF.Cos(bend), q = MathF.Sin(bend); (px, py) = ((px * c - py * q) / pl, (px * q + py * c) / pl);
                x += px * 1.2f; y += py * 1.2f; pts.Add((x, y));
            }
            r.Arms.Add((pts.ToArray(), share));
        }
    }

    /// <summary>Opens estuaries and builds deltas in the coastline. Call after Coast.Build and before the relief.</summary>
    public static void OpenMouths(Layers layers, Coast coast)
    {
        var all = Of(layers, coast);
        var sdf = coast.Sdf;
        var nz = new Noise(909);
        // delta first: a low tongue of silt along every arm; then estuaries cut a funnel
        foreach (var r in all)
        {
            var kind = r.ToLake ? Mouth.Plain : KindOf(r.Id);
            float size = r.Size;
            if (kind == Mouth.Delta)
            {
                float reach = 10f + 10f * size;
                var (mx, my, _, _) = At(r, r.MouthS);
                var tongues = new List<(float x, float y, float rad)>();
                void Tongue(IEnumerable<(float x, float y)> pts, float to)
                {
                    float s = 0; (float x, float y)? last = null;
                    foreach (var (x, y) in pts)
                    {
                        if (last is var (lx, ly)) s += Dist(lx, ly, x, y);
                        last = (x, y);
                        if (s <= to) tongues.Add((x, y, M.Lerp(8f, 3.4f, M.Clamp01(s / to)) * (0.7f + 0.3f * size)));
                    }
                }
                Tongue(Range(r, r.MouthS - 14f, r.MouthS + reach).ToList(), 14f + reach);
                foreach (var (pts, _) in r.Arms) Tongue(pts, Curve.Along(pts.Select(q => q.x).ToList(), pts.Select(q => q.y).ToList())[^1] - 6f);
                int R = (int)(reach * 2.6f + 20f);
                for (int y = Math.Max(1, (int)my - R); y < Math.Min(Cfg.H - 1, my + R); y++)
                    for (int x = Math.Max(1, (int)mx - R); x < Math.Min(Cfg.W - 1, mx + R); x++)
                    {
                        float sum = 0;                          // soft union, so that the bays between the arms silt up a little
                        foreach (var (tx, ty, rad) in tongues) { float d = rad - Dist(x + 0.5f, y + 0.5f, tx, ty); if (d > -16f) sum += MathF.Exp(d / 2.6f); }
                        if (sum <= 0) continue;
                        float v = 2.6f * MathF.Log(sum) - 7.2f + 1.5f * nz.Fbm(x / 8f, y / 8f, 3);
                        int i = y * Cfg.W + x;
                        if (v > sdf.D[i]) Set(i, v);
                    }
            }
            else if (kind == Mouth.Estuary)
            {
                float L = Reach(size), wide = 3f + 3.8f * size;
                foreach (var (x, y, s) in Points(r, r.MouthS - L, r.MouthS + 6f))
                {
                    float t = M.Clamp01((s - r.MouthS + L) / L), half = 1.15f + wide * MathF.Pow(t, 1.6f);
                    int R = (int)(half + 9f);
                    for (int j = Math.Max(1, (int)y - R); j < Math.Min(Cfg.H - 1, y + R); j++)
                        for (int i = Math.Max(1, (int)x - R); i < Math.Min(Cfg.W - 1, x + R); i++)
                        {
                            int k = j * Cfg.W + i;
                            float v = Dist(i + 0.5f, j + 0.5f, x, y) - half * (1f + 0.4f * t * nz.Fbm(i / 8f, j / 8f, 3));
                            if (v < sdf.D[k] && coast.Lake[k] == 0) Set(k, v);
                        }
                }
            }
        }
        void Set(int i, float v) { sdf.D[i] = v; coast.Land[i] = (byte)(v > 0 ? 1 : 0); }
    }

    static IEnumerable<(float x, float y)> Range(DrawnRiver r, float s0, float s1) { foreach (var (x, y, _) in Points(r, s0, s1)) yield return (x, y); }
    static IEnumerable<(float x, float y, float s)> Points(DrawnRiver r, float s0, float s1) { for (int i = 0; i < r.S.Length; i++) if (r.S[i] >= s0 && r.S[i] <= s1) yield return (r.X[i], r.Y[i], r.S[i]); }

    // ==================================================================== valleys

    /// <summary>
    /// Presses a valley that always falls towards the mouth into the relief along every drawn river, and a basin round the lakes they
    /// use. Works at any resolution and only follows the heights it finds. warped = the grid is macro relief (see World.Warp),
    /// otherwise plain world km. Good places: before each StreamPower.Solve (rivers then erode their own valleys) and on the final heights.
    /// </summary>
    public static void Impose(Grid h, Coast coast, Layers layers, bool warped)
    {
        float km = (float)Cfg.W / h.W;
        var all = Of(layers, coast);

        // ---- lakes with a drawn river: a level surface a little above the sea, with the land rising gently from it
        var level = new Dictionary<int, float>();
        foreach (var r in all) if (r.LakeIn != 0) level[r.LakeIn] = 10f + 0.11f * r.MouthS;
        foreach (var r in all) if (r.LakeOut != 0 && !level.ContainsKey(r.LakeOut)) level[r.LakeOut] = 30f;
        const int f = 4; int lw = Cfg.W / f, lh = Cfg.H / f;
        foreach (var (id, lev) in level)
        {
            var inside = new bool[lw * lh];
            for (int i = 0; i < inside.Length; i++) inside[i] = coast.Lake[(i / lw * f + f / 2) * Cfg.W + i % lw * f + f / 2] == id;
            var away = Edt.DistanceTo(inside, lw, lh);
            Parallel.For(0, h.H, y =>
            {
                for (int x = 0; x < h.W; x++)
                {
                    float X = (x + 0.5f) * km, Y = (y + 0.5f) * km;
                    if (warped) (X, Y) = Unwarp(X, Y);
                    float d = away.Bilinear(X / f, Y / f) * f;
                    if (d > 60f) continue;
                    int i = y * h.W + x;
                    if (h.D[i] <= 0) continue;
                    if (d < 1f) { h.D[i] = lev; continue; }
                    float hi = lev + 1.5f + 1.2f * d + 0.05f * d * d, lo = lev + 1f + 0.12f * d;
                    float v = h.D[i] > hi ? M.Lerp(hi, h.D[i], M.Smooth(8f, 60f, d)) : h.D[i];
                    if (v < lo && coast.Sdf.Bilinear(X, Y) > 25f) v = M.Lerp(lo, v, M.Smooth(12f, 40f, d));
                    h.D[i] = v;
                }
            });
        }

        // ---- valleys
        var nz = new Noise(616);
        foreach (var r in all)
        {
            int n = r.S.Length;
            var gx = new float[n]; var gy = new float[n]; var bed = new float[n];
            for (int i = 0; i < n; i++)
            {
                float X = r.X[i], Y = r.Y[i];
                if (warped) { var (wx, wy) = World.Warp(X, Y); X += wx; Y += wy; }
                gx[i] = X / km; gy[i] = Y / km;
                bed[i] = MathF.Max(0f, h.Bilinear(gx[i], gy[i]));
            }
            Curve.Smooth1(bed, 6f / 0.7f);
            float low = r.FromLake ? level[r.LakeIn] : float.MaxValue, end = r.ToLake ? level.GetValueOrDefault(r.LakeOut, 30f) : 0.4f;
            for (int i = 0; i < n; i++)
            {
                float left = MathF.Max(0f, r.MouthS - r.S[i]);
                low = MathF.Min(low, bed[i]);
                bed[i] = MathF.Max(low, end + 0.03f * left);
                if (r.FromLake) bed[i] = MathF.Min(bed[i], M.Lerp(end, level[r.LakeIn], M.Clamp01(left / r.MouthS)));
            }
            // the nearest point of the river for every cell in reach, then each cell is lowered once
            float widest = 14f + 15f * r.Size; int edge = (int)(widest / km) + 2;
            int x0 = Math.Max(0, (int)gx.Min() - edge), x1 = Math.Min(h.W - 1, (int)gx.Max() + edge), y0 = Math.Max(0, (int)gy.Min() - edge), y1 = Math.Min(h.H - 1, (int)gy.Max() + edge);
            int bw = x1 - x0 + 1;
            var near = new float[bw * (y1 - y0 + 1)]; var who = new int[near.Length]; Array.Fill(near, float.MaxValue);
            for (int i = 0; i < n && r.S[i] <= r.MouthS + 2f; i += Math.Max(1, (int)(0.6f * km / 0.7f)))
            {
                int cx = (int)gx[i], cy = (int)gy[i];
                for (int y = Math.Max(y0, cy - edge); y <= Math.Min(y1, cy + edge); y++)
                    for (int x = Math.Max(x0, cx - edge); x <= Math.Min(x1, cx + edge); x++)
                    {
                        float d = Sq(x + 0.5f - gx[i]) + Sq(y + 0.5f - gy[i]); int k = (y - y0) * bw + x - x0;
                        if (d < near[k]) { near[k] = d; who[k] = i; }
                    }
            }
            Parallel.For(y0, y1 + 1, y =>
            {
                for (int x = x0; x <= x1; x++)
                {
                    int k = (y - y0) * bw + x - x0, c = y * h.W + x;
                    if (near[k] == float.MaxValue || h.D[c] <= 0) continue;
                    int i = who[k]; float d = MathF.Sqrt(near[k]) * km;
                    float grow = 0.35f + 0.65f * M.Smooth(0f, 0.5f, r.FromLake ? 1f : r.S[i] / r.MouthS);
                    float floor = (1.2f + 1.9f * r.Size) * grow * (1f + 1.3f * nz.Fbm(r.S[i] / 24f, r.Size * 9f, 2));
                    float reach = widest * grow * (1f + 0.5f * nz.Fbm(x * km / 14f, y * km / 14f, 3));
                    if (d >= reach) continue;
                    float side = MathF.Max(0f, d - floor);
                    float bottom = bed[i] + 3f * side + MathF.Min(0.8f * d, 3f) * (1f + 0.9f * nz.Perlin(x * km / 5f, y * km / 5f));   // levees, old channels
                    // the sides keep the old ground, only lower: spurs and gullies run down to the river
                    float keep = MathF.Pow(M.Clamp01(side / MathF.Max(1f, reach - floor)), 0.75f);
                    if (bottom < h.D[c]) h.D[c] = M.Lerp(bottom, h.D[c], keep);
                }
            });
        }
    }

    /// <summary>World km of a point of the macro relief.</summary>
    static (float x, float y) Unwarp(float px, float py)
    {
        float x = px, y = py;
        for (int k = 0; k < 3; k++) { var (wx, wy) = World.Warp(x, y); x = px - wx; y = py - wy; }
        return (x, y);
    }
}

/// <summary>Small helpers for lines that should look like rivers.</summary>
public static class Curve
{
    public static float[] Along(IList<float> x, IList<float> y)
    {
        var s = new float[x.Count];
        for (int i = 1; i < s.Length; i++) s[i] = s[i - 1] + MathF.Sqrt((x[i] - x[i - 1]) * (x[i] - x[i - 1]) + (y[i] - y[i - 1]) * (y[i] - y[i - 1]));
        return s;
    }

    /// <summary>Catmull-Rom through the points, sampled every step km.</summary>
    public static (float[] x, float[] y) Spline(List<(float x, float y)> p, float step)
    {
        var X = new List<float>(); var Y = new List<float>();
        for (int k = 0; k + 1 < p.Count; k++)
        {
            var b = p[k]; var c = p[k + 1]; var a = k > 0 ? p[k - 1] : (2 * b.x - c.x, 2 * b.y - c.y); var d = k + 2 < p.Count ? p[k + 2] : (2 * c.x - b.x, 2 * c.y - b.y);
            const int n = 40;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float F(float p0, float p1, float p2, float p3) => p1 + 0.5f * t * (p2 - p0 + t * (2 * p0 - 5 * p1 + 4 * p2 - p3 + t * (3 * (p1 - p2) + p3 - p0)));
                X.Add(F(a.Item1, b.x, c.x, d.Item1)); Y.Add(F(a.Item2, b.y, c.y, d.Item2));
            }
        }
        X.Add(p[^1].x); Y.Add(p[^1].y);
        var x = X.ToArray(); var y = Y.ToArray();
        Resample(ref x, ref y, step);
        return (x, y);
    }

    public static void Resample(ref float[] x, ref float[] y, float step) { float[] none = null; Resample(ref x, ref y, ref none, step); }
    public static void Resample(ref float[] x, ref float[] y, ref float[] q, float step)
    {
        var s = Along(x, y);
        int n = Math.Max(2, (int)MathF.Round(s[^1] / step) + 1), k = 1;
        var nx = new float[n]; var ny = new float[n]; var nq = q == null ? null : new float[n];
        for (int i = 0; i < n; i++)
        {
            float at = s[^1] * i / (n - 1);
            while (k < s.Length - 1 && s[k] < at) k++;
            float t = M.Clamp01((at - s[k - 1]) / MathF.Max(1e-6f, s[k] - s[k - 1]));
            nx[i] = M.Lerp(x[k - 1], x[k], t); ny[i] = M.Lerp(y[k - 1], y[k], t);
            if (q != null) nq[i] = M.Lerp(q[k - 1], q[k], t);
        }
        x = nx; y = ny; q = nq;
    }

    /// <summary>Gaussian smoothing along a line; the ends stay where they are (the window shrinks towards them).</summary>
    public static void Smooth(float[] x, float[] y, float sigma) { Smooth1(x, sigma); Smooth1(y, sigma); }
    public static void Smooth1(float[] v, float sigma)
    {
        int n = v.Length; var o = (float[])v.Clone();
        for (int i = 1; i < n - 1; i++)
        {
            int R = Math.Min(Math.Min(i, n - 1 - i), (int)(sigma * 2.5f)); if (R == 0) continue;
            float sg = MathF.Min(sigma, R / 2f + 0.3f), a = 0, b = 0;
            for (int k = -R; k <= R; k++) { float w = MathF.Exp(-0.5f * k * k / (sg * sg)); a += w * o[i + k]; b += w; }
            v[i] = a / b;
        }
    }

    /// <summary>Slow wandering to either side of a line; the ends stay fixed.</summary>
    public static void Wander(float[] x, float[] y, float[] room, float amp, int seed)
    {
        int n = x.Length; var nz = new Noise(seed); var s = Along(x, y);
        var ox = (float[])x.Clone(); var oy = (float[])y.Clone();
        for (int i = 1; i < n - 1; i++)
        {
            int a = Math.Max(0, i - 4), b = Math.Min(n - 1, i + 4);
            float tx = ox[b] - ox[a], ty = oy[b] - oy[a], l = MathF.Sqrt(tx * tx + ty * ty) + 1e-6f;
            float r = room[i] * M.Smooth(0f, 30f, s[i]) * M.Smooth(0f, 30f, s[^1] - s[i]) * amp * 1.7f * nz.Fbm(s[i] / 85f, 3.1f, 3);
            x[i] = ox[i] - ty / l * r; y[i] = oy[i] + tx / l * r;
        }
    }

    /// <summary>
    /// Lets a line meander the way a river does: bends eat outwards and a little downstream, driven by the curvature upstream (Howard and
    /// Knutson 1984), and loops that close are cut off. width sets the scale (loops are about 12 widths long), belt how far they may
    /// stray from the line, room 0..1 how much is allowed at a point.
    /// </summary>
    public static (float[] x, float[] y) Meander(float[] x, float[] y, float[] room, float width, float belt, int steps, int seed)
    {
        var nz = new Noise(seed);
        float ds = 0.55f * width;
        // carried along with every point: where it started, and its room
        var bx = (float[])x.Clone(); var by = (float[])y.Clone(); var rm = (float[])room.Clone();
        x = (float[])x.Clone(); y = (float[])y.Clone();
        void Even()
        {
            var s = Along(x, y); int n = Math.Max(4, (int)MathF.Round(s[^1] / ds) + 1), k = 1;
            var v = new[] { new float[n], new float[n], new float[n], new float[n], new float[n] }; var o = new[] { x, y, bx, by, rm };
            for (int i = 0; i < n; i++)
            {
                float at = s[^1] * i / (n - 1); while (k < s.Length - 1 && s[k] < at) k++;
                float t = M.Clamp01((at - s[k - 1]) / MathF.Max(1e-6f, s[k] - s[k - 1]));
                for (int q = 0; q < 5; q++) v[q][i] = M.Lerp(o[q][k - 1], o[q][k], t);
            }
            (x, y, bx, by, rm) = (v[0], v[1], v[2], v[3], v[4]);
        }
        Even();
        for (int i = 2; i < x.Length - 2; i++)
        {
            float tx = x[i + 1] - x[i - 1], ty = y[i + 1] - y[i - 1], l = MathF.Sqrt(tx * tx + ty * ty) + 1e-6f, d = 0.9f * width * rm[i] * nz.Fbm(i * ds / (6f * width), 5.5f, 2);
            x[i] -= ty / l * d; y[i] += tx / l * d;
        }
        float keep = MathF.Exp(-ds / (3f * width));
        for (int step = 0; step < steps; step++)
        {
            if (step % 4 == 0) Even();
            int n = x.Length;
            var c = new float[n]; var nxv = new float[n]; var nyv = new float[n];
            for (int i = 1; i < n - 1; i++)
            {
                float ax = x[i] - x[i - 1], ay = y[i] - y[i - 1], qx = x[i + 1] - x[i], qy = y[i + 1] - y[i];
                float la = MathF.Sqrt(ax * ax + ay * ay) + 1e-6f, lb = MathF.Sqrt(qx * qx + qy * qy) + 1e-6f;
                float turn = MathF.Atan2(ax * qy - ay * qx, ax * qx + ay * qy);
                c[i] = Math.Clamp(turn / (0.5f * (la + lb)) * width, -0.8f, 0.8f);
                float tx = x[i + 1] - x[i - 1], ty = y[i + 1] - y[i - 1], l = MathF.Sqrt(tx * tx + ty * ty) + 1e-6f;
                nxv[i] = ty / l; nyv[i] = -tx / l;               // away from the centre of a bend with positive turn
            }
            Smooth1(c, 1.2f);
            float up = 0;
            for (int i = 1; i < n - 1; i++)
            {
                up = up * keep + c[i] * (1f - keep);
                float move = (2.5f * up - c[i]) * 0.55f * width;
                move = Math.Clamp(move, -0.2f * width, 0.2f * width);
                float ends = M.Smooth(0f, 6f * width, i * ds) * M.Smooth(0f, 6f * width, (n - 1 - i) * ds);
                float ex = x[i] - bx[i], ey = y[i] - by[i], far = MathF.Sqrt(ex * ex + ey * ey), lim = belt * rm[i] * ends + 1e-3f;
                // some reaches are lively and some are quiet
                float mood = 0.25f + 0.75f * M.Smooth(-0.3f, 0.25f, nz.Fbm(bx[i] / (22f * width), by[i] / (22f * width), 2));
                if ((ex * nxv[i] + ey * nyv[i]) * move > 0) move *= MathF.Max(0f, 1f - far / lim * far / lim);
                x[i] += nxv[i] * move * mood * ends * rm[i]; y[i] += nyv[i] * move * mood * ends * rm[i];
            }
            if (step % 4 == 3) CutLoops();
        }
        void CutLoops()
        {
            int n = x.Length, window = (int)(40f * width / ds), least = (int)(3.5f * width / ds);
            var keepIt = new List<int>(n);
            for (int i = 0; i < n; i++)
            {
                keepIt.Add(i);
                for (int j = Math.Min(n - 1, i + window); j > i + least; j--)
                    if ((x[i] - x[j]) * (x[i] - x[j]) + (y[i] - y[j]) * (y[i] - y[j]) < 1.3f * width * 1.3f * width) { i = j - 1; break; }
            }
            if (keepIt.Count == n) return;
            float[] Pick(float[] v) { var o = new float[keepIt.Count]; for (int i = 0; i < o.Length; i++) o[i] = v[keepIt[i]]; return o; }
            (x, y, bx, by, rm) = (Pick(x), Pick(y), Pick(bx), Pick(by), Pick(rm));
        }
        Even();
        Smooth(x, y, 1.9f);
        return (x, y);
    }
}
