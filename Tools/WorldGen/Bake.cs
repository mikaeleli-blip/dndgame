namespace WorldGen;

public enum Biome : byte
{
    Ocean = 0, Lake = 1, Glacier = 2, Tundra = 3, BorealForest = 4, TemperateForest = 5, TemperateRainforest = 6,
    Grassland = 7, Steppe = 8, Mediterranean = 9, Desert = 10, SubtropicalForest = 11, Savanna = 12, Wetland = 13,
    Alpine = 14, Beach = 15, Ashland = 16, BurntForest = 17, Blackland = 18, DeadForest = 19, VolcanicRock = 20,
    Oasis = 21, SaltPan = 22, SandSea = 23, Moor = 24, SnowForest = 25, BareRock = 26
}

/// <summary>Bakes the HD colour map (albedo), the detail splat map, the biome map and the parchment map.</summary>
public static partial class Bake
{
    struct C3 { public float r, g, b; public C3(float r, float g, float b) { this.r = r; this.g = g; this.b = b; } }
    static C3 L(C3 a, C3 b, float t) => new(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t);
    static C3 Mul(C3 a, float k) => new(a.r * k, a.g * k, a.b * k);

    const int RSnow = (int)Region.Snow, RIsles = (int)Region.TundraIsles, RAsh = (int)Region.Ash, RTemp = (int)Region.Temperate,
              RSteppe = (int)Region.Steppe, RDesert = (int)Region.Desert, RDark = (int)Region.DarkLand, RCrater = (int)Region.CraterIsle;

    /// <summary>Rock of the ranges per land: sunlit face, dark bands, and the height where snow patches begin (m).</summary>
    static readonly (C3 light, C3 dark, float snow)[] Rocks =
    {
        (new(134, 131, 124), new(92, 90, 86), 2900),
        (new(122, 128, 138), new(62, 69, 82), 500),      // snow: blue-grey granite
        (new(140, 138, 130), new(94, 94, 92), 900),       // tundra isles
        (new(122, 108, 100), new(34, 31, 33), 9000),         // ash: basalt
        (new(140, 134, 122), new(74, 73, 68), 2350),      // temperate: grey limestone
        (new(160, 134, 98), new(92, 73, 53), 3500),    // steppe: tan sandstone
        (new(182, 132, 92), new(112, 72, 52), 9000),     // desert: red-brown
        (new(82, 54, 42), new(38, 27, 24), 9000),         // dark land
        (new(98, 84, 78), new(56, 49, 48), 1100)          // crater isle
    };

    /// <summary>Everything the painter of one pixel needs to know about the place.</summary>
    struct Spot
    {
        public float X, Y, Z, Slope, Sdf;
        public float Curv;                   // -1 crest .. +1 hollow, relative to how rough the country is
        public float Mtn;                    // 0..1 the body of a drawn mountain range
        public float Light;                  // -1 (away from the north-west sun) .. +1, from the broad shape of the land
        public float Open;                   // how much sea lies around: about 0.5 on an open coast, small up a river mouth
        public float Rough, Basin;           // metres: how uneven the ground is; how far below its wide surroundings
        public float River, Valley;          // 0..1 on the banks, 0..1 in the wider valley
        public float Broad, Hue, Mid, Fine, Grain, Streak;   // shared noises, about -1..1
        public float Dunes, Plateau, Lava, Cool;     // 0..1 sand cover, stony plateau, lava (as in the relief), the cool north
    }

    public static void Run(World w, string outDir, int seed)
    {
        int W = Cfg.W, H = Cfg.H;
        var h = w.Height;
        var nz = new Noise(seed + 4242);
        string tex = Path.Combine(outDir, "Textures");
        string sa = Path.Combine(outDir, "StreamingAssets", "World");
        Directory.CreateDirectory(tex); Directory.CreateDirectory(sa);

        Log.Info("Baking: helper maps");
        var land = h.Clone();
        for (int i = 0; i < land.D.Length; i++) if (land.D[i] < 0) land.D[i] = 0;
        var b3 = land.GaussBlur(2.5f);
        for (int i = 0; i < land.D.Length; i++) land.D[i] = MathF.Abs(land.D[i] - b3.D[i]);
        var dev = land.Downsample(4).GaussBlur(5f);      // how rough the country is
        land = null;
        var low = new Grid(W / 4, H / 4);
        Parallel.For(0, H / 4, y => { for (int x = 0; x < W / 4; x++) low.D[y * (W / 4) + x] = b3.D[(y * 4 + 2) * W + x * 4 + 2]; });
        var b12 = low.GaussBlur(2.5f);
        var b40 = low.GaussBlur(9f);
        var rq = w.RiverCover.Downsample(4);
        var river2 = rq.GaussBlur(0.8f);
        var river12 = rq.GaussBlur(3.2f);

        var lands = Lands.Build(w.Layers, w.Coast, seed);      // the same borders, plateaus and lava as the relief
        var gz = new Noise(seed + 900); var dz = new Noise(seed + 515);
        var mix = MixGrids(lands);
        var seaNear = new Grid(W / 4, H / 4);
        Parallel.For(0, H / 4, y => { for (int x = 0; x < W / 4; x++) seaNear.D[y * (W / 4) + x] = w.Coast.Sdf.D[(y * 4 + 2) * W + x * 4 + 2] < 0 ? 1 : 0; });
        seaNear = seaNear.GaussBlur(2.5f);
        Log.Info("Baking: forests");
        var forest = Forests(w, nz, mix, b3, b40, river2, river12, gz, dz);

        Log.Info("Baking: albedo, splat and biomes");
        var crater = w.Layers.Landmarks.Find(l => l.Kind == "volcano-crater");
        var oases = w.Layers.Landmarks.FindAll(l => l.Kind == "oasis");
        var cliffs = w.Layers.Landmarks.FindAll(l => l.Kind == "cliffs");
        var albedo = new byte[W * H * 3];
        var splat = new byte[(W / 2) * (H / 2) * 4];
        var biome = new byte[(W / 2) * (H / 2)];
        Parallel.For(0, H, y =>
        {
            Span<float> rw = stackalloc float[Layers.Regions];
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float z = h.D[i];
                bool isLake = w.Coast.Lake[i] != 0;
                float qx = (x + 0.5f) / 4f, qy = (y + 0.5f) / 4f;
                float fo = forest.D[i], rock = 0, snow = 0, sand = 0;
                C3 col;
                Biome bio;
                if (z < 0 || isLake)
                {
                    col = Seabed(nz, mix, x, y, isLake ? w.LakeDepth.D[i] : -z, isLake);
                    bio = isLake ? Biome.Lake : Biome.Ocean;
                    fo = 0;
                }
                else
                {
                    Regions(nz, mix, x, y, rw);
                    float dzx = (h.At(x + 1, y) - h.At(x - 1, y)) / 2000f, dzy = (h.At(x, y + 1) - h.At(x, y - 1)) / 2000f;
                    // noises are read through a slow swirl, so patches stretch and curl instead of sitting there as blobs
                    float sx = x + 26f * nz.Fbm(x / 95f + 5f, y / 95f, 2), sy = y + 26f * nz.Fbm(x / 95f, y / 95f + 61f, 2);
                    float u = (sx + sy) * 0.7071f, v = (sy - sx) * 0.7071f;       // u runs with the NW wind
                    float range = Lands.On(lands.Ranges, x, y);
                    // slopes facing the north-west sun, from three sizes of landform: ranges keep their shape when seen from far up
                    float l3 = (b3.At(x + 2, y) - b3.At(x - 2, y) + b3.At(x, y + 2) - b3.At(x, y - 2)) / 4000f;
                    float dune = w.Sand != null ? M.Smooth(0.42f, 0.7f, w.Sand.D[i]) : 0f;       // the game lights the dunes; here they get only a breath of it
                    l3 *= 1f - 0.75f * dune;
                    float l12 = (b12.Bilinear(qx + 1, qy) - b12.Bilinear(qx - 1, qy) + b12.Bilinear(qx, qy + 1) - b12.Bilinear(qx, qy - 1)) / 8000f;
                    float l40 = (b40.Bilinear(qx + 2, qy) - b40.Bilinear(qx - 2, qy) + b40.Bilinear(qx, qy + 2) - b40.Bilinear(qx, qy - 2)) / 16000f;
                    float light = 1.6f * l3 + 5f * l12 + 9f * l40;
                    var s = new Spot
                    {
                        Light = light / MathF.Sqrt(1f + light * light), Open = seaNear.Bilinear(qx, qy),
                        X = x, Y = y, Z = z, Sdf = w.Coast.Sdf.D[i],
                        Slope = MathF.Sqrt(dzx * dzx + dzy * dzy),
                        Curv = Math.Clamp((b3.D[i] - z) / (3f + 2.2f * dev.Bilinear(qx, qy)), -1f, 1f) * (1f - 0.8f * dune),
                        Rough = dev.Bilinear(qx, qy), Basin = b40.Bilinear(qx, qy) - z,
                        River = M.Clamp01(river2.Bilinear(qx, qy) * 3f), Valley = M.Clamp01(river12.Bilinear(qx, qy) * 7f),
                        Broad = nz.Fbm(sx / 210f + 31f, sy / 210f - 17f, 4), Hue = nz.Fbm(sx / 120f - 70f, sy / 120f + 12f, 4),
                        Mid = nz.Fbm(sx / 34f, sy / 34f + 9f, 3), Fine = nz.Fbm(sx / 8f + 3f, sy / 8f, 3),
                        Grain = nz.Perlin(x / 2.3f, y / 2.3f), Streak = nz.Fbm(u / 60f, v / 8f, 3),
                        Dunes = w.Sand != null ? w.Sand.D[i] : 0f, Plateau = Lands.On(lands.Plateau, x, y), Lava = Ground.LavaField(gz, x, y) * (1f - M.Smooth(0.25f, 0.6f, range)),
                        Cool = M.Smooth(1350f, 250f, y + 120f * nz.Perlin(x / 300f, y / 300f))
                    };
                    s.Mtn = M.Smooth(0.05f, 0.36f, range + 0.10f * s.Mid + 0.06f * s.Fine) * M.Smooth(200f, 700f, z);
                    float wind = M.Smooth(-0.5f, 0.6f, s.Streak);

                    // ---- the ground of each land, mixed by weight
                    C3 g = default, tree = default, rl = default, rd = default;
                    float snowLine = 0, ground = 0, salt = 0;
                    void Add(float k, C3 c, C3 t, int r)
                    {
                        g = new(g.r + c.r * k, g.g + c.g * k, g.b + c.b * k); tree = new(tree.r + t.r * k, tree.g + t.g * k, tree.b + t.b * k);
                        var ro = Rocks[r];
                        rl = new(rl.r + ro.light.r * k, rl.g + ro.light.g * k, rl.b + ro.light.b * k); rd = new(rd.r + ro.dark.r * k, rd.g + ro.dark.g * k, rd.b + ro.dark.b * k);
                        snowLine += ro.snow * k;
                    }
                    if (rw[RSnow] > 0) { Add(rw[RSnow], SnowLand(s, wind, out float sn), L(new(52, 68, 68), new(66, 78, 72), 0.5f + s.Fine), RSnow); ground += rw[RSnow] * sn; }
                    if (rw[RIsles] > 0) { Add(rw[RIsles], IslesLand(s, wind, out float sn), new(82, 90, 80), RIsles); ground += rw[RIsles] * sn; }
                    if (rw[RAsh] > 0) Add(rw[RAsh], AshLand(nz, s, range), L(new(36, 33, 31), new(66, 60, 55), M.Clamp01(0.35f + 0.8f * s.Fine + 0.4f * s.Grain)), RAsh);
                    if (rw[RTemp] > 0) Add(rw[RTemp], GreenLand(s), GreenTrees(s), RTemp);
                    if (rw[RSteppe] > 0) Add(rw[RSteppe], SteppeLand(nz, s), L(new(68, 78, 38), new(60, 78, 42), s.Valley), RSteppe);
                    if (rw[RDesert] > 0)
                    {
                        sand = s.Dunes;
                        Add(rw[RDesert], DesertLand(nz, s, ref sand, out salt), new(70, 98, 50), RDesert);
                        sand *= rw[RDesert]; salt *= rw[RDesert];
                    }
                    if (rw[RDark] > 0) Add(rw[RDark], DarkLandGround(nz, s), L(new(24, 21, 18), new(66, 54, 41), M.Clamp01(0.16f + 0.8f * s.Fine + 0.35f * s.Mid + 0.30f * s.Grain)), RDark);
                    if (rw[RCrater] > 0) { Add(rw[RCrater], CraterLand(nz, s, crater, out float sn), new(66, 70, 62), RCrater); ground += rw[RCrater] * sn; }
                    snow = ground;
                    float thaw = M.Clamp01(M.Smooth(0.02f, 0.3f, mix[RSnow].Bilinear(x / 8f, y / 8f)) * (1f - rw[RSnow]));      // moor and bog where the snow ends
                    g = L(g, L(new(112, 116, 78), new(126, 110, 84), M.Clamp01(0.4f + 1.4f * s.Mid + s.Fine)), thaw * (rw[RTemp] + rw[RSteppe]) * 0.75f);
                    tree = L(tree, new(43, 62, 50), thaw * rw[RTemp] * 0.85f);

                    // ---- foothills: darker, rougher ground round every range
                    float foot = M.Smooth(0.01f, 0.12f, range + 0.03f * s.Mid) * (1f - 0.5f * s.Mtn);
                    C3 heath = new(rw[RTemp] * 86 + rw[RSteppe] * 134 + rw[RDesert] * 196 + rw[RAsh] * 66 + rw[RSnow] * 186 + rw[RIsles] * 130 + rw[RDark] * 44 + rw[RCrater] * 80,
                                   rw[RTemp] * 96 + rw[RSteppe] * 120 + rw[RDesert] * 148 + rw[RAsh] * 61 + rw[RSnow] * 198 + rw[RIsles] * 128 + rw[RDark] * 34 + rw[RCrater] * 70,
                                   rw[RTemp] * 60 + rw[RSteppe] * 66 + rw[RDesert] * 94 + rw[RAsh] * 60 + rw[RSnow] * 214 + rw[RIsles] * 118 + rw[RDark] * 27 + rw[RCrater] * 66);
                    g = L(g, heath, foot * 0.6f);

                    // ---- oases: palms and gardens round the water, thinning out along the dry valleys
                    float oasis = 0;
                    foreach (var o in oases)
                    {
                        float d = MathF.Sqrt((x - o.X) * (x - o.X) + (y - o.Y) * (y - o.Y));
                        if (d > 90f) continue;
                        // a belt drawn out along the hollow, torn by the ground, with scrub fading into the sand
                        float turn = o.X * 0.013f, ca = MathF.Cos(turn), sa = MathF.Sin(turn), ox = x - o.X, oy = y - o.Y;
                        d = MathF.Sqrt(MathF.Pow((ox * ca + oy * sa) / 1.7f, 2) + MathF.Pow(oy * ca - ox * sa, 2));
                        float val = (24f - d) / 14f + 1.7f * nz.Fbm(x / 24f + 5f, y / 24f, 4) + 0.5f * s.Fine + 0.35f * s.Curv;
                        oasis = MathF.Max(oasis, M.Smooth(-0.1f, 0.9f, val));
                        g = L(g, new(168, 156, 92), M.Smooth(-1.3f, 0.2f, val + 0.8f * s.Grain + 0.5f * s.Fine) * M.Smooth(80f, 50f, d) * 0.55f);
                    }
                    if (oasis > 0)
                    {
                        g = L(g, L(new(134, 146, 74), new(98, 130, 62), M.Clamp01(0.5f + 1.5f * s.Fine)), oasis);
                        fo = MathF.Max(fo, oasis * M.Smooth(-0.15f, 0.3f, s.Fine + 0.4f * s.Grain) * 0.85f);
                        sand *= 1f - oasis; salt *= 1f - oasis;
                    }

                    // ---- marsh and reed on flat wet ground
                    float wet = M.Smooth(0.012f, 0.003f, s.Slope) * M.Smooth(110f, 20f, z) * M.Smooth(0.25f, 0.8f, s.River + 0.5f * M.Smooth(14f, 3f, s.Sdf) + 0.5f * s.Mid)
                                * (rw[RTemp] + 0.6f * rw[RSteppe]);
                    g = L(g, new(86, 104, 66), wet * 0.65f);

                    // ---- woods: a painted canopy, lit from the north-west like the relief
                    float t0 = Canopy(nz, x, y), t1 = Canopy(nz, x + 1.2f, y + 1.2f);
                    float lit = Math.Clamp((t0 - t1) * 0.8f, -0.25f, 0.25f);
                    C3 tc = Mul(tree, 1f + (lit * 0.55f + 0.22f * s.Fine + 0.18f * s.Mid - 0.10f * s.Curv) * M.Smooth(0.2f, 0.8f, fo));
                    float cold = rw[RSnow] + 0.35f * rw[RIsles];
                    if (cold > 0) tc = L(tc, new(214, 222, 232), cold * M.Clamp01(0.20f + 0.45f * t0 + 0.55f * s.Mid + 0.5f * s.Fine));      // snow on the boughs
                    float edge = forest.At(x - 2, y - 2) - forest.At(x + 2, y + 2);     // > 0: the shaded side of a wood
                    g = Mul(g, 1f - 0.13f * M.Clamp01(edge) * (1f - fo));
                    tc = Mul(tc, 1f + 0.16f * M.Clamp01(-edge) * fo);
                    col = L(g, tc, fo);

                    // ---- bare rock: steep faces, high crests, thin soil on dry slopes
                    float dry = rw[RDesert] + 0.55f * rw[RSteppe] + 0.8f * rw[RAsh] + 0.8f * rw[RCrater] + 0.6f * rw[RDark] + 0.8f * rw[RSnow];
                    float jag = 0.10f * s.Fine + 0.05f * s.Grain - 0.05f * s.Curv;
                    float treeLine = 2300f - 700f * s.Cool;
                    rock = M.Smooth(M.Lerp(0.30f, 0.10f, dry), M.Lerp(0.62f, 0.32f, dry), s.Slope * (1f - 0.8f * dune) + jag);
                    // the body of a range is bare rock wherever it is not quite gentle
                    rock = MathF.Max(rock, s.Mtn * M.Smooth(0.00f, 0.13f, s.Slope + 0.8f * jag + 0.05f * M.Smooth(800f, 2000f, z)) * 0.95f);
                    rock = MathF.Max(rock, M.Smooth(treeLine - 500f, treeLine + 700f, z + 900f * jag) * 0.92f);
                    // the wind keeps the crests of the frozen ranges bare
                    rock = MathF.Max(rock, rw[RSnow] * M.Smooth(0.04f, 0.13f, s.Slope) * M.Smooth(-0.1f, 0.4f, -s.Curv + 0.6f * s.Fine) * (0.55f + 0.4f * s.Mtn));
                    float band = nz.Fbm(x / 26f, z / 170f + y / 60f, 3);       // beds of rock that follow the height lines
                    // desert rock is red-brown only in the ranges and in deep canyons, ochre elsewhere
                    float ochre = rw[RDesert] * (1f - M.Clamp01(s.Mtn * 1.4f + M.Smooth(0.22f, 0.40f, s.Slope)));
                    rl = L(rl, new(216, 176, 116), ochre); rd = L(rd, new(172, 126, 80), ochre);
                    C3 rc = L(rl, rd, M.Clamp01(0.42f + 0.65f * band + 0.35f * s.Fine + 0.30f * s.Curv - 0.55f * s.Light));
                    // mountain meadow between wood and rock
                    float alp = M.Smooth(900f, 1700f, z) * (1f - rock) * (rw[RTemp] + 0.5f * rw[RSteppe]);
                    col = L(col, new(112, 112, 78), alp * 0.6f * (1f - fo));
                    col = L(col, rc, rock * (1f - 0.75f * fo * (1f - M.Smooth(0.5f, 0.9f, s.Slope))));

                    // ---- snow on the peaks: patches that lie on shaded slopes and in gullies and slide off steep faces
                    float shade = Math.Clamp((dzy * 0.85f - dzx * 0.5f) * 2.2f, -1f, 1f);     // + = falls away to the north-east
                    float cover = M.Smooth(-0.15f, 0.55f, (z - snowLine) / 2600f + 0.38f * shade + 0.34f * s.Curv + 0.6f * s.Fine + 0.3f * s.Mid - 0.06f - 0.5f * M.Smooth(0.45f, 1.1f, s.Slope));
                    cover *= M.Smooth(snowLine - 500f, snowLine + 300f, z) * 0.95f * (1f - 0.75f * rw[RSnow] * rock);
                    C3 white = L(new(236, 240, 245), new(188, 202, 221), M.Clamp01(0.25f + 0.5f * s.Curv + 0.35f * shade));
                    col = L(col, white, cover);
                    // ridges and cliffs break through the snow land
                    snow = MathF.Max(ground * (1f - rock) * (1f - 0.6f * fo), cover);

                    float lie = snow * (1f - fo);
                    col = L(col, new(140, 163, 199), lie * M.Clamp01(-s.Light * 0.75f));
                    col = Mul(col, 1f + (0.10f + 0.24f * s.Mtn) * (1f - 0.7f * lie) * s.Light);

                    // ---- chasms of the dark land: a pale lip of dead stone, red walls, a black bottom
                    if (rw[RDark] > 0.3f)
                    {
                        var (across, open) = Ground.Chasm(dz, gz, x, y, s.Sdf);
                        float k = rw[RDark] * open, a = across + 0.5f * s.Fine;
                        col = L(col, L(new(150, 132, 116), new(108, 84, 70), M.Clamp01(0.5f + 1.5f * s.Fine + 0.4f * s.Grain)), k * M.Smooth(3.6f, 1.7f, a) * 0.85f);
                        col = L(col, new(74, 34, 24), k * M.Smooth(1.35f, 1.05f, across));
                        col = L(col, new(11, 9, 11), k * M.Smooth(0.95f, 0.55f, across));
                    }
                    // ---- the two great volcanoes: black cones, streams of young lava, fire in the crater
                    foreach (var v0 in Relief.GreatVolcanoes)
                    {
                        float X = x + 0.5f - v0.x, Y = y + 0.5f - v0.y, d = MathF.Sqrt(X * X + Y * Y) + 1e-3f; if (d > v0.r * 1.3f) continue;
                        float bend = 0.35f * nz.Fbm(x / 28f, y / 28f, 3), cx = (X + bend * Y) / d, cy = (Y - bend * X) / d;
                        float body = M.Smooth(1.05f, 0.45f, d / v0.r + 0.35f * nz.Fbm(cx * 3f + v0.x, cy * 3f, 3));
                        col = L(col, Mul(L(new(66, 58, 57), new(40, 36, 38), M.Clamp01(0.5f + 1.4f * s.Fine)), 1f + 0.3f * s.Light), body * 0.9f);
                        // the whole cone turns one side to the north-west sun: that is what makes it stand up from far above
                        float turn = -(cx * 0.62f + cy * 0.78f) * M.Smooth(1.0f, 0.6f, d / v0.r) * M.Smooth(4f, 10f, d);
                        col = turn > 0 ? L(col, new(158, 142, 130), turn * 0.62f) : Mul(col, 1f + 0.62f * turn);
                        float run = MathF.Abs(nz.Perlin(cx * 1.15f + v0.y, cy * 1.15f)), stop = 0.35f + 0.5f * (0.5f + nz.Perlin(cx * 1.9f - 7f, cy * 1.9f + v0.x));
                        float lava = M.Smooth(0.060f, 0.016f, run * d / 26f) * M.Smooth(stop, stop - 0.2f, d / v0.r) * M.Smooth(4f, 9f, d);
                        col = L(col, L(new(236, 118, 40), new(134, 52, 28), M.Smooth(0.1f, 0.6f, d / v0.r)), lava * 0.9f);
                        col = L(col, L(new(255, 176, 74), new(206, 78, 30), M.Smooth(1f, 5f, d)), M.Smooth(5.0f, 3.4f, d));
                    }

                    // ---- shores
                    float cliff = 0;
                    foreach (var c in cliffs) cliff = MathF.Max(cliff, M.Smooth(75f, 50f, MathF.Sqrt((x - c.X) * (x - c.X) + 0.35f * (y - c.Y) * (y - c.Y))));
                    float beach = Shore(nz, s, rw, cliff, rl, rd, ref col);

                    // ---- rivers are ribbons drawn by the game at every zoom: only their damp banks are painted here
                    float bank = M.Smooth(0.15f, 0.8f, w.RiverCover.D[i]) * (1f - rw[RSnow]) * (1f - fo) * (1f - rock);
                    C3 mud = L(new(84, 108, 62), new(58, 58, 50), rw[RAsh] + rw[RDark] + rw[RCrater]);
                    col = L(col, mud, bank * (0.28f + 0.25f * s.Fine));

                    // ---- ambient occlusion: valleys darker, crests a touch brighter
                    float cav = (b3.D[i] - z) / 260f * (1f - 0.8f * dune) + (b12.Bilinear(qx, qy) - z) / 800f + (b40.Bilinear(qx, qy) - z) / 2600f;
                    col = Mul(col, 1f - 0.17f * M.Clamp01(cav) + 0.06f * M.Clamp01(-cav));

                    bio = Classify(s, rw, thaw, fo, rock, snow, sand, salt, wet, beach, oasis);
                }
                int p = i * 3;
                // half a step of dither hides banding in the smooth sands and seas
                float di = nz.Rand(x, y);
                albedo[p] = (byte)Math.Clamp((int)(col.r + di), 0, 255);
                albedo[p + 1] = (byte)Math.Clamp((int)(col.g + di), 0, 255);
                albedo[p + 2] = (byte)Math.Clamp((int)(col.b + di), 0, 255);
                if ((x & 1) == 0 && (y & 1) == 0)
                {
                    // splat (half res): forest, rock, snow, sand sea. The PNG is top-down: Unity flips it on import
                    int si = (y >> 1) * (W >> 1) + (x >> 1);
                    splat[si * 4] = (byte)(M.Clamp01(fo) * 255);
                    splat[si * 4 + 1] = (byte)(M.Clamp01(rock) * 255);
                    splat[si * 4 + 2] = (byte)(M.Clamp01(snow) * 255);
                    splat[si * 4 + 3] = (byte)(M.Clamp01(sand) * 255);
                    biome[si] = (byte)bio;
                }
            }
        });
        BleedShore(albedo, h, w.Coast);
        File.WriteAllBytes(Path.Combine(outDir, "albedo.rgb"), albedo);
        IO.WritePng(Path.Combine(tex, "splat.png"), splat, W / 2, H / 2, 4);
        // biome map for the simulation: 4096 x 2048, rows south-first
        var bs = new byte[biome.Length];
        int bw = W / 2, bh = H / 2;
        for (int y = 0; y < bh; y++) Array.Copy(biome, y * bw, bs, (bh - 1 - y) * bw, bw);
        File.WriteAllBytes(Path.Combine(sa, "biome.u8"), bs);
    }

    // ==================================================================== which land is it?

    /// <summary>Region weights with borders of different softness: dry lands melt into each other, ash and snow end sooner.</summary>
    static Grid[] MixGrids(Lands l)
    {
        var m = new Grid[Layers.Regions];
        for (int r = 1; r < Layers.Regions; r++)
        {
            float wide = r is RTemp or RSteppe or RDesert ? 0.65f : 0.35f;
            var a = new Grid(Lands.W, Lands.H);
            for (int y = 0; y < a.H; y++) for (int x = 0; x < a.W; x++) a[x, y] = l.At((Region)r, x * 8f + 4f, y * 8f + 4f);
            var b = a.GaussBlur(7f);
            m[r] = b;
            for (int i = 0; i < b.D.Length; i++) b.D[i] = M.Lerp(a.D[i], b.D[i], wide);
        }
        return m;
    }

    /// <summary>Region weights at a pixel (sum 1). The lookup is warped at three scales and the lands compete with noise, so borders wander, finger and leave islands.</summary>
    static void Regions(Noise nz, Grid[] mix, float x, float y, Span<float> rw)
    {
        float wx = x + 22f * nz.Fbm(x / 130f + 11f, y / 130f, 2) + 12f * nz.Fbm(x / 26f, y / 26f + 40f, 3);
        float wy = y + 22f * nz.Fbm(x / 130f, y / 130f - 23f, 2) + 12f * nz.Fbm(x / 26f + 80f, y / 26f, 3);
        float sum = 0;
        rw[0] = 0;
        for (int r = 1; r < rw.Length; r++)
        {
            float v = mix[r].Bilinear(wx / 8f, wy / 8f);
            if (v < 0.02f) { rw[r] = 0; continue; }
            if (v < 0.985f)
            {
                // ash is carried along the wind in long tongues, the others mix in patches
                float n = r == RAsh ? nz.Fbm((x + y) / 110f, (y - x) / 16f, 4) : nz.Fbm(x / 24f + r * 13f, y / 24f - r * 7f, 5, 2f, 0.6f);
                v = v * v * MathF.Exp(3.4f * n) * M.Smooth(0.02f, 0.12f, v);
            }
            rw[r] = v; sum += v;
        }
        if (sum <= 0) { rw[RTemp] = 1; return; }
        for (int r = 1; r < rw.Length; r++) rw[r] /= sum;
    }

    // ==================================================================== woods

    static float Canopy(Noise nz, float x, float y) => 
        0.6f * nz.Perlin(0.35f * x - 0.16f * y + 7f, 0.16f * x + 0.35f * y) + 0.4f * nz.Perlin(0.12f * x + 0.15f * y, 0.12f * y - 0.15f * x - 4f);

    /// <summary>0..1 tree cover: the drawn woods with ragged edges, clearings and a scatter of groves round them, thin woods elsewhere, gallery woods in dry lands.</summary>
    static Grid Forests(World w, Noise nz, Grid[] mix, Grid b3, Grid b40, Grid river2, Grid river12, Noise gz, Noise dz)
    {
        int W = Cfg.W, H = Cfg.H;
        var f = new Grid(W, H);
        var fq = w.Layers.Forest.Downsample(2);          // 4 km cells
        // the tracer left faint rings and cut-outs (hill and mountain signs): drop the faint, close the small holes
        var clean = new Grid(fq.W, fq.H);
        for (int i = 0; i < clean.D.Length; i++) clean.D[i] = M.Smooth(0.35f, 0.75f, fq.D[i]);
        var near = clean.GaussBlur(4f);
        for (int i = 0; i < clean.D.Length; i++) clean.D[i] = MathF.Max(clean.D[i], M.Smooth(0.42f, 0.6f, near.D[i]));
        var core = clean.GaussBlur(2.5f);
        var halo = clean.GaussBlur(8f);
        var far = halo.GaussBlur(12f);
        Parallel.For(0, H, y =>
        {
            Span<float> rw = stackalloc float[Layers.Regions];
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                float z = w.Height.D[i];
                if (z < 0 || w.Coast.Lake[i] != 0) continue;
                Regions(nz, mix, x, y, rw);
                float n1 = nz.Fbm(x / 26f, y / 26f, 5, 2f, 0.58f), n2 = nz.Fbm(x / 7f + 9f, y / 7f, 3);
                float ax = (x * 0.8f - y * 0.6f) / 62f, ay = (x * 0.6f + y * 0.8f) / 62f;          // turned, so no edge runs straight along the grid
                float qx = (x + 0.5f + 85f * nz.Fbm(ax + 2f, ay, 5)) / 4f, qy = (y + 0.5f + 85f * nz.Fbm(ax, ay + 8f, 5)) / 4f;
                float c = core.Bilinear(qx, qy), ha = halo.Bilinear(qx, qy), fa = far.Bilinear(qx, qy);
                float slope = MathF.Sqrt(MathF.Pow((b3.At(x + 1, y) - b3.At(x - 1, y)) / 2000f, 2) + MathF.Pow((b3.At(x, y + 1) - b3.At(x, y - 1)) / 2000f, 2));
                float valley = M.Clamp01(river12.Bilinear((x + 0.5f) / 4f, (y + 0.5f) / 4f) * 7f), bank = M.Clamp01(river2.Bilinear((x + 0.5f) / 4f, (y + 0.5f) / 4f) * 3f);

                // drawn woods: solid heart, torn edge, a few glades
                float v = M.Smooth(0.30f, 0.56f, 0.55f * c + 0.45f * ha + (0.95f - 0.6f * c) * n1 + 0.30f * n2);
                v *= 1f - 0.85f * M.Smooth(0.22f, 0.40f, nz.Fbm(x / 24f - 30f, y / 24f + 4f, 4) + 0.15f * n2);
                // groves and single woods, many close to the big ones and few in the open
                float hills = M.Smooth(0.025f, 0.12f, slope) * M.Smooth(2100f, 1300f, z);
                float chance = 0.40f - 0.20f * M.Smooth(0.02f, 0.4f, ha) - 0.14f * M.Smooth(0.03f, 0.35f, fa) - 0.16f * hills - 0.10f * valley - 0.22f * nz.Fbm(x / 170f + 70f, y / 170f, 2);
                float grove = M.Smooth(chance, chance + 0.14f, 0.62f * n1 + 0.55f * n2) * 0.85f;
                float belt = M.Smooth(0.15f, 0.7f, 4f * rw[RSnow] * rw[RTemp] + M.Smooth(0.02f, 0.25f, mix[RSnow].Bilinear(x / 8f, y / 8f)) * rw[RTemp]);
                float open = rw[RTemp] + 0.35f * rw[RSnow] + 0.3f * rw[RAsh] + 0.2f * rw[RIsles] + 0.35f * rw[RSteppe] + 0.5f * rw[RDark];
                float drawn = v;
                v = MathF.Max(v, grove * open);
                // between the snow and the green land: spruce woods with moors between them
                v = MathF.Max(v, belt * 0.92f * M.Smooth(-0.13f, 0.10f, n1 + 0.3f * n2 + 0.5f * nz.Fbm(x / 60f + 14f, y / 60f, 3)));
                // the dark land is one dead wood behind a bare shore; the islets are nearly bare
                if (rw[RDark] > 0) 
                {
                    float deep = w.Coast.Sdf.D[i] + 34f * n1 + 12f * n2;
                    float dead = M.Smooth(26f, 48f, deep) * (1f - 0.9f * M.Smooth(0.24f, 0.36f, nz.Fbm(x / 60f, y / 60f + 50f, 4) + 0.15f * n2));
                    dead = MathF.Max(dead, 0.7f * M.Smooth(0.24f, 0.36f, 0.62f * n1 + 0.5f * n2));
                    // nothing grows on the bare lips of the chasms
                    var (across, open_) = Ground.Chasm(dz, gz, x, y, w.Coast.Sdf.D[i]);
                    dead *= 1f - open_ * M.Smooth(4.6f, 2.6f, across + 0.8f * n2);
                    v = M.Lerp(v, dead * 0.97f, rw[RDark]);
                }
                // gallery woods along the rivers of the dry lands
                v = MathF.Max(v, (rw[RSteppe] + 0.5f * rw[RDesert]) * bank * M.Smooth(-0.25f, 0.2f, n2 + 0.3f * n1) * 0.9f);
                v *= 1f - rw[RDesert] * (1f - bank);
                v *= 1f - (0.45f - 0.38f * drawn) * rw[RSteppe] * (1f - bank);      // open woodland, the drawn groves stand thicker
                v *= 1f - M.Smooth(0.35f, 0.75f, slope);
                v *= 1f - M.Smooth(1500f, 2200f, z + 500f * n1 + M.Smooth(1500f, 200f, y) * 500f);
                f.D[i] = v * M.Smooth(0.6f, 2.5f, w.Coast.Sdf.D[i]);
            }
        });
        return f;
    }

    // ==================================================================== the lands

    static C3 SnowLand(in Spot s, float wind, out float snow)
    {
        C3 g = L(new(217, 225, 235), new(236, 239, 243), wind);
        g = L(g, new(166, 186, 214), M.Clamp01(0.10f + 0.75f * s.Curv + 0.4f * s.Hue) * 0.8f);                                  // blue hollows
        g = L(g, new(190, 211, 227), M.Smooth(0.05f, 0.45f, s.Broad + 0.55f * s.Streak) * 0.7f);                  // wind-packed ice
        g = L(g, new(248, 249, 250), M.Smooth(0.15f, 0.45f, -s.Streak + 0.3f * s.Mid) * 0.6f);                    // fresh drifts between the crusts
        // heath and stones where the wind has swept the snow away: on crests and near the warmer coast
        float bare = M.Smooth(0.42f, 0.75f, 0.45f * s.Fine + 0.45f * s.Mid - 0.30f * s.Curv + 0.30f * M.Smooth(26f, 3f, s.Sdf) + 0.35f * M.Smooth(850f, 1150f, s.Y));
        snow = 1f - bare;
        return L(g, L(new(146, 144, 136), new(122, 124, 114), M.Clamp01(0.5f + s.Hue)), bare * 0.75f);
    }

    static C3 IslesLand(in Spot s, float wind, out float snow)
    {
        C3 g = L(new(158, 157, 144), new(178, 175, 160), M.Clamp01(0.5f + 1.1f * s.Hue));                          // lichen
        g = L(g, new(158, 140, 106), M.Smooth(0.02f, 0.45f, s.Broad + 0.5f * s.Mid) * 0.65f);                     // ochre heath
        g = L(g, new(120, 124, 98), M.Smooth(0.1f, 0.7f, s.Curv + 0.6f * s.Valley + 0.5f * s.Fine) * 0.55f);       // moss
        g = L(g, new(112, 111, 108), M.Smooth(0.25f, 0.6f, -s.Curv + 0.5f * s.Fine) * 0.4f);                      // stones
        snow = M.Smooth(0.10f, 0.42f, 0.38f * s.Curv + 0.5f * s.Fine + 0.4f * s.Mid + 0.25f * s.Streak + 0.12f * M.Smooth(150f, 700f, s.Z) - 0.05f);
        return L(g, L(new(222, 228, 234), new(238, 241, 244), wind), snow * 0.85f);
    }

    static C3 AshLand(Noise nz, in Spot s, float range)
    {
        float u = (s.X + s.Y) * 0.7071f, v = (s.Y - s.X) * 0.7071f, drift = nz.Fbm(u / 130f, v / 42f + 7f, 4);     // broad veils of blown ash
        C3 g = L(new(80, 79, 80), new(112, 107, 102), M.Clamp01(0.5f + 1.9f * s.Hue));
        g = L(g, new(138, 132, 125), M.Smooth(-0.1f, 0.5f, drift + 0.5f * s.Broad + 0.12f * s.Fine) * 0.6f);   // pale drifts
        g = L(g, new(112, 88, 72), M.Smooth(0.12f, 0.5f, s.Mid - 0.5f * s.Hue) * 0.38f);                         // rust
        // old volcanoes and cones: burnt red towards the top
        float cone = M.Smooth(380f, 1000f, s.Z) * (1f - 0.75f * range) + 0.6f * (1f - 0.8f * range) * M.Smooth(0.06f, 0.16f, s.Slope) * M.Smooth(0.1f, 0.6f, -s.Curv);
        g = L(g, L(new(74, 62, 60), new(118, 80, 64), M.Clamp01(0.40f + 1.3f * s.Fine + 0.6f * s.Mid)), M.Clamp01(cone) * 0.65f);
        // lava tongues: black and ropy, the youngest still ember brown in the cracks, the oldest grey with dust
        if (s.Lava > 0.01f)
        {
            float age = M.Smooth(-0.25f, 0.25f, s.Hue + 0.4f * s.Mid);          // 1 = young
            C3 la = L(new(78, 73, 72), new(43, 40, 42), age);
            la = Mul(la, 1f + 0.28f * s.Fine + 0.10f * s.Grain - 0.22f * s.Curv);
            float crack = Crack(nz, s.X, s.Y, 13f, 0.07f);
            la = L(la, L(new(58, 48, 46), new(140, 84, 58), age), crack * 0.48f);
            la = L(la, new(108, 98, 84), M.Smooth(0.25f, 0.6f, s.Fine + 0.4f * s.Mid) * (1f - age) * 0.5f);         // lichen on the old flows
            g = L(g, la, s.Lava * 0.94f);
        }
        return L(g, new(60, 57, 56), M.Clamp01(s.Valley * 0.35f + 0.2f * s.Curv) * (1f - 0.6f * s.Lava));
    }

    static C3 GreenLand(in Spot s)
    {
        float damp = M.Clamp01(0.42f + 0.32f * s.Curv + 0.6f * s.Valley + 1.5f * s.Broad);
        C3 g = L(new(138, 144, 82), new(88, 114, 62), damp);                                          // meadow, dry to fresh
        g = L(g, new(152, 153, 98), M.Smooth(0.0f, 0.42f, s.Hue - 0.15f * s.Curv + 0.3f * s.Mid) * 0.65f);   // tall pale grass
        g = L(g, new(112, 106, 74), M.Smooth(0.08f, 0.42f, -s.Hue + 0.6f * s.Mid + 0.2f * s.Fine) * 0.6f);   // moor
        g = L(g, new(72, 108, 54), M.Smooth(0.25f, 0.9f, s.Valley + 0.3f * s.Curv + 0.5f * s.Fine) * 0.65f);   // lush valley floors
        g = L(g, new(150, 166, 88), M.Smooth(620f, 100f, MathF.Sqrt((s.X - 2650f) * (s.X - 2650f) + (s.Y - 1250f) * (s.Y - 1250f)) + 200f * s.Mid) * 0.5f);   // the bright young grass under the snow land
        g = L(g, new(126, 138, 112), s.Cool * 0.6f);                                                 // the cool north
        g = L(g, new(154, 154, 134), s.Cool * 0.5f * M.Smooth(70f, 8f, s.Sdf + 40f * s.Mid));
        g = L(g, new(118, 118, 84), M.Smooth(350f, 1100f, s.Z) * 0.5f);                               // upland grass
        // thickets and hedges of the wild land, thicker in the hollows
        g = L(g, new(82, 98, 58), M.Smooth(0.12f, 0.5f, 0.55f * s.Fine + 0.4f * s.Grain + 0.25f * s.Curv + 0.5f * s.Broad) * 0.38f);
        return Mul(g, 1f + 0.07f * s.Fine);
    }

    static C3 GreenTrees(in Spot s)
    {
        C3 broad = L(new(62, 84, 46), new(78, 96, 52), M.Clamp01(0.5f + 1.5f * s.Mid + s.Hue));
        C3 fir = L(new(40, 60, 50), new(56, 76, 58), M.Clamp01(0.5f + 1.5f * s.Mid));
        return L(broad, fir, M.Clamp01(s.Cool * 0.9f + M.Smooth(300f, 1300f, s.Z) * 0.8f + 1.1f * s.Hue));
    }

    static C3 SteppeLand(Noise nz, in Spot s)
    {
        C3 g = L(new(163, 148, 74), new(191, 170, 92), M.Clamp01(0.5f + 1.8f * s.Hue));                           // yellow-olive grass
        g = L(g, new(146, 138, 66), M.Smooth(-0.1f, 0.4f, s.Broad + 0.25f * s.Curv + 0.2f * s.Mid) * 0.7f);       // greener grass
        g = L(g, new(178, 146, 84), M.Smooth(0.2f, 0.55f, s.Mid - s.Hue * 0.5f) * 0.3f);                          // bare earth
        // scrub in speckles, thicker in the hollows
        float scrub = M.Smooth(0.10f, 0.40f, s.Grain * 0.5f + s.Fine * 0.6f + 0.18f * s.Curv + 0.25f * s.Broad);
        g = L(g, new(114, 108, 52), scrub * 0.4f);
        g = L(g, new(104, 124, 58), M.Smooth(0.15f, 0.9f, s.Valley + 0.25f * s.Fine) * 0.7f);                      // the green ribbon
        return L(g, new(88, 114, 52), s.River * 0.7f);
    }

    static C3 DesertLand(Noise nz, in Spot s, ref float sand, out float salt)
    {
        C3 g = L(new(226, 196, 128), new(214, 180, 112), M.Clamp01(0.5f + 1.6f * s.Hue));              // gravel plains
        g = L(g, new(226, 206, 160), M.Smooth(0.05f, 0.5f, s.Streak + 0.4f * s.Mid) * 0.5f);          // blown pale sand
        // stony plateaus: red-brown and pale beds, edges follow the ground
        float edge = 0.55f * (s.Plateau - 0.6f) - 0.35f * s.Broad + 0.22f * s.Mid + 0.16f * s.Fine - 0.06f * s.Curv + M.Smooth(0.03f, 0.12f, s.Slope) * 0.4f;
        float stone = M.Smooth(0.13f, 0.18f, edge);
        float bed = nz.Fbm(s.X / 40f + s.Z / 45f, s.Y / 40f, 3);
        C3 st = L(new(212, 172, 108), new(222, 190, 130), M.Clamp01(0.5f + 1.4f * bed));
        st = L(st, new(190, 146, 92), M.Smooth(0.1f, 0.5f, -bed + 0.4f * s.Fine) * 0.55f);
        g = L(g, st, stone * 0.72f);
        g = L(g, new(166, 122, 78), M.Smooth(0.10f, 0.145f, edge) * M.Smooth(0.20f, 0.155f, edge) * 0.4f);    // the scarp round a plateau
        // dry valleys: pale threads with a trace of scrub
        float wadi = Crack(nz, s.X + 900f, s.Y, 75f, 0.028f + 0.012f * s.Fine) * (1f - sand);
        g = L(g, new(228, 212, 172), wadi * 0.38f * M.Smooth(-0.2f, 0.25f, s.Mid));
        g = L(g, new(150, 142, 92), MathF.Max(s.River * 0.8f, s.Valley * 0.45f) * M.Smooth(-0.2f, 0.4f, s.Fine + 0.3f * s.Grain));
        // salt pans: a few pale flats in level basins
        salt = 0;
        {
            const float cell = 210f;
            int gx = (int)MathF.Floor(s.X / cell), gy = (int)MathF.Floor(s.Y / cell);
            for (int j = gy - 1; j <= gy + 1; j++) for (int i = gx - 1; i <= gx + 1; i++)
            {
                if (nz.Rand(i * 7 + 3, j * 5 - 11) > 0.16f) continue;
                float px = (i + nz.Rand(i, j + 77)) * cell, py = (j + nz.Rand(i + 55, j)) * cell, rad = 9f + 20f * nz.Rand(i - 9, j + 31);
                float d = MathF.Sqrt((s.X - px) * (s.X - px) * 0.45f + (s.Y - py) * (s.Y - py) * 1.6f) + 34f * s.Mid + 12f * s.Fine;
                float pan = M.Smooth(rad + 7f, rad - 9f, d);
                float flat = M.Smooth(0.03f, 0.01f, s.Slope) * M.Smooth(9f, 4f, s.Rough) * M.Smooth(-5f, 15f, s.Basin) * M.Smooth(12f, 30f, s.Sdf) * (1f - s.Dunes) * (1f - s.Plateau);
                salt = MathF.Max(salt, pan * flat);
            }
        }
        // sand seas and thin sheets of sand: golden, paler and redder in turn (the crests are in the relief)
        if (sand > 0)
        {
            float big = nz.Fbm((s.X + s.Y) / 55f, (s.Y - s.X) / 130f + 4f, 3);
            C3 du = L(new(233, 200, 128), new(219, 176, 100), M.Clamp01(0.5f + 1.6f * s.Hue + 0.5f * big));
            du = Mul(du, 1f + 0.07f * big - 0.05f * s.Curv);
            g = L(g, du, M.Smooth(0f, 0.75f, sand) * (1f - salt));
        }
        g = L(g, L(new(234, 218, 180), new(220, 198, 154), M.Clamp01(0.5f + 1.6f * s.Fine)), salt * 0.75f);
        sand *= 1f - salt;
        return Mul(g, 1f + 0.035f * s.Fine - 0.05f * s.Curv);
    }

    static C3 DarkLandGround(Noise nz, in Spot s)
    {
        // bare dark red-brown earth on the islets and along the shore, black mud under the dead woods inland
        float inland = M.Smooth(12f, 40f, s.Sdf + 20f * s.Mid + 6f * s.Fine);
        C3 g = L(new(74, 42, 32), new(52, 31, 25), M.Clamp01(0.5f + 1.6f * s.Hue + 0.4f * s.Mid));
        g = L(g, L(new(32, 29, 28), new(46, 41, 38), M.Clamp01(0.5f + 1.6f * s.Hue)), inland * 0.9f);
        float zone = nz.Fbm(s.X / 95f + 300f, s.Y / 95f, 5), zone2 = nz.Fbm(s.X / 70f, s.Y / 70f + 300f, 5);
        g = L(g, new(58, 52, 36), M.Smooth(0.18f, 0.40f, zone + 0.2f * s.Fine) * 0.3f);                    // a little sick moss
        g = L(g, new(108, 86, 72), M.Smooth(0.16f, 0.38f, zone2 + 0.25f * s.Fine - 0.12f * s.Curv) * 0.45f);   // pale crusts of ash
        g = Mul(g, 1f + 0.20f * s.Fine + 0.08f * s.Grain - 0.20f * s.Curv);
        // the cracks between the slabs hold tar and black water
        return L(g, new(17, 16, 17), M.Smooth(0.25f, 0.75f, s.Curv + 0.2f * s.Fine) * 0.8f);
    }

    static C3 CraterLand(Noise nz, in Spot s, Landmark c, out float snow)
    {
        float dx = c == null ? 300f : s.X - c.X, dy = c == null ? 0f : s.Y - c.Y, d = MathF.Sqrt(dx * dx + dy * dy) + 1e-3f;
        float ring = c?.RingRadius ?? 50f, rim = c?.RimRadius ?? 150f;
        // gullies and flows run down from the rim
        float a = MathF.Atan2(dy, dx), ca = dx / d, sa = dy / d;
        float flow = nz.Fbm(ca * 7f + s.Fine * 0.35f + d / 190f, sa * 7f + s.Mid * 0.4f, 4);
        flow = M.Lerp(0.8f * s.Fine + 0.6f * s.Mid, flow, M.Smooth(ring * 0.5f, ring * 1.1f, d));      // no star on the middle island
        C3 g = L(new(82, 72, 69), new(62, 56, 56), M.Clamp01(0.5f + 1.6f * flow));
        g = L(g, new(118, 84, 67), M.Smooth(0.05f, 0.4f, flow + 0.35f * s.Mid) * 0.6f);                 // rust
        g = L(g, new(168, 160, 150), M.Smooth(0.02f, 0.4f, -flow + 0.5f * s.Streak + 0.2f * s.Fine) * 0.65f);   // pale ash
        g = L(g, new(108, 104, 84), M.Smooth(rim * 1.05f, rim * 1.9f, d + 40f * s.Mid) * 0.55f);       // poor moss on the outer shores
        // snow by height: it lies in the gullies and on the shaded side, and slides off the walls
        float isle = M.Smooth(ring * 0.9f, ring * 0.6f, d);
        snow = M.Smooth(0.30f, 0.62f, (s.Z - 350f) / 2600f + 0.42f * s.Curv - 0.30f * s.Light + 0.22f * s.Fine + 0.10f * s.Mid - 0.15f * isle)
               * M.Smooth(300f, 800f, s.Z + 250f * s.Fine) * (1f - 0.8f * M.Smooth(0.30f, 0.55f, s.Slope));
        return L(g, L(new(238, 241, 245), new(204, 214, 227), M.Clamp01(0.2f + 0.7f * s.Curv)), snow * 0.92f);
    }

    /// <summary>1 on the lines of a crooked net (cell size in km), 0 between them.</summary>
    static float Crack(Noise nz, float x, float y, float size, float width)
    {
        float wx = x / size + 0.55f * nz.Fbm(x / size * 1.7f, y / size * 1.7f, 2), wy = y / size + 0.55f * nz.Fbm(x / size * 1.7f + 31f, y / size * 1.7f, 2);
        int cx = (int)MathF.Floor(wx), cy = (int)MathF.Floor(wy);
        float d1 = 9f, d2 = 9f;
        for (int j = cy - 1; j <= cy + 1; j++) for (int i = cx - 1; i <= cx + 1; i++)
        {
            float px = i + nz.Rand(i, j) - wx, py = j + nz.Rand(i + 1777, j) - wy, d = px * px + py * py;
            if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) d2 = d;
        }
        return M.Smooth(width * 2f, width * 0.4f, MathF.Sqrt(d2) - MathF.Sqrt(d1));
    }

    // ==================================================================== shore, seabed

    /// <summary>Paints beaches of changing width and sand, or bare rock where the coast is a cliff. Returns the beach cover.</summary>
    static float Shore(Noise nz, in Spot s, Span<float> rw, float cliff, C3 rl, C3 rd, ref C3 col)
    {
        if (s.Sdf > 14f) return 0;
        float along = nz.Fbm(s.X / 45f + 200f, s.Y / 45f, 3);
        float dryness = rw[RDesert] + 0.4f * rw[RSteppe];
        float width = 0.7f + 3.2f * M.Smooth(-0.15f, 0.45f, along) + 1.6f * dryness;
        float black = M.Clamp01(rw[RAsh] + rw[RCrater] + rw[RDark]);
        C3 sand = L(new(214, 203, 170), new(226, 219, 198), M.Smooth(0.1f, 0.5f, s.Hue + 0.3f));       // white to cream
        sand = L(sand, new(178, 174, 162), M.Clamp01(s.Cool * 0.8f + rw[RSnow] + rw[RIsles]));         // grey shingle in the north
        sand = L(sand, new(230, 205, 150), M.Clamp01(dryness));
        sand = L(sand, new(50, 47, 48), black);
        sand = L(sand, new(60, 35, 28), rw[RDark]);
        float rocky = M.Clamp01(cliff + M.Smooth(0.10f, 0.35f, -along) * 0.6f * (1f - dryness));
        float beach = M.Smooth(width, width * 0.45f, s.Sdf + 0.5f * s.Fine) * M.Smooth(45f, 14f, s.Z) * M.Smooth(0.09f, 0.03f, s.Slope) * (1f - rocky);
        beach *= M.Smooth(0.18f, 0.38f, s.Open);          // no beaches up the river mouths: grass and mud down to the water
        // salt-bleached grass behind the beach
        col = L(col, L(sand, col, 0.55f), M.Smooth(9f, 1f, s.Sdf + 3f * s.Fine) * M.Smooth(0.18f, 0.38f, s.Open) * 0.35f * (1f - rocky) * (1f - black) * (1f - rw[RSnow]));
        col = L(col, sand, beach * 0.92f);
        float face = rocky * M.Smooth(2.6f + 3f * cliff, 0.8f, s.Sdf + 0.8f * s.Fine);
        col = L(col, L(rl, rd, M.Clamp01(0.5f + 1.3f * s.Fine + 0.4f * s.Grain)), face * 0.8f);
        return beach;
    }

    static C3 Seabed(Noise nz, Grid[] mix, int x, int y, float depth, bool lake)
    {
        if (depth > 900f) return new(38, 56, 72);
        float south = M.Smooth(1500f, 3000f, y + 150f * nz.Perlin(x / 260f, y / 260f));
        C3 shallow = L(new(128, 146, 142), new(166, 198, 178), south), mid = L(new(74, 98, 106), new(72, 132, 136), south);
        float bx = x / 8f, by = y / 8f;
        float black = M.Clamp01(mix[RAsh].Bilinear(bx, by) + mix[RCrater].Bilinear(bx, by) + mix[RDark].Bilinear(bx, by));
        shallow = L(shallow, new(84, 96, 98), black * 0.8f); mid = L(mid, new(52, 68, 78), black * 0.7f);
        if (lake) { shallow = L(shallow, new(120, 138, 120), 0.6f); mid = L(mid, new(58, 90, 94), 0.6f); }
        if (lake) { float dark = mix[RDark].Bilinear(bx, by); shallow = L(shallow, new(52, 48, 38), dark); mid = L(mid, new(26, 26, 24), dark); }     // murky
        // sand banks and weed meadows on the shelf
        float weed = nz.Fbm(x / 21f, y / 21f, 4);
        C3 c = L(shallow, mid, M.Smooth(4f, 70f, depth * (1f + 0.5f * weed)));
        c = L(c, L(mid, new(52, 86, 78), 0.5f), M.Smooth(0.05f, 0.4f, weed) * M.Smooth(90f, 25f, depth) * 0.45f);
        return L(c, new(38, 56, 72), M.Smooth(70f, 900f, depth));
    }

    /// <summary>
    /// Water texels next to land take the land colour, so bilinear filtering never puts a blocky fringe
    /// on the land side; the shader draws the true (smooth) shore from the distance field.
    /// </summary>
    static void BleedShore(byte[] albedo, Grid h, Coast coast)
    {
        int W = Cfg.W, H = Cfg.H;
        var step = new byte[W * H];                      // 1 = land, 2.. = filled in pass n
        for (int i = 0; i < step.Length; i++) step[i] = (byte)(h.D[i] < 0 || coast.Lake[i] != 0 ? 0 : 1);
        for (int pass = 1; pass <= 4; pass++)
        {
            int p = pass;
            Parallel.For(1, H - 1, y =>
            {
                for (int x = 1; x < W - 1; x++)
                {
                    int i = y * W + x;
                    float sdf = coast.Sdf.D[i];
                    if (step[i] != 0 || sdf < -4.2f) continue;
                    int r = 0, g = 0, b = 0, n = 0;
                    for (int dy = -W; dy <= W; dy += W)
                        for (int j = i + dy - 1; j <= i + dy + 1; j++)
                        {
                            byte sj = step[j];
                            if (sj == 0 || sj > p) continue;
                            r += albedo[j * 3]; g += albedo[j * 3 + 1]; b += albedo[j * 3 + 2]; n++;
                        }
                    if (n == 0) continue;
                    // fades back to the seabed by distance, so the filled rim is round and never a block
                    float t = coast.Lake[i] != 0 ? 1f : M.Smooth(-4.2f, -1.8f, sdf);
                    void Put(int k, int sum) => albedo[k] = (byte)(albedo[k] + (sum / (float)n - albedo[k]) * t);
                    Put(i * 3, r); Put(i * 3 + 1, g); Put(i * 3 + 2, b);
                    step[i] = (byte)(p + 1);
                }
            });
        }
    }

    static Biome Classify(in Spot s, Span<float> rw, float thaw, float forest, float rock, float snow, float sand, float salt, float wet, float beach, float oasis)
    {
        int best = RTemp;
        for (int r = 1; r < rw.Length; r++) if (rw[r] > rw[best]) best = r;
        if (beach > 0.5f) return Biome.Beach;
        if (oasis > 0.4f) return Biome.Oasis;
        bool wood = forest > 0.45f;
        if (rock > 0.55f && !wood)
        {
            if (best is RCrater or RAsh) return Biome.VolcanicRock;
            if (snow > 0.6f) return Biome.Glacier;
            return best is RTemp or RSnow or RIsles || s.Z > 1800f ? Biome.Alpine : Biome.BareRock;
        }
        if (wet > 0.5f && !wood) return Biome.Wetland;
        switch (best)
        {
            case RSnow: return wood ? Biome.SnowForest : snow > 0.5f ? Biome.Glacier : Biome.Tundra;
            case RIsles: return wood ? Biome.BorealForest : Biome.Tundra;
            case RAsh: return s.Lava > 0.5f ? Biome.VolcanicRock : wood ? Biome.BurntForest : Biome.Ashland;
            case RSteppe: return wood ? Biome.Savanna : Biome.Steppe;
            case RDesert: return salt > 0.5f ? Biome.SaltPan : sand > 0.5f ? Biome.SandSea : wood ? Biome.Savanna : Biome.Desert;
            case RDark: return wood ? Biome.DeadForest : Biome.Blackland;
            case RCrater: return snow > 0.6f ? Biome.Glacier : Biome.VolcanicRock;
        }
        if (wood) return s.Cool > 0.55f || s.Z > 1100f || thaw > 0.4f ? Biome.BorealForest : Biome.TemperateForest;
        return s.Z > 700f || thaw > 0.4f || s.Hue < -0.28f && s.Valley < 0.2f ? Biome.Moor : Biome.Grassland;
    }
}
