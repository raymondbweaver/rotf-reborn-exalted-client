using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>An open book (AIR Book/MemBook): title, text, "Close".</summary>
    internal sealed class BookWindow : VendorWindow
    {
        private readonly string title, text;
        public BookWindow(Entity e) { title = Attribute(e, "Title"); text = Attribute(e, "Description"); }
        public static string Attribute(Entity e, string name) => (string)e.Def?.Xml?.Element("Book")?.Attribute(name) ?? "";

        public override void Draw(float w)
        {
            Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0x242223, .5f);
            const float width = 422; float height = Ui.Measure(text, 17, false, width - 50).y + 4 + 160, x = w / 2 - width / 2 - 100, y = 275 + StageUi.Extra / 2 - height / 2 + 20, mid = x + width / 2;
            if (Ui.Modern) { Ui.Card(new Rect(x - 4, y - 26, width + 8, height + 30), 13, true); Ui.Hair(x + 14, y + 20, width - 28); }
            else { Ui.Cut(new Rect(x, y, width, height), 12, 0x323232); Ui.CutFrame(new Rect(x, y, width, height), 12, 2, 0x484848); }
            float hx = x + 9, hy = y - 23, hw = width - 20; Ui.Slice("modal_header_title", hx, Mathf.Round(hy), hw);
            var t = Ui.Measure(title, 17) + new Vector2(4, 4); Ui.Text(hx + hw / 2 - t.x / 2, hy + 25 - t.y / 2 - 3, title, 17, 0xFFFFFF, false, Ui.Shadow);

            // SimpleText.center goes by the longest line, not by the field: the class corrects the worst titles by hand
            var m = Ui.Metrics(text, 17, false, width - 50); string low = title.ToLowerInvariant(); float fix = low.Contains("beholders") ? 12 : low.Contains("blood") ? 5 : 0;
            Ui.Text(hx + hw / 2 - fix - m.x / 2, y + height / 2 - 10 - m.y / 2, text, 17, 0xFFFFFF, false, Ui.Shadow, Align.Center, width - 50, true);

            // TitleMenuOption: a green button behind 20 px bold text, the whole yellowish under the mouse
            var c = Ui.Metrics("Close", 20, true); float cx = mid - 53 + 25, cy = y + height - 15 - 35; var r = new Rect(cx + c.x / 2 - 53, cy - 3, 106, 35);
            bool click = Ui.Click(r, out bool over, out _); var old = GUI.color; if (over) GUI.color = old * new Color(1, .863f, .522f);
            Ui.Slice("generic_green_button", r.x, r.y, 106); Ui.Text(cx, cy, "Close", 20, 0xFFFFFF, true, Ui.ShadowSoft); GUI.color = old;
            if (click) { Ui.ClickSound(); Close(); }
        }
    }
}
