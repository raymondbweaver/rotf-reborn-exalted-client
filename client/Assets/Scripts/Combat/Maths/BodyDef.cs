using System.Collections.Generic;
using System.Xml.Linq;
using RotfReborn.Data;

namespace RotfReborn.Combat
{
    /// <summary>What combat reads of an item or enemy besides ObjectDef's fields. Read once per type.</summary>
    public sealed class BodyDef
    {
        public readonly ObjectDef Def;
        /// <summary>Quest, chest or ForceDamageIndicator: its damage is counted and the boss bar shows it.</summary>
        public readonly bool Tracked;
        public readonly bool Usable, MultiPhase, HasRateOfFire, HasRoll;
        public readonly int Size, MpCost, Cooldown = 500, NumShots = 1, RollChance;
        public readonly double ArcGap = 11.25, RateOfFire, RollBoost = 1;
        public readonly List<string> Activates = new List<string>();

        public BodyDef(ObjectDef def)
        {
            Def = def; Tracked = def.IsQuest || def.IsChest || def.ForceDamageIndicator;
            XElement x = def.Xml ?? new XElement("Object");
            Usable = x.Has("Usable"); MultiPhase = x.Has("MultiPhase");
            Size = x.Has("Size") ? x.Int("Size") : 100;
            MpCost = x.Int("MpCost");
            if (x.Has("Cooldown")) Cooldown = (int)(x.Num("Cooldown") * 1000);
            if (x.Has("NumProjectiles")) NumShots = x.Int("NumProjectiles");
            if (x.Has("ArcGap")) ArcGap = x.Num("ArcGap");
            HasRateOfFire = x.Has("RateOfFire"); RateOfFire = x.Num("RateOfFire");
            var roll = x.Element("DamageRoll");
            if (roll != null) { HasRoll = true; RollBoost = Data.Xml.ToNumber(roll.Attr("Boost")); RollChance = roll.IntAttr("Chance"); }
            foreach (var a in x.Elements("Activate")) Activates.Add(Data.Xml.Text(a));
        }
    }

    /// <summary>BodyDefs by object type.</summary>
    public sealed class BodyLibrary
    {
        private readonly Dictionary<int, BodyDef> known = new Dictionary<int, BodyDef>();
        private readonly System.Func<int, ObjectDef> find;
        public BodyLibrary(System.Func<int, ObjectDef> find) { this.find = find; }

        public BodyDef Get(int type)
        {
            if (known.TryGetValue(type, out var b)) return b;
            ObjectDef d = find(type);
            return d == null ? null : known[type] = new BodyDef(d);
        }
        public BodyDef Of(Entity e) => Get(e.Type);

        public static int Defense(Entity e, BodyDef b) => e.Int(Protocol.StatType.Defense, b?.Def.Defense ?? 0);
        public static int Hp(Entity e, BodyDef b) => e.Int(Protocol.StatType.Hp, b?.Def.MaxHitPoints ?? 200);
        public static int MaxHp(Entity e, BodyDef b) => e.Int(Protocol.StatType.MaxHp, b?.Def.MaxHitPoints ?? 200);
        /// <summary>GameObject.isUntargetable.</summary>
        public static bool Untargetable(Entity e, BodyDef b) => e.Dead || b != null && b.Def.Invincible || e.Is(Cond.Invincible | Cond.Paused | Cond.Stasis);
    }
}
