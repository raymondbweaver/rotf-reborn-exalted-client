using System;
using System.Collections.Generic;
using RotfReborn.Data;

/// <summary>AnimatedChar.loadDir and imageFromAngle word for word on small pictures, to hold CharSheet's drawn out frames against.</summary>
sealed class AirChar
{
    static readonly int[][] SecToDirs = { new[] { 1, 3, 2 }, new[] { 3, 1, 2 }, new[] { 3, 0, 2 }, new[] { 0, 3, 2 }, new[] { 0, 2 }, new[] { 2, 0 }, new[] { 2, 1 }, new[] { 1, 2 } };
    readonly Dictionary<int, Dictionary<int, List<Pixels>>> dict = new Dictionary<int, Dictionary<int, List<Pixels>>>();
    readonly int w, h;

    public AirChar(Pixels block, int w, int h, int firstDir)
    {
        this.w = w; this.h = h; var images = new List<Pixels>();
        for (int y = 0; y < block.H / h; y++) for (int x = 0; x < block.W / w; x++) images.Add(Cut(block, x * w, y * h, w, h));
        if (firstDir == 0)
        {
            dict[0] = LoadDir(0, false, false, images); dict[1] = LoadDir(0, true, false, images);
            if (images.Count >= 14) { dict[2] = LoadDir(7, false, true, images); if (images.Count >= 21) dict[3] = LoadDir(14, false, true, images); }
        }
        else
        {
            dict[2] = LoadDir(0, false, true, images);
            if (images.Count >= 14) { dict[0] = LoadDir(7, false, false, images); dict[1] = LoadDir(7, true, false, images); if (images.Count >= 21) dict[3] = LoadDir(14, false, true, images); }
        }
    }

    public Pixels FromAngle(double angle, int action, double p)
    {
        while (angle > Math.PI) angle -= 2 * Math.PI; while (angle < -Math.PI) angle += 2 * Math.PI;
        var dirs = SecToDirs[(int)(angle / 0.7853981633974483 + 4) % 8];
        if (!dict.TryGetValue(dirs[0], out var d) && !dict.TryGetValue(dirs[1], out d)) d = dict[dirs[2]];
        var v = d[action]; return v[(int)(Math.Max(0, Math.Min(0.99999, p)) * v.Count)];
    }

    static bool Empty(Pixels p) { foreach (uint c in p.P) if (c >> 24 != 0) return false; return true; }
    public static Pixels Cut(Pixels p, int x, int y, int w, int h) { var r = new Pixels(w, h); for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) r.P[j * w + i] = p.At(x + i, y + j); return r; }
    static Pixels Mirror(Pixels p, int width = 0) { if (width == 0) width = p.W; var r = new Pixels(p.W, p.H); for (int x = 0; x < width; x++) for (int y = 0; y < p.H; y++) r.P[y * p.W + width - x - 1] = p.At(x, y); return r; }

    Dictionary<int, List<Pixels>> LoadDir(int offset, bool mirror, bool sym, List<Pixels> images)
    {
        Pixels stand = images[offset], walk1 = images[offset + 1], walk2 = images[offset + 2], attack1 = images[offset + 4], attack2 = images[offset + 5], reach = images[offset + 6];
        if (Empty(walk2)) walk2 = null; if (Empty(attack1)) attack1 = null; if (Empty(attack2)) attack2 = null;
        if (attack2 != null && !Empty(reach))
        {
            var wide = new Pixels(w * 3, h);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { wide.P[y * wide.W + w + x] = attack2.At(x, y); wide.P[y * wide.W + 2 * w + x] = reach.At(x, y); }
            attack2 = wide;
        }
        Pixels M(Pixels p) => mirror ? Mirror(p) : p;
        var walk = new List<Pixels> { M(walk1) };
        if (walk2 != null) walk.Add(M(walk2)); else if (sym) walk.Add(mirror ? walk1 : Mirror(walk1, 7)); else walk.Add(M(stand));
        var attack = walk;
        if (attack1 != null || attack2 != null) { attack = new List<Pixels>(); if (attack1 != null) attack.Add(M(attack1)); if (attack2 != null) attack.Add(M(attack2)); }
        return new Dictionary<int, List<Pixels>> { [0] = new List<Pixels> { M(stand) }, [1] = walk, [2] = attack };
    }
}
