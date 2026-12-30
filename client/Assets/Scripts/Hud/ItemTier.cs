using System.Xml.Linq;

namespace RotfReborn
{
    /// <summary>TierUtil and ItemRarity: the T5, UT, ST, GL text on an item and the rarity behind its colour.</summary>
    public static class ItemTier
    {
        /// <summary>Parameters.ITEM_TEXT, by ItemGlow.</summary>
        public static readonly uint[] GlowColors = { 0, 16764451, 2010111, 16718205, 16750848, 12047103, 14745606 };

        /// <summary>False when the item shows no tag (consumables, treasure, pet food, pets, NoTierTag).</summary>
        public static bool Tag(ObjectDef def, out string text, out uint color)
        {
            text = null; color = 0xFFFFFF; var x = def?.Xml; if (x == null) return false;
            if (Has(x, "Consumable") || Has(x, "NoTierTag") || Has(x, "Treasure") || Has(x, "PetFood")) return false;
            foreach (var a in x.Elements("Activate")) if (a.Value == "PermaPet") return false;
            if (Has(x, "Tier")) { text = "T" + x.Element("Tier").Value; return true; }
            if (x.Attribute("setType") != null) { text = "ST"; color = 16750848; return true; }
            text = "UT";
            if (Has(x, "ItemGlow")) { int.TryParse(x.Element("ItemGlow").Value, out int g); color = g >= 0 && g < GlowColors.Length ? GlowColors[g] : 0; return true; }
            switch (Rarity(x))
            {
                case "Primal": color = 14745606; break;
                case "Legendary": color = 16718205; break;
                case "Galactic": color = 13996796; text = "GL"; break;
                case "Heroic": color = 2010111; break;
                case "Unique": color = 16750848; break;
                default: color = 9055202; break;
            }
            return true;
        }

        /// <summary>ItemRarity.fromXML.</summary>
        public static string Rarity(XElement x)
        {
            switch (x.Element("Rarity")?.Value)
            {
                case "Galactic": return "Galactic";
                case "Legendary": return "Legendary";
                case "Primal": return "Primal";
                case "LowUT": return "Unique";
                case "HighUT": return "Heroic";
                case "Uncommon": case "Common": return "Uncommon";
            }
            foreach (var r in new[] { "Primal", "Legendary", "Heroic", "Galactic" }) if (Has(x, r)) return r;
            if (x.Attribute("setType") != null) return "Artifact";
            if (Has(x, "Unique")) return "Unique";
            foreach (var a in x.Elements("Activate")) if (a.Attribute("crate") != null) return "Uncommon";
            foreach (var a in x.Elements("Activate")) if (a.Attribute("runeid") != null) return "Artifact";
            return "Normal";
        }

        /// <summary>ItemRarity.GetColor.</summary>
        public static uint RarityColor(string rarity)
        {
            switch (rarity)
            {
                case "Artifact": case "Unique": return 16750848;
                case "Primal": return 14745606;
                case "Legendary": return 16718205;
                case "Heroic": return 2010111;
                case "Galactic": return 13996796;
                case "Uncommon": case "Common": return 10536941;
                default: return 13095648;
            }
        }

        private static bool Has(XElement x, string name) => x.Element(name) != null;
    }
}
