using System;
using System.Collections.Generic;
using RotfReborn.Hud;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>
    /// The Modern look of the kit: dark glass with lit edges, soft shadows, one warm accent. The parts call the same helpers for both looks; what Ui.Cut, Slice, Icon
    /// and the rest draw as shapes and pictures in the Classic look, they draw here as panels, slots, buttons and marks (UiBatch, Resources/UiModern.shader).
    /// </summary>
    public static partial class Ui
    {
        /// <summary>The option "uiStyle", read once per frame (HudSystem.Tick).</summary>
        public static bool Modern { get; internal set; } = true;

        public const uint Ink = 0xF2F5FA, Mute = 0xAEB7C6, Faint = 0x788294, Accent = 0xF2A24B, AccentLight = 0xFFC978, AccentDark = 0xB9531C, Good = 0x86DC7C, Bad = 0xFF5D55, Edge = 0xB4C3DC;
        /// <summary>The one shadow of the Modern look's texts, and a stronger one for what stands on the world itself.</summary>
        public static readonly Fx Soft = Fx.Shadow(1, 90, 0, .8f, 3, 1.3f), SoftWorld = Fx.Shadow(1, 90, 0, .9f, 5, 2.6f), Thin = Fx.Glow(0, .92f, 2.6f, 5); // Thin: a clean dark line, for names over anything
        private static Fx Softer(Fx fx) => fx == null || fx == Soft || fx == SoftWorld || fx == Thin ? fx : fx.Strength >= 2 && fx.Blur <= 6 ? SoftWorld : Soft;

        /// <summary>The Classic look's pure screen colours in ones that sit well on glass. Anything else stays.</summary>
        public static uint Tone(uint c)
        {
            switch (c)
            {
                case 0xFFFFFF: return Ink; case 0xB3B3B3: case 0xB2B2B2: case 0xB6B6B6: case 0xBCBCBC: return Mute; case 0x8C8C8C: case 0x8A8A8A: case 0x9C9C9C: case 0x9A9A9A: return 0x8F99AA; case 0xCCCCCC: case 0xCFCFCF: return 0xD5DBE6;
                case 0xFFFF00: return 0xF6D674; case 0x0000FF: return 0x8DBBFF; case 0x00FF00: case 0x5EB531: case 0x57AD62: return Good; case 0x00FE00: return 0x74CF6C; case 0x00F0FF: return 0x7FE0F5; case 0xFF0000: case 0xFF3838: return Bad;
                case 0xFCDF00: case 0xFFC800: case 0xFFDC85: case 0xFCCB19: case 0xFFBE44: return AccentLight; case 0x363636: case 0x424242: return Ink; case 0xFC8642: return 0xFF9A5C; case 0x7777EE: return 0x8DB4FF; case 0x4254D6: return 0x8DA0FF; default: return c;
            }
        }

        // ---- panels
        private static Color Alpha(uint rgb, float a) => Rgb(rgb, a) * new Color(GUI.color.r, GUI.color.g, GUI.color.b, 1);

        /// <summary>A rounded box, its fill running from one colour to another, with an edge lit from above. glass 1: the blurred world behind it. sheen: a gleam along its upper rim.</summary>
        public static void Panel(Rect r, float radius, uint top, float topAlpha, uint bottom, float bottomAlpha, uint line = Edge, float lineAlpha = 0, float lineWidth = 1, float sheen = 0, bool glass = false, Corners corners = Corners.All, float bronze = 0, bool hide = false)
        {
            if (!Repaint) return; glass &= sceneFrame != Time.frameCount; // what lies behind a menu is not the world
            Px(r, out float x0, out float y0, out float x1, out float y1); float hw = (x1 - x0) / 2, hh = (y1 - y0) / 2; if (hw <= 0 || hh <= 0) return;
            float w = lineAlpha <= 0 ? 0 : Mathf.Max(1, Mathf.Round(lineWidth * Native)); var c = GUI.color; uint low = bottom; if (c.r < 1 || c.g < 1 || c.b < 1) low = Hex(Rgb(bottom) * c);
            UiBatch.Add(x0, y0, x1, y1, Alpha(top, topAlpha), -hw, -hh, hw, hh, hw, hh, new Vector4(Mathf.Min(radius * Scale, Mathf.Min(hw, hh)), w, c.a, glass ? 1 : 0), new Vector4(UiBatch.Pack(low), UiBatch.Pack(line), lineAlpha, sheen), new Vector4(3, bottomAlpha, (int)corners, bronze > 0 ? bronze * Scale + (hide ? 1000 : 0) : 0));
        }
        private static uint Hex(Color c) { Color32 b = c; return (uint)(b.r << 16 | b.g << 8 | b.b); }

        /// <summary>A soft shadow, or a glow, around a rounded box. under: also below the box itself.</summary>
        public static void Glow(Rect r, float radius, float reach, uint rgb, float alpha, bool under = false, float drop = 0)
        {
            if (!Repaint || alpha <= 0) return;
            Px(new Rect(r.x, r.y + drop, r.width, r.height), out float x0, out float y0, out float x1, out float y1); float hw = (x1 - x0) / 2, hh = (y1 - y0) / 2, b = reach * Scale; var c = Rgb(rgb, alpha); c.a *= GUI.color.a;
            UiBatch.Add(x0 - b, y0 - b, x1 + b, y1 + b, c, -hw - b, -hh - b, hw + b, hh + b, hw, hh, new Vector4(Mathf.Min(radius * Scale, Mathf.Min(hw, hh)), 0, b, 0), new Vector4(0, drop * Scale, 0, under ? 0 : 1), new Vector4(4, 0, 15, 0));
        }

        /// <summary>A window or a card: shadow, glass, edge. solid: nearly nothing shows through (tooltips, menus, dialogs).</summary>
        public static void Card(Rect r, float radius = 9, bool solid = false, uint line = Edge, float lineAlpha = .24f)
        {
            // large ones wear the bronze of the title; small ones, and those whose edge says something, keep a plain line
            if (Mathf.Min(r.width, r.height) >= 60 && line == Edge) { Glow(r, 5, 14, 0, .6f, false, 3); if (solid) Panel(r, 5, 0x1F1F26, .97f, 0x0E0E13, .98f, line, 0, 1, .04f, true, bronze: 1); else Panel(r, 5, 0x1D2028, .62f, 0x0B0C11, .76f, line, 0, 1, .05f, true, bronze: 1); return; }
            Glow(r, radius, 13, 0, .55f, false, 3);
            if (solid) Panel(r, radius, 0x1C222D, .97f, 0x0D1016, .98f, line, lineAlpha + .06f, 1, .05f, true); else Panel(r, radius, 0x1D2430, .60f, 0x0B0E14, .74f, line, lineAlpha, 1, .06f, true);
        }
        /// <summary>A card of the side panel: lighter glass, so that the world goes on behind it.</summary>
        public static void Pane(Rect r, float radius = 9, uint line = Edge, float lineAlpha = .20f) { bool plain = line == Edge; Glow(r, 5, 8, 0, .24f, false, 2); Panel(r, plain ? 5 : radius, 0x20222A, .16f, 0x0C0D12, .34f, line, plain ? 0 : lineAlpha, 1, .05f, true, bronze: plain ? .82f : 0); }
        /// <summary>A tooltip's leather in a bronze frame; rare: the colour its inner light has.</summary>
        public static void Hide(Rect r, uint rare = 0) { Glow(r, 5, 14, 0, .65f, false, 3); if (rare != 0) Glow(r, 5, 9, rare, .38f); Panel(r, 5, 0x33261C, .98f, 0x15100D, .985f, Edge, 0, 1, .03f, false, bronze: 1, hide: true); if (rare != 0) Panel(new Rect(r.x + 3, r.y + 3, r.width - 6, 58), 3, rare, .30f, rare, 0, corners: Corners.TL | Corners.TR); }
        /// <summary>Something sunk into a card: a text field, a list, a groove.</summary>
        public static void Well(Rect r, float radius = 6, float alpha = .5f, uint line = Edge, float lineAlpha = .10f) => Panel(r, radius, 0x05070A, alpha, 0x0A0D13, alpha * .8f, line, lineAlpha);
        /// <summary>A raised row or tile on a card. lit 0..1: the mouse is over it.</summary>
        public static void Tile(Rect r, float radius = 7, float lit = 0, uint line = Edge) { Panel(r, radius, 0x323B4B, .62f + .2f * lit, 0x1A202B, .66f + .2f * lit, line, .16f + .3f * lit, 1, .05f + .06f * lit); }

        /// <summary>What an item lies in. state 0 usual, 1 not for us, 2 chosen; rare: the colour of a rare item's tag, or 0.</summary>
        public static void SlotBox(Rect r, int state = 0, uint rare = 0, bool over = false)
        {
            if (!Repaint) return; float lit = Ease(IdOf(r, 11), over); uint line = state == 2 ? AccentLight : state == 1 ? 0xE0584E : rare != 0 ? rare : Edge;
            if (lit > .01f) Glow(r, 6, 7, state == 0 && rare == 0 ? AccentLight : line, .5f * lit);
            Panel(r, 6, state == 1 ? 0x3A1517u : 0x0B0E14u, .78f, state == 1 ? 0x5C2020u : state == 2 ? 0x6B451Fu : 0x232A36u, .80f, lit > .5f && state == 0 && rare == 0 ? AccentLight : line, Mathf.Lerp(state != 0 ? .8f : rare != 0 ? .6f : .20f, .95f, lit), state == 2 ? 1.6f : 1);
            if (rare != 0 && state == 0) Panel(new Rect(r.x + 1, r.y + r.height * .35f, r.width - 2, r.height * .65f - 1), 5, rare, 0, rare, .30f, corners: Corners.BL | Corners.BR);
        }
        /// <summary>A slot with nothing in it: hardly more than its outline.</summary>
        public static void EmptyBox(Rect r, bool over) { if (!Repaint) return; float lit = Ease(IdOf(r, 11), over); if (lit > .01f) Glow(r, 6, 7, AccentLight, .45f * lit); Panel(r, 6, 0x07080B, .30f, 0x14171E, .24f, lit > .5f ? AccentLight : Edge, .15f + .7f * lit); }
        /// <summary>The tag's colour when it says more than a tier number, for SlotBox.</summary>
        public static uint Rarity(ObjectDef def) => def != null && Facts(def) is var f && f.tagged && f.color != 0xFFFFFF ? f.color : 0;

        /// <summary>A hairline that fades out to both ends.</summary>
        public static void Hair(float x, float y, float width, float alpha = .28f) { if (!Repaint) return; float h0 = Mathf.Max(1, Native * .8f) / Scale; for (int i = 0; i < 12; i++) { float a = alpha * 1.7f * (1 - Mathf.Abs(i - 5.5f) / 6.2f); var c = new Rect(x + width * i / 12, y - h0, width / 12 + .02f, h0); Fill(c, 0x060505, a); c.y += h0; Fill(c, 0xC79A62, a * .8f); } if (width > 60) Mark(3, x + width / 2, y, 2.4f, 0xD2A56B, Mathf.Min(1, alpha * 3)); return; }

        // ---- motion
        private static readonly Dictionary<int, (float v, float slow, float at)> eased = new Dictionary<int, (float, float, float)>(); private static readonly List<int> stale = new List<int>();
        /// <summary>A value of its own for id that runs after where it should be: 0..1 for a hover, a share for a bar. New ones start where they should be.</summary>
        public static float Ease(int id, float to, float speed, out float slow)
        {
            float now = Time.unscaledTime; if (!eased.TryGetValue(id, out var e) || now - e.at > .5f) { if (eased.Count > 600) Forget(now); e = (to, to, now); }
            float dt = Mathf.Min(.05f, now - e.at), k = 1 - Mathf.Exp(-speed * dt); e.v = Mathf.Abs(to - e.v) < .0005f ? to : Mathf.Lerp(e.v, to, k); e.slow = e.slow < e.v ? e.v : Mathf.MoveTowards(e.slow, e.v, dt * .45f); e.at = now; eased[id] = e; slow = e.slow; return e.v;
        }
        public static float Ease(int id, bool on, float speed = 16) { if (!on && !eased.ContainsKey(id)) return 0; if (on && !eased.ContainsKey(id)) eased[id] = (0, 0, Time.unscaledTime); return Ease(id, on ? 1 : 0, speed, out _); }
        private static void Forget(float now) { stale.Clear(); foreach (var kv in eased) if (now - kv.Value.at > .5f) stale.Add(kv.Key); foreach (int i in stale) eased.Remove(i); }

        // ---- bars
        /// <summary>A bar whose filling glides, with what was just lost shown a moment longer. low: it breathes red.</summary>
        public static void Bar(Rect r, float share, uint light, uint dark, bool low = false, bool glide = true)
        {
            if (!Repaint) return; share = Mathf.Clamp01(share); float slow = share; if (glide) share = Ease(IdOf(r, 12), share, 9, out slow);
            float radius = Mathf.Min(r.height / 2, 6), beat = low ? .5f + .5f * Mathf.Sin(Time.unscaledTime * 6) : 0; if (low) Glow(r, radius, 6 + 3 * beat, light, .35f + .35f * beat);
            Panel(r, radius, 0x04060A, .82f, 0x141922, .78f, Edge, .16f); var i = new Rect(r.x + 1, r.y + 1, r.width - 2, r.height - 2);
            if (slow > share + .002f) Fluid(i, radius - 1, slow, 0xFFF1D8, 0xF0B98A, .6f, 0); Fluid(i, radius - 1, share, light, dark, 1, beat);
        }
        private static void Fluid(Rect r, float radius, float share, uint light, uint dark, float alpha, float beat)
        {
            if (share <= 0) return; Px(r, out float x0, out float y0, out float x1, out float y1); float hw = (x1 - x0) / 2, hh = (y1 - y0) / 2;
            UiBatch.Add(x0, y0, x1, y1, Alpha(light, alpha * GUI.color.a), -hw, -hh, hw, hh, hw, hh, new Vector4(radius * Scale, 0, 0, 0), new Vector4(UiBatch.Pack(dark), 0, share, beat), new Vector4(5, 0, 15, 0));
        }

        /// <summary>Marks: 0 dot, 1 arrow, 2 ring, 3 diamond, 4 cone of view, 5 disc without a rim. turn: clockwise, 0 is up.</summary>
        public static void Mark(int kind, float cx, float cy, float size, uint rgb, float alpha = 1, float turn = 0)
        {
            if (!Repaint) return; var p = PixelOf(new Vector2(cx, cy)); float s = size * Scale, b = s + 6; var c = Alpha(rgb, alpha * GUI.color.a);
            UiBatch.Add(p.x - b, p.y - b, p.x + b, p.y + b, c, -b, -b, b, b, b, b, new Vector4(s, turn, 0, 0), Vector4.zero, new Vector4(7, kind, 0, 0));
        }

        /// <summary>First person's cross, and the arcs round it that tell from where a shot comes: turn 0 is ahead, clockwise; half its half length in radians, point how far its middle juts out. For both looks.</summary>
        public static void Cross(float cx, float cy, float alpha) { if (!Repaint) return; var p = PixelOf(new Vector2(cx, cy)); float s = Scale, b = 16 * s; UiBatch.Add(p.x - b, p.y - b, p.x + b, p.y + b, new Color(1, 1, 1, alpha), -b, -b, b, b, b, b, new Vector4(s, 0, 0, 0), Vector4.zero, new Vector4(7, 7, 0, 0)); }
        public static void Arc(float cx, float cy, float radius, float turn, float half, float thick, float point, Color c, float alpha)
        {
            if (!Repaint || alpha <= 0) return; var p = PixelOf(new Vector2(cx, cy)); float s = Scale, b = (radius + thick + point + 12) * s; c.a = alpha; UiBatch.Add(p.x - b, p.y - b, p.x + b, p.y + b, c, -b, -b, b, b, b, b, new Vector4(radius * s, turn, half, thick * s), new Vector4(point * s, 0, 0, 0), new Vector4(7, 6, 0, 0));
        }
        /// <summary>Four strokes round the cross: our shot hit; red when it killed. k 1 to 0 while it fades.</summary>
        public static void Struck(float cx, float cy, float k, bool dead) { if (!Repaint || k <= 0) return; var p = PixelOf(new Vector2(cx, cy)); float s = Scale, b = 26 * s; UiBatch.Add(p.x - b, p.y - b, p.x + b, p.y + b, dead ? new Color(1, .22f, .14f, Mathf.Min(1, k * 1.6f)) : new Color(1, 1, 1, Mathf.Min(1, k * 1.6f)), -b, -b, b, b, b, b, new Vector4(s, 0, 7.5f + 3 * k * k, dead ? 8 : 6), Vector4.zero, new Vector4(7, 8, 0, 0)); }
        /// <summary>A thin ring lying on the ground round somebody's feet, half units wide; the part behind the body is left out.</summary>
        public static void Ring(float cx, float cy, float half, float flat, uint rgb, float alpha) { if (!Repaint || alpha <= 0) return; var p = PixelOf(new Vector2(cx, cy)); float w = half * Scale, bx = w + 12, by = w * flat + 12; UiBatch.Add(p.x - bx, p.y - by, p.x + bx, p.y + by, Alpha(rgb, alpha * GUI.color.a), -bx, -by, bx, by, bx, by, new Vector4(w, flat, Scale, 0), Vector4.zero, new Vector4(13, 0, 0, 0)); }
        /// <summary>The window's edges in a colour. how: left, right, top, bottom; deep: how far in, stage units.</summary>
        public static void Edges(Vector4 how, float deep, Color c) { if (!Repaint) return; float w = UnityEngine.Screen.width / 2f, h = UnityEngine.Screen.height / 2f; UiBatch.Add(0, 0, 2 * w, 2 * h, c, -w, -h, w, h, w, h, how, new Vector4(deep * StageUi.Scale, 0, 0, 0), new Vector4(9, 0, 0, 0)); }
        /// <summary>A soft shaft of light with its foot at x, y.</summary>
        public static void Beam(float x, float y, float wide, float high, uint rgb, float alpha, float seed) { if (!Repaint || alpha <= 0) return; var p = PixelOf(new Vector2(x, y)); float w = wide * Scale, h = high * Scale / 2; UiBatch.Add(p.x - w, p.y - 2 * h, p.x + w, p.y, Alpha(rgb, alpha * GUI.color.a), -w, -h, w, h, w, h, new Vector4(0, seed, 0, 0), Vector4.zero, new Vector4(11, 0, 0, 0)); }
        /// <summary>A round slab of basalt seen from a little above, embers in its cracks; its top's middle at cx, cy, half units wide to each side.</summary>
        public static void Slab(float cx, float cy, float half) { if (!Repaint) return; var p = PixelOf(new Vector2(cx, cy)); float w = half * Scale, h = w * .36f; UiBatch.Add(p.x - w * 1.04f, p.y - h, p.x + w * 1.04f, p.y + h, new Color(1, 1, 1, GUI.color.a), -1.04f, -h / w, 1.04f, h / w, w, 0, Vector4.zero, Vector4.zero, new Vector4(12, 0, 0, 0)); }
        /// <summary>The turning gate shown between two worlds.</summary>
        public static void Gate(float cx, float cy, float radius, float open = 1) { if (!Repaint) return; var p = PixelOf(new Vector2(cx, cy)); float r = radius * Scale, b = r * 1.5f; UiBatch.Add(p.x - b, p.y - b, p.x + b, p.y + b, new Color(1, 1, 1, GUI.color.a), -b, -b, b, b, b, b, new Vector4(r, open, 0, 0), Vector4.zero, new Vector4(10, 0, 0, 0)); }

        /// <summary>The world's map in a rounded frame: uv as for GUI.DrawTextureWithTexCoords.</summary>
        internal static void MapPicture(Rect r, float radius, Texture t, Rect uv)
        {
            if (!Repaint) return; Px(r, out float x0, out float y0, out float x1, out float y1); float hw = (x1 - x0) / 2, hh = (y1 - y0) / 2; UiBatch.Picture(t);
            UiBatch.Add(x0, y0, x1, y1, GUI.color, -hw, -hh, hw, hh, hw, hh, new Vector4(radius * Scale, 0, 0, 0), Vector4.zero, new Vector4(6, 0, 15, 0), new Rect(uv.x, uv.yMax, uv.width, -uv.height));
        }

        /// <summary>The world's map in a circle, turned so that turn (radians, the camera's angle) is up. at: the place in the middle in tiles, scale: pixels of the map to a unit.</summary>
        internal static void MapRound(float cx, float cy, float radius, Texture t, Vector2 at, float scale, float turn)
        {
            if (!Repaint) return; var p = PixelOf(new Vector2(cx, cy)); float r = radius * Scale; UiBatch.Picture(t); UiBatch.Add(p.x - r, p.y - r, p.x + r, p.y + r, GUI.color, -r, -r, r, r, r, r, new Vector4(r, turn, 0, 0), new Vector4(at.x / t.width, 1 - at.y / t.height, scale / Scale, 0), new Vector4(6, 1, 15, 0));
        }

        /// <summary>GUI.DrawTextureWithTexCoords for both looks: the Modern one keeps its own order of drawing, so nobody may go past it.</summary>
        public static void Tex(Rect r, Texture t, Rect uv, Color? tint = null, bool sinks = false) // sinks: it fades out toward its lower edge
        {
            if (!Repaint || t == null) return; var c = GUI.color; if (tint.HasValue) c *= tint.Value;
            if (!Modern) { var old = GUI.color; GUI.color = c; GUI.DrawTextureWithTexCoords(r, t, uv); GUI.color = old; return; }
            Vector2 a = PixelOf(r.min), b = PixelOf(r.max); float grown = (b.y - a.y) / Mathf.Max(1, Mathf.Abs(uv.height) * t.height); UiBatch.Picture(t); UiBatch.Add(a.x, a.y, b.x, b.y, c, uv.x, uv.yMax, uv.xMax, uv.y, 0, 0, Vector4.zero, Vector4.zero, new Vector4(2, grown > 1.4f && t.filterMode == FilterMode.Point ? 1 : 0, grown, sinks ? uv.y + uv.height * .16f : 0));
        }
        public static void Tex(Rect r, Texture t) => Tex(r, t, new Rect(0, 0, 1, 1));

        private static readonly Dictionary<string, Texture2D> modernFiles = new Dictionary<string, Texture2D>();
        /// <summary>A picture of StreamingAssets/Modern, or null.</summary>
        public static Texture2D ModernFile(string name)
        {
            if (modernFiles.TryGetValue(name, out var t)) return t; string f = System.IO.Path.Combine(Application.streamingAssetsPath, "Modern", name); if (!System.IO.File.Exists(f)) return modernFiles[name] = null;
            t = new Texture2D(2, 2, TextureFormat.RGBA32, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; t.LoadImage(System.IO.File.ReadAllBytes(f), true); return modernFiles[name] = t;
        }
        /// <summary>The menus' burning landscape over the whole window, cropped evenly, drifting a little. blur: mip levels.</summary>
        private static int sceneFrame = -1;
        public static void Scene(float blur = 0, float dark = 0)
        {
            if (!Repaint) return; sceneFrame = Time.frameCount; var t = ModernFile("scene.jpg"); float sw = UnityEngine.Screen.width, sh = UnityEngine.Screen.height; if (t == null) { Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0x0B0E14); return; }
            float window = sw / sh, picture = t.width / (float)t.height, w = Mathf.Min(1, window / picture) * .965f, h = Mathf.Min(1, picture / window) * .965f, time = Time.unscaledTime; var m = Event.current.mousePosition / new Vector2(StageUi.Width, StageUi.Height);
            float x = (1 - w) / 2 + .010f * Mathf.Sin(time * .07f) + (Mathf.Clamp01(m.x) - .5f) * .010f, y = (1 - h) / 2 + .008f * Mathf.Sin(time * .05f + 1) - (Mathf.Clamp01(m.y) - .5f) * .008f;
            UiBatch.Picture(t); UiBatch.Add(0, 0, sw, sh, new Color(1, 1, 1, GUI.color.a), -sw / 2, -sh / 2, sw / 2, sh / 2, sw / 2, sh / 2, Vector4.zero, Vector4.zero, new Vector4(8, blur, dark, 0), new Rect(x, y + h, w, -h));
        }

        // ---- buttons
        public enum Face { Primary, Quiet, Danger }
        private static readonly HashSet<string> quiet = new HashSet<string> { "Cancel", "Reject", "No", "Close", "No, I'll stay", "Disabled", "Remove", "Sell" };
        /// <summary>Which face a button without one of its own gets.</summary>
        public static Face FaceOf(string label) => label != null && quiet.Contains(label) ? Face.Quiet : label == "Delete" ? Face.Danger : Face.Primary;
        public static void ButtonFace(Rect r, Face face, bool over, bool down, bool enabled = true)
        {
            if (!Repaint) return; float lit = enabled ? Ease(IdOf(r, 13), over) : 0, radius = Mathf.Min(r.height * .3f, 8); if (down) r = new Rect(r.x + r.width * .015f, r.y + r.height * .03f, r.width * .97f, r.height * .94f);
            if (!enabled) { Panel(r, radius, 0x2A303B, .45f, 0x20252E, .45f, Edge, .10f); return; }
            if (face == Face.Quiet)
            {
                Glow(r, radius, 6, 0, .35f, false, 1.5f); Panel(r, radius, Blend(0x3A4454, 0x566276, lit), .86f, Blend(0x222936, 0x343E4F, lit), .90f, Blend(Edge, 0xFFFFFF, lit), .30f + .35f * lit, 1, .07f + .05f * lit); return;
            }
            uint a = face == Face.Danger ? 0xE85A4Eu : 0xF0973Cu, b = face == Face.Danger ? 0x9E261Fu : 0xB04A17u; Glow(r, radius, 7 + 5 * lit, lit > .02f ? a : 0u, lit > .02f ? .25f + .4f * lit : .35f, false, 1.5f - lit);
            Panel(r, radius, Blend(a, 0xFFC26B, lit * .7f), 1, Blend(b, a, lit * .45f), 1, 0xFFE3B8, .45f + .35f * lit, 1, .10f + .10f * lit);
        }
        private static uint Blend(uint a, uint b, float t) { uint One(int s) => (uint)Mathf.RoundToInt(Mathf.Lerp(a >> s & 255, b >> s & 255, t)) << s; return One(16) | One(8) | One(0); }
        /// <summary>A choice of one out of several.</summary>
        public static void Radio(float cx, float cy, bool on)
        {
            var r = new Rect(cx - 10, cy - 10, 20, 20); float k = Ease(IdOf(r, 16), on, 18); Panel(r, 10, 0x05070A, .7f, 0x10141C, .7f, on ? AccentLight : Edge, .45f + .5f * k, 1.4f); if (k > .01f) { Glow(new Rect(cx - 5, cy - 5, 10, 10), 5, 6, Accent, .6f * k); Mark(5, cx, cy, 5 * k, AccentLight); }
        }
        /// <summary>A round button with a mark on it.</summary>
        public static bool RoundButton(string glyph, float cx, float cy, float radius, out bool over, uint color = Ink, bool enabled = true)
        {
            var r = new Rect(cx - radius, cy - radius, 2 * radius, 2 * radius); bool click = Click(r, out over, out bool down, enabled); if (!Repaint) return click;
            float lit = Ease(IdOf(r, 14), over); Glow(r, radius, 5, lit > .02f ? Accent : 0u, .3f + .25f * lit, false, 1); Panel(r, radius, Blend(0x343D4C, 0x5A6578, lit), .88f, Blend(0x1C222D, 0x38414F, lit), .92f, Blend(Edge, AccentLight, lit), .32f + .4f * lit, 1, .06f);
            Glyph(glyph, cx, cy, radius * (down ? 1.02f : 1.12f), enabled ? Blend(color, 0xFFFFFF, lit) : Faint); return click;
        }

        /// <summary>The largest font size up to size at which text is no wider than width, but not below least.</summary>
        public static float Fit(string text, float size, float width, float least = 9, bool isBold = true) { while (size > least && Measure(text, size, isBold).x > width) size -= .5f; return size; }

        /// <summary>A heading in spaced capitals. align as in Text: width is the field's.</summary>
        public static void Caps(float x, float y, string text, float size, uint color, Align align = Align.Left, float width = 0, float spacing = .12f, bool isBold = true, float alpha = 1)
            => Text(x, y, Upper(text), size, color, isBold, Soft, align, width, false, false, alpha, 0, spacing);
        public static float CapsWidth(string text, float size, float spacing = .12f, bool isBold = true) => Layout(Upper(text), size, isBold, 0, false, 0, spacing).Width;
        private static readonly Dictionary<string, string> uppers = new Dictionary<string, string>();
        private static string Upper(string s) { if (string.IsNullOrEmpty(s)) return ""; if (uppers.TryGetValue(s, out var u)) return u; if (uppers.Count > 500) uppers.Clear(); return uppers[s] = s.ToUpperInvariant(); }

        // ---- icons
        /// <summary>A sheet picture w x h units around its middle: a sign or drawn picture where there is one for it, else smoothed and lit (UiIcons).</summary>
        private static void ModernIcon(SpriteRef s, float cx, float cy, float w, float h, uint glow, Look look, Color? tint)
        {
            float k = Scale; var c = GUI.color; if (tint.HasValue) c *= tint.Value;
            if (look != Look.Silhouette && Renewed(s, out string glyph, out int art))
            {
                if (glyph == null) { if (ArtSheet != null) { Art(art, cx, cy, Mathf.Max(w, h) * 1.22f, look == Look.Dim ? c * new Color(.4f, .4f, .4f) : tint); return; } }
                else { var old = GUI.color; GUI.color = c; Glyph(glyph, cx, cy, Mathf.Max(w, h) * 1.1f, look == Look.Dim ? Faint : Ink); GUI.color = old; return; }
            }
            if (glow == 0 && look != Look.Silhouette && s.Width <= 32) { float big = Mathf.Max(w, h) * 1.16f; int size = big * k > 170 ? 256 : 128; if (IconStore.Picture(s, size, out var at, out var own)) { Painted(at, own, cx, cy, big, look, c); return; } }
            int pw = Mathf.Max(1, Mathf.RoundToInt(w * k)), ph = Mathf.Max(1, Mathf.RoundToInt(h * k)), margin = Mathf.CeilToInt(Mathf.Max(3, pw * .09f));
            if (!UiIcons.Find(s, pw, ph, margin, look, glow == 0xFFFFFFFF ? 0 : glow, out var slot)) return;
            var p = PixelOf(new Vector2(cx, cy)); float x = Mathf.Round(p.x - slot.W / 2f), y = Mathf.Round(p.y - slot.H / 2f), aw = UiIcons.Atlas.width, ah = UiIcons.Atlas.height;
            UiBatch.Add(x, y, x + slot.W, y + slot.H, c, slot.X / aw, (slot.Y + slot.H) / ah, (slot.X + slot.W) / aw, slot.Y / ah, 0, 0, Vector4.zero, Vector4.zero, new Vector4(1, 0, 0, 0));
        }

        /// <summary>One of IconStore's pictures, size units large. own: the texture it has for itself, or null when it lies in the atlas.</summary>
        private static void Painted(Rect uv, Texture2D own, float cx, float cy, float size, Look look, Color c, float hint = 0)
        {
            if (look == Look.Dim) c *= new Color(.42f, .42f, .45f); else if (look == Look.Grey) c *= new Color(.55f, .55f, .55f, .8f); Vector2 a = PixelOf(new Vector2(cx - size / 2, cy - size / 2)), b = PixelOf(new Vector2(cx + size / 2, cy + size / 2)); if (own != null) UiBatch.Picture(own);
            UiBatch.Add(a.x, a.y, b.x, b.y, c, uv.x, uv.yMax, uv.xMax, uv.y, 0, 0, new Vector4(hint, look == Look.Grey ? 1 : 0, 0, 0), Vector4.zero, new Vector4(1, own != null ? 3 : 2, 0, 0));
        }
        /// <summary>An item's icon, size units large with its middle at cx, cy; false while it is being made, and in the Classic look.</summary>
        internal static bool ItemIcon(ObjectDef def, float cx, float cy, float size, Look look = Look.Normal, Color? tint = null)
        {
            if (!Modern || def == null || look == Look.Silhouette) return false; var c = GUI.color; if (tint.HasValue) c *= tint.Value; if (Portraits.Item(def, cx, cy, size, tint, look)) return true; var s = Of(def); if (s.Valid && Renewed(s, out _, out _) || !IconStore.Item(def, out var uv)) return false; Painted(uv, null, cx, cy, size, look, c); return true;
        }
        /// <summary>The faint shape of what goes into an empty slot.</summary>
        internal static bool SlotHint(int slotType, float cx, float cy, float size)
        {
            if (!Modern || !IconStore.Item(IconStore.Hint(slotType), out var uv)) return false; Painted(uv, null, cx, cy, size, Look.Normal, GUI.color * new Color(.62f, .68f, .80f, .42f), 1); return true;
        }

        private static readonly Dictionary<ObjectDef, (bool tagged, string tag, uint color, string count, bool limited)> facts = new Dictionary<ObjectDef, (bool, string, uint, string, bool)>();
        private static (bool tagged, string tag, uint color, string count, bool limited) Facts(ObjectDef d)
        { if (!facts.TryGetValue(d, out var f)) { bool t = ItemTier.Tag(d, out string tag, out uint color); facts[d] = f = (t, tag, color, d.Xml?.Element("Doses")?.Value ?? d.Xml?.Element("Quantity")?.Value, d.Xml?.Element("QuantityLimit") != null); } return f; }
        private static readonly string[] smallNumbers = new string[256]; private static string Number(int n) => n >= 0 && n < 256 ? smallNumbers[n] ??= n.ToString() : n.ToString();
        private static void ModernItem(ObjectDef def, float x, float y, int amount, Look look, bool tier)
        {
            var f = Facts(def); if (!ItemIcon(def, x + 20, y + 20, 38, look)) ItemAt(def, x + 20, y + 20, 80, 0, look); string count = amount > 0 && f.limited ? Number(amount) : f.count;
            if (count != null) Text(x + 1, y - 1, count, 13, Ink, true, SoftWorld); if (tier && f.tagged) TierTag(f.tag, f.color, x + 40, y + 24);
        }

        // ---- what the Classic look's shapes and pictures become
        private static void ModernCut(Rect r, float size, uint rgb, float alpha, Corners corners, bool frame, float line)
        {
            float radius = size <= 0 ? 0 : Mathf.Max(size * 1.15f, Mathf.Min(6, r.height / 4)); if (frame) { Panel(r, radius, 0, 0, 0, 0, rgb == 0xFFFFFF ? Edge : Tone(rgb), alpha * (rgb == 0xFFFFFF ? .5f : .8f), Mathf.Min(line, 1.5f)); return; }
            uint cr = rgb >> 16, cg = rgb >> 8 & 255, cb = rgb & 255; int most = (int)Math.Max(cr, Math.Max(cg, cb)), least = (int)Math.Min(cr, Math.Min(cg, cb));
            if (most - least > 24 || most > 0x90) { Panel(r, radius, rgb, alpha, Blend(rgb, 0, .25f), alpha, corners: corners); return; }
            float t = most / 144f; Panel(r, radius, Blend(0x0A0D13, 0x4A566A, t), alpha * .86f, Blend(0x06080C, 0x2C3543, t), alpha * .88f, Edge, .05f + .16f * t, 1, 0, false, corners);
        }

        /// <summary>The pictures of the decagames sheet by name. x, y, w, h: where the old one would be, its own size where the caller gave none.</summary>
        private static void ModernSlice(string name, Rect r, Look look, float alpha)
        {
            var old = GUI.color; if (alpha < 1) GUI.color = new Color(old.r, old.g, old.b, old.a * alpha); bool over = look == Look.Hover, off = look == Look.Grey;
            switch (name)
            {
                case "generic_green_button": case "generic_yellow_button": ButtonFace(r, Face.Primary, over, false, !off); break;
                case "generic_gray_button": ButtonFace(r, Face.Quiet, over, false, !off); break;
                case "new_popup_header": case "new_menu_header": if (r.width > 300) { Panel(new Rect(r.x, 0, r.width, 58), 0, 0x05070B, .78f, 0x05070B, 0, corners: Corners.None); } break;
                case "popup_header_title":
                    if (r.width > 500) { Panel(new Rect(0, r.y - 14, StageUi.Width, StageUi.Height - r.y + 14), 0, 0x05070B, 0, 0x05070B, .92f, corners: Corners.None); } else Tile(new Rect(r.x + 18, r.y + 11, r.width - 36, r.height - 22), 9, over ? 1 : 0); break;
                case "popup_content_decoration2": if (r.width >= 700) Panel(r, 0, 0x0B0E14, .55f, 0x0B0E14, .7f, Edge, .08f, corners: Corners.None); else if (r.height < 90 && r.width > 150 && r.y < 60) break; else if (r.width > 120) Card(r, 10); else SlotBox(r); break;
                case "popup_content_decoration3": case "popup_content_decoration": SlotBox(r); break;
                case "popup_background_simple": Card(r, 12, true); break;
                case "new_popup_background_simple": case "new_black_popup_background_simple": Card(r, 10); break;
                case "tab_inset_content_background": case "popup_content_inset": Well(r, 8, .42f); break;
                case "modal_header_title": case "shop_title_background": case "shop_box_button_background": break;
                case "tab_button_borderless": Panel(r, 7, 0x4A566A, .75f, 0x2C3543, .8f, AccentLight, .5f); break;
                case "scrollbar_background": Panel(new Rect(r.x + 5, r.y + 2, 7, r.height - 4), 3.5f, 0x05070A, .6f, 0x05070A, .6f); break;
                case "scrollbar_slider": Panel(new Rect(r.x + 4, r.y + 3, 7, r.height - 6), 3.5f, over ? AccentLight : 0x8793A8, .9f, 0x667187, .9f); break;
                default: string g = SliceGlyph(name); if (g != null) { float n = Mathf.Min(r.width, r.height) / 2; uint c = name == "delete_char_button" || name == "close_button" ? 0xFF8A80u : name.StartsWith("star_") ? AccentLight : Ink; Round3(new Rect(r.center.x - n, r.center.y - n, 2 * n, 2 * n), over); Glyph(g, r.center.x, r.center.y, n * 1.1f, c); } break;
            }
            GUI.color = old;
        }
        private static void Round3(Rect r, bool over) { float lit = Ease(IdOf(r, 15), over); Glow(r, r.width / 2, 4, 0, .4f, false, 1); Panel(r, r.width / 2, Blend(0x343D4C, 0x5A6578, lit), .92f, Blend(0x1C222D, 0x38414F, lit), .94f, Blend(Edge, AccentLight, lit), .32f + .4f * lit, 1, .06f); }
        private static string SliceGlyph(string name)
        {
            switch (name) { case "tab_info_button": case "info_button": case "fame_char_button": return "info"; case "resourcesAddButton": return "plus"; case "close_button": case "delete_char_button": return "close"; case "star_yellow_button": return "star"; case "star_red_button": return "starred"; default: return null; }
        }
    }
}
