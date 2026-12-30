namespace RotfReborn.Combat
{
    /// <summary>The bits of Entity.Conditions that combat asks about: condition_[0] low, condition_[1] high (GameObject.is...).</summary>
    public static class Cond
    {
        public const ulong Quiet = 1UL << 1, Weak = 1UL << 2, Dazed = 1UL << 5, Stunned = 1UL << 6, StunImmune = 1UL << 11, Invisible = 1UL << 12, ArmorBrokenImmune = 1UL << 16,
            Healing = 1UL << 17, Damaging = 1UL << 18, Berserk = 1UL << 19, Paused = 1UL << 20, Stasis = 1UL << 21, StasisImmune = 1UL << 22, Invincible = 1UL << 23,
            Invulnerable = 1UL << 24, Armored = 1UL << 25, ArmorBroken = 1UL << 26;
        private const int Hi = 32;
        public const ulong SlowedImmune = 1UL << Hi, DazedImmune = 1UL << Hi + 1, ParalyzeImmune = 1UL << Hi + 2, Petrified = 1UL << Hi + 3, PetrifiedImmune = 1UL << Hi + 4,
            Cursed = 1UL << Hi + 6, CursedImmune = 1UL << Hi + 7, Silenced = 1UL << Hi + 16, Exposed = 1UL << Hi + 17, Inspired = 1UL << Hi + 27;
        public static bool Is(this Entity e, ulong bit) => (e.Conditions & bit) != 0;
    }

    /// <summary>
    /// ConditionEffect.effects_: names and bits by list place. RotF put "Burning Immune" in the middle of the list and left Pet Effect Icon out, so
    /// 34 and 35 are one off from the effect numbers; a hit with effect 35 (Petrified) therefore says "Paralyzed Immune", as in the AIR client.
    /// </summary>
    public static class ConditionNames
    {
        private static string[] Names => Data.DataFiles.ConditionEffects;
        private static readonly uint[] HighBits = { 1, 2, 2, 4, 8, 16, 64, 128 }; // places 32-39; from 40 on each is the next bit

        public static string Name(int effect) => effect >= 0 && effect < Names.Length ? Names[effect] : null;
        /// <summary>The effect's bit within its own word.</summary>
        public static uint Bit(int effect) => effect <= 0 ? 0 : effect < 32 ? 1u << effect - 1 : effect < 40 ? HighBits[effect - 32] : effect == 60 ? 1u << 29 : effect < 60 ? 1u << effect - 32 : 0;
    }
}
