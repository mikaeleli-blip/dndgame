namespace WorldGen;

/// <summary>What the ground of each land is like: soft region weights with wandering borders, and where plateaus, sand seas and lava lie.</summary>
public sealed class Lands
{
    public const int W = 1024, H = 512;        // 8 km cells
    readonly Grid[] w = new Grid[Layers.Regions];
    public Grid Plateau, Erg, Uplands, Ranges; // 0..1 (Ranges: the uplift field of the mountains, 2048 x 1024)
    public Layers Layers;

    public float At(Region r, float x, float y) => w[(int)r].Bilinear(x / 8f, y / 8f);
    public static float On(Grid g, float x, float y) => g.Bilinear(x * g.W / Cfg.W, y * g.H / Cfg.H);
    /// <summary>How far the land is shaped by drought instead of rain.</summary>
    public float Arid(float x, float y) => At(Region.Desert, x, y) + 0.45f * At(Region.Steppe, x, y);

    /// <summary>In the desert some of the drawn hill symbols are dune fields, the others rock.</summary>
    public static bool DuneHill(Layers l, float x, float y) => l.At(Region.Desert, x, y) > 0.5f && (int)(x / 420f) % 2 == 1;

    public static Lands Build(Layers l, Coast coast, int seed)
    {
        var o = new Lands { Layers = l, Ranges = WorldGen.Ranges.Build(l, seed), Plateau = new Grid(W, H), Erg = new Grid(W, H), Uplands = new Grid(W, H) };
        var nz = new Noise(seed + 71);
        for (int r = 1; r < Layers.Regions; r++) o.w[r] = new Grid(W, H);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                float X = (x + 0.5f) * 8f, Y = (y + 0.5f) * 8f;
                float qx = X + 60f * nz.Fbm(X / 210f, Y / 210f, 4), qy = Y + 60f * nz.Fbm(X / 210f + 31f, Y / 210f - 47f, 4);
                for (int r = 1; r < Layers.Regions; r++) o.w[r][x, y] = l.At((Region)r, qx, qy);
            }
        });
        var near = o.Ranges.Resample(W, H).GaussBlur(4f);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                float X = (x + 0.5f) * 8f, Y = (y + 0.5f) * 8f, sdf = coast.Sdf.Bilinear(X, Y);
                float des = o.At(Region.Desert, X, Y), st = o.At(Region.Steppe, X, Y), mt = near[x, y];
                float dunes = 0, rock = 0, oasis = 0;
                foreach (var (hx, hy) in l.Hills)
                {
                    if (l.At(Region.Desert, hx, hy) < 0.5f) continue;
                    float d2 = (X - hx) * (X - hx) / (85f * 85f) + (Y - hy) * (Y - hy) / (60f * 60f);
                    if (DuneHill(l, hx, hy)) dunes = MathF.Max(dunes, MathF.Exp(-d2)); else rock = MathF.Max(rock, MathF.Exp(-d2));
                }
                foreach (var m in l.Landmarks) if (m.Kind == "oasis") oasis = MathF.Max(oasis, MathF.Exp(-((X - m.X) * (X - m.X) + (Y - m.Y) * (Y - m.Y)) / (2 * 55f * 55f)));
                // rock plateaus and sand seas take turns; sand lies away from the mountains and the sea
                float n = nz.Fbm(X / 620f + 3f, Y / 400f - 6f, 4) + 0.35f * rock - 0.42f * dunes + 1.1f * mt - 0.25f * oasis;
                o.Plateau[x, y] = M.Smooth(0.02f, 0.20f, n) * M.Clamp01(des + 0.75f * st * M.Smooth(-0.05f, 0.25f, n)) * M.Smooth(10f, 60f, sdf);
                o.Erg[x, y] = M.Smooth(0.03f, -0.10f, n) * M.Smooth(0.55f, 0.85f, des) * M.Smooth(14f, 60f, sdf) * (1f - M.Smooth(0.03f, 0.12f, mt)) * (1f - 0.8f * oasis);
                float green = o.At(Region.Temperate, X, Y) + 0.7f * st + 0.8f * o.At(Region.Snow, X, Y) + 0.8f * o.At(Region.TundraIsles, X, Y) + 1.1f * o.At(Region.Ash, X, Y) + 1.2f * o.At(Region.DarkLand, X, Y);
                o.Uplands[x, y] = M.Smooth(0.08f, 0.42f, nz.Fbm(X / 640f + 40f, Y / 640f - 13f, 4) + 0.10f - 0.22f * l.ForestAt(X, Y)) * green * M.Smooth(5f, 90f, sdf);
            }
        });
        return o;
    }
}
