using System;
using System.Collections.Generic;
using RotfReborn.Hud;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>The Modern look's own signs in place of the 8 x 8 ones: outlines in a 24 x 24 box, filled into the alpha pages at the size they are shown.</summary>
    public static partial class Ui
    {
        private sealed class Pen
        {
            public readonly List<float[]> Paths = new List<float[]>();
            public Pen Poly(params float[] p) { Paths.Add(Turned(p, true)); return this; }
            public Pen Hole(params float[] p) { Paths.Add(Turned(p, false)); return this; }
            public Pen Disc(float x, float y, float r, bool hole = false) => Add(Arc(x, y, r, 0, 360), hole);
            public Pen Box(float x, float y, float w, float h, float r = 0, bool hole = false)
            {
                var p = new List<float>(); r = Mathf.Max(.01f, r); for (int c = 0; c < 4; c++) for (int i = 0; i <= 6; i++) { float a = (c * 90 + i * 15) * Mathf.Deg2Rad, cx = c == 0 || c == 3 ? x + w - r : x + r, cy = c < 2 ? y + h - r : y + r; p.Add(cx + r * Mathf.Cos(a)); p.Add(cy + r * Mathf.Sin(a)); }
                return Add(p.ToArray(), hole);
            }
            /// <summary>A line of that width through the points with round ends.</summary>
            public Pen Line(float width, params float[] p)
            {
                float r = width / 2; for (int i = 0; i < p.Length; i += 2) Disc(p[i], p[i + 1], r);
                for (int i = 0; i + 3 < p.Length; i += 2) { float dx = p[i + 2] - p[i], dy = p[i + 3] - p[i + 1], l = Mathf.Sqrt(dx * dx + dy * dy); if (l < .001f) continue; dx *= r / l; dy *= r / l; Poly(p[i] - dy, p[i + 1] + dx, p[i + 2] - dy, p[i + 3] + dx, p[i + 2] + dy, p[i + 3] - dx, p[i] + dy, p[i + 1] - dx); }
                return this;
            }
            public Pen Curve(float width, float x, float y, float r, float from, float to) => Line(width, Arc(x, y, r, from, to));
            /// <summary>Shoulders below a head at cx.</summary>
            public Pen Shoulders(float cx, float cy, float k) { var a = Arc(cx, cy + 9 * k, 8 * k, 180, 360); return Poly(a); }
            private Pen Add(float[] p, bool hole) { Paths.Add(Turned(p, !hole)); return this; }
            private static float[] Arc(float x, float y, float r, float from, float to) { int n = Mathf.Max(6, (int)(Mathf.Abs(to - from) / 12)); bool ring = Mathf.Abs(to - from) >= 360; var p = new float[(ring ? n : n + 1) * 2]; for (int i = 0; i * 2 < p.Length; i++) { float a = Mathf.Lerp(from, to, i / (float)n) * Mathf.Deg2Rad; p[2 * i] = x + r * Mathf.Cos(a); p[2 * i + 1] = y + r * Mathf.Sin(a); } return p; }
            private static float[] Turned(float[] p, bool right)
            {
                float a = 0; for (int i = 0, n = p.Length; i < n; i += 2) a += p[i] * p[(i + 3) % n] - p[(i + 2) % n] * p[i + 1]; if (a > 0 == right) return p;
                var r = new float[p.Length]; for (int i = 0; i < p.Length; i += 2) { r[i] = p[p.Length - 2 - i]; r[i + 1] = p[p.Length - 1 - i]; } return r;
            }
        }

        private static Dictionary<string, (int id, List<float[]> paths)> glyphs;
        private static void MakeGlyphs()
        {
            glyphs = new Dictionary<string, (int, List<float[]>)>(); void G(string name, Pen p) => glyphs[name] = (glyphs.Count + 1, p.Paths); Pen P() => new Pen();
            var gear = new List<float>(); for (int i = 0; i < 8; i++) for (int k = 0; k < 4; k++) { float a = (i * 45 + new[] { -14, -9, 9, 14 }[k]) * Mathf.Deg2Rad, r = k == 0 || k == 3 ? 7.4f : 10.4f; gear.Add(12 + r * Mathf.Cos(a)); gear.Add(12 + r * Mathf.Sin(a)); }
            G("gear", P().Poly(gear.ToArray()).Disc(12, 12, 3.4f, true));
            G("nexus", P().Poly(12, 2.5f, 22, 8, 22, 9.6f, 2, 9.6f, 2, 8).Box(4, 11, 2.6f, 7).Box(8.4f, 11, 2.6f, 7).Box(13, 11, 2.6f, 7).Box(17.4f, 11, 2.6f, 7).Box(2, 19, 20, 2.6f, .6f));
            G("bag", P().Box(3.5f, 8, 17, 13, 3).Curve(2, 12, 8, 4.2f, 180, 360).Box(3.5f, 12.6f, 7, 1.3f, 0, true).Box(13.5f, 12.6f, 7, 1.3f, 0, true).Box(10.7f, 11.6f, 2.6f, 3.6f, .8f, true));
            G("stats", P().Box(3.5f, 12, 4.4f, 9, 1).Box(9.8f, 3, 4.4f, 18, 1).Box(16.1f, 8, 4.4f, 13, 1));
            G("pack", P().Box(4.5f, 6, 15, 16, 4).Curve(1.8f, 12, 6, 3.4f, 180, 360).Box(7.5f, 9.4f, 9, 1.5f, .6f, true).Box(7.5f, 13.5f, 9, 5.6f, 1.4f, true).Box(8.9f, 14.9f, 6.2f, 2.8f, .6f));
            G("plus", P().Line(3, 12, 5, 12, 19).Line(3, 5, 12, 19, 12)); G("minus", P().Line(3, 5, 12, 19, 12)); G("close", P().Line(3, 6, 6, 18, 18).Line(3, 18, 6, 6, 18)); G("check", P().Line(3.2f, 4.5f, 12.5f, 10, 18, 19.5f, 6.5f));
            G("info", P().Disc(12, 5.6f, 2).Line(3.4f, 12, 11, 12, 18.6f));
            G("sound", P().Poly(3, 9, 7, 9, 12.5f, 4, 12.5f, 20, 7, 15, 3, 15).Curve(1.9f, 12.5f, 12, 4.2f, -48, 48).Curve(1.9f, 12.5f, 12, 8, -48, 48)); G("mute", P().Poly(3, 9, 7, 9, 12.5f, 4, 12.5f, 20, 7, 15, 3, 15).Line(2.1f, 16, 9, 22, 15).Line(2.1f, 22, 9, 16, 15));
            G("refresh", P().Curve(2.6f, 12, 12, 7.6f, -20, 250).Poly(10.2f, .6f, 10.2f, 9.2f, 3.6f, 4.9f));
            G("lock", P().Box(4.5f, 10.5f, 15, 11, 2.4f).Curve(2.4f, 12, 9.6f, 4.6f, 180, 360).Line(2.4f, 7.4f, 9.6f, 7.4f, 12).Line(2.4f, 16.6f, 9.6f, 16.6f, 12).Disc(12, 15, 1.7f, true).Box(11.2f, 15.4f, 1.6f, 3.2f, .6f, true)); G("unlock", P().Box(4.5f, 10.5f, 15, 11, 2.4f).Curve(2.4f, 12, 7.4f, 4.6f, 180, 340).Line(2.4f, 7.4f, 7.4f, 7.4f, 12).Disc(12, 15, 1.7f, true).Box(11.2f, 15.4f, 1.6f, 3.2f, .6f, true));
            G("search", P().Disc(10, 10, 7).Disc(10, 10, 4.5f, true).Line(3.2f, 15.6f, 15.6f, 20.4f, 20.4f));
            Pen Man(Pen p, float x, float k) { float cx = x, cy = 12; return p.Disc(cx, cy - 5 * k, 4 * k).Shoulders(cx, cy, k); }
            G("person", Man(P(), 12, 1.05f)); G("party", Man(Man(P(), 7.4f, .8f), 16.6f, .8f)); G("invite", Man(P(), 8.8f, .95f).Line(2.4f, 19.5f, 8, 19.5f, 16).Line(2.4f, 15.5f, 12, 23.5f, 12));
            G("chat", P().Box(2.5f, 4, 19, 13, 3.6f).Poly(6.5f, 15.5f, 13, 15.5f, 6.5f, 21.8f).Disc(7.8f, 10.5f, 1.4f, true).Disc(12, 10.5f, 1.4f, true).Disc(16.2f, 10.5f, 1.4f, true));
            G("trade", P().Line(2.6f, 3.5f, 8, 14, 8).Poly(13, 3, 21, 8, 13, 13).Line(2.6f, 20.5f, 17, 10, 17).Poly(11, 12, 3, 17, 11, 22)); G("ban", P().Disc(12, 12, 10).Disc(12, 12, 7.2f, true).Line(2.8f, 6.5f, 6.5f, 17.5f, 17.5f));
            G("teleport", P().Poly(13.8f, 1.5f, 4.5f, 13.6f, 11, 13.6f, 9.6f, 22.5f, 19.5f, 9.6f, 13, 9.6f)); G("flag", P().Line(2.4f, 5.5f, 3, 5.5f, 21.5f).Poly(6, 3, 20, 4.8f, 16.4f, 8.6f, 20, 12.6f, 6, 13.8f));
            var s = Array.ConvertAll(star, v => v * 2); G("starred", P().Poly(s)); G("star", P().Poly(s).Hole(Array.ConvertAll(s, v => 12.3f + (v - 12.3f) * .62f)));
            G("shield", P().Poly(12, 2, 20.5f, 5, 20, 12.5f, 17, 18, 12, 22, 7, 18, 4, 12.5f, 3.5f, 5).Hole(12, 4.6f, 18, 6.8f, 17.6f, 12, 15.3f, 16.4f, 12, 19, 12, 4.6f)); G("crown", P().Poly(3, 18, 2, 6.5f, 7.6f, 11, 12, 4, 16.4f, 11, 22, 6.5f, 21, 18).Box(3, 19.2f, 18, 2.4f, .6f));
            G("up", P().Line(2.8f, 5, 15.5f, 12, 8.5f, 19, 15.5f)); G("down", P().Line(2.8f, 5, 8.5f, 12, 15.5f, 19, 8.5f)); G("right", P().Line(2.8f, 8.5f, 5, 15.5f, 12, 8.5f, 19)); G("server", P().Box(3, 3.5f, 18, 7.4f, 2).Box(3, 13.1f, 18, 7.4f, 2).Disc(7, 7.2f, 1.3f, true).Disc(7, 16.8f, 1.3f, true).Box(11, 6.5f, 7, 1.4f, .4f, true).Box(11, 16.1f, 7, 1.4f, .4f, true));
            G("play", P().Poly(6.5f, 3.5f, 20.5f, 12, 6.5f, 20.5f)); G("quest", P().Line(3.6f, 12, 4.5f, 12, 13.5f).Disc(12, 19, 2.1f));
        }

        /// <summary>A sign with its middle at cx, cy, size units large.</summary>
        public static void Glyph(string name, float cx, float cy, float size, uint rgb, float alpha = 1, bool shadow = true)
        {
            if (!Repaint) return; if (glyphs == null) MakeGlyphs(); if (!glyphs.TryGetValue(name, out var g)) return;
            var p = PixelOf(new Vector2(cx, cy)); int px = Mathf.Max(4, Mathf.RoundToInt(size * Scale)); float x = Mathf.Round(p.x - px / 2f), y = Mathf.Round(p.y - px / 2f); var c = Rgb(rgb, alpha) * GUI.color;
            if (shadow) { int pad = Mathf.Max(2, px / 7); UiAtlas.Draw(GlyphSlot(g.id, g.paths, px, pad), x - pad, y - pad + Mathf.Max(1, px / 18), new Color(0, 0, 0, .55f * c.a)); }
            UiAtlas.Draw(GlyphSlot(g.id, g.paths, px, 0), x, y, c); UiAtlas.Flush();
        }
        private static UiAtlas.Slot GlyphSlot(int id, List<float[]> paths, int px, int pad)
        {
            ulong key = 7UL << 61 | (ulong)(uint)pad << 48 | (ulong)(uint)id << 32 | (uint)px; if (UiAtlas.Find(key, out var s)) return s;
            float k = px / 24f; int n = px + 2 * pad; outlines.Clear(); foreach (var o in paths) { var q = new float[o.Length]; for (int i = 0; i < q.Length; i++) q[i] = o[i] * k + pad; outlines.Add(q); }
            var a = UiRaster.Fill(outlines, n, n); if (pad > 0) a = UiRaster.Blur(a, n, n, pad, 2, 1); return UiAtlas.Add(key, a, n, n, 0, 0);
        }

        // ---- which cells of the old sheets are shown as something new
        private static readonly Dictionary<(Texture2D, Rect), (string glyph, int art)> renewed = new Dictionary<(Texture2D, Rect), (string, int)>(); private static bool renewedReady;
        private static readonly (string sheet, int index, string glyph, int art)[] renewals =
        {
            ("lofiInterfaceBig", 3, "sound", 0), ("lofiInterfaceBig", 4, "mute", 0), ("lofiInterfaceBig", 5, "gear", 0), ("lofiInterfaceBig", 6, "nexus", 0), ("lofiInterfaceBig", 7, "trade", 0), ("lofiInterfaceBig", 8, "ban", 0), ("lofiInterfaceBig", 9, "check", 0), ("lofiInterfaceBig", 10, "invite", 0),
            ("lofiInterfaceBig", 13, "party", 0), ("lofiInterfaceBig", 16, "crown", 0), ("lofiInterfaceBig", 17, "shield", 0), ("lofiInterfaceBig", 18, "shield", 0), ("lofiInterfaceBig", 19, "shield", 0), ("lofiInterfaceBig", 20, "shield", 0), ("lofiInterfaceBig", 21, "chat", 0), ("lofiInterfaceBig", 22, "teleport", 0),
            ("lofiInterfaceBig", 24, "bag", 0), ("lofiInterfaceBig", 25, "stats", 0), ("lofiInterfaceBig", 26, "pack", 0), ("lofiInterface2", 3, "teleport", 0), ("lofiInterface2", 5, "lock", 0), ("lofiInterface2", 6, "unlock", 0), ("customspecial8x8", 5, "search", 0), ("customspecial8x8", 18, "refresh", 0),
            ("lofiObj3", 225, null, 1), ("lofiObj3", 224, null, 2), ("lofiObj2", 38, null, 5), ("lofiObj2", 39, null, 6), ("lofiObj2", 52, null, 7), ("lofiObj2", 53, null, 8), ("lofiObj2", 54, null, 9), ("lofiObj2", 55, null, 10), ("lofiObj2", 48, null, 11), ("lofiObj2", 49, null, 12),
        };
        private static bool Renewed(SpriteRef s, out string glyph, out int art)
        {
            if (!renewedReady && GameApp.Context.Get<IGameData>() is IGameData d && d.Ready && GameApp.Context.Get<ISprites>() is ISprites all)
            {
                renewedReady = true; foreach (var r in renewals) { var c = all.Get(r.sheet, r.index); if (c.Valid) renewed[(c.Texture, c.Uv)] = (r.glyph, r.art); }
                foreach (var (type, cell) in new[] { (InventoryRules.HealthPotion, 3), (InventoryRules.MagicPotion, 4) }) { var c = all.Of(d.Object(type)); if (c.Valid) renewed[(c.Texture, c.Uv)] = (null, cell); }
            }
            bool found = renewed.TryGetValue((s.Texture, s.Uv), out var v); glyph = v.glyph; art = v.art; return found;
        }

        // the drawn pictures: StreamingAssets/Modern/art.png, 4 x 4 cells of 256
        private static Texture2D artSheet; private static bool artAsked;
        internal static Texture2D ArtSheet
        {
            get
            {
                if (artAsked) return artSheet; artAsked = true; string f = System.IO.Path.Combine(Application.streamingAssetsPath, "Modern/art.png"); if (!System.IO.File.Exists(f)) return null;
                artSheet = new Texture2D(2, 2, TextureFormat.RGBA32, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave, mipMapBias = -.4f }; artSheet.LoadImage(System.IO.File.ReadAllBytes(f), true); return artSheet;
            }
        }
        /// <summary>One of the drawn pictures (potions, coins), size units large with its middle at cx, cy.</summary>
        public static void Art(int cell, float cx, float cy, float size, Color? tint = null)
        {
            if (!Repaint || ArtSheet == null) return; Vector2 a = PixelOf(new Vector2(cx - size / 2, cy - size / 2)), b = PixelOf(new Vector2(cx + size / 2, cy + size / 2)); var c = GUI.color; if (tint.HasValue) c *= tint.Value;
            float u = (cell - 1) % 4 / 4f, v = 1 - (cell - 1) / 4 / 4f; UiBatch.Add(a.x, a.y, b.x, b.y, c, u, v, u + .25f, v - .25f, 0, 0, Vector4.zero, Vector4.zero, new Vector4(1, 1, 0, 0));
        }
    }
}
