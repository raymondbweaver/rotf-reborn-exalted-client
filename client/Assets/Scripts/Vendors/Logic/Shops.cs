using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.Protocol;

namespace RotfReborn.Vendors
{
    /// <summary>What an object sells and who may buy it: AIR SellableObject with Merchant, GuildMerchant and ClosedVaultChest, and SellableObjectPanel's checks.</summary>
    public static class ShopRules
    {
        public const int Gold = 0, Fame = 1, GuildFame = 2, NoCurrency = -1;
        public const string VaultChest = "Vault Chest", VaultText = "A chest that will safely store 8 items and is accessible by all of your characters.";
        public enum Block { None, Stars, GuildRank }

        /// <summary>The item in a Merchant's stand; -1 while the server has not said.</summary>
        public static int Merchandise(Entity e) => e.Int(StatType.MerchandiseType, -1);
        public static int Currency(Entity e) => e.Int(StatType.MerchandiseCurrency, e.Def?.Class == "GuildMerchant" ? GuildFame : NoCurrency);
        public static int Price(Entity e, int playerRank)
        {
            int price = e.Int(StatType.MerchandisePrice, e.Def?.Class == "GuildMerchant" ? As3.Int(e.Def.Xml, "Price") : 0);
            return e.Def?.Class == "ClosedVaultChest" ? VaultPrice(playerRank, price) : price;
        }
        /// <summary>Supporter ranks pay less for a vault chest.</summary>
        public static int VaultPrice(int rank, int price) { switch (rank) { case 10: return 150; case 20: return 125; case 30: return 100; case 40: return 75; case 50: return 25; case 60: return 0; default: return price; } }
        public static int GuildRankNeeded(Entity e) => e.Def?.Class == "GuildMerchant" ? 30 : -1;

        /// <summary>stars is the player's NumStars, the stand's rank requirement is in stars.</summary>
        public static Block Blocked(Entity e, Entity player) =>
            player.Int(StatType.NumStars) < e.Int(StatType.MerchandiseRankReq) ? Block.Stars : player.Int(StatType.GuildRank, -1) < GuildRankNeeded(e) ? Block.GuildRank : Block.None;

        public static string CurrencyName(int c) => c == Gold ? "Gold" : c == Fame ? "Fame" : c == GuildFame ? "Guild Fame" : "";
        public static string GuildRank(int r) { switch (r) { case 0: return "Initiate"; case 10: return "Member"; case 20: return "Officer"; case 30: return "Leader"; case 40: return "Founder"; default: return "Unknown"; } }

        /// <summary>The balloons a stand shows in turn (Merchant.update): 1 new, 2 minutes left, 3 items left, 4 discount.</summary>
        public static List<int> Messages(int minsLeft, int count, int discount)
        {
            var m = new List<int>();
            if (minsLeft == int.MaxValue) m.Add(1); else if (minsLeft >= 0 && minsLeft <= 5) m.Add(2);
            if (count >= 1 && count <= 2) m.Add(3);
            if (discount > 0) m.Add(4);
            return m;
        }
        /// <summary>Text and colours (back, outline, text) of one balloon.</summary>
        public static (string text, int back, int outline, int color) Balloon(int message, int minsLeft, int count, int discount)
        {
            switch (message)
            {
                case 1: return ("New!", 0xE6E6E6, 0xFFFFFF, 0x5A8025);
                case 2: return (minsLeft == 0 ? "Going soon!" : minsLeft == 1 ? "Going in 1 min!" : "Going in " + minsLeft + " mins!", 0x5B2626, 0xFC8642, 0xFC8642);
                case 3: return (count + " left!", 0x5B2626, 0xFC8642, 0xFC8642);
                case 4: return (discount + "% off!", 0x608033, 0xFFFF8F, 0xFFFF8F);
                default: return (null, 0, 0, 0);
            }
        }
    }

    /// <summary>GameServerConnection.buy and onBuyResult: one purchase at a time.</summary>
    public sealed class ShopModel
    {
        private readonly Action<OutPacket> send;
        /// <summary>outstandingBuy_: the button is grey until the server answered.</summary>
        public bool Waiting { get; private set; }
        public ShopModel(Action<OutPacket> send) { this.send = send; }
        public void Buy(int objectId) { if (Waiting) return; Waiting = true; send(new Buy { ObjectId = objectId }); }
        /// <summary>True: show a dialog "Purchase Error"; false: a chat line from sender ("" or "*Error*").</summary>
        public bool Answer(BuyResult p, out string sender) { Waiting = false; sender = p.Result == 0 ? "" : "*Error*"; return p.Result == 1; }
        public void Reset() => Waiting = false;
    }

    /// <summary>The four Galactic Zones of the spaceship (AIR starforce/MemStarforceComponent).</summary>
    public static class StarforceRules
    {
        public static readonly string[] Names = { "Sungravel", "Splinterspire", "Flamefeather", "Frostwood" };
        public static readonly int[] Fuel = { 500, 2000, 5000, 10000 };
        /// <summary>More than the cost: exactly enough does not do, as in the AIR client.</summary>
        public static bool CanFly(int zone, int fuel) => fuel > Fuel[zone];
        public static PlayerText Packet(int zone) => new PlayerText { Text = "/starforce " + zone };
    }

    /// <summary>Is every stat at its class maximum without boosts (NodeDisplayScreen.isPlayerMaxed)? Only then does the skill tree open up.</summary>
    public static class PlayerStats
    {
        public static bool Maxed(Entity p)
        {
            if (p?.Def?.Xml == null) return false;
            bool Full(byte stat, byte boost, string tag) => p.Int(stat) - p.Int(boost) >= As3.Attr(p.Def.Xml.Element(tag), "max");
            return Full(StatType.MaxHp, StatType.MaxHpBoost, "MaxHitPoints") && Full(StatType.MaxMp, StatType.MaxMpBoost, "MaxMagicPoints") && Full(StatType.Attack, StatType.AttackBoost, "Attack")
                && Full(StatType.Defense, StatType.DefenseBoost, "Defense") && Full(StatType.Speed, StatType.SpeedBoost, "Speed") && Full(StatType.Dexterity, StatType.DexterityBoost, "Dexterity")
                && Full(StatType.Vitality, StatType.VitalityBoost, "HpRegen") && Full(StatType.Wisdom, StatType.WisdomBoost, "MpRegen");
        }
    }
}
