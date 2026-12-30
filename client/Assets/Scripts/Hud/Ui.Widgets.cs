using System;
using RotfReborn.Hud;
using UnityEngine;

namespace RotfReborn
{
    public static partial class Ui
    {
        // ---- mouse
        // Named after its place on the screen, not GetControlID's running number: some windows take their events early and draw late, and one control
        // must have one id in both
        internal static int IdOf(Rect r, int kind = 1)
        {
            var a = PixelOf(r.position); int id = unchecked(((((int)a.x * 397) ^ (int)a.y) * 397 ^ (int)(r.width * 8)) * 397 ^ (int)(r.height * 8) + kind); return id == 0 ? kind : id;
        }

        /// <summary>A click inside r: pressed and let go there. down: held right now over r. Takes the mouse events, so nothing behind r gets them.</summary>
        public static bool Click(Rect r, out bool over, out bool down, bool enabled = true)
        {
            int id = IdOf(r); var e = Event.current; bool click = false; over = Over(r) && (GUIUtility.hotControl == 0 || GUIUtility.hotControl == id);
            if (!enabled || !GUI.enabled) { over = down = false; if (e.isMouse && GUIUtility.hotControl == id) GUIUtility.hotControl = 0; if (e.type == EventType.MouseDown && Over(r)) e.Use(); return false; }
            if (e.type == EventType.MouseDown && e.button == 0 && over) { GUIUtility.hotControl = id; e.Use(); }
            else if (e.type == EventType.MouseUp && GUIUtility.hotControl == id) { GUIUtility.hotControl = 0; click = Over(r); e.Use(); }
            else if (e.type == EventType.MouseDrag && GUIUtility.hotControl == id) e.Use();
            down = over && GUIUtility.hotControl == id; return click;
        }
        public static bool Click(Rect r) => Click(r, out _, out _);
        /// <summary>SoundEffectLibrary.play('button_click').</summary>
        public static void ClickSound() => GameApp.Context.Get<IAudio>()?.Sfx("button_click");
        /// <summary>Call for a window's whole area after its controls: clicks on it go no further (no shooting through a panel).</summary>
        public static void Block(Rect r) { var e = Event.current; if ((e.type == EventType.MouseDown || e.type == EventType.ScrollWheel) && Over(r)) e.Use(); }

        // ---- buttons
        /// <summary>com...ui.TextButton: white cut-edge box, dark bold text; yellow under the mouse, grey when disabled. width 0: as wide as its text + 12.</summary>
        public static Vector2 TextButtonSize(string text, int size, float width = 0)
        { var m = Metrics(text, size, true); return new Vector2(width > 0 ? width : m.x + 12, Measure(text, size, true).y + 8); }
        public static bool TextButton(float x, float y, int size, string text, float width = 0, bool enabled = true)
        {
            var z = TextButtonSize(text, size, width); var r = new Rect(x, y, z.x, z.y); bool click = Click(r, out bool over, out _, enabled);
            if (Modern) ButtonFace(r, FaceOf(text), over, GUIUtility.hotControl == IdOf(r), enabled); else Cut(r, 4, !enabled ? 0x7F7F7Fu : over ? 0xFFDC85u : 0xFFFFFFu);
            Text(x + z.x / 2 - Measure(text, size, true).x / 2 - 2, y + 1, text, size, 0x363636, true, Modern ? Soft : null, alpha: Modern && !enabled ? .5f : 1);
            if (click) ClickSound(); return click;
        }
        /// <summary>The bare face of such a button, for those that show more than a word.</summary>
        public static void Plate(Rect r, bool over, bool enabled = true) { if (Modern) ButtonFace(r, Face.Primary, over, false, enabled); else Cut(r, 4, !enabled ? 0x7F7F7Fu : over ? 0xFFDC85u : 0xFFFFFFu); }

        /// <summary>com...ui.ClickableText: a text that turns yellow under the mouse. align: x is its left end, middle or right end.</summary>
        public static bool ClickText(float x, float y, string text, int size, bool bold = false, uint color = 0xFFFFFF, Align align = Align.Left, bool enabled = true)
        {
            var m = Metrics(text, size, bold); if (align != Align.Left) x -= align == Align.Center ? m.x / 2 : m.x;
            bool click = Click(new Rect(x, y, m.x, m.y), out bool over, out _, enabled);
            Text(x, y, text, size, !enabled ? 0xB3B3B3 : over ? 0xFFDC85 : color, bold, Shadow);
            if (click) ClickSound(); return click;
        }

        /// <summary>
        /// decagames SliceScalingButton: art is a name of the UI sheet ("generic_green_button", "generic_gray_button", "tab_info_button"...).
        /// Lighter under the mouse, 0.9 of its size while pressed, grey when disabled (off: another look then; setEnabled(false) keeps the colour at alpha 0.1). size: the label's font size (19 as setLabel gives it).
        /// </summary>
        public static bool SliceButton(string art, float x, float y, float width, string label = null, float size = 19, uint color = 0xFFFFFF, Fx fx = null, bool bold = true, bool enabled = true, float height = 0, Look off = Look.Grey)
        {
            var z = SliceSize(art); float w = width > 0 ? Mathf.Round(width) : z.x, h = height > 0 ? height : z.y;
            bool click = Click(new Rect(x, y, w, h), out bool over, out bool down, enabled); float s = down ? .9f : 1;
            if (Modern && art.StartsWith("generic_", StringComparison.Ordinal)) { if (Repaint) ButtonFace(new Rect(x, y, w, h), art == "generic_gray_button" ? Face.Quiet : Face.Primary, over, down, enabled); }
            else if (s < 1) Slice(art, x + w * .05f, y + h * .05f, w, h, Look.Hover, 1, s);
            else Slice(art, x, y, w, h, !enabled ? off : over ? Look.Hover : Look.Normal);
            if (!string.IsNullOrEmpty(label))
            {
                var m = Measure(label, size, bold); // UILabel.textWidth is Flash's + 4
                Text(x + (w - m.x - 4) / 2, y + (h - m.y) / 2 - 2, label, size, color, bold, Modern ? Soft : fx, alpha: Modern && !enabled ? .5f : 1);
            }
            if (click) ClickSound(); return click;
        }

        /// <summary>com...ui.IconButton: a sheet picture 16 units large at x, y, yellowish under the mouse. True when clicked; over tells the caller to show its tooltip.</summary>
        public static bool IconButton(SpriteRef icon, float x, float y, out bool over)
        {
            bool click = Click(new Rect(x, y, 16, 16), out over, out _);
            if (icon.Valid) Icon(icon, x - 12, y - 12, 320 / icon.Width, 0, Look.Normal, over ? new Color(1, 220 / 255f, 133 / 255f) : (Color?)null);
            return click;
        }
    }

    /// <summary>com...ui.Scrollbar: a grey track with two arrows. Keep one per list, call Draw every event. Pos is 0..1.</summary>
    public sealed class UiScrollbar
    {
        public float Pos { get => pos; set => pos = Mathf.Clamp01(value); }
        private float pos, grab; private int held, last; // held: 1 indicator, 2 up, 3 down
        private static readonly int hint = "UiScrollbar".GetHashCode();
        /// <summary>The list's shift in units: what its y goes up by.</summary>
        public float Offset(float visible, float total) => Mathf.Round(pos * Mathf.Max(0, total - visible));

        /// <summary>visible and total are the list's window and content height. wheel: where the mouse wheel scrolls this list (as the AIR bar's parent).</summary>
        public void Draw(float x, float y, float width, float height, float visible, float total, Rect wheel = default, float speed = 1)
        {
            var e = Event.current; int id = Ui.IdOf(new Rect(x, y, width, height), hint), arrow = (int)(width * .75f);
            var track = new Rect(x, y + arrow + 5, width, height - arrow * 2 - 10); if (total <= 0) total = visible;
            float size = Mathf.Max(width, Mathf.Min(track.height, (int)(visible / total * track.height))), room = track.height - size, jump = total > visible ? visible / (total - visible) : 0;
            var knob = new Rect(x, track.y + pos * room, width, size); Rect up = new Rect(x, y, width, arrow), low = new Rect(x, y + height - arrow, width, arrow);
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                held = Ui.Over(knob) ? 1 : Ui.Over(up) ? 2 : Ui.Over(low) ? 3 : 0;
                if (held != 0) { GUIUtility.hotControl = id; grab = Ui.Mouse.y - knob.y; last = Environment.TickCount; e.Use(); }
                else if (Ui.Over(track)) { Pos += Ui.Mouse.y < knob.y ? -jump : jump; e.Use(); }
            }
            else if (GUIUtility.hotControl == id)
            {
                if (e.type == EventType.MouseUp) { GUIUtility.hotControl = 0; held = 0; e.Use(); }
                else if (e.type == EventType.MouseDrag && held == 1) { if (room > 0) Pos = (Ui.RealMouse.y - grab - track.y) / room; e.Use(); }
                else if (e.type == EventType.Repaint && held > 1 && room > 0)
                { int now = Environment.TickCount; Pos += (height - width * 3) * (now - last) / 1000f * (held == 2 ? -speed : speed) / room; last = now; }
            }
            if (e.type == EventType.ScrollWheel && jump > 0 && (Ui.Over(wheel) || Ui.Over(new Rect(x, y, width, height)))) { Pos += jump * .2f * Mathf.Sign(e.delta.y); e.Use(); }
            if (!Ui.Repaint) return;
            bool held1 = GUIUtility.hotControl == id;
            if (Ui.Modern)
            {
                float w = Mathf.Min(7, width), mx = x + (width - w) / 2; bool lit = Ui.Over(knob) || held1 && held == 1; Ui.Panel(new Rect(mx, track.y, w, track.height), w / 2, 0x05070A, .55f, 0x05070A, .55f, Ui.Edge, .10f);
                Ui.Panel(new Rect(mx, track.y + pos * room, w, size), w / 2, lit ? Ui.AccentLight : 0x8793A8, .95f, lit ? Ui.Accent : 0x5F6A7F, .95f);
                Ui.Glyph("up", x + width / 2, y + arrow / 2f, width * .8f, Ui.Over(up) || held1 && held == 2 ? Ui.AccentLight : Ui.Faint); Ui.Glyph("down", x + width / 2, low.center.y, width * .8f, Ui.Over(low) || held1 && held == 3 ? Ui.AccentLight : Ui.Faint); return;
            }
            Ui.Fill(track, 0x3F3F3F);
            Ui.Shape(100 + (int)width, x, y, width, arrow, new[] { 0, arrow, width / 2, 0, width, arrow }, Ui.Over(up) || held1 && held == 2 ? 0xA4A4A4u : 0x525252);
            Ui.Shape(200 + (int)width, x, low.y, width, arrow, new[] { 0, 0, width, 0, width / 2, arrow }, Ui.Over(low) || held1 && held == 3 ? 0xA4A4A4u : 0x525252);
            Ui.Fill(new Rect(x, track.y + pos * room, width, size), Ui.Over(knob) || held1 && held == 1 ? 0xC6C6C6u : 0x636363);
        }
    }

    /// <summary>decagames UIScrollbar: the diamond-ended slider of the UI sheet, 17 wide. Keep one per list.</summary>
    public sealed class UiSlider
    {
        private float at = 1, grab, wish; // the slider's y in the bar
        private static readonly int hint = "UiSlider".GetHashCode();
        public float Offset { get; private set; }
        public void Reset() { at = 1; Offset = 0; }

        /// <summary>height: the bar's and the list window's height. content: the list's height. Returns the list's shift upward in units.</summary>
        public float Draw(float x, float y, float height, float content, Rect wheel = default)
        {
            var e = Event.current; int id = Ui.IdOf(new Rect(x, y, 19, height), hint); float size = height;
            if (content > height) { size = (int)((1 - (content - height) / height * .5f) * height); if (size < 39) size = 39; } else at = 1;
            int room = (int)(height - size); var knob = new Rect(x + 1, y + at, 17, size); wish = at;
            if (e.type == EventType.MouseDown && e.button == 0 && Ui.Over(knob)) { GUIUtility.hotControl = id; grab = Ui.Mouse.y - knob.y; e.Use(); }
            else if (GUIUtility.hotControl == id && e.type == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
            else if (GUIUtility.hotControl == id && e.type == EventType.MouseDrag) { wish = Ui.RealMouse.y - grab - y; e.Use(); }
            else if (e.type == EventType.ScrollWheel && content > height && (Ui.Over(wheel) || Ui.Over(new Rect(x, y, 19, height)))) { wish = at + Mathf.Sign(e.delta.y) * 3 * 1.3f; e.Use(); }
            if (wish != at) at = Mathf.Clamp(wish, 0, Mathf.Max(0, room));
            Offset = room > 0 ? Mathf.Round((content - height) * Mathf.Min(at, room) / room) : 0;
            Ui.Slice("scrollbar_background", x, y, 17, height); Ui.Slice("scrollbar_slider", x + 1, y + at, 0, size);
            return Offset;
        }
    }

    /// <summary>
    /// One line of input text (SimpleText with input true): Myriad, caret, selection, clipboard. Draws only the text and caret; draw the box yourself.
    /// While it has the focus IInput.Captured is set, so keys do not play the game.
    /// </summary>
    public sealed class UiInput
    {
        public string Text = ""; public int MaxLength = 0; public bool Password;
        /// <summary>Flash's TextField.restrict as a test, or null.</summary>
        public Func<char, bool> Allow;
        private int caret, anchor; private float shift; private static UiInput focus; private float blink;
        public bool Focused { get => focus == this; set { if (value) { focus = this; caret = Text.Length; anchor = 0; blink = Time.realtimeSinceStartup; } else if (focus == this) focus = null; Capture(); } }
        /// <summary>Another text, the caret at its end and nothing selected: a chat line opened with "/tell Name ".</summary>
        public void Set(string text) { Text = text ?? ""; caret = anchor = Text.Length; }
        private static void Capture() { var i = GameApp.Context?.Get<IInput>(); if (i != null) i.Captured = focus != null; }

        /// <summary>True when Enter was pressed. Tab and Escape are left to the caller (look at Event.current before calling).</summary>
        public bool Draw(Rect r, float size, uint color, bool bold = false, Fx fx = null)
        {
            var e = Event.current; int id = Ui.IdOf(r, 7); bool enter = false; caret = Mathf.Min(caret, Text.Length); anchor = Mathf.Min(anchor, Text.Length);
            string shown = Password ? new string('*', Text.Length) : Text; float X(int i) => Ui.Measure(shown.Substring(0, i), size, bold).x;
            int Hit(float mx) { int n = 0; while (n < shown.Length && (X(n) + X(n + 1)) / 2 < mx - r.x - 2 + shift) n++; return n; }
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (Ui.Over(r)) { if (focus != this) Focused = true; caret = anchor = Hit(Ui.Mouse.x); if (e.clickCount == 2) { anchor = 0; caret = Text.Length; } GUIUtility.hotControl = id; e.Use(); }
                else if (focus == this) Focused = false;
            }
            else if (GUIUtility.hotControl == id && e.type == EventType.MouseDrag) { caret = Hit(Ui.RealMouse.x); e.Use(); }
            else if (GUIUtility.hotControl == id && e.type == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
            else if (focus == this && e.type == EventType.KeyDown) enter = Key(e);
            if (Ui.Repaint)
            {
                float cx = X(caret), view = r.width - 6; if (cx - shift > view) shift = cx - view; if (cx < shift) shift = cx; if (X(shown.Length) < view) shift = 0;
                using (Ui.Clip(r))
                {
                    float line = Ui.Measure("X", size, bold).y;
                    if (focus == this && anchor != caret) Ui.Fill(new Rect(r.x + 2 - shift + X(Mathf.Min(anchor, caret)), r.y + 2, Mathf.Abs(X(anchor) - cx), line), 0x3A6EA5);
                    Ui.Text(r.x - shift, r.y, shown, size, color, bold, fx);
                    if (focus == this && (int)((Time.realtimeSinceStartup - blink) * 2) % 2 == 0) Ui.Fill(new Rect(r.x + 2 - shift + cx, r.y + 2, 1, line), color);
                }
            }
            return enter;
        }

        private bool Key(Event e)
        {
            int lo = Mathf.Min(caret, anchor), hi = Mathf.Max(caret, anchor); bool ctrl = e.control || e.command; blink = Time.realtimeSinceStartup;
            void Put(string s)
            {
                Text = Text.Remove(lo, hi - lo); var ok = new System.Text.StringBuilder();
                foreach (char c in s) if (c >= ' ' && c != 127 && (Allow == null || Allow(c)) && (MaxLength <= 0 || Text.Length + ok.Length < MaxLength)) ok.Append(c);
                Text = Text.Insert(lo, ok.ToString()); caret = anchor = lo + ok.Length;
            }
            void Go(int to) { caret = Mathf.Clamp(to, 0, Text.Length); if (!e.shift) anchor = caret; }
            switch (e.keyCode)
            {
                case KeyCode.Return: case KeyCode.KeypadEnter: e.Use(); return true;
                case KeyCode.Tab: case KeyCode.Escape: return false;
                case KeyCode.LeftArrow: Go(caret - 1); e.Use(); return false;
                case KeyCode.RightArrow: Go(caret + 1); e.Use(); return false;
                case KeyCode.Home: Go(0); e.Use(); return false;
                case KeyCode.End: Go(Text.Length); e.Use(); return false;
                case KeyCode.Backspace: if (lo == hi && lo > 0) lo--; Put(""); e.Use(); return false;
                case KeyCode.Delete: if (lo == hi && hi < Text.Length) hi++; Put(""); e.Use(); return false;
            }
            if (ctrl && e.keyCode != KeyCode.None && !e.alt)
            {
                if (e.keyCode == KeyCode.A) { anchor = 0; caret = Text.Length; }
                if ((e.keyCode == KeyCode.C || e.keyCode == KeyCode.X) && hi > lo && !Password) { GUIUtility.systemCopyBuffer = Text.Substring(lo, hi - lo); if (e.keyCode == KeyCode.X) Put(""); }
                if (e.keyCode == KeyCode.V) Put(GUIUtility.systemCopyBuffer ?? "");
                e.Use(); return false;
            }
            if (e.character != 0 && e.character != '\n' && e.character != '\t') Put(e.character.ToString());
            e.Use(); return false;
        }
    }
}
