namespace WorldMap
{
    /// <summary>Biome ids baked by the world generator (Tools/WorldGen/Bake.cs). Keep in sync.</summary>
    public enum Biome : byte
    {
        Ocean = 0, Lake = 1, Glacier = 2, Tundra = 3, BorealForest = 4, TemperateForest = 5, TemperateRainforest = 6,
        Grassland = 7, Steppe = 8, Mediterranean = 9, Desert = 10, SubtropicalForest = 11, Savanna = 12, Wetland = 13,
        Alpine = 14, Beach = 15, Ashland = 16, BurntForest = 17, Blackland = 18, DeadForest = 19, VolcanicRock = 20,
        Oasis = 21, SaltPan = 22, SandSea = 23, Moor = 24, SnowForest = 25, BareRock = 26
    }

    public static class BiomeInfo
    {
        public static string Name(Biome b) => b switch
        {
            Biome.Ocean => "Ocean",
            Biome.Lake => "Lake",
            Biome.Glacier => "Glacier / permanent snow",
            Biome.Tundra => "Tundra",
            Biome.BorealForest => "Boreal forest (taiga)",
            Biome.TemperateForest => "Temperate forest",
            Biome.TemperateRainforest => "Temperate rainforest",
            Biome.Grassland => "Grassland",
            Biome.Steppe => "Steppe",
            Biome.Mediterranean => "Mediterranean scrub & woodland",
            Biome.Desert => "Desert",
            Biome.SubtropicalForest => "Subtropical forest",
            Biome.Savanna => "Dry open woodland",
            Biome.Wetland => "Wetland / marsh",
            Biome.Alpine => "Alpine",
            Biome.Beach => "Coast / beach",
            Biome.Ashland => "Ashland",
            Biome.BurntForest => "Burnt forest",
            Biome.Blackland => "Blackland",
            Biome.DeadForest => "Dead forest",
            Biome.VolcanicRock => "Volcanic rock",
            Biome.Oasis => "Oasis",
            Biome.SaltPan => "Salt pan",
            Biome.SandSea => "Sand sea (dunes)",
            Biome.Moor => "Moor / upland heath",
            Biome.SnowForest => "Snowy spruce forest",
            Biome.BareRock => "Bare rock",
            _ => "Unknown"
        };
    }
}
