using System.Collections.Generic;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.Combat
{
    /// <summary>TextureRedrawer.redraw for the few pictures that are particles: enlarged, with the thin black outline and, for a colour, its glow. Each made once.</summary>
    public sealed class Outlined
    {
        private const int Margin = 12;
        private readonly Dictionary<(Texture2D, Rect, int, int), SpriteRef> made = new Dictionary<(Texture2D, Rect, int, int), SpriteRef>();
        private readonly Bitmap bitmap = new Bitmap();

        /// <summary>Draw the result at size 20: one texel is one unit of the stage.</summary>
        public SpriteRef Get(SpriteRef s, int size, int glow)
        {
            if (!s.Valid || !s.Texture.isReadable) return default;
            var key = (s.Texture, s.Uv, size, glow);
            if (made.TryGetValue(key, out var done)) return done;
            int w = (int)(5 * (size / 100.0) * s.Width), h = (int)(5 * (size / 100.0) * s.Height); if (w < 1 || h < 1) return made[key] = default;
            bitmap.Reset(w + 2 * Margin, h + 2 * Margin);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = s.Texture.GetPixel((int)((s.Uv.x + (x + 0.5f) / w * s.Uv.width) * s.Texture.width), (int)((s.Uv.y + (1 - (y + 0.5f) / h) * s.Uv.height) * s.Texture.height));
                    if (c.a > 0) bitmap.Put(x + Margin, y + Margin, c.r, c.g, c.b, c.a);
                }
            bitmap.Glow(0, 0.8f, 1.4f, 255);
            if (glow != 0) { bitmap.Glow(glow, 0.5f, 16, 3); bitmap.Glow(glow, 0.3f, 12, 2); }
            var pixels = new Color32[bitmap.W * bitmap.H];
            for (int y = 0; y < bitmap.H; y++) for (int x = 0; x < bitmap.W; x++) pixels[(bitmap.H - 1 - y) * bitmap.W + x] = bitmap.At(x, y);
            var t = new Texture2D(bitmap.W, bitmap.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Outlined" };
            t.SetPixels32(pixels); t.Apply();
            return made[key] = new SpriteRef { Texture = t, Uv = new Rect(0, 0, 1, 1), Width = bitmap.W, Height = bitmap.H };
        }
    }
}
