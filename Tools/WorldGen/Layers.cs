using System.Text.Json;

namespace WorldGen;

/// <summary>The painted lands of source/region.png. Ids are the pixel values.</summary>
public enum Region : byte { None = 0, Snow = 1, TundraIsles = 2, Ash = 3, Temperate = 4, Steppe = 5, Desert = 6, DarkLand = 7, CraterIsle = 8 }

public sealed class RangeLine { public string Id; public float Height = 1, Width = 1; public (float x, float y)[] Pts; }
public sealed class RiverLine { public string Id, From, To; public float Size = 1; public (float x, float y)[] Pts; }
public sealed class Landmark { public string Id, Kind; public float X, Y, RingRadius, RimRadius; }

/// <summary>What was traced from the drawing: lands, forests, mountain ranges, rivers, hills and landmarks. All in world km (y down = south).</summary>
public sealed class Layers
{
    public const float KmPerPx = 4096f / 1080f, OffsetX = (Cfg.W - 1920 * KmPerPx) / 2;
    public const int Regions = 9;
    /// <summary>4096 x 2048, 2 km cells. At sea the nearest land's region is filled in, so it can be read anywhere.</summary>
    public byte[] RegionId;
    public int W, H;
    /// <summary>Per region a soft 0..1 weight (they sum to 1), 1024 x 512, borders about 60 km wide. Warp the lookup to make borders wander.</summary>
    public Grid[] Weight = new Grid[Regions];
    /// <summary>0..1 how much forest was drawn, 4096 x 2048.</summary>
    public Grid Forest;
    public List<RangeLine> Ranges = new();
    public List<RiverLine> RiverLines = new();
    public List<(float x, float y)> Hills = new();
    public List<Landmark> Landmarks = new();

    public static Layers Load(string dir)
    {
        var l = new Layers();
        var (land, w, h) = PngReader.Read(Path.Combine(dir, "land.png"));
        var (reg, _, _) = PngReader.Read(Path.Combine(dir, "region.png"));
        var (fo, _, _) = PngReader.Read(Path.Combine(dir, "forest.png"));
        l.W = w; l.H = h;
        l.RegionId = new byte[w * h];
        l.Forest = new Grid(w, h);
        // regions on land only, then grown out over the sea (nearest wins, breadth first)
        var q = new Queue<int>();
        for (int i = 0; i < w * h; i++)
        {
            l.Forest.D[i] = fo[i * 4] / 255f;
            if (land[i * 4] < 128 || reg[i * 4] == 0) continue;
            l.RegionId[i] = reg[i * 4]; q.Enqueue(i);
        }
        while (q.Count > 0)
        {
            int c = q.Dequeue(), x = c % w, y = c / w;
            void Go(int n) { if (l.RegionId[n] == 0) { l.RegionId[n] = l.RegionId[c]; q.Enqueue(n); } }
            if (x > 0) Go(c - 1); if (x < w - 1) Go(c + 1); if (y > 0) Go(c - w); if (y < h - 1) Go(c + w);
        }
        var sum = new Grid(1024, 512);
        for (int r = 1; r < Regions; r++)
        {
            var g = new Grid(w, h);
            for (int i = 0; i < w * h; i++) g.D[i] = l.RegionId[i] == r ? 1 : 0;
            l.Weight[r] = g.Downsample(w / 1024).GaussBlur(3f);
            for (int i = 0; i < sum.D.Length; i++) sum.D[i] += l.Weight[r].D[i];
        }
        for (int r = 1; r < Regions; r++) for (int i = 0; i < sum.D.Length; i++) l.Weight[r].D[i] /= MathF.Max(1e-6f, sum.D[i]);

        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "features.json")));
        (float, float) P(JsonElement e) => (e[0].GetSingle() * KmPerPx + OffsetX, e[1].GetSingle() * KmPerPx);
        float F(JsonElement e, string n, float d) => e.TryGetProperty(n, out var v) ? v.GetSingle() : d;
        var root = doc.RootElement;
        foreach (var e in root.GetProperty("ranges").EnumerateArray())
            l.Ranges.Add(new RangeLine { Id = e.GetProperty("id").GetString(), Height = F(e, "height", 1), Width = F(e, "width", 1), Pts = e.GetProperty("pts").EnumerateArray().Select(P).ToArray() });
        foreach (var e in root.GetProperty("rivers").EnumerateArray())
            l.RiverLines.Add(new RiverLine { Id = e.GetProperty("id").GetString(), From = e.GetProperty("from").GetString(), To = e.GetProperty("to").GetString(), Size = F(e, "size", 1), Pts = e.GetProperty("pts").EnumerateArray().Select(P).ToArray() });
        foreach (var e in root.GetProperty("hills").EnumerateArray()) l.Hills.Add(P(e));
        foreach (var e in root.GetProperty("landmarks").EnumerateArray())
        {
            var (x, y) = P(e.GetProperty("at"));
            l.Landmarks.Add(new Landmark { Id = e.GetProperty("id").GetString(), Kind = e.GetProperty("kind").GetString(), X = x, Y = y, RingRadius = F(e, "ringRadius", 0) * KmPerPx, RimRadius = F(e, "rimRadius", 0) * KmPerPx });
        }
        Log.Info($"Layers: {l.Ranges.Count} ranges, {l.RiverLines.Count} rivers, {l.Hills.Count} hills, {l.Landmarks.Count} landmarks");
        return l;
    }

    /// <summary>Weight of a region at a point (km).</summary>
    public float At(Region r, float x, float y) => Weight[(int)r].Bilinear(x / 8f, y / 8f);
    public float ForestAt(float x, float y) => Forest.Bilinear(x * W / Cfg.W, y * H / Cfg.H);
}
