using System;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// -uidemo: every Ui helper on one screen, for looking at them without a server. -shot file.png [ms]: a picture of the window after ms (3000), then quit;
    /// it works for any screen, so a panel can be laid beside a frame of the video.
    /// For such pictures only: -nativehud (hudscale on without changing the options), -mouse x y (stage units, as if the mouse were there), -tab n,
    /// -item "Name" (its tooltip at the mouse), -rank n (the rank tooltip), -storage (opens the Potion Storage; with it -press ms or -click ms: a made-up mouse button at -mouse),
    /// -drag (drags the worn ability to the second inventory slot, then double-clicks it, with made-up mouse events), -stats (speed and costs in the log), -bag (in first person: the inventory open), -turn radians (the camera's angle), -container (the panel of any chest or bag in sight).
    /// </summary>
    [GameSystem(985)]
    public sealed partial class UiDemo : GameSystem
    {
        private static readonly string[] args = Environment.GetCommandLineArgs();
        private static int Arg(string name) => Array.IndexOf(args, name);
        private readonly bool demo = Arg("-uidemo") >= 0; private readonly string shot = Arg("-shot") is int i && i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        private readonly int after = Arg("-shot") is int i && i >= 0 && i + 2 < args.Length && int.TryParse(args[i + 2], out int ms) ? ms : 3000; private int took;
        private readonly UiScrollbar bar = new UiScrollbar(); private readonly UiSlider slider = new UiSlider(); private readonly UiInput input = new UiInput { Text = "Input text" };

        public override void Tick(int now, int dt)
        {
            if (shot == null) return;
            if (took == 0 && now > after) { ScreenCapture.CaptureScreenshot(shot); took = now; }
            else if (took > 0 && now > took + 1000) Application.Quit();
        }

        private static float Number(int i) => i < args.Length && float.TryParse(args[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f) ? f : 0;
        /// <summary>A switch's number, or none.</summary>
        internal static int Value(string name, int none) => Arg(name) is int i && i >= 0 ? (int)Number(i + 1) : none;
        internal static readonly bool Native = Arg("-nativehud") >= 0, Stats = Arg("-stats") >= 0, Bag = Arg("-bag") >= 0;
        private bool opened, clicked;

        // -drag: one mouse event per picture, in panel units
        private static readonly (EventType type, float x, float y)[] drag =
        {
            (EventType.MouseDown, 78, 324), (EventType.MouseDrag, 80, 340), (EventType.MouseDrag, 78, 400), (EventType.MouseUp, 78, 400),
            (EventType.MouseDown, 78, 400), (EventType.MouseUp, 78, 400), (EventType.MouseDown, 79, 400), (EventType.MouseUp, 79, 400),
        };
        private static int step = Arg("-drag") >= 0 ? 0 : drag.Length;
        internal static Event NextDrag()
        {
            if (step >= drag.Length || !Ui.Repaint || Time.realtimeSinceStartup < 9) return null;
            var d = drag[step++]; return new Event { type = d.type, button = 0, mousePosition = new Vector2(d.x, d.y) };
        }

        public override void Start()
        {
            if (Arg("-mouse") is int i && i >= 0) Ui.FakeMouse = new Vector2(Number(i + 1), Number(i + 2));
        }

        private void Looks()
        {
            if (Ctx.World.Player == null) return;
            var tips = Ctx.Get<ITooltips>(); int i = Arg("-item"), r = Arg("-rank");
            if (i >= 0) { var d = Ctx.Get<IGameData>().Object(args[i + 1]); if (d != null) tips?.Item(d.Type, null); }
            if (r >= 0) tips?.Rank((int)Number(r + 1));
            int press = Value("-press", -1), click = Value("-click", -1);
            if (Ui.Repaint && !clicked && (press >= 0 && Ctx.Now > press || click >= 0 && Ctx.Now > click) && Ctx.Get<IPotionStorage>() is PotionStorageSystem storage)
            {
                clicked = true; var now = Event.current;
                foreach (var t in new[] { EventType.MouseDown, EventType.MouseUp }) if (t == EventType.MouseDown || click >= 0) { Event.current = new Event { type = t, button = 0 }; storage.Window(); }
                Event.current = now;
            }
            if (Arg("-container") >= 0)
                foreach (var e in Ctx.World.Entities.Values)
                    if (InventoryRules.IsContainer(e)) { using (Ui.Panel()) { Ui.Fill(new Rect(0, 500, 200, 100), 0x3A3A3A); (Ctx.Get<IInventory>() as IPanelProvider)?.DrawPanel(e, new Rect(6, 508, 188, 84)); } break; }
            if (!opened && Arg("-storage") >= 0) { opened = true; Ctx.Get<IPotionStorage>()?.Show(); }
        }

        public override void DrawUi()
        {
            if (args.Length > 1) Looks();
            if (!demo) return;
            Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0x2A3A4A);
            string[] names = { "Shadow", "ShadowStrong", "Outline", "ShadowSoft", "Label1", "LabelCombo" }; Fx[] fx = { Ui.Shadow, Ui.ShadowStrong, Ui.Outline, Ui.ShadowSoft, Ui.Label1, Ui.LabelCombo };
            for (int i = 0; i < fx.Length; i++) { Ui.Text(10, 10 + i * 24, names[i] + " 0123 AaGg", 16, 0xFFFFFF, true, fx[i]); Ui.Text(200, 10 + i * 24, names[i] + " 0123 AaGg", 16, 0xB3B3B3, false, fx[i]); }
            Ui.Text(10, 160, "Wrapped text that is longer than its field, with <b>bold</b>, <font color=\"#00ff00\">green</font> &lt;and&gt;<br/>a break.", 14, 0xB3B3B3, false, Ui.Shadow, Align.Left, 180, true, true);
            Ui.Cut(new Rect(210, 160, 178, 46), 6, 0x676767); Ui.Cut(new Rect(213, 163, 172, 40), 6, 0x454545);
            Ui.Round(new Rect(210, 215, 28, 35), 9, 0x6B6B6A); Ui.Cut(new Rect(250, 215, 40, 40), 4, 0x545454, 1, Corners.TL | Corners.BR); Ui.CutFrame(new Rect(300, 215, 80, 40), 4, 2, 0x9B9B9B);
            Ui.TextButton(10, 270, 16, "Text button"); Ui.TextButton(120, 270, 16, "Disabled", 0, false); Ui.ClickText(210, 270, "Clickable", 18, true);
            Ui.SliceButton("generic_green_button", 10, 310, 95, "Done"); Ui.SliceButton("generic_gray_button", 115, 310, 95, "Sell"); Ui.SliceButton("generic_gray_button", 220, 310, 95, "Buy", 19, 0xFFFFFF, null, true, false);
            Ui.Slice("popup_background_simple", 10, 360, 180, 120); Ui.Slice("tab_inset_content_background", 200, 360, 180, 120);
            slider.Draw(400, 20, 110, 260); bar.Draw(430, 20, 16, 200, 100, 300);
            Ui.Fill(new Rect(10, 500, 180, 24), 0x454545); input.Draw(new Rect(10, 500, 180, 24), 16, 0xFFFFFF);
            using (Ui.Clip(new Rect(210, 500, 60, 20))) { Ui.Text(200, 495, "Clipped text here", 18, 0xFFFF00, true, Ui.Shadow); Ui.Cut(new Rect(230, 505, 100, 40), 6, 0xFF0000, .5f); }
            for (int i = 0; i < 6; i++) Ui.Icon(Ui.Sheet("lofiInterfaceBig", 3 + i), 460 + i * 40, 10, 20);
            for (int i = 0; i < 6; i++) Ui.Icon(Ui.Sheet("lofiObj5", i * 16), 460 + i * 40, 60, 80, i > 2 ? 0xFF0000u : 0, (Look)Math.Min(i, 3));
        }
    }

    /// <summary>-turn: after the replay's ghost has moved and before the world is looked at.</summary>
    [GameSystem(99)]
    public sealed class UiDemoTurn : GameSystem { public override void Tick(int now, int dt) => UiDemo.Turn(Ctx); }
    public sealed partial class UiDemo { internal static void Turn(GameContext c) { if (Arg("-turn") is int at && at >= 0 && c.Get<IWorldView>() is IWorldView view) view.CameraAngle = Number(at + 1); } }
}
