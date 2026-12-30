using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>The "Auction" (AIR market/MemMarket with MemMarketBuyTab and MemMarketSellTab). Positions are those classes' own.</summary>
    internal sealed class MarketWindow : VendorWindow
    {
        private readonly MarketModel model; public bool Buying { get; private set; }
        // buy tab
        private readonly UiInput search = new UiInput(); private readonly UiScrollbar itemBar = new UiScrollbar(); private readonly UiSlider offerBar = new UiSlider();
        private static List<ObjectDef> all; private List<int> items = new List<int>(); private float itemsX; private readonly HashSet<int> touched = new HashSet<int>();
        // sell tab
        private readonly UiInput price = new UiInput { Allow = c => c >= '0' && c <= '9' }; private readonly UiScrollbar myBar = new UiScrollbar();
        private struct Slot { public int Index, Type; public string Data; public bool Banned; } private readonly List<Slot> slots = new List<Slot>();

        public MarketWindow(MarketModel model) { this.model = model; model.ShownFame = Ctx.World.Player.Int(StatType.Fame); ShowBuy(); }

        private void ShowBuy() { Buying = true; search.Text = ""; Filter(true); offerBar.Reset(); model.OpenBuy(); }
        private void ShowSell()
        {
            Buying = false; price.Text = ""; slots.Clear(); var me = Ctx.World.Player; int count = me.Int(StatType.Hasbackpack) != 0 ? 20 : 12;
            for (int i = 4; i < count; i++) { int type = me.Item(i); var d = Def(type); slots.Add(new Slot { Index = i, Type = d == null ? -1 : type, Data = me.ItemData(i), Banned = d != null && MarketRules.IsBanned(type, d.Xml) }); }
            model.OpenSell();
        }

        /// <summary>VendorDemo: the sell tab with two items picked, or 22 made-up offers.</summary>
        internal void Demo(bool sell, bool buy)
        {
            if (sell) { ShowSell(); model.Toggle(4); model.Toggle(6); }
            int now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(); MarketOffer Offer(int id, int type, int price, int hours) => new MarketOffer { Id = id, ItemType = type, SellerName = "", Price = price, StartTime = now, TimeLeft = hours * 3600, ItemData = "" };
            var some = new List<MarketOffer>(); for (int i = 0; i < 22; i++) some.Add(Offer(700 + i, i % 2 == 0 ? 306 : 0x24a, 25 + i * 900, 10 + i * 2));
            if (sell) model.On(new MarketMyOffersResult { Results = some.ToArray() }); else if (buy) model.On(new MarketSearchResult { Results = some.ToArray(), Description = "" }, 5000);
        }

        private void Filter(bool everything)
        {
            if (all == null) { var data = Ctx.Get<IGameData>(); if (data == null) return; all = MarketRules.Items(data.Objects); }
            string t = search.Text; items = everything ? MarketRules.Search(all, "") : t.Trim() == "" ? new List<int>() : MarketRules.Search(all, t);
            itemsX = everything ? 3 : 1; itemBar.Pos = 0; touched.Clear();
        }

        public override void Draw(float w)
        {
            if (Ui.Modern) { Ui.Scene(4, .86f); Ui.Card(new Rect(4, 48, 251, 430 + StageUi.Extra), 11); Ui.Card(new Rect(262, 60, 534, 418 + StageUi.Extra), 11); }
            else { Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0x212121, .95f); Ui.Slice("popup_content_decoration2", 0, 0, 255, 480 + StageUi.Extra); }
            Ui.Slice("new_popup_header", 0, -58, w); Ui.Slice("popup_header_title", 0, StageUi.Height - 100, w);
            Ui.Slice("popup_content_decoration2", Mathf.Round(w / 2 - 100), -17, 200, 75);
            if (Ui.Modern) { Ui.Caps(0, 15, "Auction", 25, Ui.Ink, Align.Center, w, .16f); Ui.Hair(w / 2 - 120, 50, 240, .4f); }
            var t = Ui.Measure("Auction", 24, true) + new Vector2(4, 4); if (!Ui.Modern) Ui.Text(w / 2 - t.x / 2, 75 / 2f - t.y / 2 - 8, "Auction", 24, 0xFFFFFF, true, Ui.Shadow);
            Ui.Text(39, 9, model.ShownFame.ToString(), 16, 0xFFFFFF, true, Wide, alpha: .85f);
            Ui.Icon(Ui.Sheet("lofiObj3", 224), 5, 0, 40);
            if (Ui.Modern) Ui.Text(w - 216, 9, "Active market tax: 5%", 15, Ui.Mute, false, Ui.Soft, Align.Right, 200);
            else using (Ui.Clip(new Rect(w - 176, 9, 160, 20))) Ui.Text(w - 176, 9, "Active market tax: 5%", 16, 0xFFFFFF, true, Wide, alpha: .85f); // the field is 160 wide and cuts the % off

            float mid = w / 2 - 50; bool buy, sell, done = Button("generic_green_button", "Done", mid, StageUi.Height - 83, 100);
            buy = Button("generic_gray_button", "Buy", mid - 132, StageUi.Height - 82, 100); sell = Button("generic_gray_button", "Sell", mid + 132, StageUi.Height - 82, 100);
            Veil(new Rect(Buying ? mid - 132 : mid + 132, StageUi.Height - 82, 100, 35), 0x1F1F1F, .5f);
            if (Buying) DrawBuy(); else DrawSell();
            if (done) { search.Focused = price.Focused = false; Close(); } else if (buy) { price.Focused = false; ShowBuy(); } else if (sell) { search.Focused = false; ShowSell(); }
        }

        /// <summary>TextInputField: the grey box with its 2 px line, and the text 6 in.</summary>
        private static bool Field(UiInput input, float x, float y, float width)
        {
            if (Ui.Modern) Ui.Well(new Rect(x - 1, y - 1, width + 2, 32), 7, .62f, input.Focused ? Ui.Accent : Ui.Edge, input.Focused ? .8f : .28f); else { Ui.Fill(new Rect(x - 1, y - 1, width + 2, 32), 0x454545); Ui.Fill(new Rect(x + 1, y + 1, width - 2, 28), 0x363636); }
            return input.Draw(new Rect(x + 6, y, width - 8, 30), 20, 0xB3B3B3);
        }

        private void DrawBuy()
        {
            if (Field(search, 14, 90, 228)) { if (search.Text == "") { Filter(true); model.Search(MarketModel.AnyItem); } else Filter(false); }
            Ui.Text(11, 52, model.CountText, 12, 0xFFFFFF, true, Ui.Shadow); Ui.Text(11, 65, "Search", 16, 0xB3B3B3, true, Ui.Shadow);
            using (Alpha(.5f)) Ui.IconAt(Ui.Sheet("customspecial8x8", 5), 234, 75, 40);

            const float step = 55, top = 130; float height = 340 + StageUi.Extra, room = 365 + StageUi.Extra; int rows = (items.Count + 3) / 4; float total = rows == 0 ? 0 : (rows - 1) * step + 56;
            var window = new Rect(10, top, 250, height);
            if (total > height) itemBar.Draw(229, top, 18, height, height, total, new Rect(0, 48, 255, 432 + StageUi.Extra));
            float scroll = total > height ? itemBar.Pos * (total - height) : 0;
            using (Ui.Clip(window))
                for (int row = Mathf.Max(0, (int)(scroll / step) - 1); row < rows && row * step - scroll < height; row++)
                    for (int c = 0; c < 4 && row * 4 + c < items.Count; c++)
                    {
                        int type = items[row * 4 + c]; float x = itemsX + 10 + c * step, y = top + row * step - scroll; var r = new Rect(x, y, 50, 50);
                        bool over = Tip(r, type); if (over) touched.Add(type);
                        Ui.Slice(over ? "popup_content_decoration2" : "popup_content_decoration3", x, y, 50, 50, Look.Normal, over || !touched.Contains(type) ? .8f : 1);
                        using (Alpha(over ? 1 : .8f)) Ui.Item(Def(type), x - 3, y - 3);
                        if (Ui.Click(r)) model.Search(type);
                    }

            float content = Rows(model.Results.Count), offset = content > room ? offerBar.Draw(774, 70, room, content, new Rect(270, 70, 500, room)) : 0;
            if (content <= room) offerBar.Reset();
            using (Ui.Clip(new Rect(270, 70, 500, room)))
                for (int i = 0; i < model.Results.Count; i++)
                {
                    var o = model.Results[i]; bool can = model.CanBuy(o);
                    if (Offer(o, i, offset, room, can ? 1 : .5f, can, can ? "generic_green_button" : "generic_gray_button", "Purchase")) AskFirst("Are you sure you want to buy this item?", () => model.Buy(o));
                }
        }

        private static float Rows(int offers) => offers == 0 ? 0 : (offers - 1) / 3 * 63 + 56;

        /// <summary>MemMarketBuyItem and MemMarketSellItem: item, price, hours left and a button. True when the button was clicked.</summary>
        private static bool Offer(MarketOffer o, int i, float offset, float height, float alpha, bool enabled, string art, string label)
        {
            float x = 271 + i % 3 * 160, y = 70 + i / 3 * 63 - offset; if (y > 70 + height || y < 0) return false;
            if (Ui.Modern)
            {
                var card = new Rect(x - 2, y - 2, 155, 58); bool on = enabled && Tip(new Rect(x, y, 50, 50), o.ItemType, o.ItemData); var d = Def(o.ItemType); if (Ui.Repaint) Ui.Tile(card, 8, Ui.Ease(Ui.IdOf(card, 91), Ui.Over(card)));
                Ui.SlotBox(new Rect(x + 3, y + 5, 44, 44), 0, Ui.Rarity(d), on); Ui.ItemAt(d, x + 25, y + 27, 88); double left = MarketRules.HoursLeft(o, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()); string gold = o.Price.ToString(); float gw = Ui.Measure(gold, 15, true).x;
                Ui.Art(2, x + 61, y + 10, 16); Ui.Text(x + 69, Ui.MiddleY(y + 11, 15, true), gold, gw > 48 ? 12 : 15, 0xFFD9A0, true, Ui.Soft); Ui.Text(x + 100, Ui.MiddleY(y + 11, 11), MarketRules.TimeText(left), 11, (uint)MarketRules.TimeColor(left), true, Ui.Soft, Align.Right, 52);
                var b = new Rect(x + 54, y + 24, 95, 26); bool hit = Ui.Click(b, out bool lit, out bool down, enabled); Ui.ButtonFace(b, label == "Remove" ? Ui.Face.Quiet : Ui.Face.Primary, lit, down, enabled); Ui.Text(b.x, Ui.MiddleY(b.center.y, 14, true), label, 14, enabled ? Ui.Ink : Ui.Faint, true, Ui.Soft, Align.Center, b.width); if (hit) Ui.ClickSound(); return hit;
            }
            Ui.Slice("popup_content_decoration2", x, y, 50, 50);
            bool click = false, over = enabled && Tip(new Rect(x - 3, y - 3, 50, 50), o.ItemType, o.ItemData);
            using (Alpha(over ? .7f : 1)) Ui.Item(Def(o.ItemType), x - 3, y - 3);
            string price = o.Price.ToString(); int size = MarketRules.PriceSize(o.Price); double hours = MarketRules.HoursLeft(o, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            Ui.Text(x + 94 - (Ui.Measure(price, size, true).x + 4) / 2, y, price, size, 0xFFFFFF, true, Wide);
            Ui.Text(x + 6, y + 2, MarketRules.TimeText(hours), 12, (uint)MarketRules.TimeColor(hours), true, Wide);
            if (enabled) click = Button(art, label, x + 54, y + 17, 80, 14); else DeadButton(art, label, x + 54, y + 17, 80, 14);
            Veil(new Rect(x - 3, y - 3, 140, 58), 0x212121, alpha); return click;
        }

        private void DrawSell()
        {
            Ui.Text(8, 63, "Inventory", 16, 0xB3B3B3, true, Wide, alpha: .75f); Ui.Text(8, 205, "Backpack", 16, 0xB3B3B3, true, Wide, alpha: .75f);
            for (int i = 0; i < slots.Count; i++)
            {
                var s = slots[i]; float x = 10 + i % 4 * 62, y = 90 + i / 4 * 62 + (i >= 8 ? 18 : 0); Ui.Slice("popup_content_decoration2", x, y, 50, 50);
                if (s.Type < 0 || model.Sold.Contains(s.Index)) continue;
                if (Ui.Modern && model.Picked.Contains(s.Index)) Ui.SlotBox(new Rect(x, y, 50, 50), 2); else if (model.Picked.Contains(s.Index)) Ui.Cut(new Rect(x, y, 50, 50), 10, 0xFFB63F, .1f);
                var r = new Rect(x - 3, y - 3, 53, 53); bool over = Tip(new Rect(x - 3, y - 3, 50, 50), s.Type, s.Data);
                using (Alpha(s.Banned ? .3f : over ? .7f : 1)) Ui.Item(Def(s.Type), x - 3, y - 3);
                if (!s.Banned && Ui.Click(r)) model.Toggle(s.Index);
            }
            Ui.IconAt(Ui.Sheet("lofiObj3", 224), 9 + 18, 359 + 18, 80);
            Field(price, 54, 363, 100);
            if (Button("generic_green_button", "Place", 162, 359, 83) && model.CanPlace(price.Text, out int fame)) AskFirst("Are you sure you want to sell these items?", () => model.Place(fame));
            var refresh = new Rect(110, 409.5f, 40, 40); bool click = Ui.Click(refresh, out bool on, out _);
            using (Alpha(on ? 1 : .7f)) Ui.IconAt(Ui.Sheet("customspecial8x8", 18), 130, 409.5f + 22, 100);
            if (click) model.AskMyOffers();

            float content = Rows(model.MyOffers.Count); float room = 415 + StageUi.Extra; var area = new Rect(270, 70, 500, room);
            bool scrolls = content > room + (StageUi.Extra > 0 ? 0 : 21); // on the AIR stage seven rows count as fitting
            if (scrolls) myBar.Draw(774, 70, 22, room, room, content, area); else myBar.Pos = 0;
            using (Ui.Clip(area))
                for (int i = 0; i < model.MyOffers.Count; i++) { var o = model.MyOffers[i]; if (Offer(o, i, scrolls ? myBar.Pos * (content - room - 3) : 0, room, 1, true, "generic_gray_button", "Remove")) AskFirst("Are you sure you want to remove this item?", () => model.Remove(o)); }
        }
    }
}
