using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>The Rune Master's window (AIR Runemaster/MemRunemaster): unlocked runes on the left, four core and eight mini slots on the right.</summary>
    internal sealed class RuneWindow : VendorWindow
    {
        private readonly RuneModel model; private float left;
        private const float Width = 422, Height = 502; private static float Down => Mathf.Round(StageUi.Extra / 2); private static float Top => 44 + Down; // the shape with its 2 px line, centred at y 295 of 600

        public RuneWindow()
        {
            var me = Ctx.World.Player; model = new RuneModel(me.Text(StatType.Corerunes), me.Text(StatType.Minirunes));
            Ctx.Get<IAccount>()?.Request("/account/grabRunes", new Dictionary<string, string> { ["accId"] = me.Int(StatType.AccountId).ToString() }, 2, false, (ok, body) => { if (ok) model.SetUnlocked(body); });
        }

        public override bool Covers(Vector2 p) => new Rect(left, Top - 24, Width, Height + 24).Contains(p);

        public override void Draw(float w)
        {
            left = w / 2 - Width / 2 - 100; float x = left, y = Top, mid = x + Width / 2;
            if (Ui.Modern) { Ui.Card(new Rect(x - 4, y - 26, Width + 8, Height + 30), 13, true); Ui.Hair(x + 14, y + 14, Width - 28); }
            else { Ui.Cut(new Rect(x, y, Width, Height), 8, 0x323232); Ui.CutFrame(new Rect(x, y, Width, Height), 8, 2, 0x484848); }
            Ui.Slice("modal_header_title", x + 9, y - 23, Width - 20);
            var t = Ui.Measure("Runes", 17, true) + new Vector2(4, 4); if (Ui.Modern) Ui.Caps(x, y - 18, "Runes", 19, Ui.Ink, Align.Center, Width, .16f); else Ui.Text(x + 9 + (Width - 20) / 2 - t.x / 2, y - 23 + 25 - t.y / 2 - 3, "Runes", 17, 0xFFFFFF, true, Ui.Shadow);

            // the dark box behind the runes is stretched to end above the button
            const float button = 35; float save = y + Height - 15 - button, boxTop = y + 15, stretch = (save - boxTop - button / 2 - 2) / 504;
            var box = new Rect(x + 8, boxTop + 13 * stretch, 146, 504 * stretch); Ui.Cut(box, 9, 0x1F1F1F); Ui.Cut(new Rect(box.x + 4, box.y + 4 * stretch, box.width - 8, box.height - 8 * stretch), 7, 0x151515);

            for (int i = 0; i < model.Choices.Count; i++)
            {
                var c = model.Choices[i]; float rx = x + 5 + 11 + i % 3 * 45, ry = boxTop + 18 + i / 3 * 45; var r = new Rect(rx, ry, 40, 40);
                if (Ui.Modern) Ui.SlotBox(r, c.Highlighted ? 2 : 0, 0, Ui.Over(r)); else { Ui.Cut(new Rect(rx - 2, ry - 2, 44, 44), 7, 0x323232); Ui.Cut(new Rect(rx + 2, ry + 2, 36, 36), 5, 0x1F1F1F); }
                if (c.Highlighted && !Ui.Modern) Ui.Cut(new Rect(rx - 2, ry - 2, 44, 44), 7, 0xFFB63F, .1f);
                bool over = Tip(r, c.Item); using (Alpha(c.Dark ? .45f : over ? .7f : 1)) Ui.Item(Def(c.Item), rx - 10, ry - 10, 90);
                if (Ui.Click(r) && model.ClickRune(c)) Sound("button_click");
            }

            for (int i = 0; i < 4; i++) Slot(true, i, mid + 74, Down + i * 111 + 110, 40);
            for (int i = 0; i < 8; i++) Slot(false, i, mid + (i % 2 == 1 ? 0 : 150), Down + i * 55.5f + 110 - (i % 2 == 1 ? 55 : 0), 20);

            if (!Button("generic_green_button", "Save", mid - 50, save, 100, 19, true)) return;
            Ctx.Send(model.Packet());
            // The AIR client works on the player's own rune lists: they are changed at once, not with the server's answer.
            var me = Ctx.World.Player; me.Set(new StatValue { Type = StatType.Corerunes, Text = string.Join(",", model.Core) }); me.Set(new StatValue { Type = StatType.Minirunes, Text = string.Join(",", model.Mini) });
            Close();
        }

        /// <summary>VendorDemo: some slots filled and one waiting.</summary>
        internal void Demo(bool slots) { if (!slots) return; foreach (var c in model.Choices) c.Unlocked = true; void Put(bool core, int i, int id) { model.ClickSlot(core, i); model.ClickRune(model.Choices.Find(c => c.Core == core && c.Id == id)); } Put(true, 0, 1); Put(true, 1, 3); Put(false, 0, 2); Put(false, 1, 3); model.ClickSlot(true, 2); }

        private void Slot(bool core, int i, float cx, float cy, float radius)
        {
            var c = core ? RuneRules.SlotColor(i) : RuneColor.Mini;
            if (Ui.Modern) { var ring = new Rect(cx - radius, cy - radius, 2 * radius, 2 * radius); bool has = (core ? model.Core[i] : model.Mini[i]) != 0; float lit = Ui.Ease(Ui.IdOf(ring, 61), Ui.Over(ring)); uint ink = (uint)RuneRules.Rgb(c); Ui.Glow(ring, radius, radius * .4f, ink, (has ? .45f : .14f) + .3f * lit); Ui.Panel(ring, radius, 0x0B0E14, .92f, 0x2A3240, .92f, ink, .75f + .25f * lit, 2); }
            else {
            Disc(cx, cy, radius + 2, 0xAAAAAA); Disc(cx, cy, radius - 2, 0x1F1F1F); Disc(cx, cy, radius - 3.75f, (uint)RuneRules.Rgb(c)); Disc(cx, cy, radius - 6.25f, 0x1F1F1F); }
            var r = new Rect(cx - radius, cy - radius, 2 * radius, 2 * radius); int id = core ? model.Core[i] : model.Mini[i];
            if (id != 0) { int item = core ? RuneRules.CoreItem(id) : RuneRules.MiniItem(id); Ui.ItemAt(Def(item), cx, cy, core ? 150 : 50); Tip(r, item); }
            if (!Ui.Click(r)) return;
            model.ClickSlot(core, i); Sound("button_click");
        }
        private static void Disc(float x, float y, float r, uint color) => Ui.Round(new Rect(x - r, y - r, 2 * r, 2 * r), 2 * r, color);
    }
}
