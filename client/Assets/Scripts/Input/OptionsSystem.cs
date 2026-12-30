using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace RotfReborn.Controls
{
    /// <summary>
    /// The AIR client's Parameters (saved in persistentDataPath/options.json) and its Options screen: seven tabs, rebindable keys, choices, the volume slider.
    /// Numbers are those of ui/options. "-options [tab]" on the command line opens it at the start, for looking at it.
    /// </summary>
    [GameSystem(950)]
    public sealed class OptionsSystem : GameSystem, IOptions
    {
        private const uint Grey = 0xB3B3B3, BoxFill = 0x363636, BoxLine = 0x444444, SliderColor = 0x9B9B9B;
        private readonly OptionsStore store = new OptionsStore();
        private readonly HashSet<string> seen = new HashSet<string>(); // choices without a value that the mouse went over: ChoiceBox draws its empty box only then
        private string file, listening, tip; private float saveAt = -1, openedAt; private int tab;
        private Texture2D cursor; private string cursorShown = "auto"; private int cursorSize = 1;

        public bool OptionsOpen { get; private set; }
        public T Get<T>(string key, T fallback) => store.Get(key, fallback);
        public void Set<T>(string key, T value) => store.Set(key, value);
        public event Action<string> Changed;
        public string KeyName(string key) => KeyCodes.Name(store.Get(key, 0));

        protected override void Init()
        {
            // -optionsfile path: test runs keep their options to themselves
            var args = Environment.GetCommandLineArgs(); int own = Array.IndexOf(args, "-optionsfile"); file = own >= 0 && own + 1 < args.Length ? args[own + 1] : Path.Combine(Application.persistentDataPath, "options.json");
            string plain = Path.Combine(Application.persistentDataPath, "..", "RotF Reborn", "options.json"); // the first start takes over the plain client's settings
            try { if (File.Exists(file)) store.Load(File.ReadAllText(file)); else if (File.Exists(plain)) store.Load(File.ReadAllText(plain)); } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("Options: " + e.Message); }
            store.Changed += OnChanged; Ctx.Provide<IOptions>(this);
        }

        public override void Start()
        {
            string[] args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args, "-options"); if (i < 0) return;
            OpenOptions(); if (i + 1 < args.Length && int.TryParse(args[i + 1], out int t)) tab = Mathf.Clamp(t, 0, OptionsPages.Tabs.Length - 1);
        }

        private void OnChanged(string key)
        {
            if (saveAt < 0) saveAt = Time.realtimeSinceStartup + .5f;
            Changed?.Invoke(key);
        }

        public override void Tick(int now, int dt)
        {
            if (saveAt >= 0 && Time.realtimeSinceStartup >= saveAt) Save();
            string want = store.Get("cursorSelect", "4"); int size = Mathf.Clamp(store.Get("cursorScale", 1), 1, 3); if (want != cursorShown || size != cursorSize || Ui.Modern != cursorModern) { cursorSize = size; cursorModern = Ui.Modern; RefreshCursor(want); }
        }

        public override void Quit() => Save();

        private void Save()
        {
            saveAt = -1;
            try { File.WriteAllText(file + ".new", store.ToJson()); if (File.Exists(file)) File.Replace(file + ".new", file, null); else File.Move(file + ".new", file); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("Options: " + e.Message); }
        }

        private bool cursorModern;
        /// <summary>The modern look's own cross: a broken ring, four strokes and a warm dot, light with a dark rim so that it shows on any ground.</summary>
        private static Texture2D Crosshair(int n)
        {
            var px = new Color[n * n]; float u = n / 32f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f - n / 2f) / u, dy = (y + 0.5f - n / 2f) / u, r = Mathf.Sqrt(dx * dx + dy * dy), ax = Mathf.Abs(dx), ay = Mathf.Abs(dy), line = Mathf.Min(ax, ay), far = Mathf.Max(ax, ay);
                    float ring = line > 3.4f ? Mathf.Abs(r - 9) - 0.75f : 9, stroke = Mathf.Max(line - 0.8f, Mathf.Abs(far - 10.4f) - 3.6f), dot = r - 1.7f, d = Mathf.Min(ring, stroke), ink = Mathf.Clamp01(0.5f - Mathf.Min(d, dot) * u), rim = Mathf.Clamp01(0.5f - (Mathf.Min(d, dot) - 1.3f) * u * 0.9f) * 0.75f, a = Mathf.Max(ink, rim);
                    var c = dot < d ? new Color(1, 0.62f, 0.24f) : Color.white; px[y * n + x] = a <= 0 ? Color.clear : new Color(c.r * ink / a, c.g * ink / a, c.b * ink / a, a);
                }
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear }; t.SetPixels(px); t.Apply(); return t;
        }

        /// <summary>Options.refreshCursor: a 32 x 32 picture of the sheet cursorsEmbed with its hot spot at 15, 15.</summary>
        private void RefreshCursor(string want)
        {
            if (want == "auto" || !int.TryParse(want, out int index)) { Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); cursorShown = want; return; }
            if (Ui.Modern && want == "4") { cursorShown = want; if (cursor != null) UnityEngine.Object.Destroy(cursor); int side = 32 * cursorSize; cursor = Crosshair(side); Cursor.SetCursor(cursor, new Vector2(side / 2f, side / 2f), CursorMode.Auto); return; }
            var data = Ctx.Get<IGameData>(); var s = data != null && data.Ready ? Ctx.Get<ISprites>()?.Get("cursorsEmbed", index) ?? default : default; if (!s.Valid) return; // the sheets are still loading
            cursorShown = want; if (!s.Texture.isReadable) return;
            if (cursor != null) UnityEngine.Object.Destroy(cursor);
            int n = cursorSize; cursor = new Texture2D(s.Width * n, s.Height * n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var from = s.Texture.GetPixels(Mathf.RoundToInt(s.Uv.x * s.Texture.width), Mathf.RoundToInt(s.Uv.y * s.Texture.height), s.Width, s.Height); var to = new Color[from.Length * n * n];
            for (int y = 0; y < s.Height * n; y++) for (int x = 0; x < s.Width * n; x++) to[y * s.Width * n + x] = from[y / n * s.Width + x / n];
            cursor.SetPixels(to); cursor.Apply(); Cursor.SetCursor(cursor, new Vector2(15 * n, 15 * n), CursorMode.Auto);
        }

        // ---- the screen
        public void OpenOptions()
        {
            if (OptionsOpen) return;
            Ctx.Get<IInput>()?.Clear(); OptionsOpen = true; Ui.Cover(this, _ => true); openedAt = Time.realtimeSinceStartup; tab = 0; listening = null; seen.Clear(); GUIUtility.keyboardControl = 0;
        }
        public void CloseOptions() { OptionsOpen = false; listening = null; Ui.Uncover(this); }

        /// <summary>A key went down while the screen is open: it is the one waited for, or closes the screen.</summary>
        internal void KeyDown(int code)
        {
            if (listening != null) { store.SetKey(listening, code); listening = null; }
            else if (code == store.Get("options", 0)) CloseOptions();
        }

        public override void DrawUi()
        {
            OptionsGate.Restore(); if (!OptionsOpen) return;
            var old = GUI.color; GUI.color = new Color(1, 1, 1, Mathf.Clamp01((Time.realtimeSinceStartup - openedAt) / .15f)); tip = null;
            try { using (Ui.Window(this)) { Draw(StageUi.Width); if (tip != null) { if (Ui.Modern) Foot(tip); else Tooltip(tip); } } }
            finally { GUI.color = old; }
            var e = Event.current; if (OptionsOpen && (e.type == EventType.KeyDown || e.type == EventType.KeyUp)) e.Use();
            Ui.Block(new Rect(0, 0, StageUi.Width, StageUi.Height));
        }

        private void Draw(float width)
        {
            if (Event.current.type == EventType.MouseDown) listening = null; // KeyCodeBox.onInputMouseDown
            if (Ui.Modern) { DrawModern(width); return; }
            Ui.Fill(new Rect(0, 0, width, StageUi.Height), 0x2B2B2B, .8f); Ui.Fill(new Rect(0, 99, width, 2), 0x5E5E5E);
            Ui.Slice("new_popup_header", 0, -58, width);
            float foot = Mathf.Min(800, width); Ui.Slice("popup_header_title", Mathf.Max(0, (width - 800) / 2), StageUi.Height - 100, foot);
            Ui.Slice("popup_content_decoration2", width / 2 - 100, -17, 200, 75);
            var title = Ui.Metrics("Options", 24, true); Ui.Text(width / 2 - title.x / 2, 37.5f - title.y / 2 - 8, "Options", 24, 0xFFFFFF, true, Ui.Shadow);

            for (int i = 0; i < OptionsPages.Tabs.Length; i++)
            {
                string t = OptionsPages.Tabs[i]; var m = Ui.Metrics(t, 16, true); var r = new Rect(StageUi.MenuX + 14 + 98 * i, 70, m.x, m.y);
                if (Ui.Click(r, out bool over, out _)) { tab = i; listening = null; seen.Clear(); }
                Ui.Text(r.x, r.y, t, 16, i == tab ? 0xFFC800u : over ? 0xFFFFFFu : Grey, true, Ui.ShadowSoft);
            }

            var page = OptionsPages.Pages[tab];
            for (int i = 0; i < page.Count; i++)
            {
                var o = page[i]; if (o.ModernOnly) continue; float x = StageUi.MenuX + (i % 2 == 0 ? 20 : 415) + o.Dx, y = i / 2 * 44 + 122 + o.Dy;
                switch (o.Kind) { case OptionEntry.Kinds.Key: KeyBox(o, x, y); break; case OptionEntry.Kinds.Choice: ChoiceBox(o, x, y); break; case OptionEntry.Kinds.Slider: Slider(o, x, y); break; }
            }

            float middle = width / 2 - 50;
            if (Ui.SliceButton("generic_green_button", middle, StageUi.Height - 83, 100, "Continue")) CloseOptions();
            if (Ui.SliceButton("generic_gray_button", middle - 260, StageUi.Height - 83, 100, "Reset")) { store.Reset(page.Where(o => o.Name != null).Select(o => o.Name).ToList()); Applied("defaultCameraAngle", tab == 3); Applied("toggleFullscreen", tab == 3); }
            if (Ui.SliceButton("generic_gray_button", middle + 260, StageUi.Height - 83, 100, "Home")) { CloseOptions(); Ctx.Get<ISession>()?.LeaveGame(); }
        }

        // ---- the Modern look: a sheet of dark glass over the world, a row per option with its name on the left and its switch, key or choice on the right
        private const float RowW = 372, RowH = 37;
        private void DrawModern(float width)
        {
            float h = StageUi.Height, left = StageUi.MenuX; if (Ui.Repaint) { if (Ctx.Screen == Screen.Game) Ui.Panel(new Rect(0, 0, width, h), 0, 0x0A0D13, .74f, 0x07090D, .84f, glass: true, corners: Corners.None); else Ui.Fill(new Rect(0, 0, width, h), 0x07090D, .88f); }
            Ui.Caps(0, 18, "Options", 27, Ui.Ink, Align.Center, width, .2f); Ui.Hair(0, 100, width, .4f);
            for (int i = 0; i < OptionsPages.Tabs.Length; i++)
            {
                string t = OptionsPages.Tabs[i]; var m = Ui.Metrics(t, 16, true); var r = new Rect(left + 20 + 97 * i, 71, m.x, m.y + 5); if (Ui.Click(r, out bool over, out _)) { tab = i; listening = null; seen.Clear(); Ui.ClickSound(); }
                float on = Ui.Ease(Ui.IdOf(r, 71), i == tab, 14); Ui.Text(r.x, r.y, t, 16, i == tab ? Ui.Ink : over ? 0xDDE4F0 : Ui.Faint, true, Ui.Soft);
                if (on > .01f) { var line = new Rect(r.x + 2 + m.x / 2 * (1 - on), 98.5f, (m.x - 4) * on, 2.5f); Ui.Glow(line, 1, 5, Ui.Accent, .6f * on); Ui.Panel(line, 1.2f, Ui.AccentLight, 1, Ui.Accent, 1); }
            }
            var page = OptionsPages.Pages[tab]; float pitch = Mathf.Min(43, (h - 84 - 6 - 112) / Mathf.Max(1, (page.Count + 1) / 2)); for (int i = 0; i < page.Count; i++) if (page[i].Kind != OptionEntry.Kinds.Gap) Row(page[i], new Rect(left + (i % 2 == 0 ? 20 : 408), i / 2 * pitch + 112, RowW, pitch - 6));
            float middle = width / 2 - 65, foot = h - 84; if (Wide(middle, foot, "Continue", Ui.Face.Primary)) CloseOptions();
            if (Wide(middle - 190, foot, "Reset", Ui.Face.Quiet)) { store.Reset(page.Where(o => o.Name != null).Select(o => o.Name).ToList()); Applied("defaultCameraAngle", tab == 3); Applied("toggleFullscreen", tab == 3); }
            if (Wide(middle + 190, foot, "Home", Ui.Face.Quiet)) { CloseOptions(); Ctx.Get<ISession>()?.LeaveGame(); }
        }
        /// <summary>What the row under the mouse does, at the foot of the page.</summary>
        private static void Foot(string text) { if (!Ui.Repaint) return; float w = Mathf.Min(StageUi.Width - 24, 780), size = 13; while (size > 11 && Ui.Measure(text, size, false, w).y > 34) size -= .5f; Ui.Text((StageUi.Width - w) / 2, StageUi.Height - 24 - Ui.Measure(text, size, false, w).y / 2, text, size, 0xD9C9AE, false, Ui.Soft, Align.Center, w, true); }
        private static bool Wide(float x, float y, string label, Ui.Face face)
        { var r = new Rect(x, y, 130, 36); bool click = Ui.Click(r, out bool over, out bool down); Ui.ButtonFace(r, face, over, down); Ui.Text(x, Ui.MiddleY(r.center.y, 17, true), label, 17, Ui.Ink, true, Ui.Soft, Align.Center, 130); if (click) Ui.ClickSound(); return click; }

        private void Row(OptionEntry o, Rect r)
        {
            bool enabled = o.Kind != OptionEntry.Kinds.Key || store.Get("allowRotation", true) || o.Name != "rotateLeft" && o.Name != "rotateRight", slides = o.Kind == OptionEntry.Kinds.Slider; if (slides) { ModernSlider(o, r); return; }
            bool click = Ui.Click(r, out bool over, out _, enabled), waits = listening == o.Name; if (over && o.Tip != null) tip = Ui.Modern && tab == OptionsPages.Pages.Length - 1 && OptionsPages.ClearerTips.TryGetValue(o.Name, out var said) ? said : o.Tip;
            var plain = tab == OptionsPages.Pages.Length - 1 && OptionsPages.Clearer.TryGetValue(o.Name, out var cl) ? cl : (o.Text, null); string[] labels = plain.Item2 ?? o.Labels; string called = plain.Item1;
            if (Ui.Repaint) { Ui.Tile(r, 8, Ui.Ease(Ui.IdOf(r, 72), over || waits), waits ? Ui.AccentLight : Ui.Edge); float size = 15.5f; while (size > 11 && Ui.Measure(called, size).x > RowW - 150) size -= .5f; Ui.Text(r.x + 10, Ui.MiddleY(r.center.y, size), called, size, enabled ? 0xDDE3EE : Ui.Faint, false, Ui.Soft); }
            if (o.Kind == OptionEntry.Kinds.Key)
            {
                string text = !waits ? KeyCodes.Name(store.Get(o.Name, 0)) : (int)(Time.realtimeSinceStartup * 2.5f) % 2 != 0 ? "Press a key" : ""; float w = Mathf.Max(38, Ui.Measure(text, 14, true).x + 20); if (waits) w = 100; var k = new Rect(r.xMax - w - 9, r.y + 6, w, r.height - 12);
                Ui.Glow(k, 5, 3, 0, .4f, false, 1.5f); Ui.Panel(k, 5, 0x465063, .95f, 0x262E3B, .95f, waits ? Ui.AccentLight : Ui.Edge, waits ? .9f : .4f, 1, .08f); Ui.Text(k.x, Ui.MiddleY(k.center.y - .5f, 14, true), text, 14, enabled ? Ui.Ink : Ui.Faint, true, Ui.Soft, Align.Center, w); if (click) listening = o.Name; return;
            }
            int at = -1; for (int i = 0; i < o.Values.Length && at < 0; i++) if (Same(o.Name, o.Values[i])) at = i;
            if (o.Values.Length == 2 && o.Labels[0] == "On" && o.Labels[1] == "Off")
            {
                bool on = at == 0; var s = new Rect(r.xMax - 50, r.center.y - 10, 40, 20); float k = Ui.Ease(Ui.IdOf(s, 73), on, 16); Ui.Panel(s, 10, 0x05070A, .75f, 0x141922, .75f, Ui.Edge, .3f); if (k > .01f) { Ui.Glow(s, 10, 5, Ui.Accent, .35f * k); Ui.Panel(s, 10, 0xF0973C, k, 0xB04A17, k, 0xFFE3B8, .5f * k); }
                Ui.Glow(new Rect(s.x + 3 + 20 * k, s.y + 3, 14, 14), 7, 3, 0, .5f, false, 1); Ui.Panel(new Rect(s.x + 3 + 20 * k, s.y + 3, 14, 14), 7, on ? 0xFFFFFFu : 0xA9B3C4u, 1, on ? 0xE6EAF2u : 0x79859Au, 1); Ui.Text(s.x - 42, Ui.MiddleY(s.center.y, 13), at < 0 ? "Off" : o.Labels[at], 13, on ? 0xFFD9A8 : Ui.Faint, false, Ui.Soft, Align.Right, 38);
            }
            else
            {
                string text = at >= 0 ? labels[at] : "-"; var c = new Rect(r.xMax - 119, r.y + 3, 110, r.height - 6); float ts = Ui.Fit(text, 14, c.width - 26, 10); Ui.Well(c, 6, .6f, over ? Ui.AccentLight : Ui.Edge, over ? .5f : .22f); Ui.Text(c.x, Ui.MiddleY(c.center.y - 2, ts, true), text, ts, Ui.Ink, true, Ui.Soft, Align.Center, c.width - 14); Ui.Glyph("right", c.xMax - 10, c.center.y, 10, over ? Ui.AccentLight : Ui.Mute);
                int n = o.Values.Length; float step = Mathf.Min(9, (c.width - 26) / n), first = c.x + (c.width - 14) / 2 - (n - 1) * step / 2; if (Ui.Repaint) for (int i = 0; i < n; i++) Ui.Mark(5, first + i * step, c.yMax - 3, 1.1f, i == at ? Ui.AccentLight : 0x566276, i == at ? 1 : .8f);
            }
            if (!click) return; Ui.ClickSound(); store.Set(o.Name, o.Values[(at + 1) % o.Values.Length]); Applied(o.Name, true);
        }

        private void ModernSlider(OptionEntry o, Rect r)
        {
            r.width = RowW; var e = Event.current; int id = GUIUtility.GetControlID(slider, FocusType.Passive); var track = new Rect(r.x + 130, r.center.y - 3, r.width - 200, 6); bool over = Ui.Over(r), take = e.type == EventType.MouseDown && e.button == 0 && over; if (take) GUIUtility.hotControl = id;
            if (GUIUtility.hotControl == id) { if (take || e.type == EventType.MouseDrag) { store.Set(o.Name, Math.Round(Mathf.Clamp((Ui.RealMouse.x - track.x) / track.width, .01f, 1), 4)); e.Use(); } else if (e.type == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); } }
            if (!Ui.Repaint) return; float v = Mathf.Clamp(store.Get(o.Name, .5f), .01f, 1), lit = Ui.Ease(Ui.IdOf(r, 74), over || GUIUtility.hotControl == id); Ui.Tile(r, 8, lit); Ui.Text(r.x + 10, Ui.MiddleY(r.center.y, 15.5f), "Music Volume", 15.5f, 0xDDE3EE, false, Ui.Soft);
            Ui.Well(track, 3, .8f, Ui.Edge, .2f); Ui.Panel(new Rect(track.x, track.y, track.width * v, 6), 3, Ui.AccentLight, 1, Ui.Accent, 1); var knob = new Rect(track.x + track.width * v - 7, r.center.y - 7, 14, 14); Ui.Glow(knob, 7, 4 + 3 * lit, lit > .1f ? Ui.Accent : 0, .5f); Ui.Panel(knob, 7, 0xFFFFFF, 1, 0xD5DBE6, 1);
            Ui.Text(r.xMax - 60, Ui.MiddleY(r.center.y, 14, true), Percent(v), 14, Ui.Ink, true, Ui.Soft, Align.Right, 52);
        }
        private int percent = -1; private string percentText; private string Percent(float v) { int p = Mathf.RoundToInt(v * 100); if (p != percent) percentText = (percent = p) + "%"; return percentText; }

        private void Describe(OptionEntry o, float x, float y, float dim)
        {
            var m = Ui.Metrics(o.Text, 18); float ty = y + 16 - m.y / 2 - 2;
            Ui.Text(x + 104, ty, o.Text, 18, Dim(Grey, dim), false, Ui.ShadowStrong);
            if (dim == 1 && Ui.Over(new Rect(x + 104, ty, m.x, m.y))) tip = o.Tip;
        }

        /// <summary>80 x 32 with cut corners and a line of 4 along its edge.</summary>
        private static void Box(float x, float y, uint line, uint fill) { Ui.Cut(new Rect(x - 2, y - 2, 84, 36), 9.2f, line); Ui.Cut(new Rect(x + 2, y + 2, 76, 28), 6.8f, fill); }
        private static void Label(float x, float y, string text, uint color) { var m = Ui.Metrics(text, 16, true); Ui.Text(x + 40 - m.x / 2, y + 16 - m.y / 2, text, 16, color, true, Ui.ShadowStrong); }

        private void KeyBox(OptionEntry o, float x, float y)
        {
            bool enabled = store.Get("allowRotation", true) || o.Name != "rotateLeft" && o.Name != "rotateRight"; float dim = enabled ? 1 : .6f;
            bool click = Ui.Click(new Rect(x, y, 80, 32), out bool over, out _, enabled), waits = listening == o.Name;
            if (over || waits) Box(x, y, Grey, Blend(BoxFill, Grey, .3f)); else Box(x, y, Dim(BoxLine, dim), Dim(BoxFill, dim));
            string text = !waits ? KeyCodes.Name(store.Get(o.Name, 0)) : (int)(Time.realtimeSinceStartup * 2.5f) % 2 != 0 ? "[Hit Key]" : "";
            Label(x, y - 2, text, over || waits ? Blend(0xFFFFFF, Grey, .3f) : Dim(0xFFFFFF, dim));
            Describe(o, x, y, dim); if (click) listening = o.Name;
        }

        private void ChoiceBox(OptionEntry o, float x, float y)
        {
            bool click = Ui.Click(new Rect(x, y, 80, 32), out bool over, out _); int at = -1;
            for (int i = 0; i < o.Values.Length && at < 0; i++) if (Same(o.Name, o.Values[i])) at = i;
            if (over && at < 0) seen.Add(o.Name);
            if (at >= 0 || seen.Contains(o.Name)) Box(x, y, over ? Grey : BoxLine, BoxFill);
            if (at >= 0) Label(x, y, o.Labels[at], 0xFFFFFF);
            Describe(o, x, y, 1); if (!click) return;
            store.Set(o.Name, o.Values[(at + 1) % o.Values.Length]); Applied(o.Name, true);
        }

        /// <summary>ActionScript's ==: true and 1 are the same, and nothing equals an option never set.</summary>
        private bool Same(string name, object value) => value is string s ? store.Get(name, "") == s : value is bool b ? store.Has(name) && store.Get(name, !b) == b : store.Get(name, double.NaN) == (double)value;

        /// <summary>The callbacks of the choices. What others draw or play follows Changed.</summary>
        private void Applied(string name, bool now)
        {
            if (!now) return;
            if (name == "defaultCameraAngle")
            {
                double a = store.Get("defaultCameraAngle", OptionsStore.DefaultAngle); store.Set("cameraAngle", a);
                var view = Ctx.Get<IWorldView>(); if (view != null) view.CameraAngle = (float)a;
            }
            // the window follows its options in DisplaySystem
        }

        private static readonly int slider = "OptionsSlider".GetHashCode();
        private static readonly float[] wedge = { 0, 20, 0, 19, 100, 0, 100, 20 }, wedgeLine = { 0, 21, 0, 18, 101, -1, 101, 21, 0, 21, 2, 19, 99, 19, 99, 1.5f, 2, 19 };
        /// <summary>VolumeSliderBar. Its bar begins 20 to the right of where it measures the mouse from, as in the AIR client.</summary>
        private void Slider(OptionEntry o, float x, float y)
        {
            var e = Event.current; int id = GUIUtility.GetControlID(slider, FocusType.Passive); var r = new Rect(x, y - 30, 130, 30);
            bool take = e.type == EventType.MouseDown && e.button == 0 && Ui.Over(r); if (take) GUIUtility.hotControl = id;
            if (GUIUtility.hotControl == id)
            {
                if (take || e.type == EventType.MouseDrag) { store.Set(o.Name, Math.Round(Mathf.Clamp((Ui.Mouse.x - x) / 100, .01f, 1), 4)); e.Use(); }
                else if (e.type == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
            }
            float v = Mathf.Clamp(store.Get(o.Name, .5f), .01f, 1);
            using (Ui.Clip(new Rect(x + 20, y - 21, v * 100, 22))) Ui.Shape(9501, x + 20, y - 20, 100, 20, wedge, SliderColor, .8f);
            Ui.Shape(9502, x + 20, y - 20, 102, 22, wedgeLine, SliderColor);
        }

        /// <summary>TextToolTip(2565927, 8553090, null, text, 150) and ToolTip.position.</summary>
        private static void Tooltip(string text)
        {
            var m = Ui.Metrics(text, 14, false, 150); float w = m.x + 12, h = m.y + 12, x = Ui.Mouse.x, y = Ui.Mouse.y;
            x = x < StageUi.Width / 2 ? x + 12 : x - w - 1; y = y < 200 ? y + 12 : y - h - 1; if (y < 12) y = 12;
            if (Ui.Modern) Ui.Card(new Rect(x - 9, y - 8, w + 6, h + 4), 9, true);
            else { Ui.Cut(new Rect(x - 7, y - 7, w + 2, h + 2), 4.6f, 0x828282); Ui.Cut(new Rect(x - 5, y - 5, w - 2, h - 2), 3.4f, 0x272727); }
            Ui.Text(x, y, text, 14, Grey, false, Ui.Shadow, Align.Left, 150, true);
        }

        private static uint Dim(uint c, float k) => k == 1 ? c : Blend(c, 0, 1 - k);
        private static uint Blend(uint a, uint b, float k)
        {
            uint One(int s) => (uint)Mathf.RoundToInt(Mathf.Lerp(a >> s & 255, b >> s & 255, k)) << s;
            return One(16) | One(8) | One(0);
        }
    }

    /// <summary>
    /// GUI events reach the lower parts first, but the options lie on top of them. While they are open this hides each mouse and key event, and the
    /// mouse itself, from everything drawn before order 950.
    /// </summary>
    [GameSystem(1)]
    public sealed class OptionsGate : GameSystem
    {
        private static EventType hidden = EventType.Ignore; private static Vector2 mouse; private static bool shut;
        private IOptions options;
        public override void Start() => options = Ctx.Get<IOptions>();

        public override void DrawUi()
        {
            shut = options != null && options.OptionsOpen; if (!shut) return;
            var e = Event.current; mouse = e.mousePosition; hidden = e.type; e.mousePosition = new Vector2(-9999, -9999);
            if (e.isMouse || e.isKey || hidden == EventType.ScrollWheel) e.type = EventType.Ignore;
        }

        internal static void Restore() { if (!shut) return; shut = false; Event.current.mousePosition = mouse; Event.current.type = hidden; }
    }
}
