using System;
using System.Globalization;
using System.Xml.Linq;

namespace RotfReborn.Hud
{
    /// <summary>The counts of /account/grabPotions ("&lt;StoredPotions max="50"&gt;1,0,5,...", max being this account's own) and what one click takes out. No Unity, for tests.</summary>
    public sealed class PotionStock
    {
        public const int Sell = 0, Consume = 1, Max = 2;
        public readonly int[] Count = new int[8]; 
        /// <summary>How many of each fit; 0 when the server did not say (the AIR client then assumes 50; we show no number).</summary>
        public int Most;

        /// <summary>PotionsView.setAssets. False when the reply is no such XML.</summary>
        public bool Read(string xml)
        {
            try
            {
                var x = XElement.Parse(xml); var parts = x.Value.Split(',');
                for (int i = 0; i < 8; i++) Count[i] = i < parts.Length && int.TryParse(parts[i].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0;
                Most = int.TryParse(x.Attribute("max")?.Value, out int m) && m > 0 ? m : 0; return true;
            }
            catch (System.Xml.XmlException) { return false; }
        }

        /// <summary>PotionsContainer.handlePotions: how many go. needed: how far the stat is from its class's highest. 0: nothing is sent.</summary>
        public int Take(int kind, int action, int needed)
        {
            int n = action == Sell ? (Count[kind] > 0 ? 1 : 0) : action == Consume ? (Count[kind] > 0 && needed > 0 ? 1 : 0) : Math.Min(Count[kind], Math.Max(0, needed));
            Count[kind] -= n; return n;
        }
    }
}
