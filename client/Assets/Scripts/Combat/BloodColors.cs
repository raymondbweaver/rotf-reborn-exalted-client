using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace RotfReborn.Combat
{
    /// <summary>BloodComposition: the colours an object or shot breaks into, taken from its picture. Made once per type.</summary>
    public sealed class BloodColors
    {
        private static readonly uint[] None = new uint[0];
        private readonly Dictionary<int, uint[]> byType = new Dictionary<int, uint[]>(), byShot = new Dictionary<int, uint[]>();
        private readonly ISprites sprites; private readonly Random random;
        public BloodColors(ISprites sprites, Random random) { this.sprites = sprites; this.random = random; }

        /// <summary>getBloodComposition: every pixel's place, filled with BloodColor by BloodProb, else with any pixel's colour.</summary>
        public uint[] Of(Entity e)
        {
            if (byType.TryGetValue(e.Type, out var c)) return c;
            uint[] pixels = Pixels(e.Def, e.Id); if (pixels == null) return None;
            c = new uint[pixels.Length];
            for (int i = 0; i < c.Length; i++) c[i] = random.NextDouble() < (e.Def.BloodProb) ? (uint)e.Def.BloodColor : pixels[(int)(pixels.Length * random.NextDouble())];
            return byType[e.Type] = c;
        }

        /// <summary>getColors: a shot's own pixels.</summary>
        public uint[] OfShot(ObjectDef def)
        {
            if (def == null) return None;
            if (byShot.TryGetValue(def.Type, out var c)) return c;
            c = Pixels(def, 0); if (c == null) return None;
            return byShot[def.Type] = c;
        }

        private uint[] Pixels(ObjectDef def, int seed)
        {
            if (def == null || sprites == null) return null;
            SpriteRef s = sprites.Of(def, seed);
            if (!s.Valid || !s.Texture.isReadable) return null;
            int tw = s.Texture.width, th = s.Texture.height;
            int x0 = Mathf.RoundToInt(s.Uv.x * tw), y0 = Mathf.RoundToInt(s.Uv.y * th), w = Mathf.RoundToInt(s.Uv.width * tw), h = Mathf.RoundToInt(s.Uv.height * th);
            var list = new List<uint>(w * h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++) { Color32 c = s.Texture.GetPixel(x0 + x, y0 + y); if (c.a > 0) list.Add((uint)(c.r << 16 | c.g << 8 | c.b)); }
            return list.ToArray();
        }
    }
}
