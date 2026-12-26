namespace WorldGen;

/// <summary>Builds the elevation model: uplift (ranges, uplands) → stream-power erosion, coarse to fine → the character of each land. The fine detail follows in Ground.</summary>
public static class Relief
{
    /// <summary>Uplift (U) and erodibility (K) fields at a given resolution.</summary>
    static (Grid U, Grid K, bool[] outlet) Fields(int w, int h, Coast coast, Lands lands, int seed)
    {
        float km = (float)Cfg.W / w;               // km per cell
        var nz = new Noise(seed + 7);
        int fac = Cfg.W / w;
        var outlet = new bool[w * h];
        Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                int s = 0;
                for (int j = 0; j < fac; j++) for (int i = 0; i < fac; i++) s += coast.Land[(y * fac + j) * Cfg.W + x * fac + i];
                // land on the map border drains off the edge of the known world
                outlet[y * w + x] = s * 2 < fac * fac || x == 0 || y == 0 || x == w - 1 || y == h - 1;
            }
        });
        var distCoast = Edt.DistanceTo(outlet, w, h);   // cells

        var U = new Grid(w, h);
        var K = new Grid(w, h);
        Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                if (outlet[i]) { K.D[i] = 1f / 1500f; continue; }
                float X = (x + 0.5f) * km, Y = (y + 0.5f) * km;   // km
                float dc = distCoast.D[i] * km;
                float bx = X + 9f * nz.Fbm(X / 40f, Y / 40f, 3), by = Y + 9f * nz.Fbm(X / 40f + 19f, Y / 40f - 7f, 3);
                float g = Lands.On(lands.Ranges, bx, by), up = Lands.On(lands.Uplands, bx, by), pl = Lands.On(lands.Plateau, bx, by);
                float dark = lands.At(Region.DarkLand, X, Y), ash = lands.At(Region.Ash, X, Y), snow = lands.At(Region.Snow, X, Y), des = lands.At(Region.Desert, X, Y);
                // plains rise slowly from the sea; uplands are patchy, with knots of higher hills
                float u = 0.010f + 0.012f * M.Clamp01(0.5f + 0.8f * nz.Fbm(X / 800f, Y / 800f, 3));
                float knots = M.Clamp01(0.35f + 1.3f * nz.Fbm(X / 130f + 8f, Y / 130f - 3f, 4));
                u += up * (0.018f + 0.085f * knots * knots);
                u += pl * 0.17f + dark * (0.015f + 0.055f * knots * knots) + ash * (0.004f + 0.035f * knots * knots) + snow * 0.05f * knots;
                u += 0.88f * g;
                // the shore is low on most coasts, bold on rocky ones
                float rocky = Coast.Rocky(lands.Layers, nz, X, Y);
                float low = M.Lerp(75f, 14f, M.Smooth(0.35f, 0.8f, rocky));
                u *= 0.30f + 0.70f * M.Smooth(0f, low, dc);
                u += 0.05f * M.Smooth(0.55f, 0.9f, rocky) * (1f - M.Smooth(20f, 70f, dc)) * (1f - des);
                bool lake = coast.Lake[(int)Y * Cfg.W + (int)X] != 0;      // lakes lie level
                U.D[i] = lake ? 0.002f : u;
                // rock hardness: broad provinces, and folded bands that become parallel ridges in the hills
                float hard = 0.5f + 0.5f * nz.Fbm(X / 350f - 50f, Y / 350f + 80f, 4);
                float fold = 0, folded = M.Smooth(0.12f, 0.34f, nz.Fbm(X / 420f + 90f, Y / 420f + 15f, 3));
                if (folded > 0) { float a = 1.5f * nz.Fbm(X / 1500f, Y / 1500f + 70f, 2); fold = folded * MathF.Sin((X * MathF.Sin(a) + Y * MathF.Cos(a) + 95f * nz.Fbm(X / 210f, Y / 210f, 3)) / 24f * 6.2832f); }
                K.D[i] = (1f / 1500f) * (0.55f + 0.9f * M.Clamp01(hard)) * (1f + 0.20f * fold * (1f - M.Smooth(0.35f, 0.7f, g))) * (1f + 0.5f * des) * (lake ? 8f : 1f);
            }
        });
        return (U, K, outlet);
    }

    /// <summary>Multi-resolution stream power. Returns the finest height grid (metres) and its drainage.</summary>
    public static (Grid h, Lands lands) Macro(Coast coast, Layers layers, int seed)
    {
        var nz = new Noise(seed + 3);
        Log.Info("Laying out lands and mountain systems");
        var lands = Lands.Build(layers, coast, seed);
        Grid h = null;
        int[] levels = { 1024, 2048, 4096 };
        int[] iters = { 70, 16, 5 };
        float[] jitter = { 45f, 20f, 8f };
        for (int li = 0; li < levels.Length; li++)
        {
            int w = levels[li], hh = w / 2;
            float km = (float)Cfg.W / w;
            var (U, K, outl) = Fields(w, hh, coast, lands, seed);
            if (h == null)
            {
                h = new Grid(w, hh);
                for (int y = 0; y < hh; y++)
                    for (int x = 0; x < w; x++)
                        h[x, y] = outl[y * w + x] ? 0 : 30f + 25f * nz.Fbm(x * km / 120f, y * km / 120f, 4);
            }
            else
            {
                h = h.Resample(w, hh, cubic: true);
                for (int i = 0; i < h.D.Length; i++) if (outl[i]) h.D[i] = 0;
            }
            DrawnRivers.Impose(h, coast, layers, warped: true);
            Log.Info($"Stream power {w}x{hh} ({km:F0} km cells), {iters[li]} iterations");
            StreamPower.Solve(h, U, K, outl, km, iters[li], 0.45f, 1e6f, 800f, jitter[li]);
            var (mn, mx) = h.MinMax();
            Log.Info($"  height range {mn:F0} .. {mx:F0} m");
        }
        // compress the highest relief (stream power over-builds big massifs)
        for (int i = 0; i < h.D.Length; i++) if (h.D[i] > 0) h.D[i] = 2000f * MathF.Asinh(h.D[i] / 2000f);
        Character(h, coast, lands, seed);
        var (a, b) = h.MinMax();
        Log.Info($"  final macro range {a:F0} .. {b:F0} m");
        return (h, lands);
    }

    /// <summary>What ice, drought and fire made of the eroded land (2 km cells).</summary>
    static void Character(Grid h, Coast coast, Lands lands, int seed)
    {
        int w = h.W, hh = h.H; const float km = 2f;
        var nz = new Noise(seed + 17);
        // ice: valleys widened to a U, sharp crests between them
        var ice = Troughs(h, 55f, 5);
        Parallel.For(0, hh, y =>
        {
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                float X = (x + 0.5f) * km, Y = (y + 0.5f) * km, z = h.D[i];
                if (coast.Land[(int)Y * Cfg.W + (int)X] == 0 || z <= 0) continue;
                float cold = lands.At(Region.Snow, X, Y) + 0.7f * lands.At(Region.TundraIsles, X, Y);
                float iw = M.Clamp01(cold * M.Smooth(60f, 500f, z) + 0.55f * M.Smooth(1400f, 2600f, z) * lands.At(Region.Temperate, X, Y));
                z = M.Lerp(z, ice.D[i], iw);
                // drought: hard flat caprock over cut-up edges; the canyons stay as the rivers made them
                float pl = Lands.On(lands.Plateau, X, Y);
                if (pl > 0.02f)
                {
                    float g = Lands.On(lands.Ranges, X, Y);
                    float cap = 330f + 420f * M.Clamp01(0.5f + 0.9f * nz.Fbm(X / 420f + 4f, Y / 420f, 3)) + 60f * nz.Fbm(X / 60f, Y / 60f, 3);
                    cap = M.Lerp(cap, MathF.Round(cap / 150f) * 150f + 12f * nz.Fbm(X / 30f, Y / 30f, 2), 0.75f);
                    float over = z - cap;
                    if (over > 0) z = M.Lerp(z, cap + 45f * MathF.Log(1f + over / 45f), pl * (1f - M.Smooth(0.16f, 0.34f, g)));
                }
                // the sand seas lie in wide shallow basins
                float erg = Lands.On(lands.Erg, X, Y);
                z = M.Lerp(z, 60f + 0.30f * z, 0.9f * erg);
                h.D[i] = MathF.Max(0.8f, z);
            }
        });
        foreach (var m in lands.Layers.Landmarks)
        {
            if (m.Kind == "oasis") Hollow(h, m.X, m.Y, nz);
            if (m.Kind == "volcano-crater") CraterIsle(h, coast, m, nz);
        }
        BigVolcanoes(h, coast, lands, seed);
    }

    /// <summary>The lower envelope of parabolas (metres per km²) set on every cell: V valleys become U valleys.</summary>
    static Grid Troughs(Grid h, float curve, int r)
    {
        var a = new Grid(h.W, h.H); var b = new Grid(h.W, h.H);
        Parallel.For(0, h.H, y => { for (int x = 0; x < h.W; x++) { float m = h[x, y]; if (m > 0) for (int i = -r; i <= r; i++) { float v = h.At(x + i, y); if (v > 0 || i == 0) m = MathF.Min(m, v + curve * 4f * i * i); } a[x, y] = m; } });
        Parallel.For(0, h.H, y => { for (int x = 0; x < h.W; x++) { float m = a[x, y]; if (m > 0) for (int i = -r; i <= r; i++) { float v = a.At(x, y + i); if (v > 0 || i == 0) m = MathF.Min(m, v + curve * 4f * i * i); } b[x, y] = m; } });
        return b;
    }

    /// <summary>A desert depression with an oasis in it: a wind-scoured hollow, steep on the north side.</summary>
    static void Hollow(Grid h, float ox, float oy, Noise nz)
    {
        for (int y = Math.Max(1, (int)(oy - 110) / 2); y < Math.Min(h.H - 1, (oy + 110) / 2); y++)
            for (int x = Math.Max(1, (int)(ox - 130) / 2); x < Math.Min(h.W - 1, (ox + 130) / 2); x++)
            {
                float X = x * 2f + 1f, Y = y * 2f + 1f, dx = (X - ox) / 1.35f, dy = Y - oy;
                float d = MathF.Sqrt(dx * dx + dy * dy) + 22f * nz.Fbm(X / 42f, Y / 42f, 4) + 34f * nz.Fbm(X / 85f + ox, Y / 85f, 2);
                float edge = dy < 0 ? M.Smooth(34f, 46f, d) : M.Smooth(26f, 78f, d);   // scarp to the north, long ramp to the south
                float floor = 22f + 0.35f * MathF.Max(0f, d) + 26f * M.Smooth(12f, 45f, d) * (0.4f + nz.Fbm(X / 19f, Y / 19f, 4));
                float z = h[x, y]; if (z <= 0) continue;
                h[x, y] = M.Lerp(MathF.Min(z, floor), z, edge);
            }
    }

    /// <summary>The volcano isle: ragged flanks up to a high rim, a wall down to the ring of sea, and the young cone in the middle.</summary>
    static void CraterIsle(Grid h, Coast coast, Landmark m, Noise nz)
    {
        const int A = 720;
        var shore = new float[A]; var ringIn = new float[A]; var ringOut = new float[A];
        for (int a = 0; a < A; a++)
        {
            float ca = MathF.Cos(a * MathF.PI * 2 / A), sa = MathF.Sin(a * MathF.PI * 2 / A);
            bool Land(float r) => coast.Sdf.Bilinear(m.X + ca * r, m.Y + sa * r) > 0;
            float q = 4f; while (q < 80f && Land(q)) q += 1f; ringIn[a] = q;
            while (q < 100f && !Land(q)) q += 1f; ringOut[a] = q > 92f ? -1 : q;         // -1: the channel
            float s = MathF.Max(q, m.RingRadius + 22f); while (s < 260f && Land(s)) s += 1f; shore[a] = MathF.Min(s, m.RimRadius * 1.12f);
        }
        float ro = 0; int cnt = 0; foreach (var v in ringOut) if (v > 0) { ro += v; cnt++; } ro /= Math.Max(1, cnt);
        float ri = ringIn.Where(v => v < 79f).DefaultIfEmpty(m.RingRadius * 0.6f).Average();
        float[] Even(float[] f, int r) { var o = new float[A]; for (int a = 0; a < A; a++) { float s = 0; for (int k = -r; k <= r; k++) s += f[(a + k + A) % A]; o[a] = s / (2 * r + 1); } return o; }
        shore = Even(shore, 18);
        Log.Info($"  crater isle: inner island {ri:F0} km, water to {ro:F0} km");
        int R = 270;
        for (int y = Math.Max(1, (int)(m.Y - R) / 2); y < Math.Min(h.H - 1, (m.Y + R) / 2); y++)
            for (int x = Math.Max(1, (int)(m.X - R) / 2); x < Math.Min(h.W - 1, (m.X + R) / 2); x++)
            {
                float X = x * 2f + 1f, Y = y * 2f + 1f, dx = X - m.X, dy = Y - m.Y, r = MathF.Sqrt(dx * dx + dy * dy);
                float sdf = coast.Sdf.Bilinear(X, Y); if (sdf <= 0 || h[x, y] <= 0) continue;
                float ang = MathF.Atan2(dy, dx), fa = (ang + MathF.PI * 2) % (MathF.PI * 2) / (MathF.PI * 2) * A; int a0 = (int)fa % A;
                float sh = M.Lerp(shore[a0], shore[(a0 + 1) % A], fa - MathF.Floor(fa));
                float cx = MathF.Cos(ang), cy = MathF.Sin(ang), z;
                if (r < ro - 6f)
                {
                    // the young cone, with a crater of its own
                    float t = M.Clamp01(1f - (r + 2.5f * nz.Fbm(X / 9f, Y / 9f, 3)) / (ri + 2f));
                    z = 2500f * MathF.Pow(t, 1.65f) * (1f + 0.10f * nz.Fbm(cx * 3f, cy * 3f, 3));
                    float bowl = 0.22f * ri; if (r < bowl) z = MathF.Min(z, 950f + 750f * MathF.Pow(r / bowl, 2f));
                    z *= 1f - MathF.Exp(-sdf / 4f) * 0.8f;
                }
                else
                {
                    float crest = ro + 13f + 6f * nz.Fbm(cx * 2.2f + 9f, cy * 2.2f, 3);
                    float top = 2050f * (1f + 0.75f * nz.Fbm(cx * 1.9f - 4f, cy * 1.9f + 8f, 3) + 0.22f * nz.Perlin(cx * 8f, cy * 8f));
                    float t = M.Clamp01((sh - r) / MathF.Max(20f, sh - crest));
                    float flank = 25f + top * MathF.Pow(t, 1.75f);
                    // barrancos: deep ravines down the flanks, few at the rim and more lower down
                    float bend = ang + 0.10f * nz.Fbm(X / 45f, Y / 45f, 3);
                    float rav = MathF.Abs(nz.Perlin(MathF.Cos(bend) * 5.5f + 20f, MathF.Sin(bend) * 5.5f)) + 0.45f * MathF.Abs(nz.Perlin(MathF.Cos(bend) * 13f, MathF.Sin(bend) * 13f + 20f)) * (1f - t);
                    flank *= 1f - 0.4f * M.Smooth(0.26f, 0.02f, rav) * M.Smooth(1.0f, 0.75f, t) * M.Smooth(0f, 0.2f, t);
                    float wall = top * MathF.Pow(M.Clamp01((r - ro + 3f) / (crest - ro + 3f)), 0.62f);
                    z = r < crest ? MathF.Min(wall, top) : flank;
                    z *= 1f - MathF.Exp(-sdf / 6f);
                    z = MathF.Max(z, h[x, y] * M.Smooth(0.2f, 0f, t));
                }
                h[x, y] = MathF.Max(2f, z);
            }
    }

    /// <summary>Volcanoes with calderas in the ash land. Two great ones stand alone in the lava fields (the paper map draws its smoking mountains there), the others are smaller.</summary>
    public static readonly (float x, float y, float r)[] GreatVolcanoes = { (1505f, 1912f, 66f), (1768f, 1596f, 60f) };
    static void BigVolcanoes(Grid h, Coast coast, Lands lands, int seed)
    {
        var rng = new Random(seed + 4242); var nz = new Noise(seed + 23);
        var at = new List<(float x, float y)> { (GreatVolcanoes[0].x, GreatVolcanoes[0].y), (GreatVolcanoes[1].x, GreatVolcanoes[1].y) };
        for (int k = 0; k < 6000 && at.Count < 9; k++)
        {
            float x = 700f + 1500f * (float)rng.NextDouble(), y = 1300f + 1100f * (float)rng.NextDouble();
            if (lands.Layers.At(Region.Ash, x, y) < 0.8f || coast.Sdf.Bilinear(x, y) < 45f || Lands.On(lands.Ranges, x, y) > 0.12f || at.Any(p => (p.x - x) * (p.x - x) + (p.y - y) * (p.y - y) < 150f * 150f)) continue;
            at.Add((x, y));
        }
        for (int k = 0; k < at.Count; k++)
        {
            var (x, y) = at[k]; bool great = k < 2;
            float size = 0.8f + 0.45f * (float)rng.NextDouble(), R = great ? GreatVolcanoes[k].r : 40f * size, rc = great ? 7f - 0.6f * k : 4.2f * size, top = great ? 4500f - 400f * k : 1900f * size, ph = 10f * k + 3f;
            // the old ground under it, levelled so that the cone stands clear
            float ground = 0; int m = 0;
            for (int a = 0; a < 24; a++) { float v = h.Bilinear((x + 0.8f * R * MathF.Cos(a * 0.2618f)) / 2f, (y + 0.8f * R * MathF.Sin(a * 0.2618f)) / 2f); if (v > 0) { ground += v; m++; } }
            ground /= Math.Max(1, m);
            float Cone(float t) => top * (0.24f * t + 0.76f * MathF.Pow(t, 2.0f));
            float gap = 6.2832f * (float)rng.NextDouble();                    // the rim is breached on one side
            for (int j = Math.Max(1, (int)(y - 1.5f * R) / 2); j < Math.Min(h.H - 1, (y + 1.5f * R) / 2); j++)
                for (int i = Math.Max(1, (int)(x - 1.5f * R) / 2); i < Math.Min(h.W - 1, (x + 1.5f * R) / 2); i++)
                {
                    if (h[i, j] <= 0) continue;
                    float X = i * 2f + 1f - x, Y = j * 2f + 1f - y, r = MathF.Sqrt(X * X + Y * Y) + 1e-3f, cx = X / r, cy = Y / r;
                    float rim = rc * (1f + 0.22f * nz.Fbm(cx * 1.8f, cy * 1.8f + ph, 2)), out_ = MathF.Max(0f, r - rim);
                    float reach = (R - rc) * (1f + 0.55f * nz.Fbm(cx * 1.6f + ph, cy * 1.6f, 3) + 0.10f * nz.Fbm((X + x) / 16f, (Y + y) / 16f, 3));
                    float t = M.Clamp01(1f - out_ / reach), z = Cone(t);
                    // ravines down the flanks
                    float bend = 0.16f * nz.Fbm((X + x) / 30f, (Y + y) / 30f, 3), bx = cx + bend * cy, by = cy - bend * cx;
                    float rav = MathF.Abs(nz.Perlin(bx * 4.6f + ph, by * 4.6f)) + 0.5f * MathF.Abs(nz.Perlin(bx * 11f, by * 11f + ph)) * (1f - t);
                    z *= 1f - 0.20f * M.Smooth(0.25f, 0.02f, rav) * M.Smooth(0.97f, 0.8f, t) * M.Smooth(0f, 0.25f, t);
                    float da = MathF.Abs(MathF.IEEERemainder(MathF.Atan2(cy, cx) - gap, 6.2832f)), notch = 0.10f * M.Smooth(0.55f, 0.1f, da) * M.Smooth(0.45f, 1f, t);
                    z *= 1f + 0.05f * nz.Perlin(cx * 2.6f + ph, cy * 2.6f) * t - notch;
                    if (r < rim)
                    {
                        float q = r / rim, floor = top * 0.84f + 12f * nz.Fbm((X + x) / 9f, (Y + y) / 9f, 2);
                        z = MathF.Min(z, M.Lerp(floor, z, M.Smooth(0.66f, 1f, q)));
                    }
                    h[i, j] = M.Lerp(h[i, j], ground + 0.25f * (h[i, j] - ground), M.Smooth(0.05f, 0.5f, t)) + z;
                }
        }
        Log.Info($"  {at.Count} volcanoes in the ash land");
    }
}
