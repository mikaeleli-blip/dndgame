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

// Foul water round the dark land (south-east) and the ash coast (west): two soft shapes in map km, moved about by noise.
float FoulWater(float2 km)
{
    float n = (VNoise(km * 0.007 + 3.0) - 0.5) * 0.5;
    float2 a = (km - float2(7900.0, 150.0)) / float2(1750.0, 1350.0);
    float2 b = (km - float2(1250.0, 2350.0)) / float2(900.0, 640.0);
    return 1.0 - smoothstep(0.45, 1.05, min(length(a), length(b)) + n);
}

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

// The shoreline as it is drawn: the same distances with a little sub-km wiggle up close. Land and rivers both use it,
// so a river ends exactly where the water that you see begins.
float2 DrawnShoreKm(float2 km, float2 shore, float footKm)
{
    float nearF = saturate(1.0 - footKm * 4.0);
    float n = 0.0;
    UNITY_BRANCH if (nearF > 0.0 && min(abs(shore.x), abs(shore.y)) < 5.0)
        n = clamp((VNoise(km * 6.0) - 0.5) * 0.22 + (VNoise(km * 1.7 + 9.0) - 0.5) * 0.45, -0.07, 0.15) * nearF;      // a wider wiggle makes puddles in the beaches and closes the creeks (Rivers.EndAtFirstWater in WorldGen counts on 0.15)
    return float2(shore.x + n, shore.y - n * 0.7);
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

// Bare crags 100 to 500 m across: sharp ribs with clefts between them, drawn out down the slope.
// x = height -0.5..0.5, yz = slope. fall = direction down the slope (unit length).
float3 Crags(float2 km, float2 fall, float footKm, int octaves)
{
    float3 sum = float3(0, 0, 0);
    float2 side = float2(-fall.y, fall.x);
    float f = 1.7, a = 0.5;
    for (int k = 0; k < 4; k++)
    {
        float fade = saturate(1.7 - f * footKm * 4.0);
        UNITY_BRANCH if (fade > 0.0 && k < octaves)
        {
            // each octave leans on the one before, so small ribs branch off the big ones
            float2 p = (km + sum.yz * 0.05) * f + float2(k * 11.3, k * 23.9);
            float3 v = VNoiseD(p);
            float s = v.x > 0.5 ? -2.0 : 2.0;
            float2 g = v.yz * s;
            // steeper across the ribs than along them
            g = side * dot(g, side) * 1.25 + fall * dot(g, fall) * 0.60;
            sum += float3((0.5 - abs(v.x * 2.0 - 1.0)) * a, g * 0.42) * fade;
        }
        f *= 2.13; a *= 0.60;
    }
    return sum;
}

// Trees are drawn as standing figures laid on the ground: seen at a slant, a tree covers the ground behind it for as long as
// it is tall. q = this spot from the foot of the tree, in tree units; back = direction away from the viewer; tall = length of
// the figure on the ground (0 = seen from straight above). kind 0 = leaf tree, 1 = conifer, 2 = dead.
// x = covered 0..1, y = side -1..1, z = height in the tree 0..1
float3 Figure(float2 q, float2 back, float tall, float r, float kind, float soft)
{
    float u = dot(q, back), side = q.x * back.y - q.y * back.x;
    float3 o;
    if (kind < 0.5)
    {
        // leaf tree: a round crown on a short trunk
        float len = r * (1.0 + 0.15 * tall);
        float v = (u - tall * 0.45) / len;
        float ragged = 1.0 + 0.14 * sin(side / r * 5.0 + v * 7.0 + r * 60.0);
        float rr = sqrt(v * v + side * side / (r * r)) * ragged;
        o = float3(saturate((1.0 - rr) * r / soft + 0.5), clamp(side / r, -1.0, 1.0), saturate(v * 0.5 + 0.5));
    }
    else
    {
        float z = saturate(u / max(tall, 0.001));
        float w, sideways;
        if (kind < 1.5)
        {
            // conifer: tiers of branches, narrower to the tip
            float tier = frac(z * 4.0 + 0.15);
            w = r * (1.0 - z) * (1.12 - 0.34 * tier);
            sideways = length(float2(side, min(u, 0.0) * 2.2));
        }
        else
        {
            // dead tree: a bare trunk with a few broken branches
            float twig = frac(z * 3.3 + r * 9.0);
            w = r * (0.13 * (1.0 - 0.7 * z) + 0.42 * (1.0 - z) * saturate(1.0 - twig * 3.2) * step(0.22, z));
            sideways = length(float2(side, min(u, 0.0) * 2.2));
        }
        float top = saturate((tall + soft - u) / soft);
        o = float3(saturate((w - sideways) / soft + 0.5) * top * saturate(w / soft * 1.5 + 0.2), clamp(side / max(w, 0.001), -1.0, 1.0), z);
    }
    return o;
}

// One size of trees. x = brightness times cover, y = cover, z = shadow on the ground, w = height in the tree
float4 Trees(float2 p, float soft, float density, float needle, float dead, float2 back, float slant, float2 sunXZ)
{
    float tallest = 1.55 * slant;
    float4 o = float4(0, 0, 0, 0);
    float best = -9.0;
    float2 q0 = p - back * (tallest * 0.42);               // look at the trees between here and the viewer
    float2 cell = floor(q0);
    for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++)
        {
            float2 id = cell + float2(x, y);
            float3 r = Hash23(id);
            if (r.z < density)
            {
                float2 d = p - id - float2(r.x, r.y);
                float r4 = frac(r.x * 7.0 + r.y * 3.0), r5 = frac(r.x * 13.0 + r.z * 5.0);
                float kind = r5 < dead ? 2.0 : (r4 < needle ? 1.0 : 0.0);
                float big = 0.62 + 0.55 * r5 * r5 + 0.12 * r4;
                float rad = (kind < 0.5 ? 0.52 : 0.33) * big;
                float tall = (kind < 0.5 ? 0.62 : 1.45) * big * slant;
                float3 t = Figure(d, back, tall, rad, kind, soft);
                // sun from one side, darker towards the foot; conifers also between their tiers
                float sunSide = dot(float2(back.y, -back.x), sunXZ) * t.y * 0.42;
                float lum = kind < 0.5 ? 0.70 + 0.62 * t.z : 0.62 + 0.62 * t.z - 0.22 * frac(t.z * 4.0 + 0.15);
                lum = (lum + sunSide) * (0.82 + 0.40 * r.y);
                float nearer = dot(d, back);
                if (nearer > best) { o.x = lerp(o.x, lum, t.x); o.w = lerp(o.w, t.z, t.x); }
                else { o.x += lum * t.x * (1.0 - o.y); o.w += t.z * t.x * (1.0 - o.y); }
                if (t.x > 0.3) best = max(best, nearer);
                o.y = max(o.y, t.x);
            }
        }
    // their shadows: the same figures laid down away from the sun
    UNITY_BRANCH if (_MapDetail > 1.5)
    {
        float2 away = -normalize(sunXZ);
        float2 cs = floor(p - away * 0.62);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                float2 id = cs + float2(i, j);
                float3 r = Hash23(id);
                if (r.z < density)
                {
                    float r4 = frac(r.x * 7.0 + r.y * 3.0), r5 = frac(r.x * 13.0 + r.z * 5.0);
                    float kind = r5 < dead ? 2.0 : (r4 < needle ? 1.0 : 0.0);
                    float big = 0.62 + 0.55 * r5 * r5 + 0.12 * r4;
                    float3 t = Figure(p - id - float2(r.x, r.y), away, (kind < 0.5 ? 0.75 : 1.45) * big, (kind < 0.5 ? 0.52 : 0.33) * big, kind, soft * 1.6);
                    o.z = max(o.z, t.x);
                }
            }
    }
    else o.z = 0.4;
    return o;
}

// All trees have one size on the ground within a picture; zooming in, big ones make room for more and smaller ones.
float4 Forest(float2 km, float footKm, float density, float needle, float dead, float3 V, float2 sunXZ)
{
    float lean = length(V.xz);
    float2 back = -V.xz / max(lean, 0.05);
    float slant = min(lean / max(V.y, 0.2), 1.35);
    float lv = clamp(log2(0.095 / max(_CamDistance * _PixelAngle, 1e-4)), -1.0, 4.4);
    float l0 = floor(lv), t = smoothstep(0.40, 1.0, lv - l0);
    float freq = exp2(l0);
    float4 a = Trees(km * freq, footKm * freq, density * (1.0 - t), needle, dead, back, slant, sunXZ);
    UNITY_BRANCH if (t > 0.001)
    {
        float4 b = Trees(km * freq * 2.0 + 7.3, footKm * freq * 2.0, density * t, needle, dead, back, slant, sunXZ);
        // the bigger tree stands in front
        a = float4(a.x + b.x * (1.0 - a.y), a.y + b.y * (1.0 - a.y), max(a.z, b.z), a.w + b.w * (1.0 - a.y));
    }
    return a;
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
    float up = 0.66;
    float hgt = p < up ? smoothstep(0.0, up, p) : 1.0 - smoothstep(up, 1.0, p);
    float q = p < up ? p / up : (p - up) / (1.0 - up);
    float d = 6.0 * q * (1.0 - q) * (p < up ? 1.0 / up : -0.42 / (1.0 - up));      // lee side softened: sand glows in the shade
    float amp = 0.55 + 0.45 * n2.x;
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
    float front = P * 1.30 - 0.10 - turn * 0.95;        // passes zero where the sheet has arrived
    float ink = smoothstep(-0.16, -0.05, front);        // the ink runs only a little ahead of it
    float grow = smoothstep(-0.05, 0.05, front);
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

// (also the camera's background, see MapCamera)
float3 MistColor() { return float3(0.36, 0.44, 0.51); }

// How much of the border mist covers a spot. All the map's own coasts stay clear of it, only the dark land in the south-east
// runs on over the border, so there it starts further in.
float MistCover(float2 km, float edge)
{
    float bank = 75.0 * smoothstep(6300.0, 7100.0, km.x) * (1.0 - smoothstep(900.0, 1300.0, km.y));
    // long bays and capes along the west and east side, where there is room for them
    float sides = min(km.x, _WorldSize.x - km.x) - 110.0 * VNoise(km * 0.0055 + 11.0);
    edge = min(edge, sides);
    return 1.0 - smoothstep(28.0, 78.0, edge - bank + (VNoise(km * 0.012) - 0.5) * 34.0 + (Fbm3(km * 0.05) - 0.5) * 26.0);
}

// A sea of cloud, lit by the sun: billows of three sizes that drift slowly.
float3 MistLight(float2 km, float footKm, float3 sunDir)
{
    float t = _Time.y;
    float3 a = VNoiseD(km * 0.0052 + float2(t * 0.004, 0.0));
    float2 k2 = float2(km.x * 0.8 - km.y * 0.6, km.x * 0.6 + km.y * 0.8), k3 = float2(km.x * 0.28 - km.y * 0.96, km.x * 0.96 + km.y * 0.28);   // turned, so no grid shows
    float3 b = VNoiseD(k2 * 0.0140 + a.yz * 0.35 - float2(t * 0.006, t * 0.003));
    float3 c = VNoiseD(k3 * 0.0390 + b.yz * 0.35 + float2(0.0, t * 0.009));
    float f = saturate(1.5 - footKm * 0.08);
    b = float3(b.x, b.y * 0.8 + b.z * 0.6, b.z * 0.8 - b.y * 0.6);
    c = float3(c.x, c.y * 0.28 + c.z * 0.96, c.z * 0.28 - c.y * 0.96);
    float hgt = a.x * 0.50 + b.x * 0.32 + c.x * 0.18 * f;
    float2 sl = a.yz * 0.55 + b.yz * 0.60 + c.yz * 0.40 * f;
    float lit = saturate(0.5 - dot(sl, normalize(sunDir.xz)) * 0.55);
    return lerp(float3(0.20, 0.28, 0.37), float3(0.66, 0.69, 0.70), saturate(lit * 0.62 + (hgt - 0.5) * 0.75 + 0.14));
}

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
    stepT *= lerp(0.5, 1.0, saturate(footKm * 4.0));              // close by the full sharpness of the map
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
    float2 drawn = DrawnShoreKm(km, shore, footKm);
    float coastKm = drawn.x, lakeKm = drawn.y;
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
            // craggy rock where it is steep, more so the higher it is
        float crag = smoothstep(0.07, 0.34, slope * (0.75 + max(h, 0.0) * 0.00030)) * (1.0 - 0.35 * snow) * (1.0 - 0.75 * forest) * (1.0 - sand) * near01;
        UNITY_BRANCH if (crag > 0.01)
        {
            float2 fall = rise / max(slope, 0.001);
            float3 cr = Crags(km, fall, footKm, full ? 4 : 2);
            bump += cr.yz * (0.85 * crag);
            alb *= 1.0 + cr.x * 0.55 * crag * (1.0 - 0.6 * snow);
            // ledges: flat steps and short walls that follow the height
            float led = frac((h + cr.x * 130.0) / 170.0 + 1.3 * VNoise(km * 0.23));
            float wall = smoothstep(0.52, 0.64, led) * (1.0 - smoothstep(0.86, 1.0, led));
            float ledK = crag * saturate(0.17 / (max(slope, 0.05) * footKm * 5.0) - 0.4);
            relief *= 1.0 + (wall * 0.95 - 0.36) * ledK * 0.75;
        }
        float bedK = bare * (1.0 - snow) * saturate(1.5 - footKm * 7.0) * smoothstep(0.12, 0.45, slope);
            UNITY_BRANCH if (bedK > 0.01)
            {
                float beds = (h + g.x * 160.0) * 0.011 + 1.5 * VNoise(km * 0.11);
                float bed = VNoise(float2(beds, 3.5)) * 0.6 + VNoise(float2(beds * 3.1, 9.5)) * 0.4;
                alb *= lerp(1.0, 0.70 + 0.62 * bed, bedK);
            }
            // dead land (ash and the dark land): no green in the colour, and dark
            float hi = max(alb.r, max(alb.g, alb.b)), lo = min(alb.r, min(alb.g, alb.b));
        float ashen = (1.0 - smoothstep(0.30, 0.48, (hi - lo) / max(hi, 0.01))) * (1.0 - smoothstep(0.12, 0.22, hi));
        float dead = max(smoothstep(0.0, 0.10, (alb.r - alb.g) / max(alb.r, 0.01)), ashen) * (1.0 - snow);
            float burnt = dead * (1.0 - smoothstep(0.05, 0.12, Grey(alb))) * (1.0 - sand) * (1.0 - smoothstep(0.10, 0.35, slope)) * near01;
            UNITY_BRANCH if (burnt > 0.02)
            {
                float4 dg = DeadGround(km, footKm);
                alb = lerp(alb, float3(0.105, 0.098, 0.092), dg.w * 0.40 * burnt);
                alb *= 1.0 - 0.52 * dg.x * burnt;
                bump += dg.yz * (0.30 * burnt);
            }
            // dunes with ripples on their backs, along the same wind as the big dunes of the relief (Ground.Dunes in WorldGen)
            UNITY_BRANCH if (sand > 0.02)
            {
                float big = saturate(1.5 - footKm * 5.0), mid = saturate(1.5 - footKm * 26.0), fine = saturate(1.5 - footKm * 120.0);
                float3 d1 = Dunes(km, 0.55, float2(0.91, -0.41), 1.7);
                float3 d2 = float3(0.4, 0.0, 0.0), d3 = float3(0.4, 0.0, 0.0);
                UNITY_BRANCH if (mid > 0.0) d2 = Dunes(km, 3.1, float2(0.97, -0.24), 1.3);
                UNITY_BRANCH if (fine > 0.0 && full) d3 = Dunes(km, 15.0, float2(0.83, -0.56), 0.8);
                big *= 0.30 + 0.70 * smoothstep(0.34, 0.66, VNoise(km * 0.085 + 40.0) * 0.65 + VNoise(km * 0.27 + 9.0) * 0.35);     // calm sand between the fields
                bump += (d1.yz * (0.34 * big) + d2.yz * (0.15 * mid) + d3.yz * (0.07 * fine)) * (sand * near01);
                alb *= 1.0 + ((d1.x - 0.4) * 0.16 * big + (d2.x - 0.4) * 0.08 * mid) * sand * near01;
            }
            // open ground: tufts and tussocks a few pixels wide, sunny and shady patches, and a scatter of bushes
        float open = (1.0 - bare) * (1.0 - snow) * (1.0 - sand) * (1.0 - forest) * (1.0 - dead) * near01;
        float bush = 0.0;
        UNITY_BRANCH if (open > 0.02)
        {
            float3 patchy = VNoiseD(km * 0.55 + 21.0);
            float3 clump = VNoiseD(km * 2.7 + patchy.yz * 0.4);
            float lvG = log2(0.30 / footKm), l0 = floor(lvG), tG = lvG - l0;
            float tuft = lerp(VNoise(km * exp2(l0) * float2(1.0, 0.7) + 3.0), VNoise(km * exp2(l0 + 1.0) * float2(1.0, 0.7) + 3.0), tG);
            alb *= 1.0 + open * ((tuft - 0.5) * 0.42 + (clump.x - 0.5) * 0.26 + (patchy.x - 0.5) * 0.22);
            // dry straw on the rises, fresher green in the hollows
            alb = lerp(alb, alb * float3(1.16, 1.03, 0.74), open * smoothstep(0.55, 0.85, clump.x) * 0.55);
            bump += (clump.yz * 0.10 + patchy.yz * 0.05) * open;
            bush = open * smoothstep(0.50, 0.80, patchy.x * 0.6 + clump.x * 0.4) * 0.30;
        }
        float wood = max(saturate(forest * 1.5) * near01, bush);
        UNITY_BRANCH if (wood > 0.02)
        {
            // full forest closes its canopy, a little forest is scattered trees
            float snowland = smoothstep(0.15, 0.40, SAMPLE_TEXTURE2D_LOD(_WorldSplat, sampler_WorldSplat, uv, 5.0).b);
            dead *= 1.0 - snowland;
            float stand = VNoise(km * 0.9 + 60.0);             // older and younger stands
            float needle = saturate(1.0 - smoothstep(4.0, 8.5, tMean) + snow * 2.0 + smoothstep(900.0, 1500.0, h) + (stand - 0.62) * 0.8);
            float thick = saturate(forest * (1.25 + 0.5 * stand)) * lerp(0.98, 0.72, dead);
            float4 tr = Forest(km, footKm, max(thick * near01, bush), needle, dead, V, i.sunDir.xz);
            // the forest floor is dark, open ground between bushes is not
            float3 ground = alb * lerp(1.0, lerp(0.52, 0.80, dead), thick) * (1.0 - 0.55 * tr.z);
            float3 leaf = alb * lerp(0.62, 1.08, saturate(forest * 2.0));
            // in the snow: white ground, dark spruces with snow on their tops
            float white = max(saturate(snow * 1.6), snowland);
            ground = lerp(ground, float3(0.66, 0.73, 0.82) * (1.0 - 0.50 * tr.z), white * 0.85);
            leaf = lerp(leaf, lerp(float3(0.040, 0.062, 0.055), float3(0.62, 0.68, 0.74), smoothstep(0.45, 1.0, tr.w) * 0.22), white * 0.9);
            leaf = lerp(leaf, float3(0.150, 0.138, 0.125), dead * 0.75);          // bleached wood
            float3 woods = lerp(ground, leaf * (tr.x / max(tr.y, 0.01)), tr.y);
            alb = lerp(alb, woods, near01 * smoothstep(0.02, 0.12, wood));      // no hard rim where the woods begin
            bump *= 1.0 - 0.6 * tr.y * near01;
            snow *= 1.0 - tr.y * near01;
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
        float foul = FoulWater(km);
        body = lerp(body, Grey(body) * float3(0.46, 0.66, 0.74) + float3(0.004, 0.012, 0.016), foul * 0.78) * (1.0 - 0.30 * foul);
        // shapes of the sea floor glimmer through
        float2 floorRise = float2(hr - hl, hu - hd) / (2000.0 * kmStep);
        float floorL = clamp(dot(floorRise, i.sunDir.xz) * -9.0, -1.0, 1.0);
        body *= 1.0 + 0.16 * floorL * (isLake ? 0.0 : 1.0) * saturate(offKm * 0.2);
        body *= 0.95 + 0.10 * VNoise(km * 0.006 + 7.0);
        // the bottom itself in the last metres
        body = lerp(lerp(float3(0.42, 0.45, 0.31), float3(0.07, 0.075, 0.065), foul), body, saturate(depth / 4.0 + 0.45));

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
            foam *= saturate(1.15 - footKm * 1.1) * (isLake ? 0.15 : 1.0) * (1.0 - 0.55 * foul);
            wcol = lerp(wcol, float3(0.80, 0.86, 0.86) * (i.sunCol * (0.62 * i.shadow) + 0.32), saturate(foam));
        }
        // lake ice in hard winters
        float ice = lakeMask * saturate((-2.0 - tNow) / 4.0);
        wcol = lerp(wcol, float3(0.64, 0.75, 0.85) * light, ice);
        col = lerp(col, wcol, waterMask);
    }

    col = AddHaze(col, i.posWS, V, viewDist, i.sunDir);
    col = Shoulder(col);
    UNITY_BRANCH if (edge < 240.0)
    {
        float mist = MistCover(km, edge);
        UNITY_BRANCH if (mist > 0.0) col = lerp(col, MistLight(km, footKm, i.sunDir), mist);
    }

    UNITY_BRANCH if (_ParchmentBlend > 0.001) col = PaperMap(col, km, uv, gx, gy, edge);
    return col;
}

// ==================================================================== rivers

struct RiverIn { float2 centre, side; float s, halfKm, q, endKm; };   // side = unit vector across, s = -1 / +1, endKm = way along the river to its nearer end
struct RiverPoint { float3 posWS; float vis; float2 mouth; };         // mouth.x = 0 inland .. 1 where the river meets the sea or a lake, y = fade at its very end

// How far out in the sea or in a lake (km, negative on land)
float WetKm(float2 water) { return max(-water.x, water.y); }

RiverPoint RiverVertex(RiverIn v)
{
    RiverPoint o;
    float3 c = float3(v.centre.x, 0, v.centre.y);
    c.y = DisplayY(ShapeM(WorldUV(v.centre), 0));
    float dist = max(0.01, length(_WorldSpaceCameraPos - c));
    float pix = dist * _PixelAngle;                   // km per screen pixel here
    // rivers appear by size as you zoom in: a 1 km pixel shows rivers above ~60 m3/s
    float qMin = pix * 70.0;
    o.vis = saturate((v.q - qMin) / max(qMin, 1.0)) * saturate(1.0 - _ParchmentBlend * 2.2);
    float minHalf = pix * lerp(0.5, 2.3, saturate(log10(max(v.q, 1.0)) / 3.8));
    float hw = max(v.halfKm * 2.0, minHalf) * 1.25;   // drawn twice as wide as real; the outer part is the soft bank
    // the mouth: the last kilometres open like a funnel, and the ribbon has faded away before it ends
    float wet = WetKm(SAMPLE_TEXTURE2D_LOD(_WorldWater, sampler_WorldWater, WorldUV(v.centre), 0.0).rg * 25.5 - 12.8);
    float atWater = smoothstep(-6.0, -1.5, wet);
    float reach = 4.0 + hw * 2.0;
    o.mouth.x = atWater * (1.0 - smoothstep(0.0, reach, v.endKm));
    o.mouth.y = lerp(1.0, smoothstep(0.0, clamp(hw * 0.5, 0.3, 1.5), v.endKm), atWater);
    hw *= 1.0 + 1.6 * o.mouth.x * o.mouth.x;
    float3 p = c + float3(v.side.x, 0, v.side.y) * (v.s * hw);
    p.y = DisplayY(ShapeM(WorldUV(p.xz), 0));
    p.y = max(p.y, c.y) + dist * 0.0015 + 0.002;      // float just above the carved channel
    o.posWS = p;
    return o;
}

// side -1..1, returns colour and alpha
float4 RiverColor(float3 posWS, float side, float vis, float2 mouth, float3 sunDir, float3 sunCol, float shadow)
{
    float3 toCam = _WorldSpaceCameraPos - posWS;
    float viewDist = length(toCam);
    float3 V = toCam / viewDist;
    float s = abs(side);
    // over open water the river melts into it: the colour of the shallows, no banks, soft sides, then nothing
    float2 ruv = WorldUV(posWS.xz), ddU = float2(_WorldHeightTexel.x, 0.0), ddV = float2(0.0, _WorldHeightTexel.y);
    float footKm = viewDist * _PixelAngle / max(V.y, 0.25);
    float wet = WetKm(DrawnShoreKm(posWS.xz, ShoreKm(ruv, ddU, ddV, footKm), footKm));
    float melt = max(mouth.x, smoothstep(-0.6, 0.3, wet));
    float water = 1.0 - smoothstep(lerp(0.50, 0.15, melt), lerp(0.80, 0.95, melt), s);
    float bank = (1.0 - smoothstep(0.70, 1.0, s)) * (1.0 - melt);
    float tMean = SAMPLE_TEXTURE2D_LOD(_WorldClimT, sampler_WorldClimT, WorldUV(posWS.xz), 0.0).r;
    float cold = saturate((8.0 - tMean) / 9.0);
    // deeper in the middle; the bank is damp dark ground
    float3 body = lerp(WaterColor(45.0, cold), WaterColor(90.0, cold), 1.0 - s);
    // the water takes on some of the land it runs through
    float3 ground = SAMPLE_TEXTURE2D_LOD(_WorldAlbedo, sampler_WorldAlbedo, WorldUV(posWS.xz), 2.0).rgb;
    body = lerp(body, ground * float3(0.40, 0.50, 0.56), 0.22);
    float3 shallows = WaterColor(2.0 + 4.0 * max(wet, 0.0), cold);
    float foul = FoulWater(posWS.xz);
    shallows = lerp(shallows, Grey(shallows) * float3(0.46, 0.66, 0.74) + float3(0.004, 0.012, 0.016), foul * 0.78) * (1.0 - 0.30 * foul);
    body = lerp(body, shallows, melt);
    // in the snow a river is pale ice with a dark seam of open water, between snowy banks
    float frost = smoothstep(0.25, 0.6, SAMPLE_TEXTURE2D_LOD(_WorldSplat, sampler_WorldSplat, WorldUV(posWS.xz), 3.0).b);
    float3 ice = lerp(float3(0.30, 0.43, 0.52), float3(0.50, 0.62, 0.70), saturate(s * 1.5 + (VNoise(posWS.xz * 0.7) - 0.5) * 0.7));
    body = lerp(body, ice, frost * 0.9 * (1.0 - melt));
    float3 bankCol = lerp(float3(0.045, 0.050, 0.030), float3(0.60, 0.68, 0.78), frost);
    float3 light = sunCol * (0.70 * shadow) + 0.30;
    float fres = 0.02 + 0.98 * pow(1.0 - saturate(V.y), 5.0);
    float glint = pow(saturate(normalize(sunDir + V).y), 60.0) * 0.05 * shadow;
    float3 col = lerp(body * light, float3(0.36, 0.52, 0.72), fres * 0.6) + sunCol * glint;
    col = lerp(lerp(bankCol * light, col, melt), col, water);
    col = Shoulder(AddHaze(col, posWS, V, viewDist, sunDir));
    float inside = 1.0 - MistCover(posWS.xz, EdgeKm(posWS.xz));
    float open = 1.0 - smoothstep(-max(0.10, footKm), 0.02, wet);          // gone where the drawn water begins: never a line over the sea or its foam
    return float4(col, lerp(bank * 0.45, 0.94, water) * vis * inside * mouth.y * open);
}

#endif
