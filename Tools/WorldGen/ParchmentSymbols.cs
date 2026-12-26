namespace WorldGen;

/// <summary>The drawn signs of the parchment map: peaks, hills, dunes, trees, grass. All stand on (x, y), light from the north-west.</summary>
public static class Sign
{
    static Ink.Col C(float r, float g, float b) => new(r, g, b);
    static readonly Ink.Col Sepia = C(58, 42, 32), White = C(250, 250, 246);

    /// <summary>How the rock of a land is drawn.</summary>
    public struct Rock
    {
        public Ink.Col Lit, Shade, Ink; public float Tint, Dark, SnowLine, Rough, Hatch;
    }
    public static readonly Rock Snowy = new() { Lit = C(247, 249, 250), Shade = C(140, 160, 188), Ink = C(48, 54, 70), Tint = 0.8f, Dark = 0.85f, SnowLine = 0.62f, Rough = 1f, Hatch = 0.75f };
    public static readonly Rock Stone = new() { Lit = C(218, 206, 176), Shade = C(138, 122, 116), Ink = C(56, 42, 32), Tint = 0.75f, Dark = 0.9f, SnowLine = 0.3f, Rough = 1f, Hatch = 1f };
    public static readonly Rock Dry = new() { Lit = C(232, 206, 146), Shade = C(170, 126, 92), Ink = C(82, 50, 30), Tint = 0.7f, Dark = 0.85f, SnowLine = 0f, Rough = 1.15f, Hatch = 0.9f };
    public static readonly Rock Basalt = new() { Lit = C(156, 146, 142), Shade = C(92, 82, 84), Ink = C(30, 25, 26), Tint = 0.7f, Dark = 0.9f, SnowLine = 0f, Rough = 1.25f, Hatch = 1.2f };

    static float At(float[] a, float v) { float f = v * (a.Length - 1); int i = Math.Clamp((int)f, 0, a.Length - 2); return a[i] + (a[i + 1] - a[i]) * (f - i); }

    /// <summary>Broken line by halving: starts at 0 and ends at 0, for the wobble of a mountain side.</summary>
    static float[] Broken(ref Rng r, float amp)
    {
        var a = new float[17];
        for (int s = 8; s > 0; s /= 2, amp *= 0.62f)
            for (int i = s; i < 16; i += 2 * s) a[i] = (a[i - s] + a[i + s]) * 0.5f + r.R(-amp, amp);
        return a;
    }

    // ==================================================================== mountains

    public static void Peak(Ink k, float x, float y, float w, float h, in Rock s, uint seed)
    {
        var r = new Rng(seed);
        float big = MathF.Min(1f, h / 110f), pen = 0.75f + 0.35f * big;
        float sx = x + r.R(-0.07f, 0.05f) * w, sy = y - h;                          // summit
        float bl = r.R(0.95f, 1.3f), br = r.R(0.95f, 1.3f);                         // how much the feet flare
        var nl = Broken(ref r, 0.045f * w * s.Rough); var nr = Broken(ref r, 0.045f * w * s.Rough); var ny = Broken(ref r, 0.03f * h * s.Rough);
        float lx = x - 0.5f * w, rx = x + 0.5f * w, ry = y + r.R(-0.02f, 0.03f) * h;
        V2 Left(float v) => new(sx + (lx - sx) * MathF.Pow(v, bl) + At(nl, v), sy + (y - sy) * v + At(ny, v));
        V2 Right(float v) => new(sx + (rx - sx) * MathF.Pow(v, br) + At(nr, v), sy + (ry - sy) * v - At(ny, v));
        // the ridge that runs from the summit to the viewer: a zigzag, wider towards the foot
        var zig = new float[17];
        float drift = r.R(0.0f, 0.17f) * w, side = r.P(0.5f) ? 1 : -1; int knots = r.I(4, 6);
        var kv = new float[knots + 1]; for (int i = 1; i <= knots; i++) { kv[i] = side * r.R(0.02f, 0.06f) * w * (0.35f + 0.65f * i / knots); side = -side; }
        for (int i = 0; i < 17; i++) zig[i] = At(kv, i / 16f) + drift * i / 16f;
        float re = r.R(0.8f, 0.95f);
        V2 Ridge(float v) => new(sx + At(zig, v), sy + (y - sy) * v);

        const int N = 16;
        Span<V2> body = stackalloc V2[2 * N + 5];
        int n = 0;
        for (int i = N; i >= 0; i--) body[n++] = Left(i / (float)N);
        for (int i = 1; i <= N; i++) body[n++] = Right(i / (float)N);
        body[n++] = new(x + 0.25f * w, y + 0.055f * h); body[n++] = new(x - 0.05f * w, y + 0.075f * h); body[n++] = new(x - 0.3f * w, y + 0.05f * h);
        k.Fill(body[..n], s.Lit, 0f, Ink.Mode.Cover);
        k.Fill(body[..n], s.Lit, s.Tint, 0.05f, Ink.Mode.Paint);

        // the side away from the light
        Span<V2> sh = stackalloc V2[2 * N + 4]; n = 0;
        for (int i = 0; i <= N; i++) sh[n++] = Ridge(i / (float)N * re);
        sh[n++] = new(x + 0.3f * w, y + 0.03f * h);
        for (int i = N; i > 0; i--) sh[n++] = Right(i / (float)N);
        k.Fill(sh[..n], s.Shade, s.Dark, s.Dark * 0.1f, Ink.Mode.Multiply);

        // snow on the head, with a torn lower edge
        float snow = s.SnowLine * M.Smooth(0.55f, 1f, big) * r.R(0.8f, 1.15f);
        if (s.SnowLine > 0.5f) snow = MathF.Max(snow, 0.4f);
        if (snow > 0.12f)
        {
            Span<V2> cap = stackalloc V2[40]; n = 0;
            for (int i = 8; i >= 0; i--) cap[n++] = Left(snow * i / 8f);
            for (int i = 1; i <= 8; i++) cap[n++] = Right(snow * i / 8f);
            int teeth = 9;
            for (int i = 1; i < teeth; i++)
            {
                float u = 1 - i / (float)teeth, v = snow * (i % 2 == 1 ? r.R(1.12f, 1.4f) : r.R(0.62f, 0.85f));
                cap[n++] = V2.Lerp(Left(v), Right(v), u);
            }
            k.Fill(cap[..n], White, 0.92f);
            n = 0;
            for (int i = 0; i <= 6; i++) sh[n++] = Ridge(snow * 0.95f * i / 6f);
            for (int i = 6; i > 0; i--) sh[n++] = Right(snow * 0.95f * i / 6f);
            k.Fill(sh[..n], C(168, 184, 208), 0.75f, Ink.Mode.Multiply);
        }

        // hatching: strokes that fall from the ridge into the shade
        Span<V2> q = stackalloc V2[4];
        float step = 5.2f / h / s.Hatch;
        for (float v0 = MathF.Max(0.05f, snow * 0.92f); v0 < re; v0 += step * r.R(0.75f, 1.3f))
        {
            float ue = r.R(0.35f, 0.85f), ve = MathF.Min(1f, v0 + r.R(0.1f, 0.24f) * (0.6f + 0.6f * v0));
            float u0 = r.R(0.01f, 0.09f);
            q[0] = V2.Lerp(Ridge(v0), Right(v0), u0);
            float vm = (v0 + ve) * 0.5f + 0.015f;
            q[1] = V2.Lerp(Ridge(vm), Right(vm), (u0 + ue) * 0.5f);
            q[2] = V2.Lerp(Ridge(ve), Right(ve), ue);
            k.Stroke(q[..3], 1.9f * pen, 1.5f * pen, 0.5f, s.Ink, 0.85f);
        }
        // a few of them again low on the right, so the foot is not empty
        for (int i = 0; i < 3 + 4 * big; i++)
        {
            float u = r.R(0.45f, 0.92f), v = r.R(0.45f, 0.82f), e = MathF.Min(1f, v + r.R(0.08f, 0.18f));
            q[0] = V2.Lerp(Ridge(v), Right(v), u); q[1] = V2.Lerp(Ridge(e), Right(e), u + 0.03f);
            k.Stroke(q[..2], 1.4f * pen, 1.2f * pen, 0.4f, s.Ink, 0.7f);
        }

        // spurs on the lit side: a rib with a little shade on its right
        int ribs = h > 95 ? r.I(1, 2) : h > 55 ? 1 : 0;
        for (int i = 0; i < ribs; i++)
        {
            float v0 = r.R(0.22f, 0.4f) + 0.2f * i, v1 = MathF.Min(0.97f, v0 + r.R(0.35f, 0.55f)), u1 = r.R(0.38f, 0.68f) - 0.12f * i;
            Span<V2> rib = stackalloc V2[5]; Span<V2> wedge = stackalloc V2[9];
            for (int j = 0; j < 5; j++)
            {
                float t = j / 4f, v = v0 + (v1 - v0) * t;
                rib[j] = V2.Lerp(Ridge(v), Left(v), u1 * MathF.Pow(t, 0.85f)) + new V2((j % 2 == 0 ? -1 : 1) * 0.014f * w * MathF.Min(1, j), 0);
                wedge[j] = rib[j];
                if (j > 0) wedge[9 - j] = rib[j] + new V2(0.1f * w * t * (1.2f - 0.5f * t), 0.02f * h);
            }
            if (v0 > snow * 0.8f || s.SnowLine > 0.5f) k.Fill(wedge, s.Shade, s.Dark * 0.6f, s.Dark * 0.25f, Ink.Mode.Multiply);
            k.Stroke(rib, 0.7f, 1.9f * pen, 0.6f, s.Ink, 0.9f, Ink.Mode.Paint, false);
            for (int j = 0; j < 3 + 3 * big; j++)
            {
                float t = r.R(0.25f, 0.95f); int f = Math.Min(3, (int)(t * 4));
                V2 a = V2.Lerp(rib[f], rib[f + 1], t * 4 - f);
                q[0] = a; q[1] = a + new V2(0.035f, 0.05f) * h * r.R(0.8f, 1.6f);
                k.Stroke(q[..2], 1.4f * pen, 1.1f * pen, 0.4f, s.Ink, 0.7f);
            }
        }
        // short marks that follow the slope on the lit side
        for (int i = 0; i < 2 + 5 * big; i++)
        {
            float v = r.R(MathF.Max(0.3f, snow), 0.85f), e = MathF.Min(0.98f, v + r.R(0.06f, 0.15f)), u = r.R(0.12f, 0.6f);
            q[0] = V2.Lerp(Left(v), Ridge(v), u); q[1] = V2.Lerp(Left(e), Ridge(e), u - 0.02f);
            k.Stroke(q[..2], 0.5f, 1.3f * pen, 0.4f, s.Ink, 0.6f);
        }

        // outlines last: thin towards the light, heavy on the shaded side
        Span<V2> o = stackalloc V2[N + 1]; Span<float> ow = stackalloc float[N + 1];
        for (int i = 0; i <= N; i++) { float v = i / (float)N; o[i] = Left(v); ow[i] = (2.6f - 1.2f * v) * pen * (i == N ? 0.4f : 1); }
        k.Line(o, ow, s.Ink, 0.95f);
        for (int i = 0; i <= N; i++) { float v = i / (float)N; o[i] = Right(v); ow[i] = (3.4f + 0.5f * MathF.Sin(v * 9) - 1.4f * v) * pen * (i == N ? 0.4f : 1); }
        k.Line(o, ow, s.Ink, 0.97f);
        for (int i = 0; i <= N; i++) { float v = i / (float)N; o[i] = Ridge(v * re); ow[i] = (2.5f - 1.9f * v) * pen; }
        k.Line(o, ow, s.Ink, 0.92f);
    }

    /// <summary>A table mountain of the dry south: flat top, upright cliff, slopes of fallen stone.</summary>
    public static void Mesa(Ink k, float x, float y, float w, float h, in Rock s, uint seed)
    {
        var r = new Rng(seed);
        float tl = x - r.R(0.26f, 0.32f) * w, tr = x + r.R(0.24f, 0.31f) * w, ty = y - h, cy = y - h * r.R(0.44f, 0.54f), edge = tl + (tr - tl) * r.R(0.5f, 0.66f);
        const int T = 8;
        Span<V2> top = stackalloc V2[T + 1], mid = stackalloc V2[T + 1];
        for (int i = 0; i <= T; i++)
        {
            float t = i / (float)T;
            top[i] = new(tl + (tr - tl) * t, ty + r.R(-0.02f, 0.035f) * h + (i == 0 || i == T ? 0.03f * h : 0));
            mid[i] = new(tl - 0.03f * w + (tr - tl + 0.06f * w) * t, cy + 0.05f * h * MathF.Sin(t * 3.1f) + r.R(-0.02f, 0.02f) * h);
        }
        V2 fl = new(x - 0.5f * w, y), fr = new(x + 0.5f * w, y), fm = new(edge + 0.05f * w, y + 0.07f * h);
        Span<V2> b = stackalloc V2[40]; int n = 0;
        b[n++] = fl; b[n++] = V2.Lerp(fl, mid[0], 0.55f) + new V2(0.02f * w, 0.05f * h);
        b[n++] = mid[0]; for (int i = 0; i <= T; i++) b[n++] = top[i]; b[n++] = mid[T];
        b[n++] = V2.Lerp(fr, mid[T], 0.55f) + new V2(-0.02f * w, 0.05f * h); b[n++] = fr; b[n++] = fm; b[n++] = new(x - 0.2f * w, y + 0.06f * h);
        k.Fill(b[..n], s.Lit, 0f, Ink.Mode.Cover); k.Fill(b[..n], s.Lit, s.Tint, 0.1f, Ink.Mode.Paint);
        // warm cliff, then the shaded half
        n = 0; for (int i = 0; i <= T; i++) b[n++] = top[i]; for (int i = T; i >= 0; i--) b[n++] = mid[i];
        k.Fill(b[..n], C(226, 176, 126), 0.6f, Ink.Mode.Multiply);
        n = 0; int e = (int)((edge - tl) / (tr - tl) * T);
        for (int i = e; i <= T; i++) b[n++] = top[i];
        b[n++] = mid[T]; b[n++] = V2.Lerp(fr, mid[T], 0.55f) + new V2(-0.02f * w, 0.05f * h); b[n++] = fr; b[n++] = fm; b[n++] = mid[e];
        k.Fill(b[..n], s.Shade, s.Dark, s.Dark * 0.25f, Ink.Mode.Multiply);
        // cracks down the cliff
        Span<V2> q = stackalloc V2[3];
        float pen = 0.8f + 0.3f * MathF.Min(1, h / 90f);
        for (float t = 0.02f; t < 0.99f; t += 6.5f / (tr - tl) * r.R(0.6f, 1.5f))
        {
            int i = Math.Min(T - 1, (int)(t * T)); float f = t * T - i;
            V2 a = V2.Lerp(top[i], top[i + 1], f), c = V2.Lerp(mid[i], mid[i + 1], f);
            bool dark = a.X > edge;
            float t0 = r.P(0.6f) ? 0.02f : r.R(0.1f, 0.4f), t1 = r.R(0.55f, 1f);
            if (!dark && r.P(0.35f)) continue;
            q[0] = V2.Lerp(a, c, t0); q[1] = V2.Lerp(a, c, (t0 + t1) / 2) + new V2(r.R(-1, 1), 0); q[2] = V2.Lerp(a, c, t1);
            k.Stroke(q, (dark ? 1.9f : 1.2f) * pen, 1.4f * pen, 0.5f, s.Ink, 0.85f);
        }
        // fallen stone: strokes down the slopes
        for (int i = 0; i < 6 + h / 10; i++)
        {
            float t = r.F(); bool dark = t > 0.55f; if (!dark && r.P(0.5f)) continue;
            int j = Math.Min(T - 1, (int)(t * T)); V2 a = V2.Lerp(mid[j], mid[j + 1], t * T - j), f = V2.Lerp(fl, fr, t);
            float v = r.R(0.12f, 0.55f), v2 = v + r.R(0.15f, 0.35f);
            q[0] = V2.Lerp(a, f, v); q[1] = V2.Lerp(a, f, v2);
            k.Stroke(q[..2], 1.4f * pen, 1.1f * pen, 0.4f, s.Ink, 0.7f);
        }
        k.Stroke(top, 1.8f * pen, 2.6f * pen, 2.8f * pen, s.Ink, 0.95f, Ink.Mode.Paint, false);
        k.Stroke(mid, 0.6f, 1.5f * pen, 1.2f * pen, s.Ink, 0.8f);
        q[0] = top[0]; q[1] = mid[0]; k.Stroke(q[..2], 2f * pen, 1.8f * pen, 1.6f * pen, s.Ink, 0.95f);
        q[0] = mid[0]; q[1] = V2.Lerp(fl, mid[0], 0.55f) + new V2(0.02f * w, 0.05f * h); q[2] = fl; k.Stroke(q, 1.7f * pen, 1.6f * pen, 0.6f, s.Ink, 0.95f);
        q[0] = top[T]; q[1] = mid[T]; k.Stroke(q[..2], 2.8f * pen, 2.8f * pen, 2.4f * pen, s.Ink, 0.95f);
        q[0] = mid[T]; q[1] = V2.Lerp(fr, mid[T], 0.55f) + new V2(-0.02f * w, 0.05f * h); q[2] = fr; k.Stroke(q, 2.6f * pen, 2.2f * pen, 0.8f, s.Ink, 0.95f);
        q[0] = top[e]; q[1] = V2.Lerp(top[e], mid[e], 0.5f) + new V2(2, 0); q[2] = mid[e]; k.Stroke(q, 2f * pen, 1.7f * pen, 1.2f * pen, s.Ink, 0.9f);
    }

    /// <summary>A fire mountain: a cone cut off at the top, its crater open, sometimes smoking.</summary>
    public static void Volcano(Ink k, float x, float y, float w, float h, in Rock s, bool smoke, uint seed)
    {
        var r = new Rng(seed);
        float cw = 0.085f * w, ty = y - h, pen = 0.8f + 0.3f * MathF.Min(1, h / 100f);
        var nl = Broken(ref r, 0.02f * w); var nr = Broken(ref r, 0.02f * w);
        V2 Left(float v) => new(x - cw - (0.5f * w - cw) * MathF.Pow(v, 1.22f) + At(nl, v), ty + h * v);
        V2 Right(float v) => new(x + cw + (0.5f * w - cw) * MathF.Pow(v, 1.22f) + At(nr, v), ty + h * v);
        if (smoke) Smoke(k, x + 2, ty - 2, h * 0.75f, ref r);
        const int N = 12;
        Span<V2> b = stackalloc V2[2 * N + 8]; int n = 0;
        for (int i = N; i >= 0; i--) b[n++] = Left(i / (float)N);
        b[n++] = new(x - 0.4f * cw, ty + 0.05f * h); b[n++] = new(x + 0.4f * cw, ty + 0.045f * h);
        for (int i = 0; i <= N; i++) b[n++] = Right(i / (float)N);
        b[n++] = new(x + 0.2f * w, y + 0.07f * h); b[n++] = new(x - 0.2f * w, y + 0.07f * h);
        k.Fill(b[..n], s.Lit, 0f, Ink.Mode.Cover); k.Fill(b[..n], s.Lit, s.Tint, 0.1f, Ink.Mode.Paint);
        n = 0; b[n++] = new(x + 0.3f * cw, ty + 0.05f * h);
        for (int i = 0; i <= N; i++) b[n++] = Right(i / (float)N);
        b[n++] = new(x + 0.32f * w, y + 0.035f * h); b[n++] = new(x + 0.13f * w, y + 0.05f * h); b[n++] = new(x + 0.075f * w, ty + 0.62f * h); b[n++] = new(x + 0.05f * w, ty + 0.3f * h);
        k.Fill(b[..n], s.Shade, s.Dark, 0f, Ink.Mode.Multiply);
        // the open mouth
        n = 0; for (int i = 0; i < 14; i++) { float a = i / 14f * 6.283f; b[n++] = new(x + cw * 1.02f * MathF.Cos(a), ty + 0.045f * h * MathF.Sin(a)); }
        k.Fill(b[..n], C(104, 48, 36), 0.95f);
        Span<V2> q = stackalloc V2[3];
        // strokes that run down the cone: from the rim, and on a big one again lower down, dense in the shade
        for (int row = 0; row < (h > 80 ? 3 : 1); row++)
            for (float u = 0.04f; u < 0.99f; u += r.R(0.03f, 0.055f) / (1 + 0.35f * row))
            {
                float edge = 0.55f + 0.04f * row; bool dark = u > edge; if (!dark && r.P(0.55f + 0.1f * row)) continue;
                float v0 = row * 0.27f + r.R(0.03f, dark ? 0.2f : 0.35f), v1 = MathF.Min(0.97f, v0 + r.R(0.2f, row == 0 ? 0.55f : 0.36f)), vm = (v0 + v1) / 2;
                if (v0 > 0.86f) continue;
                q[0] = V2.Lerp(Left(v0), Right(v0), u); q[1] = V2.Lerp(Left(vm), Right(vm), u); q[2] = V2.Lerp(Left(v1), Right(v1), u);
                k.Stroke(q, (dark ? 2f : 1.2f) * pen, 1.4f * pen, 0.4f, s.Ink, 0.85f - 0.1f * row);
            }
        Span<V2> o = stackalloc V2[N + 1];
        for (int i = 0; i <= N; i++) o[i] = Left(i / (float)N); k.Stroke(o, 2.2f * pen, 2f * pen, 0.7f, s.Ink, 0.95f, Ink.Mode.Paint, false);
        for (int i = 0; i <= N; i++) o[i] = Right(i / (float)N); k.Stroke(o, 3f * pen, 2.8f * pen, 0.8f, s.Ink, 0.95f, Ink.Mode.Paint, false);
        for (int i = 0; i <= N; i++) { float a = i / (float)N * 6.283f; o[i] = new(x + cw * 1.02f * MathF.Cos(a), ty + 0.045f * h * MathF.Sin(a)); }
        k.Stroke(o, 1.8f * pen, 2f * pen, 1.8f * pen, s.Ink, 0.95f);
    }

    static void Smoke(Ink k, float x, float y, float h, ref Rng r)
    {
        // a plume of puffs that leans with the wind and grows. Ink first, then the light insides: only the outer line stays
        const int N = 9;
        Span<V2> c = stackalloc V2[N]; Span<float> rad = stackalloc float[N]; Span<V2> p = stackalloc V2[24]; Span<V2> q = stackalloc V2[5];
        for (int i = 0; i < N; i++)
        {
            float t = i / (N - 1f);
            c[i] = new(x + 0.75f * h * MathF.Pow(t, 1.4f) + (i % 2 == 0 ? -1 : 1) * 0.07f * h * t, y - h * t * (1 - 0.15f * t)); rad[i] = h * (0.045f + 0.115f * t) * r.R(0.85f, 1.2f) * (i == N - 1 ? 0.8f : 1);
        }
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < N; i++)
            {
                float g = rad[i] + (pass == 0 ? 1.1f : -0.7f);
                for (int j = 0; j < 24; j++) { float a = j / 24f * 6.283f; p[j] = new(c[i].X + g * 1.1f * MathF.Cos(a), c[i].Y + g * MathF.Sin(a)); }
                k.Fill(p, pass == 0 ? C(66, 58, 56) : C(192 + 3 * i, 185 + 3 * i, 176 + 3 * i), pass == 0 ? 0.9f : 1f);
            }
        for (int i = 2; i < N; i += 2)       // a curl in the bigger ones
        {
            float g = rad[i] * 0.6f;
            for (int j = 0; j < 5; j++) { float a = -0.7f + j * 0.7f; q[j] = new(c[i].X + g * MathF.Cos(a), c[i].Y + g * MathF.Sin(a)); }
            k.Stroke(q, 0.4f, 1.3f, 0.4f, C(90, 80, 78), 0.6f);
        }
    }

    // ==================================================================== hills, dunes, small things

    public static void Hill(Ink k, float x, float y, float w, float h, in Rock s, Ink.Col lit, uint seed)
    {
        var r = new Rng(seed);
        float px = x + r.R(-0.1f, 0.06f) * w;
        Span<V2> c = stackalloc V2[5] { new(x - 0.5f * w, y), new(x - 0.27f * w, y - 0.62f * h), new(px, y - h), new(x + 0.27f * w, y - 0.6f * h), new(x + 0.5f * w, y + 0.03f * h) };
        Span<V2> b = stackalloc V2[80]; int n = Ink.Spline(c, b, false, 5f);
        b[n++] = new(x + 0.2f * w, y + 0.12f * h); b[n++] = new(x - 0.2f * w, y + 0.12f * h);
        k.Fill(b[..n], lit, 0f, Ink.Mode.Cover); k.Fill(b[..n], lit, 0.5f, 0f, Ink.Mode.Paint);
        Span<V2> sh = stackalloc V2[7] { new(px + 0.02f * w, y - 0.98f * h), new(x + 0.27f * w, y - 0.6f * h), new(x + 0.42f * w, y - 0.18f * h), c[4], new(x + 0.33f * w, y + 0.02f * h), new(x + 0.22f * w, y - 0.38f * h), new(x + 0.1f * w, y - 0.78f * h) };
        k.Fill(sh, s.Shade, 0.7f, 0.0f, Ink.Mode.Multiply);
        Span<V2> q = stackalloc V2[3];
        int m = 5 + (int)(w / 16);
        for (int i = 0; i < m; i++)
        {
            float t = (i + r.R(0.2f, 0.8f)) / m, bx = px + 0.02f * w + t * 0.4f * w, by = y - h * (1 - 0.95f * t * t) + 3;
            float l = h * r.R(0.25f, 0.5f) * (1 - 0.4f * t);
            q[0] = new(bx, by); q[1] = new(bx + 0.14f * l, by + 0.5f * l); q[2] = new(bx + 0.35f * l, by + l);
            k.Stroke(q, 1.5f, 1.2f, 0.4f, s.Ink, 0.75f);
        }
        k.Stroke(c, 0.6f, 2.5f, 1.1f, s.Ink, 0.92f);
    }

    /// <summary>A dune: one long bent crest, the steep side in shade under it, wind lines on the back.</summary>
    public static void Dune(Ink k, float x, float y, float w, float h, uint seed)
    {
        var r = new Rng(seed);
        Ink.Col ink = C(122, 78, 40);
        float px = x + r.R(-0.06f, 0.14f) * w;
        Span<V2> c = stackalloc V2[5] { new(x - 0.5f * w, y), new(x - 0.24f * w, y - 0.52f * h), new(px, y - h), new(x + 0.2f * w, y - 0.5f * h), new(x + 0.5f * w, y + 0.06f * h) };
        // the edge between light and shade: an S from the crest to the foot
        Span<V2> e = stackalloc V2[4] { c[2], new(px - 0.07f * w, y - 0.62f * h), new(px + 0.05f * w, y - 0.28f * h), new(px - 0.03f * w, y + 0.12f * h) };
        Span<V2> b = stackalloc V2[96]; int n = Ink.Spline(c, b, false, 6f);
        b[n++] = new(x + 0.1f * w, y + 0.16f * h); b[n++] = new(x - 0.2f * w, y + 0.1f * h);
        k.Fill(b[..n], C(250, 226, 160), 0f, Ink.Mode.Cover); k.Fill(b[..n], C(250, 228, 164), 0.55f, 0f, Ink.Mode.Paint);
        n = Ink.Spline(e, b, false, 6f);
        b[n++] = c[4]; b[n++] = new(x + 0.33f * w, y - 0.27f * h); b[n++] = c[3]; b[n++] = new(px + 0.08f * w, y - 0.88f * h);
        k.Fill(b[..n], C(214, 160, 100), 0.9f, 0.0f, Ink.Mode.Multiply);
        k.Stroke(e, 1.8f, 1.6f, 0.4f, ink, 0.8f);
        k.Stroke(c, 0.5f, 2.4f, 0.7f, ink, 0.9f);
        Span<V2> q = stackalloc V2[3];
        int lines = (int)(w / 26);
        for (int i = 1; i <= lines; i++)
        {
            float t = i / (lines + 1f), yy = y - h * (0.72f - 0.7f * t), xa = x - w * (0.12f + 0.24f * t) + r.R(-3, 3), l = w * r.R(0.12f, 0.22f);
            q[0] = new(xa, yy); q[1] = new(xa + l * 0.5f, yy - 0.05f * h); q[2] = new(xa + l, yy + 0.03f * h);
            k.Stroke(q, 0.4f, 1.1f, 0.4f, ink, 0.55f);
        }
    }

    /// <summary>A loose wind line in the sand.</summary>
    public static void Ripple(Ink k, float x, float y, float w, uint seed)
    {
        var r = new Rng(seed);
        float a = r.R(3, 6);
        Span<V2> q = stackalloc V2[4] { new(x - 0.5f * w, y + 1), new(x - 0.16f * w, y - a), new(x + 0.16f * w, y + 0.2f * a), new(x + 0.5f * w, y - 0.3f * a) };
        k.Stroke(q, 0.4f, 1.6f, 0.4f, C(150, 100, 52), 0.65f);
    }

    public static void Grass(Ink k, float x, float y, float s, Ink.Col ink, uint seed)
    {
        var r = new Rng(seed);
        Span<V2> q = stackalloc V2[3];
        int n = r.I(3, 5);
        for (int i = 0; i < n; i++)
        {
            float t = (i + 0.5f) / n - 0.5f, l = s * r.R(0.65f, 1f) * (1 - 0.8f * t * t), bx = x + t * s * 0.5f;
            q[0] = new(bx, y); q[1] = new(bx + t * s * 0.25f, y - 0.6f * l); q[2] = new(bx + t * s * 0.9f, y - l);
            k.Stroke(q, 1.5f, 1.3f, 0.4f, ink, 0.7f);
        }
    }

    /// <summary>A crack in burnt ground.</summary>
    public static void Crack(Ink k, float x, float y, float s, Ink.Col ink, uint seed)
    {
        var r = new Rng(seed);
        Span<V2> q = stackalloc V2[5]; float a = r.R(-0.4f, 0.4f);
        for (int i = 0; i < 5; i++) q[i] = new(x + (i / 4f - 0.5f) * s, y + a * (i / 4f - 0.5f) * s + (i % 2 == 0 ? -1 : 1) * r.R(1, 4));
        k.Stroke(q, 0.4f, 1.7f, 0.4f, ink, 0.6f, Ink.Mode.Paint, false);
        Span<V2> b = stackalloc V2[2] { q[2], q[2] + new V2(r.R(-6, 6), r.R(5, 9)) };
        k.Stroke(b, 1.2f, 0.9f, 0.4f, ink, 0.6f);
    }

    /// <summary>Two little waves in the open sea.</summary>
    public static void Wave(Ink k, float x, float y, float s, Ink.Col ink, float a, uint seed)
    {
        var r = new Rng(seed);
        Span<V2> q = stackalloc V2[5];
        float side = (r.P(0.5f) ? 1 : -1) * r.R(0.25f, 0.6f); int crests = r.I(1, 3);
        for (int j = 0; j < crests; j++)
        {
            float bx = x + j * side * s, by = y + j * s * 0.22f, l = s * (j == 0 ? 1 : 0.6f);
            for (int i = 0; i < 5; i++) q[i] = new(bx + (i / 4f - 0.5f) * l, by + (i % 2 == 0 ? 0.05f : -0.09f) * l);
            k.Stroke(q, 0.4f, 1.8f, 0.4f, ink, a);
        }
    }

    // ==================================================================== trees

    /// <summary>A round leafy tree.</summary>
    public static void Broadleaf(Ink k, float x, float y, float s, Ink.Col leaf, uint seed)
    {
        var r = new Rng(seed);
        float rw = s * r.R(0.4f, 0.48f), rh = s * r.R(0.36f, 0.43f), cy = y - s * 0.6f;
        Ink.Col ink = C(44, 44, 26);
        Span<V2> q = stackalloc V2[2] { new(x, y), new(x + r.R(-1, 1), cy) };
        k.Stroke(q, 3.4f, 2.6f, 2.4f, C(74, 52, 34), 1f);
        const int N = 40;
        Span<V2> p = stackalloc V2[N + 1]; Span<float> w = stackalloc float[N + 1];
        int lobes = r.I(6, 8); float ph = r.R(0, 6);
        for (int i = 0; i <= N; i++)
        {
            float a = i / (float)N * 6.2832f, bump = 0.86f + 0.2f * MathF.Abs(MathF.Sin(lobes * a * 0.5f + ph));
            p[i] = new(x + rw * bump * MathF.Cos(a), cy + rh * bump * MathF.Sin(a));
            w[i] = 1.7f + 0.8f * MathF.Max(-0.3f, MathF.Cos(a - 0.7f));
        }
        if (lobes % 2 == 1) p[N] = p[0];
        k.Fill(p[..N], leaf, 1f);
        // shade low on the right
        Span<V2> c = stackalloc V2[22]; int n = 0;
        for (int i = 0; i <= 10; i++) { float a = -0.75f + i / 10f * 3f; c[n++] = new(x + rw * 0.96f * MathF.Cos(a), cy + rh * 0.96f * MathF.Sin(a)); }
        for (int i = 10; i >= 0; i--) { float a = -0.75f + i / 10f * 3f; c[n++] = new(x - rw * 0.14f + rw * 0.55f * MathF.Cos(a), cy - rh * 0.16f + rh * 0.6f * MathF.Sin(a)); }
        k.Fill(c, C(112, 124, 96), 0.75f, Ink.Mode.Multiply);
        // light on the head
        Span<V2> hl = stackalloc V2[10];
        for (int i = 0; i < 10; i++) { float a = i / 10f * 6.2832f; hl[i] = new(x - rw * 0.32f + rw * 0.34f * MathF.Cos(a), cy - rh * 0.38f + rh * 0.28f * MathF.Sin(a)); }
        k.Fill(hl, C(238, 238, 178), 0.2f);
        // a few curls of leaves
        Span<V2> u = stackalloc V2[4];
        for (int i = 0; i < 4; i++)
        {
            // small bumps like the rim, turned to the light, strung down the shaded side
            float a = -0.6f + 0.75f * i + r.R(-0.2f, 0.2f), ux = x + rw * 0.42f * MathF.Cos(a) + rw * 0.05f, uy = cy + rh * 0.42f * MathF.Sin(a), l = s * r.R(0.07f, 0.1f), ca = MathF.Cos(a), sa = MathF.Sin(a);
            V2 at(float o, float t) => new(ux + l * (o * ca - t * sa), uy + l * (o * sa + t * ca));
            u[0] = at(-0.4f, -1); u[1] = at(0.4f, -0.6f); u[2] = at(0.5f, 0.5f); u[3] = at(-0.3f, 0.9f);
            k.Stroke(u, 0.6f, 1.4f, 0.6f, ink, 0.6f);
        }
        k.Line(p, w, ink, 0.92f);
    }

    /// <summary>A fir with drooping boughs; snow lies on it in the north.</summary>
    public static void Fir(Ink k, float x, float y, float s, Ink.Col leaf, bool snow, uint seed)
    {
        var r = new Rng(seed);
        Ink.Col ink = snow ? C(40, 50, 62) : C(30, 40, 28);
        float hw = s * r.R(0.21f, 0.26f), top = y - s, foot = y - s * 0.12f, lean = r.R(-1.2f, 1.2f);
        Span<V2> q = stackalloc V2[2] { new(x, y), new(x, foot - 2) };
        k.Stroke(q, 3f, 2.8f, 2.8f, C(66, 48, 36), 1f);
        int tiers = r.I(3, 4);
        Span<V2> p = stackalloc V2[2 * tiers * 2 + 1]; int n = 0;
        // down the right side, back up the left one
        p[n++] = new(x + lean, top);
        for (int i = 1; i <= tiers; i++)
        {
            float t = i / (float)tiers, yy = top + (foot - top) * t;
            p[n++] = new(x + hw * (0.25f + 0.75f * t) * r.R(0.9f, 1.1f), yy + r.R(-0.5f, 1.5f));
            if (i < tiers) p[n++] = new(x + hw * (0.25f + 0.75f * t) * 0.45f, yy - 0.03f * s);
        }
        int right = n;
        for (int i = tiers; i >= 1; i--)
        {
            float t = i / (float)tiers, yy = top + (foot - top) * t;
            p[n++] = new(x - hw * (0.25f + 0.75f * t) * r.R(0.9f, 1.1f), yy + r.R(-0.5f, 1.5f));
            if (i > 1) p[n++] = new(x - hw * (0.25f + 0.75f * (i - 1) / tiers) * 0.45f, top + (foot - top) * (i - 1) / tiers - 0.03f * s);
        }
        k.Fill(p[..n], leaf, 1f);
        Span<V2> sh = stackalloc V2[right + 1];
        for (int i = 0; i < right; i++) sh[i] = p[i];
        sh[right] = new(x - 0.12f * hw, foot);
        k.Fill(sh, snow ? C(146, 168, 184) : C(110, 124, 108), 0.85f, Ink.Mode.Multiply);
        // the boughs: short falling strokes
        Span<V2> b = stackalloc V2[3];
        for (int i = 1; i <= tiers; i++)
        {
            float t = (i - 0.35f) / tiers, yy = top + (foot - top) * t, l = hw * (0.2f + 0.65f * t);
            b[0] = new(x + 0.1f * l, yy - 0.05f * s); b[1] = new(x + 0.5f * l, yy); b[2] = new(x + 0.85f * l, yy + 0.05f * s);
            k.Stroke(b, 1.4f, 1.3f, 0.5f, ink, 0.8f);
            if (snow && i > 1 || r.P(0.4f)) { b[0] = new(x - 0.1f * l, yy - 0.02f * s); b[1] = new(x - 0.45f * l, yy + 0.03f * s); b[2] = new(x - 0.75f * l, yy + 0.07f * s); k.Stroke(b, 0.5f, 1.2f, 0.5f, ink, 0.7f); }
        }
        Span<float> w = stackalloc float[n + 1]; Span<V2> o = stackalloc V2[n + 1];
        for (int i = 0; i <= n; i++) { o[i] = p[i % n]; w[i] = i < right ? 2.3f : 1.6f; }
        k.Line(o, w, ink, 0.92f);
    }

    /// <summary>The flat-headed tree of the dry grassland.</summary>
    public static void Acacia(Ink k, float x, float y, float s, Ink.Col leaf, uint seed)
    {
        var r = new Rng(seed);
        Ink.Col wood = C(76, 52, 32), ink = C(58, 50, 24);
        float cy = y - s * 0.72f, rw = s * r.R(0.5f, 0.62f), rh = s * r.R(0.17f, 0.22f), l = r.R(-0.05f, 0.05f) * s;
        Span<V2> q = stackalloc V2[3] { new(x, y), new(x + l, y - 0.35f * s), new(x + l - 0.24f * s, cy) };
        k.Stroke(q, 3f, 2.3f, 1.4f, wood, 1f);
        q[0] = new(x + l * 0.8f, y - 0.3f * s); q[1] = new(x + l + 0.09f * s, y - 0.5f * s); q[2] = new(x + l + 0.27f * s, cy);
        k.Stroke(q, 2.2f, 1.9f, 1.3f, wood, 1f);
        const int N = 32;
        Span<V2> p = stackalloc V2[N + 1]; Span<float> w = stackalloc float[N + 1]; float ph = r.R(0, 6);
        for (int i = 0; i <= N; i++)
        {
            float a = i / (float)N * 6.2832f, bump = 0.88f + 0.16f * MathF.Abs(MathF.Sin(4 * a + ph)), sn = MathF.Sin(a);
            p[i] = new(x + l + rw * bump * MathF.Cos(a), cy + rh * bump * (sn > 0 ? 0.55f * sn : sn));
            w[i] = sn > 0 ? 2.3f : 1.6f;
        }
        k.Fill(p[..N], leaf, 1f);
        Span<V2> sh = stackalloc V2[6] { new(x + l - 0.7f * rw, cy + 0.1f * rh), new(x + l + 0.2f * rw, cy - 0.05f * rh), new(x + l + 0.75f * rw, cy - 0.55f * rh), new(x + l + 0.95f * rw, cy), new(x + l + 0.5f * rw, cy + 0.42f * rh), new(x + l - 0.5f * rw, cy + 0.42f * rh) };
        k.Fill(sh, C(128, 128, 88), 0.75f, Ink.Mode.Multiply);
        k.Line(p, w, ink, 0.9f);
    }

    /// <summary>A dead tree: bare bent branches.</summary>
    public static void Dead(Ink k, float x, float y, float s, Ink.Col ink, uint seed)
    {
        var r = new Rng(seed);
        float l = r.R(-0.16f, 0.16f) * s;
        Span<V2> t = stackalloc V2[4] { new(x, y), new(x + 0.3f * l, y - 0.32f * s), new(x + l + r.R(-2, 2), y - 0.62f * s), new(x + 1.3f * l, y - s) };
        k.Stroke(t, 4f, 2.6f, 0.6f, ink, 0.95f);
        Span<V2> q = stackalloc V2[3];
        int n = r.I(3, 5); float side = r.P(0.5f) ? 1 : -1;
        for (int i = 0; i < n; i++, side = -side)
        {
            float u = 0.36f + 0.5f * i / n + r.R(-0.03f, 0.03f), v = u * 3; int j = Math.Min(2, (int)v);
            V2 a = V2.Lerp(t[j], t[j + 1], v - j); float len = s * r.R(0.26f, 0.42f) * (1.15f - 0.7f * u);
            q[0] = a; q[1] = a + new V2(side * 0.6f * len, -0.25f * len); q[2] = a + new V2(side * (0.75f + r.R(0, 0.3f)) * len, -r.R(0.75f, 1.05f) * len);
            k.Stroke(q, 2.1f, 1.6f, 0.5f, ink, 0.95f);
            V2 m = q[1]; q[0] = m; q[1] = m + new V2(side * 0.32f * len, -0.06f * len); q[2] = m + new V2(side * 0.62f * len, r.R(-0.3f, 0.12f) * len);
            k.Stroke(q, 1.4f, 1.1f, 0.4f, ink, 0.9f);
        }
        q[0] = new(x - 0.1f * s, y + 1); q[1] = new(x, y - 0.03f * s); q[2] = new(x + 0.13f * s, y + 1.5f);
        k.Stroke(q, 0.6f, 1.8f, 0.6f, ink, 0.85f);
    }

    /// <summary>A dead spruce: a bare pole with broken, hanging boughs.</summary>
    public static void Snag(Ink k, float x, float y, float s, Ink.Col ink, uint seed)
    {
        var r = new Rng(seed);
        float l = r.R(-0.07f, 0.07f) * s;
        Span<V2> q = stackalloc V2[3] { new(x, y), new(x + 0.4f * l, y - 0.5f * s), new(x + l, y - s) };
        k.Stroke(q, 3.8f, 2.6f, 0.6f, ink, 0.95f);
        int n = r.I(6, 9);
        for (int i = 0; i < n; i++)
        {
            float t = 0.24f + 0.68f * i / n + r.R(-0.02f, 0.02f), side = i % 2 == 0 ? 1 : -1, len = s * (0.28f - 0.2f * t) * r.R(0.55f, 1.25f), bx = x + l * t;
            q[0] = new(bx, y - t * s); q[1] = new(bx + side * 0.6f * len, y - t * s + 0.1f * len); q[2] = new(bx + side * len, y - t * s + r.R(0.35f, 0.65f) * len);
            k.Stroke(q, 1.9f, 1.4f, 0.5f, ink, 0.95f);
        }
    }

    public static void Palm(Ink k, float x, float y, float s, uint seed)
    {
        var r = new Rng(seed);
        float l = r.R(-0.22f, 0.22f) * s; V2 top = new(x + l, y - 0.72f * s);
        Span<V2> t = stackalloc V2[3] { new(x, y), new(x + 0.2f * l, y - 0.4f * s), top };
        k.Stroke(t, 3.6f, 2.8f, 2.4f, C(92, 62, 36), 1f);
        Span<V2> q = stackalloc V2[3];
        for (int i = 0; i < 7; i++)
        {
            float a = -3.35f + i * 0.6f + r.R(-0.12f, 0.12f), len = s * r.R(0.36f, 0.46f);
            q[0] = top; q[1] = top + new V2(0.6f * len * MathF.Cos(a), 0.55f * len * MathF.Sin(a) - 0.12f * len); q[2] = top + new V2(len * MathF.Cos(a), 0.6f * len * MathF.Sin(a) + 0.3f * len);
            k.Stroke(q, 2.2f, 5.2f, 0.8f, C(44, 50, 24), 0.95f);
            k.Stroke(q, 1f, 2.8f, 0.4f, C(112, 138, 62), 0.95f);
        }
    }
}
