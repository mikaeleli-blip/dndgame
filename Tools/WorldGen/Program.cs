using WorldGen;

// dotnet run -c Release -- --source source --out out --stage all | world | colour | parchment
//   world:     coast, relief, climate, rivers, lakes → out/StreamingAssets and out/cache
//   colour:    from the cache: albedo, splat, biomes        parchment: from the cache: the hand-drawn map
//   --cache d  reads the finished world from another folder (colour and parchment only)
string source = "source", outDir = "out", stage = "all", cache = null, macroDir = null;
int seed = 1;
for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--source": source = args[++i]; break;
        case "--out": outDir = args[++i]; break;
        case "--seed": seed = int.Parse(args[++i]); break;
        case "--stage": stage = args[++i]; break;
        case "--macro": macroDir = args[++i]; break;
        case "--cache": cache = args[++i]; break;
    }
}
Directory.CreateDirectory(outDir);
cache ??= Path.Combine(outDir, "cache");
Log.Info($"WorldGen: source={source} out={outDir} seed={seed} stage={stage}");

var layers = Layers.Load(source);
World world;
if (stage is "all" or "world")
{
    var src = SourceMap.FromMask(Path.Combine(source, "land.png"));
    var coast = Coast.Build(src, seed, layers);
    DrawnRivers.OpenMouths(layers, coast);
    // --macro d: take the macro relief of an earlier run (quick, while working on climate and rivers)
    var (macro, lands) = macroDir == null ? Relief.Macro(coast, layers, seed)
        : (IO.ReadFloats(Path.Combine(macroDir, "macro.f32"), 4096, 2048), Lands.Build(layers, coast, seed));
    Debug.Hillshade(Path.Combine(outDir, "debug_macro.png"), macro, 2f);
    world = World.Build(src, coast, macro, seed, outDir, lands);
    world.Export(outDir, seed);
    world.Save(cache);
    Debug.Hillshade(Path.Combine(outDir, "debug_height.png"), world.Height.Downsample(2), 2f, 1.5f);
}
else world = World.Load(cache, layers);
if (stage is "all" or "colour") Bake.Run(world, outDir, seed);
if (stage is "all" or "parchment") Bake.Parchment(world, outDir, seed);
Log.Info("Done.");
