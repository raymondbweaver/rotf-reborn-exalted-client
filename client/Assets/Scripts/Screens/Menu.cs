using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>
    /// What the menu screens share: ScreenBase, AccountScreen's frame, LegendsTab, CreditDisplay, item rows and tooltips. The AIR client places
    /// menus by stageWidth and stageHeight, so W and H stand in for them and the numbers copy over. Its own window stretched an 800 x 600 stage;
    /// here a wider or taller window only gets more room (StageUi).
    /// </summary>
    internal static class Menu
    {
        public static float H => StageUi.Height;
        public static float W => StageUi.Width;
        public static float Mid => StageUi.Width / 2;
        public const uint Grey = 0xB3B3B3, White = 0xFFFFFF, Orange = 0xFC8642, Green = 0x5EB531, FameYellow = 0xFFC800, Line = 0x545454;
        /// <summary>DropShadowFilter(0, 0, 0, 1, 8, 8) and (0, 0, 0, 1, 4, 4).</summary>
        public static readonly Fx Shadow8 = Fx.Shadow(0, 0, 0, 1, 8), Shadow4 = Fx.Shadow(0, 0, 0, 1, 4);

        private static GameContext Ctx => GameApp.Context;
        public static ISprites Sprites => Ctx.Get<ISprites>();
        public static ObjectDef Def(int type) => type <= 0 ? null : Ctx.Get<IGameData>()?.Object(type);

        // ---- backgrounds
        private static readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        private static Texture2D File(string name)
        {
            if (pictures.TryGetValue(name, out var t)) return t;
            t = new Texture2D(2, 2, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            t.LoadImage(System.IO.File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "Screens", name + ".png")));
            return pictures[name] = t;
        }
        /// <summary>A rendered vector symbol of StreamingAssets/Screens.</summary>
        public static void Symbol(string name, Rect r) { if (Ui.Repaint) Ui.Tex(r, File(name)); }
        /// <summary>
        /// One of the 800 x 600 title pictures over the whole window, never stretched: it covers the window and is cropped evenly. With strip, a window
        /// wider than 4:3 crops nothing off the top and bottom: the picture stands in the middle and its outer strip units (the flames beside the
        /// logo) go on to both sides, folded back and forth so no seam shows.
        /// </summary>
        public static void Backdrop(string name, float strip = 0)
        {
            if (!Ui.Repaint) return;
            var t = Sprites?.Picture(name); Ui.Fill(new Rect(0, 0, W, H), 0); if (t == null) return;
            float k = Mathf.Max(W / 800, H / 600), px = StageUi.Scale;
            if (strip <= 0 || W / H <= 800 / 600f) { float w = W / k / 800, h = H / k / 600; Ui.Tex(new Rect(0, 0, W, H), t, new Rect((1 - w) / 2, (1 - h) / 2, w, h)); return; }
            float size = H / 600, wide = Mathf.Round(800 * size * px) / px, step = Mathf.Round(strip * size * px) / px, left = Mathf.Round((W - wide) / 2 * px) / px, u = strip / 800;
            Ui.Tex(new Rect(left, 0, wide, H), t);
            // the first fold is a mirror image, so the edge meets itself; each next one turns again
            for (int i = 0; left - i * step > 0; i++)
            {
                bool mirrored = i % 2 == 0;
                Ui.Tex(new Rect(left - (i + 1) * step, 0, step, H), t, mirrored ? new Rect(u, 0, -u, 1) : new Rect(0, 0, u, 1));
                Ui.Tex(new Rect(left + wide + i * step, 0, step, H), t, mirrored ? new Rect(1, 0, -u, 1) : new Rect(1 - u, 0, u, 1));
            }
        }
        /// <summary>ScreenBase: the dimmed forest.</summary>
        public static void Base() { if (Ui.Modern) { Ui.Scene(3.4f, .62f); return; } Backdrop("TitleView_TitleScreenBackground"); Ui.Fill(new Rect(0, 0, W, H), 0x2B2B2B, .8f); }

        /// <summary>AccountScreen.makeLayers and positionDecorations: the bars at the top and bottom, and the screen's title.</summary>
        public static void Frame(string title, float titleY = 13)
        {
            Ui.Slice("new_popup_header", 0, -58.5f, W); BottomBar(); Ui.Slice("popup_content_decoration2", Mid - 100, -17, 200, 75);
            if (Ui.Modern) { if (title != "") { Ui.Caps(Mid - 300, 15, title, 25, Ui.Ink, Align.Center, 600, .16f); float w = Ui.CapsWidth(title, 25, .16f); for (int s = -1; s <= 1; s += 2) Ui.Fill(new Rect(Mid + s * (w / 2 + 34) - 18, 31, 36, 1.2f), Ui.Accent, .8f); } return; }
            Text(Mid, titleY, title, 24, White, true, null);
        }
        public static void BottomBar() => Ui.Slice("popup_header_title", W >= 800 ? 0 : (W - 800) / 2, H - 100, Mathf.Max(800, W));
        /// <summary>The line under the tabs.</summary>
        public static void Rule() { if (Ui.Modern) Ui.Hair(0, 99, W, .35f); else Ui.Fill(new Rect(0, 99, W, 2), Line); }
        /// <summary>A text with its middle at x (x = middle - width / 2 all over the AIR screens).</summary>
        public static void Text(float x, float y, string text, float size, uint color, bool bold, Fx fx) => Ui.Text(x - Ui.Metrics(text, size, bold).x / 2, y, text, size, color, bold, fx);
        /// <summary>The same with its right edge at x.</summary>
        public static void TextTo(float x, float y, string text, float size, uint color, bool bold, Fx fx) => Ui.Text(x - Ui.Metrics(text, size, bold).x, y, text, size, color, bold, fx);

        public static bool GreenButton(float x, float y, string label, float width = 100, bool enabled = true) => Button("generic_green_button", x, y, label, width, enabled);
        public static bool GreyButton(float x, float y, string label, float width = 100) => Button("generic_gray_button", x, y, label, width, true);
        private static bool Button(string art, float x, float y, string label, float width, bool enabled)
        {
            if (enabled) return Ui.SliceButton(art, x, y, width, label, 19, White, Ui.Label1);
            var c = GUI.color; GUI.color = new Color(c.r, c.g, c.b, c.a * .1f); Ui.SliceButton(art, x, y, width, label, 19, White, Ui.Label1, true, false); GUI.color = c; return false; // SliceScalingButton.setEnabled
        }

        /// <summary>Three embers that light up one after the other: the server is working.</summary>
        public static void Waiting(float x, float y) { for (int i = 0; i < 3; i++) { float k = Mathf.Pow(.5f + .5f * Mathf.Sin(Time.unscaledTime * 4.2f - i * .9f), 2); Ui.Glow(new Rect(x - 20 + i * 18, y - 2, 4, 4), 2, 9, Ui.Accent, .75f * k, true); Ui.Mark(5, x - 18 + i * 18, y, 2.6f + 1.2f * k, Ui.AccentLight, .35f + .65f * k); } }

        /// <summary>LegendsTab.</summary>
        public static bool Tab(float x, float y, string name, int size, bool selected, uint idle, uint chosen)
        {
            var m = Ui.Metrics(name, size, true); bool click = Ui.Click(new Rect(x + 2, y, m.x, m.y), out bool over, out bool down);
            if (Ui.Modern) { float on = Ui.Ease(Ui.IdOf(new Rect(x, y, 9, 9), 41), selected, 14); Ui.Text(x + 2, y, name, size, selected ? Ui.Ink : over ? 0xDDE4F0 : Ui.Faint, true, Ui.Soft); if (on > .01f) { var line = new Rect(x + 4 + m.x / 2 * (1 - on), 97.5f, (m.x - 4) * on, 2.5f); Ui.Glow(line, 1, 5, Ui.Accent, .6f * on); Ui.Panel(line, 1.2f, Ui.AccentLight, 1, Ui.Accent, 1); } return click; }
            Ui.Text(x + 2, y, name, size, over ? 0xFCCB19 : selected || down ? chosen : idle, true, Shadow8); return click;
        }

        /// <summary>CreditDisplay with its right edge at x: fame, then gold.</summary>
        public static void Credits(float x, float y, int credits, int fame)
        {
            if (Ui.Modern)
            {
                string cs = credits.ToString(), fs = fame.ToString(); float cw = Ui.Measure(cs, 17, true).x, fw = Ui.Measure(fs, 17, true).x; var a = new Rect(x - 12 - cw - 34, y + 3, cw + 34, 26); var b = new Rect(a.x - 8 - fw - 34, y + 3, fw + 34, 26);
                Ui.Card(a, 13); Ui.Art(1, a.x + 14, a.center.y, 20); Ui.Text(a.x + 24, Ui.MiddleY(a.center.y, 17, true), cs, 17, White, true, Ui.Soft); Ui.Card(b, 13); Ui.Art(2, b.x + 14, b.center.y, 20); Ui.Text(b.x + 24, Ui.MiddleY(b.center.y, 17, true), fs, 17, White, true, Ui.Soft); return;
            }
            string c = credits.ToString(), f = fame.ToString(); var cm = Ui.Metrics(c, 18, true); var fm = Ui.Metrics(f, 18, true);
            Ui.Icon(Ui.Sheet("lofiObj3", 225), x - 40, y, 40); Ui.Text(x - 40 - cm.x + 8, y + 20 - cm.y / 2, c, 18, White, true, Ui.ShadowStrong);
            float fx = x - 82 - cm.x; FameIcon(fx, y); Ui.Text(fx - fm.x + 8, y + 8, f, 18, White, true, Ui.ShadowStrong);
        }
        /// <summary>FameUtil.getFameIcon: 40 x 40 with its margin.</summary>
        public static void FameIcon(float x, float y, int size = 40) => Ui.Icon(Ui.Sheet("lofiObj3", 224), x, y, size);

        // ---- stars
        private static readonly float[] star = { 0, 4.55f, 4.1f, 3.95f, 6, 0, 7.85f, 3.95f, 12, 4.55f, 9, 7.65f, 9.7f, 12, 6, 9.9f, 2.25f, 12, 3, 7.65f };
        private static readonly Dictionary<int, float[]> starSizes = new Dictionary<int, float[]>();
        /// <summary>StarGraphic, 12 x 12 at scale 1, with the usual soft edge.</summary>
        public static void Star(float x, float y, uint color, float scale = 1, bool shadow = true)
        {
            if (!Ui.Repaint) return;
            int id = 70000 + Mathf.RoundToInt(scale * 100); if (!starSizes.TryGetValue(id, out var p)) starSizes[id] = p = Array.ConvertAll(star, v => v * scale);
            float size = 12 * scale;
            if (shadow) for (int i = 0; i < 4; i++) Ui.Shape(id, x + (i % 2 * 2 - 1), y + (i / 2 * 2 - 1), size, size, p, 0, .3f);
            Ui.Shape(id, x, y, size, size, p, color);
        }

        // ---- characters
        /// <summary>CharacterFactory.makeIcon at x, y: the picture's own corner is 6 further, its size is IconSize.</summary>
        public static void Character(Skin s, float x, float y, int size, int tex1 = 0, int tex2 = 0, Color? tint = null)
        { if (Drawn(s, x + 6, y + 6, size, tint)) return; if (s != null && Sprites != null) Ui.Icon(Sprites.Character(s.File, s.Index, 0, CharAction.Stand, 0, tex1, tex2), x - 6, y - 6, size, 0, Look.Normal, tint); }
        public static Vector2 CharacterSize(Skin s, int size) { int side = s == null ? 8 : s.Is16 ? 16 : 8; float k = 5 * size / 100f; return new Vector2((int)(side * k) + 12, (int)(side * k) + 7); }
        /// <summary>The Modern look: a picture of the 3D figure in the place of the small one, whose corner is x, y.</summary>
        private static bool Drawn(Skin s, float x, float y, int size, Color? tint) { if (s == null || !Ui.Modern || !Ui.Repaint) return false; float w = 5 * size / 100f * (s.Is16 ? 16 : 8); return Hud.Portraits.Draw(s.File, s.Index, x + w / 2, y + w / 2, w * 1.2f, tint); }
        /// <summary>CharacterFactory.makeWalkingIcon: two frames, 200 ms each. x, y is the redrawn bitmap's corner.</summary>
        public static void Walking(Skin s, float x, float y, int size, int tex1 = 0, int tex2 = 0, float alpha = 1)
        { if (Drawn(s, x + 12, y + 12, size, new Color(1, 1, 1, alpha))) return; if (s != null && Sprites != null) Ui.Icon(Sprites.Character(s.File, s.Index, 0, CharAction.Walk, Ctx.Now / 200 % 2 == 0 ? .5f : 0, tex1, tex2), x, y, size, 0, Look.Normal, new Color(1, 1, 1, alpha)); }

        // ---- items
        // EquipmentTile.setType: the grey picture of an empty slot by its slot type.
        private static readonly Dictionary<int, (string sheet, int index)> slotArt = new Dictionary<int, (string, int)>
        {
            [1] = ("lofiObj5", 48), [2] = ("lofiObj5", 96), [3] = ("lofiObj5", 80), [4] = ("lofiObj6", 80), [5] = ("lofiObj6", 112), [6] = ("lofiObj5", 0), [7] = ("lofiObj5", 32), [8] = ("lofiObj5", 64), [9] = ("lofiObj", 44), [11] = ("lofiObj6", 64),
            [12] = ("lofiObj6", 160), [13] = ("lofiObj6", 32), [14] = ("lofiObj5", 16), [15] = ("lofiObj6", 48), [16] = ("lofiObj6", 96), [17] = ("lofiObj5", 112), [18] = ("lofiObj6", 128), [19] = ("lofiObj6", 0), [20] = ("lofiObj6", 16), [21] = ("lofiObj6", 144),
            [22] = ("lofiObj6", 176), [23] = ("lofiObj6", 192), [24] = ("lofiObj3", 540), [25] = ("lofiObj3", 555), [27] = ("lofiObj6", 224), [28] = ("lofiObj6", 208),
        };
        /// <summary>EquippedGrid without interaction. Returns the slot under the mouse, or -1.</summary>
        public static int Worn(float x, float y, int[] items, int[] slotTypes)
        {
            int over = -1;
            for (int i = 0; i < 4; i++)
            {
                var r = new Rect(x + i * 44, y, 40, 40); if (Ui.Over(r)) over = i;
                if (!Ui.Repaint) continue;
                if (Ui.Modern) Ui.SlotBox(r, 0, Ui.Rarity(i < items.Length ? Def(items[i]) : null), over == i); else Ui.Cut(r, 4, Line, 1, i == 0 ? Corners.TL | Corners.BL : i == 3 ? Corners.TR | Corners.BR : Corners.None); var def = i < items.Length ? Def(items[i]) : null;
                if (def != null) Ui.ItemTile(def, r.x, r.y); else if (slotTypes != null && i < slotTypes.Length && slotArt.TryGetValue(slotTypes[i], out var a) && !(Ui.Repaint && Ui.SlotHint(slotTypes[i], r.x + 20, r.y + 20, 34))) Ui.IconAt(Ui.Sheet(a.sheet, a.index), r.x + 20, r.y + 20, 80, 0, Look.Silhouette);
            }
            return over;
        }
        /// <summary>InventoryGrid without interaction, from item number first.</summary>
        public static void Bag(float x, float y, int[] items, int first)
        {
            if (!Ui.Repaint) return;
            for (int i = 0; i < 8; i++)
            {
                var r = new Rect(x + i % 4 * 44, y + i / 4 * 44, 40, 40); if (Ui.Modern) Ui.SlotBox(r, 0, Ui.Rarity(first + i < items.Length ? Def(items[first + i]) : null)); else Ui.Cut(r, 4, Line, 1, i == 0 ? Corners.TL : i == 3 ? Corners.TR : i == 4 ? Corners.BL : i == 7 ? Corners.BR : Corners.None);
                var def = first + i < items.Length ? Def(items[first + i]) : null; if (def != null) Ui.ItemTile(def, r.x, r.y); else if (Ui.Modern) Text(r.x + 20, Ui.MiddleY(r.y + 20, 15, true), (i + 1).ToString(), 15, Ui.Faint, true, null); else Text(r.x + 20, r.y + 2, (i + 1).ToString(), 26, 0x363636, true, null);
            }
        }

        // ---- tooltips. A screen sets one while drawing; it is drawn over everything at the end.
        private static Action<Rect> tip; private static Vector2 tipSize; private static uint tipLine;
        /// <summary>ToolTip: content of that size, drawn with 0, 0 at the rectangle's corner.</summary>
        public static void Tip(float width, float height, Action<Rect> draw, uint line = White) { if (!Ui.Repaint) return; tip = draw; tipSize = new Vector2(width, height); tipLine = line; }
        /// <summary>TextToolTip.</summary>
        public static void Tip(string title, string text, float width = 225)
        {
            var a = Ui.Metrics(title, 20, true, width); float top = string.IsNullOrEmpty(title) ? 0 : a.y + 8; var b = string.IsNullOrEmpty(text) ? Vector2.zero : Ui.Measure(text, 14, false, width);
            Tip(width, top + (b.y > 0 ? b.y + 4 : -8), r => { if (top > 0) Ui.Text(r.x, r.y, title, 20, White, true, Ui.Shadow, Align.Left, width, true); Ui.Text(r.x, r.y + top, text, 14, Grey, false, Ui.Shadow, Align.Left, width, true); }, 0x9B9B9B);
        }
        public static void DrawTip()
        {
            if (!Ui.Repaint || tip == null) return;
            var m = Ui.Mouse; float w = tipSize.x + 12, h = tipSize.y + 12; // ToolTip.position, in halves and thirds of the stage
            float x = m.x < Mid ? m.x + 12 : m.x - w - 1, y = Mathf.Max(12, m.y < H / 3 ? m.y + 12 : m.y - h - 1);
            var back = new Rect(x - 6, y - 6, w, h);
            if (Ui.Modern) Ui.Card(new Rect(back.x - 3, back.y - 3, w + 6, h + 6), 9, true);
            else { for (int i = 4; i > 0; i--) Ui.Cut(new Rect(back.x - i, back.y - i, w + 2 * i, h + 2 * i), 4 + i, 0, .12f); Ui.Cut(back, 4, 0x363636); Ui.CutFrame(back, 4, 2, tipLine); }
            var t = tip; tip = null; t(new Rect(x, y, tipSize.x, tipSize.y));
        }
        /// <summary>LineBreakDesign.</summary>
        public static void Break(float x, float y, float width)
        {
            if (Ui.Modern) { Ui.Hair(x, y, width); return; }
            Ui.Fill(new Rect(x, y - 1, width, 2), 0x1C1C1C); var d = new float[] { 0, 4, 4, 0, 8, 4, 4, 8 };
            Ui.Shape(702, x - 4, y - 4, 8, 8, d, 0x1C1C1C); Ui.Shape(702, x + width - 4, y - 4, 8, 8, d, 0x1C1C1C);
        }
    }
}
