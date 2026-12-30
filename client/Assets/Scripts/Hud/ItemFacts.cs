using System;
using System.Collections.Generic;
using System.Xml.Linq;
using RotfReborn.Data;

namespace RotfReborn.Hud
{
    /// <summary>desc/ItemAttributes and its parts: what an item's XML says, with the AIR client's defaults. An element that is there counts as true whatever it holds.</summary>
    public sealed class ItemFacts
    {
        public sealed class Shot { public double Speed, Lifetime; public int Min, Max; public bool MultiHit, PassesCover, Parametric, Boomerang, ArmorPiercing; public List<(string name, int ms)> Effects; }
        public sealed class Use
        {
            public string Effect, Condition, Target, Center; public int Total, Amount, MaxTargets, Stat, Impact, Node, Doses, Heal, Shots; public double Radius, EffectSeconds, Seconds, Range; public bool WisMod;
        }

        public readonly string Name, Description, Rarity; public readonly int SlotType, Tier, FameBonus, Shots, MpCost, HpCost, MpEndCost, Doses, MaxDoses, MaxQuantity, TimedCooldown, TimedAmount, Passive; public readonly double RateOfFire, Cooldown;
        public readonly bool Soulbound, Usable, Resurrects, MultiPhase, Holdable, Timed; public readonly Shot Projectile; public readonly List<(int stat, int amount)> Boosts; public readonly List<Use> Uses = new List<Use>();

        private static readonly Dictionary<ObjectDef, ItemFacts> all = new Dictionary<ObjectDef, ItemFacts>();
        public static ItemFacts Of(ObjectDef d) { if (d?.Xml == null) return null; if (!all.TryGetValue(d, out var f)) all[d] = f = new ItemFacts(d); return f; }

        private static string First(XElement x, string child, string attribute) => x.Element(child)?.Value ?? x.Attribute(attribute)?.Value;
        private static double Num(string s, double none) => s == null ? none : Zero(Xml.ToNumber(s));
        private static double Zero(double d) => double.IsNaN(d) ? 0 : d;
        private static int Int(string s, int none) => s == null ? none : Xml.ToInt(s);

        private ItemFacts(ObjectDef d)
        {
            var x = d.Xml; int I(string n, int none) => Int(x.Element(n)?.Value, none); double N(string n, double none) => Num(x.Element(n)?.Value, none);
            Name = x.Element("DisplayId")?.Value ?? d.Id; Description = x.Element("Description")?.Value;
            SlotType = I("SlotType", 0); RateOfFire = N("RateOfFire", 1); Tier = I("Tier", -1); FameBonus = I("FameBonus", 0); Shots = I("NumProjectiles", 1);
            Resurrects = x.Has("Resurrects"); Usable = x.Has("Usable"); MultiPhase = x.Has("MultiPhase"); Holdable = x.Has("Holdable");
            MpCost = I("MpCost", -1); HpCost = I("HpCost", -1); MpEndCost = I("MpEndCost", 0); Cooldown = N("Cooldown", .5); Doses = I("Doses", 0); MaxDoses = I("MaxDoses", 0); MaxQuantity = I("QuantityLimit", -1);
            var p = x.Element("Projectile"); if (Shots == -1 && p != null) Shots = 1;
            if (p != null)
            {
                Projectile = new Shot { Speed = Num(p.Element("Speed")?.Value, 0), Lifetime = Num(p.Element("LifetimeMS")?.Value, 0), MultiHit = p.Has("MultiHit"), PassesCover = p.Has("PassesCover"), Parametric = p.Has("Parametric"), Boomerang = p.Has("Boomerang"), ArmorPiercing = p.Has("ArmorPiercing") };
                if (p.Has("Damage")) Projectile.Min = Projectile.Max = Int(p.Element("Damage").Value, 0); else { Projectile.Min = Int(p.Element("MinDamage")?.Value, 0); Projectile.Max = Int(p.Element("MaxDamage")?.Value, 0); }
                foreach (var c in p.Elements("ConditionEffect"))
                {
                    double t = Num(First(c, "DurationMS", "duration"), 0); if (t < 100) t *= 1000; // seconds in the XML
                    (Projectile.Effects ??= new List<(string, int)>()).Add((c.Value, Xml.ToInt(t)));
                }
            }
            foreach (var b in x.Elements("ActivateOnEquip")) (Boosts ??= new List<(int, int)>()).Add((Int(First(b, "Key", "stat"), -1), Int(First(b, "Value", "amount"), 0)));
            foreach (var a in x.Elements("Activate"))
                Uses.Add(new Use
                {
                    Effect = a.Element("EffectName")?.Value ?? Xml.Text(a), Condition = Blank(First(a, "ConditionEffectName", "effect")) ?? a.Attribute("condEffect")?.Value, Target = First(a, "Target", "target"), Center = First(a, "Center", "center"),
                    Total = Int(First(a, "TotalDamage", "totalDamage"), 0), Radius = Num(First(a, "Radius", "radius"), 0), EffectSeconds = Num(First(a, "EffectDuration", "condDuration"), 0), Seconds = Num(First(a, "DurationSec", "duration"), 0),
                    Amount = Int(First(a, "Amount", "amount"), 0), Range = Num(First(a, "Range", "range"), 0), Shots = Int(First(a, "NumShots", "numShots"), 20), MaxTargets = Int(First(a, "MaxTargets", "maxTargets"), 0), Stat = Int(First(a, "Stats", "stat"), -1),
                    WisMod = First(a, "UseWisMod", "useWisMod") != null, Impact = Int(First(a, "ImpactDamage", "impactDamage"), 0), Node = Int(First(a, "NodeReq", "nodeReq"), -1), Doses = Int(First(a, "DosesReq", "dosesReq"), 0), Heal = Int(First(a, "HealAmount", "heal"), 0),
                });
            var timed = x.Element("Timed"); Timed = timed != null; TimedAmount = timed == null ? 1 : timed.IntAttr("amount"); TimedCooldown = timed == null ? 0 : timed.IntAttr("cooldown");
            Rarity = ItemTier.Rarity(x); Passive = I("LegBonus", -1);
            if (Passive < 0 && Rarity == "Primal" && x.Has("PrimalBonus")) { Passive = I("PrimalBonus", -1); if (Passive > 0) Passive += 5; }
            Soulbound = x.Has("Soulbound") && !(Rarity == "Artifact" || Rarity == "Unique" || Tier > 0);
        }
        private static string Blank(string s) => string.IsNullOrEmpty(s) ? null : s;
    }

    /// <summary>The texts of EquipmentToolTip as its HTML. No Unity, so tests can read them.</summary>
    public sealed class EquipmentText
    {
        private const string Better = "#00ff00", Worse = "#ff0000", Same = "#FFFF8F", Special = "#8A2BE2", WisModColor = "#4063E3";
        /// <summary>What the tooltip needs to know about its reader. Def null: nobody (a menu).</summary>
        public struct Reader { /** <summary>The item's name as it is shown, or null for the XML's.</summary> */ public string Name; public ObjectDef Def; public int Wisdom; public ObjectDef[] Worn; public Func<int, int> Stat; public bool Full, Owns; public string AbilityKey; /** <summary>Exalted's own wording: worn items say so, damage per second, by how much it differs from what is worn. Equipped: this very item is the worn one.</summary> */ public bool Rich, Equipped; }

        public string Title, Description, Attributes, Restrictions; public bool Usable = true, HasLine;
        private readonly ItemFacts item, worn; private readonly bool wearable; private readonly Reader reader; private readonly ObjectDef def; private readonly System.Text.StringBuilder text = new System.Text.StringBuilder();

        /// <summary>from: the ObjectDef of the owner (a container), or null. names: display names of the classes that can use it, null when that says nothing.</summary>
        public EquipmentText(ObjectDef def, ItemDataText data, Reader reader, ObjectDef from, IReadOnlyList<string> names, InventoryRules rules)
        {
            this.def = def; this.reader = reader; item = ItemFacts.Of(def); var x = def.Xml;
            if (reader.Def != null)
            {
                Usable = rules.Usable(def.Type, reader.Def); wearable = rules.WornSlot(def.Type, reader.Def) != -1;
                for (int i = 0; i < 4 && reader.Worn != null; i++) { var w = ItemFacts.Of(reader.Worn[i]); if (w != null && w.SlotType == item.SlotType) { worn = w; break; } }
            }
            Title = data.ObjectId ?? reader.Name ?? item.Name; if (data.Stack > 0 && item.MaxQuantity > 0) Title += " x" + data.Stack;
            Description = item.Description ?? "";
            Shots(); Activates(); Boosts(); Globals();
            string extra = Extra(data); HasLine = text.Length > 0 || extra != null; Attributes = ((extra ?? "") + text).TrimEnd('\n', '\r');
            Restrictions = Lines(x, data, from, names);
        }

        // ---- helpers
        private static string N(double d) => d.ToString("R", System.Globalization.CultureInfo.InvariantCulture).Replace("E-0", "e-").Replace("E+", "e+");
        private static string W(string s, string color) => "<font color=\"" + color + "\">" + s + "</font>";
        private static string W(double d, string color) => W(N(d), color);
        private static string Diff(double d) => d < 0 ? Worse : d > 0 ? Better : Same;
        private static double Round(double d, int digits) { double p = Math.Pow(10, digits); return Math.Floor(d * p + .5) / p; }
        private string Plain => wearable ? Better : Same;
        private void Add(string s) => text.Append(s).Append('\n');

        /// <summary>Stats.fromId.</summary>
        public static string StatName(int id)
        {
            switch (id) { case 0: return "Maximum HP"; case 3: return "Maximum MP"; case 20: return "Attack"; case 21: return "Defense"; case 22: return "Speed"; case 28: return "Dexterity"; case 26: return "Vitality"; case 27: return "Wisdom"; default: return "Invalid Stat!"; }
        }

        /// <summary>ApplyWisMod: more from 30 wisdom on, no more than at 195.</summary>
        public static double WisMod(double value, int wisdom, int digits = 1)
        {
            int wis = Math.Min(wisdom, 195); if (wis < 30) return value;
            int sign = value < 0 ? -1 : 1; double p = Math.Pow(10, digits), v = Math.Floor((value * wis / 150 + value * sign) * p) / p;
            return v - (int)v * sign >= 1 / p * sign ? Math.Floor(Round(v, 1) + .5) : (int)v;
        }
        private double Wis(double v, int digits = 1) => reader.Def == null ? v : WisMod(v, reader.Wisdom, digits);
        private static string Mod(double plain, double more, string color) => more - plain <= 0 ? W(plain, color) : W(more, color) + W(" (+" + N(more - plain) + ")", WisModColor);

        private string Extra(ItemDataText data)
        {
            var info = def.Xml.Element("ExtraTooltipData"); if (info == null) return null;
            var s = new System.Text.StringBuilder(); string value = wearable && WornHere() == null ? Better : Same;
            void Line(string name, string v)
            {
                if (s.Length > 0) s.Append('\n');
                if (name != "") s.Append(W(name, "#B3B3B3")).Append(name.EndsWith(":") ? " " : ": ");
                s.Append(W(v, value));
            }
            foreach (var e in info.Elements("EffectInfo")) Line(e.Attr("name") ?? "", e.Attr("description") ?? "");
            if (item.MaxQuantity > 0 && data.Stack > 0) Line("Quantity:", data.Stack.ToString());
            return s.Append('\n').ToString();
        }
        private ObjectDef WornHere()
        {
            if (reader.Worn == null || reader.Def?.SlotTypes == null) return null;
            for (int i = 0; i < 4 && i < reader.Def.SlotTypes.Length; i++) if (reader.Def.SlotTypes[i] == item.SlotType) return reader.Worn[i];
            return null;
        }

        // ---- the weapon's shots

        /// <summary>The difference to the worn item in brackets, green or red; nothing for the worn item itself or without one.</summary>
        private string By(double d, bool compared) => !reader.Rich || reader.Equipped || !compared || Math.Abs(d) < .005 ? "" : W(" (" + (d > 0 ? "+" : "") + N(Math.Round(d, 2)) + ")", d > 0 ? Better : Worse);
        /// <summary>What a weapon deals in a second if every shot hits, before the target's defense: with the reader's attack and dexterity, else with none of either (CombatMath.AttackMultiplier and AttackFrequency without conditions).</summary>
        private double PerSecond(ItemFacts f)
        {
            if (f?.Projectile == null) return 0; int attack = reader.Stat?.Invoke(20) ?? 0, dexterity = reader.Stat?.Invoke(28) ?? 0; double rate = f.RateOfFire <= 0 ? 1 : f.RateOfFire; return (f.Projectile.Min + f.Projectile.Max) / 2.0 * Math.Max(1, f.Shots) * (0.5 + attack / 75.0 * 1.5) * (0.0015 + dexterity / 75.0 * 0.0065) * 1000 * rate;
        }

        private static double RangeOf(ItemFacts.Shot p) => Round(p.Speed * p.Lifetime / 10000, 2);
        private void Shots()
        {
            var p = item.Projectile; if (p == null) return;
            var o = worn?.Projectile;
            Add("Shots: " + W(item.Shots, worn != null ? Diff(item.Shots - worn.Shots) : Plain));
            if (p.Effects != null)
            {
                Add("Shot Effect(s):");
                foreach (var e in p.Effects)
                {
                    double secs = Round(e.ms / 1000.0, 2); string c = Plain;
                    if (o != null) { int at = o.Effects == null ? -1 : o.Effects.FindIndex(z => z.name == e.name); c = at == -1 ? Better : Diff(secs - Round(o.Effects[at].ms / 1000.0, 2)); }
                    Add("    Inflicts " + W(e.name, c) + " for " + W(secs, c) + " secs");
                }
            }
            string color = o != null ? Diff((p.Min + p.Max) / 2.0 - (o.Min + o.Max) / 2.0) : Plain;
            Add("Damage: " + W(p.Min == p.Max ? p.Min.ToString() : p.Min + " - " + p.Max, color) + By((p.Min + p.Max) / 2.0 - (o == null ? 0 : (o.Min + o.Max) / 2.0), o != null));
            if (reader.Rich && Array.IndexOf(weapons, item.SlotType) >= 0) { double mine = PerSecond(item); Add("Damage per second: " + W(Math.Round(mine).ToString("0"), o != null ? Diff(Math.Round(mine) - Math.Round(PerSecond(worn))) : Plain) + By(Math.Round(mine) - (o != null ? Math.Round(PerSecond(worn)) : 0), o != null)); }
            double range = RangeOf(p); Add("Range: " + W(range, o != null ? Diff(range - RangeOf(o)) : Plain) + By(o == null ? 0 : Math.Round(range - RangeOf(o), 2), o != null));
            if (Array.IndexOf(weapons, item.SlotType) >= 0 && item.RateOfFire != -1 && item.RateOfFire != 1)
                Add("Rate of Fire: " + W(Math.Floor(item.RateOfFire * 100 + .5).ToString("0") + "%", worn != null ? Diff(item.RateOfFire * 100 - worn.RateOfFire * 100) : Plain));
            if (p.ArmorPiercing) Add(W("Shots ignore defense of target", Special));
            if (p.Boomerang) Add(W("Shots boomerang", Same));
            if (p.MultiHit) Add(W("Shots hit multiple targets", Same));
            if (p.PassesCover) Add(W("Shots pass through obstacles", Same));
            if (p.Parametric) Add(W("Shots are parametric", Same));
        }
        private static readonly int[] weapons = { 1, 2, 3, 8, 17, 24 };

        // ---- what it does when used

        private void Activates()
        {
            var uses = item.Uses.FindAll(u => !string.IsNullOrEmpty(u.Effect)); if (uses.Count == 0) return;
            var all = new System.Text.StringBuilder();
            for (int n = 0; n < uses.Count; n++)
            {
                var u = uses[n];
                if (u.Doses > 0) all.Append(W("(Requires at least " + u.Doses + " doses)", "#E0761E"));
                if (u.Node != -1) all.Append(W("(Requires blessing)", "#E0761E"));
                if (u.Doses > 0 || u.Node != -1) all.Append('\n');
                all.Append(One(u)); if (n < uses.Count - 1) all.Append('\n');
            }
            all.Append('\n'); if (all.Length > 1) text.Append(all); // the AIR client skips its empty <span>
        }

        private string One(ItemFacts.Use u)
        {
            // plain values, with wisdom, and each one's colour beside the worn item's same effect
            double amount = u.Amount, range = u.Range, secs = u.Seconds, total = u.Total, radius = u.Radius, effect = u.EffectSeconds, targets = u.MaxTargets, heal = u.Heal; string stat = StatName(u.Stat), cond = u.Condition;
            double amountW = Wis(amount, 0), rangeW = Wis(range), secsW = Wis(secs), totalW = Wis(total, 0), radiusW = Wis(radius), effectW = Wis(effect), targetsW = Wis(targets), healW = Wis(heal);
            string cStat = Same, cAmount = Same, cRange = Same, cSecs = Same, cCond = Same, cTotal = Same, cRadius = Same, cImpact = Same, cEffect = Same, cTargets = Same, cHeal = Same;
            ItemFacts.Use o = null;
            if (worn != null) { int k = item.Uses.FindAll(z => z.Effect == u.Effect).IndexOf(u); var same = worn.Uses.FindAll(z => z.Effect == u.Effect); if (k >= 0 && k < same.Count) o = same[k]; }
            if (wearable && o == null) cStat = cAmount = cRange = cSecs = cCond = cTotal = cRadius = cImpact = cEffect = cTargets = cHeal = Better;
            else if (wearable)
            {
                if (!worn.Uses.Exists(z => z.Effect == u.Effect && StatName(z.Stat) == stat)) cStat = Better;
                if (!worn.Uses.Exists(z => z.Effect == u.Effect && z.Condition == cond)) cCond = Better;
                string C(double plain, double wis, double theirs, int digits = 1) => Diff((u.WisMod ? wis : plain) - (o.WisMod ? Wis(theirs, digits) : theirs));
                cAmount = C(amount, amountW, o.Amount, 0); cRange = C(range, rangeW, o.Range); cSecs = C(secs, secsW, o.Seconds); cTotal = C(total, totalW, o.Total, 0); cRadius = C(radius, radiusW, o.Radius);
                cImpact = Diff(u.Impact - o.Impact); cEffect = C(effect, effectW, o.EffectSeconds); cTargets = C(targets, targetsW, o.MaxTargets); cHeal = C(heal, healW, o.Heal);
            }
            bool mAmount = u.WisMod && amountW != amount, mRange = u.WisMod && rangeW != range, mSecs = u.WisMod && secsW != secs, mTotal = u.WisMod && totalW != total, mRadius = u.WisMod && radiusW != radius, mEffect = u.WisMod && effectW != effect;
            string A(bool with) => with ? Mod(amount, amountW, cAmount) : W(amount, cAmount);
            string R(bool with) => with ? Mod(range, rangeW, cRange) : W(range, cRange);
            string S(bool with) => with ? Mod(secs, secsW, cSecs) : W(secs, cSecs);
            string T(bool with) => with ? Mod(total, totalW, cTotal) : W(total, cTotal);
            string sign = amount > 0 ? "+" : "";
            switch (u.Effect)
            {
                case "GenericActivate":
                    return (u.Target == "player" ? "On allies: " : "On enemies: ") + W(cond, cCond) + " within " + R(u.WisMod) + " sqrs" + (u.Center == "mouse" ? " at cursor" : "") + " for " + S(u.WisMod) + " secs";
                case "IncrementStat": return "Permanently increases " + W(stat, Same) + " by " + W(amount, Same);
                case "Heal": return "Heals " + A(mAmount) + " HP";
                case "Magic": return "Restores " + A(mAmount) + " MP";
                case "HealNova": return "Party Heal: " + A(mAmount || mRange) + " HP in " + R(mAmount || mRange) + " sqrs";
                case "DamageNova": return "damage " + A(mAmount || mRange) + " withing " + R(mAmount || mRange) + " sqrs";
                case "StatBoostSelf": return "Effect on Self: " + sign + A(mAmount || mSecs) + " " + W(stat, cStat) + " for " + S(mSecs) + " secs";
                case "StatBoostAura": return "Effect on Allies: " + sign + A(mAmount || mSecs || mRange) + " " + W(stat, cStat) + " in " + R(mRange) + " sqrs for " + S(mSecs) + " secs";
                case "BulletNova": return item.Timed ? "Timed Spell: " + u.Shots + " shots for " + item.TimedAmount + " times every " + item.TimedCooldown + " ms" : "Spell: " + u.Shots + " shots";
                case "ConditionEffectSelf": return "Effect on Self: " + W(cond, cCond) + " for " + S(mSecs) + " secs";
                case "ConditionEffectAura": return "Effect on Allies: " + W(cond, cCond) + " in " + R(mRange) + " sqrs for " + S(mSecs) + " secs";
                case "Teleport": return "Teleport to cursor";
                case "PoisonGrenade": return "Poison: Deals " + T(mTotal) + " damage (" + W(u.Impact, cImpact) + " on impact) in " + W(radius, cRadius) + " sqrs for " + W(secs, cSecs) + " secs";
                case "VampireBlast":
                    {
                        string s = ""; bool some = total > 0 || heal > 0;
                        if (some) s = "Skull: Heals " + W(heal, cHeal) + " HP dealing " + T(mTotal || mRadius) + " damage in " + (mRadius ? Mod(radius, radiusW, cRadius) : W(radius, cRadius)) + " sqrs";
                        if (!string.IsNullOrEmpty(cond)) s += (some ? "\n    " : "") + "Inflicts " + W(cond, cCond) + " for " + W(effect, cEffect) + " secs";
                        return s;
                    }
                case "Trap":
                    return "Trap: Deals " + T(mTotal || mRadius || mEffect) + " damage in " + (mRadius ? Mod(radius, radiusW, cRadius) : W(radius, cRadius)) + " sqrs\n    Applies " + W(string.IsNullOrEmpty(cond) ? "Slowed" : cond, cCond) + " for "
                        + (mEffect ? Mod(effect, effectW, cEffect) : W(effect, cEffect)) + " secs";
                case "StasisBlast": return "Stasies enemies within 3 sqrs for " + S(mSecs) + " secs";
                case "Decoy": return "Decoy: Lasts for " + W(secs, cSecs) + " secs";
                case "Lightning":
                    return "Lightning: Targets " + (u.WisMod && targetsW != targets ? Mod(targets, targetsW, cTargets) : W(targets, cTargets)) + " enemies dealing " + T(mTotal) + " damage"
                        + (string.IsNullOrEmpty(cond) ? "" : "\n    Applies " + W(cond, cCond) + " for " + W(effect, cEffect) + " secs");
                case "MagicNova": return "Fill Party Magic: " + A(mAmount || mRange) + " MP in " + R(mAmount || mRange) + " sqrs";
                case "ClearConditionEffectAura": return "Removes all condition effects from allies in " + W(range, cRange) + " sqrs";
                case "RemoveNegativeConditions": return "Removes all negative condition effects from allies in " + W(range, cRange) + " sqrs";
                case "ClearConditionEffectSelf": return "Removes all condition effects";
                case "RemoveNegativeConditionsSelf": return "Removes all negative condition effects";
                default: return "";
            }
        }

        // ---- worn boosts, costs

        private void Boosts()
        {
            var mine = item.Boosts ?? (reader.Rich && !reader.Equipped && wearable && worn?.Boosts != null ? new List<(int stat, int amount)>() : null); if (mine == null || item.Holdable && mine.Count <= 1) return;
            Add("On Equip:");
            foreach (var (stat, amount) in mine)
            {
                if (stat == 143) continue;
                string c = Plain; int at = worn?.Boosts == null ? -1 : worn.Boosts.FindIndex(b => b.stat == stat);
                if (at >= 0) c = Diff(amount - worn.Boosts[at].amount); else if (amount < 0) c = Worse;
                Add(W((amount > 0 ? "+" : "") + amount, c) + " " + W(StatName(stat), c) + By(amount - (at >= 0 ? worn.Boosts[at].amount : 0), worn != null));
            }
            // what the worn one gives and this one does not
            if (reader.Rich && !reader.Equipped && worn?.Boosts != null) foreach (var (stat, amount) in worn.Boosts) if (stat != 143 && amount != 0 && !mine.Exists(b => b.stat == stat)) Add(W("0 " + StatName(stat), Diff(-amount)) + By(-amount, true));
        }

        private void Globals()
        {
            if (item.Doses > 0)
            {
                Add("Max Doses: " + W(item.MaxDoses, Same));
                Add("Doses: " + W(item.Doses, worn != null && worn.Doses > 0 && worn.Name == item.Name ? Diff(item.Doses - worn.Doses) : Plain));
            }
            void Cost(string label, int mine, int theirs) { if (item.Usable) Add(label + W(mine, theirs > 0 ? Diff(theirs - mine) : Plain)); }
            if (!item.MultiPhase && item.MpCost != -1) Cost("MP Cost: ", item.MpCost, worn?.MpCost ?? 0);
            if (item.HpCost != -1) Cost("HP Cost: ", item.HpCost, worn?.HpCost ?? 0);
            if (item.MultiPhase) Cost("MP Cost: ", item.MpEndCost, worn?.MpEndCost ?? 0);
            if (item.Usable) Add("Cooldown: " + W(N(item.Cooldown) + " secs", worn != null && worn.Usable ? Diff(worn.Cooldown - item.Cooldown) : Plain));
            if (item.Resurrects) Add("This item resurrects you from death");
            if (item.FameBonus > 0) Add("Fame Bonus: " + W(item.FameBonus + "%", worn != null && worn.FameBonus > 0 ? Diff(item.FameBonus - worn.FameBonus) : Plain));
            var equip = def.Xml.Element("EquipEffect"); if (equip != null) { string e = equip.Attr("effect") ?? ""; int i = e.IndexOf("Immune", StringComparison.Ordinal); if (i >= 0) e = e.Insert(i, " "); Add("Effect(s) On Equip: " + W(e, Better)); }
        }

        // ---- the last block

        private string Lines(XElement x, ItemDataText data, ObjectDef from, IReadOnlyList<string> names)
        {
            var s = new System.Text.StringBuilder(); const uint grey = 0xB3B3B3, white = 0xFFFFFF, orange = 0xFC8642, odd = 13139029;
            void Line(string t, uint color, bool bold, int size = 15)
            {
                if (s.Length > 0) s.Append('\n');
                string f = "<font color=\"#" + color.ToString("x") + "\" size=\"" + size + "\">" + t + "</font>"; s.Append(bold ? "<b>" + f + "</b>" : f);
            }
            void Equip() { if (reader.Rich && !reader.Owns && (from == null || from.IsPlayer)) return; /* a shop's, or on somebody else */ if (reader.Rich && reader.Equipped) { Line("Equipped", 0x86DC7C, true); return; } if (reader.Rich) { Line(reader.Full || reader.Owns ? "Double-click to equip" : "Double-click to take", grey, false); return; } Line("Must be equipped to use", grey, false); Line(reader.Full || reader.Owns ? "Double-Click to equip" : "Double-Click to take", grey, false); }
            if (x.Has("VaultItem") && from != null && from.Id != "Vault Chest") Line("Store this item in your Vault to avoid losing it!", orange, true);
            if (item.Soulbound || data.Soulbound) Line("Soulbound", grey, false);
            if (Usable)
            {
                if (x.Has("Usable")) { Line("Press [" + reader.AbilityKey + "] in world to use", white, false); Equip(); }
                else if (x.Has("Consumable")) { Line("Consumed with use", grey, false); Line(reader.Full || reader.Owns ? "Double-Click or Shift-Click on item to use" : "Double-Click to take & Shift-Click to use", white, false); }
                else if (x.Has("InvUse")) { Line("Can be used multiple times", grey, false); Line("Double-Click or Shift-Click on item to use", white, false); }
                else Equip();
            }
            else if (reader.Def != null) Line("Not usable by " + reader.Def.Name, orange, true);
            if (names != null) Line("Usable by: " + string.Join(", ", names), grey, false);
            foreach (var r in x.Elements("EquipRequirement"))
            {
                if (Xml.Text(r) != "Stat") continue;
                int stat = r.IntAttr("stat"), value = r.IntAttr("value"); bool ok = Has(stat) >= value; Line("Requires " + Requirement(stat) + " of " + value, ok ? grey : orange, !ok);
            }
            var b = x.Element("Bleed");
            if (b != null)
            {
                double chance = Num(b, "chance") * 100, secs = b.IntAttr("duration") / 1000.0; int dps = b.IntAttr("dps");
                Line("Bleed: " + N(chance) + "% chance upon hitting an enemy to deal '" + N(Math.Ceiling(dps * .1) * 10) + "' damage per second over '" + N(secs) + "' seconds. (Total: " + N(Math.Ceiling(dps * secs)) + ")", 16753920, true, 13);
            }
            if (!x.Has("ItemGlow")) Line("Speciality: " + item.Rarity, ItemTier.RarityColor(item.Rarity), false, 13);
            else { int g = x.Int("ItemGlow"); Line("Speciality: " + (g >= 0 && g < glowNames.Length ? glowNames[g] : "undefined"), g >= 0 && g < glowNames.Length ? ItemTier.GlowColors[g] : 0, false, 13); }
            if (item.Passive > 0) Line(item.Passive < passives.Length ? passives[item.Passive] : "null", odd, true, 13);
            if (item.Rarity == "Primal")
                foreach (var p in x.Elements("PrimalEffect")) { string n = p.Attr("name") ?? "", d = p.Attr("Description") ?? ""; if (n != "" && d != "") Line(n + ": " + d, odd, true, 13); }
            return s.ToString();
        }
        private static double Num(XElement x, string attribute) { double d = Xml.ToNumber(x.Attr(attribute)); return double.IsNaN(d) ? 0 : d; }
        private int Has(int stat) => reader.Stat == null || Array.IndexOf(required, stat) < 0 ? int.MinValue : reader.Stat(stat);
        private static readonly int[] required = { 0, 3, 7, 20, 21, 22, 26, 27, 28 };
        // StatData.statToName
        private static string Requirement(int id)
        {
            switch (id) { case 1: return "HP"; case 2: return "Size"; case 4: return "MP"; case 6: return "XP"; case 7: return "Level"; default: var s = StatName(id); return s == "Invalid Stat!" ? "Unknown Stat" : s; }
        }

        private static readonly string[] glowNames = { "", "Unique", "Heroic", "Legendary", "Artifact", "Uncommon", "Primal" };
        // Parameters.LEGD_ATTR
        private static readonly string[] passives =
        {
            "", "Angel's Touch: chance (1.1%) for a small heal (7% HP) upon hitting an enemy.", "Curse: chance (2.8%) for cursing the enemy for a small amount of time (2.2s) upon hit.",
            "Throwback: chance (1.7%) for dazing the enemy for a small amount of time (1.2s) upon hit.", "Last Hope: upon taking critical damage (1/2 HP, or being below 10% HP), chance (50%) for a massive heal (70% HP).",
            "Physical Barrier: chance (4%) to grant armored & invulnerable (6s & 3.2s) to you and the people around you upon using an ability.",
        };
    }
}
