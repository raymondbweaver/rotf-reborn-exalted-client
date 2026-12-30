using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>The spaceship's panel (AIR starforce/MemStarforce and MemStarforceComponent): four zones that cost fuel.</summary>
    internal sealed class StarforceWindow : VendorWindow
    {
        private static readonly string[] Pictures = { "SungravelEmbed", "SplinterspireEmbed", "FlamefeatherEmbed", "FrostwoodEmbed" };
        // What it says when opened: the AIR client does not follow the stats while it is open.
        private readonly int fuel = Ctx.World.Player.Int(StatType.Fuel); private readonly string name = Ctx.World.Player.Name;

        public override void Draw(float w)
        {
            const string plate = "popup_content_decoration2"; float mid = w / 2;
            Ui.Fill(new Rect(0, 0, w, StageUi.Height), Ui.Modern ? 0x070A10u : 0x2B2B2B, .8f); Ui.Fill(new Rect(0, StageUi.Height - 75, w, 75), 0, .2f);

            string amount = fuel.ToString(); var f = Ui.Measure(amount, 24, true) + new Vector2(4, 4); float bar = Mathf.Max(380, 50 + f.x + 40), fx = (w - 50 - bar) / 2;
            Ui.Slice(plate, Mathf.Round(fx + 50), 378, bar, 44); Ui.Slice(plate, Mathf.Round(fx), 350, 100, 100);
            Ui.Slice(plate, -1, 47, w + 2, 250);
            Ui.Slice("new_popup_header", 0, Mathf.Round(-Ui.SliceSize("new_popup_header").y / 2 + 10), w); Ui.Slice("popup_header_title", 0, StageUi.Height - 100, w);
            float first = (int)((w - 450) / 2); Ui.Slice(plate, first - 80, 100, 614, 128);
            Ui.Slice(plate, Mathf.Round(mid - 80), 54, 160, 30); Ui.Slice(plate, Mathf.Round(mid - 100), -16, 200, 80);
            var t = Ui.Measure(name, 24, true) + new Vector2(4, 4); if (Ui.Modern) Ui.Caps(0, 18, name, 25, Ui.Ink, Align.Center, w, .16f); else Ui.Text(mid - t.x / 2, 40 - t.y / 2 - 8, name, 24, 0xFFFFFF, true, Ui.Shadow);
            Ui.Text(Mathf.Round(mid - 80) + 80 - (Ui.Measure("Galactic Zones", 17, true).x + 4) / 2, 60, "Galactic Zones", 17, 0xCFCFCF, true, Ui.Shadow);
            Ui.Text(fx + 100 + (bar - 50) / 2 - f.x / 2, 400 - f.y / 2, amount, 24, 0xCFCFCF, true, Ui.Shadow);
            var can = Ui.Sheet("customspecial8x8", 21); Ui.Picture(can, new Rect(Mathf.Round(fx) + 10, 360, 80, 80));

            bool done = Button("generic_green_button", "Done", mid - 50, StageUi.Height - 82.5f, 100);
            for (int i = 0; i < 4; i++)
            {
                float x = first + i * 150 - 62; var art = Ctx.Get<ISprites>()?.Picture(Pictures[i]);
                if (art != null) Ui.Picture(new SpriteRef { Texture = art, Uv = new Rect(0, 0, 1, 1), Width = art.width, Height = art.height }, new Rect(x, 100, 128, 128));
                string cost = StarforceRules.Fuel[i].ToString(); float cw = Ui.Measure(cost, 15, true).x + 4, cx = x + 64 - cw / 2;
                bool fly = StarforceRules.CanFly(i, fuel); string label = StarforceRules.Names[i];
                if (fly) { if (Button("generic_green_button", label, x - 1, 250, 130, 14)) Ctx.Send(StarforceRules.Packet(i)); }
                else { DeadButton("generic_gray_button", label, x - 1, 250, 130, 14); Veil(new Rect(x - 1, 250, 130, 35), 0x1F1F1F, .6f); }
                Ui.Text(cx, 229, cost, 15, 0xFFFFFF, true, Ui.Shadow); Ui.Picture(can, new Rect(cx - 20, 229, 20, 20));
            }
            if (done) Close();
        }
    }
}
