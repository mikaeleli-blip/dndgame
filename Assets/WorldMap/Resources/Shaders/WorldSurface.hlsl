#ifndef WORLDMAP_SURFACE_INCLUDED
#define WORLDMAP_SURFACE_INCLUDED
#include "WorldCommon.hlsl"

// The look of the land, the water and the rivers. Shared by WorldTerrain.shader, WorldRiver.shader and Tools/WorldPreview.

struct SurfaceIn
{
    float3 posWS;       // km
    float2 uv;
    float2 dx, dy;      // change of posWS.xz per screen pixel (km)
    float3 sunDir, sunCol;
    float shadow;       // 0 in shadow .. 1 lit
    float detail;       // strength of the close-up detail, 0..1
};

float3 WaterColor(float depth)
{
    float3 c0 = SRGB(float3(0.36, 0.62, 0.62));
    float3 c1 = SRGB(float3(0.14, 0.36, 0.44));
    float3 c2 = SRGB(float3(0.07, 0.20, 0.31));
    float3 c3 = SRGB(float3(0.04, 0.11, 0.20));
    float3 c = lerp(c0, c1, saturate(depth / 35.0));
    c = lerp(c, c2, saturate((depth - 35.0) / 250.0));
    c = lerp(c, c3, saturate((depth - 250.0) / 2500.0));
    return c;
}

float3 SurfaceColor(SurfaceIn i)
{
    float2 uv = i.uv;
    float3 posWS = i.posWS;
    float3 V = normalize(_WorldSpaceCameraPos - posWS);
    float viewDist = length(_WorldSpaceCameraPos - posWS);

    // ---- height and normal, filtered to the pixel footprint (no shimmer when far away)
    float2 dx = i.dx * _WorldHeightTexel.zw * _WorldSize.zw, dy = i.dy * _WorldHeightTexel.zw * _WorldSize.zw;
    float2 gx = i.dx * _WorldSize.zw, gy = i.dy * _WorldSize.zw;   // texture gradients
    float footKm = max(length(i.dx), length(i.dy));               // km per screen pixel
    float lodF = max(0.0, 0.5 * log2(max(dot(dx, dx), dot(dy, dy))));
    float stepT = max(1.0, exp2(lodF));
    float2 o = _WorldHeightTexel.xy * stepT;
    float h  = HeightM(uv, lodF * 0.6);
    float hl = max(0.0, HeightM(uv - float2(o.x, 0), lodF));
    float hr = max(0.0, HeightM(uv + float2(o.x, 0), lodF));
    float hd = max(0.0, HeightM(uv - float2(0, o.y), lodF));
    float hu = max(0.0, HeightM(uv + float2(0, o.y), lodF));
    float kmStep = stepT * _WorldSize.x * _WorldHeightTexel.x;
    float ex = _HeightScale * 0.001 / (2.0 * kmStep);
    float3 n = normalize(float3(-(hr - hl) * ex, 1.0, -(hu - hd) * ex));
    float slope = length(float2(hr - hl, hu - hd)) / (2000.0 * kmStep);

    float4 splat = SAMPLE_TEXTURE2D_GRAD(_WorldSplat, sampler_WorldSplat, uv, gx, gy);   // forest, rock, snow, sand seas
    float3 alb = SAMPLE_TEXTURE2D_GRAD(_WorldAlbedo, sampler_WorldAlbedo, uv, gx, gy).rgb;

    // ---- close-up detail: canopy, meadow and rock texture finer than the 1 km colour map
    float detail = saturate(1.0 - viewDist / 160.0) * i.detail;
    if (detail > 0.001)
    {
        float2 km = posWS.xz;
        float canopy = Fbm3(km * 9.0);
        float meadow = Fbm3(km * 2.3 + 40.0);
        float rockN = Fbm3(float2(km.x * 6.0, km.y * 2.5) + 7.0);
        float forest = splat.r, rock = splat.g;
        float k = 1.0;
        k *= lerp(1.0, 0.62 + 0.75 * canopy, forest * detail);
        k *= lerp(1.0, 0.88 + 0.24 * meadow, (1.0 - forest) * detail);
        k *= lerp(1.0, 0.78 + 0.45 * rockN, rock * detail);
        alb *= k;
        // small dunes on the sand seas (the big linear dunes are in the heightmap)
        float sandSea = splat.a;
        float ripple = sin((km.x + km.y) * 6.0 + VNoise(km * 0.6) * 4.0) * 0.5 + 0.5;
        alb *= lerp(1.0, 0.94 + 0.12 * ripple, sandSea * (1.0 - rock) * detail * 0.6);
        // bump from the same noise so close terrain has relief inside each heightmap texel
        float e = 0.02;
        float b0 = Fbm3(km * 3.0), bx = Fbm3((km + float2(e, 0)) * 3.0), bz = Fbm3((km + float2(0, e)) * 3.0);
        float bumpAmt = (0.05 + 0.25 * rock + 0.08 * forest) * detail;
        n = normalize(n + float3(-(bx - b0) / e, 0, -(bz - b0) / e) * bumpAmt * 0.15);
    }

    float shadow = lerp(i.shadow, 1.0, _ParchmentBlend);

    // ---- seasons: temperature now (sea-level climate, lapse rate, seasonal swing)
    float tMean = SAMPLE_TEXTURE2D_GRAD(_WorldClimT, sampler_WorldClimT, uv, gx, gy).r - 0.0065 * max(h, 0.0);
    float tAmp = SAMPLE_TEXTURE2D_GRAD(_WorldClimA, sampler_WorldClimA, uv, gx, gy).r;
    float tNow = tMean + tAmp * SeasonalFactor();
    // dormant vegetation browns off in the cold season
    float dormant = saturate((7.0 - tNow) / 9.0) * (1.0 - splat.b);
    float3 brown = alb * float3(1.12, 0.96, 0.78);
    alb = lerp(alb, brown, dormant * lerp(0.55, 0.2, splat.r));

    float snowNow = saturate((0.5 - tNow) / 5.0);       // snow from the average climate at this time of year
    // seasonal snow cover (forest canopy still shows through, steep rock sheds snow)
    snowNow *= (1.0 - 0.55 * splat.r) * (1.0 - smoothstep(0.5, 1.0, slope));
    alb = lerp(alb, SRGB(float3(0.92, 0.94, 0.97)), snowNow);

    // ---- light
    float ndl = saturate(dot(n, i.sunDir));
    float3 amb = lerp(SRGB(float3(0.36, 0.33, 0.30)), SRGB(float3(0.60, 0.66, 0.76)), n.y * 0.5 + 0.5) * 0.55;
    float3 col = alb * (i.sunCol * ndl * shadow + amb);

    // ---- water: ocean below sea level, lakes from the depth map; crisp antialiased shores
    // shorelines come from smooth distance fields (km), with a little sub-km wiggle up close
    float2 shore = SAMPLE_TEXTURE2D_GRAD(_WorldWater, sampler_WorldWater, uv, gx, gy).rg * 25.5 - 12.8;
    float nearF = saturate(1.0 - viewDist / 220.0);
    float shoreN = ((VNoise(posWS.xz * 6.0) - 0.5) * 0.25 + (VNoise(posWS.xz * 1.7 + 9.0) - 0.5) * 0.35) * nearF;
    float coastKm = shore.x + shoreN, lakeKm = shore.y - shoreN * 0.6;
    float oceanMask = saturate(0.5 - coastKm / max(footKm, 1e-4));
    float lakeMask = saturate(0.5 + lakeKm / max(footKm, 1e-4));
    float lakeDepth = SAMPLE_TEXTURE2D_GRAD(_WorldLake, sampler_WorldLake, uv, gx, gy).r * 510.0;
    float waterMask = max(oceanMask, lakeMask);
    // beaches: a thin smooth sand strip along low, gentle shores
    float beach = (1.0 - smoothstep(0.08, 0.45, coastKm)) * (1.0 - smoothstep(4.0, 25.0, h)) * (1.0 - smoothstep(0.03, 0.12, slope));
    col = lerp(col, SRGB(float3(0.84, 0.79, 0.64)) * (i.sunCol * ndl * shadow + amb), beach * 0.8 * (1.0 - waterMask));
    if (waterMask > 0.001)
    {
        float depth = lakeMask > oceanMask ? max(lakeDepth, lakeKm * 8.0) : max(max(-h, 0.0), -coastKm * 2.5);
        float3 body = WaterColor(depth);
        // see the bottom in very shallow water
        body = lerp(SRGB(float3(0.62, 0.60, 0.50)), body, saturate(depth / 5.0 + 0.4));
        // waves: a few smooth directional wave trains (no noise grid, so no square glints)
        float waveFade = saturate(1.0 - viewDist / 300.0);
        float2 p2 = posWS.xz;
        float t = _Time.y;
        float2 slopeW = 0;
        slopeW += float2(0.80, 0.60) * cos(dot(p2, float2(0.80, 0.60)) * 7.0  - t * 0.9 + 0.0) * 0.30;
        slopeW += float2(-0.45, 0.89) * cos(dot(p2, float2(-0.45, 0.89)) * 11.0 - t * 1.2 + 1.7) * 0.22;
        slopeW += float2(0.97, -0.24) * cos(dot(p2, float2(0.97, -0.24)) * 17.0 - t * 1.6 + 4.1) * 0.15;
        slopeW += float2(-0.70, -0.71) * cos(dot(p2, float2(-0.70, -0.71)) * 4.0 - t * 0.6 + 2.3) * 0.25;
        float3 wn = normalize(float3(-slopeW.x * 0.35 * waveFade, 1.0, -slopeW.y * 0.35 * waveFade));
        float3 H = normalize(i.sunDir + V);
        float spec = pow(saturate(dot(wn, H)), 90.0) * 0.55 * shadow;
        float fres = 0.02 + 0.98 * pow(1.0 - saturate(dot(wn, V)), 5.0);
        float3 sky = SRGB(float3(0.62, 0.72, 0.84));
        float3 wcol = body * (i.sunCol * (0.55 + 0.45 * saturate(dot(wn, i.sunDir))) * shadow * 0.75 + amb * 0.6);
        wcol = lerp(wcol, sky * 0.8, fres * 0.55) + i.sunCol * spec;
        // lake ice in hard winters
        float ice = lakeMask * saturate((-2.0 - tNow) / 4.0);
        wcol = lerp(wcol, SRGB(float3(0.82, 0.88, 0.93)) * (i.sunCol * ndl * shadow + amb), ice);
        // thin bright surf line at the shore
        float surf = saturate(1.0 - depth / 1.5) * oceanMask * 0.12 * saturate(1.0 - viewDist / 250.0);
        wcol += surf;
        col = lerp(col, wcol, waterMask);
    }

    // ---- aerial perspective
    float haze = 1.0 - exp(-viewDist * _HazeDensity);
    col = lerp(col, SRGB(float3(0.64, 0.72, 0.80)), haze * 0.7);

    // ---- parchment map
    float3 paper = SAMPLE_TEXTURE2D_GRAD(_WorldParchment, sampler_WorldParchment, uv, gx, gy).rgb;
    col = lerp(col, paper, _ParchmentBlend);

    return col;
}

struct RiverIn { float2 centre, side; float s, halfKm, q; };   // side = unit vector across, s = -1 / +1
struct RiverPoint { float3 posWS; float vis; };

RiverPoint RiverVertex(RiverIn v)
{
    RiverPoint o;
    float3 c = float3(v.centre.x, 0, v.centre.y);
    c.y = DisplayY(HeightM(WorldUV(v.centre), 0));
    float dist = max(0.01, length(_WorldSpaceCameraPos - c));
    float pix = dist * _PixelAngle;                   // km per screen pixel here
    // rivers appear by size as you zoom in: a 1 km pixel shows rivers above ~60 m3/s
    float qMin = pix * 55.0;
    o.vis = saturate((v.q - qMin) / max(qMin, 1.0)) * (1.0 - _ParchmentBlend);
    float minHalf = pix * lerp(0.6, 1.1, saturate(log10(max(v.q, 1.0)) / 3.8));
    float hw = max(v.halfKm, minHalf);
    float3 p = c + float3(v.side.x, 0, v.side.y) * (v.s * hw);
    p.y = DisplayY(HeightM(WorldUV(p.xz), 0));
    p.y = max(p.y, c.y) + dist * 0.0015 + 0.002;      // float just above the carved channel
    o.posWS = p;
    return o;
}

// side -1..1, returns colour and alpha
float4 RiverColor(float3 posWS, float side, float vis, float3 sunDir, float3 sunCol, float shadow)
{
    float a = (1.0 - smoothstep(0.55, 1.0, abs(side))) * vis;
    float3 body = SRGB(float3(0.20, 0.36, 0.42));
    float3 V = normalize(_WorldSpaceCameraPos - posWS);
    float fres = 0.04 + 0.96 * pow(1.0 - saturate(V.y), 5.0);
    float3 col = body * (sunCol * 0.55 * lerp(1.0, shadow, 0.7) + 0.25);
    col = lerp(col, SRGB(float3(0.62, 0.72, 0.84)) * 0.8, fres * 0.5);
    float haze = 1.0 - exp(-length(_WorldSpaceCameraPos - posWS) * _HazeDensity);
    col = lerp(col, SRGB(float3(0.64, 0.72, 0.80)), haze * 0.85);
    return float4(col, a * 0.92);
}

#endif
