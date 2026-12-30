using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace RotfReborn.Vendors
{
    public enum SkinState { Owned, Purchasable, Purchasing, Locked }
    public sealed class Skin { public int Id, UnlockLevel, Cost = 300, Index; public string Name, File; public SkinState State; public bool Is16 => File != null && File.Contains("16"); }

    /// <summary>The skins one class may wear, from SkinsCXML and /char/list (AIR classes/control Parse...Command and CharacterSkins).</summary>
    public static class SkinRules
    {
        /// <summary>objects in load order; charList may be null. "Classic" (id 0) comes first and is always owned.</summary>
        public static List<Skin> For(int classType, IEnumerable<ObjectDef> objects, XElement charList)
        {
            var all = objects.Where(d => d.Xml != null).ToList();
            var player = all.FirstOrDefault(d => d.Type == classType);
            var list = new List<Skin> { new Skin { Id = 0, Name = "Classic", State = SkinState.Owned, File = player?.Xml.Element("AnimatedTexture")?.Element("File")?.Value, Index = As3.Int(player?.Xml.Element("AnimatedTexture"), "Index") } };
            var owned = new HashSet<int>((charList?.Element("OwnedSkins")?.Value ?? "").Split(',').Select(As3.Int));
            int level = charList?.Element("MaxClassLevelList")?.Elements("MaxClassLevel").Where(e => As3.Attr(e, "classType") == classType).Select(e => As3.Attr(e, "maxLevel")).LastOrDefault() ?? 0;
            var costs = new Dictionary<int, int>();
            foreach (var c in charList?.Element("ItemCosts")?.Elements("ItemCost") ?? Enumerable.Empty<XElement>()) costs[As3.Attr(c, "type")] = As3.Int(c.Value);
            // getCharacterSkin finds the first class that has a skin, so a skin for all classes counts as owned for that one class only
            int first = all.Where(d => d.Class == "Player").Select(d => d.Type).FirstOrDefault();
            foreach (var d in all)
            {
                if (d.Class != "Skin") continue;
                bool multi = As3.Has(d.Xml, "MultiClass"), mine = As3.Int(d.Xml, "PlayerClassType") == classType;
                if (!mine && !multi || As3.Has(d.Xml, "Hidden")) continue;
                bool found = !multi || classType == first;
                var s = new Skin { Id = d.Type, Name = d.Id, UnlockLevel = As3.Int(d.Xml, "UnlockLevel"), File = d.Xml.Element("AnimatedTexture")?.Element("File")?.Value, Index = As3.Int(d.Xml.Element("AnimatedTexture"), "Index") };
                if (As3.Int(d.Xml, "Cost") != 0) s.Cost = As3.Int(d.Xml, "Cost");
                if (found && costs.TryGetValue(s.Id, out int cost)) s.Cost = cost;
                s.State = found && owned.Contains(s.Id) ? SkinState.Owned : level >= s.UnlockLevel ? SkinState.Purchasable : SkinState.Locked;
                list.Add(s);
            }
            return list;
        }

        /// <summary>The wardrobe's pets: owned ones whose XML has PetWardrobe.</summary>
        public static List<ObjectDef> Pets(Func<int, ObjectDef> find, XElement charList) =>
            (charList?.Element("OwnedPets")?.Value ?? "").Split(',').Select(As3.Int).Select(find).Where(d => d?.Xml != null && As3.Has(d.Xml, "PetWardrobe")).ToList();
    }
}
