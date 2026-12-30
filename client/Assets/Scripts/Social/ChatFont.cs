using System;
using System.Collections.Generic;
using System.IO;
using RotfReborn.Hud;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>
    /// The font of the chat's lines. The AIR client writes them with its text engine and MyriadProBoldCFF: narrower than the Myriad Pro Bold of all
    /// its other texts, and kerned (tools/extract_chat_font.py). Drawn through Ui's atlas, with the lines' black glow.
    /// </summary>
    internal static class ChatFont
    {
        private const float Blur = 3, Strength = 2; // GlowFilter(0, 1, 3, 3, 2, 1)
        private const ulong Key = 3UL << 61;        // Ui's own atlas keys start otherwise
        private static UiFont font; private static readonly Dictionary<int, float> kerning = new Dictionary<int, float>();

        private static UiFont Font
        {
            get
            {
                if (font != null) return font;
                byte[] d = File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "Fonts/MyriadProBoldCFF.bin")); float em = BitConverter.ToInt32(d, 4);
                // the pairs lie at the end, 6 bytes each, behind "KERN" and their count
                for (int at = d.Length - 8; at > 24; at -= 6)
                {
                    if (d[at] != 'K' || d[at + 1] != 'E' || d[at + 2] != 'R' || d[at + 3] != 'N' || BitConverter.ToInt32(d, at + 4) != (d.Length - at - 8) / 6) continue;
                    for (int p = at + 8; p < d.Length; p += 6) kerning[BitConverter.ToUInt16(d, p) << 16 | BitConverter.ToUInt16(d, p + 2)] = BitConverter.ToInt16(d, p + 4) / em;
                    break;
                }
                return font = new UiFont(d);
            }
        }

        private static float Kern(string s, int i) => i > 0 && kerning.TryGetValue(s[i - 1] << 16 | s[i], out float k) ? k : 0;

        public static float Width(string text, float size) { var f = Font; float x = 0; for (int i = 0; i < text.Length; i++) x += f.Advance(text[i]) + Kern(text, i); return x * size; }

        /// <summary>y is the top of the text line: its baseline lies the font's ascent below.</summary>
        public static void Draw(float x, float y, string text, float size, uint color)
        {
            if (!Ui.Repaint || text.Length == 0) return;
            var f = Font; var m = GUI.matrix; float k = m.m11, ox = m.m00 * x + m.m03, line = Mathf.Round(m.m11 * (y + f.Ascent * size) + m.m13);
            for (int attempt = 0; attempt < 2; attempt++) // again if the atlas was emptied half way
            {
                int version = UiAtlas.Version;
                Pass(f, text, size, k, ox, line, true, new Color(0, 0, 0, GUI.color.a * (Ui.Modern ? .95f : 1))); Pass(f, text, size, k, ox, line, false, Ui.Rgb(Ui.Modern ? Ui.Tone(color) : color) * GUI.color);
                if (version == UiAtlas.Version) break;
                UiAtlas.Drop();
            }
            UiAtlas.Flush();
        }

        private static void Pass(UiFont f, string text, float size, float k, float ox, float line, bool glow, Color color)
        {
            float at = 0, blur = (Ui.Modern ? 3.2f : Blur) * Ui.Native; int px = Mathf.RoundToInt(size * k * 4), pad = glow ? Mathf.CeilToInt(blur / 2) + 1 : 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i]; at += Kern(text, i); float x = ox + at * size * k; at += f.Advance(c);
                if (c == ' ') continue;
                int quarter = Mathf.FloorToInt((x - Mathf.Floor(x)) * 4); ulong key = Key | (glow ? Ui.Modern ? 3UL << 40 : 1UL << 40 : 0) | (ulong)px << 20 | (uint)quarter << 17 | c;
                if (!UiAtlas.Find(key, out var s))
                {
                    var a = f.Draw(c, px / 4f, quarter / 4f, pad, out int w, out int h, out int left, out int top);
                    if (a != null && glow) a = UiRaster.Blur(a, w, h, blur, 1, Ui.Modern ? 4.2f : Strength);
                    s = UiAtlas.Add(key, a, w, h, left, top);
                }
                UiAtlas.Draw(s, Mathf.Floor(x) + s.Left, line + s.Top, color);
            }
        }
    }
}
