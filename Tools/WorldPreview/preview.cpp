// Off-line preview of the world map: what the game camera sees, without Unity.
//   build:  Tools/WorldPreview/build.sh [output file]
//   use:    preview <generator out folder> <x km> <z km from the south> <distance km> <yaw> out.png [w h] [options]
//           preview <generator out folder> -batch views.txt [options]     one view per line, the same words as above
//            distance 0 = the opening view, the whole map fitted to the picture
//   options: -base dir   folder for files the first one does not have (heights when only the colour stage was run)
//            -show shadow|albedo|splat|lit   one ingredient of the picture, to find the cause of a flaw
//            -detail 0..2   MapView.Detail, the quality switch
//            -parchment 0..1   -day 0..365   -time s   -pitch degrees
// The surface and river maths are not copied here: WorldSurface.hlsl of the game is compiled as C++ through hlsl.h.
// Only the camera (MapCamera.cs), the sun (WorldBootstrap.cs), shadows and the rasteriser are written again below.
#include "hlsl.h"
#include <algorithm>
#include <chrono>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <fstream>
#include <sstream>
#include <string>
#include <vector>
#include <omp.h>
#include <png.h>
#include <sys/stat.h>

#define WORLDMAP_PREVIEW
namespace hl
{
static float3 _WorldSpaceCameraPos;
static float4 _Time;
#include "../../Assets/WorldMap/Resources/Shaders/WorldSurface.hlsl"
}
using namespace hl;
typedef std::vector<uint8_t> Bytes;

// ==================================================================== small helpers
static double Now() { return std::chrono::duration<double>(std::chrono::steady_clock::now().time_since_epoch()).count(); }
static bool Exists(const std::string &p) { struct stat s; return stat(p.c_str(), &s) == 0; }
[[noreturn]] static void Fail(const std::string &m) { fprintf(stderr, "preview: %s\n", m.c_str()); exit(1); }
static float mix(float a, float b, float t) { return a + (b - a) * t; }
static float unlerp(float a, float b, float v) { return saturate((v - a) / (b - a)); }

static std::string dirA, dirB;
static std::string Find(const std::string &rel, bool need = true)
{
    if (Exists(dirA + "/" + rel)) return dirA + "/" + rel;
    if (Exists(dirB + "/" + rel)) { fprintf(stderr, "  %s: from %s\n", rel.c_str(), dirB.c_str()); return dirB + "/" + rel; }
    if (need) Fail("missing " + rel + " in " + dirA + " (and " + dirB + ")");
    return "";
}
static Bytes ReadAll(const std::string &p)
{
    FILE *f = fopen(p.c_str(), "rb"); if (!f) Fail("cannot open " + p);
    fseek(f, 0, SEEK_END); Bytes b(ftell(f)); rewind(f);
    if (fread(b.data(), 1, b.size(), f) != b.size()) Fail("cannot read " + p);
    fclose(f); return b;
}
static Bytes ReadPng(const std::string &p, int &w, int &h, int channels)
{
    png_image im{}; im.version = PNG_IMAGE_VERSION;
    if (!png_image_begin_read_from_file(&im, p.c_str())) Fail(p + ": " + im.message);
    // ask for the file's own layout, so libpng does not touch alpha or gamma
    im.format = channels == 4 ? PNG_FORMAT_RGBA : channels == 3 ? PNG_FORMAT_RGB : PNG_FORMAT_GRAY;
    w = im.width; h = im.height; Bytes b(PNG_IMAGE_SIZE(im));
    if (!png_image_finish_read(&im, nullptr, b.data(), 0, nullptr)) Fail(p + ": " + im.message);
    return b;
}
static Bytes ReadRgb(const std::string &name)    // <out>/albedo.rgb, or the jpg through python
{
    if (Exists(dirA + "/" + name + ".rgb")) return ReadAll(dirA + "/" + name + ".rgb");
    if (!Exists(dirA + "/Textures/" + name + ".jpg") && Exists(dirB + "/" + name + ".rgb")) return ReadAll(Find(name + ".rgb"));
    std::string jpg = Find("Textures/" + name + ".jpg");
    std::string cmd = "python3 -c \"import sys;from PIL import Image;Image.MAX_IMAGE_PIXELS=None;sys.stdout.buffer.write(Image.open(sys.argv[1]).convert('RGB').tobytes())\" '" + jpg + "'";
    FILE *f = popen(cmd.c_str(), "r"); if (!f) Fail("python3 is needed to read " + jpg);
    Bytes b(8192 * 4096 * 3); size_t n = fread(b.data(), 1, b.size(), f); pclose(f);
    if (n != b.size()) Fail(jpg + " is not 8192 x 4096");
    return b;
}

// ==================================================================== textures with box mips, rows south first
static float toLinear[256];
template <class T, int C> struct Px { T v[C]; };
template <class T, int C> static void Mips(Tex &t, std::vector<Px<T, C>> *store, bool srgb)
{
    for (int l = 1; (t.w >> l) >= 1 && (t.h >> l) >= 1 && l < 14; l++)
    {
        int w = t.w >> l, h = t.h >> l, pw = t.w >> (l - 1);
        store[l].resize((size_t)w * h);
        const Px<T, C> *a = store[l - 1].data(); Px<T, C> *o = store[l].data();
        #pragma omp parallel for schedule(static)
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int c = 0; c < C; c++)
        {
            const Px<T, C> *p = a + (size_t)y * 2 * pw + x * 2;
            if (srgb)
            {
                float s = (toLinear[(int)p[0].v[c]] + toLinear[(int)p[1].v[c]] + toLinear[(int)p[pw].v[c]] + toLinear[(int)p[pw + 1].v[c]]) * 0.25f;
                o[(size_t)y * w + x].v[c] = (T)(std::pow(s, 1 / 2.2f) * 255 + 0.5f);
            }
            else o[(size_t)y * w + x].v[c] = (T)((p[0].v[c] + p[1].v[c] + p[pw].v[c] + p[pw + 1].v[c] + (sizeof(T) < 4 ? 2 : 0)) / 4);
        }
        t.mip[l] = o; t.n = l + 1;
    }
}
template <class T, int C> static void Make(Tex &t, std::vector<Px<T, C>> *store, const T *src, int w, int h, int stride, bool flip, bool srgb, bool mips)
{
    t.w = w; t.h = h; t.n = 1; store[0].resize((size_t)w * h);
    #pragma omp parallel for schedule(static)
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int c = 0; c < C; c++)
        store[0][(size_t)y * w + x].v[c] = src[((size_t)(flip ? h - 1 - y : y) * w + x) * stride + c];
    t.mip[0] = store[0].data();
    if (mips) Mips<T, C>(t, store, srgb);
}
static std::vector<Px<uint16_t, 1>> sHeight[16];
static std::vector<Px<uint8_t, 3>> sAlb[16], sPaper[16];
static std::vector<Px<uint8_t, 4>> sSplat[16];
static std::vector<Px<uint8_t, 1>> sLake[16];
static std::vector<Px<uint8_t, 2>> sWater[16];
static std::vector<Px<float, 1>> sCT[16], sCA[16];

static float4 LoadU16(const Tex &t, int l, int x, int y) { return float4(((const uint16_t *)t.mip[l])[(size_t)y * std::max(1, t.w >> l) + x] / 65535.0f, 0, 0, 1); }
static float4 LoadF(const Tex &t, int l, int x, int y) { return float4(((const float *)t.mip[l])[(size_t)y * std::max(1, t.w >> l) + x], 0, 0, 1); }
static float4 LoadR8(const Tex &t, int l, int x, int y) { return float4(((const uint8_t *)t.mip[l])[(size_t)y * std::max(1, t.w >> l) + x] / 255.0f, 0, 0, 1); }
static float4 LoadRG8(const Tex &t, int l, int x, int y) { const uint8_t *p = (const uint8_t *)t.mip[l] + ((size_t)y * std::max(1, t.w >> l) + x) * 2; return float4(p[0] / 255.0f, p[1] / 255.0f, 0, 1); }
static float4 LoadSrgb(const Tex &t, int l, int x, int y) { const uint8_t *p = (const uint8_t *)t.mip[l] + ((size_t)y * std::max(1, t.w >> l) + x) * 3; return float4(toLinear[p[0]], toLinear[p[1]], toLinear[p[2]], 1); }
static float4 LoadRGBA8(const Tex &t, int l, int x, int y) { const uint8_t *p = (const uint8_t *)t.mip[l] + ((size_t)y * std::max(1, t.w >> l) + x) * 4; return float4(p[0], p[1], p[2], p[3]) * float4(1 / 255.0f); }

struct RiverLine { std::vector<float2> p; std::vector<float> q; };
static std::vector<RiverLine> rivers;
static int W = 8192, H = 4096;
static float maxDisplay;

static bool optNoRivers = false;
static void LoadRivers()
{
    std::string p = Find("StreamingAssets/World/rivers.json", false); if (p.empty()) return;
    Bytes b = ReadAll(p); b.push_back(0);
    const char *s = strchr((char *)b.data(), '[');
    while (s && (s = strstr(s, "\"p\"")))
    {
        RiverLine r; std::vector<float> v; char *e;
        for (int part = 0; part < 2; part++)
        {
            s = strchr(s, '[') + 1; v.clear();
            while (*s && *s != ']') { v.push_back(strtof(s, &e)); s = e; while (*s == ',' || *s == ' ') s++; }
            if (part == 0) { for (size_t i = 0; i + 1 < v.size(); i += 2) r.p.push_back(float2(v[i], v[i + 1])); s = strstr(s, "\"q\""); if (!s) break; }
            else r.q = v;
        }
        if (r.p.size() >= 2) rivers.push_back(r);
        if (!s) break;
    }
}

static void LoadWorld(bool needPaper)
{
    double t0 = Now();
    for (int i = 0; i < 256; i++) { float c = i / 255.0f; toLinear[i] = c <= 0.04045f ? c / 12.92f : std::pow((c + 0.055f) / 1.055f, 2.4f); }
    std::string sa = "StreamingAssets/World/";
    {
        std::vector<uint16_t> h((size_t)W * H);
        for (int b = 0; b < 4; b++) { Bytes d = ReadAll(Find(sa + "height_" + std::to_string(b) + ".r16")); memcpy(&h[(size_t)b * W * H / 4], d.data(), std::min(d.size(), (size_t)W * H / 2)); }
        uint16_t mx = 0; for (auto v : h) mx = std::max(mx, v);
        float lo = -6000, hi = 7000;
        std::string js = Find(sa + "world.json", false);
        if (!js.empty()) { Bytes d = ReadAll(js); d.push_back(0); const char *k; if ((k = strstr((char *)d.data(), "\"minMetres\":"))) lo = atof(k + 12); if ((k = strstr((char *)d.data(), "\"maxMetres\":"))) hi = atof(k + 12); }
        _WorldHeightRange = float4(lo, hi, 0, 0);
        maxDisplay = (lo + mx / 65535.0f * (hi - lo)) * 0.001f * 4.0f + 0.05f;
        Make<uint16_t, 1>(_WorldHeight, sHeight, h.data(), W, H, 1, false, false, true); _WorldHeight.load = LoadU16;
    }
    int w, h;
    { Bytes b = ReadRgb("albedo"); Make<uint8_t, 3>(_WorldAlbedo, sAlb, b.data(), W, H, 3, true, true, true); _WorldAlbedo.load = LoadSrgb; }
    if (!needPaper) _WorldParchment = _WorldAlbedo; else { Bytes b = ReadRgb("parchment"); Make<uint8_t, 3>(_WorldParchment, sPaper, b.data(), W, H, 3, true, true, true); _WorldParchment.load = LoadSrgb; }
    { Bytes b = ReadPng(Find("Textures/splat.png"), w, h, 4); Make<uint8_t, 4>(_WorldSplat, sSplat, b.data(), w, h, 4, true, false, true); _WorldSplat.load = LoadRGBA8; }
    { Bytes b = ReadPng(Find("Textures/lakedepth.png"), w, h, 1); Make<uint8_t, 1>(_WorldLake, sLake, b.data(), w, h, 1, true, false, true); _WorldLake.load = LoadR8; }
    { Bytes b = ReadPng(Find("Textures/water.png"), w, h, 3); Make<uint8_t, 2>(_WorldWater, sWater, b.data(), w, h, 3, true, false, true); _WorldWater.load = LoadRG8; }
    { Bytes b = ReadAll(Find(sa + "climate_tsea.f32")); Make<float, 1>(_WorldClimT, sCT, (float *)b.data(), 1024, 512, 1, false, false, false); _WorldClimT.load = LoadF; }
    { Bytes b = ReadAll(Find(sa + "climate_tamp.f32")); Make<float, 1>(_WorldClimA, sCA, (float *)b.data(), 1024, 512, 1, false, false, false); _WorldClimA.load = LoadF; }
    if (!optNoRivers) LoadRivers();
    _WorldSize = float4(W, H, 1.0f / W, 1.0f / H);
    _WorldHeightTexel = float4(1.0f / W, 1.0f / H, W, H);
    fprintf(stderr, "world loaded in %.1f s, %zu rivers\n", Now() - t0, rivers.size());
}

// ==================================================================== the game's camera: keep in step with MapCamera.cs
struct View { float x, z, dist, yaw; std::string file; int w = 1600, h = 900; };
static std::string optShow;
static float optDetail = 2, optParchment = -1, optPitch = -1, optDay = 196, optTime = 3;
static const float ParchmentStart = 2400, ParchmentEnd = 3300;

static float PitchFor(float d)
{
    float t = unlerp(std::log(12.0f), std::log(2400.0f), std::log(std::max(1.0f, d)));
    t = t * t * (3 - 2 * t);
    return mix(34.0f, 89.5f, t);
}
static float ParchmentFor(float d) { float t = unlerp(ParchmentStart, ParchmentEnd, d); return t * t * (3 - 2 * t); }
static float FitDistance(float aspect) { return std::max(4696.0f, 8792.0f / aspect) / (2 * std::tan(0.34906585f)); }
static float3 Background() { return lerp(MistColor(), SRGB(float3(0.11f, 0.095f, 0.08f)), float3(_ParchmentBlend)); }

// ==================================================================== ray casting
static float pixelAngle;
// the terrain mesh gets coarser with distance (TerrainRenderer: patches of 64 quads, split nearer than 2.4 x their size)
static float MeshLod(float dist) { return clamp(std::log2(std::max(dist, 1.0f) / 2.4f / 64.0f / 1.4f), 0, 9); }
static float Ground(float x, float z, float lod) { return DisplayY(ShapeM(float2(x / W, z / H), lod) * saturate(1.0f + EdgeKm(float2(x, z)) / 80.0f)); }

static float Trace(float3 o, float3 d, float maxT)
{
    if (d.y >= -1e-5f) { if (o.y > maxDisplay) return -1; }
    float top = maxDisplay * (1 - _ParchmentBlend);
    float t = o.y > top ? (o.y - top) / -d.y : 0, prev = t;
    float sea = d.y < 0 ? o.y / -d.y : maxT;
    for (int i = 0; i < 3000 && t <= sea && t < maxT; i++)
    {
        float gap = o.y + d.y * t - Ground(o.x + d.x * t, o.z + d.z * t, MeshLod(t));
        if (gap <= 0)
        {
            float a = prev, b = t;
            for (int k = 0; k < 9; k++) { float m = (a + b) * 0.5f; if (o.y + d.y * m > Ground(o.x + d.x * m, o.z + d.z * m, MeshLod(m))) a = m; else b = m; }
            return b;
        }
        if (t >= sea * 0.999999f) break;
        prev = t; t = std::min(t + std::max(t * pixelAngle * 0.8f, gap * 0.35f), sea);   // never past sea level: low plains lie just above it
    }
    return d.y < 0 && sea < maxT ? sea : -1;
}

static long sumTex, sumHash, sumPix;
#pragma omp threadprivate(sumTex, sumHash, sumPix)

static float SunShadow(float3 p, float3 l, float viewDist)
{
    if (_ParchmentBlend > 0.99f) return 1;
    float top = maxDisplay * (1 - _ParchmentBlend), lod = MeshLod(viewDist), foot = viewDist * pixelAngle;
    float lit = 1, t = std::max(foot * 1.2f, 0.25f);
    for (int i = 0; i < 200; i++)
    {
        float y = p.y + l.y * t; if (y > top) break;
        float gap = y - Ground(p.x + l.x * t, p.z + l.z * t, lod);
        lit = std::min(lit, saturate(0.5f + gap / (foot * 1.2f + 0.02f * t)));
        if (lit <= 0) break;
        t += std::max(std::max(foot, 0.2f), std::max(t * 0.05f, gap * 0.4f));
    }
    return mix(1, lit, 0.85f);   // Light.shadowStrength
}

static void WritePng(const std::string &file, const std::vector<float3> &img, int w, int h)
{
    Bytes b((size_t)w * h * 3);
    for (size_t i = 0; i < img.size(); i++) for (int c = 0; c < 3; c++)
    {
        float v = saturate((&img[i].x)[c]); v = v <= 0.0031308f ? v * 12.92f : 1.055f * std::pow(v, 1 / 2.4f) - 0.055f;
        b[i * 3 + c] = (uint8_t)(v * 255 + 0.5f);
    }
    png_image im{}; im.version = PNG_IMAGE_VERSION; im.width = w; im.height = h; im.format = PNG_FORMAT_RGB; im.flags = PNG_IMAGE_FLAG_FAST;
    if (!png_image_write_to_file(&im, file.c_str(), 0, b.data(), 0, nullptr)) Fail(file + ": " + im.message);
}

static void Render(const View &v)
{
    double t0 = Now();
    const float rad = 3.14159265f / 180;
    int w = v.w, h = v.h;
    // globals as MapCamera.Apply sets them
    _DayOfYear = optDay; _HeightScale = 4; _PatchQuads = 64; _MapDetail = optDetail; _CamDistance = v.dist;
    _ParchmentBlend = optParchment >= 0 ? optParchment : ParchmentFor(v.dist);
    _HazeDensity = 0.27f;
    _Time = float4(optTime / 20, optTime, optTime * 2, optTime * 3);
    float tanH = std::tan(20 * rad);
    _PixelAngle = pixelAngle = 2 * tanH / h;
    float pitch = (optPitch >= 0 ? optPitch : PitchFor(v.dist)) * rad, yaw = v.yaw * rad;
    float3 fwd(std::sin(yaw) * std::cos(pitch), -std::sin(pitch), std::cos(yaw) * std::cos(pitch));
    float3 right(std::cos(yaw), 0, -std::sin(yaw));
    float3 up(std::sin(yaw) * std::sin(pitch), std::cos(pitch), std::cos(yaw) * std::sin(pitch));
    float3 cam = float3(v.x, Ground(v.x, v.z, 0), v.z) - fwd * float3(v.dist);
    cam.y = std::max(cam.y, Ground(cam.x, cam.z, 0) + 0.25f + v.dist * 0.03f);
    _WorldSpaceCameraPos = cam;
    float far = v.dist * 5 + 4000;
    // sun as WorldBootstrap makes it
    float sp = 38 * rad, sy = 150 * rad;
    float3 sunDir(-std::sin(sy) * std::cos(sp), std::sin(sp), -std::cos(sy) * std::cos(sp));
    auto lin = [](float c) { return std::pow((c + 0.055f) / 1.055f, 2.4f); };
    float3 sunCol = float3(1, lin(0.95f), lin(0.86f)) * float3(1.4f);

    auto RayDir = [&](float px, float py)   // py counts down from the top
    {
        float a = (px / w * 2 - 1) * tanH * w / h, b = (1 - py / h * 2) * tanH;
        return fwd + right * float3(a) + up * float3(b);     // not normalised: t is the depth along the view axis
    };
    auto Shade = [&](float px, float py, float t)
    {
        if (t < 0) return Background();
        float3 d = RayDir(px, py), p = cam + d * float3(t);
        if (p.x < -W / 2 || p.z < -H || p.x > W * 1.5f || p.z > H * 2) return Background();   // where TerrainRenderer stops
        float dist = length(p - cam), lod = MeshLod(dist), e = std::exp2(lod);
        // the plane of the mesh triangle here gives the pixel derivatives
        float3 n(-(Ground(p.x + e, p.z, lod) - Ground(p.x - e, p.z, lod)), 2 * e, -(Ground(p.x, p.z + e, lod) - Ground(p.x, p.z - e, lod)));
        SurfaceIn s;
        s.posWS = p; s.uv = float2(p.x / W, p.z / H);
        auto Step = [&](float3 d2)
        {
            float k = dot(n, d2), q = dot(n, d) * t / (std::fabs(k) < 1e-6f ? -1e-6f : k), lim = dist * pixelAngle * 25;
            float2 r = float2(cam.x + d2.x * q - p.x, cam.z + d2.z * q - p.z); float l = length(r);
            return l > lim ? r * float2(lim / l) : r;
        };
        s.dx = Step(RayDir(px + 1, py)); s.dy = Step(RayDir(px, py - 1));
        s.sunDir = sunDir; s.sunCol = sunCol; s.shadow = SunShadow(p, sunDir, dist); s.detail = 1;
        if (optShow == "shadow") return float3(s.shadow);
        if (optShow == "albedo") return float3(_WorldAlbedo.Grad(s.uv, s.dx * _WorldSize.zw, s.dy * _WorldSize.zw).rgb);
        if (optShow == "splat") return float3(_WorldSplat.Grad(s.uv, s.dx * _WorldSize.zw, s.dy * _WorldSize.zw).rgb);
        if (optShow == "lit") s.shadow = 1;      // everything but the cast shadows
        long t0 = nTex, h0 = nHash; float3 c = SurfaceColor(s);
        sumTex += nTex - t0; sumHash += nHash - h0; sumPix++; return c;
    };

    std::vector<float> depth((size_t)w * h); std::vector<float3> img((size_t)w * h);
    #pragma omp parallel for schedule(dynamic, 8)
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) depth[(size_t)y * w + x] = Trace(cam, RayDir(x + 0.5f, y + 0.5f), far);
    double t1 = Now();
    #pragma omp parallel for schedule(dynamic, 8)
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
    {
        size_t i = (size_t)y * w + x; float t = depth[i];
        // like 4x multisampling: only pixels on an outline are shaded more than once
        bool edge = false;
        for (int k = 0; k < 4 && !edge; k++)
        {
            int nx = x + (k == 0) - (k == 1), ny = y + (k == 2) - (k == 3); if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
            float u = depth[(size_t)ny * w + nx]; edge = (u < 0) != (t < 0) || (t > 0 && std::fabs(u - t) > t * 0.012f);
        }
        if (!edge) { img[i] = Shade(x + 0.5f, y + 0.5f, t); continue; }
        static const float off[4][2] = { { 0.375f, 0.125f }, { 0.875f, 0.375f }, { 0.125f, 0.625f }, { 0.625f, 0.875f } };
        float3 sum(0);
        for (auto &o : off) sum += min(max(Shade(x + o[0], y + o[1], Trace(cam, RayDir(x + o[0], y + o[1]), far)), 0.0f), 1.0f);
        img[i] = sum * float3(0.25f);
    }
    double t2 = Now();
    long nt = 0, nh = 0, np = 0;
    #pragma omp parallel reduction(+ : nt, nh, np)
    { nt = sumTex; nh = sumHash; np = sumPix; sumTex = sumHash = sumPix = 0; }

    // rivers: the ribbons of RiverRenderer.cs, 4 samples per pixel, tested against the terrain depth
    if (_ParchmentBlend < 0.995f) for (auto &r : rivers)
    {
        struct Pt { float3 p; float sx, sy, z, vis; float2 mouth; }; std::vector<Pt> pts(r.p.size() * 2);
        size_t n = r.p.size(); float reach = v.dist * 6 + 50, total = 0, along = 0;
        for (size_t i = 1; i < n; i++) total += length(r.p[i] - r.p[i - 1]);
        for (size_t i = 0; i < n; i++)
        {
            if (i) along += length(r.p[i] - r.p[i - 1]);
            if (std::fabs(r.p[i].x - v.x) > reach || std::fabs(r.p[i].y - v.z) > reach) { pts[i * 2].z = pts[i * 2 + 1].z = -1; continue; }
            float2 a = r.p[i ? i - 1 : 0], b = r.p[std::min(n - 1, i + 1)], t = b - a; float l = length(t); if (l > 0) t = t / float2(l);
            float q = i < r.q.size() ? r.q[i] : 50;
            for (int s = 0; s < 2; s++)
            {
                RiverIn in; in.centre = r.p[i]; in.side = float2(-t.y, t.x); in.s = s ? 1 : -1; in.halfKm = 0.0021f * std::sqrt(std::max(q, 1.0f)); in.q = q; in.endKm = std::min(along, total - along);
                RiverPoint o = RiverVertex(in); Pt &k = pts[i * 2 + s]; k.p = o.posWS; k.vis = o.vis; k.mouth = o.mouth;
                float3 c = o.posWS - cam; k.z = dot(c, fwd);
                if (k.z > 0.01f) { k.sx = (dot(c, right) / k.z / (tanH * w / h) + 1) * 0.5f * w; k.sy = (1 - dot(c, up) / k.z / tanH) * 0.5f * h; }
            }
        }
        for (size_t i = 0; i + 1 < n; i++) for (int tri = 0; tri < 2; tri++)
        {
            size_t k = i * 2; const Pt &A = pts[k], &B = pts[tri ? k + 3 : k + 2], &C = pts[tri ? k + 1 : k + 3];
            float sA = -1, sB = tri ? 1 : -1, sC = 1;
            if (A.z < 0.01f || B.z < 0.01f || C.z < 0.01f || A.vis + B.vis + C.vis <= 0) continue;
            float area = (B.sx - A.sx) * (C.sy - A.sy) - (B.sy - A.sy) * (C.sx - A.sx); if (std::fabs(area) < 1e-9f) continue;
            int x0 = std::max(0, (int)std::floor(std::min({ A.sx, B.sx, C.sx }))), x1 = std::min(w - 1, (int)std::max({ A.sx, B.sx, C.sx }));
            int y0 = std::max(0, (int)std::floor(std::min({ A.sy, B.sy, C.sy }))), y1 = std::min(h - 1, (int)std::max({ A.sy, B.sy, C.sy }));
            if ((long)(x1 - x0) * (y1 - y0) > 4000000) continue;
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                static const float off[4][2] = { { 0.375f, 0.125f }, { 0.875f, 0.375f }, { 0.125f, 0.625f }, { 0.625f, 0.875f } };
                int hit = 0; float wa = 0, wb = 0, wc = 0;
                for (auto &o : off)
                {
                    float px = x + o[0], py = y + o[1];
                    float b = ((px - A.sx) * (C.sy - A.sy) - (py - A.sy) * (C.sx - A.sx)) / area, c = ((B.sx - A.sx) * (py - A.sy) - (B.sy - A.sy) * (px - A.sx)) / area, a = 1 - b - c;
                    if (a < 0 || b < 0 || c < 0) continue;
                    hit++; wa += a; wb += b; wc += c;
                }
                if (!hit) continue;
                float iz = wa / A.z + wb / B.z + wc / C.z; wa = wa / A.z / iz; wb = wb / B.z / iz; wc = wc / C.z / iz;
                float z = A.z * wa + B.z * wb + C.z * wc, t = depth[(size_t)y * w + x];
                if (t > 0 && z > t * 1.0008f) continue;
                float3 p = A.p * float3(wa) + B.p * float3(wb) + C.p * float3(wc);
                float dist = length(p - cam);
                float4 c = RiverColor(p, sA * wa + sB * wb + sC * wc, A.vis * wa + B.vis * wb + C.vis * wc, A.mouth * float2(wa) + B.mouth * float2(wb) + C.mouth * float2(wc), sunDir, sunCol, SunShadow(p, sunDir, dist));
                if (c.a < 0.004f) continue;
                float3 &o = img[(size_t)y * w + x]; o = lerp(o, c.rgb, float3(c.a * hit * 0.25f));
            }
        }
    }
    WritePng(v.file, img, w, h);
    fprintf(stderr, "%s  pitch %.0f parchment %.2f  trace %.1f shade %.1f rivers %.1f s  per pixel %.1f textures %.0f hashes\n", v.file.c_str(), pitch / rad, _ParchmentBlend, t1 - t0, t2 - t1, Now() - t2, (double)nt / std::max(1L, np), (double)nh / std::max(1L, np));
}

int main(int argc, char **argv)
{
    std::vector<std::string> a; std::string batch;
    const char *env = getenv("WORLDPREVIEW_BASE"); dirB = env ? env : "/home/claude/dndgame/Tools/WorldGen/out";
    for (int i = 1; i < argc; i++)
    {
        std::string s = argv[i]; auto next = [&]() { if (i + 1 >= argc) Fail("no value after " + s); return std::string(argv[++i]); };
        if (s == "-batch") batch = next(); else if (s == "-base") dirB = next(); else if (s == "-parchment") optParchment = atof(next().c_str());
        else if (s == "-day") optDay = atof(next().c_str()); else if (s == "-time") optTime = atof(next().c_str()); else if (s == "-show") optShow = next(); else if (s == "-detail") optDetail = atof(next().c_str()); else if (s == "-norivers") rivers.clear(), optNoRivers = true; else if (s == "-pitch") optPitch = atof(next().c_str());
        else a.push_back(s);
    }
    std::vector<View> views;
    auto Add = [&](std::vector<std::string> t)
    {
        if (t.size() < 5) Fail("a view is: x z distance yaw out.png [w h]");
        View v; v.x = atof(t[0].c_str()); v.z = atof(t[1].c_str()); v.dist = atof(t[2].c_str()); v.yaw = atof(t[3].c_str()); v.file = t[4];
        if (t.size() > 6) { v.w = atoi(t[5].c_str()); v.h = atoi(t[6].c_str()); }
        if (v.dist <= 0) v.dist = FitDistance((float)v.w / v.h);
        views.push_back(v);
    };
    if (a.empty()) { fprintf(stderr, "preview <out folder> <x km> <z km from south> <distance km> <yaw> out.png [w h] | <out folder> -batch views.txt\n"); return 1; }
    dirA = a[0];
    if (!batch.empty())
    {
        std::ifstream f(batch); if (!f) Fail("cannot open " + batch); std::string line;
        while (std::getline(f, line)) { std::istringstream is(line); std::vector<std::string> t; std::string x; while (is >> x) t.push_back(x); if (!t.empty() && t[0][0] != '#') Add(t); }
    }
    else Add(std::vector<std::string>(a.begin() + 1, a.end()));
    bool paper = optParchment > 0; for (auto &v : views) paper |= optParchment < 0 && ParchmentFor(v.dist) > 0;
    LoadWorld(paper);
    for (auto &v : views) Render(v);
}
