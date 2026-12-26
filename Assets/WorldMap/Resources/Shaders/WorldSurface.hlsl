#ifndef WORLDMAP_SURFACE_INCLUDED
#define WORLDMAP_SURFACE_INCLUDED
#include "WorldCommon.hlsl"

// The look of the land, the water, the rivers and the paper map. Shared by WorldTerrain.shader, WorldRiver.shader and
// Tools/WorldPreview, which compiles this file as C++.

struct SurfaceIn
{
    float3 posWS;       // km
    float2 uv;
    float2 dx, dy;      // change of posWS.xz per screen pixel (km)
    float3 sunDir, sunCol;
    float shadow;       // 0 in shadow .. 1 lit
    float detail;       // strength of the close-up detail, 0..1
};

// ==================================================================== light and air

// light from the open sky (cool) and back from the ground (warm)
float3 AmbientLight(float3 n)
{
    return lerp(float3(0.17, 0.13, 0.10), float3(0.26, 0.33, 0.44), saturate(n.y * 0.5 + 0.5));
}

// The camera's own distance does not count, so a look straight down is clear and only what lies further off turns blue.
float3 AddHaze(float3 col, float3 posWS, float3 V, float viewDist, float3 sunDir)
{
    float further = max(0.0, viewDist / max(_CamDistance, 1.0) - 1.12);
    float low = exp(-max(posWS.y, 0.0) / (3.0 + _CamDistance * 0.03));     // mist lies in the valleys
    float haze = 1.0 - exp(-further * _HazeDensity * lerp(0.6, 1.0, low));
    float toSun = pow(saturate(dot(-V, sunDir)), 3.0);
    float3 air = lerp(float3(0.36, 0.52, 0.72), float3(0.80, 0.72, 0.60), toSun * 0.6);
    return lerp(col, air, haze);
}

// soft shoulder, so sunlit snow keeps its shape instead of clipping to white
float3 Shoulder(float3 c)
{
    float3 over = max(c - 0.62, 0.0);
    return min(c, 0.62) + 0.38 * (1.0 - exp(-over / 0.38));
}

float Grey(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

// ==================================================================== water

float3 WaterColor(float depth, float cold)
{
    // even steps of colour for every doubling of the depth
    float t = log2(1.0 + max(depth, 0.0) * 0.25);           // 0 m: 0, 12 m: 2, 60 m: 4, 250 m: 6, 1 km: 8, 4 km: 10
    float3 c = lerp(float3(0.120, 0.400, 0.370), float3(0.048, 0.255, 0.285), saturate(t / 2.0));
    c = lerp(c, float3(0.019, 0.145, 0.205), saturate((t - 2.0) / 2.2));
    c = lerp(c, float3(0.010, 0.074, 0.132), saturate((t - 4.2) / 2.6));
    c = lerp(c, float3(0.005, 0.031, 0.070), saturate((t - 6.8) / 3.2));
    // northern water: steel blue instead of turquoise
    float g = Grey(c);
    return lerp(c, float3(g * 0.40, g * 0.98, g * 1.50) * 0.90 + 0.003, cold * 0.70);
}

// Distance to the sea shore (x, land positive) and into a lake (y) in km. Near a shore four taps round off the 1 km steps
// of the map; further than that, or when a pixel is wider than the steps, one tap will do.
float2 ShoreKm(float2 uv, float2 gx, float2 gy, float footKm)
{
    float2 c = SAMPLE_TEXTURE2D_GRAD(_WorldWater, sampler_WorldWater, uv, gx, gy).rg * 25.5 - 12.8;
    UNITY_BRANCH if (footKm < 2.0 && min(abs(c.x), abs(c.y)) < 5.0)
    {
        float2 o = _WorldHeightTexel.xy * 0.8;
        float2 a = SAMPLE_TEXTURE2D_GRAD(_WorldWater, sampler_WorldWater, uv + float2(o.x, o.y * 0.4), gx, gy).rg;
        a += SAMPLE_TEXTURE2D_GRAD(_WorldWater, sampler_WorldWater, uv + float2(-o.x, -o.y * 0.4), gx, gy).rg;
        a += SAMPLE_TEXTURE2D_GRAD(_WorldWater, sampler_WorldWater, uv + float2(-o.x * 0.4, o.y), gx, gy).rg;
        a += SAMPLE_TEXTURE2D_GRAD(_WorldWater, sampler_WorldWater, uv + float2(o.x * 0.4, -o.y), gx, gy).rg;
        c = a * (0.25 * 25.5) - 12.8;
    }
    return c;
}

// one layer of waves drifting along dir: its slope, gone before it is finer than the screen can show
float2 Wave(float2 p, float2 dir, float freq, float t, float amp, float footKm)
{
    float fade = saturate(1.6 - footKm * freq * 5.0);
    float2 w = float2(0, 0);
    UNITY_BRANCH if (fade > 0.0)
    {
        // stretched across the wind, so crests are longer than they are deep
        float2 q = float2(dot(p, dir), dot(p, float2(-dir.y, dir.x)) * 0.45) * freq;
        float3 v = VNoiseD(q - float2(t, 0));
        w = (dir * v.y + float2(-dir.y, dir.x) * (v.z * 0.45)) * (amp * fade);
    }
    return w;
}

// ==================================================================== ground detail

// Bumps finer than the 1 km heightmap: x = height 0..1, yz = slope. Each octave fades out before it gets finer than
// the screen, so the same ground looks right from 5 km and from 500 km. ridge 0 = soft ground, 1 = sharp rock ribs.
float3 GroundBumps(float2 km, float footKm, float ridge, int octaves)
{
    float3 sum = float3(0, 0, 0);
    float f = 0.55, w = 0.5;
    float2 p = km;
    for (int k = 0; k < 6; k++)
    {
        float fade = saturate(1.6 - f * footKm * 4.0);
        UNITY_BRANCH if (fade > 0.0 && k < octaves)
        {
            float3 v = VNoiseD(p * f + float2(k * 17.3, k * 9.1));
            float s = v.x > 0.5 ? -1.0 : 1.0;
            float3 r = float3(1.0 - abs(v.x * 2.0 - 1.0), v.y * 2.0 * s, v.z * 2.0 * s);
            v = lerp(v, r, ridge);
            sum += float3((v.x - 0.5) * w, v.y * 0.5, v.z * 0.5) * fade;
        }
        f *= 2.17; w *= 0.62;
        p = float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8);          // turn each octave, no grid shows
        sum = float3(sum.x, sum.y * 0.8 + sum.z * 0.6, -sum.y * 0.6 + sum.z * 0.8);
    }
    return sum;
}

// Gullies and ribs that run down the slope, as water cuts them; every octave bends the next one, so they branch.
// x = height, yz = slope. fall = slope of the ground.
float3 Gullies(float2 km, float2 fall, float footKm, int octaves)
{
    float3 sum = float3(0, 0, 0);
    float f = 0.62, a = 1.0;
    for (int k = 0; k < 5; k++)
    {
        float fade = saturate(1.7 - f * footKm * 5.0);
        UNITY_BRANCH if (fade > 0.0 && k < octaves)
        {
            float2 s = fall + sum.yz * 0.55;
            float2 side = float2(s.y, -s.x) / max(length(s), 0.12);
            float2 p = km * f + float2(k * 13.7, k * 5.9);
            float2 i = floor(p), q = frac(p);
            float2 u = q * q * (3.0 - 2.0 * q);
            float v = 0.0, d = 0.0;
            for (int y = 0; y < 2; y++)
                for (int x = 0; x < 2; x++)
                {
                    float2 g = float2(x, y);
                    float3 r = Hash23(i + g);
                    float w = (x == 0 ? 1.0 - u.x : u.x) * (y == 0 ? 1.0 - u.y : u.y);
                    float ph = 5.2 * dot(q - g + float2(r.x, r.y) - 0.5, side);
                    v += w * cos(ph);
                    d -= w * sin(ph);
                }
            sum += float3(v * a, side * (d * a)) * fade;
        }
        f *= 2.05; a *= 0.72;
    }
    return sum;
}

// Trees in a jittered grid; up.xy points away from the viewer, so a tree seen from the side stands up and is not a flat
// disc: up.z = how much longer that way, up.w = how thin. x = height of the crown here (0 = open ground), yz = its slope, w = random.
float4 Crowns(float2 p, float density, float4 up)
{
    float2 cell = floor(p), f = frac(p);
    float4 best = float4(0, 0, 0, 0);
    for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++)
        {
            float2 g = float2(x, y);
            float3 r = Hash23(cell + g);
            float2 d = f - g - float2(r.x, r.y);
            float along = dot(d, up.xy);
            d = (d - up.xy * along) * up.w + up.xy * (along * up.z);
            // many small trees, a few old giants
            float big = frac(r.x * 7.0 + r.y * 3.0);
            float size = 0.34 + 0.50 * big * big + 0.12 * r.y;
            // round old crowns between pointed young ones
            float q = dot(d, d) / (size * size);
            float hh = (1.0 - lerp(sqrt(q), q, big)) * (0.62 + 0.45 * r.y);
            if (r.z < density && hh > best.x) best = float4(hh, -d.x / size, -d.y / size, r.x);
        }
    return best;
}

// Colour factor and slope of a forest seen from above: x = brightness, yz = slope, w = how much is tree (0..1)
float4 CanopyLevel(float2 km, float freq, float density, float4 up, float2 sunXZ)
{
    float2 p = km * freq;
    float3 ragged = VNoiseD(p * 2.3);
    p += ragged.yz * 0.10;                                      // ragged outlines instead of perfect circles
    float4 c = Crowns(p, density, up);
    float tree = smoothstep(0.0, 0.30, c.x);
    // branches and leaves: small lumps that break up every crown and the rim between two crowns
    float3 leaf = VNoiseD(p * 5.3 + 9.0);
    float hgt = c.x + (leaf.x - 0.5) * 0.30 + (ragged.x - 0.5) * 0.16;
    float shade = 0.35 * (1.0 - tree);                          // without tree shadows the ground between is simply darker
    UNITY_BRANCH if (_MapDetail > 1.5)
    {
        float4 s = Crowns(p + sunXZ * 0.55, density, up);       // a taller crown towards the sun shades this spot
        shade = saturate((s.x - hgt) * 1.6);
    }
    float lum = lerp(lerp(1.0, 0.62, density), 0.66 + 0.78 * hgt + (c.w - 0.5) * 0.40, tree) * (1.0 - 0.60 * shade);
    return float4(lum, (c.y - leaf.y * 0.14) * tree, (c.z - leaf.z * 0.14) * tree, tree);
}

float4 Canopy(float2 km, float footKm, float density, float4 up, float2 sunXZ)
{
    // crowns about 7 pixels wide: close by single groves and trees, further off clumps of forest
    float lv = clamp(log2(0.145 / max(footKm, 1e-4)), -0.5, 6.0);
    float l0 = floor(lv), t = smoothstep(0.25, 0.75, lv - l0);
    // every second grid lies turned, so two neighbours never line up
    float odd = step(0.25, frac(l0 * 0.5));
    float4 a = float4(1, 0, 0, 0), b = float4(1, 0, 0, 0);
    // only where one grid turns into the next are both of them needed
    UNITY_BRANCH if (t < 0.999)
    {
        a = CanopyLevel(lerp(km, float2(km.y + 3.7, km.x), odd), exp2(l0), density, lerp(up, up.yxzw, odd), lerp(sunXZ, sunXZ.yx, odd));
        a = lerp(a, float4(a.x, a.z, a.y, a.w), odd);
    }
    UNITY_BRANCH if (t > 0.001)
    {
        b = CanopyLevel(lerp(float2(km.y + 3.7, km.x), km, odd), exp2(l0 + 1.0), density, lerp(up.yxzw, up, odd), lerp(sunXZ.yx, sunXZ, odd));
        b = lerp(float4(b.x, b.z, b.y, b.w), b, odd);
    }
    return lerp(a, b, t);
}

// Dried mud: x = distance to the nearest crack (0 on it), yz = direction across the crack
float3 CrackedPlates(float2 p)
{
    float2 cell = floor(p), f = frac(p);
    float d1 = 9.0, d2 = 9.0;
    float2 v1 = float2(0, 0), v2 = float2(0, 0);
    for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++)
        {
            float2 g = float2(x, y);
            float3 r = Hash23(cell + g);
            float2 v = g + float2(r.x, r.y) - f;
            float d = dot(v, v);
            if (d < d1) { d2 = d1; v2 = v1; d1 = d; v1 = v; }
            else if (d < d2) { d2 = d; v2 = v; }
        }
    float2 across = v2 - v1;
    float len = max(length(across), 0.05);
    across /= len;
    return float3((d2 - d1) * 0.5 / len, across.x, across.y);
}

// Burnt, dead ground: cracked plates in two sizes, with pale dust lying over them in drifts.
// x = how deep in a crack, yz = slope, w = dust
float4 DeadGround(float2 km, float footKm)
{
    float dust = smoothstep(0.46, 0.72, Fbm3(km * 0.23 + 80.0));
    float2 warp = float2(VNoise(km * 1.7), VNoise(km * 1.7 + 31.0)) * 0.5;
    float4 o = float4(0, 0, 0, dust);
    for (int k = 0; k < 2; k++)
    {
        float f = k == 0 ? 0.9 : 4.3;
        float fade = saturate(1.6 - footKm * f * 5.0) * (1.0 - 0.85 * dust);
        UNITY_BRANCH if (fade > 0.0)
        {
            float3 c = CrackedPlates((km + warp) * f);
            float w = 0.035 + footKm * f * 0.7;
            float line01 = (1.0 - smoothstep(0.0, w, c.x)) * fade * (k == 0 ? 1.0 : 0.6);
            o.x = max(o.x, line01);
            o.y += c.y * line01;
            o.z += c.z * line01;
        }
    }
    return o;
}

// Wind-blown sand: gentle windward side, steep lee side. x = height, yz = slope
float3 Dunes(float2 km, float freq, float2 dir, float bend)
{
    float3 n1 = VNoiseD(km * freq * 0.23 + 5.0), n2 = VNoiseD(km * freq * 0.8 + 11.0);
    float ph = dot(km, dir) * freq + bend * n1.x + bend * 0.22 * n2.x;
    float2 grad = dir * freq + bend * 0.23 * freq * n1.yz + bend * 0.176 * freq * n2.yz;
    float p = frac(ph);
    float up = 0.72;
    float hgt = p < up ? smoothstep(0.0, up, p) : 1.0 - smoothstep(up, 1.0, p);
    float q = p < up ? p / up : (p - up) / (1.0 - up);
    float d = 6.0 * q * (1.0 - q) * (p < up ? 1.0 / up : -1.0 / (1.0 - up));
    float amp = 0.35 + 0.65 * n2.x;
    return float3(hgt * amp, grad * (d * amp / freq));
}

// ==================================================================== map border and paper

// The paper map: ink first (along the coasts), then the sheet itself grows in from the coasts, then it covers all.
float3 PaperMap(float3 land, float2 xz, float2 uv, float2 gx, float2 gy, float edge)
{
    float3 paper = SAMPLE_TEXTURE2D_GRAD(_WorldParchment, sampler_WorldParchment, uv, gx, gy).rgb;
    // past the drawing the sheet goes on blank, darkens to an old torn rim, and lies on a dark table
    float outKm = -edge;
    float3 blank = SRGB(float3(0.80, 0.71, 0.53)) * (0.86 + 0.28 * Fbm3(xz * 0.011));
    float3 rimCol = SAMPLE_TEXTURE2D_LOD(_WorldParchment, sampler_WorldParchment, uv, 5.0).rgb;
    float3 sheet = lerp(paper, lerp(rimCol, blank, smoothstep(0.0, 130.0, outKm)), smoothstep(-10.0, 25.0, outKm));
    float torn = outKm + (Fbm3(xz * 0.016 + 31.0) - 0.5) * 70.0 + (VNoise(xz * 0.09) - 0.5) * 16.0;
    sheet *= 1.0 - 0.45 * smoothstep(90.0, 215.0, torn);
    float3 table = SRGB(float3(0.11, 0.095, 0.08)) * lerp(0.35, 1.0, smoothstep(215.0, 420.0, outKm));
    sheet = lerp(sheet, table, smoothstep(205.0, 215.0, torn));
    float P = _ParchmentBlend;
    if (P > 0.995) return sheet;

    float coast = 1.0 - saturate(abs(SAMPLE_TEXTURE2D_LOD(_WorldWater, sampler_WorldWater, uv, 6.0).r * 25.5 - 12.8) / 12.0);
    float grain = Fbm3(xz * 0.0065 + 3.0) * 0.8 + Fbm3(xz * 0.03) * 0.2;
    // when each spot turns: coasts early, the middle of the lands and seas late
    float turn = saturate(0.15 + 0.62 * grain + 0.38 * (1.0 - coast));
    float ink = saturate((P * 1.9 - turn * 0.75) / 0.25);
    float grow = smoothstep(-0.13, 0.13, P * 1.26 - 0.13 - turn * 0.95);
    // the drawn lines alone: the drawing against its own blurred tone
    float3 tone = SAMPLE_TEXTURE2D_LOD(_WorldParchment, sampler_WorldParchment, uv, 4.5).rgb;
    float lineDark = saturate(Grey(paper) / max(Grey(tone), 0.02) * 1.06);
    float3 c = land;
    // the painted land first thins to a water colour on the sheet
    float g = Grey(c);
    float3 wash = tone * (0.45 + 0.75 * saturate(sqrt(g) * 1.35)) * lerp(float3(1, 1, 1), c / max(g, 0.02), 0.45);
    c = lerp(c, wash, ink * 0.72);
    c *= lerp(1.0, lineDark, ink);
    // a slightly darker, damp rim runs ahead of the paper
    c *= 1.0 - 0.22 * smoothstep(0.0, 0.5, grow) * (1.0 - smoothstep(0.5, 1.0, grow));
    return lerp(c, sheet, grow);
}

float3 MistColor() { return float3(0.30, 0.39, 0.46); }

// ==================================================================== the whole surface

float3 SurfaceColor(SurfaceIn i)
{
    float2 uv = i.uv;
    float2 km = i.posWS.xz;
    float3 toCam = _WorldSpaceCameraPos - i.posWS;
    float viewDist = length(toCam);
    float3 V = toCam / viewDist;
    float2 gx = i.dx * _WorldSize.zw, gy = i.dy * _WorldSize.zw;   // texture gradients
    float footKm = max(max(length(i.dx), length(i.dy)), 1e-4);     // km per screen pixel
    float edge = EdgeKm(km);

    // the finished paper map needs none of the land
    UNITY_BRANCH if (_ParchmentBlend > 0.995) return PaperMap(float3(0, 0, 0), km, uv, gx, gy, edge);

    // ---- height and normal, filtered to the pixel footprint (no shimmer when far away)
    float texKm = _WorldSize.x * _WorldHeightTexel.x;              // km per heightmap texel
    float lodF = max(0.0, log2(footKm / texKm));
    float stepT = exp2(lodF);
    float2 o = _WorldHeightTexel.xy * stepT;
    float h  = HeightM(uv, lodF * 0.6);
    float hl = HeightM(uv - float2(o.x, 0), lodF), hr = HeightM(uv + float2(o.x, 0), lodF);
    float hd = HeightM(uv - float2(0, o.y), lodF), hu = HeightM(uv + float2(0, o.y), lodF);
    float kmStep = stepT * texKm;

    // ---- climate now (sea-level climate, lapse rate, seasonal swing)
    float tMean = SAMPLE_TEXTURE2D_LOD(_WorldClimT, sampler_WorldClimT, uv, 0.0).r - 0.0065 * max(h, 0.0);
    float tAmp = SAMPLE_TEXTURE2D_LOD(_WorldClimA, sampler_WorldClimA, uv, 0.0).r;
    float tNow = tMean + tAmp * SeasonalFactor(), tSummer = tMean + tAmp;

    // ---- water: the shore comes from smooth distance fields (km), with a little sub-km wiggle up close
    float2 shore = ShoreKm(uv, gx, gy, footKm);
    float nearF = saturate(1.0 - footKm * 4.0);
    float shoreN = 0.0;
    UNITY_BRANCH if (nearF > 0.0 && min(abs(shore.x), abs(shore.y)) < 5.0)
        shoreN = ((VNoise(km * 6.0) - 0.5) * 0.22 + (VNoise(km * 1.7 + 9.0) - 0.5) * 0.45) * nearF;
    float coastKm = shore.x + shoreN, lakeKm = shore.y - shoreN * 0.7;
    float oceanMask = saturate(0.5 - coastKm / footKm);
    float lakeMask = saturate(0.5 + lakeKm / footKm);
    float waterMask = max(oceanMask, lakeMask);
    float cold = saturate((8.0 - tMean) / 9.0);

    float3 col = float3(0, 0, 0);
    float3 light = i.sunCol * (saturate(i.sunDir.y) * i.shadow) + AmbientLight(float3(0, 1, 0));

    // ---- everything about the land is skipped on open water
    UNITY_BRANCH if (waterMask < 0.999)
    {
        float2 rise = float2(max(hr, 0.0) - max(hl, 0.0), max(hu, 0.0) - max(hd, 0.0)) / (2000.0 * kmStep);
        float slope = length(rise);
        // the big shapes of the land once more from coarser heights: ranges and basins stay readable from far away
        float2 o2 = o * 5.0;
        float lod2 = lodF + 2.3;
        float2 riseBig = float2(max(HeightM(uv + float2(o2.x, 0), lod2), 0.0) - max(HeightM(uv - float2(o2.x, 0), lod2), 0.0),
                                max(HeightM(uv + float2(0, o2.y), lod2), 0.0) - max(HeightM(uv - float2(0, o2.y), lod2), 0.0)) / (10000.0 * kmStep);
        float wide = saturate(log2(max(footKm, 0.05) / 0.1) / 4.0);     // 0 close .. 1 at 1.6 km per pixel
        float2 relief = (rise * lerp(1.0, 1.9, wide) + riseBig * lerp(0.5, 2.6, wide)) * _HeightScale;
        // steep faces keep some light: squash the exaggerated slope
        relief /= sqrt(1.0 + dot(relief, relief) * 0.16);

        // ---- colour map and splat (forest, rock, snow, sand sea); near borders wander instead of showing the 1 km texels
        float near01 = saturate(1.5 - footKm * 2.2) * i.detail;
        float2 uvD = uv;
        UNITY_BRANCH if (near01 > 0.0)
        {
            float2 wob = VNoiseD(km * 1.9).yz * 0.20 + VNoiseD(km * 4.3 + 47.0).yz * 0.09;
            uvD += wob * (1.5 * near01) * _WorldSize.zw;
        }
        float4 splat = SAMPLE_TEXTURE2D_GRAD(_WorldSplat, sampler_WorldSplat, uvD, gx, gy);
        float3 alb = SAMPLE_TEXTURE2D_GRAD(_WorldAlbedo, sampler_WorldAlbedo, uvD, gx, gy).rgb;
        float forest = splat.r, rock = splat.g, snow = splat.b, sand = splat.a * (1.0 - splat.g);
        float2 bump = float2(0, 0);

        // ---- close-up detail, finer than the 1 km maps
        UNITY_BRANCH if (near01 > 0.0 && _MapDetail > 0.5)
        {
            bool full = _MapDetail > 1.5;
            float bare = saturate(rock * 1.2 + smoothstep(0.10, 0.35, slope));
            float3 g = GroundBumps(km, footKm, bare * 0.45, full ? 6 : 3);
            float amt = lerp(0.10, 0.34, bare) * (1.0 - 0.55 * snow) * (1.0 - 0.8 * sand) * (1.0 - 0.5 * forest);
            bump += g.yz * (amt * near01);
            alb *= 1.0 + g.x * near01 * lerp(0.35, 0.75, bare) * (1.0 - snow * 0.8) * (1.0 - 0.7 * sand);
            float cut = smoothstep(0.03, 0.30, slope) * lerp(0.55, 1.0, bare) * (1.0 - 0.6 * forest) * (1.0 - 0.8 * sand) * near01;
            UNITY_BRANCH if (cut > 0.01)
            {
                float3 gul = Gullies(km + g.yz * 0.15, rise * _HeightScale, footKm, full ? 5 : 3);
                bump += gul.yz * (0.62 * cut);
                alb *= 1.0 + gul.x * 0.13 * cut * (1.0 - 0.6 * snow);
            }
            // rock beds: darker and lighter layers that follow the height and show where the rock is steep
            float bedK = bare * (1.0 - snow) * saturate(1.5 - footKm * 7.0) * smoothstep(0.12, 0.45, slope);
            UNITY_BRANCH if (bedK > 0.01)
            {
                float beds = (h + g.x * 160.0) * 0.011 + 1.5 * VNoise(km * 0.11);
                float bed = VNoise(float2(beds, 3.5)) * 0.6 + VNoise(float2(beds * 3.1, 9.5)) * 0.4;
                alb *= lerp(1.0, 0.70 + 0.62 * bed, bedK);
            }
            // dead land (ash and the dark land): no green in the colour, and dark
            float dead = smoothstep(0.0, 0.10, (alb.r - alb.g) / max(alb.r, 0.01)) * (1.0 - snow);
            float burnt = dead * (1.0 - smoothstep(0.05, 0.12, Grey(alb))) * (1.0 - sand) * (1.0 - smoothstep(0.10, 0.35, slope)) * near01;
            UNITY_BRANCH if (burnt > 0.02)
            {
                float4 dg = DeadGround(km, footKm);
                alb = lerp(alb, float3(0.105, 0.098, 0.092), dg.w * 0.40 * burnt);
                alb *= 1.0 - 0.52 * dg.x * burnt;
                bump += dg.yz * (0.30 * burnt);
            }
            // dunes with ripples on their backs
            UNITY_BRANCH if (sand > 0.02)
            {
                float big = saturate(1.5 - footKm * 5.0), mid = saturate(1.5 - footKm * 26.0), fine = saturate(1.5 - footKm * 120.0);
                float3 d1 = Dunes(km, 0.55, float2(0.80, 0.60), 3.4);
                float3 d2 = float3(0.4, 0.0, 0.0), d3 = float3(0.4, 0.0, 0.0);
                UNITY_BRANCH if (mid > 0.0) d2 = Dunes(km, 3.1, float2(0.93, 0.37), 2.2);
                UNITY_BRANCH if (fine > 0.0 && full) d3 = Dunes(km, 15.0, float2(0.72, 0.69), 1.6);
                bump += (d1.yz * (0.34 * big) + d2.yz * (0.15 * mid) + d3.yz * (0.07 * fine)) * (sand * near01);
                alb *= 1.0 + ((d1.x - 0.4) * 0.16 * big + (d2.x - 0.4) * 0.08 * mid) * sand * near01;
            }
            UNITY_BRANCH if (forest > 0.02)
            {
                // full forest closes its canopy, a little forest is scattered trees; on burnt ground they are bare and thin
                float stand = Fbm3(km * 0.9 + 60.0);               // older and younger stands
                float lean = length(V.xz);
                float4 up = float4(V.xz / max(lean, 0.05), 1.0 - 0.38 * lean, lerp(1.0, 2.1, dead));
                float4 c = Canopy(km, footKm, saturate(forest * (1.0 + 0.6 * stand)) * lerp(0.93, 0.75, dead), up, i.sunDir.xz);
                c.x *= (0.80 + 0.40 * stand) * (1.0 + 0.4 * dead * c.w);     // bleached dead wood
                float fw = saturate(forest * 3.0) * near01;
                float3 leaf = alb * lerp(1.16, 1.0, forest);
                alb = lerp(alb, leaf * c.x, fw);
                bump = lerp(bump, bump * 0.5 + c.yz * float2(-0.62, -0.62), c.w * fw);
            }
        }

        float2 allSlope = relief + bump;
        float3 n = normalize(float3(-allSlope.x, 1.0, -allSlope.y));

        // ---- seasons: the colour map shows high summer with its lasting snow, so only the difference to summer is added here
        float dormant = (saturate((7.0 - tNow) / 9.0) - saturate((7.0 - tSummer) / 9.0)) * (1.0 - snow);
        alb = lerp(alb, alb * float3(1.12, 0.96, 0.78), dormant * lerp(0.55, 0.2, forest));
        // snow from the climate at this time of year (forest still shows through, steep rock sheds snow)
        float snowNow = (saturate((0.5 - tNow) / 5.0) - saturate((0.5 - tSummer) / 5.0)) * (1.0 - 0.55 * forest) * (1.0 - smoothstep(0.5, 1.0, slope));
        alb = lerp(alb, float3(0.82, 0.87, 0.93), snowNow);
        snow = max(snow, snowNow);

        // ---- light
        float ndl = saturate(dot(n, i.sunDir));
        float3 amb = AmbientLight(n);
        light = i.sunCol * (ndl * i.shadow) + amb;
        col = alb * light;
        // snow: light travels inside it, so shade turns blue rather than grey, and it glitters close by
        col += snow * alb * float3(0.02, 0.05, 0.10) * (1.0 - ndl * i.shadow);
        float glitter = saturate(1.5 - footKm * 30.0) * snow * near01;
        UNITY_BRANCH if (glitter > 0.0)
        {
            float2 gp = floor(km * exp2(floor(log2(0.45 / footKm))));
            float r = Hash21(gp), tw = frac(Hash21(gp + 19.0) + dot(V, float3(5.0, 9.0, 7.0)));
            col += glitter * i.sunCol * (ndl * i.shadow * 0.8 * step(0.988, r) * step(0.55, tw));
        }

        // beaches: a thin sand strip along low, gentle shores, wet at the water's edge
        float dry = min(coastKm, -lakeKm + 0.25);
        float beach = (1.0 - smoothstep(0.10, 0.55, dry)) * (1.0 - smoothstep(6.0, 30.0, h - max(0.0, -lakeKm) * 4.0)) * (1.0 - smoothstep(0.03, 0.12, slope))
                      * nearF * (1.0 - snow) * (1.0 - cold * 0.6);
        float3 sandCol = lerp(alb, float3(0.60, 0.51, 0.34), 0.75) * lerp(0.62, 1.0, smoothstep(0.02, 0.16, dry));
        col = lerp(col, sandCol * light, beach * 0.85);
    }

    // ---- water
    UNITY_BRANCH if (waterMask > 0.001)
    {
        bool isLake = lakeMask > oceanMask;
        float lakeDepth = SAMPLE_TEXTURE2D_GRAD(_WorldLake, sampler_WorldLake, uv, gx, gy).r * 510.0;
        float offKm = isLake ? lakeKm : -coastKm;
        // right at the shore the depth follows the distance, so the shallows are smooth and not made of texels
        float depth = isLake ? lakeDepth : max(-h, 0.0);
        depth = lerp(offKm * 4.0, max(depth, offKm * 2.0), smoothstep(0.5, 9.0, offKm));
        depth *= 0.75 + 0.5 * Fbm3(km * 0.045 + 13.0);            // drifting shades, no rings round the land
        float3 body = WaterColor(depth, cold);
        // shapes of the sea floor glimmer through
        float2 floorRise = float2(hr - hl, hu - hd) / (2000.0 * kmStep);
        float floorL = clamp(dot(floorRise, i.sunDir.xz) * -9.0, -1.0, 1.0);
        body *= 1.0 + 0.16 * floorL * (isLake ? 0.0 : 1.0) * saturate(offKm * 0.2);
        body *= 0.95 + 0.10 * VNoise(km * 0.006 + 7.0);
        // the bottom itself in the last metres
        body = lerp(float3(0.42, 0.45, 0.31), body, saturate(depth / 4.0 + 0.45));

        // waves: drifting layers that cross each other, with gusts of rough and smooth water
        float t = _Time.y;
        float2 sw = float2(0, 0);
        UNITY_BRANCH if (footKm < 0.125)
        {
            sw = Wave(km, float2(0.80, 0.60), 2.6, t * 0.35, 0.040, footKm)
               + Wave(km, float2(0.97, -0.24), 7.0, t * 0.55, 0.045, footKm)
               + Wave(km, float2(0.45, 0.89), 19.0, t * 0.80, 0.050, footKm);
            if (_MapDetail > 0.5) sw += Wave(km, float2(0.71, 0.70), 47.0, t * 1.10, 0.050, footKm);
            sw *= (isLake ? 0.6 : 1.0) * (0.4 + 1.1 * Fbm3(km * 0.23 + t * 0.01));
        }
        float3 wn = normalize(float3(-sw.x, 1.0, -sw.y));
        float3 H = normalize(i.sunDir + V);
        float nh = saturate(dot(wn, H));
        float spec = (pow(nh, 180.0) * 0.26 + pow(nh, 30.0) * 0.025) * i.shadow;
        float fres = 0.02 + 0.98 * pow(1.0 - saturate(dot(wn, V)), 5.0);
        float3 wcol = body * (i.sunCol * (0.72 * i.shadow * (0.6 + 0.4 * saturate(dot(wn, i.sunDir) * 1.6))) + 0.30);
        wcol = lerp(wcol, float3(0.36, 0.52, 0.72), fres * 0.6) + i.sunCol * spec;
        // foam: a soft broken rim on the sea shore, and close by two lines of surf rolling in
        float rimW = max(0.22, footKm * 0.9);
        UNITY_BRANCH if (offKm < max(1.3, rimW + 0.13) && footKm < 1.05)
        {
            float foamN = Fbm3(km * 5.0 + t * 0.03);
            float foam = (1.0 - smoothstep(0.0, rimW, offKm + (foamN - 0.5) * 0.25 * nearF)) * lerp(0.35, 0.75, nearF * foamN);
            float roll = frac(offKm * 1.6 + t * 0.07 + foamN * 0.5);
            foam += smoothstep(0.80, 0.93, roll) * (1.0 - smoothstep(0.93, 1.0, roll)) * smoothstep(0.42, 0.62, foamN) * (1.0 - smoothstep(0.3, 1.3, offKm)) * saturate(1.4 - footKm * 9.0) * 0.6;
            foam *= saturate(1.15 - footKm * 1.1) * (isLake ? 0.15 : 1.0);
            wcol = lerp(wcol, float3(0.80, 0.86, 0.86) * (i.sunCol * (0.62 * i.shadow) + 0.32), saturate(foam));
        }
        // lake ice in hard winters
        float ice = lakeMask * saturate((-2.0 - tNow) / 4.0);
        wcol = lerp(wcol, float3(0.64, 0.75, 0.85) * light, ice);
        col = lerp(col, wcol, waterMask);
    }

    col = AddHaze(col, i.posWS, V, viewDist, i.sunDir);
    col = Shoulder(col);
    UNITY_BRANCH if (edge < 175.0)
    {
        float mist = 1.0 - smoothstep(-70.0, 85.0, edge + (VNoise(km * 0.012) - 0.5) * 110.0 + (Fbm3(km * 0.045) - 0.5) * 60.0);
        col = lerp(col, MistColor() * (0.94 + 0.12 * Fbm3(km * 0.008)), mist);
    }

    UNITY_BRANCH if (_ParchmentBlend > 0.001) col = PaperMap(col, km, uv, gx, gy, edge);
    return col;
}

// ==================================================================== rivers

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
    float qMin = pix * 70.0;
    o.vis = saturate((v.q - qMin) / max(qMin, 1.0)) * saturate(1.0 - _ParchmentBlend * 2.2);
    float minHalf = pix * lerp(0.5, 2.3, saturate(log10(max(v.q, 1.0)) / 3.8));
    float hw = max(v.halfKm * 2.0, minHalf) * 1.25;   // drawn twice as wide as real; the outer part is the soft bank
    float3 p = c + float3(v.side.x, 0, v.side.y) * (v.s * hw);
    p.y = DisplayY(HeightM(WorldUV(p.xz), 0));
    p.y = max(p.y, c.y) + dist * 0.0015 + 0.002;      // float just above the carved channel
    o.posWS = p;
    return o;
}

// side -1..1, returns colour and alpha
float4 RiverColor(float3 posWS, float side, float vis, float3 sunDir, float3 sunCol, float shadow)
{
    float3 toCam = _WorldSpaceCameraPos - posWS;
    float viewDist = length(toCam);
    float3 V = toCam / viewDist;
    float s = abs(side);
    float water = 1.0 - smoothstep(0.50, 0.80, s);
    float bank = 1.0 - smoothstep(0.70, 1.0, s);
    float tMean = SAMPLE_TEXTURE2D_LOD(_WorldClimT, sampler_WorldClimT, WorldUV(posWS.xz), 0.0).r;
    float cold = saturate((8.0 - tMean) / 9.0);
    // deeper in the middle; the bank is damp dark ground
    float3 body = lerp(WaterColor(45.0, cold), WaterColor(90.0, cold), 1.0 - s);
    // the water takes on some of the land it runs through
    float3 ground = SAMPLE_TEXTURE2D_LOD(_WorldAlbedo, sampler_WorldAlbedo, WorldUV(posWS.xz), 2.0).rgb;
    body = lerp(body, ground * float3(0.40, 0.50, 0.56), 0.22);
    float3 light = sunCol * (0.70 * shadow) + 0.30;
    float fres = 0.02 + 0.98 * pow(1.0 - saturate(V.y), 5.0);
    float glint = pow(saturate(normalize(sunDir + V).y), 60.0) * 0.05 * shadow;
    float3 col = lerp(body * light, float3(0.36, 0.52, 0.72), fres * 0.6) + sunCol * glint;
    col = lerp(float3(0.045, 0.050, 0.030) * light, col, water);
    col = Shoulder(AddHaze(col, posWS, V, viewDist, sunDir));
    float inside = smoothstep(60.0, 260.0, EdgeKm(posWS.xz));
    return float4(col, lerp(bank * 0.45, 0.94, water) * vis * inside);
}

#endif
