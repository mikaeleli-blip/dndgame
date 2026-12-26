namespace WorldGen;

/// <summary>The 1 km ground: gullies on every slope, terraces and dunes in the dry south, lava and cones in the ash land, broken blocks in the dark land, cliffs, and the sea bed.</summary>
public static class Ground
{
    /// <summary>
    /// Ripples whose crests run across (sx, sy), with a slowly varying direction and natural forks. One unit = one cell; freq = ripples per cell.
    /// Returns cosine and sine of the ripple's phase, times 0..1 for how clear it is.
    /// </summary>
    static (float c, float s) Ripples(Noise n, float x, float y, float sx, float sy, float freq)
    {
        int xi = (int)MathF.Floor(x), yi = (int)MathF.Floor(y);
        float c = 0, s = 0, ws = 0;
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                float dx = x - xi - i - 0.5f - 0.8f * (n.Rand(xi + i, yi + j) - 0.5f), dy = y - yi - j - 0.5f - 0.8f * (n.Rand(xi + i + 7919, yi + j - 104729) - 0.5f);
                float w = 1f - (dx * dx + dy * dy) / 1.21f; if (w <= 0) continue;
                w *= w * w;
                var (ps, pc) = MathF.SinCos((dx * sx + dy * sy) * freq * 6.2832f);
                c += w * pc; s += w * ps; ws += w;
            }
        float len = MathF.Sqrt(c * c + s * s), k = 1f / MathF.Max(len, 0.35f * ws + 1e-5f);
        return (c * k, s * k);
    }

    /// <summary>Random broken blocks: tilted slabs with cracks between. Returns metres (about -1..1) and 0..1 crack.</summary>
    static (float h, float crack) Blocks(Noise n, float x, float y)
    {
        int xi = (int)MathF.Floor(x), yi = (int)MathF.Floor(y);
        float d1 = 9, d2 = 9, bx = 0, by = 0; int ix = 0, iy = 0;
        for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
        {
            float dx = x - xi - i - n.Rand(xi + i, yi + j), dy = y - yi - j - n.Rand(xi + i - 5501, yi + j + 991), d = MathF.Sqrt(dx * dx + dy * dy);
            if (d < d1) { d2 = d1; d1 = d; bx = dx; by = dy; ix = xi + i; iy = yi + j; } else if (d < d2) d2 = d;
        }
        float a = 6.2832f * n.Rand(ix + 77, iy), t = 0.35f + 0.9f * n.Rand(ix, iy + 77);
        return ((bx * MathF.Cos(a) + by * MathF.Sin(a)) * t + 0.6f * (n.Rand(ix - 33, iy) - 0.5f), M.Smooth(0.16f, 0.02f, d2 - d1));
    }

    public static Grid Build(Grid macro, Coast coast, Lands lands, int seed, out Grid sand)
    {
        int W = Cfg.W, H = Cfg.H;
        var layers = lands.Layers;
        var nz = new Noise(seed + 900); var cz = new Noise(seed + 101); var gz = new Noise(seed + 910); var dz = new Noise(seed + 515);
        Log.Info("Sea floor");
        var sea = new SeaFloor(coast, layers, seed);
        Log.Info("Upsampling macro relief to 8K (domain-warped) and adding the ground of each land");
        var hU = new Grid(W, H);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                if (coast.Land[y * W + x] == 0) continue;
                var (wx, wy) = World.Warp(x + 0.5f, y + 0.5f);
                hU.D[y * W + x] = MathF.Max(0f, macro.Bicubic((x + 0.5f + wx) / 2f, (y + 0.5f + wy) / 2f));   // macro grid is 2 km per cell
            }
        });
        var cliffs = layers.Landmarks.Where(m => m.Kind == "cliffs").Select(m => (m.X, m.Y, R: layers.At(Region.Ash, m.X, m.Y) > 0.4f ? 215f : 105f)).ToArray();
        float CliffAt(float x, float y)
        {
            float v = 0;
            foreach (var (cx, cy, r) in cliffs) { float d2 = ((x - cx) * (x - cx) + (y - cy) * (y - cy)) / (r * r); if (d2 < 3f) v = MathF.Max(v, MathF.Exp(-d2 * d2)); }
            return v;
        }
        var crater = layers.Landmarks.FirstOrDefault(m => m.Kind == "volcano-crater");
        var h = new Grid(W, H); var sandG = new Grid(W, H);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float sdf = coast.Sdf.D[i];
                if (sdf <= 0) { h.D[i] = -sea.Depth(x, y, -sdf, CliffAt(x, y)); continue; }
                float b = hU.D[i], z = b;
                float snow = lands.At(Region.Snow, x, y), ash = lands.At(Region.Ash, x, y), des = lands.At(Region.Desert, x, y), ste = lands.At(Region.Steppe, x, y), dark = lands.At(Region.DarkLand, x, y);
                float arid = M.Clamp01(des + 0.45f * ste);
                float mtn = Lands.On(lands.Ranges, x, y);
                float gx = (hU.At(x + 1, y) - hU.At(x - 1, y)) * 0.5f, gy = (hU.At(x, y + 1) - hU.At(x, y - 1)) * 0.5f;
                float slope = MathF.Sqrt(gx * gx + gy * gy);

                // ---- gullies and side ridges: they run down the slope and fork from scale to scale
                float gain = 0.105f * (1f + 0.35f * ash + 0.15f * dark - 0.35f * snow - 0.1f * arid);
                float lam = 8.5f, amp = 1f;
                for (int o = 0; o < 3; o++)
                {
                    float sl = MathF.Sqrt(gx * gx + gy * gy);
                    if (sl > 1.5f)
                    {
                        float sx = -gy / sl, sy = gx / sl, cell = lam * 1.35f;
                        var (c, s) = Ripples(gz, x / cell + o * 19.3f, y / cell - o * 7.7f, sx, sy, 1.35f);
                        float a = gain * amp * lam * MathF.Min(sl, 260f) * (sl / (sl + 9f));
                        z += a * (c - 0.25f * c * c);
                        float back = -s * a * 6.2832f / lam * 0.55f;
                        gx += sx * back; gy += sy * back;
                    }
                    lam *= 0.52f; amp *= 0.92f;
                }
                // ---- plains: long low swells, and a little grain so nothing is dead flat
                float plain = 1f - M.Smooth(8f, 60f, slope);
                z += plain * (13f * nz.Fbm(x / 46f - 3f, y / 46f + 8f, 4) + 3.2f * nz.Eroded(x / 9f, y / 9f, 3, 0.5f, 1.4f)) * (1f - 0.5f * des);
                // crags on high ground
                float high = M.Smooth(900f, 2600f, b);
                z += high * (60f + 40f * snow) * (nz.Ridged(x / 6.5f + 50f, y / 6.5f - 20f, 3) - 0.42f);

                // ---- dry lands
                if (arid > 0.05f)
                {
                    // hard and soft layers: steps on the slopes
                    float step = M.Lerp(95f, 210f, M.Smooth(500f, 1500f, b));
                    float v = (z + 34f * dz.Fbm(x / 70f, y / 70f, 3)) / step, fl = MathF.Floor(v), fr = v - fl;
                    float t = (fl + 0.25f * fr + 0.75f * M.Smooth(0.60f, 0.92f, fr)) * step - 34f * dz.Fbm(x / 70f, y / 70f, 3);
                    z = M.Lerp(z, t, arid * 0.8f * M.Smooth(60f, 170f, b));
                }
                float erg = des < 0.3f ? 0 : Lands.On(lands.Erg, x + 46f * dz.Fbm(x / 80f + 5f, y / 80f, 5), y + 46f * dz.Fbm(x / 80f, y / 80f + 45f, 5));
                if (des > 0.3f)
                {
                    float ragged = 0.85f * dz.Fbm(x / 62f, y / 62f, 5) + 0.12f * dz.Fbm(x / 9f, y / 9f, 2);
                    erg = M.Smooth(0.36f, 0.56f, erg + ragged * (1f - 0.9f * MathF.Abs(2f * erg - 1f)));
                    z = M.Lerp(z, b, 0.8f * erg);
                    if (erg > 0.01f) z += erg * Dunes(dz, x, y);
                    // thin sheets of sand on the lee of everything else
                    float sheet = 0.42f * M.Smooth(0.0f, 0.4f, dz.Fbm(x / 95f + 20f, y / 60f, 4)) * M.Smooth(14f, 3f, slope) * des;
                    sandG.D[i] = MathF.Max(erg, sheet) * M.Smooth(1f, 8f, sdf);
                }

                // ---- ash land: tongues of rough lava over the ash plain
                if (ash > 0.05f)
                {
                    float q = nz.Fbm(x / 150f + 12f, y / 150f - 40f, 5) + 0.06f * nz.Fbm(x / 11f, y / 11f, 3);
                    float lava = LavaField(nz, x, y), crust = 1f - MathF.Abs(nz.Perlin(x / 5.5f, y / 5.5f));
                    z += ash * (1f - M.Smooth(0.25f, 0.6f, mtn)) * lava * (80f + 170f * M.Smooth(0.05f, 0.4f, q) + 60f * (crust * crust - 0.5f) + 26f * nz.Perlin(x / 2.6f, y / 2.6f));
                    z += ash * 7f * nz.Eroded(x / 7f, y / 7f, 4, 0.55f, 0.8f);
                }
                // ---- dark land: the ground is broken into slabs
                if (dark > 0.05f)
                {
                    float qx = x + 26f * nz.Fbm(x / 75f, y / 75f, 4), qy = y + 26f * nz.Fbm(x / 75f + 9f, y / 75f, 4);
                    // long slabs lying across each other; in places the cracks heal and the land is whole
                    var (b1, c1) = Blocks(dz, (qx + 0.6f * qy) / 78f, (qy - 0.6f * qx) / 38f); var (b2, c2) = Blocks(gz, (qx - 0.5f * qy) / 15f, (qy + 0.5f * qx) / 24f);
                    float torn = M.Smooth(-0.18f, 0.22f, nz.Fbm(x / 120f - 70f, y / 120f, 3)), small = M.Smooth(-0.05f, 0.25f, nz.Fbm(x / 70f, y / 70f - 90f, 3));
                    z += dark * (190f * b1 * (0.5f + 0.5f * torn) - 170f * c1 * torn + small * (75f * b2 - 60f * c2) + 24f * nz.Eroded(x / 8f, y / 8f, 4, 0.55f, 0.7f));
                    // scarps: the land has dropped along ragged lines that begin and end nowhere
                    float e = dz.Fbm(qx / 210f + 31f, qy / 210f, 3) + 0.02f * dz.Fbm(x / 12f, y / 12f, 2);
                    z += dark * 340f * (M.Smooth(-0.012f, 0.014f, e) - 0.5f) * M.Smooth(0.16f, 0.03f, MathF.Abs(e)) * M.Smooth(-0.12f, 0.12f, nz.Fbm(x / 130f + 9f, y / 130f + 88f, 2));
                    // chasms
                    var (across, open) = Chasm(dz, nz, x, y, sdf);
                    z -= dark * MathF.Min(open * 1100f * M.Smooth(1.35f, 0.55f, across), 0.88f * MathF.Max(0f, z));
                }

                // ---- the shore
                float fade = M.Smooth(0.3f, 10f, sdf);
                z = M.Lerp(b, z, fade);
                float rocky = Coast.Rocky(layers, cz, x, y);
                float cl = CliffAt(x, y);
                // the crater isle ends in cliffs on parts of its outer coast
                float isle = lands.At(Region.CraterIsle, x, y);
                if (isle > 0.1f && crater != null && (x - crater.X) * (x - crater.X) + (y - crater.Y) * (y - crater.Y) > 90f * 90f) cl = MathF.Max(cl, isle * 0.85f * M.Smooth(-0.10f, 0.10f, nz.Fbm(x / 75f + 15f, y / 75f, 3)));
                float face = cl * (300f + 260f * nz.Fbm(x / 34f, y / 34f, 3)) + (1f - cl) * 120f * M.Smooth(0.62f, 0.95f, rocky);
                z += face * M.Smooth(0f, 1.7f, sdf) * MathF.Exp(-sdf / (18f + 34f * cl));
                h.D[i] = Math.Clamp(MathF.Max(z, 0.6f + 2.5f * M.Smooth(0f, 4f, sdf)), 0.6f, Cfg.MaxH - 50f);
            }
        });
        Cones(h, coast, lands, seed);
        sand = sandG;
        return h;
    }

    /// <summary>
    /// The chasms of the dark land, for the relief and the colours (dz: noise seed + 515, nz: seed + 900).
    /// across: 0 in the middle, 1 at the lip, more outside. open: 0..1, where the crack gapes and where it is healed.
    /// </summary>
    public static (float across, float open) Chasm(Noise dz, Noise nz, float x, float y, float sdf)
    {
        float open = M.Smooth(-0.17f, 0.03f, nz.Fbm(x / 110f + 60f, y / 110f - 5f, 2)) * M.Smooth(9f, 24f, sdf);      // never cuts through to the sea
        if (open <= 0) return (99f, 0f);
        float qx = x + 26f * nz.Fbm(x / 75f, y / 75f, 4), qy = y + 26f * nz.Fbm(x / 75f + 9f, y / 75f, 4);
        return (MathF.Abs(dz.Fbm(qx / 150f - 50f, qy / 150f + 12f, 2)) / (0.034f * (0.35f + open)), open);
    }

    /// <summary>0..1 where lava lies in the ash land; the colours use it too (noise seed + 900).</summary>
    public static float LavaField(Noise nz, float x, float y) => M.Smooth(0.03f, 0.05f, nz.Fbm(x / 150f + 12f, y / 150f - 40f, 5) + 0.06f * nz.Fbm(x / 11f, y / 11f, 3));

    /// <summary>
    /// Metres of dune. Long dunes along one wind that turns slowly over the whole desert, with changing spacing, forks and broken crests,
    /// and calm sheets of sand between the fields. A few small fields apart have crescents or star dunes, each a hill of its own.
    /// </summary>
    static float Dunes(Noise n, float x, float y)
    {
        const float mean = 0.42f;                                             // the wind blows to the south-east by east
        float a = mean + 0.75f * n.Fbm(x / 1500f + 3f, y / 1500f, 2);
        var (sa, ca) = MathF.SinCos(a);
        // small fields of single dunes; the long dunes die out before they begin
        float apart = n.Fbm(x / 125f - 9f, y / 125f + 4f, 2), single = M.Smooth(0.36f, 0.42f, apart), clear = M.Smooth(0.33f, 0.25f, apart);
        float calm = n.Fbm(x / 150f + 40f, y / 110f - 20f, 4), field = M.Smooth(-0.17f, 0.10f, calm) * clear, h = 0;
        if (field > 0)
        {
            float jx = x + 9f * n.Fbm(x / 80f, y / 80f, 3), jy = y + 9f * n.Fbm(x / 80f + 11f, y / 80f, 3);
            float space = 9.5f * MathF.Exp(0.75f * n.Fbm(x / 210f + 70f, y / 210f, 2));                 // km from crest to crest
            // cells long in the wind, so that crests run far before they fork
            var (ms, mc) = MathF.SinCos(mean); const float Lu = 46f, Lv = 21f;
            float u = jx * mc + jy * ms, v = -jx * ms + jy * mc, nu = -sa * mc + ca * ms, nv = sa * ms + ca * mc;
            var (c, s) = Ripples(n, u / Lu, v / Lv, Lu * nu / space, Lv * nv / space, 1f);
            float t = MathF.Atan2(s, c) / 6.2832f + 0.5f, prof = t < 0.62f ? M.Smooth(0f, 1f, t / 0.62f) : M.Smooth(1f, 0f, (t - 0.62f) / 0.38f);
            float solid = M.Clamp01(1.5f * MathF.Sqrt(c * c + s * s) - 0.35f);
            float crest = M.Smooth(-0.42f, 0.12f, n.Fbm(u / 34f, v / 8f + 60f, 2) + 0.7f * calm);     // single crests sink and rise again
            h = field * (0.35f + 0.65f * M.Clamp01(0.4f + 2f * calm)) * 9.5f * space * prof * solid * crest;
        }
        if (single > 0)
        {
            bool stars = n.Fbm(x / 420f + 13f, y / 420f - 31f, 2) > 0f;
            float cell = stars ? 23f : 15f, gx = x / cell, gy = y / cell, best = 0; int xi = (int)MathF.Floor(gx), yi = (int)MathF.Floor(gy);
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
            {
                int p = xi + i, q = yi + j;
                if (n.Rand(p + 401, q) > 0.8f) continue;
                float size = 0.65f + 0.5f * n.Rand(p, q + 733), dx = x - (p + 0.15f + 0.7f * n.Rand(p + 17, q)) * cell, dy = y - (q + 0.15f + 0.7f * n.Rand(p, q + 29)) * cell;
                if (stars)
                {
                    // three to five arms that meet in a peak
                    float r = MathF.Sqrt(dx * dx + dy * dy) / (11.5f * size); if (r >= 1f) continue;
                    int arms = 3 + (int)(3f * n.Rand(p - 61, q)); float arm = 0.5f + 0.5f * MathF.Cos(arms * (MathF.Atan2(dy, dx) + 0.8f * r + 6.2832f * n.Rand(p, q - 87)));
                    best = MathF.Max(best, 210f * size * (1f - r) * (1f - r) * (0.55f + 0.45f * arm) + 130f * size * r * (1f - r) * arm * arm * arm * arm);
                }
                else
                {
                    // a crescent: long back to the wind, steep hollow front, horns pointing down the wind
                    float R = 6.2f * size, w = (-dx * sa + dy * ca) / R; if (MathF.Abs(w) >= 1f) continue;
                    float along = (dx * ca + dy * sa) / R, front = -0.15f + 0.95f * w * w, back = -0.95f + 0.45f * w * w;
                    float z = along < front ? M.Smooth(back - 0.25f, front, along) : M.Smooth(front + 0.24f, front, along);
                    best = MathF.Max(best, 105f * size * z * (1f - w * w));
                }
            }
            h = MathF.Max(h, single * best);
        }
        return h + 5f * n.Fbm(x / 13f, y / 13f, 3);
    }

    /// <summary>Cinder cones: small steep hills with a dimple, in swarms and lines through the ash land, a few in the dark land.</summary>
    static void Cones(Grid h, Coast coast, Lands lands, int seed)
    {
        var rng = new Random(seed + 991); int made = 0;
        for (int k = 0; k < 420; k++)
        {
            bool darkSide = k % 6 == 5;
            float x = darkSide ? 6700f + 1490f * (float)rng.NextDouble() : 780f + 1300f * (float)rng.NextDouble(), y = darkSide ? 3250f + 840f * (float)rng.NextDouble() : 1280f + 1000f * (float)rng.NextDouble();
            float a = 6.2832f * (float)rng.NextDouble(); int n = rng.Next(1, 7);
            if (coast.Sdf.Bilinear(x, y) < 12f || lands.At(darkSide ? Region.DarkLand : Region.Ash, x, y) < 0.7f) continue;
            for (int j = 0; j < n; j++)
            {
                float r = 3.4f + 5.6f * MathF.Pow((float)rng.NextDouble(), 2f), top = r * (62f + 40f * (float)rng.NextDouble()), rim = r * 0.26f, ox = x, oy = y;
                x += (9f + 12f * (float)rng.NextDouble()) * MathF.Cos(a); y += (9f + 12f * (float)rng.NextDouble()) * MathF.Sin(a); a += 0.6f * ((float)rng.NextDouble() - 0.5f);
                if (coast.Sdf.Bilinear(ox, oy) < r + 3f) continue;
                made++;
                for (int v = Math.Max(0, (int)(oy - r - 1)); v <= Math.Min(h.H - 1, oy + r + 1); v++) for (int u = Math.Max(0, (int)(ox - r - 1)); u <= Math.Min(h.W - 1, ox + r + 1); u++)
                {
                    float d = MathF.Sqrt((u + 0.5f - ox) * (u + 0.5f - ox) + (v + 0.5f - oy) * (v + 0.5f - oy)); if (d >= r) continue;
                    float t = 1f - d / r, z = top * MathF.Pow(t, 1.25f); if (d < rim) z = top * MathF.Pow(1f - rim / r, 1.25f) * (0.62f + 0.38f * d / rim);
                    h[u, v] += z;
                }
            }
        }
        Log.Info($"  {made} cinder cones");
    }
}
