using System;
using System.Collections.Generic;

namespace RotfReborn.Data
{
    /// <summary>A picture in memory (Flash's BitmapData): RGBA bytes per pixel (red lowest), the top row first.</summary>
    public sealed class Pixels
    {
        public readonly int W, H; public readonly uint[] P;
        public Pixels(int w, int h) { W = w; H = h; P = new uint[w * h]; }

        /// <summary>Null when it is no PNG this can read.</summary>
        public static Pixels FromPng(byte[] png)
        {
            var bytes = PngPixels.Decode(png, out int w, out int h);
            if (bytes == null) return null;
            var p = new Pixels(w, h); Buffer.BlockCopy(bytes, 0, p.P, 0, bytes.Length); return p;
        }

        public uint At(int x, int y) => x >= 0 && y >= 0 && x < W && y < H ? P[y * W + x] : 0;

        /// <summary>Copies a part of from here (copyPixels). mirror turns the first `mirror` columns over and leaves the rest clear, as BitmapUtil.mirror(image, width).</summary>
        public void Copy(Pixels from, int fx, int fy, int w, int h, int x, int y, int mirror = 0)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < (mirror > 0 ? mirror : w); i++)
                    P[(y + j) * W + x + (mirror > 0 ? mirror - 1 - i : i)] = from.At(fx + i, fy + j);
        }

        /// <summary>BitmapUtil.amountTransparent == 1.</summary>
        public bool Clear(int x, int y, int w, int h)
        {
            for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) if (At(i, j) >> 24 != 0) return false;
            return true;
        }

        /// <summary>BitmapUtil.mostCommonColor as 0xRRGGBB, 0 when all is clear. As there, only the top square of a picture taller than wide counts.</summary>
        public int CommonColor(int x, int y, int w, int h)
        {
            var count = new Dictionary<uint, int>();
            for (int i = 0; i < w; i++)
                for (int j = 0; j < Math.Min(w, h); j++)
                {
                    uint c = At(x + i, y + j); if (c >> 24 == 0) continue;
                    uint argb = c & 0xFF00FF00 | (c & 0xFF) << 16 | c >> 16 & 0xFF;
                    count.TryGetValue(argb, out int n); count[argb] = n + 1;
                }
            uint best = 0; int most = 0;
            foreach (var kv in count) if (kv.Value > most || kv.Value == most && kv.Key > best) { best = kv.Key; most = kv.Value; }
            return (int)(best & 0xFFFFFF);
        }
    }
}
