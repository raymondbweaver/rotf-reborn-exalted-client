using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using RotfReborn.Protocol;

namespace RotfReborn.Vendors
{
    /// <summary>AIR market/utils GeneralUtils and SortUtils, and the numbers MemMarketBuyItem and MemMarketSellItem show.</summary>
    public static class MarketRules
    {
        private static readonly int[] Weapons = { 1, 2, 3, 8, 17, 24 }, Abilities = { 4, 5, 9, 11, 12, 13, 15, 16, 18, 19, 20, 21, 22, 23, 25 }, Armors = { 6, 7, 14 };
        private static readonly int[] NoMarket = { 2594, 2595, 20480, 2736, 2795, 8763, 8798, 8795, 8780, 8764, 8765, 8672, 585, 2323 };
        private const int PotionSlot = 10;

        /// <summary>May this item not be sold? The search list leaves such items out, the sell tab greys them.</summary>
        public static bool IsBanned(int type, XElement x)
        {
            if (x == null || NoMarket.Contains(type)) return true;
            bool always = type == 20818 || type == 21296;
            string file = x.Element("Texture")?.Element("File")?.Value;
            if (file == "oryxHordeObjects8x8" || file == "d2LofiObjEmbed" || As3.Has(x, "Soulbound") || As3.Id(x).ToLowerInvariant().Contains("admin")) return true;
            string rarity = Rarity(x);
            if (rarity == "Galactic") return true;
            int slot = As3.Int(x, "SlotType");
            if (slot == 27 || slot == 28) return true;
            bool rune = x.Elements("Activate").Any(a => a.Value == "RuneUnlock");
            if (slot == PotionSlot && !rune && !always && rarity != "Legendary" && rarity != "Primal") return true;
            if (As3.Has(x, "Tier"))
            {
                int tier = As3.Int(x, "Tier");
                if (Weapons.Contains(slot)) return tier <= 7;
                if (Abilities.Contains(slot)) return tier <= 3;
                if (Armors.Contains(slot)) return tier <= 8;
            }
            if (As3.Has(x, "BagType") && As3.Int(x, "BagType") < 3 && !always) return true;
            return As3.Has(x, "PetFood");
        }

        public static string Rarity(XElement x)
        {
            switch (As3.Int(x, "ItemGlow")) { case 1: return "Unique"; case 2: return "Heroic"; case 3: return "Legendary"; case 4: return "Artifact"; case 6: return "Primal"; }
            if (As3.Has(x, "Primal")) return "Primal";
            if (As3.Has(x, "Legendary")) return "Legendary";
            if (As3.Has(x, "Heroic") || As3.Has(x, "HighUT")) return "Heroic";
            if (As3.Has(x, "Unique") || As3.Has(x, "LowUT")) return "Unique";
            if (As3.Has(x, "Galactic")) return "Galactic";
            string r = x.Element("Rarity")?.Value;
            return r == "Legendary" || r == "Galactic" || r == "Primal" ? r : "None";
        }

        /// <summary>Hours an offer still runs. nowMs is Unix time in ms (AS3 new Date().time).</summary>
        public static double HoursLeft(MarketOffer o, double nowMs) => Math.Max(0, o.StartTime * 1000.0 + o.TimeLeft * 1000.0 - nowMs) / 3600000;
        public static string TimeText(double hours) => hours > 48 ? "+48h" : (int)Math.Floor(hours + 0.5) + "h";
        public static int TimeColor(double hours) => hours < 16 ? 0xFF4E42 : hours < 32 ? 0xFFD059 : 0x8CFF7C;
        public static int PriceSize(int price) => price > 9999 ? 14 : 16;

        public static void LowestFirst(List<MarketOffer> offers) => Sort(offers, 1);
        public static void HighestFirst(List<MarketOffer> offers) => Sort(offers, -1);
        private static void Sort(List<MarketOffer> offers, int way)
        {
            var sorted = (way > 0 ? offers.OrderBy(o => o.Price) : offers.OrderByDescending(o => o.Price)).ToList(); // stable, List.Sort is not
            offers.Clear(); offers.AddRange(sorted);
        }

        /// <summary>The buy tab's item list: every allowed item, or those whose id contains the search text.</summary>
        public static List<int> Search(IReadOnlyList<ObjectDef> itemsInDictionaryOrder, string text)
        {
            text = (text ?? "").ToLowerInvariant();
            return itemsInDictionaryOrder.Where(d => (text == "" || d.Id.ToLowerInvariant().Contains(text)) && !IsBanned(d.Type, d.Xml)).Select(d => d.Type).ToList();
        }

        /// <summary>AIR typeToIdItems_: everything of Class Equipment. An id used twice stands for its last type, as idToTypeItems_ does.</summary>
        public static List<ObjectDef> Items(IEnumerable<ObjectDef> objects)
        {
            var byType = new Dictionary<int, ObjectDef>(); var byId = new Dictionary<string, ObjectDef>(); var order = new List<int>();
            foreach (var d in objects)
            {
                if (d.Class != "Equipment" || d.Xml == null || d.Id == null) continue;
                if (!byType.ContainsKey(d.Type)) order.Add(d.Type);
                byType[d.Type] = d; byId[d.Id.ToLowerInvariant()] = d;
            }
            return As3.DictionaryOrder(order).Select(t => byId[byType[t].Id.ToLowerInvariant()]).ToList();
        }
    }

    /// <summary>State behind MemMarket and its tabs: what was asked, what came back. The screen only draws it.</summary>
    public sealed class MarketModel
    {
        public const int AnyItem = -1, Fame = 1, Hours = 48;
        private readonly Action<OutPacket> send; private readonly Action<string, string> dialog;
        public readonly List<MarketOffer> Results = new List<MarketOffer>(), MyOffers = new List<MarketOffer>();
        /// <summary>Slots picked on the sell tab, and those of an offer the server has not answered yet.</summary>
        public readonly SortedSet<int> Picked = new SortedSet<int>(); private int[] placing = new int[0];
        /// <summary>Slots that were just put up: the AIR client empties them at once, before the server's Update.</summary>
        public readonly HashSet<int> Sold = new HashSet<int>();
        public string CountText { get; private set; } = "Auction(s)";
        /// <summary>Fame as shown, and as it was when the offers on screen came: that decides which can be bought, as in MemMarketBuyItem.</summary>
        public int ShownFame, OfferFame;

        public MarketModel(Action<OutPacket> send, Action<string, string> dialog) { this.send = send; this.dialog = dialog; }

        public void OpenBuy() { Results.Clear(); CountText = "Auction(s)"; Search(AnyItem); }
        public void OpenSell() { MyOffers.Clear(); Picked.Clear(); Sold.Clear(); placing = new int[0]; AskMyOffers(); }
        public void Search(int itemType) => send(new MarketSearch { ItemType = itemType });
        public void AskMyOffers() => send(new MarketMyOffers());
        public bool CanBuy(MarketOffer o) => OfferFame >= o.Price;
        public void Buy(MarketOffer o) { if (CanBuy(o)) send(new MarketBuy { OfferId = o.Id }); }
        public void Remove(MarketOffer o) => send(new MarketRemove { OfferId = o.Id });
        public void Toggle(int slot) { if (!Picked.Remove(slot)) Picked.Add(slot); }

        /// <summary>The "Place" button's checks; true when it may ask "Are you sure".</summary>
        public bool CanPlace(string priceText, out int price)
        {
            price = As3.Int(priceText);
            if (price <= 0) { dialog("Error", "Invalid price."); return false; }
            if (Picked.Count == 0) { dialog("Error", "You must select at least 1 item."); return false; }
            return true;
        }
        public void Place(int price)
        {
            placing = Picked.ToArray();
            send(new MarketAdd { Slots = placing.Select(s => (byte)s).ToArray(), Price = price, Currency = Fame, Hours = Hours });
        }

        public void On(MarketSearchResult p, int fame)
        {
            CountText = p.Results.Length + " Auction(s)"; Results.Clear();
            if (p.Description != "") { dialog("Error", p.Description); return; }
            OfferFame = fame; Results.AddRange(p.Results); MarketRules.LowestFirst(Results);
        }
        public void On(MarketBuyResult p)
        {
            if (p.Code != -1) { dialog("Error", p.Description); return; }
            int at = Results.FindIndex(o => o.Id == p.OfferId);
            if (at >= 0)
            {
                int price = Results[at].Price; Results.RemoveAt(at);
                if (price > 0) { ShownFame = Math.Max(ShownFame - price, 0); CountText = Math.Max(As3.Int(CountText.Split(' ')[0]) - 1, 0) + " Auction(s)"; }
            }
            dialog("Success", p.Description);
        }
        public void On(MarketAddResult p)
        {
            if (p.Code != -1) { placing = new int[0]; dialog("Error", p.Description); return; }
            foreach (int s in placing) { Sold.Add(s); Picked.Remove(s); }
            placing = new int[0]; AskMyOffers(); dialog("Success", p.Description);
        }
        public void On(MarketRemoveResult p) { if (p.Description != "") dialog("Error", p.Description); }
        public void On(MarketMyOffersResult p) { MyOffers.Clear(); MyOffers.AddRange(p.Results); MarketRules.HighestFirst(MyOffers); }
    }
}
