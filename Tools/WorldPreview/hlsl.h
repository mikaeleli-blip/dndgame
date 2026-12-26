// Just enough HLSL for g++: the game's own WorldCommon.hlsl and WorldSurface.hlsl are compiled as C++ by preview.cpp,
// so the preview shows exactly the shader maths (and a typing mistake in the shader is a compile error here).
// Compile with -fsingle-precision-constant.
#pragma once
#include <cmath>
#include <cstdint>

namespace hl
{
typedef float half;
struct float2; struct float3; struct float4;
template <class V, int A, int B> struct Sw2 { float d[1]; operator V() const; };
template <class V, int A, int B, int C> struct Sw3 { float d[1]; operator V() const; };

template <class V, int A, int B, int C, int D> struct Sw4 { float d[1]; operator V() const; };

struct float2
{
    union { struct { float x, y; }; struct { float r, g; }; Sw2<float2, 1, 0> yx; Sw2<float2, 0, 0> xx; Sw3<float3, 0, 1, 0> xyx; };
    float2() {}
    float2(float a) : x(a), y(a) {}
    float2(float a, float b) : x(a), y(b) {}
};
struct float3
{
    union
    {
        struct { float x, y, z; }; struct { float r, g, b; };
        Sw2<float2, 0, 1> xy; Sw2<float2, 0, 2> xz; Sw2<float2, 1, 2> yz;
        Sw3<float3, 0, 1, 2> rgb; Sw3<float3, 0, 1, 2> xyz; Sw3<float3, 1, 2, 0> yzx; Sw3<float3, 2, 0, 1> zxy; Sw3<float3, 0, 1, 0> xyx;
    };
    float3() {}
    float3(float a) : x(a), y(a), z(a) {}
    float3(float a, float b, float c) : x(a), y(b), z(c) {}
    float3(float2 a, float c) : x(a.x), y(a.y), z(c) {}
    float3(float a, float2 b) : x(a), y(b.x), z(b.y) {}
};
struct float4
{
    union
    {
        struct { float x, y, z, w; }; struct { float r, g, b, a; };
        Sw2<float2, 0, 1> xy; Sw2<float2, 0, 1> rg; Sw2<float2, 1, 2> yz; Sw2<float2, 2, 3> zw; Sw3<float3, 0, 1, 2> rgb; Sw3<float3, 0, 1, 2> xyz; Sw4<float4, 1, 0, 2, 3> yxzw;
    };
    float4() {}
    float4(float v) : x(v), y(v), z(v), w(v) {}
    float4(float a_, float b_, float c_, float d_) : x(a_), y(b_), z(c_), w(d_) {}
    float4(float2 v, float c_, float d_) : x(v.x), y(v.y), z(c_), w(d_) {}
    float4(float a_, float2 v, float d_) : x(a_), y(v.x), z(v.y), w(d_) {}
    float4(float3 v, float d_) : x(v.x), y(v.y), z(v.z), w(d_) {}
};
typedef float2 half2; typedef float3 half3; typedef float4 half4;
// swizzle 'xx' has the same letters in both sizes, so read through the raw floats
template <class V, int A, int B> inline Sw2<V, A, B>::operator V() const { return V(d[A], d[B]); }
template <class V, int A, int B, int C> inline Sw3<V, A, B, C>::operator V() const { return V(d[A], d[B], d[C]); }

template <class V, int A, int B, int C, int D> inline Sw4<V, A, B, C, D>::operator V() const { return V(d[A], d[B], d[C], d[D]); }

#define HL_OP(op) \
inline float2 operator op(float2 a, float2 b) { return float2(a.x op b.x, a.y op b.y); } \
inline float3 operator op(float3 a, float3 b) { return float3(a.x op b.x, a.y op b.y, a.z op b.z); } \
inline float4 operator op(float4 a, float4 b) { return float4(a.x op b.x, a.y op b.y, a.z op b.z, a.w op b.w); } \
inline float2 &operator op##=(float2 &a, float2 b) { a = a op b; return a; } \
inline float3 &operator op##=(float3 &a, float3 b) { a = a op b; return a; } \
inline float4 &operator op##=(float4 &a, float4 b) { a = a op b; return a; }
HL_OP(+) HL_OP(-) HL_OP(*) HL_OP(/)
inline float2 operator-(float2 a) { return float2(-a.x, -a.y); }
inline float3 operator-(float3 a) { return float3(-a.x, -a.y, -a.z); }

inline float exp(float a) { return std::exp(a); }
inline float exp2(float a) { return std::exp2(a); }
inline float log2(float a) { return std::log2(a); }
inline float log10(float a) { return std::log10(a); }
inline float pow(float a, float b) { return std::pow(a, b); }
inline float sqrt(float a) { return std::sqrt(a); }
inline float abs(float a) { return std::fabs(a); }
inline float floor(float a) { return std::floor(a); }
inline float frac(float a) { return a - std::floor(a); }
inline float cos(float a) { return std::cos(a); }
inline float sin(float a) { return std::sin(a); }
inline float min(float a, float b) { return a < b ? a : b; }
inline float max(float a, float b) { return a > b ? a : b; }
inline float clamp(float v, float a, float b) { return min(max(v, a), b); }
inline float saturate(float v) { return clamp(v, 0, 1); }
inline float lerp(float a, float b, float t) { return a + (b - a) * t; }
inline float step(float e, float v) { return v >= e ? 1.0f : 0.0f; }
inline float smoothstep(float a, float b, float v) { float t = saturate((v - a) / (b - a)); return t * t * (3.0f - 2.0f * t); }
// what a pixel costs, for -stats: texture reads and hashes (the hashes are the only users of frac(float3))
static thread_local long nTex, nHash;
static inline void CountTex() { nTex++; }
#define HL_MAP1(f) \
inline float2 f(float2 a) { return float2(f(a.x), f(a.y)); } \
inline float3 f(float3 a) { return float3(f(a.x), f(a.y), f(a.z)); }
HL_MAP1(exp) HL_MAP1(sqrt) HL_MAP1(abs) HL_MAP1(floor) HL_MAP1(cos) HL_MAP1(sin) HL_MAP1(saturate)
inline float2 frac(float2 a) { return float2(frac(a.x), frac(a.y)); }
inline float3 frac(float3 a) { nHash++; return float3(frac(a.x), frac(a.y), frac(a.z)); }
#define HL_MAP2(f) \
inline float2 f(float2 a, float2 b) { return float2(f(a.x, b.x), f(a.y, b.y)); } \
inline float3 f(float3 a, float3 b) { return float3(f(a.x, b.x), f(a.y, b.y), f(a.z, b.z)); }
HL_MAP2(pow) HL_MAP2(min) HL_MAP2(max)
inline float2 lerp(float2 a, float2 b, float2 t) { return a + (b - a) * t; }
inline float3 lerp(float3 a, float3 b, float3 t) { return a + (b - a) * t; }
inline float4 lerp(float4 a, float4 b, float4 t) { return a + (b - a) * t; }
inline float dot(float2 a, float2 b) { return a.x * b.x + a.y * b.y; }
inline float dot(float3 a, float3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
inline float length(float2 a) { return std::sqrt(dot(a, a)); }
inline float length(float3 a) { return std::sqrt(dot(a, a)); }
inline float2 normalize(float2 a) { return a / float2(length(a)); }
inline float3 normalize(float3 a) { return a / float3(length(a)); }

// ---- textures: rows south first, box mips, trilinear with a few taps along the long axis (like anisotropic filtering)
struct Tex
{
    int w = 0, h = 0, n = 0, maxAniso = 4;
    float4 (*load)(const Tex &, int lod, int x, int y) = nullptr;
    const void *mip[16] = {};
    float4 Bilinear(float2 uv, int l) const
    {
        int lw = w >> l, lh = h >> l; if (lw < 1) lw = 1; if (lh < 1) lh = 1;
        float px = uv.x * lw - 0.5f, py = uv.y * lh - 0.5f;
        float fx = std::floor(px), fy = std::floor(py);
        auto cl = [](float v, int m) { return v < 0 ? 0 : v > m ? m : (int)v; };
        int x0 = cl(fx, lw - 1), x1 = cl(fx + 1, lw - 1), y0 = cl(fy, lh - 1), y1 = cl(fy + 1, lh - 1);
        float tx = px - fx, ty = py - fy;
        return lerp(lerp(load(*this, l, x0, y0), load(*this, l, x1, y0), tx), lerp(load(*this, l, x0, y1), load(*this, l, x1, y1), tx), ty);
    }
    float4 Lod(float2 uv, float l) const
    {
        l = clamp(l, 0, (float)(n - 1)); int a = (int)l; float f = l - a;
        float4 v = Bilinear(uv, a);
        return f < 0.01f || a + 1 >= n ? v : lerp(v, Bilinear(uv, a + 1), f);
    }
    float4 Grad(float2 uv, float2 dx, float2 dy) const
    {
        float2 s(w, h); float a = length(dx * s), b = length(dy * s);
        float2 axis = a > b ? dx : dy; float major = max(a, b), minor = max(min(a, b), 1e-6f);
        int taps = (int)std::ceil(clamp(major / max(minor, 1.0f), 1, maxAniso) - 0.05f); if (taps < 1) taps = 1;
        float l = std::log2(max(major / taps, 1e-6f));
        if (taps == 1) return Lod(uv, l);
        float4 sum(0);
        for (int i = 0; i < taps; i++) sum += Lod(uv + axis * float2((i + 0.5f) / taps - 0.5f), l);
        return sum / float4(taps);
    }
};
}

#define TEXTURE2D(n) static hl::Tex n
#define SAMPLER(n) static const int n = 0
#define SAMPLE_TEXTURE2D_LOD(t, s, uv, l) (CountTex(), t.Lod(uv, l))
#define SAMPLE_TEXTURE2D_GRAD(t, s, uv, dx, dy) (CountTex(), t.Grad(uv, dx, dy))
#define UNITY_BRANCH
