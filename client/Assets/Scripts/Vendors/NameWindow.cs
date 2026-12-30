using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>"Choose a unique account name" (AIR account/ui ChooseNameFrame) at the name changer.</summary>
    internal sealed class NameWindow : VendorWindow
    {
        private readonly UiInput input = new UiInput { MaxLength = 10, Allow = c => c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z', Focused = true }; private string error = ""; private bool waiting;
        public override bool StopsInput => false;

        internal void Answer(NameResult p)
        {
            if (!waiting) return; waiting = false;
            if (p.Success) { input.Focused = false; Close(); } else error = p.ErrorText;
        }

        public override void Draw(float w)
        {
            Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0x151515, .6f);
            const float width = 288, height = 248; float x = w / 2 - (width - 6) / 2, y = StageUi.Height / 2 - height / 2; var box = new Rect(x - 6, y - 6, width, height);
            if (Ui.Modern) { Ui.Card(box, 11, true); Ui.Hair(box.x + 6, box.y + 32, width - 12); }
            else { Ui.Cut(box, 4, 0x363636); Ui.Cut(new Rect(box.x, box.y, width, 32), 4, 0x4D4D4D, 1, Corners.TL | Corners.TR); Ui.CutFrame(box, 4, 1, 0xFFFFFF); }
            Ui.Text(x + (Ui.Modern ? 9 : 5), y + (Ui.Modern ? 2 : 0), "Choose a unique account name", Ui.Modern ? 14 : 12, Ui.Modern ? 0xFFFFFFu : 0xB3B3B3u, Ui.Modern, Ui.ShadowSoft);
            Ui.Text(x + 17, y + 40, "Name", 18, 0xB3B3B3, true, Ui.Shadow);
            if (Ui.Modern) Ui.Well(new Rect(x + 16, y + 69, 240, 32), 7, .62f, Ui.Accent, .6f); else { Ui.Fill(new Rect(x + 16, y + 69, 240, 32), 0x454545); Ui.Fill(new Rect(x + 18, y + 71, 236, 28), 0x363636); }
            string before = input.Text; bool old = GUI.enabled; GUI.enabled = old && !waiting;
            input.Draw(new Rect(x + 23, y + 70, 230, 30), 20, 0xB3B3B3); if (input.Text != before) error = "";
            Ui.Text(x + 17, y + 102, error, 12, 0xFC8642, false, Ui.Shadow);
            Ui.Text(x + 17, y + 122, "Maximum 10 characters", 12, 0xFFFFFF, false, Ui.Shadow); Ui.Text(x + 17, y + 142, "No numbers, spaces or punctuation", 12, 0xFFFFFF, false, Ui.Shadow); Ui.Text(x + 17, y + 162, "Racism or profanity gets you banned", 12, 0xFFFFFF, false, Ui.Shadow);
            uint color = waiting ? 0xB3B3B3u : 0xFFFFFF; bool cancel = Ui.ClickText(x + 109, y + 196, "Cancel", 18, true, color, Align.Left, !waiting), choose = Ui.ClickText(x + width - Ui.Metrics("Choose", 18, true).x - 26, y + 196, "Choose", 18, true, color, Align.Left, !waiting);
            GUI.enabled = old;
            if (cancel) { input.Focused = false; Close(); } else if (choose) { waiting = true; Ctx.Send(new ChooseName { Name = input.Text }); }
        }
    }
}
