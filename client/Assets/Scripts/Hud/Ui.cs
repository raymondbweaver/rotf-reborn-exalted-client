using System;
using System.Collections.Generic;
using System.IO;
using RotfReborn.Hud;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>A Flash filter under a text: DropShadowFilter or GlowFilter (the same numbers in the same order as in docs/air).</summary>
    public sealed class Fx
    {
        internal readonly float Alpha, Blur, Strength, Dx, Dy; internal readonly int Passes, Id; internal readonly Color Color; internal Fx Next;
        private static int ids;
        private Fx(float dx, float dy, uint color, float alpha, float blur, float strength, int passes)
        { Dx = dx; Dy = dy; Color = Ui.Rgb(color); Alpha = alpha; Blur = blur; Strength = strength; Passes = passes; Id = ++ids; }
        /// <summary>new DropShadowFilter(distance, angle, color, alpha, blur, blur, strength, quality). then: a second filter.</summary>
        public static Fx Shadow(float distance, float angle, uint color, float alpha = 1, float blur = 4, float strength = 1, int quality = 1, Fx then = null)
            => new Fx(distance * Mathf.Cos(angle * Mathf.Deg2Rad), distance * Mathf.Sin(angle * Mathf.Deg2Rad), color, alpha, blur, strength, quality) { Next = then };
        /// <summary>new GlowFilter(color, alpha, blur, blur, strength, quality).</summary>
        public static Fx Glow(uint color, float alpha = 1, float blur = 6, float strength = 2, int quality = 1) => new Fx(0, 0, color, alpha, blur, strength, quality);
    }

    public enum Align { Left, Center, Right }
    [Flags] public enum Corners { None = 0, TL = 1, TR = 2, BR = 4, BL = 8, All = 15 } // the order of drawCutEdgeRect's [tl, tr, br, bl]

    /// <summary>
    /// Drawing helpers for every panel and screen, in stage units inside DrawUi (or in panel units inside <see cref="Panel"/>).
    /// Positions are the AIR client's own: a text's x, y is its TextField's x, y (the 2 px gutter is added here), an icon's x, y is its
    /// bitmap's x, y (the 12 px margin of TextureRedrawer included). Colours are 0xRRGGBB, as in docs/air.
    /// Clip with <see cref="Clip"/>, not GUI.BeginGroup: text and shapes know only that one.
    /// </summary>
    public static partial class Ui
    {
        // ---- filters used all over the AIR client
        /// <summary>DropShadowFilter(0, 0, 0): nearly every text.</summary>
        public static readonly Fx Shadow = Fx.Shadow(0, 0, 0);
        /// <summary>DropShadowFilter(0, 0, 0, 1, 4, 4, 2).</summary>
        public static readonly Fx ShadowStrong = Fx.Shadow(0, 0, 0, 1, 4, 2);
        /// <summary>FilterUtil.getTextOutlineFilter: GlowFilter(0, 1, 2, 2, 10, 1), a hard black line.</summary>
        public static readonly Fx Outline = Fx.Glow(0, 1, 2, 10);
        /// <summary>FilterUtil.getTextShadowFilter: DropShadowFilter(0, 0, 0, 0.5, 12, 12).</summary>
        public static readonly Fx ShadowSoft = Fx.Shadow(0, 0, 0, .5f, 12);
        /// <summary>UILABEL_DROP_SHADOW_FILTER_01, decagames titles and labels.</summary>
        public static readonly Fx Label1 = Fx.Shadow(0, 90, 212992, .6f);
        /// <summary>UILABEL_DROP_SHADOW_FILTER_02.</summary>
        public static readonly Fx Label2 = Fx.Shadow(1, 90, 0, .6f);
        /// <summary>UILABEL_COMBO_FILTER.</summary>
        public static readonly Fx LabelCombo = Fx.Shadow(1, 90, 0, 1, 2, 1, 1, Fx.Shadow(0, 90, 0, .4f, 4, 1, 3));

        public static Color Rgb(uint rgb, float a = 1) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, a);

        // ---- where we are on the screen
        /// <summary>Screen pixels per unit of the AIR client's own pixels (StageUi.Native: follows the window).</summary>
        public static float Native => StageUi.Native;
        /// <summary>Screen pixels per unit right now.</summary>
        public static float Scale => GUI.matrix.m11;
        public static bool Repaint => Event.current.type == EventType.Repaint;
        /// <summary>The mouse in the current units; far away while a window that lies over what is being drawn has it (<see cref="Cover"/>).</summary>
        public static Vector2 Mouse => Hidden ? new Vector2(-1e5f, -1e5f) : RealMouse;
        /// <summary>Where the mouse is, whatever lies there: for drags under way and for what hangs on the mouse.</summary>
        public static Vector2 RealMouse { get { if (!FakeMouse.HasValue) return Event.current.mousePosition; var m = GUI.matrix; return new Vector2((FakeMouse.Value.x * StageUi.Scale - m.m03) / m.m00, (FakeMouse.Value.y * StageUi.Scale - m.m13) / m.m11); } }

        // ---- windows over each other. IMGUI knows no such order: whoever draws first would get the click and the hover
        private static readonly List<(object who, Func<Vector2, bool> area)> covers = new List<(object, Func<Vector2, bool>)>(); private static object window;
        /// <summary>A window opened: area says whether it covers a point in stage units. A later one lies on top; calling again for the same who only replaces its area.</summary>
        public static void Cover(object who, Func<Vector2, bool> area)
        {
            int i = CoverOf(who); if (i >= 0) covers[i] = (who, area); else covers.Add((who, area));
        }
        /// <summary>The window closed.</summary>
        public static void Uncover(object who) { int i = CoverOf(who); if (i >= 0) covers.RemoveAt(i); }
        /// <summary>using (Ui.Window(this)) { ... }: this draws the window it covers with; only windows opened after it hide the mouse from it.</summary>
        public static Scope Window(object who) { var old = window; window = who; return new Scope(old); }
        private static int CoverOf(object who) { for (int i = 0; i < covers.Count; i++) if (ReferenceEquals(covers[i].who, who)) return i; return -1; }
        internal static bool Hidden
        {
            get
            {
                if (covers.Count == 0) return false;
                int from = window == null ? 0 : CoverOf(window) + 1; if (from >= covers.Count) return false;
                var at = PixelOf(RealMouse) / StageUi.Scale;
                for (int i = from; i < covers.Count; i++) if (covers[i].area(at)) return true;
                return false;
            }
        }
        /// <summary>UiDemo's -mouse, stage units.</summary>
        internal static Vector2? FakeMouse;
        public static bool Over(Rect r) => clipDepth > 0 && !clips[clipDepth - 1].Contains(PixelOf(Mouse)) ? false : r.Contains(Mouse);

        private static Vector2 PixelOf(Vector2 p) { var m = GUI.matrix; return new Vector2(m.m00 * p.x + m.m03, m.m11 * p.y + m.m13); }
        private static readonly Rect[] clips = new Rect[16]; private static int clipDepth;
        internal static Rect PixelClip => clipDepth > 0 ? clips[clipDepth - 1] : new Rect(0, 0, UnityEngine.Screen.width, UnityEngine.Screen.height);

        public readonly struct Scope : IDisposable
        {
            private readonly int kind; private readonly Matrix4x4 old; private readonly object under;
            internal Scope(int kind, Matrix4x4 old) { this.kind = kind; this.old = old; under = null; }
            internal Scope(object under) { kind = 3; old = default; this.under = under; }
            public void Dispose() { if (kind == 1) { GUI.EndClip(); clipDepth--; } else if (kind == 2) GUI.matrix = old; else if (kind == 3) window = under; }
        }

        /// <summary>using (Ui.Clip(r)) { ... }: nothing outside r is drawn. Coordinates stay as they were.</summary>
        public static Scope Clip(Rect r)
        {
            Vector2 a = PixelOf(r.min), b = PixelOf(r.max); var o = PixelClip;
            float x0 = Mathf.Max(o.xMin, Mathf.Round(a.x)), y0 = Mathf.Max(o.yMin, Mathf.Round(a.y)), x1 = Mathf.Min(o.xMax, Mathf.Round(b.x)), y1 = Mathf.Min(o.yMax, Mathf.Round(b.y));
            clips[clipDepth++] = Rect.MinMaxRect(x0, y0, Mathf.Max(x0, x1), Mathf.Max(y0, y1));
            GUI.BeginClip(r, -r.position, Vector2.zero, false);
            return new Scope(1, default);
        }

        /// <summary>using (Ui.At(x, y, scale)) { ... }: inside, 0,0 is x,y of the current units and one unit is scale of them. Not inside a Clip.</summary>
        public static Scope At(float x, float y, float scale = 1)
        {
            var old = GUI.matrix; var p = PixelOf(new Vector2(x, y));
            var m = Matrix4x4.Scale(new Vector3(old.m00 * scale, old.m11 * scale, 1)); m.m03 = Mathf.Round(p.x); m.m13 = Mathf.Round(p.y);
            GUI.matrix = m; return new Scope(2, old);
        }

        /// <summary>
        /// using (Ui.Panel()) { ... }: the side panel's own units, 200 wide, 0,0 at its top left corner, as inside the AIR HUDView.
        /// Its size follows the option hudscale: on, the panel keeps its native size (the video); off, 600 units fill the height.
        /// </summary>
        public static Scope Panel() => At(PanelX, 0, PanelScale);
        /// <summary>Stage units per panel unit.</summary>
        public static float PanelScale { get; internal set; } = 1;
        /// <summary>Stage units per unit of the elements around the panel (chat, credits, rank...): 1 with the option uiscale on, else their native size.</summary>
        public static float ElementScale { get; internal set; } = 1;
        /// <summary>The side panel's left edge in stage units. Use this, not StageUi.PanelX, for what hangs on the panel.</summary>
        public static float PanelX => StageUi.Width - StageUi.PanelWidth * PanelScale;

        // ---- shapes
        public static void Fill(Rect r, uint rgb, float alpha = 1)
        {
            if (!Repaint) return;
            Px(r, out float x0, out float y0, out float x1, out float y1); UiAtlas.Fill(x0, y0, x1, y1, Rgb(rgb, alpha) * GUI.color); UiAtlas.Flush();
        }

        private static void Px(Rect r, out float x0, out float y0, out float x1, out float y1)
        {
            Vector2 a = PixelOf(r.min), b = PixelOf(r.max); x0 = Mathf.Round(a.x); y0 = Mathf.Round(a.y); x1 = Mathf.Round(b.x); y1 = Mathf.Round(b.y);
        }

        /// <summary>GraphicsUtil.drawCutEdgeRect, filled.</summary>
        public static void Cut(Rect r, float cut, uint rgb, float alpha = 1, Corners corners = Corners.All) => Cornered(r, cut, rgb, alpha, corners, 0);
        /// <summary>Graphics.drawRoundRect: ellipse is Flash's ellipseWidth, twice the radius.</summary>
        public static void Round(Rect r, float ellipse, uint rgb, float alpha = 1, Corners corners = Corners.All) => Cornered(r, ellipse / 2, rgb, alpha, corners, 1);
        /// <summary>A cut-edge frame: a line of width units along the inside of r (over what is already there).</summary>
        public static void CutFrame(Rect r, float cut, float width, uint rgb, float alpha = 1) => Cornered(r, cut, rgb, alpha, Corners.All, 0, width);

        private static void Cornered(Rect r, float size, uint rgb, float alpha, Corners corners, int kind, float line = 0)
        {
            if (!Repaint) return; if (Modern) { ModernCut(r, size, rgb, alpha, corners, line > 0, line); return; }
            Px(r, out float x0, out float y0, out float x1, out float y1);
            var c = Rgb(rgb, alpha) * GUI.color; int n = Mathf.Clamp(Mathf.RoundToInt(size * Scale), 0, (int)Mathf.Min((x1 - x0) / 2, (y1 - y0) / 2)), w = line <= 0 ? 0 : Mathf.Max(1, Mathf.RoundToInt(line * Scale));
            if (n == 0) corners = Corners.None;
            // the frame's corner tile must hold the bend of its inner edge too
            int t = Mathf.Max(n, w);
            var s = t > 0 ? Corner(kind, n, w, t) : default;
            for (int i = 0; i < 4 && t > 0; i++)
            {
                bool right = i == 1 || i == 2, low = i >= 2; float x = right ? x1 - t : x0, y = low ? y1 - t : y0;
                if ((corners & (Corners)(1 << i)) == 0) { UiAtlas.Fill(x, y, x + t, y + t, c); continue; }
                UiAtlas.Draw(s, x, y, c, right ? t : 0, low ? t : 0, t, t); // the slot holds all four turned corners
            }
            if (w == 0) { UiAtlas.Fill(x0 + t, y0, x1 - t, y1, c); UiAtlas.Fill(x0, y0 + t, x0 + t, y1 - t, c); UiAtlas.Fill(x1 - t, y0 + t, x1, y1 - t, c); }
            else { UiAtlas.Fill(x0 + t, y0, x1 - t, y0 + w, c); UiAtlas.Fill(x0 + t, y1 - w, x1 - t, y1, c); UiAtlas.Fill(x0, y0 + t, x0 + w, y1 - t, c); UiAtlas.Fill(x1 - w, y0 + t, x1, y1 - t, c); }
            UiAtlas.Flush();
        }

        /// <summary>DropShadowFilter(0, 0, 0, alpha, blur, blur) of a cut-edge box, only outside of it: smooth, however large the box.</summary>
        public static void BoxShadow(Rect r, float cut, float blur, float alpha = 1)
        {
            if (!Repaint) return; if (Modern) { Glow(r, cut, blur, 0, alpha * .7f, false, 2); return; }
            Px(r, out float x0, out float y0, out float x1, out float y1); int n = Mathf.RoundToInt(cut * Scale), b = Mathf.Max(2, Mathf.RoundToInt(blur * Scale)), pad = b / 2 + 2, t = pad + Mathf.Max(n, b / 2) + 1, size = 2 * t;
            ulong key = 6UL << 61 | (ulong)(uint)n << 32 | (uint)b;
            if (!UiAtlas.Find(key, out var s))
            {
                outlines.Clear(); outlines.Add(CornerPath(0, pad, n, size - pad, false)); var box = UiRaster.Fill(outlines, size, size); var soft = UiRaster.Blur(box, size, size, b, 1, 1);
                for (int i = 0; i < soft.Length; i++) soft[i] = (byte)(soft[i] * (255 - box[i]) / 255);
                s = UiAtlas.Add(key, soft, size, size, 0, 0);
            }
            var c = new Color(0, 0, 0, alpha * GUI.color.a); x0 -= pad; y0 -= pad; x1 += pad; y1 += pad;
            if (x1 - x0 < size || y1 - y0 < size) return;
            for (int i = 0; i < 4; i++) { bool right = i % 2 == 1, low = i > 1; UiAtlas.Draw(s, right ? x1 - t : x0, low ? y1 - t : y0, c, right ? t : 0, low ? t : 0, t, t); }
            UiAtlas.DrawOut(s, x0 + t, y0, x1 - t, y0 + t, t, 0, 0, t, c); UiAtlas.DrawOut(s, x0 + t, y1 - t, x1 - t, y1, t, t, 0, t, c);
            UiAtlas.DrawOut(s, x0, y0 + t, x0 + t, y1 - t, 0, t, t, 0, c); UiAtlas.DrawOut(s, x1 - t, y0 + t, x1, y1 - t, t, t, t, 0, c); UiAtlas.Flush();
        }

        private static readonly List<float[]> outlines = new List<float[]>();
        private static UiAtlas.Slot Corner(int kind, int n, int w, int t)
        {
            ulong key = 1UL << 63 | (ulong)kind << 48 | (ulong)n << 32 | (ulong)w << 16 | (uint)t;
            if (UiAtlas.Find(key, out var s)) return s;
            outlines.Clear(); outlines.Add(CornerPath(kind, 0, n, 2 * t, false));
            // a cut's inner line runs parallel at distance w: its cut is shorter by w * (2 - sqrt 2)
            if (w > 0 && t > w) outlines.Add(CornerPath(kind, w, kind == 0 ? Mathf.Max(0, n - w * .586f) : Mathf.Max(0, n - w), 2 * t - w, true));
            return UiAtlas.Add(key, UiRaster.Fill(outlines, 2 * t, 2 * t), 2 * t, 2 * t, 0, 0);
        }

        private static float[] CornerPath(int kind, float a, float n, float b, bool reverse)
        {
            var p = new List<Vector2>(); int steps = kind == 0 ? 1 : 12;
            for (int q = 0; q < 4; q++)
                for (int i = 0; i <= steps; i++)
                {
                    float at = (q + i / (float)steps) * Mathf.PI / 2, cx = q == 0 || q == 3 ? a + n : b - n, cy = q < 2 ? a + n : b - n;
                    p.Add(new Vector2(cx - n * Mathf.Cos(at), cy - n * Mathf.Sin(at)));
                }
            if (reverse) p.Reverse();
            var r = new float[p.Count * 2]; for (int i = 0; i < p.Count; i++) { r[2 * i] = p[i].x; r[2 * i + 1] = p[i].y; }
            return r;
        }

        /// <summary>A small filled shape (arrow, star, dot): id names the shape, points are x, y pairs in units inside w x h. fx: its filter.</summary>
        public static void Shape(int id, float x, float y, float w, float h, float[] points, uint rgb, float alpha = 1, Fx fx = null)
        {
            if (!Repaint) return;
            var at = PixelOf(new Vector2(x, y)); at = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y)); Color tint = GUI.color; tint.a *= alpha;
            for (var f = fx; f != null; f = f.Next) { var c = f.Color * tint; c.a *= f.Alpha; UiAtlas.Draw(ShapeSlot(id, w, h, points, f, out int pad), at.x - pad, at.y - pad, c); }
            UiAtlas.Draw(ShapeSlot(id, w, h, points, null, out _), at.x, at.y, Rgb(rgb) * tint); UiAtlas.Flush();
        }

        private static UiAtlas.Slot ShapeSlot(int id, float w, float h, float[] points, Fx fx, out int pad)
        {
            float k = Scale; pad = fx == null ? 0 : Mathf.CeilToInt(fx.Blur * Native / 2 * fx.Passes) + 1; int pw = Mathf.CeilToInt(w * k) + 1 + 2 * pad, ph = Mathf.CeilToInt(h * k) + 1 + 2 * pad;
            ulong key = 5UL << 61 | (ulong)(uint)(fx?.Id ?? 0) << 48 | (ulong)(uint)id << 28 | (uint)Mathf.RoundToInt(k * 1000);
            if (UiAtlas.Find(key, out var s)) return s;
            var p = new float[points.Length]; for (int i = 0; i < p.Length; i++) p[i] = points[i] * k + pad;
            outlines.Clear(); outlines.Add(p); var a = UiRaster.Fill(outlines, pw, ph);
            if (fx != null) a = UiRaster.Blur(a, pw, ph, fx.Blur * Native, fx.Passes, fx.Strength);
            return UiAtlas.Add(key, a, pw, ph, 0, 0);
        }

        /// <summary>A filled circle.</summary>
        public static void Disc(float cx, float cy, float radius, uint rgb, float alpha = 1)
        {
            int q = Mathf.RoundToInt(radius * 4); if (!discs.TryGetValue(q, out var p)) { discs[q] = p = new float[96]; for (int i = 0; i < 48; i++) { float a = i * Mathf.PI / 24; p[2 * i] = radius + radius * Mathf.Cos(a); p[2 * i + 1] = radius + radius * Mathf.Sin(a); } }
            Shape(4000 + q, cx - radius, cy - radius, 2 * radius, 2 * radius, p, rgb, alpha);
        }
        private static readonly Dictionary<int, float[]> discs = new Dictionary<int, float[]>();

        private static readonly Dictionary<(int, int, int), (int id, float[] points)> bars = new Dictionary<(int, int, int), (int, float[])>();
        /// <summary>A box with pointed, diamond ends (the outline of generic_green_button), inset units inside w x h. half: 0 all of it, 1 its upper, 2 its lower half. Smooth at any scale.</summary>
        public static void Pointed(float x, float y, float w, float h, float inset, uint rgb, int half = 0, float alpha = 1)
        {
            var key = (Mathf.RoundToInt(w * 8), Mathf.RoundToInt(h * 8), Mathf.RoundToInt(inset * 8) * 4 + half);
            if (!bars.TryGetValue(key, out var b))
            {
                float m = h / 2, side = inset * 1.414f, tip = side, r = m - inset; // the slanted sides run at 45 degrees
                var p = half == 0 ? new[] { tip, m, tip + r, inset, w - tip - r, inset, w - tip, m, w - tip - r, h - inset, tip + r, h - inset }
                    : half == 1 ? new[] { tip, m, tip + r, inset, w - tip - r, inset, w - tip, m } : new[] { tip, m, w - tip, m, w - tip - r, h - inset, tip + r, h - inset };
                bars[key] = b = (20000 + bars.Count, p);
            }
            Shape(b.id, x, y, w, h, b.points, rgb, alpha);
        }

        private static readonly float[] star = { 0, 4.55f, 4.1f, 3.95f, 6, 0, 7.85f, 3.95f, 12, 4.55f, 9, 7.65f, 9.7f, 12, 6, 9.9f, 2.25f, 12, 3, 7.65f };
        private static readonly uint[] starColors = { 0x8A98DE, 0x314DDB, 0xC1272D, 0xF7931E, 0xFFFF00 };
        /// <summary>FameUtil.numStarsToImage's colour: every 1 x classes stars the next one.</summary>
        public static uint StarColor(int stars) { int n = GameApp.Context.Get<IGameData>()?.Classes.Count ?? 14, i = stars / Mathf.Max(1, n); return i < starColors.Length ? starColors[i] : 0xFFFFFF; }
        /// <summary>StarGraphic, 12 x 12 at scale 1.</summary>
        public static void Star(float x, float y, uint rgb, float scale = 1, Fx fx = null) => Shape(1000 + Mathf.RoundToInt(scale * 100), x, y, 12 * scale, 12 * scale, Scaled(scale), rgb, 1, fx);
        private static readonly Dictionary<float, float[]> stars = new Dictionary<float, float[]>();
        private static float[] Scaled(float k) { if (!stars.TryGetValue(k, out var p)) stars[k] = p = Array.ConvertAll(star, v => v * k); return p; }

        private static readonly float[] diamond = { 0, 4, 4, 0, 8, 4, 4, 8 };
        /// <summary>LineBreakDesign: a line from x with a diamond at each end, its middle at y.</summary>
        public static void LineBreak(float x, float y, float width, uint rgb)
        { if (Modern) { Hair(x, y, width); return; } Fill(new Rect(x, y - 1, width, 2), rgb); Shape(1, x - 4, y - 4, 8, 8, diamond, rgb); Shape(1, x + width - 4, y - 4, 8, 8, diamond, rgb); }

        // ---- text
        private static UiFont regular, bold;
        internal static UiFont Font(bool isBold)
        {
            if (regular == null)
            {
                regular = new UiFont(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "Fonts/MyriadPro.bin")));
                bold = new UiFont(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "Fonts/MyriadProBold.bin")));
            }
            return isBold ? bold : regular;
        }

        private static readonly Dictionary<(string, float, bool, float, bool, float, float), UiLayout> layouts = new Dictionary<(string, float, bool, float, bool, float, float), UiLayout>();
        private static readonly List<(string, float, bool, float, bool, float, float)> old = new List<(string, float, bool, float, bool, float, float)>();
        internal static UiLayout Layout(string text, float size, bool isBold, float wrap, bool html, float leading = 0, float spacing = 0)
        {
            var key = (text ?? "", size, isBold, wrap, html, leading, spacing);
            if (!layouts.TryGetValue(key, out var l))
            {
                if (layouts.Count > 3000)
                {
                    old.Clear(); foreach (var kv in layouts) if (Time.frameCount - kv.Value.Used > 60) old.Add(kv.Key);
                    foreach (var k in old) layouts.Remove(k);
                }
                Font(false); layouts[key] = l = new UiLayout(regular, bold, key.Item1, size, isBold, wrap, html, leading, spacing);
            }
            l.Used = Time.frameCount; return l;
        }

        /// <summary>TextField.textWidth and textHeight. wrap: the field's width when it wraps words (0: it does not).</summary>
        public static Vector2 Measure(string text, float size, bool bold = false, float wrap = 0, bool html = false, float leading = 0)
        {
            var l = Layout(text, size, bold, wrap > 0 ? wrap - 4 : 0, html, leading); return new Vector2(l.Width, l.Height);
        }
        /// <summary>SimpleText's width and height after updateMetrics: whole numbers, gutters included.</summary>
        public static Vector2 Metrics(string text, float size, bool bold = false, float wrap = 0, bool html = false)
        {
            var l = Layout(text, size, bold, wrap > 0 ? wrap - 4 : 0, html); int h = 0;
            foreach (var line in l.Lines) h += (int)(line.Height + 4);
            return new Vector2((int)(l.Width + 4), h);
        }

        /// <summary>SimpleText's y setter: a y of -1 or less is moved down by 2. Put the AIR client's y through this when it is negative.</summary>
        public static float SimpleY(float y) => y <= -1 ? y + 2 : y;

        /// <summary>
        /// The y that puts a one-line text's digits and capitals in the middle of a box, middle being the box's own. The AIR client centres the whole line,
        /// room for descenders and gutters included, so its text sits visibly off the middle; the user wants it in the middle.
        /// </summary>
        public static float MiddleY(float middle, float size, bool isBold = false) { Font(false); return middle - 2 - ((isBold ? bold : regular).Ascent - .33f) * size; }

        /// <summary>
        /// Draws a text field at x, y. width is only needed for Center and Right (the field's width) and for wrap. html knows br, b, font color and size. leading: TextFormat.leading.
        /// </summary>
        public static void Text(float x, float y, string text, float size, uint color, bool bold = false, Fx fx = null, Align align = Align.Left, float width = 0, bool wrap = false, bool html = false, float alpha = 1, float leading = 0, float spacing = 0)
        {
            if (!Repaint || string.IsNullOrEmpty(text) || alpha <= 0) return;
            if (Modern) { color = Tone(color); fx = Softer(fx); }
            var l = Layout(text, size, bold, wrap ? width - 4 : 0, html, leading, spacing); var origin = PixelOf(new Vector2(x + 2, y + 2)); float k = Scale;
            Color tint = GUI.color; tint.a *= alpha;
            for (int attempt = 0; attempt < 2; attempt++) // again if the atlas was emptied half way
            {
                int version = UiAtlas.Version;
                for (var f = fx; f != null; f = f.Next) Glyphs(l, origin, k, f, f.Color * tint, tint, align, width);
                Glyphs(l, origin, k, null, Rgb(color) * tint, tint, align, width);
                if (version == UiAtlas.Version) break;
                UiAtlas.Drop();
            }
            UiAtlas.Flush();
        }

        private static UiAtlas.Slot Letter(ulong key, char c, bool isBold, int px, int quarter, int pad, Fx fx, float native)
        {
            var a = Font(isBold).Draw(c, px / 4f, quarter / 4f, pad, out int w, out int h, out int left, out int top); if (a != null && fx != null) a = UiRaster.Blur(a, w, h, fx.Blur * native, fx.Passes, fx.Strength); return UiAtlas.Add(key, a, w, h, left, top);
        }

        /// <summary>Letters that will be needed in the world, bold and with their shadow, drawn ahead for up to ms milliseconds, so that a crowd's names or a burst of numbers hold nothing up. False when there is nothing left to do.</summary>
        internal static bool Prepare(float[] sizes, double ms)
        {
            float k = StageUi.Scale; int all = sizes.Length * Ahead.Length * 8; if (aheadFor != k || aheadVersion != UiAtlas.Version || aheadSizes != sizes.Length) { aheadFor = k; aheadVersion = UiAtlas.Version; aheadSizes = sizes.Length; ahead = 0; } if (ahead >= all) return false; var clock = System.Diagnostics.Stopwatch.StartNew(); float native = Native; int pad = Mathf.CeilToInt(Thin.Blur * native / 2 * Thin.Passes) + 1;
            while (ahead < all && clock.Elapsed.TotalMilliseconds < ms) { int n = ahead++; var fx = (n & 1) == 0 ? Thin : null; int quarter = n >> 1 & 3, px = Mathf.RoundToInt(sizes[n / 8 / Ahead.Length] * k * 4); char c = Ahead[n / 8 % Ahead.Length]; ulong key = (ulong)(fx?.Id ?? 0) << 40 | (ulong)px << 20 | (uint)(quarter << 17) | 1u << 16 | c; if (!UiAtlas.Find(key, out _)) Letter(key, c, true, px, quarter, fx == null ? 0 : pad, fx, native); } return true;
        }
        private const string Ahead = "0123456789+-[]aeiornstlduchmgpybkfvwzxjqAEIORNSTLDUCHMGPYBKFVWZXJQ"; private static float aheadFor; private static int ahead, aheadVersion, aheadSizes;

        private static void Glyphs(UiLayout l, Vector2 origin, float k, Fx fx, Color color, Color tint, Align align, float width)
        {
            float native = Native, dx = 0, dy = 0; int pad = 0;
            if (fx != null) { color.a *= fx.Alpha; dx = Mathf.Round(fx.Dx * native); dy = Mathf.Round(fx.Dy * native); pad = Mathf.CeilToInt(fx.Blur * native / 2 * fx.Passes) + 1; }
            var clip = PixelClip;
            foreach (var line in l.Lines)
            {
                float base_ = Mathf.Round(origin.y + (line.Y + line.Ascent) * k) + dy;
                if (base_ < clip.yMin - 60 || base_ > clip.yMax + 80) continue;
                float free = align == Align.Left ? 0 : width - 4 - line.Width, at = Mathf.Round(origin.x + (align == Align.Center ? free / 2 : free) * k) + dx;
                foreach (var g in line.Glyphs)
                {
                    if (g.C == ' ') continue;
                    float x = at + g.X * k; int quarter = Mathf.FloorToInt((x - Mathf.Floor(x)) * 4), px = Mathf.RoundToInt(g.Size * k * 4);
                    ulong key = (ulong)(fx?.Id ?? 0) << 40 | (ulong)px << 20 | (uint)(quarter << 17) | (g.Bold ? 1u << 16 : 0) | g.C;
                    if (!UiAtlas.Find(key, out var s)) s = Letter(key, g.C, g.Bold, px, quarter, pad, fx, native);
                    var ink = fx == null && g.Color >= 0 ? Rgb(Modern ? Tone((uint)g.Color) : (uint)g.Color) * tint : color;
                    UiAtlas.Draw(s, Mathf.Floor(x) + s.Left, base_ + s.Top, ink);
                }
            }
        }
    }
}
