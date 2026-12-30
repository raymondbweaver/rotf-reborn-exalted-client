using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// The AIR client's embedded Myriad Pro Bold as outlines (StreamingAssets/Fonts, tools/extract_fonts.py), for text that lives in the world:
    /// names, damage numbers, speech balloons. Drawn at the screen's own resolution.
    /// </summary>
    public sealed class WorldFont
    {
        private sealed class Glyph { public float Advance; public short[][] Contours; }
        private readonly Dictionary<char, Glyph> glyphs = new Dictionary<char, Glyph>();
        private readonly VectorShape shape = new VectorShape();
        private float em = 20480, ascent = 15360, descent = 5120;
        public bool Loaded => glyphs.Count > 0;

        public void Load(string path)
        {
            if (!File.Exists(path)) { Debug.LogWarning("World text needs " + path); return; }
            using (var r = new BinaryReader(File.OpenRead(path)))
            {
                if (r.ReadInt32() != 0x544E4652) throw new InvalidDataException(path); // "RFNT"
                em = r.ReadInt32(); ascent = r.ReadInt32(); descent = r.ReadInt32(); r.ReadInt32();
                for (int n = r.ReadInt32(); n > 0; n--)
                {
                    char c = (char)r.ReadUInt16(); var g = new Glyph { Advance = r.ReadInt16(), Contours = new short[r.ReadUInt16()][] };
                    for (int i = 0; i < g.Contours.Length; i++)
                    {
                        var p = g.Contours[i] = new short[r.ReadUInt16() * 3];
                        for (int k = 0; k < p.Length; k += 3) { p[k] = r.ReadInt16(); p[k + 1] = r.ReadInt16(); p[k + 2] = r.ReadByte(); }
                    }
                    glyphs[c] = g;
                }
            }
        }

        private Glyph Of(char c) => glyphs.TryGetValue(c, out var g) ? g : null;
        /// <summary>Width of one line, in the units of size.</summary>
        public float Measure(string text, float size)
        {
            float w = 0; foreach (char c in text) w += Of(c)?.Advance ?? 0;
            return w * size / em;
        }
        public float LineHeight(float size) => (ascent + descent) / em * size;

        /// <summary>One line; (x, y) is the top left of the text itself (a Flash TextField puts it 2 px inside).</summary>
        public void Draw(Bitmap to, string text, float x, float y, float size, int rgb)
        {
            float s = size / em, baseline = y + ascent * s;
            shape.Begin(to.W, to.H);
            foreach (char c in text)
            {
                var g = Of(c); if (g == null) continue;
                foreach (var p in g.Contours)
                {
                    shape.Point(x + p[0] * s, baseline + p[1] * s);
                    for (int k = 3; k < p.Length; k += 3)
                    {
                        if (p[k + 2] != 0) shape.Point(x + p[k] * s, baseline + p[k + 1] * s);
                        else { shape.Curve(x + p[k] * s, baseline + p[k + 1] * s, x + p[k + 3] * s, baseline + p[k + 4] * s); k += 3; }
                    }
                    shape.Close();
                }
                x += g.Advance * s;
            }
            shape.Fill(to, rgb);
        }
    }
}
