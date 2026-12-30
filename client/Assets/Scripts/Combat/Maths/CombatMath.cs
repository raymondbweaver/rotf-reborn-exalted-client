using System;

namespace RotfReborn.Combat
{
    /// <summary>The formulas of Player, GameObject and Parameters. All of them end in ActionScript's int(): cut towards zero.</summary>
    public static class CombatMath
    {
        /// <summary>GameObject.damageWithDefense.</summary>
        public static int DamageWithDefense(int damage, int defense, bool pierce, ulong conditions)
        {
            int def = defense;
            if (pierce || (conditions & Cond.ArmorBroken) != 0) def = 0;
            else if ((conditions & Cond.Armored) != 0) def = (int)(def * 1.5);
            if ((conditions & Cond.Exposed) != 0) def -= 20;
            int least = (int)(damage * 2 / 20.0), d = Math.Max(least, damage - def);
            if ((conditions & Cond.Invulnerable) != 0) d = 0;
            if ((conditions & Cond.Petrified) != 0) d = (int)(d * 0.9);
            if ((conditions & Cond.Cursed) != 0) d = (int)(d * 1.25);
            return d;
        }

        /// <summary>Player.attackFrequency: shots per ms.</summary>
        public static double AttackFrequency(int dexterity, int rateOfFireStat, ulong conditions)
        {
            if ((conditions & Cond.Dazed) != 0) return 0.0015;
            double f = 0.0015 + dexterity / 75.0 * (0.008 - 0.0015);
            if ((conditions & Cond.Berserk) != 0) f *= 1.25;
            return f * (1 + rateOfFireStat / 100.0);
        }
        /// <summary>attackPeriod_ (an int) for a weapon's RateOfFire.</summary>
        public static int AttackPeriod(double frequency, double rateOfFire) => (int)Math.Min(int.MaxValue, 1 / frequency * (1 / rateOfFire));

        /// <summary>Player.attackMultiplier. The two multiplier stats are whole numbers and multiply as they are.</summary>
        public static double AttackMultiplier(int attack, int damageMult, ulong conditions, bool onslaught)
        {
            if ((conditions & Cond.Weak) != 0 && !onslaught) return 0.5;
            double m = 0.5 + attack / 75.0 * (2 - 0.5);
            if (damageMult > 0) m *= damageMult;
            if ((conditions & Cond.Damaging) != 0 && !onslaught) m *= 1.25;
            return m;
        }

        /// <summary>Player.runeAttackMultiplier.</summary>
        public static double RuneMultiplier(bool ability, bool narrowSighted, bool perfectionist, int hp, int maxHp)
        {
            if (ability && narrowSighted) return 1.4;
            if (perfectionist) { if (hp == maxHp) return 1.35; if (hp < maxHp * 0.7) return 0.7; }
            return 1;
        }

        /// <summary>GameObject.HealthColor: the colour of a damage number by the health left, in percent. It may wrap below 0, as Flash's does.</summary>
        public static int HealthColor(int percent) => percent <= 50 ? 16776960 - 1280 * (50 - percent) : 65280 + 327680 * (100 - percent);

        public static double BoundToPi(double a)
        {
            if (a < -Math.PI) a += ((int)(a / -Math.PI) + 1) / 2 * 2 * Math.PI;
            else if (a > Math.PI) a -= ((int)(a / Math.PI) + 1) / 2 * 2 * Math.PI;
            return a;
        }

        /// <summary>Parameters.encodeAngle: the camera angle in one byte.</summary>
        public static int EncodeAngle(double camera)
        {
            if (double.IsNaN(camera) || double.IsInfinity(camera)) return 0;
            camera %= Math.PI * 2; if (camera < 0) camera += Math.PI * 2;
            return (int)Math.Floor(camera / (Math.PI * 2) * 255 + 0.5);
        }

        /// <summary>Parameters.encodeMousePos: map.mouseX with half 400, map.mouseY with half 300.</summary>
        public static int EncodeMouse(double v, double half)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) return 128;
            return (int)Math.Max(0, Math.Min(255, Math.Floor((v + half) / (half * 2) * 255 + 0.5)));
        }
    }
}
