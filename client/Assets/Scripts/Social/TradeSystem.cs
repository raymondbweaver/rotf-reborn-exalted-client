using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>TradePanel, 200 x 400 at 0,200 of the side panel: our things above, theirs below, Cancel and Trade.</summary>
    [GameSystem(530)]
    public sealed class TradeSystem : GameSystem
    {
        private const float Top = 200, W = 200, H = 400, SlotSize = 40, SlotStep = 44, Left = 14, TheirTop = 174, ButtonWidth = 80;
        private static readonly Corners[] Cuts =
        {
            Corners.TL | Corners.BL, Corners.None, Corners.None, Corners.TR | Corners.BR,
            Corners.TL, Corners.None, Corners.None, Corners.TR,
            Corners.BL, Corners.None, Corners.None, Corners.BR,
        };
        private TradeState trade;
        internal bool Open => trade != null;

        protected override void Init()
        {
            Ctx.Provide(this);
            Ctx.Packets.On<TradeStart>(p => { if (trade == null) trade = new TradeState(Ctx.World.Player?.Name ?? "", p, Ctx.Now); });
            Ctx.Packets.On<TradeChanged>(p => trade?.TheirOffer(p.Offer, Ctx.Now));
            Ctx.Packets.On<TradeAccepted>(p => trade?.TheyAccepted(p.MyOffer, p.YourOffer));
            Ctx.Packets.On<TradeDone>(p => trade = null);
            Application.focusChanged += on => { if (on) trade?.Reset(Ctx.Now); }; // TradePanel.onActivate
        }
        public override void LeaveWorld() => trade = null;
        public override void Tick(int now, int dt) => trade?.Tick(now);

        public override void DrawUi()
        {
            if (trade == null || Ctx.Screen != Screen.Game) return;
            using (Ui.Panel())
            {
                if (Ui.Modern) { Ui.Card(new Rect(4, Top + 1, 192, 172)); Ui.Card(new Rect(4, Top + TheirTop + 2, 192, H - TheirTop - 6)); }
                DrawSide(trade.Mine, Left, Top, true); DrawSide(trade.Theirs, Left, Top + TheirTop, false);
                Vector2 s = Ui.TextButtonSize("Cancel", 16, ButtonWidth); float y = Top + H - s.y - 10;
                if (Ui.TextButton(W / 4 - s.x / 2, y, 16, "Cancel", ButtonWidth)) { Ctx.Send(new CancelTrade()); trade = null; return; }
                if (TradeButton(new Rect(W * 3 / 4 - s.x / 2, y, s.x, s.y)) && trade.Accept()) Ctx.Send(new AcceptTrade { MyOffer = trade.Mine.Offer(), YourOffer = trade.Theirs.Offer() });
            }
        }

        /// <summary>TradeButton: grey, a bar fills it for 3 s, then it can be pressed.</summary>
        private bool TradeButton(Rect r)
        {
            bool ready = trade.State == TradeState.Button.Normal; string text = trade.State == TradeState.Button.Waiting ? "Waiting" : "Trade";
            Ui.Plate(r, Ui.Over(r), ready);
            if (trade.State == TradeState.Button.Countdown)
            {
                using (Ui.Clip(new Rect(r.x, r.y, r.width * trade.Progress(Ctx.Now), r.height))) { if (Ui.Modern) Ui.ButtonFace(r, Ui.Face.Quiet, false, false); else Ui.Cut(r, 4, 0xBFBFBF); }
                if (!Ui.Modern) Ui.CutFrame(r, 4, 2, Draw.White);
            }
            Ui.Text(r.x + r.width / 2 - Ui.Measure(text, 16, true).x / 2 - 2, r.y + 1, text, 16, Draw.Dark, true, Ui.Modern ? Ui.Soft : null);
            return ready && Ui.Click(r);
        }

        private void DrawSide(TradeSide side, float x, float y, bool mine)
        {
            string says; uint color = Draw.Grey;
            switch (side.Says)
            {
                case TradeSide.Message.NotEnoughSpace: says = "Not enough space for trade!"; color = 0xFF0000; break;
                case TradeSide.Message.Accepted: says = "Trade accepted!"; color = 0x89AB5C; break;
                case TradeSide.Message.Waiting: says = "Player is selecting items"; break;
                default: says = "Click items you want to trade"; break;
            }
            if (Ui.Modern) { Ui.Text(x - 2, y + 3, side.Name, 17, color == Draw.Grey ? Ui.Ink : color, true, Ui.Soft); Ui.Text(x - 2, y + 23, says, 12.5f, color, false, Ui.Soft); }
            else { Ui.Text(x, y, side.Name, 20, color, true, Ui.Shadow); Ui.Text(x, y + 22, says, 12, color, false, Ui.Shadow); }
            for (int i = 0; i < TradeSide.Slots; i++) DrawSlot(side, i, new Rect(x + i % 4 * SlotStep, y + 46 + i / 4 * SlotStep, SlotSize, SlotSize), mine);
        }

        private void DrawSlot(TradeSide side, int i, Rect r, bool mine)
        {
            var item = side.Items[i]; Color old = GUI.color;
            if (!item.Tradeable) GUI.color = old * new Color(.4f, .4f, .4f); // MoreColorUtil.veryDarkCT
            var data = Ctx.Get<IGameData>(); var def = item.Item == -1 ? null : data?.Object(item.Item);
            if (Ui.Modern) Ui.SlotBox(r, item.Included ? 2 : 0, Ui.Rarity(def), Ui.Over(r)); else Ui.Cut(r, 4, item.Included ? 0xFFCD57u : 0x545454u, 1, Cuts[i]);
            if (def != null)
            {
                Vector2 o = Offset(item.Item, item.SlotType);
                Ui.ItemAt(def, r.x + 20 + o.x, r.y + 20 + o.y);
                string count = Count(item, def); if (count != null) Ui.Text(r.x - 8 + 10 + o.x, r.y - 8 + 5 + o.y, count, 12, Draw.White);
            }
            else if (item.Item == -1) EmptySlot(i, item.SlotType, r);
            GUI.color = old;
            if (item.Included && !Ui.Modern) Ui.CutFrame(r, Cuts[i] == Corners.None ? 0 : 4, 2, 0xFEFE8E);
            if (def == null || !r.Contains(Ui.Mouse)) return;
            if (Ui.Repaint) Ctx.Get<ITooltips>()?.Item(item.Item, item.ItemData);
            if (mine && Event.current.type == EventType.MouseDown && Event.current.button == 0)
            {
                Event.current.Use();
                if (trade.Toggle(i, Ctx.Now)) Ctx.Send(new ChangeTrade { Offer = trade.Mine.Offer() });
            }
        }

        /// <summary>Slot.drawBackground's hint: a dim picture of what is worn there, or the number of the inventory slot.</summary>
        private static void EmptySlot(int i, int slotType, Rect r)
        {
            int hint = slotType > 0 && slotType < Hints.Length ? Hints[slotType] : -1;
            if (hint < 0) { if (i >= TradeSide.Worn) { string n = (i - 3).ToString(); Ui.Text(r.x + 20 - Ui.Metrics(n, Ui.Modern ? 15 : 26, true).x / 2, Ui.Modern ? Ui.MiddleY(r.y + 20, 15, true) : r.y + 2, n, Ui.Modern ? 15 : 26, Ui.Modern ? Ui.Faint : Draw.Dark, true); } return; }
            Vector2 o = slotType == 9 ? new Vector2(-2, -2) : slotType == 11 ? new Vector2(0, -2) : Vector2.zero;
            // 32 units large; the bitmap has a margin of 12
            Ui.Icon(Ui.Sheet(slotType == 9 ? "lofiObj" : hint >= 1000 ? "lofiObj6" : "lofiObj5", hint % 1000), r.x + 4 + o.x - 12, r.y + 4 + o.y - 12, 80, 0, Look.Silhouette);
        }
        // per slot type: the cell in lofiObj5, or 1000 + the cell in lofiObj6; 9 (ring) is in lofiObj
        private static readonly int[] Hints = { -1, 48, 96, 80, 1080, 1112, 0, 32, 64, 44, -1, 1064, 1160, 1032, 16, 1048, 1096, 112, 1128, 1000, 1016, 1144, 1176, 1192, -1 };

        private static Vector2 Offset(int item, int slotType) => slotType == 9 ? new Vector2(item == 2878 ? 0 : -2, 0) : slotType == 11 ? new Vector2(0, -2) : Vector2.zero;

        private static string Count(TradeItem item, ObjectDef def)
        {
            if (!string.IsNullOrEmpty(item.ItemData))
            {
                var m = System.Text.RegularExpressions.Regex.Match(item.ItemData, "\"Stack\"\\s*:\\s*(\\d+)");
                if (m.Success && m.Groups[1].Value != "0") return m.Groups[1].Value;
            }
            return def.Xml?.Element("Doses")?.Value ?? def.Xml?.Element("Quantity")?.Value;
        }
    }
}
