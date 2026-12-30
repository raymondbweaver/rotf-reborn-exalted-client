using System;

namespace RotfReborn.Session
{
    /// <summary>com.company.util.Random: the generator both ends seed with MapInfo's fp_, so they draw the same numbers in the same order.</summary>
    public sealed class GameRandom
    {
        public uint Seed { get; private set; }
        public GameRandom(uint seed = 1) { Seed = seed; }

        public uint NextInt() => Gen();
        public double NextDouble() => Gen() / 2147483647.0;
        public double NextNormal(double mean = 0, double deviation = 1)
        {
            double a = Gen() / 2147483647.0, b = Gen() / 2147483647.0;
            return mean + Math.Sqrt(-2 * Math.Log(a)) * Math.Cos(2 * b * Math.PI) * deviation;
        }
        /// <summary>min to max - 1. Equal bounds give min and draw nothing.</summary>
        public uint NextIntRange(uint min, uint max) => min == max ? min : (uint)(min + Gen() % ((long)max - min));
        public double NextDoubleRange(double min, double max) => min + (max - min) * NextDouble();
        /// <summary>Draws nothing when the answer is certain.</summary>
        public bool RollChance(int percent) => percent > 0 && (percent >= 100 || NextIntRange(1, 101) <= percent);
        /// <summary>Always draws one number (evasion).</summary>
        public bool RollAlways(int percent) => (int)NextIntRange(1, 101) <= percent;

        private uint Gen()
        {
            unchecked
            {
                uint lo = 16807 * (Seed & 65535), hi = 16807 * (Seed >> 16);
                lo += (hi & 32767) << 16;
                lo += hi >> 15;
                if (lo > 2147483647) lo -= 2147483647;
                return Seed = lo;
            }
        }
    }
}
