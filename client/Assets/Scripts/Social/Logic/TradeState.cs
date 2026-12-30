using System;
using RotfReborn.Protocol;

namespace RotfReborn.Social
{
    /// <summary>One side of a trade: the AIR client's TradeInventory without its pictures.</summary>
    public sealed class TradeSide
    {
        public const int Slots = 12, Worn = 4;
        public enum Message { ClickItems, NotEnoughSpace, Accepted, Waiting }
        public string Name; public TradeItem[] Items; public Message Says;

        public TradeSide(string name, TradeItem[] items)
        {
            Name = name; Items = new TradeItem[Slots];
            for (int i = 0; i < Slots; i++) Items[i] = items != null && i < items.Length ? items[i] : new TradeItem { Item = -1 };
        }
        public bool[] Offer() => Array.ConvertAll(Items, i => i.Included);
        public void SetOffer(bool[] offer) { for (int i = 0; i < Slots && i < offer.Length; i++) Items[i].Included = offer[i]; }
        public bool IsOffer(bool[] offer) { for (int i = 0; i < Slots; i++) if (i >= offer.Length || offer[i] != Items[i].Included) return false; return true; }
        public int Included { get { int n = 0; foreach (var i in Items) if (i.Included) n++; return n; } }
        public int Empty { get { int n = 0; for (int i = Worn; i < Slots; i++) if (Items[i].Item == -1) n++; return n; } }
    }

    /// <summary>An open trade: TradePanel and TradeButton. The Trade button wakes 3 s after any change, so nobody accepts a swapped offer by accident.</summary>
    public sealed class TradeState
    {
        public const int WaitTime = 2999;
        public enum Button { Countdown, Normal, Waiting, Disabled }
        public TradeSide Mine, Theirs; public Button State { get; private set; }
        private int resetAt;

        public TradeState(string me, TradeStart start, int now) { Mine = new TradeSide(me, start.MyItems); Theirs = new TradeSide(start.YourName, start.YourItems); Check(now); Reset(now); }

        /// <summary>Click on one of our items. True if it changed: send ChangeTrade with Mine.Offer().</summary>
        public bool Toggle(int slot, int now)
        {
            if (slot < 0 || slot >= TradeSide.Slots || !Mine.Items[slot].Tradeable) return false;
            Mine.Items[slot].Included = !Mine.Items[slot].Included; Check(now); return true;
        }
        public void TheirOffer(bool[] offer, int now) { Theirs.SetOffer(offer); Check(now); }
        /// <summary>TradeAccepted: the other one agrees, if it is still to these offers.</summary>
        public void TheyAccepted(bool[] mine, bool[] theirs) { if (Mine.IsOffer(mine) && Theirs.IsOffer(theirs)) Theirs.Says = TradeSide.Message.Accepted; }
        /// <summary>Click on Trade. True if it may be sent now: send AcceptTrade with both offers.</summary>
        public bool Accept() { if (State != Button.Normal) return false; State = Button.Waiting; Mine.Says = TradeSide.Message.Accepted; return true; }
        /// <summary>Also called when the window gets the focus back (TradePanel.onActivate).</summary>
        public void Reset(int now) { resetAt = now; State = Button.Countdown; }
        public void Tick(int now) { if (State == Button.Countdown && now - resetAt >= WaitTime) State = Button.Normal; }
        public float Progress(int now) => State == Button.Countdown ? Math.Min(1, (now - resetAt) / (float)WaitTime) : 0;

        private void Check(int now)
        {
            int mine = Mine.Included, theirs = Theirs.Included;
            bool iFit = theirs - mine - Mine.Empty <= 0, theyFit = mine - theirs - Theirs.Empty <= 0;
            Mine.Says = iFit ? TradeSide.Message.ClickItems : TradeSide.Message.NotEnoughSpace;
            Theirs.Says = theyFit ? TradeSide.Message.Waiting : TradeSide.Message.NotEnoughSpace;
            if (iFit && theyFit) Reset(now); else State = Button.Disabled;
        }
    }
}
