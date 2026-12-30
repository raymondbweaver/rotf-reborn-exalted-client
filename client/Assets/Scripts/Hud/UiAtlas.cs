using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// Alpha pictures drawn at the screen's own pixel size (glyphs, their shadows, cut and round corners), kept in 1024 x 1024 textures,
    /// and the quads that draw them in screen pixels. Clipping is done here on the quads, so there is no shader of our own.
    /// </summary>
    internal static class UiAtlas
    {
        internal struct Slot { public int Page, X, Y, W, H, Left, Top; } // Page -1: nothing to draw
        internal struct Quad { public int Page; public float X0, Y0, X1, Y1, U0, V0, U1, V1; public Color Color; }

        private sealed class Page { public Texture2D Texture; public byte[] Data; public int X, Y, Row; public bool Dirty; }
        private const int Size = 1024, MaxPages = 8;
        private static readonly List<Page> pages = new List<Page>();
        private static readonly Dictionary<ulong, Slot> slots = new Dictionary<ulong, Slot>();
        private static readonly List<Quad> quads = new List<Quad>();
        private static Material material;
        /// <summary>Goes up when everything was dropped because the pages were full: look the slots up again.</summary>
        public static int Version { get; private set; }

        public static bool Find(ulong key, out Slot s) => slots.TryGetValue(key, out s);

        public static Slot Add(ulong key, byte[] alpha, int w, int h, int left, int top)
        {
            var s = new Slot { Page = -1, W = w, H = h, Left = left, Top = top };
            if (alpha != null && w > 0 && h > 0 && w < Size && h < Size)
            {
                s.Page = Place(w, h, out s.X, out s.Y); var p = pages[s.Page];
                for (int y = 0; y < h; y++) Buffer.BlockCopy(alpha, y * w, p.Data, (s.Y + y) * Size + s.X, w);
                p.Dirty = true;
            }
            return slots[key] = s;
        }

        private static int Place(int w, int h, out int x, out int y)
        {
            for (int i = 0; i < pages.Count; i++)
            {
                var p = pages[i]; if (p.X + w + 1 > Size) { p.X = 0; p.Y += p.Row + 1; p.Row = 0; }
                if (p.Y + h > Size) continue;
                x = p.X; y = p.Y; p.X += w + 1; p.Row = Math.Max(p.Row, h); return i;
            }
            if (pages.Count >= MaxPages)
            {
                UiBatch.Flush(); Version++; slots.Clear();
                foreach (var p in pages) { p.X = p.Y = p.Row = 0; Array.Clear(p.Data, 0, p.Data.Length); }
                White(pages[0]); return Place(w, h, out x, out y);
            }
            var n = new Page { Data = new byte[Size * Size], Texture = new Texture2D(Size, Size, TextureFormat.Alpha8, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave } };
            pages.Add(n); if (pages.Count == 1) White(n);
            return Place(w, h, out x, out y);
        }

        // the first page starts with a solid block: plain fills draw with it
        private static void White(Page p) { for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) p.Data[y * Size + x] = 255; p.X = 5; p.Row = 4; p.Dirty = true; }

        /// <summary>The part of slot s from pixel (sx, sy), w x h, at screen pixel (x, y).</summary>
        public static void Draw(in Slot s, float x, float y, Color c, int sx = 0, int sy = 0, int w = -1, int h = -1)
        {
            if (s.Page < 0) return;
            if (w < 0) { w = s.W; h = s.H; }
            Push(s.Page, x, y, x + w, y + h, s.X + sx, s.Y + sy, s.X + sx + w, s.Y + sy + h, c);
        }

        /// <summary>One texel row or column (or both) of s drawn out over a rectangle; sw or sh 0 means the texel at sx or sy.</summary>
        public static void DrawOut(in Slot s, float x0, float y0, float x1, float y1, float sx, float sy, float sw, float sh, Color c)
        {
            if (s.Page < 0) return;
            float u = s.X + sx + (sw == 0 ? .5f : 0), v = s.Y + sy + (sh == 0 ? .5f : 0); Push(s.Page, x0, y0, x1, y1, u, v, u + sw, v + sh, c);
        }

        public static void Fill(float x0, float y0, float x1, float y1, Color c)
        {
            if (pages.Count == 0) Place(1, 1, out _, out _);
            Push(0, x0, y0, x1, y1, 2, 2, 2, 2, c);
        }

        private static void Push(int page, float x0, float y0, float x1, float y1, float u0, float v0, float u1, float v1, Color c)
        {
            var clip = Ui.PixelClip;
            if (x1 <= clip.xMin || y1 <= clip.yMin || x0 >= clip.xMax || y0 >= clip.yMax || x1 <= x0 || y1 <= y0) return;
            if (x0 < clip.xMin) { u0 += (clip.xMin - x0) * (u1 - u0) / (x1 - x0); x0 = clip.xMin; }
            if (y0 < clip.yMin) { v0 += (clip.yMin - y0) * (v1 - v0) / (y1 - y0); y0 = clip.yMin; }
            if (x1 > clip.xMax) { u1 -= (x1 - clip.xMax) * (u1 - u0) / (x1 - x0); x1 = clip.xMax; }
            if (y1 > clip.yMax) { v1 -= (y1 - clip.yMax) * (v1 - v0) / (y1 - y0); y1 = clip.yMax; }
            if (Ui.Modern) { UiBatch.Add(x0, y0, x1, y1, c, u0 / Size, v0 / Size, u1 / Size, v1 / Size, 0, 0, Vector4.zero, Vector4.zero, new Vector4(0, page, 0, 0)); return; }
            quads.Add(new Quad { Page = page, X0 = x0, Y0 = y0, X1 = x1, Y1 = y1, U0 = u0 / Size, V0 = v0 / Size, U1 = u1 / Size, V1 = v1 / Size, Color = c });
        }

        public static void Drop() => quads.Clear();

        /// <summary>Gives the Modern look's shader the pages as they are now.</summary>
        internal static void Bind(Material m) { for (int i = 0; i < pages.Count; i++) { var p = pages[i]; if (p.Dirty) { p.Texture.SetPixelData(p.Data, 0); p.Texture.Apply(false); p.Dirty = false; } m.SetTexture(UiBatch.PageIds[i], p.Texture); } }

        /// <summary>Draws what was pushed. Each public Ui call ends with it, so Ui and plain GUI calls keep their order.</summary>
        public static void Flush()
        {
            if (quads.Count == 0) return;
            foreach (var p in pages) if (p.Dirty) { p.Texture.SetPixelData(p.Data, 0); p.Texture.Apply(false); p.Dirty = false; }
            // the engine's own font shader: vertex colour times the texture's alpha, always on top
            if (material == null) material = new Material(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.shader) { hideFlags = HideFlags.HideAndDontSave };
            GL.PushMatrix(); GL.LoadPixelMatrix(0, UnityEngine.Screen.width, UnityEngine.Screen.height, 0);
            int page = -1; Color last = default; bool first = true;
            foreach (var q in quads)
            {
                if (q.Page != page) { if (page >= 0) GL.End(); page = q.Page; material.mainTexture = pages[page].Texture; material.SetPass(0); GL.Begin(GL.QUADS); first = true; }
                if (first || q.Color != last) { GL.Color(q.Color); last = q.Color; first = false; }
                GL.TexCoord2(q.U0, q.V0); GL.Vertex3(q.X0, q.Y0, 0); GL.TexCoord2(q.U1, q.V0); GL.Vertex3(q.X1, q.Y0, 0);
                GL.TexCoord2(q.U1, q.V1); GL.Vertex3(q.X1, q.Y1, 0); GL.TexCoord2(q.U0, q.V1); GL.Vertex3(q.X0, q.Y1, 0);
            }
            GL.End(); GL.PopMatrix(); quads.Clear();
        }
    }
}
