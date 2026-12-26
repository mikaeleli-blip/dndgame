using System.Globalization;
using System.Text;

namespace WorldGen;

public sealed class River
{
    public List<float> X = new(), Y = new(), Q = new();   // km (image coords: x east, y south), discharge m³/s
}

/// <summary>
/// The river network: the drawn rivers are fixed, all other water finds its way over the finished relief, and of those streams only a
/// well spaced choice is kept.
/// </summary>
public static class Rivers
{
    const float MinQ = 100f;         // m³/s a side river needs at its mouth to be shown
    const float HeadQ = 16f;         // ... and where it starts
    const float MinLength = 70f;     // km
    const float Spacing = 20f;       // km: a stream that runs along another one closer than this is left out

    public static List<River> Extract(Grid h8, Grid sand, Climate cl, Coast coast, Layers layers)
    {
        int f = 2, W = Cfg.W / f, H = Cfg.H / f, n = W * H;
        float km = f;
        var drawn = DrawnRivers.Of(layers, coast);
        var ground = h8.Downsample(f);
        var nz = new Noise(4021);

        // ---------------------------------------------------------------- the surface the water runs over
        var outlet = new bool[n]; var lake = new byte[n]; var z = new float[n];
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x, land = 0, lk = 0, id = 0;
                for (int j = 0; j < f; j++) for (int k = 0; k < f; k++) { int c = (y * f + j) * Cfg.W + x * f + k; land += coast.Land[c]; if (coast.Lake[c] != 0) { lk++; id = coast.Lake[c]; } }
                outlet[i] = land * 2 < f * f || x == 0 || y == 0 || x == W - 1 || y == H - 1;
                if (lk * 2 > f * f) lake[i] = (byte)id;
                float X = (x + 0.5f) * km, Y = (y + 0.5f) * km;
                // a little unevenness makes streams wander on plains; near the coast the ground always leans towards the sea
                z[i] = outlet[i] ? 0 : MathF.Max(0f, ground.D[i]) + 12f * nz.Fbm(X / 60f, Y / 60f, 3) + 5f * nz.Fbm(X / 13f, Y / 13f, 2) + 1.6f * MathF.Min(coast.Sdf.Bilinear(X, Y), 16f) + 14f;
            }
        });
        var lakeMin = new float[256]; Array.Fill(lakeMin, float.MaxValue);
        for (int i = 0; i < n; i++) if (lake[i] != 0) lakeMin[lake[i]] = MathF.Min(lakeMin[lake[i]], z[i]);
        for (int i = 0; i < n; i++) if (lake[i] != 0) z[i] = lakeMin[lake[i]];

        // drawn rivers lie lower than everything else, always falling to their mouth: the water has to follow them
        var path = new int[n]; Array.Fill(path, -1);           // which drawn river runs through a cell
        var forced = new int[n]; Array.Fill(forced, -1);       // and the cell after it
        var courses = new List<int>[drawn.Count];
        var byDepth = Enumerable.Range(0, drawn.Count).OrderBy(k => drawn[k].ToLake ? 1 : 0).ToArray();   // lake outlets before lake feeders
        foreach (int k in byDepth)
        {
            var r = drawn[k]; var cells = new List<int>(); var at = new Dictionary<int, int>();
            bool left = !r.FromLake;
            for (int i = 0; i < r.S.Length; i++)
            {
                int c = Math.Clamp((int)(r.Y[i] / km), 0, H - 1) * W + Math.Clamp((int)(r.X[i] / km), 0, W - 1);
                if (!left) { if (lake[c] == r.LakeIn) { cells.Clear(); at.Clear(); cells.Add(c); at[c] = 0; continue; } if (r.S[i] > 40f) left = true; }
                if (cells.Count > 0 && cells[^1] == c) continue;
                if (at.TryGetValue(c, out int j)) { for (int q = cells.Count - 1; q > j; q--) { at.Remove(cells[q]); cells.RemoveAt(q); } continue; }
                at[c] = cells.Count; cells.Add(c);
                if (outlet[c] || (r.ToLake && lake[c] == r.LakeOut)) break;
            }
            courses[k] = cells;
            float b = r.ToLake ? -6000f : -9000f;
            for (int q = cells.Count - 1; q >= 0; q--)
            {
                int c = cells[q];
                if (outlet[c] || lake[c] != 0 && (lake[c] == r.LakeIn || lake[c] == r.LakeOut)) continue;
                path[c] = k; if (q + 1 < cells.Count) forced[c] = cells[q + 1];
                z[c] = b + (cells.Count - q) * 0.25f;
            }
            if (r.LakeIn != 0) for (int i = 0; i < n; i++) if (lake[i] == r.LakeIn) z[i] = -7000f;
        }

        var (rcv, order, dist, level) = Flood(z, outlet, forced, W, H);

        // ---------------------------------------------------------------- water
        float areaM2 = km * km * 1e6f;
        var own = new float[n]; var arid = new float[n];
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x; if (outlet[i]) continue;
                float cx = (x + 0.5f) * km / cl.Km, cy = (y + 0.5f) * km / cl.Km;
                float p = cl.Precip.Bilinear(cx, cy), t = cl.TSea.Bilinear(cx, cy) - 0.0065f * MathF.Max(0f, ground.D[i]);
                float pet = MathF.Max(150f, 380f + 42f * t);
                // Fu–Budyko: evapotranspiration takes almost everything in dry climates
                float phi = pet / MathF.Max(p, 1f), et = p * (1f + phi - MathF.Pow(1f + MathF.Pow(phi, 2.6f), 1f / 2.6f));
                own[i] = MathF.Max(0f, p - et) / 1000f * areaM2 / 3.156e7f;
                arid[i] = M.Clamp01(1f - p / pet);
            }
        });
        var Q = (float[])own.Clone();
        for (int k = order.Length - 1; k >= 0; k--)
        {
            int c = order[k], r = rcv[c]; if (r == c) continue;
            Q[c] *= MathF.Exp(-0.0011f * dist[c] * km * arid[c] * arid[c]);     // seepage and evaporation in dry country
            Q[r] += Q[c];
        }

        // Streams on a grid come out too straight. This bends the whole network of the lowlands alike, so nothing starts to cross;
        // it dies out towards shores, lakes, mountains and the drawn rivers.
        const int bf = 4; int bw = W / bf, bh = H / bf;
        var stay = new bool[bw * bh];
        for (int i = 0; i < n; i++) if (outlet[i] || lake[i] != 0 || path[i] >= 0) stay[i / W / bf * bw + i % W / bf] = true;
        var loose = Edt.DistanceTo(stay, bw, bh);
        var high = ground.Downsample(bf).GaussBlur(2.5f);
        (float, float) Bend(float x, float y)
        {
            float gx = x / (km * bf), gy = y / (km * bf);
            float a = 20f * M.Smooth(4f, 60f, loose.Bilinear(gx, gy) * km * bf) * (1f - 0.85f * M.Smooth(450f, 1100f, high.Bilinear(gx, gy)));
            if (a <= 0) return (x, y);
            return (x + a * nz.Fbm(x / 80f + 5f, y / 80f, 3), y + a * nz.Fbm(x / 80f, y / 80f - 60f, 3));
        }

        // ---------------------------------------------------------------- the drawn rivers themselves
        var rivers = new List<River>();
        var owner = new River[n];
        var net = new Occupied();
        for (int k = 0; k < drawn.Count; k++)
        {
            var r = drawn[k]; var cells = courses[k];
            // water grows with the way and jumps where big side rivers come in
            var qs = new float[cells.Count]; var ss = new float[cells.Count];
            for (int q = 0; q < cells.Count; q++) { qs[q] = path[cells[q]] == k ? Q[cells[q]] : q > 0 ? qs[q - 1] : 0; if (q > 0) { qs[q] = MathF.Max(qs[q], qs[q - 1]); ss[q] = ss[q - 1] + dist[cells[q - 1]] * km; } }
            float q0 = qs[0], q1 = MathF.Max(qs[^1], q0 + 1e-3f), len = MathF.Max(1f, ss[^1]);
            var rv = new River();
            int at = 0;
            for (int i = 0; i < r.S.Length; i++)
            {
                float t = M.Clamp01(r.S[i] / r.FullS), s = t * len;
                while (at < ss.Length - 2 && ss[at + 1] < s) at++;
                float nat = (M.Lerp(qs[at], qs[Math.Min(at + 1, qs.Length - 1)], M.Clamp01((s - ss[at]) / MathF.Max(1e-3f, ss[Math.Min(at + 1, ss.Length - 1)] - ss[at]))) - q0) / (q1 - q0);
                float g = 0.5f * nat + 0.5f * t;
                rv.X.Add(r.X[i]); rv.Y.Add(r.Y[i]);
                rv.Q.Add(r.MouthQ * (r.FromLake ? 0.86f + 0.14f * g : 0.1f + 0.9f * g));
            }
            rivers.Add(rv);
            foreach (int c in cells) owner[c] = rv;
            net.Add(rv);
            foreach (var (pts, share) in r.Arms)
            {
                var arm = new River();
                foreach (var (x, y) in pts) { arm.X.Add(x); arm.Y.Add(y); arm.Q.Add(r.MouthQ * share); }
                rivers.Add(arm);
            }
        }

        // ---------------------------------------------------------------- side rivers and all others, the greatest first
        var donors = new int[n + 1]; foreach (int c in order) if (rcv[c] != c) donors[rcv[c] + 1]++;
        for (int i = 0; i < n; i++) donors[i + 1] += donors[i];
        var fill = (int[])donors.Clone(); var donor = new int[order.Length + 1];
        foreach (int c in order) if (rcv[c] != c) donor[fill[rcv[c]]++] = c;

        var queue = new PriorityQueue<int, float>();
        void Offer(int c) { for (int k = donors[c]; k < donors[c + 1]; k++) { int d = donor[k]; if (Q[d] >= MinQ && path[d] < 0 && owner[d] == null && lake[d] == 0) queue.Enqueue(d, -Q[d]); } }
        for (int i = 0; i < n; i++) if (outlet[i] || path[i] >= 0 || lake[i] != 0) Offer(i);
        int kept = 0;
        while (queue.TryDequeue(out int root, out _))
        {
            if (owner[root] != null) continue;
            var cells = new List<int> { root };
            float length = 0;
            while (true)
            {
                int c = cells[^1], best = -1;
                for (int k = donors[c]; k < donors[c + 1]; k++) if (path[donor[k]] < 0 && owner[donor[k]] == null && (best < 0 || Q[donor[k]] > Q[best])) best = donor[k];
                if (best < 0 || Q[best] < HeadQ || lake[best] != 0) break;
                length += dist[best] * km; cells.Add(best);
            }
            if (length < MinLength || cells.Count(Sandy) * 20 > cells.Count) continue;      // nothing runs through a sand sea
            var rv = Line(cells, root);
            if (net.Crowded(rv, Spacing)) continue;
            foreach (int c in cells) owner[c] = rv;
            net.Add(rv); rivers.Add(rv); kept++;
            foreach (int c in cells) Offer(c);
        }
        int wadis = Wadis();

        float total = 0; foreach (var r in rivers) total += Length(r);
        Log.Info($"Rivers: {drawn.Count} drawn, {kept} others, {wadis} wadis, {total:N0} km");
        return Clip(rivers, coast);

        bool Sandy(int c) => sand != null && sand.D[(c / W * f + 1) * Cfg.W + c % W * f + 1] > 0.35f;

        // ---- cells (mouth first) to a natural line running downstream, joined to whatever the river flows into
        River Line(List<int> cells, int root, bool dry = false)
        {
            int m = cells.Count, next = rcv[root];
            var x = new float[m + 1]; var y = new float[m + 1]; var q = new float[m + 1];
            for (int i = 0; i < m; i++)
            {
                int c = cells[m - 1 - i];
                x[i] = (c % W + 0.5f) * km; y[i] = (c / W + 0.5f) * km;
                q[i] = dry ? 0 : Q[c] <= 300f ? Q[c] : 300f * MathF.Pow(Q[c] / 300f, 0.35f);      // no other river rivals the drawn ones
            }
            x[m] = (next % W + 0.5f) * km; y[m] = (next / W + 0.5f) * km; q[m] = q[m - 1];
            var parent = owner[next];
            for (int i = 0; i <= m; i++) (x[i], y[i]) = Bend(x[i], y[i]);
            if (parent != null) (x[m], y[m], _) = Nearest(parent, x[m], y[m]);
            Curve.Resample(ref x, ref y, ref q, 1f);
            Curve.Smooth(x, y, 5.5f);
            var room = new float[x.Length];
            for (int i = 0; i < room.Length; i++) room[i] = M.Smooth(2f, 18f, coast.Sdf.Bilinear(x[i], y[i])) * (0.45f + 0.55f * M.Smooth(20f, 400f, q[i]));
            var qAlong = q; int before = x.Length;
            (x, y) = Curve.Meander(x, y, room, 0.75f, 3.6f, 70, 31 + root % 100003);
            Curve.Resample(ref x, ref y, 0.7f);
            q = new float[x.Length];
            for (int i = 0; i < q.Length; i++) { float t = (float)i / (q.Length - 1) * (before - 1); int a = Math.Min((int)t, before - 2); q[i] = M.Lerp(qAlong[a], qAlong[a + 1], t - a); }
            var r = new River(); r.X.AddRange(x); r.Y.AddRange(y); r.Q.AddRange(q);
            if (parent != null)
            {
                // stop a little before the greater river and swing into it downstream, so that nothing crosses to the far bank
                for (int i = Math.Max(3, r.X.Count - 70); i < r.X.Count; i++)
                {
                    var (_, _, d) = Nearest(parent, r.X[i], r.Y[i], out int at);
                    if (d > 3.2f && i < r.X.Count - 1) continue;
                    r.X.RemoveRange(i, r.X.Count - i); r.Y.RemoveRange(i, r.Y.Count - i); r.Q.RemoveRange(i, r.Q.Count - i);
                    float ax = r.X[^1], ay = r.Y[^1], tx = ax - r.X[^3], ty = ay - r.Y[^3], tl = MathF.Sqrt(tx * tx + ty * ty) + 1e-6f;
                    int to = Math.Min(parent.X.Count - 1, at + (int)(0.5f + d / 0.7f));
                    float ex = parent.X[to], ey = parent.Y[to], reach = 0.45f * MathF.Sqrt(Sq(ex - ax) + Sq(ey - ay));
                    float mx = ax + tx / tl * reach, my = ay + ty / tl * reach, last = r.Q[^1];
                    for (int k = 1; k <= 6; k++)
                    {
                        float t = k / 6f, u = 1 - t;
                        r.X.Add(u * u * ax + 2 * u * t * mx + t * t * ex); r.Y.Add(u * u * ay + 2 * u * t * my + t * t * ey); r.Q.Add(last);
                    }
                    break;
                }
            }
            else
            {
                // straight on into the sea or the lake; the shore cuts it later
                int e = r.X.Count - 1, b = Math.Max(0, e - 6);
                float dx = r.X[e] - r.X[b], dy = r.Y[e] - r.Y[b], l = MathF.Sqrt(dx * dx + dy * dy) + 1e-6f;
                for (int i = 0; i < 12 && !Wet(coast, r.X[^1], r.Y[^1]); i++) { r.X.Add(r.X[^1] + 0.6f * dx / l); r.Y.Add(r.Y[^1] + 0.6f * dy / l); r.Q.Add(r.Q[^1]); }
            }
            return r;
        }

        // ---- a few dry valleys that run after rain, from the desert's mountains out into the sand
        int Wadis()
        {
            int made = 0;
            var starts = new List<(float score, int c)>();
            for (int y = 4; y < H - 4; y += 6)
                for (int x = 4; x < W - 4; x += 6)
                {
                    int i = y * W + x; if (outlet[i]) continue;
                    if (layers.At(Region.Desert, (x + 0.5f) * km, (y + 0.5f) * km) < 0.75f) continue;
                    starts.Add((ground.D[i] + 500f * nz.Rand(x, y), i));
                }
            starts.Sort((a, b) => a.score != b.score ? b.score.CompareTo(a.score) : a.c.CompareTo(b.c));
            var springs = new List<int>();
            foreach (var (_, c0) in starts)
            {
                if (made >= 9) break;
                if (springs.Any(s => Sq(s % W - c0 % W) + Sq(s / W - c0 / W) < Sq(190f / km))) continue;
                var cells = new List<int>(); float len = 0, reach = 150f + 170f * nz.Rand(c0, 3); int c = c0; bool ok = true;
                while (len < reach)
                {
                    if (owner[c] != null || lake[c] != 0) { ok = false; break; }
                    cells.Add(c); int r = rcv[c]; if (outlet[r] || r == c || (len > 90f && level[c] > z[c] + 4f) || Sandy(c)) break;     // the water ends in a pan or in the dunes
                    len += dist[c] * km; c = r;
                }
                if (!ok || len < 90f) continue;
                cells.Reverse();
                var rv = Line(cells, cells[0], dry: true);
                if (net.Crowded(rv, 30f)) continue;
                int m = rv.X.Count;
                for (int i = 0; i < m; i++) { float t = i / (float)(m - 1); rv.Q[i] = 2f + 16f * MathF.Sin(MathF.PI * MathF.Pow(t, 0.7f)); }
                foreach (int k in cells) owner[k] = rv;
                net.Add(rv); rivers.Add(rv); springs.Add(c0); made++;
            }
            return made;
        }
    }

    /// <summary>Where the water of every cell goes, and the height it has to rise to there (key): hollows are filled from the outlets inwards, then each cell takes its steepest way down.</summary>
    static (int[] rcv, int[] order, float[] dist, float[] key) Flood(float[] z, bool[] outlet, int[] forced, int W, int H)
    {
        int n = W * H;
        int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 }, dy = { -1, -1, -1, 0, 0, 1, 1, 1 };
        var key = new float[n]; var rank = new int[n]; var order = new List<int>(n / 2);
        var seen = new bool[n]; var heap = new MinHeap(1 << 20);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x; if (!outlet[i]) continue;
                seen[i] = true; rank[i] = -1; key[i] = 0;
                for (int k = 0; k < 8; k++) { int a = x + dx[k], b = y + dy[k]; if (a >= 0 && b >= 0 && a < W && b < H && !outlet[b * W + a]) { heap.Push(-1e4f, i); break; } }
            }
        while (heap.Count > 0)
        {
            var (e, c) = heap.Pop();
            if (!outlet[c]) { rank[c] = order.Count; key[c] = e; order.Add(c); }
            int x = c % W, y = c / W;
            for (int k = 0; k < 8; k++)
            {
                int a = x + dx[k], b = y + dy[k]; if (a < 0 || b < 0 || a >= W || b >= H) continue;
                int i = b * W + a; if (seen[i]) continue;
                seen[i] = true; heap.Push(MathF.Max(z[i], outlet[c] ? -1e4f : e + 1e-3f), i);
            }
        }
        var rcv = new int[n]; var dist = new float[n]; for (int i = 0; i < n; i++) { rcv[i] = i; dist[i] = 1; }
        var nz = new Noise(88);
        var ord = order.ToArray();
        Parallel.For(0, ord.Length, o =>
        {
            int c = ord[o], x = c % W, y = c / W, best = -1; float bs = -1;
            for (int k = 0; k < 8; k++)
            {
                int a = x + dx[k], b = y + dy[k]; if (a < 0 || b < 0 || a >= W || b >= H) continue;
                int i = b * W + a;
                if (forced[c] >= 0 ? i != forced[c] : rank[i] >= rank[c]) continue;
                bool diag = dx[k] != 0 && dy[k] != 0;
                // the diagonal's share is drawn by lot: on the average water then runs true to the slope and not along the grid
                float s = (key[c] - key[i] + 1e-4f) * (diag ? 0.5f + 0.5f * nz.Rand(x, y) : 1f);
                if (s > bs) { bs = s; best = i; }
            }
            if (best < 0) return;
            rcv[c] = best; dist[c] = best % W != x && best / W != y ? 1.41421356f : 1f;
        });
        // a drawn river may run against the flood order in tight bends, so the order is worked out anew
        return (rcv, Downstream(rcv, ord), dist, key);
    }

    /// <summary>The same cells ordered so that a cell always comes after the one it flows into.</summary>
    static int[] Downstream(int[] rcv, int[] cells)
    {
        var state = new byte[rcv.Length]; var res = new int[cells.Length]; int m = 0; var stack = new Stack<int>();
        foreach (int c in cells) state[c] = 1;
        foreach (int c0 in cells)
        {
            int c = c0;
            while (state[c] == 1) { state[c] = 2; stack.Push(c); if (rcv[c] == c) break; c = rcv[c]; }
            if (stack.Count > 0 && state[c] == 2 && c != stack.Peek() && stack.Contains(c)) rcv[stack.Peek()] = stack.Peek();   // a ring: cut it open
            while (stack.Count > 0) { int s = stack.Pop(); state[s] = 3; res[m++] = s; }
        }
        return res;
    }

    static (float x, float y, float d) Nearest(River r, float x, float y) => Nearest(r, x, y, out _);
    static (float x, float y, float d) Nearest(River r, float x, float y, out int at)
    {
        float best = float.MaxValue; at = 0;
        for (int i = 0; i < r.X.Count; i++) { float d = Sq(r.X[i] - x) + Sq(r.Y[i] - y); if (d < best) { best = d; at = i; } }
        return (r.X[at], r.Y[at], MathF.Sqrt(best));
    }

    /// <summary>Points of the rivers kept so far, in 32 km boxes.</summary>
    sealed class Occupied
    {
        const float Box = 32f;
        readonly Dictionary<(int, int), List<(float x, float y)>> boxes = new();
        public void Add(River r)
        {
            for (int i = 0; i < r.X.Count; i += 3)
            {
                var k = ((int)(r.X[i] / Box), (int)(r.Y[i] / Box));
                if (!boxes.TryGetValue(k, out var l)) boxes[k] = l = new();
                l.Add((r.X[i], r.Y[i]));
            }
        }
        bool Near(float x, float y, float d)
        {
            int bx = (int)(x / Box), by = (int)(y / Box);
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
                if (boxes.TryGetValue((bx + i, by + j), out var l)) foreach (var (px, py) in l) if (Sq(px - x) + Sq(py - y) < d * d) return true;
            return false;
        }
        /// <summary>Does most of this river, its last bit before the confluence apart, run close beside others?</summary>
        public bool Crowded(River r, float d)
        {
            int n = r.X.Count - (int)(1.6f * d / 0.7f), near = 0, all = 0;
            for (int i = 0; i < n; i += 5) { all++; if (Near(r.X[i], r.Y[i], d)) near++; }
            return all < 8 || near > 0.4f * all;
        }
    }

    static float Sq(float v) => v * v;

    /// <summary>Cut every river at the shores of the sea and the lakes.</summary>
    static List<River> Clip(List<River> rivers, Coast coast)
    {
        var res = new List<River>();
        foreach (var r in rivers) foreach (var p in SplitToLand(r, coast)) if (p.X.Count >= 2 && Length(p) >= 5f) res.Add(p);
        Log.Info($"Rivers clipped to the shore: {rivers.Count} → {res.Count} land stretches");
        return res.OrderByDescending(p => p.Q[^1]).ToList();
    }

    static float Length(River r)
    {
        float l = 0;
        for (int i = 1; i < r.X.Count; i++) l += MathF.Sqrt(Sq(r.X[i] - r.X[i - 1]) + Sq(r.Y[i] - r.Y[i - 1]));
        return l;
    }

    static bool Wet(Coast c, float x, float y)
    {
        if (c.Sdf.Bilinear(x, y) < 0) return true;
        int ix = Math.Clamp((int)x, 0, Cfg.W - 1), iy = Math.Clamp((int)y, 0, Cfg.H - 1);
        return c.Lake[iy * Cfg.W + ix] != 0;
    }

    /// <summary>
    /// Split a river into its stretches over land. Each stretch that meets water ends (or starts) exactly on the
    /// shoreline, so no ribbon is ever drawn out over a lake or the sea.
    /// </summary>
    static List<River> SplitToLand(River r, Coast c)
    {
        var res = new List<River>();
        int n = r.X.Count;
        var wet = new bool[n];
        for (int i = 0; i < n; i++) wet[i] = Wet(c, r.X[i], r.Y[i]);
        int k = 0;
        while (k < n)
        {
            while (k < n && wet[k]) k++;
            if (k >= n) break;
            int s0 = k;
            while (k < n && !wet[k]) k++;
            int e = k;                       // first wet index after the run (or n)
            var p = new River();
            if (s0 > 0)
            {
                var (px, py) = Shore(c, r.X[s0], r.Y[s0], r.X[s0 - 1], r.Y[s0 - 1]);
                p.X.Add(px); p.Y.Add(py); p.Q.Add(r.Q[s0]);
            }
            for (int i = s0; i < e; i++) { p.X.Add(r.X[i]); p.Y.Add(r.Y[i]); p.Q.Add(r.Q[i]); }
            if (e < n)
            {
                var (px, py) = Shore(c, r.X[e - 1], r.Y[e - 1], r.X[e], r.Y[e]);
                p.X.Add(px); p.Y.Add(py); p.Q.Add(r.Q[e - 1]);
            }
            res.Add(p);
        }
        return res;
    }

    /// <summary>Point on the segment land→water where the shore is crossed (bisection).</summary>
    static (float, float) Shore(Coast c, float lx, float ly, float wx, float wy)
    {
        float a = 0, b = 1;
        for (int k = 0; k < 16; k++)
        {
            float m = 0.5f * (a + b);
            if (Wet(c, lx + (wx - lx) * m, ly + (wy - ly) * m)) b = m; else a = m;
        }
        float t = 0.5f * (a + b) + 0.02f;   // a hair past the shore so the ribbon meets the water
        return (lx + (wx - lx) * t, ly + (wy - ly) * t);
    }

    /// <summary>River width in metres from discharge (hydraulic geometry).</summary>
    public static float WidthM(float q) => 4.2f * MathF.Sqrt(q);

    /// <summary>Carve channels + floodplains into the 8K height so rivers sit in their valleys; returns river coverage (0..1).</summary>
    public static Grid Carve(Grid h8, List<River> rivers, byte[] lake8)
    {
        int W = h8.W, H = h8.H;
        var cover = new Grid(W, H);
        var orig = h8.Clone();
        foreach (var r in rivers)
        {
            // walk downstream in 0.35 km steps; bed never rises downstream
            float bed = float.MaxValue;
            for (int i = 0; i < r.X.Count - 1; i++)
            {
                float x0 = r.X[i], y0 = r.Y[i], x1 = r.X[i + 1], y1 = r.Y[i + 1];
                float len = MathF.Sqrt(Sq(x1 - x0) + Sq(y1 - y0));
                int steps = Math.Max(1, (int)(len / 0.35f));
                for (int s = 0; s < steps; s++)
                {
                    float t = s / (float)steps;
                    float x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t;
                    float q = r.Q[i] + (r.Q[i + 1] - r.Q[i]) * t;
                    float g = orig.Bilinear(x, y);
                    if (g < bed) bed = g;
                    float wkm = WidthM(q) / 1000f;
                    float depth = 2f + 0.9f * MathF.Sqrt(q) / 6f;
                    float target = MathF.Max(0.3f, bed - depth);
                    float rin = 0.45f + wkm * 0.5f;                     // channel
                    float rout = rin + 1.2f + 0.05f * MathF.Sqrt(q);     // floodplain
                    int xa = (int)MathF.Floor(x - rout), xb = (int)MathF.Ceiling(x + rout);
                    int ya = (int)MathF.Floor(y - rout), yb = (int)MathF.Ceiling(y + rout);
                    float vis = MathF.Max(wkm * 0.5f, 0.18f + 0.0015f * MathF.Sqrt(q) * 10f);   // drawn half-width (km)
                    for (int py = Math.Max(0, ya); py <= Math.Min(H - 1, yb); py++)
                        for (int px = Math.Max(0, xa); px <= Math.Min(W - 1, xb); px++)
                        {
                            int k = py * W + px;
                            if (lake8[k] != 0) continue;
                            float dx = px + 0.5f - x, dy = py + 0.5f - y;
                            float dist = MathF.Sqrt(dx * dx + dy * dy);
                            if (dist > rout) continue;
                            float tt = M.Smooth(rin * 0.4f, rout, dist);
                            float nh = target + (h8.D[k] - target) * tt;
                            if (nh < h8.D[k] && h8.D[k] > 0) h8.D[k] = MathF.Max(0.3f, nh);
                            float cv = M.Clamp01(vis + 0.5f - dist);           // ~1 px antialiased line
                            cv *= M.Clamp01(vis * 2f + 0.15f);
                            if (cv > cover.D[k]) cover.D[k] = cv;
                        }
                }
            }
        }
        return cover;
    }

    public static void WriteJson(string path, List<River> rivers)
    {
        var sb = new StringBuilder();
        var ci = CultureInfo.InvariantCulture;
        sb.Append("{\"units\":\"km, x east, z north; q = discharge m3/s\",\"rivers\":[\n");
        for (int r = 0; r < rivers.Count; r++)
        {
            var rv = rivers[r];
            sb.Append("{\"p\":[");
            for (int i = 0; i < rv.X.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(rv.X[i].ToString("F2", ci)).Append(',').Append((Cfg.H - rv.Y[i]).ToString("F2", ci));
            }
            sb.Append("],\"q\":[");
            for (int i = 0; i < rv.Q.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(rv.Q[i].ToString("F0", ci));
            }
            sb.Append("]}");
            if (r < rivers.Count - 1) sb.Append(",\n");
        }
        sb.Append("\n]}\n");
        File.WriteAllText(path, sb.ToString());
    }
}
