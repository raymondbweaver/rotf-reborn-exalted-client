using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>
    /// MapLoadingView: black, the world's name, its difficulty and our character walking, from MapInfo until we are in; at least 300 ms, then it fades
    /// for 0.54 s over the world. Before MapInfo the window is black with the chat lines ("Connecting to ..."), as an empty GameSprite is.
    /// </summary>
    [GameSystem(890)]
    public sealed class MapLoading : GameSystem
    {
        private const int MinimumMs = 300, FadeMs = 540;
        private string map; private int difficulty, start = -1, fade = -1; private Skin skin; private int tex1, tex2;

        public override void Start()
        {
            Ctx.Packets.On<MapInfo>(p =>
            {
                map = p.DisplayName; difficulty = p.Difficulty; start = Ctx.Now; fade = -1;
                var screens = ScreensSystem.Instance; if (screens?.Classes == null) return;
                var c = screens.Model.Chars.Find(v => v.Id == screens.PlayedChar); skin = screens.Classes.SkinOf(screens.Classes.SelectedClass, screens.Classes.SelectedSkin); tex1 = c?.Tex1 ?? 0; tex2 = c?.Tex2 ?? 0;
            });
        }

        public override void Tick(int now, int dt)
        {
            if (start < 0) return;
            if (Ctx.Screen != Screen.Connecting && Ctx.Screen != Screen.Game) { start = -1; return; }
            if (fade < 0 && Ctx.Screen == Screen.Game && now - start >= MinimumMs) fade = now;
            if (fade >= 0 && now - fade >= FadeMs) start = -1;
        }

        public override void DrawUi()
        {
            if (start < 0 || !Ui.Repaint) return;
            var old = GUI.color; float alpha = fade < 0 ? 1 : 1 - (Ctx.Now - fade) / (float)FadeMs; GUI.color = new Color(1, 1, 1, Mathf.Clamp01(alpha));
            if (Ui.Modern) { DrawModern(); GUI.color = old; return; }
            float x = StageUi.MenuX; Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0);
            Menu.Text(StageUi.Width / 2, StageUi.Height / 2 - 9.5f, map, 30, Menu.White, true, null);
            if (difficulty > 0)
                for (int i = 0; i < 5; i++)
                {
                    float mx = x + 343.55f + i * 24; Ui.Cut(new Rect(mx, StageUi.Height / 2 + 32.15f, 16.9f, 16.95f), 0, 0x272727); Ui.Fill(new Rect(mx + 2.6f, StageUi.Height / 2 + 28.95f, 11.7f, 3.4f), 0x272727); // bgGroup: an empty mark
                    if (i < difficulty) Menu.Symbol("DifficultyMark", new Rect(x + 336.7f + i * 23.95f, StageUi.Height / 2 + 22.95f, 31.2f, 31.2f));
                }
            if (skin != null) { int size = 100; float w = (skin.Is16 ? 80 : 40) + 24, h = w - 11; Menu.Walking(skin, StageUi.Width / 2 - .5f - w / 2 + 5, StageUi.Height / 2 - 54.15f - h / 2, size, tex1, tex2, 1); }
            GUI.color = old;
        }

        private void DrawModern()
        {
            Ui.Scene(1.6f, .42f); float mid = StageUi.Width / 2, y = StageUi.Height / 2; Ui.Glow(new Rect(mid - 170, y - 60, 340, 120), 60, 170, 0x05060A, .85f, true);
            Ui.Gate(mid, y - 78, 74);
            y += 38; Ui.Caps(mid - 400, y - 14, map, 32, Ui.Ink, Align.Center, 800, .22f); float wide = Ui.CapsWidth(map, 32, .22f); Ui.Hair(mid - wide / 2 - 40, y + 34, wide + 80, .6f);
            if (difficulty > 0) { for (int i = 0; i < 5; i++) Ui.Art(2, mid + (i - 2) * 27, y + 58, 27, i < difficulty ? (Color?)null : new Color(.16f, .17f, .21f, .75f)); } else Menu.Waiting(mid, y + 58);
        }
    }

    /// <summary>The empty stage behind the chat while there is no world yet: below everything that is drawn with OnGUI.</summary>
    [GameSystem(290)]
    public sealed class EmptyStage : GameSystem
    {
        public override void DrawUi() { if (Ctx.Screen == Screen.Connecting && Ui.Modern) Ui.Scene(1.6f, .42f); else if (Ctx.Screen == Screen.Connecting) Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0); }
    }
}
