using System.Runtime.CompilerServices;

namespace WorldGen;

/// <summary>A point on the map sheet, in pixels.</summary>
public struct V2
{
    public float X, Y;
    public V2(float x, float y) { X = x; Y = y; }
    public static V2 operator +(V2 a, V2 b) => new(a.X + b.X, a.Y + b.Y);
    public static V2 operator -(V2 a, V2 b) => new(a.X - b.X, a.Y - b.Y);
    public static V2 operator *(V2 a, float k) => new(a.X * k, a.Y * k);
    public static V2 Lerp(V2 a, V2 b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
    public float Len => MathF.Sqrt(X * X + Y * Y);
    /// <summary>Unit vector turned a quarter to the right (screen: clockwise).</summary>
    public V2 Normal { get { float l = Len + 1e-6f; return new(-Y / l, X / l); } }
}

/// <summary>Small random stream, one per drawn symbol, so every symbol looks the same whichever thread draws it.</summary>
public struct Rng
{
    uint s;
    public Rng(uint seed) { s = seed * 0x9E3779B9u + 0x7F4A7C15u; if (s == 0) s = 1; F(); F(); }
    public uint Next() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
    public float F() => (Next() >> 8) / 16777216f;
    public float R(float a, float b) => a + (b - a) * F();
    public int I(int a, int b) => a + (int)(F() * (b - a + 0.9999f));
    public bool P(float p) => F() < p;
}

/// <summary>
/// The pen and the brush: antialiased fills and strokes of changing width over an RGB sheet.
/// Several inks share one sheet, each keeps to its own columns (clip), so they can work at the same time.
/// </summary>
public sealed class Ink
{
    public struct Col { public float R, G, B; public Col(float r, float g, float b) { R = r; G = g; B = b; } }

    readonly int W, H;
    readonly byte[] pix, wash;       // the drawing, and the bare watercolour under it (what a fill puts back)
    public int X0, X1, Y0, Y1;       // clip, end not included
    float[] tile = new float[1 << 16];

    public Ink(byte[] pix, byte[] wash, int w, int h, int x0, int x1) { this.pix = pix; this.wash = wash; W = w; H = h; X0 = x0; X1 = x1; Y0 = 0; Y1 = h; }

    void Tile(int n) { if (tile.Length < n) tile = new float[n * 2]; Array.Clear(tile, 0, n); }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static byte B(float v) => (byte)(v <= 0 ? 0 : v >= 255 ? 255 : v + 0.5f);

    public enum Mode { Paint, Multiply, Cover }

    /// <summary>Blends the tile onto the sheet. Paint: towards the colour. Multiply: a glaze. Cover: puts the bare wash back, tinted.</summary>
    void Blend(int tx, int ty, int tw, int th, Col c, float aTop, float aBot, Mode m)
    {
        int xa = Math.Max(tx, X0), xb = Math.Min(tx + tw, X1), ya = Math.Max(ty, Y0), yb = Math.Min(ty + th, Y1);
        for (int y = ya; y < yb; y++)
        {
            float a = th > 1 ? aTop + (aBot - aTop) * (y - ty) / (th - 1) : aTop;
            int row = (y - ty) * tw - tx;
            for (int x = xa; x < xb; x++)
            {
                float v = tile[row + x];
                if (v <= 0.002f) continue;
                int o = (y * W + x) * 3;
                if (m == Mode.Cover)
                {
                    pix[o] = B(pix[o] + (wash[o] + (c.R - wash[o]) * a - pix[o]) * v);
                    pix[o + 1] = B(pix[o + 1] + (wash[o + 1] + (c.G - wash[o + 1]) * a - pix[o + 1]) * v);
                    pix[o + 2] = B(pix[o + 2] + (wash[o + 2] + (c.B - wash[o + 2]) * a - pix[o + 2]) * v);
                }
                else if (m == Mode.Multiply)
                {
                    float k = v * a;
                    pix[o] = B(pix[o] * (1 - k + k * c.R / 255f));
                    pix[o + 1] = B(pix[o + 1] * (1 - k + k * c.G / 255f));
                    pix[o + 2] = B(pix[o + 2] * (1 - k + k * c.B / 255f));
                }
                else
                {
                    float k = v * a;
                    pix[o] = B(pix[o] + (c.R - pix[o]) * k);
                    pix[o + 1] = B(pix[o + 1] + (c.G - pix[o + 1]) * k);
                    pix[o + 2] = B(pix[o + 2] + (c.B - pix[o + 2]) * k);
                }
            }
        }
    }

    // ---------------------------------------------------------------- fills

    /// <summary>Fills a closed shape with exact edge coverage. The strength can run from aTop to aBot over its height.</summary>
    public void Fill(ReadOnlySpan<V2> p, Col c, float aTop, float aBot, Mode m)
    {
        float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
        foreach (var v in p) { x0 = MathF.Min(x0, v.X); x1 = MathF.Max(x1, v.X); y0 = MathF.Min(y0, v.Y); y1 = MathF.Max(y1, v.Y); }
        int tx = (int)MathF.Floor(x0) - 1, ty = (int)MathF.Floor(y0) - 1;
        int tw = (int)MathF.Ceiling(x1) + 3 - tx, th = (int)MathF.Ceiling(y1) + 2 - ty;
        if (p.Length < 3 || tx >= X1 || tx + tw <= X0 || ty >= Y1 || ty + th <= Y0) return;
        Tile(tw * th);
        for (int i = 0; i < p.Length; i++) Edge(p[i], p[(i + 1) % p.Length], tx, ty, tw);
        for (int y = 0; y < th; y++)
        {
            float acc = 0; int row = y * tw;
            for (int x = 0; x < tw; x++) { acc += tile[row + x]; float v = MathF.Abs(acc); tile[row + x] = v > 1 ? 1 : v; }
        }
        Blend(tx, ty, tw, th, c, aTop, aBot, m);
    }
    public void Fill(ReadOnlySpan<V2> p, Col c, float a, Mode m = Mode.Paint) => Fill(p, c, a, a, m);

    // signed area deposited per pixel; a running sum over the row then gives the coverage
    void Edge(V2 a, V2 b, int tx, int ty, int tw)
    {
        if (a.Y == b.Y) return;
        float dir = 1;
        if (a.Y > b.Y) { (a, b) = (b, a); dir = -1; }
        float dxdy = (b.X - a.X) / (b.Y - a.Y), x = a.X - tx;
        float ya = a.Y - ty, yb = b.Y - ty;
        for (int y = (int)ya; y < yb; y++)
        {
            float dy = MathF.Min(y + 1, yb) - MathF.Max(y, ya);
            if (dy <= 0) continue;
            float xn = x + dxdy * dy, d = dy * dir;
            var (l, r) = x < xn ? (x, xn) : (xn, x);
            float lf = MathF.Floor(l); int li = (int)lf; int row = y * tw;
            float rc = MathF.Ceiling(r); int ri = (int)rc;
            if (ri <= li + 1)
            {
                float xm = 0.5f * (x + xn) - lf;
                tile[row + li] += d - d * xm; tile[row + li + 1] += d * xm;
            }
            else
            {
                float s = 1f / (r - l), x0f = l - lf, a0 = 0.5f * s * (1 - x0f) * (1 - x0f), x1f = r - rc + 1, am = 0.5f * s * x1f * x1f;
                tile[row + li] += d * a0;
                if (ri == li + 2) tile[row + li + 1] += d * (1 - a0 - am);
                else
                {
                    float a1 = s * (1.5f - x0f);
                    tile[row + li + 1] += d * (a1 - a0);
                    for (int xi = li + 2; xi < ri - 1; xi++) tile[row + xi] += d * s;
                    float a2 = a1 + (ri - li - 3) * s;
                    tile[row + ri - 1] += d * (1 - a2 - am);
                }
                tile[row + ri] += d * am;
            }
            x = xn;
        }
    }

    // ---------------------------------------------------------------- strokes

    /// <summary>A pen line: w is the full width at every point.</summary>
    public void Line(ReadOnlySpan<V2> p, ReadOnlySpan<float> w, Col c, float a = 1f, Mode m = Mode.Paint)
    {
        float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f, mw = 0;
        for (int i = 0; i < p.Length; i++)
        {
            x0 = MathF.Min(x0, p[i].X); x1 = MathF.Max(x1, p[i].X); y0 = MathF.Min(y0, p[i].Y); y1 = MathF.Max(y1, p[i].Y);
            mw = MathF.Max(mw, w[i]);
        }
        int pad = (int)(mw * 0.5f) + 2;
        int tx = (int)MathF.Floor(x0) - pad, ty = (int)MathF.Floor(y0) - pad, tw = (int)MathF.Ceiling(x1) + pad + 1 - tx, th = (int)MathF.Ceiling(y1) + pad + 1 - ty;
        if (tx >= X1 || tx + tw <= X0 || ty >= Y1 || ty + th <= Y0) return;
        Tile(tw * th);
        for (int i = 0; i + 1 < p.Length; i++) Seg(p[i], p[i + 1], w[i], w[i + 1], tx, ty, tw, th);
        Blend(tx, ty, tw, th, c, a, a, m);
    }

    void Seg(V2 a, V2 b, float wa, float wb, int tx, int ty, int tw, int th)
    {
        float hm = MathF.Max(wa, wb) * 0.5f + 1f;
        int xa = Math.Max(0, (int)(MathF.Min(a.X, b.X) - hm) - tx), xb = Math.Min(tw - 1, (int)(MathF.Max(a.X, b.X) + hm) + 1 - tx);
        int ya = Math.Max(0, (int)(MathF.Min(a.Y, b.Y) - hm) - ty), yb = Math.Min(th - 1, (int)(MathF.Max(a.Y, b.Y) + hm) + 1 - ty);
        xa = Math.Max(xa, X0 - tx); xb = Math.Min(xb, X1 - 1 - tx);
        float vx = b.X - a.X, vy = b.Y - a.Y, inv = 1f / (vx * vx + vy * vy + 1e-6f);
        for (int y = ya; y <= yb; y++)
        {
            float py = y + ty + 0.5f - a.Y; int row = y * tw;
            for (int x = xa; x <= xb; x++)
            {
                float px = x + tx + 0.5f - a.X, t = (px * vx + py * vy) * inv;
                t = t < 0 ? 0 : t > 1 ? 1 : t;
                float dx = px - vx * t, dy = py - vy * t, w = wa + (wb - wa) * t;
                float hw = w * 0.5f, v = hw + 0.5f - MathF.Sqrt(dx * dx + dy * dy);
                if (v <= 0) continue;
                float cap = w < 1 ? w : 1;           // hair lines get paler, not thinner than a pixel
                if (v > cap) v = cap;
                if (v > tile[row + x]) tile[row + x] = v;
            }
        }
    }

    /// <summary>A pen stroke through a few points: smoothed, thin at the ends as asked, with a little life in the hand.</summary>
    public void Stroke(ReadOnlySpan<V2> pts, float w0, float wm, float w1, Col c, float a = 1f, Mode m = Mode.Paint, bool smooth = true)
    {
        Span<V2> buf = stackalloc V2[256];
        Span<float> w = stackalloc float[256];
        int n = smooth ? Spline(pts, buf, false, 5f) : Copy(pts, buf);
        uint h = (uint)(pts[0].X * 31 + pts[0].Y * 17);
        float ph = (h & 63) * 0.1f;
        for (int i = 0; i < n; i++)
        {
            float t = n > 1 ? i / (n - 1f) : 0, k = t < 0.5f ? w0 + (wm - w0) * Ease(t * 2) : wm + (w1 - wm) * Ease(t * 2 - 1);
            w[i] = k * (1f + 0.13f * MathF.Sin(ph + i * 0.9f));
        }
        Line(buf[..n], w[..n], c, a, m);
    }
    static float Ease(float t) => t * (2 - t) * 0.5f + t * 0.5f;
    static int Copy(ReadOnlySpan<V2> a, Span<V2> b) { a.CopyTo(b); return a.Length; }

    /// <summary>Catmull-Rom through the points, a point about every step pixels.</summary>
    public static int Spline(ReadOnlySpan<V2> p, Span<V2> o, bool closed, float step)
    {
        int n = p.Length, k = 0, segs = closed ? n : n - 1;
        for (int i = 0; i < segs; i++)
        {
            V2 At(ReadOnlySpan<V2> q, int j) => closed ? q[(j + n) % n] : q[Math.Clamp(j, 0, n - 1)];
            V2 a = At(p, i - 1), b = At(p, i), c = At(p, i + 1), d = At(p, i + 2);
            int m = Math.Clamp((int)((c - b).Len / step) + 1, 1, 24);
            for (int j = 0; j < m && k < o.Length - 1; j++)
            {
                float t = j / (float)m, t2 = t * t, t3 = t2 * t;
                o[k++] = (b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f;
            }
        }
        if (!closed) o[k++] = p[n - 1];
        return k;
    }
}
