using System;
using System.Collections.Generic;
using RotfReborn.Social;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// Pictures made of text and vector shapes: names, status texts, speech balloons, arrows. Laid out in map units and baked at the screen's
    /// resolution, so they are as sharp as Flash draws them.
    /// </summary>
    public sealed class WorldText
    {
        private readonly WorldAtlas atlas; private readonly WorldFont font; private readonly Bitmap bitmap = new Bitmap(), part = new Bitmap(); private readonly VectorShape shape = new VectorShape();
        /// <summary>Screen pixels per map unit.</summary>
        public float Scale = 1;
        public WorldText(WorldAtlas atlas, WorldFont font) { this.atlas = atlas; this.font = font; }

        private Picture Done(float w, float h) { var p = atlas.Add(bitmap); if (p != null) { p.UnitsWide = bitmap.W / Scale; p.UnitsHigh = bitmap.H / Scale; } return p; }
        private void Size(Bitmap b, float w, float h) => b.Reset(Mathf.Max(1, Mathf.CeilToInt(w * Scale)), Mathf.Max(1, Mathf.CeilToInt(h * Scale)));
        // A Flash blur of b points covers b * Scale of our pixels
        private void Glow(Bitmap b, int rgb, float alpha, float blur, float strength) => b.Glow(rgb, alpha, blur * Scale, strength);

        /// <summary>SimpleText.actualWidth_: the text plus the 2 px Flash keeps free at each side.</summary>
        public int Width(string text, float size) { int w = 0; foreach (string line in text.Split('\n')) w = Math.Max(w, (int)(font.Measure(line, size) + 4)); return w; }

        /// <summary>generateNameBitmapData: 16 px bold with a soft black edge, only its upper 30 units shown. stars: the class star in front (Player), or -1.</summary>
        public Picture Name(string text, int rgb, int stars, int classes)
        {
            int room = stars >= 0 ? 20 : 0, w = Width(text, 16) + room; const int h = 30;
            Size(bitmap, w, h); font.Draw(bitmap, text, (room + 2) * Scale, 2 * Scale, 16 * Scale, rgb); Glow(bitmap, 0, 1, 3, 2);
            if (stars >= 0) Star(stars, classes);
            return Done(w, h);
        }

        private static readonly float[] star = { 0, 4.55f, 4.1f, 3.95f, 6, 0, 7.85f, 3.95f, 12, 4.55f, 9, 7.65f, 9.7f, 12, 6, 9.9f, 2.25f, 12, 3, 7.65f };
        private static readonly int[] starColors = { 0x8A98DE, 0x314DDB, 0xC1272D, 0xF7931E, 0xFFFF00 }; // FameUtil.COLORS; white with every star

        /// <summary>FameUtil.numStarsToIcon at (2, 4): the star on a dark disc.</summary>
        private void Star(int stars, int classes)
        {
            Size(part, 26, 26); const float x = 4, y = 4;
            shape.Begin(part.W, part.H);
            for (int i = 0; i < 24; i++) shape.Point((x + 8 + 8 * Mathf.Cos(i * Mathf.PI / 12)) * Scale, (y + 8 + 8 * Mathf.Sin(i * Mathf.PI / 12)) * Scale);
            shape.Close(); shape.Fill(part, 0, 0.4f);
            int rank = stars / Math.Max(1, classes);
            shape.Begin(part.W, part.H); for (int i = 0; i < star.Length; i += 2) shape.Point((x + 2 + star[i]) * Scale, (y + 1 + star[i + 1]) * Scale);
            shape.Close(); shape.Fill(part, rank < starColors.Length ? starColors[rank] : 0xFFFFFF);
            Glow(part, 0, 0.5f, 6, 1);
            int left = Mathf.RoundToInt((2 - x) * Scale), top = Mathf.RoundToInt((4 - y) * Scale);
            for (int py = 0; py < part.H; py++)
                for (int px = 0; px < part.W; px++) { int i = (py * part.W + px) * 4; float a = part.Px[i + 3]; if (a > 0) bitmap.Put(left + px, top + py, part.Px[i] / a, part.Px[i + 1] / a, part.Px[i + 2] / a, a); }
        }

        /// <summary>CharacterStatusText: 24 px bold with GlowFilter(0, 1, 4, 4, 2, 1). Pad units of room all round.</summary>
        public const int StatusPad = 4;
        public Picture Status(string text, int rgb)
        {
            float w = Width(text, 24) + 2 * StatusPad, h = font.LineHeight(24) + 4 + 2 * StatusPad;
            Size(bitmap, w, h); font.Draw(bitmap, text, (StatusPad + 2) * Scale, (StatusPad + 2) * Scale, 24 * Scale, rgb); Glow(bitmap, 0, 1, 4, 2);
            return Done(w, h);
        }

        /// <summary>objects/Sign: the lines of a sign's name as a picture that is then enlarged like any sprite.</summary>
        public Picture Sign(string text, int size)
        {
            float s = 5 * size / 100f; var lines = text.Split('|'); float w = 0; foreach (string l in lines) w = Math.Max(w, font.Measure(l, 24) + 4);
            float high = font.LineHeight(24), h = high * lines.Length + 4;
            Size(bitmap, w * s + 24, h * s + 13);
            for (int i = 0; i < lines.Length; i++) font.Draw(bitmap, lines[i], (12 + s * (w - font.Measure(lines[i], 24)) / 2) * Scale, (12 + s * (2 + i * high)) * Scale, 24 * s * Scale, 0xFFFFFF);
            bitmap.Glow(0, 0.8f, 1 + 2 * Scale, 255);
            return Done(w, h);
        }

        // ---- speech balloons

        public struct EmoteAt { public Emote Emote; public float X, Y; }
        private struct Word { public string Text; public Emote Emote; public float X, Y, W, H; }
        private readonly List<Word> words = new List<Word>();
        public const int BalloonPad = 18;

        /// <summary>
        /// SpeechBalloon: words on lines of 150 at most, 17 apart, in a box with cut corners and a tail. (x, y) is where the box's text starts, measured
        /// from the picture's corner; high is the whole height the AIR client places it by. Emotes are not baked in, they may move.
        /// </summary>
        public Picture Balloon(string text, int back, int outline, int rgb, EmoteTable emotes, SpriteCell spriteCell, List<EmoteAt> found, out float wide, out float high)
        {
            words.Clear(); found.Clear(); float x = 0; const float size = 14; float lineHigh = font.LineHeight(size) + 4;
            foreach (string w in text.Split(' '))
            {
                var e = emotes?.Find(w);
                if (e != null) { var c = spriteCell(e.Sheet, e.Frames[0]); Lay(new Word { Emote = e, W = (int)(c.W * e.Scale), H = (int)(c.H * e.Scale) - 2 }, 2, ref x); continue; }
                string rest = w;
                do // a word wider than the balloon is broken
                {
                    int n = rest.Length; while (n > 1 && font.Measure(rest.Substring(0, n), size) > 150) n--;
                    Lay(new Word { Text = rest.Substring(0, n), W = font.Measure(rest.Substring(0, n), size) + 4, H = lineHigh }, 0, ref x); rest = rest.Substring(n);
                } while (rest.Length > 0);
            }
            float top = 0, right = 0; foreach (var w in words) { top = Math.Min(top, w.Y); right = Math.Max(right, w.X + w.W); }
            float wd = wide = (int)right, h = -top; int v = (int)h; const float p = BalloonPad;
            Size(bitmap, wd + 2 * p, h + 2 * p + 12);
            var box = new[] { -6, -2, -2, -6, wd + 2, -6, wd + 6, -2, wd + 6, h + 2, wd + 2, h + 6, wd / 2 + 8, v + 6, wd / 2, v + 18, wd / 2 - 8, v + 6, -2, h + 6, -6, h + 2 };
            for (int i = 0; i < box.Length; i++) box[i] = (box[i] + p) * Scale;
            shape.Begin(bitmap.W, bitmap.H); for (int i = 0; i < box.Length; i += 2) shape.Point(box[i], box[i + 1]); shape.Close(); shape.Fill(bitmap, back);
            Stroke(box, 2 * Scale, outline);
            Glow(bitmap, 0, 1, 16, 1);
            foreach (var w in words)
            {
                if (w.Emote != null) found.Add(new EmoteAt { Emote = w.Emote, X = w.X, Y = w.Y - top - 2 });
                else font.Draw(bitmap, w.Text, (p + w.X + 2) * Scale, (p + w.Y - top + 2) * Scale, size * Scale, rgb);
            }
            high = h + 26; return Done(wd, h);
        }
        public delegate Cell SpriteCell(string sheet, int index);

        // EmoteGraphicHelper.Drawer.position: a word that does not fit starts a new line and lifts all before it
        private void Lay(Word w, float gap, ref float x)
        {
            w.X = (int)x; w.Y = -w.H;
            if (x + w.W > 150) { x = 0; w.X = 0; for (int i = 0; i < words.Count; i++) { var o = words[i]; o.Y -= 17; words[i] = o; } }
            words.Add(w); x = (int)(x + w.W + gap);
        }

        /// <summary>A closed line of a width: every pixel by its distance to it.</summary>
        private void Stroke(float[] line, float width, int rgb)
        {
            float r = (rgb >> 16 & 255) / 255f, g = (rgb >> 8 & 255) / 255f, b = (rgb & 255) / 255f, half = width / 2; int n = line.Length;
            for (int y = 0; y < bitmap.H; y++)
                for (int x = 0; x < bitmap.W; x++)
                {
                    float best = float.MaxValue, px = x + 0.5f, py = y + 0.5f;
                    for (int i = 0; i < n; i += 2)
                    {
                        float ax = line[i], ay = line[i + 1], dx = line[(i + 2) % n] - ax, dy = line[(i + 3) % n] - ay, t = Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / Math.Max(1e-6f, dx * dx + dy * dy));
                        float ex = ax + t * dx - px, ey = ay + t * dy - py; best = Math.Min(best, ex * ex + ey * ey);
                    }
                    float a = Mathf.Clamp01(half + 0.5f - Mathf.Sqrt(best)); if (a > 0) bitmap.Put(x, y, r, g, b, a);
                }
        }

        /// <summary>GameObjectArrow: the triangle turned by degrees, its tip 3 units from the picture's middle. scale: of the arrow against map units.</summary>
        public Picture Arrow(int degrees, float size, float scale, int line, int fill)
        {
            float reach = (size + 3) * 1.5f * scale + 6 * scale, w = 2 * reach, k = scale * Scale; Size(bitmap, w, w); float m = bitmap.W / 2f;
            float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad); var p = new float[6]; var from = new[] { 3, 0, size + 3, size, size + 3, -size };
            for (int i = 0; i < 6; i += 2) { p[i] = m + (from[i] * c - from[i + 1] * s) * k; p[i + 1] = m + (from[i] * s + from[i + 1] * c) * k; }
            shape.Begin(bitmap.W, bitmap.H); for (int i = 0; i < 6; i += 2) shape.Point(p[i], p[i + 1]); shape.Close(); shape.Fill(bitmap, fill);
            Stroke(p, Math.Max(1, k), line); bitmap.Glow(0, 1, 8 * k, 1);
            return Done(w, w);
        }

        /// <summary>ToolTip's box (corners cut by 4, a 1 px line): back at 100 %, with its soft shadow.</summary>
        public Picture Box(float w, float h, int back, int line, float scale)
        {
            float pad = 12 * scale; Size(bitmap, w * scale + 2 * pad, h * scale + 2 * pad); float k = Scale * scale, o = 12 * k;
            var p = new[] { 0, 4, 4, 0, w - 4, 0, w, 4, w, h - 4, w - 4, h, 4, h, 0, h - 4 }; for (int i = 0; i < p.Length; i++) p[i] = o + p[i] * k;
            shape.Begin(bitmap.W, bitmap.H); for (int i = 0; i < p.Length; i += 2) shape.Point(p[i], p[i + 1]); shape.Close(); shape.Fill(bitmap, back); Stroke(p, 2 * k, line);
            bitmap.Glow(0, 1, 16 * k, 1);
            return Done(w, h);
        }

        /// <summary>Plain text with a shadow for tooltips.</summary>
        public Picture Label(string text, float size, int rgb, float scale)
        {
            float w = Width(text, size) + 4, h = font.LineHeight(size) + 8; Size(bitmap, w * scale, h * scale);
            font.Draw(bitmap, text, 4 * scale * Scale, 4 * scale * Scale, size * scale * Scale, rgb); bitmap.Glow(0, 1, 4 * scale * Scale, 1); return Done(w, h);
        }
    }
}
