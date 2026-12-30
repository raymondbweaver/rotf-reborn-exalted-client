using System;
using RotfReborn.Protocol;
using RotfReborn.Session;

namespace RotfReborn.Combat
{
    /// <summary>The runes that change our shots (core rune numbers of the Corerunes stat).</summary>
    public struct Runes
    {
        public bool Perfectionist, Onslaught, PotHead, NarrowSighted, BloodPact;
        /// <summary>RuneUtil.parseRuneString and Player.refreshRunes.</summary>
        public static Runes Parse(string s)
        {
            var r = new Runes();
            foreach (string part in (s ?? "").Split(','))
                switch (Data.Xml.ToInt(part)) { case 1: r.Perfectionist = true; break; case 2: r.Onslaught = true; break; case 7: r.PotHead = true; break; case 9: r.NarrowSighted = true; break; case 12: r.BloodPact = true; break; }
            return r;
        }
    }

    /// <summary>
    /// Our player's shooting in one world: Player.shoot and doShoot. Holds what must stay in step with the server: rand_ and the bullet ids,
    /// both fresh in each world.
    /// </summary>
    public sealed class Volley
    {
        public readonly GameRandom Random; // rand_
        private int nextBullet = 1;
        public Runes Runes;
        /// <summary>moveRecords_.lastClearTime_: when the last Move went out.</summary>
        public int LastMove = -1;

        public Volley(GameRandom rand) { Random = rand; }

        /// <summary>attackPeriod_ of a weapon in our hands, ms.</summary>
        public static int Period(Entity me, BodyDef weapon) =>
            CombatMath.AttackPeriod(CombatMath.AttackFrequency(me.Int(StatType.Dexterity), me.Int(StatType.Rateoffire), me.Conditions), weapon.RateOfFire);

        /// <summary>doShoot: every shot of the item toward a world angle, and the one packet for them. Null when the item shoots nothing.</summary>
        public PlayerShoot Fire(ShotField field, Entity me, BodyDef bodyOfMe, BodyDef item, int now, double angle, bool ability)
        {
            if (!item.Def.Projectiles.TryGetValue(0, out var props)) return null;
            double gap = item.ArcGap * Math.PI / 180, a = angle - gap * (item.NumShots - 1) / 2;
            double speed = me.Is(Cond.Inspired) ? 1.25 : 1;
            double attack = CombatMath.AttackMultiplier(me.Int(StatType.Attack), me.Int(ability ? StatType.Abldamagemult : StatType.Damagemult), me.Conditions, Runes.Onslaught);
            double rune = CombatMath.RuneMultiplier(ability, Runes.NarrowSighted, Runes.Perfectionist, BodyLibrary.Hp(me, bodyOfMe), BodyLibrary.MaxHp(me, bodyOfMe));
            double x = me.X + Math.Cos(angle) * 0.3, y = me.Y + Math.Sin(angle) * 0.3;
            if (item.NumShots % 2 == 0 && (nextBullet & 1) == 0) nextBullet = nextBullet + 1 & 32767; // alignBulletId: pairs start odd
            PlayerShoot packet = null;
            for (int i = 0; i < item.NumShots; i++, a += gap)
            {
                int id = nextBullet & 32767; nextBullet = id + 1 & 32767;
                double roll = Random.NextIntRange((uint)props.MinDamage, (uint)props.MaxDamage);
                if (Runes.Onslaught) roll = (props.MinDamage + props.MaxDamage) / 2.0;
                int damage = (int)((int)(roll * rune) * attack);
                if (item.HasRoll && Random.RollChance(item.RollChance)) damage = (int)(damage * item.RollBoost);
                if (now > LastMove + 600) damage = 0; // we are lagging: the server would refuse it
                field.Add(item.Def.Type, 0, me.Id, id, a, now, x, y, damage, speed);
                if (i == 0) packet = new PlayerShoot { Time = now, BulletId = id, ContainerType = item.Def.Type, StartingPos = new WorldPos((float)x, (float)y), Angle = (float)angle };
            }
            return packet;
        }
    }
}
