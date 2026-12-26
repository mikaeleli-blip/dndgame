namespace WorldGen;

/// <summary>The show pieces of the parchment map: compass rose, ships, sea serpent, harbour town.</summary>
public static class Decor
{
    static Ink.Col C(float r, float g, float b) => new(r, g, b);
    public static readonly Ink.Col Sepia = C(52, 38, 30), Cream = C(240, 226, 190), Red = C(158, 62, 44), Gold = C(206, 160, 78), Navy = C(48, 72, 92), Water = C(44, 78, 96);

    /// <summary>A pen that draws in its own small coordinates: scale, place, mirror.</summary>
    readonly struct Frame
    {
        public readonly Ink K; public readonly float X, Y, S; public readonly int Flip;
        public Frame(Ink k, float x, float y, float s, int flip = 1) { K = k; X = x; Y = y; S = s; Flip = flip; }
        public V2 P(float x, float y) => new(X + x * S * Flip, Y + y * S);
        V2[] Pts(float[] a, bool smooth)
        {
            var p = new V2[a.Length / 2];
            for (int i = 0; i < p.Length; i++) p[i] = P(a[2 * i], a[2 * i + 1]);
            if (!smooth) return p;
            Span<V2> b = stackalloc V2[250]; int n = Ink.Spline(p, b, true, 4f);
            return b[..n].ToArray();
        }
        public V2[] Shape(bool smooth, params float[] a) => Pts(a, smooth);
        public void Fill(V2[] p, Ink.Col c, float a = 1, Ink.Mode m = Ink.Mode.Paint) => K.Fill(p, c, a, m);
        public void Outline(V2[] p, float w, Ink.Col c, float a = 0.95f)
        {
            Span<V2> o = stackalloc V2[p.Length + 1]; Span<float> ow = stackalloc float[p.Length + 1];
            for (int i = 0; i <= p.Length; i++) { o[i] = p[i % p.Length]; ow[i] = w * (1 + 0.15f * MathF.Sin(i * 0.8f)); }
            K.Line(o, ow, c, a);
        }
        public void Pen(float w0, float wm, float w1, Ink.Col c, float al, bool smooth, params float[] a) => K.Stroke(Pts(a, false), w0, wm, w1, c, al, Ink.Mode.Paint, smooth);
    }

    static V2[] Ring(float x, float y, float r)
    {
        int n = Math.Clamp((int)(r * 0.9f), 16, 220); var p = new V2[n];
        for (int i = 0; i < n; i++) { float a = i * 6.28319f / n; p[i] = new(x + r * MathF.Cos(a), y + r * MathF.Sin(a)); }
        return p;
    }
    static void Circle(Ink k, float x, float y, float r, float w, Ink.Col c, float a = 0.95f)
    {
        var p = Ring(x, y, r); var o = new V2[p.Length + 1]; var ow = new float[o.Length];
        for (int i = 0; i < o.Length; i++) { o[i] = p[i % p.Length]; ow[i] = w * (1 + 0.1f * MathF.Sin(i * 0.37f)); }
        k.Line(o, ow, c, a);
    }

    // ==================================================================== compass rose

    public static void Compass(Ink k, float x, float y, float R)
    {
        var ink = Sepia;
        k.Fill(Ring(x, y, R * 0.80f), Cream, 0.55f);
        k.Fill(Ring(x, y, R * 0.80f), C(226, 206, 160), 0.0f, 0.35f, Ink.Mode.Multiply);
        k.Fill(Ring(x, y, R * 0.56f), Cream, 0.5f);
        Circle(k, x, y, R * 0.80f, 3.4f, ink); Circle(k, x, y, R * 0.765f, 1.4f, ink, 0.8f); Circle(k, x, y, R * 0.68f, 1.8f, ink, 0.85f); Circle(k, x, y, R * 0.56f, 1.2f, ink, 0.6f);
        V2 At(float a, float r) => new(x + r * R * MathF.Sin(a), y - r * R * MathF.Cos(a));
        var q = new V2[2]; var t = new V2[4];
        for (int i = 0; i < 72; i++)
        {
            float a = i * 6.28319f / 72, b = (i + 1) * 6.28319f / 72;
            if (i % 2 == 0) { t[0] = At(a, 0.765f); t[1] = At(b, 0.765f); t[2] = At(b, 0.735f); t[3] = At(a, 0.735f); k.Fill(t, ink, 0.85f); }
            if (i % 9 != 0) { q[0] = At(a, 0.735f); q[1] = At(a, i % 3 == 0 ? 0.68f : 0.71f); k.Stroke(q, 1.4f, 1.3f, 1f, ink, 0.8f); }
        }
        Circle(k, x, y, R * 0.735f, 1.1f, ink, 0.8f);
        // points of the star, the least ones first; every point is half light, half dark
        void Point(float a, float len, float waist, float spread, Ink.Col light, Ink.Col dark)
        {
            V2 tip = At(a, len), l = At(a - spread, waist), r = At(a + spread, waist), o = new(x, y);
            k.Fill(new[] { tip, l, o }, light, 1f); k.Fill(new[] { tip, r, o }, dark, 1f);
            var w = new[] { 2.2f, 1.6f, 2.2f, 1.6f };
            k.Line(new[] { tip, l, o, tip }, w, ink, 0.95f);
            k.Line(new[] { tip, r, o, tip }, w, ink, 0.95f);
            // fine hatching on the light half, along the edge
            for (int i = 1; i < 9; i++) { float u = i / 9f; V2 h = V2.Lerp(tip, o, u); k.Stroke(new[] { h, V2.Lerp(h, V2.Lerp(tip, l, u * 0.99f), 0.45f) }, 1.1f, 0.9f, 0.4f, ink, 0.45f); }
        }
        const float P8 = 0.785398f;
        for (int i = 0; i < 8; i++) Point((i + 0.5f) * P8, 0.6f, 0.15f, 0.2f, Cream, Gold);
        for (int i = 0; i < 4; i++) Point((i * 2 + 1) * P8, 0.74f, 0.18f, 0.32f, Cream, Navy);
        for (int i = 0; i < 4; i++) Point(i * 2 * P8, i == 0 ? 0.98f : 0.95f, 0.2f, 0.4f, Cream, Red);
        k.Fill(Ring(x, y, R * 0.085f), Gold, 1f); Circle(k, x, y, R * 0.085f, 2.4f, ink); Circle(k, x, y, R * 0.04f, 1.6f, ink);
        // the lily of the north
        var f = new Frame(k, x, y - R * 0.97f, R * 0.2f);
        var mid = f.Shape(true, 0, -0.98f, 0.13f, -0.6f, 0.1f, -0.3f, 0, 0.0f, -0.1f, -0.3f, -0.13f, -0.6f);
        for (int s = -1; s <= 1; s += 2)
        {
            var wing = f.Shape(true, s * 0.08f, -0.08f, s * 0.2f, -0.5f, s * 0.42f, -0.72f, s * 0.6f, -0.55f, s * 0.52f, -0.34f, s * 0.42f, -0.42f, s * 0.34f, -0.42f, s * 0.22f, -0.2f);
            f.Fill(wing, Red); f.Outline(wing, 2f, ink);
        }
        f.Fill(mid, Red); f.Outline(mid, 2.2f, ink);
        var bar = f.Shape(false, -0.26f, -0.14f, 0.26f, -0.14f, 0.26f, -0.02f, -0.26f, -0.02f); f.Fill(bar, Gold); f.Outline(bar, 1.8f, ink);
    }

    // ==================================================================== at sea

    /// <summary>Water lines under something that floats.</summary>
    static void Lap(Frame f, float x0, float x1, float y, int rows, uint seed)
    {
        var r = new Rng(seed);
        for (int j = 0; j < rows; j++)
            for (float x = x0 - 0.02f * j; x < x1 + 0.02f * j; )
            {
                float l = r.R(0.07f, 0.17f), yy = y + j * 0.034f + r.R(-0.005f, 0.005f);
                if (r.P(0.86f - 0.13f * j)) f.Pen(0.5f, 2f - 0.25f * j, 0.5f, Water, 0.85f - 0.13f * j, true, x, yy, x + l * 0.3f, yy - 0.011f, x + l * 0.65f, yy + 0.009f, x + l, yy - 0.003f);
                x += l + r.R(0.015f, 0.05f);
            }
    }

    /// <summary>The sea in front: puts the bare water back below a line of waves, so what floats sits in it.</summary>
    static void Sea(Frame f, float x0, float x1)
    {
        var p = new List<float> { x0, 0.06f }; int n = (int)((x1 - x0) / 0.03f);
        for (int i = 0; i <= n; i++) { p.Add(x0 + (x1 - x0) * i / n); p.Add(-0.012f + (i % 2 == 0 ? 0.007f : -0.007f) + 0.006f * MathF.Sin(i * 1.7f)); }
        p.Add(x1); p.Add(0.06f);
        f.Fill(f.Shape(true, p.ToArray()), C(214, 226, 214), 0f, Ink.Mode.Cover);
    }

    /// <summary>A three-masted ship under sail, s pixels long, heading east (or west with flip -1).</summary>
    public static void Ship(Ink k, float x, float y, float s, int flip, bool striped, uint seed)
    {
        var f = new Frame(k, x, y, s, flip); var ink = Sepia; float pen = s / 150f;
        // masts and bowsprit
        f.Pen(2.6f * pen, 2.6f * pen, 1.6f * pen, ink, 1, false, 0.36f, -0.26f, 0.6f, -0.4f);
        f.Pen(3f * pen, 2.8f * pen, 1.8f * pen, ink, 1, false, -0.01f, -0.15f, -0.01f, -1.0f);
        f.Pen(2.8f * pen, 2.4f * pen, 1.6f * pen, ink, 1, false, 0.23f, -0.2f, 0.24f, -0.84f);
        f.Pen(2.6f * pen, 2.2f * pen, 1.4f * pen, ink, 1, false, -0.3f, -0.25f, -0.31f, -0.74f);
        // stays
        f.Pen(0.9f, 1f, 0.9f, ink, 0.7f, false, 0.58f, -0.39f, 0.24f, -0.82f); f.Pen(0.9f, 1f, 0.9f, ink, 0.7f, false, 0.24f, -0.8f, -0.01f, -0.97f);
        f.Pen(0.9f, 1f, 0.9f, ink, 0.7f, false, -0.01f, -0.95f, -0.31f, -0.72f); f.Pen(0.9f, 1f, 0.9f, ink, 0.7f, false, -0.31f, -0.7f, -0.47f, -0.34f);
        // sails: yard above, foot below, both sides blown forward
        void Sail(float cx, float top, float bot, float wt, float wb, float blow)
        {
            float m = (top + bot) / 2;
            var p = f.Shape(true, cx - wt, top, cx, top - 0.008f, cx + wt, top, cx + (wt + wb) / 2 + blow, m, cx + wb + blow * 0.35f, bot, cx + blow * 0.5f, bot - 0.045f, cx - wb + blow * 0.2f, bot, cx - (wt + wb) / 2 + blow * 0.7f, m);
            f.Fill(p, C(246, 236, 208));
            if (striped)
                for (int i = 0; i < 2; i++)
                {
                    float a = -0.62f + 0.85f * i, b = a + 0.4f;
                    var st = f.Shape(true, cx + a * wt, top, cx + b * wt, top, cx + b * (wt + wb) / 2 + blow * 0.85f, m, cx + b * wb + blow * 0.35f, bot - 0.025f, cx + a * wb + blow * 0.3f, bot - 0.025f, cx + a * (wt + wb) / 2 + blow * 0.8f, m);
                    f.Fill(st, Red, 0.8f);
                }
            var sh = f.Shape(true, cx + wt * 0.55f, top + 0.01f, cx + wt, top, cx + (wt + wb) / 2 + blow, m, cx + wb + blow * 0.35f, bot, cx + blow * 0.5f, bot - 0.045f, cx + wb * 0.5f + blow * 0.7f, m + 0.05f);
            f.Fill(sh, C(176, 160, 140), 0.65f, Ink.Mode.Multiply);
            f.Outline(p, 1.9f * pen, ink);
            f.Pen(2.4f * pen, 2.8f * pen, 2.2f * pen, ink, 1, false, cx - wt - 0.025f, top, cx + wt + 0.025f, top);
            for (int i = 0; i < 3; i++) { float u = -0.5f + 0.5f * i; f.Pen(1f, 1.1f, 0.4f, ink, 0.5f, true, cx + u * wt, top + 0.015f, cx + u * wt + blow * 0.45f, top + (m - top) * 0.6f, cx + u * wt + blow * 0.6f, m); }
        }
        Sail(0.235f, -0.78f, -0.6f, 0.07f, 0.095f, 0.05f); Sail(0.235f, -0.575f, -0.33f, 0.1f, 0.115f, 0.07f);
        Sail(-0.01f, -0.92f, -0.7f, 0.085f, 0.115f, 0.055f); Sail(-0.01f, -0.67f, -0.32f, 0.125f, 0.145f, 0.085f);
        // the slanting sail at the stern
        var lat = f.Shape(true, -0.45f, -0.44f, -0.36f, -0.6f, -0.24f, -0.74f, -0.2f, -0.56f, -0.21f, -0.4f, -0.33f, -0.4f);
        f.Fill(lat, C(246, 236, 208)); f.Fill(f.Shape(true, -0.27f, -0.66f, -0.24f, -0.74f, -0.2f, -0.56f, -0.21f, -0.4f, -0.27f, -0.4f), C(176, 160, 140), 0.65f, Ink.Mode.Multiply); f.Outline(lat, 1.8f * pen, ink);
        f.Pen(1.6f * pen, 2.2f * pen, 1.2f * pen, ink, 1, false, -0.475f, -0.41f, -0.21f, -0.79f);
        // pennants
        void Flag(float mx, float my, float l)
        {
            var p = f.Shape(true, mx, my, mx + 0.4f * l, my + 0.012f, mx + l, my - 0.012f, mx + 0.45f * l, my + 0.045f, mx, my + 0.04f);
            f.Fill(p, Red); f.Outline(p, 1.3f * pen, ink);
        }
        Flag(-0.01f, -1.01f, 0.2f); Flag(0.24f, -0.86f, 0.14f); Flag(-0.31f, -0.77f, 0.12f);
        // hull
        var hull = f.Shape(false, -0.47f, -0.35f, -0.28f, -0.32f, -0.265f, -0.235f, -0.1f, -0.2f, 0.12f, -0.2f, 0.15f, -0.275f, 0.36f, -0.31f, 0.41f, -0.285f, 0.4f, -0.22f, 0.38f, -0.15f, 0.35f, -0.085f, 0.31f, -0.03f, 0.26f, 0.03f, -0.36f, 0.03f, -0.4f, -0.04f, -0.425f, -0.11f, -0.445f, -0.22f);
        f.Fill(hull, C(150, 104, 64));
        f.Fill(f.Shape(false, -0.445f, -0.22f, -0.1f, -0.11f, 0.385f, -0.17f, 0.35f, -0.085f, 0.31f, -0.03f, 0.26f, 0.03f, -0.36f, 0.03f, -0.4f, -0.04f, -0.425f, -0.11f), C(150, 118, 98), 0.75f, Ink.Mode.Multiply);
        f.Fill(f.Shape(false, -0.46f, -0.29f, -0.1f, -0.165f, 0.13f, -0.165f, 0.4f, -0.245f, 0.395f, -0.21f, 0.13f, -0.135f, -0.1f, -0.135f, -0.455f, -0.255f), Gold, 0.85f);
        for (int i = 0; i < 4; i++) { float d = i * 0.038f; f.Pen(0.7f, 1.3f, 0.7f, ink, 0.75f, true, -0.44f + d * 0.2f, -0.215f + d, -0.1f, -0.115f + d * 0.85f, 0.15f, -0.115f + d * 0.85f, 0.38f - d * 0.6f, -0.18f + d); }
        for (int i = 0; i < 5; i++) { float px = -0.16f + i * 0.075f; f.Fill(f.Shape(false, px, -0.098f, px + 0.026f, -0.098f, px + 0.026f, -0.072f, px, -0.072f), ink); }
        for (int i = 0; i < 3; i++) { float px = -0.42f + i * 0.045f; f.Fill(f.Shape(false, px, -0.315f + i * 0.004f, px + 0.024f, -0.312f + i * 0.004f, px + 0.024f, -0.287f + i * 0.007f, px, -0.29f + i * 0.007f), C(250, 214, 120)); }
        f.Outline(hull, 2.3f * pen, ink);
        Sea(f, -0.46f, 0.4f);
        // the wave at the bow, the wake
        f.Pen(0.5f, 2.2f * pen, 0.6f, Water, 0.9f, true, 0.22f, 0.02f, 0.32f, -0.03f, 0.39f, -0.015f, 0.44f, 0.015f);
        f.Pen(0.5f, 1.8f * pen, 0.5f, Water, 0.8f, true, 0.27f, 0.035f, 0.38f, 0.01f, 0.47f, 0.03f);
        Lap(f, -0.52f, 0.36f, 0.022f, 4, seed);
    }

    /// <summary>A sea serpent: head and neck, three coils and the tail out of the water. s pixels long, looks east (flip 1).</summary>
    public static void Serpent(Ink k, float x, float y, float s, int flip, uint seed)
    {
        var f = new Frame(k, x, y, s, flip); var ink = C(38, 44, 40); float pen = s / 330f;
        Ink.Col skin = C(132, 148, 116), belly = C(222, 208, 164), fin = C(170, 104, 76), shade = C(142, 146, 144);
        // tail
        var tail = f.Shape(true, -0.52f, 0, -0.545f, -0.07f, -0.6f, -0.12f, -0.66f, -0.13f, -0.61f, -0.155f, -0.63f, -0.21f, -0.57f, -0.165f, -0.51f, -0.11f, -0.475f, 0);
        f.Fill(tail, skin);
        f.Fill(f.Shape(true, -0.475f, 0, -0.51f, -0.11f, -0.57f, -0.165f, -0.585f, -0.14f, -0.535f, -0.085f, -0.5f, 0), shade, 0.8f, Ink.Mode.Multiply);
        for (int i = 0; i < 6; i++) { float t = i / 6f, tx = -0.505f - 0.045f * t * t, ty = -0.02f - 0.1f * t; f.Pen(0.5f, 1.3f * pen, 0.5f, ink, 0.65f, true, tx - 0.016f, ty, tx, ty + 0.012f, tx + 0.016f, ty - 0.004f); }
        f.Pen(0.6f, 1.2f * pen, 0.4f, ink, 0.7f, true, -0.57f, -0.14f, -0.6f, -0.142f, -0.635f, -0.138f); f.Pen(0.6f, 1.2f * pen, 0.4f, ink, 0.7f, true, -0.575f, -0.15f, -0.6f, -0.17f, -0.615f, -0.19f);
        f.Outline(tail, 2.2f * pen, ink);
        // a band of the body between two edges, given from one end to the other
        static float[] Between(float[] a, float[] b, float t) { var m = new float[a.Length]; for (int i = 0; i < m.Length; i++) m[i] = a[i] + (b[i] - a[i]) * t; return m; }
        static float[] Band(float[] a, float[] b, int from = 0)
        {
            var l = new List<float>(); int n = a.Length / 2;
            for (int i = from; i < n; i++) { l.Add(a[2 * i]); l.Add(a[2 * i + 1]); }
            for (int i = n - 1; i >= from; i--) { l.Add(b[2 * i]); l.Add(b[2 * i + 1]); }
            return l.ToArray();
        }
        void Body(float[] back, float[] front, float finLen, int shadeFrom)
        {
            int n = back.Length / 2;
            for (int i = 2; i < n - 2; i += 2)       // back fins stand behind the body
            {
                float nx = back[2 * i] - front[2 * i], ny = back[2 * i + 1] - front[2 * i + 1];
                var sp = f.Shape(false, back[2 * i - 2], back[2 * i - 1], back[2 * i] + nx * finLen - 0.008f, back[2 * i + 1] + ny * finLen, back[2 * i + 2], back[2 * i + 3]);
                f.Fill(sp, fin); f.Outline(sp, 1.5f * pen, ink);
            }
            var bp = f.Shape(false, Band(back, front)); f.Fill(bp, skin);
            var edge = Between(back, front, 0.7f);
            f.Fill(f.Shape(false, Band(edge, front)), belly);
            f.Fill(f.Shape(false, Band(back, front, shadeFrom)), shade, 0.8f, Ink.Mode.Multiply);
            f.Pen(1.1f * pen, 1.6f * pen, 1.1f * pen, ink, 0.85f, false, edge);
            for (int i = 1; i < n - 1; i++) f.Pen(1.2f * pen, 1.1f * pen, 0.8f * pen, ink, 0.6f, false, edge[2 * i], edge[2 * i + 1], front[2 * i], front[2 * i + 1]);
            for (int row = 0; row < 2; row++)        // scales
            {
                var m0 = Between(back, front, 0.16f + 0.27f * row); var m1 = Between(back, front, 0.4f + 0.27f * row);
                for (int i = 1; i < n - 2; i++)
                    f.Pen(0.5f, 1.3f * pen, 0.5f, ink, 0.65f, true, m0[2 * i], m0[2 * i + 1], (m1[2 * i] + m1[2 * i + 2]) / 2, (m1[2 * i + 1] + m1[2 * i + 3]) / 2, m0[2 * i + 2], m0[2 * i + 3]);
            }
            f.Outline(bp, 2.4f * pen, ink);
        }
        void Coil(float cx, float R, float h, float th)
        {
            const int N = 22; var o = new float[(N + 1) * 2]; var inn = new float[(N + 1) * 2];
            for (int i = 0; i <= N; i++)
            {
                float a = MathF.PI * (1 - i / (float)N), c = MathF.Cos(a), sn = MathF.Pow(MathF.Max(0, MathF.Sin(a)), 0.85f);
                o[2 * i] = cx + R * c; o[2 * i + 1] = -h * sn; inn[2 * i] = cx + (R - th) * c; inn[2 * i + 1] = -(h - th * 1.05f) * sn;
            }
            Body(o, inn, 0.42f, N / 2 + 1);
        }
        // from the far small coil to the big one, then the neck: an S that rises from the water
        Coil(-0.37f, 0.085f, 0.13f, 0.055f); Coil(-0.15f, 0.115f, 0.2f, 0.072f); Coil(0.13f, 0.14f, 0.25f, 0.085f);
        const int M = 18; var nb = new float[(M + 1) * 2]; var nf = new float[(M + 1) * 2];
        Span<V2> way = stackalloc V2[64];
        int wn = Ink.Spline(new V2[] { new(0.40f, 0.0f), new(0.43f, -0.12f), new(0.385f, -0.25f), new(0.40f, -0.37f), new(0.48f, -0.425f) }, way, false, 0.012f);
        for (int i = 0; i <= M; i++)
        {
            float t = i / (float)M; int j = (int)(t * (wn - 1)); V2 p = way[j], n = (way[Math.Min(wn - 1, j + 1)] - way[Math.Max(0, j - 1)]).Normal; float wd = 0.05f - 0.015f * t;
            if (i == 0) n = new(1, 0);
            nb[2 * i] = p.X - n.X * wd; nb[2 * i + 1] = p.Y - n.Y * wd; nf[2 * i] = p.X + n.X * wd; nf[2 * i + 1] = p.Y + n.Y * wd;
        }
        nb[1] = nf[1] = 0;
        Body(nb, nf, 0.24f, M + 1);
        // head
        V2 hp = f.P(0.462f, -0.428f); var g = new Frame(k, hp.X, hp.Y, s * 0.17f, flip);
        for (int i = 0; i < 3; i++)
        {
            float a = i * 0.24f; var ear = g.Shape(true, 0.1f, -0.2f + a * 0.6f, -0.12f - 0.08f * i, -0.42f + a * 1.1f, -0.42f + 0.02f * i, -0.6f + a * 1.6f, -0.22f, -0.28f + a * 1.1f, 0.06f, -0.02f + a * 0.5f);
            g.Fill(ear, fin); g.Outline(ear, 1.6f * pen, ink);
        }
        g.Fill(g.Shape(false, 0.34f, 0.06f, 0.95f, -0.03f, 0.88f, 0.14f, 0.5f, 0.14f), C(92, 34, 28));
        var tongue = g.Shape(true, 0.5f, 0.06f, 0.8f, 0.02f, 1.08f, 0.08f, 1.25f, 0.02f, 1.12f, 0.12f, 1.2f, 0.2f, 1.02f, 0.13f, 0.78f, 0.07f, 0.52f, 0.12f);
        g.Fill(tongue, Red); g.Outline(tongue, 1.1f * pen, ink);
        var jaw = g.Shape(true, 0.0f, 0.12f, 0.3f, 0.07f, 0.52f, 0.13f, 0.74f, 0.16f, 0.9f, 0.1f, 0.93f, 0.17f, 0.8f, 0.27f, 0.5f, 0.3f, 0.2f, 0.27f, -0.02f, 0.22f); g.Fill(jaw, belly); g.Outline(jaw, 1.9f * pen, ink);
        var head = g.Shape(true, -0.06f, 0.2f, -0.1f, -0.06f, 0.06f, -0.26f, 0.24f, -0.37f, 0.36f, -0.34f, 0.46f, -0.24f, 0.7f, -0.2f, 0.88f, -0.25f, 1.0f, -0.16f, 0.98f, -0.04f, 0.8f, -0.02f, 0.58f, 0.0f, 0.38f, 0.06f, 0.24f, 0.16f);
        g.Fill(head, skin);
        g.Fill(g.Shape(true, -0.06f, 0.2f, 0.1f, 0.02f, 0.4f, -0.08f, 0.7f, -0.1f, 0.98f, -0.08f, 0.8f, -0.02f, 0.58f, 0.0f, 0.38f, 0.06f, 0.24f, 0.16f), shade, 0.7f, Ink.Mode.Multiply);
        g.Outline(head, 2.1f * pen, ink);
        for (int i = 0; i < 4; i++) { float tx = 0.56f + 0.11f * i; var th = g.Shape(false, tx, -0.005f, tx + 0.03f, 0.075f, tx + 0.06f, -0.012f); g.Fill(th, C(250, 246, 226)); g.Outline(th, 0.9f * pen, ink); }
        V2 e1 = g.P(0.35f, -0.19f), e2 = g.P(0.37f, -0.18f);
        g.Fill(Ring(e1.X, e1.Y, 0.062f * g.S), C(246, 214, 96)); g.Fill(Ring(e2.X, e2.Y, 0.03f * g.S), ink);
        g.Pen(1.2f * pen, 2.6f * pen, 1f * pen, ink, 1, true, 0.24f, -0.25f, 0.35f, -0.275f, 0.47f, -0.2f);
        g.Pen(0.8f, 1.6f * pen, 0.8f, ink, 0.9f, true, 0.86f, -0.17f, 0.9f, -0.19f, 0.94f, -0.155f);
        Sea(f, -0.6f, 0.52f);
        // water around every part that breaks the surface
        foreach (float c in new[] { -0.5f, -0.43f, -0.31f, -0.23f, -0.07f, 0.03f, 0.23f, 0.4f })
            f.Pen(0.5f, 2.4f * pen, 0.5f, Water, 0.9f, true, c - 0.075f, 0.012f, c - 0.03f, -0.004f, c + 0.03f, 0.006f, c + 0.075f, -0.001f);
        Lap(f, -0.62f, 0.5f, 0.018f, 3, seed);
    }

    // ==================================================================== the harbour town

    static void House(Ink k, float x, float y, float w, float h, Ink.Col roof)
    {
        // front gable on the left, long roof to the right
        var f = new Frame(k, x, y, 1); float d = w * 0.36f, e = h * 0.52f, l = -w / 2;
        var wall = f.Shape(false, l, 0, l, -e, l + d / 2, -h, l + d, -e, w / 2, -e, w / 2, 0); f.Fill(wall, C(240, 226, 192));
        f.Fill(f.Shape(false, l + d, 0, l + d, -e, w / 2, -e, w / 2, 0), C(190, 172, 152), 0.7f, Ink.Mode.Multiply);
        var rf = f.Shape(false, l + d / 2, -h, w / 2 - d / 2, -h, w / 2 + 1.5f, -e + 1, l + d, -e + 1); f.Fill(rf, roof);
        f.Outline(wall, 1.5f, Sepia); f.Outline(rf, 1.7f, Sepia);
        f.Pen(2.2f, 2.2f, 2.2f, Sepia, 1, false, l - 1.5f, -e + 1.5f, l + d / 2, -h, l + d + 0.5f, -e + 1.5f);
        for (int i = 1; i < 4; i++) { float t = i / 4f; f.Pen(0.9f, 0.9f, 0.6f, Sepia, 0.5f, false, l + d / 2 + (w - d) * t, -h + 1, l + d + (w - d) * t, -e); }
        f.Fill(f.Shape(false, l + d * 0.36f, 0, l + d * 0.36f, -e * 0.55f, l + d * 0.66f, -e * 0.55f, l + d * 0.66f, 0), Sepia);
    }

    static void Tower(Ink k, float x, float y, float w, float h, Ink.Col roof, bool spire)
    {
        var f = new Frame(k, x, y, 1);
        var b = f.Shape(false, -w / 2, 0, -w / 2, -h, w / 2, -h, w / 2, 0); f.Fill(b, C(228, 214, 184));
        f.Fill(f.Shape(false, w * 0.08f, 0, w * 0.08f, -h, w / 2, -h, w / 2, 0), C(170, 154, 142), 0.8f, Ink.Mode.Multiply); f.Outline(b, 1.7f, Sepia);
        if (spire)
        {
            float t = -h - w * 1.7f; var r = f.Shape(false, -w * 0.66f, -h, 0, t, w * 0.66f, -h);
            f.Fill(r, roof); f.Fill(f.Shape(false, w * 0.05f, -h, 0, t, w * 0.66f, -h), C(160, 140, 130), 0.8f, Ink.Mode.Multiply); f.Outline(r, 1.8f, Sepia);
            f.Pen(1.4f, 1.3f, 1f, Sepia, 1, false, 0, t, 0, t - 8);
        }
        else
        {
            var c = f.Shape(false, -w * 0.62f, -h, -w * 0.62f, -h - 7, -w * 0.3f, -h - 7, -w * 0.3f, -h - 3.5f, -w * 0.12f, -h - 3.5f, -w * 0.12f, -h - 7, w * 0.14f, -h - 7, w * 0.14f, -h - 3.5f, w * 0.32f, -h - 3.5f, w * 0.32f, -h - 7, w * 0.62f, -h - 7, w * 0.62f, -h);
            f.Fill(c, C(228, 214, 184)); f.Outline(c, 1.6f, Sepia);
        }
        f.Fill(f.Shape(false, -1.3f, -h * 0.62f, -1.3f, -h * 0.78f, 1.3f, -h * 0.78f, 1.3f, -h * 0.62f), Sepia);
    }

    /// <summary>A small walled harbour town. (x, y) is the waterfront: the houses stand north of it, the piers run south.</summary>
    public static void Town(Ink k, float x, float y, float beach)
    {
        Ink.Col a = C(186, 84, 58), b = C(170, 70, 52), c = C(200, 104, 66), slate = C(96, 106, 122);
        var f = new Frame(k, x, y, 1);
        foreach (var (px, l) in new[] { (-24f, 24f + beach), (22f, 30f + beach) })       // piers, from the beach out
        {
            var p = f.Shape(false, px - 4, beach - 8, px + 4, beach - 8, px + 5, l, px - 3, l); f.Fill(p, C(178, 138, 92)); f.Outline(p, 1.6f, Sepia);
            for (float i = beach - 4; i < l; i += 5) f.Pen(1f, 1f, 1f, Sepia, 0.7f, false, px - 3.6f, i, px + 4.4f, i);
        }
        // from the back to the front
        Tower(k, x - 50, y - 38, 13, 27, a, false); Tower(k, x + 48, y - 40, 13, 27, a, false);
        House(k, x - 28, y - 44, 24, 24, b); House(k, x + 28, y - 45, 24, 23, c);
        Tower(k, x + 2, y - 38, 15, 48, slate, true);
        House(k, x + 20, y - 30, 30, 26, a); House(k, x - 18, y - 30, 26, 25, c); House(k, x - 44, y - 26, 24, 22, a); House(k, x + 45, y - 25, 24, 22, b);
        for (int s = -1; s <= 1; s += 2)
        {
            var w = f.Shape(false, s * 62, -8, s * 62, -24, s * 50, -24, s * 50, -8); f.Fill(w, C(222, 206, 174)); f.Outline(w, 1.5f, Sepia);
        }
        Tower(k, x - 64, y - 4, 14, 26, a, true); Tower(k, x + 64, y - 4, 14, 26, a, true);
        House(k, x - 38, y - 7, 26, 23, b); House(k, x - 8, y - 9, 28, 25, a); House(k, x + 18, y - 6, 24, 22, c); House(k, x + 42, y - 7, 24, 23, a);
        if (beach > 24) { House(k, x - 26, y + beach * 0.42f, 22, 20, c); House(k, x + 6, y + beach * 0.58f, 24, 21, b); House(k, x + 33, y + beach * 0.36f, 22, 20, a); }
        foreach (var (bx, by, fl) in new[] { (-2f, 34f, 1), (56f, 34f, -1), (-62f, 30f, 1) })       // boats
        {
            var g = new Frame(k, x + bx, y + by + beach - 6, 26, fl);
            g.Pen(1.6f, 1.6f, 1.2f, Sepia, 1, false, 0, -0.1f, 0, -1.05f);
            var sl = g.Shape(true, 0.05f, -1f, 0.42f, -0.55f, 0.5f, -0.25f, 0.05f, -0.28f); g.Fill(sl, C(246, 236, 208)); g.Outline(sl, 1.3f, Sepia);
            var h = g.Shape(false, -0.5f, -0.2f, 0.52f, -0.2f, 0.34f, 0.06f, -0.34f, 0.06f); g.Fill(h, C(140, 92, 56)); g.Outline(h, 1.5f, Sepia);
            g.Pen(0.5f, 1.5f, 0.5f, Water, 0.8f, true, -0.7f, 0.14f, -0.2f, 0.08f, 0.2f, 0.16f, 0.7f, 0.1f);
        }
    }
}
