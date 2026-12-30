using System;

namespace RotfReborn
{
    /// <summary>One thing for each square of a map, kept in pieces of 64 x 64 that are made when first written to: a realm has four million squares, and a table of them all was 32 MB to clear on every way in.</summary>
    public sealed class Field<T> where T : class
    {
        private const int Bits = 6, Side = 1 << Bits; private T[][] parts = new T[0][]; private int across;
        public void Enter(int width, int height) { across = Math.Max(0, width) + Side - 1 >> Bits; parts = new T[across * (Math.Max(0, height) + Side - 1 >> Bits)][]; }
        public void Clear() { across = 0; parts = new T[0][]; }
        /// <summary>The caller knows that the square lies on the map.</summary>
        public T this[int x, int y]
        {
            get { var p = parts[(y >> Bits) * across + (x >> Bits)]; return p == null ? null : p[(y & Side - 1) << Bits | x & Side - 1]; }
            set { ref var p = ref parts[(y >> Bits) * across + (x >> Bits)]; if (p == null) { if (value == null) return; p = new T[Side * Side]; } p[(y & Side - 1) << Bits | x & Side - 1] = value; }
        }
    }
}
