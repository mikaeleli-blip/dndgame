#ifndef WORLDMAP_COMMON_INCLUDED
#define WORLDMAP_COMMON_INCLUDED
// Tools/WorldPreview compiles this file and WorldSurface.hlsl as C++ (see its hlsl.h), so the off-line preview shows the
// same picture as the game. Keep to plain functions here: no out parameters, no ddx/ddy, textures with _LOD or _GRAD.

// World textures and constants are set once as globals by WorldData.BindGlobals / MapCamera.
TEXTURE2D(_WorldHeight);    SAMPLER(sampler_WorldHeight);
TEXTURE2D(_WorldAlbedo);    SAMPLER(sampler_WorldAlbedo);
TEXTURE2D(_WorldParchment); SAMPLER(sampler_WorldParchment);
TEXTURE2D(_WorldSplat);     SAMPLER(sampler_WorldSplat);
TEXTURE2D(_WorldLake);      SAMPLER(sampler_WorldLake);
TEXTURE2D(_WorldWater);     SAMPLER(sampler_WorldWater);
TEXTURE2D(_WorldClimT);     SAMPLER(sampler_WorldClimT);
TEXTURE2D(_WorldClimA);     SAMPLER(sampler_WorldClimA);

float4 _WorldSize;          // width km, height km, 1/width, 1/height
float4 _WorldHeightTexel;   // 1/texW, 1/texH, texW, texH
float4 _WorldHeightRange;   // min metres, max metres
float _HeightScale;         // vertical exaggeration
float _ParchmentBlend;      // 0 terrain .. 1 parchment
float _DayOfYear;           // 0..365
float _PatchQuads;          // quads per patch edge
float _HazeDensity;
float _PixelAngle;          // world size of one screen pixel per km of distance
float _CamDistance;
float _MapDetail;           // MapView.Detail: 2 = everything, 1 = no tree shadows, fewer octaves, 0 = no close-up ground

float2 WorldUV(float2 xz) { return xz * _WorldSize.zw; }

float HeightM(float2 uv, float lod)
{
    float v = SAMPLE_TEXTURE2D_LOD(_WorldHeight, sampler_WorldHeight, uv, lod).r;
    return lerp(_WorldHeightRange.x, _WorldHeightRange.y, v);
}

// Height for the shape of the ground: a smooth curve through the 1 km heights (Catmull-Rom, nine filtered reads), so peaks
// and ridges keep their full height. Straight lines between them fold the mountains into flat facets, which throw
// square-cornered shadows. WorldData.DisplayY does the same on the CPU. Far patches are coarser and read the plain mips.
float ShapeM(float2 uv, float lod)
{
    float hM;
    UNITY_BRANCH if (lod < 0.5)
    {
        float2 p = uv * _WorldHeightTexel.zw - 0.5;
        float2 i = floor(p), f = p - i;
        float2 w0 = f * (-0.5 + f * (1.0 - 0.5 * f));
        float2 w1 = 1.0 + f * f * (-2.5 + 1.5 * f);
        float2 w2 = f * (0.5 + f * (2.0 - 1.5 * f));
        float2 w3 = f * f * (-0.5 + 0.5 * f);
        float2 wm = w1 + w2;
        float2 a = (i - 0.5) * _WorldHeightTexel.xy;
        float2 m = (i + 0.5 + w2 / wm) * _WorldHeightTexel.xy;
        float2 b = (i + 2.5) * _WorldHeightTexel.xy;
        hM = (HeightM(float2(a.x, a.y), 0.0) * w0.x + HeightM(float2(m.x, a.y), 0.0) * wm.x + HeightM(float2(b.x, a.y), 0.0) * w3.x) * w0.y
           + (HeightM(float2(a.x, m.y), 0.0) * w0.x + HeightM(float2(m.x, m.y), 0.0) * wm.x + HeightM(float2(b.x, m.y), 0.0) * w3.x) * wm.y
           + (HeightM(float2(a.x, b.y), 0.0) * w0.x + HeightM(float2(m.x, b.y), 0.0) * wm.x + HeightM(float2(b.x, b.y), 0.0) * w3.x) * w3.y;
    }
    else hM = HeightM(uv, lod);
    return hM;
}

// km inside the map border (negative outside)
float EdgeKm(float2 xz) { float2 e = min(xz, _WorldSize.xy - xz); return min(e.x, e.y); }

// rendered surface height in world units (km): sea is flat at 0, lakes are stored as their surface
float DisplayY(float hM) { return max(hM, 0.0) * 0.001 * _HeightScale * (1.0 - _ParchmentBlend); }

// -1 at the coldest point of the year, +1 at the warmest (matches WorldData.SeasonalFactor)
float SeasonalFactor() { return -cos(6.2831853 * (_DayOfYear - 15.0) / 365.0); }

float3 SRGB(float3 c) { return pow(abs(c), 2.2); }

// --- small procedural noises for close-up detail (domain wrapped to keep float precision)
float Hash21(float2 p)
{
    p = p - 289.0 * floor(p / 289.0);
    float3 p3 = frac(float3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return frac((p3.x + p3.y) * p3.z);
}

// three random numbers for the price of one
float3 Hash23(float2 p)
{
    p = p - 289.0 * floor(p / 289.0);
    float3 a = frac(float3(p.x, p.y, p.x) * float3(0.1031, 0.1030, 0.0973));
    a += dot(a, float3(a.y, a.x, a.z) + 33.33);
    float3 b = float3(a.x + a.y, a.x + a.z, a.y + a.z) * float3(a.z, a.y, a.x);
    return b - floor(b);
}

float VNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = Hash21(i), b = Hash21(i + float2(1, 0)), c = Hash21(i + float2(0, 1)), d = Hash21(i + float2(1, 1));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

// value noise with its slope: x = value 0..1, yz = d/dp
float3 VNoiseD(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float2 du = 6.0 * f * (1.0 - f);
    float a = Hash21(i), b = Hash21(i + float2(1, 0)), c = Hash21(i + float2(0, 1)), d = Hash21(i + float2(1, 1));
    float k = a - b - c + d;
    return float3(a + (b - a) * u.x + (c - a) * u.y + k * u.x * u.y,
                  du.x * ((b - a) + k * u.y),
                  du.y * ((c - a) + k * u.x));
}

float Fbm3(float2 p)
{
    return VNoise(p) * 0.55 + VNoise(p * 2.13 + 17.1) * 0.3 + VNoise(p * 4.37 - 5.3) * 0.15;
}

#ifndef WORLDMAP_PREVIEW
// Patch vertex → displaced world position. posOS.xz in 0..1, posOS.y = skirt flag.
float3 PatchWorld(float3 posOS, out float2 uv, out float hM)
{
    float skirt = posOS.y;
    posOS.y = 0;
    float4x4 m = GetObjectToWorldMatrix();
    float3 wp = mul(m, float4(posOS, 1.0)).xyz;
    float patchKm = m._m00;
    float kmPerTexel = _WorldSize.x * _WorldHeightTexel.x;
    float lod = max(0.0, log2(patchKm / _PatchQuads / kmPerTexel));
    uv = WorldUV(wp.xz);
    hM = ShapeM(uv, lod) * saturate(1.0 + EdgeKm(wp.xz) / 80.0);   // past the border the land sinks into the mist
    wp.y = DisplayY(hM) - skirt * max(0.3, patchKm * 0.03);
    return wp;
}
#endif

#endif
