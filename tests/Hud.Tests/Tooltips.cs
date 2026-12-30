using System;
using System.Linq;
using System.Text.RegularExpressions;
using RotfReborn;
using RotfReborn.Hud;

static partial class Tests
{
    static string Strip(string html) => Regex.Replace(html, "<[^>]*>", "");
    static EquipmentText Tip(string item, string reader = null, int wisdom = 0, string data = null, bool owns = false, params string[] worn)
    {
        var rules = new InventoryRules(t => library.Objects.TryGetValue(t, out var d) ? d : null, null, null, null); var r = new EquipmentText.Reader { Owns = owns, AbilityKey = "Space", Wisdom = wisdom };
        if (reader != null) { r.Def = Obj(reader); r.Worn = new ObjectDef[4]; r.Stat = _ => 10; for (int i = 0; i < worn.Length; i++) r.Worn[i] = worn[i] == null ? null : Obj(worn[i]); }
        return new EquipmentText(Obj(item), ItemDataText.Read(data), r, null, null, rules);
    }

    static void Tooltips()
    {
        // the two tooltips of the video, seconds 162 and 166, word for word
        var t = Tip("Health Potion", "Rogue"); Is("title", "Health Potion", t.Title); Is("text", "A potion that instantly restores health points.", t.Description); Is("effect", "Heals 100 HP", Strip(t.Attributes));
        Is("lines", "Consumed with use\nDouble-Click to take & Shift-Click to use\nSpeciality: Normal", Strip(t.Restrictions));
        t = Tip("Ring of Health", "Rogue"); Is("ring", "On Equip:\n+40 Maximum HP", Strip(t.Attributes)); Is("better than none", true, t.Attributes.Contains("<font color=\"#00ff00\">+40</font>")); Is("ring lines", "Must be equipped to use\nDouble-Click to take\nSpeciality: Normal", Strip(t.Restrictions));
        ItemTier.Tag(Obj("Ring of Health"), out string tag, out uint color); Is("tag", "T1", tag); Is("white", 0xFFFFFFu, color);

        // beside a worn one
        Is("same ring", true, Tip("Ring of Health", "Rogue", 0, null, false, null, null, null, "Ring of Health").Attributes.Contains("<font color=\"#FFFF8F\">+40</font>"));
        t = Tip("Short Sword", "Wizard"); Is("not for wizards", false, t.Usable); Is("says so", true, Strip(t.Restrictions).Contains("Not usable by Wizard")); Is("no green", false, t.Attributes.Contains("#00ff00"));
        t = Tip("Short Sword", "Warrior"); Is("shots first", true, Strip(t.Attributes).StartsWith("Shots: 1\nDamage: ")); Is("range line", true, Regex.IsMatch(Strip(t.Attributes), "\nRange: [\\d.]+"));
        Is("yours", true, Strip(Tip("Short Sword", "Warrior", 0, null, true).Restrictions).Contains("Double-Click to equip"));

        // Exalted's wording: worn, damage per second, differences; the words above stay the Classic ones
        EquipmentText Rich(string item, bool worn, bool owns, params string[] on)
        {
            var rules = new InventoryRules(k => library.Objects.TryGetValue(k, out var d) ? d : null, null, null, null); var r = new EquipmentText.Reader { Rich = true, Equipped = worn, Owns = owns, AbilityKey = "Space", Def = Obj("Warrior"), Worn = new ObjectDef[4], Stat = _ => 10 };
            for (int i = 0; i < on.Length; i++) r.Worn[i] = on[i] == null ? null : Obj(on[i]); return new EquipmentText(Obj(item), ItemDataText.Read(null), r, Obj("Warrior"), null, rules);
        }
        t = Rich("Short Sword", true, true, "Short Sword"); string all = Strip(t.Attributes + "\n" + t.Restrictions); Is("worn says so", true, all.Contains("Equipped")); Is("nothing to click", false, all.Contains("lick") || all.Contains("Must be")); Is("no difference to itself", false, all.Contains("("));
        var facts = ItemFacts.Of(Obj("Short Sword")); double second = (facts.Projectile.Min + facts.Projectile.Max) / 2.0 * facts.Shots * (0.5 + 10 / 75.0 * 1.5) * (0.0015 + 10 / 75.0 * 0.0065) * 1000 * facts.RateOfFire; Is("damage per second", true, all.Contains("Damage per second: " + Math.Round(second)));
        t = Rich("Short Sword", false, true, "Sword of Acclaim"); Is("a worse one in red", true, Regex.IsMatch(t.Attributes, "Damage per second: <font color=\"#ff0000\">\\d+</font><font color=\"#ff0000\"> \\(-\\d+\\)</font>")); Is("may be put on", true, Strip(t.Restrictions).Contains("Double-click to equip"));
        t = Rich("Sword of Acclaim", false, true, "Short Sword"); Is("a better one in green", true, Regex.IsMatch(t.Attributes, "Damage per second: <font color=\"#00ff00\">\\d+</font><font color=\"#00ff00\"> \\(\\+\\d+\\)</font>"));
        t = Rich("Ring of Attack", false, true, null, null, null, "Ring of Health"); Is("what is lost", true, Strip(t.Attributes).Contains("0 Maximum HP (-40)")); Is("on somebody else", false, Strip(Rich("Short Sword", false, false).Restrictions).Contains("lick"));
        Is("Classic has none of it", false, Strip(Tip("Short Sword", "Warrior", 0, null, true, "Sword of Acclaim").Attributes).Contains("per second"));

        // wisdom
        Is("too little", 100.0, EquipmentText.WisMod(100, 29, 0)); Is("50 wisdom", 133.0, EquipmentText.WisMod(100, 50, 0)); Is("no more than 195", EquipmentText.WisMod(100, 195, 0), EquipmentText.WisMod(100, 300, 0)); Is("a range", 5.0, EquipmentText.WisMod(4, 50)); // 5.3 is rounded, as there

        // stacks and names in the item's data
        t = Tip("Epic Coin", null, 0, "{\"ObjectId\":\"Epic Coin\",\"Stack\":2,\"MaxStack\":5,\"Soulbound\":false,\"Private\":false,\"Serial\":931207}"); Is("stack", true, t.Title.StartsWith("Epic Coin")); Is("read", 2, ItemDataText.Read("{\"Stack\":2}").Stack);

        // every item of the game makes a tooltip, for a stranger and beside a class's own things
        int n = 0, bad = 0;
        foreach (var d in library.Objects.Values.Where(o => o.IsItem))
        {
            n++;
            try { foreach (string who in new[] { null, "Wizard", "Knight" }) { var x = Tip(d.Id, who, 75, null, false, who == null ? new string[0] : new[] { d.Id, d.Id, d.Id, d.Id }); if (string.IsNullOrEmpty(x.Restrictions) || x.Attributes.Contains("NaN")) throw new Exception("text"); } }
            catch (Exception e) { if (bad++ < 5) Console.WriteLine(d.Id + ": " + e.Message); }
        }
        Is("items without a tooltip", 0, bad); Console.WriteLine(n + " items");
    }
}
