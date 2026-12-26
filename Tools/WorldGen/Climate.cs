namespace WorldGen;

/// <summary>
/// Annual climate on a coarse grid: sea-level mean temperature, seasonal half-range, rain (mm/yr), oceanicity and
/// the rainy season. The painted lands decide it; latitude, the sea and the mountains only vary it inside each land.
/// </summary>
public sealed class Climate
{
    public int W, H;
    public float Km;            // km per cell
    public Grid TSea;           // mean annual temperature reduced to sea level (°C)
    public Grid TAmp;           // seasonal half-range: summer = mean + amp, winter = mean - amp (°C)
    public Grid Precip;         // mm / year
    public Grid Ocean;          // 0..1 maritime influence
    public Grid Monsoon;        // 0..1 share of the rain brought by the summer monsoon (none in this world)
    public Grid MedWeight;      // 0..1 the narrow Mediterranean strip on the desert's coasts (winter rain)
    public Grid PCos, PSin;     // rainy season vector: rain factor = 1 + PCos·cos(2πd/365) + PSin·sin(2πd/365)

    public IEnumerable<(string name, Grid g)> All() => new[] { ("tsea", TSea), ("tamp", TAmp), ("precip", Precip), ("ocean", Ocean), ("monsoon", Monsoon), ("med", MedWeight), ("pcos", PCos), ("psin", PSin) };
    public void Fill(Func<string, Grid> read) { TSea = read("tsea"); TAmp = read("tamp"); Precip = read("precip"); Ocean = read("ocean"); Monsoon = read("monsoon"); MedWeight = read("med"); PCos = read("pcos"); PSin = read("psin"); }

    /// <summary>What a land's weather is like: mean and half-range at sea level (°C), rain (mm), how strongly mountains change the rain,
    /// degrees gained per 1000 km southward, and the rainy season (strength, peak day).</summary>
    readonly record struct Land(float T, float Amp, float Rain, float Oro, float South, float Season, float Peak);

    static readonly Land[] Lands = MakeLands();
    static Land[] MakeLands()
    {
        var l = new Land[Layers.Regions];
        l[(int)Region.Snow] = new(-9.5f, 5.5f, 430, 0.5f, 0.8f, 0.2f, 330);
        l[(int)Region.TundraIsles] = new(-2.6f, 4.4f, 400, 0.4f, 0.5f, 0.2f, 330);
        l[(int)Region.CraterIsle] = new(-0.8f, 4.6f, 520, 0.4f, 0.5f, 0.25f, 330);
        l[(int)Region.Ash] = new(5.5f, 8.5f, 400, 0.5f, 1.0f, 0.2f, 300);
        l[(int)Region.Temperate] = new(11.2f, 8.4f, 900, 1f, 1.7f, 0.2f, 300);
        l[(int)Region.Steppe] = new(15.6f, 11f, 375, 0.7f, 1.0f, 0.45f, 150);
        l[(int)Region.Desert] = new(26.4f, 9.5f, 32, 1.2f, 0.5f, 0.6f, 20);
        l[(int)Region.DarkLand] = new(7.5f, 6f, 980, 0.4f, 0.3f, 0.1f, 320);
        return l;
    }

    static readonly Noise border = new(4711);

    /// <summary>Lookup point (km) for the land weights: pushed about so that borders wander, less where a sea lies between the lands.</summary>
    public static (float x, float y) WarpLand(float x, float y, float landAround = 1f)
    {
        float a = 20f + 70f * M.Smooth(0.45f, 0.95f, landAround);
        float wx = a * border.Fbm(x / 420f, y / 420f, 2) + 0.55f * a * border.Fbm(x / 110f + 9f, y / 110f, 3);
        float wy = a * border.Fbm(x / 420f + 51f, y / 420f - 8f, 2) + 0.55f * a * border.Fbm(x / 110f, y / 110f - 33f, 3);
        return (x + wx, y + wy);
    }

    public static Climate Build(Grid h, byte[] land8, int w, int hh, int seed, Layers layers)
    {
        var c = new Climate { W = w, H = hh, Km = (float)Cfg.W / w };
        float km = c.Km;
        int fac = Cfg.W / w;
        var nz = new Noise(seed + 55);
        var elev = h.Resample(w, hh);
        var landF = new Grid(w, hh);
        var sea = new bool[w * hh];
        Parallel.For(0, hh, y =>
        {
            for (int x = 0; x < w; x++)
            {
                int s = 0, i = y * w + x;
                for (int j = 0; j < fac; j++) for (int k = 0; k < fac; k++) s += land8[(y * fac + j) * Cfg.W + x * fac + k];
                sea[i] = s * 2 < fac * fac;
                landF.D[i] = sea[i] ? 0 : 1;
                if (sea[i]) elev.D[i] = 0;
            }
        });
        var coastKm = Edt.DistanceTo(sea, w, hh);
        var near = landF.GaussBlur(60f / km);            // is there a sea between here and the neighbours?
        var wide = landF.GaussBlur(170f / km);           // how deep inside the continent
        var oro = Orography(elev, w, hh, km);

        // the lands' weights once more softened: a belt of in-between country (boreal forest, dry woodland) along the borders
        var soft = new Grid[Layers.Regions];
        for (int r = 1; r < Layers.Regions; r++) soft[r] = layers.Weight[r].GaussBlur(r == (int)Region.Snow || r == (int)Region.Temperate ? 5f : 3f);

        c.TSea = new Grid(w, hh); c.TAmp = new Grid(w, hh); c.Precip = new Grid(w, hh); c.Ocean = new Grid(w, hh);
        c.Monsoon = new Grid(w, hh); c.MedWeight = new Grid(w, hh); c.PCos = new Grid(w, hh); c.PSin = new Grid(w, hh);
        Parallel.For(0, hh, y =>
        {
            Span<float> wt = stackalloc float[Layers.Regions];
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                float X = (x + 0.5f) * km, Y = (y + 0.5f) * km;
                var (lx, ly) = WarpLand(X, Y, near.D[i]);
                float sum = 0;
                for (int r = 1; r < Layers.Regions; r++) sum += wt[r] = soft[r].Bilinear(lx / 8f, ly / 8f);

                // the sea air comes with the westerlies: look a little upwind
                float o = M.Clamp01(1.25f * (1f - wide.Bilinear((X - 90f) / km, Y / km)));
                float inland = 1f - o;
                float n1 = nz.Fbm(X / 520f, Y / 520f, 3), n2 = nz.Fbm(X / 430f + 9f, Y / 430f, 4), n3 = nz.Fbm(X / 70f - 4f, Y / 70f, 3);
                float south = (Y - Cfg.H * 0.5f) / 1000f;
                float lift = oro.D[i];

                float t = 0, a = 0, lp = 0, vx = 0, vy = 0;
                for (int r = 1; r < Layers.Regions; r++)
                {
                    float q = wt[r] / sum;
                    if (q <= 0.0005f) continue;
                    var l = Lands[r];
                    t += q * (l.T + l.South * south);
                    a += q * l.Amp;
                    float rain = l.Rain * (1f + 0.13f * n2) * MathF.Exp(l.Oro * lift) * (1f + 0.16f * (o - 0.45f));
                    lp += q * MathF.Log(rain);               // rain blends as ratios: a long dry fringe instead of a sudden green one
                    float ph = 2f * MathF.PI * l.Peak / 365f;
                    vx += q * l.Season * MathF.Cos(ph); vy += q * l.Season * MathF.Sin(ph);
                }
                float p = MathF.Exp(lp);
                float cold = M.Smooth(-3f, -7f, t);          // the frozen land keeps its snow, coast or not
                t += (0.7f * n1 + 0.5f * n3 + 0.6f * (o - 0.5f)) * (1f - 0.6f * cold);
                a = MathF.Max(3.5f, a + 2.6f * (inland - 0.5f) * (1f - 0.8f * cold));

                // a narrow, milder strip along the desert's shores
                float des = wt[(int)Region.Desert] / sum;
                float reach = 15f + 13f * M.Clamp01(0.5f + n2);
                float strip = M.Smooth(0.35f, 0.8f, des) * MathF.Exp(-coastKm.D[i] * km / reach);
                p = MathF.Max(p, M.Lerp(p, 300f + 120f * n1, strip));
                t -= 5.5f * strip; a -= 2.5f * strip;
                c.MedWeight.D[i] = strip;
                float sx = 0.75f * MathF.Cos(2f * MathF.PI * 15f / 365f), sy = 0.75f * MathF.Sin(2f * MathF.PI * 15f / 365f);
                c.PCos.D[i] = M.Lerp(vx, sx, strip); c.PSin.D[i] = M.Lerp(vy, sy, strip);
                c.TSea.D[i] = t; c.TAmp.D[i] = a; c.Precip.D[i] = MathF.Max(8f, p); c.Ocean.D[i] = o;
            }
        });
        for (int r = 1; r < Layers.Regions; r++)
        {
            double n = 0, t = 0, p = 0, a = 0;
            for (int i = 0; i < w * hh; i++)
            {
                if (sea[i]) continue;
                float q = layers.At((Region)r, (i % w + 0.5f) * km, (i / w + 0.5f) * km);
                if (q > 0.9f) { n++; t += c.TSea.D[i]; a += c.TAmp.D[i]; p += c.Precip.D[i]; }
            }
            if (n > 0) Log.Info($"Climate {(Region)r,-11}: {t / n,5:F1} °C ± {a / n:F1}, {p / n,5:F0} mm");
        }
        return c;
    }

    /// <summary>
    /// How mountains change the rain, as an exponent (about -0.4 in a rain shadow .. +0.4 on a windward slope). The wind blows
    /// from the west and a little from either side, so shadows are soft tongues and not rows of the grid.
    /// </summary>
    static Grid Orography(Grid elev, int w, int hh, float km)
    {
        int f = 2; float ck = km * f;                          // 8 km cells are enough
        var e = elev.Downsample(f).GaussBlur(16f / ck);
        int cw = e.W, ch = e.H;
        var g = new Grid(cw, ch);
        (float dx, float dy, float wt)[] winds = { (1f, 0f, 0.4f), (0.94f, 0.34f, 0.3f), (0.94f, -0.34f, 0.3f) };
        Parallel.For(0, ch, y =>
        {
            for (int x = 0; x < cw; x++)
            {
                float here = e.D[y * cw + x], v = 0;
                foreach (var (dx, dy, wt) in winds)
                {
                    float barrier = 0;
                    for (float d = 3; d < 45; d += 2)          // up to 360 km upwind
                    {
                        float z = e.Bilinear(x + 0.5f - dx * d, y + 0.5f - dy * d) - here;
                        barrier = MathF.Max(barrier, z * (1f - d / 45f));
                    }
                    float rise = here - e.Bilinear(x + 0.5f - dx * 7f, y + 0.5f - dy * 7f);      // climb over the last 56 km
                    float ahead = e.Bilinear(x + 0.5f + dx * 6f, y + 0.5f + dy * 6f) - here;     // air piles up before a range
                    v += wt * (0.4f * MathF.Tanh(MathF.Max(0f, rise) / 700f) + 0.22f * MathF.Tanh(MathF.Max(0f, ahead) / 700f) - 0.45f * MathF.Tanh(barrier / 900f));
                }
                g.D[y * cw + x] = v;
            }
        });
        return g.GaussBlur(28f / ck).Resample(w, hh);
    }
}
