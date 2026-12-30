using System;
using System.IO;
using System.Text;

namespace RotfReborn.Protocol
{
    /// <summary>Reads Flash's big-endian IDataInput types from one packet's payload.</summary>
    public sealed class WireReader
    {
        private readonly byte[] data;
        private readonly int end;
        public int Position { get; private set; }

        public WireReader(byte[] data) : this(data, 0, data.Length) { }
        public WireReader(byte[] data, int offset, int count) { this.data = data; Position = offset; end = offset + count; }

        public int BytesAvailable => end - Position;

        private int Take(int n)
        {
            if (n < 0 || n > end - Position) throw new EndOfStreamException($"Needed {n} bytes, {end - Position} left");
            int at = Position; Position += n; return at;
        }

        public byte U8() => data[Take(1)];
        public sbyte I8() => (sbyte)data[Take(1)];
        public bool Bool() => data[Take(1)] != 0;
        public short I16() { int p = Take(2); return (short)(data[p] << 8 | data[p + 1]); }
        public ushort U16() => (ushort)I16();
        public int I32() { int p = Take(4); return data[p] << 24 | data[p + 1] << 16 | data[p + 2] << 8 | data[p + 3]; }
        public uint U32() => (uint)I32();
        public float F32() => BitConverter.Int32BitsToSingle(I32());
        public string Utf() => UtfBytes(U16());
        public string UtfBytes(int n) { int p = Take(n); return Encoding.UTF8.GetString(data, p, n); }
        public byte[] Bytes(int n) { int p = Take(n); var b = new byte[n]; Buffer.BlockCopy(data, p, b, 0, n); return b; }
    }

    /// <summary>Writes Flash's big-endian IDataOutput types.</summary>
    public sealed class WireWriter
    {
        private byte[] data = new byte[256];
        public int Length { get; private set; }

        private int Grow(int n)
        {
            if (Length + n > data.Length) Array.Resize(ref data, Math.Max(data.Length * 2, Length + n));
            int at = Length; Length += n; return at;
        }

        public void U8(int v) { int p = Grow(1); data[p] = (byte)v; }
        public void Bool(bool v) => U8(v ? 1 : 0);
        public void I16(int v) { int p = Grow(2); data[p] = (byte)(v >> 8); data[p + 1] = (byte)v; }
        public void I32(int v) { int p = Grow(4); data[p] = (byte)(v >> 24); data[p + 1] = (byte)(v >> 16); data[p + 2] = (byte)(v >> 8); data[p + 3] = (byte)v; }
        public void F32(float v) => I32(BitConverter.SingleToInt32Bits(v));
        public void Bytes(byte[] b) { int p = Grow(b.Length); Buffer.BlockCopy(b, 0, data, p, b.Length); }
        public void Utf(string s)
        {
            var b = Encoding.UTF8.GetBytes(s ?? "");
            if (b.Length > ushort.MaxValue) throw new ArgumentException("String too long for writeUTF");
            I16(b.Length); Bytes(b);
        }
        public void Clear() => Length = 0;
        public byte[] ToArray() { var b = new byte[Length]; Buffer.BlockCopy(data, 0, b, 0, Length); return b; }
    }
}
