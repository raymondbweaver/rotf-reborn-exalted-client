using System;
using System.IO;

namespace RotfReborn.Protocol
{
    public abstract class Packet
    {
        public abstract PacketId Id { get; }

        /// <summary>A list's short length. A negative one is a broken stream.</summary>
        public static int Count(WireReader r)
        {
            int n = r.I16();
            if (n < 0) throw new InvalidDataException("Negative list length");
            return n;
        }
    }

    public abstract class InPacket : Packet
    {
        public abstract void Read(WireReader r);

        protected static T[] Array<T>(WireReader r, Func<WireReader, T> read)
        {
            var a = new T[Count(r)];
            for (int i = 0; i < a.Length; i++) a[i] = read(r);
            return a;
        }

        /// <summary>AllyShoot.decodeAngle.</summary>
        protected static float DecodeAngle(ushort v) => (float)(v / 65535.0 * (2 * Math.PI));
    }

    public abstract class OutPacket : Packet
    {
        public abstract void Write(WireWriter w);
    }
}
