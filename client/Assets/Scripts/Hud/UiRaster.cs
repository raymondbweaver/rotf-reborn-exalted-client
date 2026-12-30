using System;
using System.Collections.Generic;

namespace RotfReborn.Hud
{
    /// <summary>Filled outlines to anti-aliased alpha, and Flash's box blur. No Unity here, so tests can reach it.</summary>
    public static class UiRaster
    {
        /// <summary>One closed outline as x, y pairs in pixels, y down. Holes turn the other way round.</summary>
        public static byte[] Fill(IReadOnlyList<float[]> outlines, int w, int h)
        {
            var a = new float[(w + 2) * h]; // exact signed area per pixel, as differences along the row
            foreach (var o in outlines)
                for (int i = 0, n = o.Length; i < n; i += 2) Edge(a, w + 2, h, o[i], o[i + 1], o[(i + 2) % n], o[(i + 3) % n]);
            var r = new byte[w * h];
            for (int y = 0; y < h; y++)
            {
                float sum = 0;
                for (int x = 0; x < w; x++) { sum += a[y * (w + 2) + x]; r[y * w + x] = (byte)(Math.Min(1f, Math.Abs(sum)) * 255 + .5f); }
            }
            return r;
        }

        private static void Edge(float[] a, int w, int h, float x0, float y0, float x1, float y1)
        {
            if (y0 == y1) return;
            float dir = 1;
            if (y0 > y1) { (x0, x1) = (x1, x0); (y0, y1) = (y1, y0); dir = -1; }
            x0 = Math.Max(0, Math.Min(w - 2, x0)); x1 = Math.Max(0, Math.Min(w - 2, x1));
            float slope = (x1 - x0) / (y1 - y0), x = x0;
            if (y0 < 0) { x -= y0 * slope; y0 = 0; }
            for (int y = (int)y0; y < Math.Min(h, (int)Math.Ceiling(y1)); y++)
            {
                float dy = Math.Min(y + 1, y1) - Math.Max(y, y0), next = x + slope * dy, d = dy * dir;
                float lo = Math.Min(x, next), hi = Math.Max(x, next), floor = (float)Math.Floor(lo), ceil = (float)Math.Ceiling(hi);
                int at = y * w + (int)floor, cells = (int)ceil - (int)floor;
                if (cells <= 1) { float mid = .5f * (x + next) - floor; a[at] += d - d * mid; a[at + 1] += d * mid; }
                else
                {
                    float s = 1 / (hi - lo), f = lo - floor, first = .5f * s * (1 - f) * (1 - f), g = hi - ceil + 1, last = .5f * s * g * g;
                    a[at] += d * first;
                    if (cells == 2) a[at + 1] += d * (1 - first - last);
                    else
                    {
                        float second = s * (1.5f - f);
                        a[at + 1] += d * (second - first);
                        for (int i = 2; i < cells - 1; i++) a[at + i] += d * s;
                        a[at + cells - 1] += d * (1 - (second + (cells - 3) * s) - last);
                    }
                    a[at + cells] += d * last;
                }
                x = next;
            }
        }

        /// <summary>Flash's blur: a box of blur pixels, passes times (the filter's quality), then times strength.</summary>
        public static byte[] Blur(byte[] src, int w, int h, float blur, int passes, float strength)
        {
            var a = new float[w * h]; for (int i = 0; i < a.Length; i++) a[i] = src[i] / 255f;
            var line = new float[Math.Max(w, h) + 1];
            if (blur > 1) for (int p = 0; p < passes; p++) { Box(a, w, h, 1, w, blur, line); Box(a, h, w, w, 1, blur, line); }
            var r = new byte[w * h];
            for (int i = 0; i < r.Length; i++) r[i] = (byte)(Math.Min(1f, a[i] * strength) * 255 + .5f);
            return r;
        }

        private static void Box(float[] a, int n, int lines, int step, int lineStep, float blur, float[] sum)
        {
            for (int l = 0; l < lines; l++)
            {
                int at = l * lineStep; sum[0] = 0;
                for (int i = 0; i < n; i++) sum[i + 1] = sum[i] + a[at + i * step];
                for (int i = 0; i < n; i++) a[at + i * step] = (Upto(sum, n, i + .5f + blur / 2) - Upto(sum, n, i + .5f - blur / 2)) / blur;
            }
        }

        private static float Upto(float[] sum, int n, float x)
        {
            if (x <= 0) return 0; if (x >= n) return sum[n];
            int i = (int)x; return sum[i] + (sum[i + 1] - sum[i]) * (x - i);
        }
    }

    /// <summary>Myriad Pro as the AIR client embeds it (tools/extract_fonts.py). Sizes are em = 1.</summary>
    public sealed class UiFont
    {
        private sealed class Glyph { public float Advance; public float[][] Outlines; }
        private readonly Dictionary<char, Glyph> glyphs = new Dictionary<char, Glyph>();
        public float Ascent { get; }
        public float Descent { get; }
        public float Leading { get; }
        /// <summary>Flash's TextLineMetrics.height for a font size.</summary>
        public float LineHeight(float size) => (Ascent + Descent + Leading) * size;

        public UiFont(byte[] d)
        {
            int p = 4; int I32() { p += 4; return BitConverter.ToInt32(d, p - 4); } int I16() { p += 2; return BitConverter.ToInt16(d, p - 2); }
            float em = I32(); Ascent = I32() / em; Descent = I32() / em; Leading = I32() / em;
            var pts = new List<float>();
            for (int n = I32(); n > 0; n--)
            {
                char c = (char)(ushort)I16(); var g = new Glyph { Advance = I16() / em, Outlines = new float[(ushort)I16()][] };
                for (int k = 0; k < g.Outlines.Length; k++)
                {
                    pts.Clear(); float lx = 0, ly = 0, cx = 0, cy = 0; bool curve = false;
                    for (int m = (ushort)I16(); m > 0; m--)
                    {
                        float x = I16() / em, y = I16() / em; bool on = d[p++] != 0;
                        if (!on) { cx = x; cy = y; curve = true; continue; }
                        if (curve) for (int i = 1; i < 8; i++) { float t = i / 8f, u = 1 - t; pts.Add(u * u * lx + 2 * u * t * cx + t * t * x); pts.Add(u * u * ly + 2 * u * t * cy + t * t * y); }
                        pts.Add(x); pts.Add(y); lx = x; ly = y; curve = false;
                    }
                    g.Outlines[k] = pts.ToArray();
                }
                glyphs[c] = g;
            }
        }

        public bool Has(char c) => glyphs.ContainsKey(c);
        public float Advance(char c) => glyphs.TryGetValue(c, out var g) ? g.Advance : 0;

        /// <summary>The glyph at px pixels per em, moved right by shift, with pad empty pixels around it. (left, top) is the picture's corner from the baseline origin.</summary>
        public byte[] Draw(char c, float px, float shift, int pad, out int w, out int h, out int left, out int top)
        {
            w = h = left = top = 0;
            if (!glyphs.TryGetValue(c, out var g) || g.Outlines.Length == 0) return null;
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            foreach (var o in g.Outlines) for (int i = 0; i < o.Length; i += 2) { x0 = Math.Min(x0, o[i]); x1 = Math.Max(x1, o[i]); y0 = Math.Min(y0, o[i + 1]); y1 = Math.Max(y1, o[i + 1]); }
            left = (int)Math.Floor(x0 * px + shift) - pad; top = (int)Math.Floor(y0 * px) - pad;
            w = (int)Math.Ceiling(x1 * px + shift) + pad - left; h = (int)Math.Ceiling(y1 * px) + pad - top;
            var scaled = new List<float[]>();
            foreach (var o in g.Outlines)
            {
                var s = new float[o.Length];
                for (int i = 0; i < o.Length; i += 2) { s[i] = o[i] * px + shift - left; s[i + 1] = o[i + 1] * px - top; }
                scaled.Add(s);
            }
            return UiRaster.Fill(scaled, w, h);
        }
    }

    /// <summary>One line of laid out text; one glyph of it. Units are the stage's, from the text field's content corner.</summary>
    public struct UiGlyph { public char C; public float X; public bool Bold; public float Size; public int Color; } // Color -1: the caller's
    public sealed class UiLine { public float Y, Ascent, Height, Width; public UiGlyph[] Glyphs; }

    /// <summary>What a Flash TextField does with its text: lines, word wrap, and the few HTML tags the AIR client uses.</summary>
    public sealed class UiLayout
    {
        public readonly List<UiLine> Lines = new List<UiLine>();
        /// <summary>TextField.textWidth and textHeight (without the 2 px gutters).</summary>
        public float Width, Height; public int Used;

        public UiLayout(UiFont regular, UiFont bold, string text, float size, bool isBold, float wrap, bool html, float leading = 0, float spacing = 0)
        {
            var all = html ? ParseHtml(text, isBold, size) : Plain(text, isBold, size);
            int start = 0;
            while (start <= all.Count)
            {
                float x = 0; int end = start, space = -1;
                for (; end < all.Count && all[end].C != '\n'; end++)
                {
                    var g = all[end]; float adv = ((g.Bold ? bold : regular).Advance(g.C) + spacing) * g.Size;
                    if (wrap > 0 && g.C != ' ' && x + adv > wrap && end > start) { if (space >= 0) end = space + 1; break; }
                    if (g.C == ' ' || g.C == '-') space = end;
                    x += adv;
                }
                bool newline = end < all.Count && all[end].C == '\n';
                var line = new UiLine { Y = Height, Glyphs = new UiGlyph[end - start] }; x = 0; float seen = 0, below = 0;
                for (int i = start; i < end; i++)
                {
                    var g = all[i]; var f = g.Bold ? bold : regular; g.X = x; line.Glyphs[i - start] = g; x += (f.Advance(g.C) + spacing) * g.Size;
                    if (g.C != ' ' || newline || end == all.Count) seen = x; // a wrapped line's last space does not count
                    line.Ascent = Math.Max(line.Ascent, f.Ascent * g.Size); below = Math.Max(below, (f.Descent + f.Leading) * g.Size); line.Height = line.Ascent + below;
                }
                if (line.Glyphs.Length == 0) { var f = isBold ? bold : regular; line.Ascent = f.Ascent * size; line.Height = f.LineHeight(size); }
                line.Height += leading; line.Width = seen; Width = Math.Max(Width, seen); Height += line.Height; Lines.Add(line);
                if (end >= all.Count) { if (newline) { start = end + 1; continue; } break; }
                start = newline ? end + 1 : end;
            }
        }

        private static List<UiGlyph> Plain(string s, bool bold, float size)
        {
            var r = new List<UiGlyph>(s.Length);
            foreach (char c in s) if (c != '\r') r.Add(new UiGlyph { C = c == '\t' ? ' ' : c, Bold = bold, Size = size, Color = -1 });
            return r;
        }

        private static List<UiGlyph> ParseHtml(string s, bool bold, float size)
        {
            var r = new List<UiGlyph>(s.Length); var fonts = new Stack<(int color, float size)>(); int color = -1, bolds = bold ? 1 : 0;
            void Add(char c) => r.Add(new UiGlyph { C = c, Bold = bolds > 0, Size = size, Color = color });
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '<')
                {
                    int e = s.IndexOf('>', i); if (e < 0) { Add(c); continue; }
                    string tag = s.Substring(i + 1, e - i - 1).Trim(), low = tag.ToLowerInvariant(); i = e;
                    if (low.StartsWith("br") || low == "/p") Add('\n');
                    else if (low == "b") bolds++;
                    else if (low == "/b") bolds = Math.Max(bold ? 1 : 0, bolds - 1);
                    else if (low.StartsWith("font"))
                    {
                        fonts.Push((color, size));
                        var v = Attribute(low, "color"); if (v != null) try { color = v.StartsWith("#") ? Convert.ToInt32(v.Substring(1), 16) & 0xFFFFFF : int.Parse(v); } catch (FormatException) { }
                        v = Attribute(low, "size"); if (v != null && float.TryParse(v, out float z)) size = z;
                    }
                    else if (low == "/font" && fonts.Count > 0) (color, size) = fonts.Pop();
                    continue;
                }
                if (c == '&')
                {
                    int e = s.IndexOf(';', i);
                    string name = e > i && e - i < 7 ? s.Substring(i + 1, e - i - 1) : "";
                    char real = name == "lt" ? '<' : name == "gt" ? '>' : name == "amp" ? '&' : name == "quot" ? '"' : name == "apos" ? '\'' : name == "nbsp" ? ' ' : '\0';
                    if (real != '\0') { Add(real); i = e; continue; }
                }
                if (c != '\r') Add(c == '\t' ? ' ' : c);
            }
            return r;
        }

        private static string Attribute(string tag, string name)
        {
            int i = tag.IndexOf(name + "="); if (i < 0) return null;
            i += name.Length + 1; if (i >= tag.Length) return null;
            char q = tag[i]; if (q != '"' && q != '\'') return tag.Substring(i).Split(' ')[0];
            int e = tag.IndexOf(q, i + 1); return e < 0 ? null : tag.Substring(i + 1, e - i - 1);
        }
    }
}
