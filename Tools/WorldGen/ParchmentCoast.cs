namespace WorldGen;

public static partial class Bake
{
    const int SmallestIsle = 420, SmallestPool = 260;        // km²: anything less is left off the paper map

    /// <summary>
    /// The coastline a map maker would draw: notches, skerries and sand bars smoothed away, islands and lakes of some size kept.
    /// Returns km to that line, + on dry land, - in sea and lakes. Everything on the paper map is drawn from this one line.
    /// </summary>
    static Grid PaperCoast(World w)
    {
        int W = Cfg.W, H = Cfg.H;
        var dry = new bool[W * H];
        for (int i = 0; i < dry.Length; i++) dry[i] = w.Coast.Land[i] != 0 && w.Coast.Lake[i] == 0;
        var fine = new Grid(W / 8, H / 8);                    // 1 where little things stand that a broad brush would lose
        DropSpecks(dry, fine);
        foreach (var m in w.Layers.Landmarks)
            if (m.Kind == "volcano-crater")
                for (int y = 0; y < fine.H; y++) for (int x = 0; x < fine.W; x++)
                    if (MathF.Abs(x * 8 - m.X) < 190 && MathF.Abs(y * 8 - m.Y) < 110) fine[x, y] = 1;
        fine = fine.Blur(2, 1); for (int i = 0; i < fine.D.Length; i++) fine.D[i] = M.Clamp01(fine.D[i] * 6f);
        fine = fine.Blur(1, 2);

        var d = Edt.Signed(dry, W, H);
        Parallel.For(0, H, y => { for (int i = y * W; i < (y + 1) * W; i++) d.D[i] = Math.Clamp(d.D[i], -14f, 14f); });
        var light = d.Blur(2, 2); var broad = d.GaussBlur(6.5f);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int i = y * W + x; float k = fine.Bilinear((x + 0.5f) / 8f, (y + 0.5f) / 8f);
                dry[i] = broad.D[i] + (light.D[i] - broad.D[i]) * k > 0;
            }
        });
        NoSlivers(dry, false); NoSlivers(dry, true);
        DropSpecks(dry, null);                                // what was pinched off by the smoothing
        return Edt.Signed(dry, W, H).Blur(1, 2);
    }

    /// <summary>Closes creeks (or cuts off spits) narrower than about 9 km: two ink lines that close would run into one blot.</summary>
    static void NoSlivers(bool[] dry, bool land)
    {
        const float R = 4.5f;
        var d = Edt.Signed(dry, Cfg.W, Cfg.H); var core = new bool[dry.Length];
        for (int i = 0; i < core.Length; i++) core[i] = land ? d.D[i] > R : d.D[i] < -R;
        d = Edt.DistanceTo(core, Cfg.W, Cfg.H);
        for (int i = 0; i < core.Length; i++) if (dry[i] == land && d.D[i] > R + 1.5f) dry[i] = !land;
    }

    /// <summary>Turns islets and ponds below the smallest size into their surroundings; marks the small ones that stay.</summary>
    static void DropSpecks(bool[] dry, Grid fine)
    {
        int W = Cfg.W, H = Cfg.H;
        var seen = new bool[W * H]; var list = new List<int>(1 << 20);
        for (int s = 0; s < dry.Length; s++)
        {
            if (seen[s]) continue;
            bool land = dry[s]; int rim = 0; list.Clear(); list.Add(s); seen[s] = true;
            for (int k = 0; k < list.Count; k++)
            {
                int c = list[k], x = c % W; bool edge = false;
                void Go(int n) { if (dry[n] != land) { edge = true; return; } if (!seen[n] && dry[n] == land) { seen[n] = true; list.Add(n); } }
                if (x > 0) Go(c - 1); if (x < W - 1) Go(c + 1); if (c >= W) Go(c - W); if (c < W * (H - 1)) Go(c + W);
                if (edge) rim++;
            }
            if (list.Count < (land ? SmallestIsle : SmallestPool)) foreach (int c in list) dry[c] = !land;
            else if (list.Count < 5000 && list.Count < 4.2f * rim) foreach (int c in list) dry[c] = !land;      // a mere sliver: it would only be a blot of ink
            else if (fine != null && list.Count < 5000) foreach (int c in list) fine[c % W / 8, c / W / 8] = 1;
        }
    }
}
