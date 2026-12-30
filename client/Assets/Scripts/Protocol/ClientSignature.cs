using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RotfReborn.Protocol
{
    /// <summary>
    /// What the AIR client tells the server about itself: Hello carries the unpacked size of its SWF, and Load/Create
    /// carry an MD5 over 64 bytes of it, picked by the seed in MapInfo (HashCollector.obfuscateSignature).
    /// Both come from the user's own Rotf.dll, already unpacked by tools/unswf.py to client.swf.
    /// </summary>
    public sealed class ClientSignature
    {
        private readonly byte[] swf;
        public int ClientSize => swf.Length;

        public ClientSignature(byte[] unpackedSwf)
        {
            if (unpackedSwf == null || unpackedSwf.Length < 8 || unpackedSwf[1] != 'W' || unpackedSwf[2] != 'S')
                throw new InvalidDataException("Not a SWF");
            if (BitConverter.ToInt32(unpackedSwf, 4) != unpackedSwf.Length)
                throw new InvalidDataException("The SWF is still packed or is cut short");
            swf = unpackedSwf;
        }

        public string For(uint seed)
        {
            uint s = seed;
            var picked = new byte[64];
            unchecked
            {
                for (int i = 0; i < picked.Length; i++)
                {
                    // ActionScript multiplies as Number, then truncates to 32 bits; long keeps the same low bits.
                    int hi = (int)(65535L * ((int)s >> 16));
                    long lo = 65535L * (s & 65535);
                    s = (uint)(lo + ((hi & 65535) << 16) + (hi >> 16));
                    picked[i] = swf[s % (uint)swf.Length];
                }
            }
            using (var md5 = MD5.Create())
            {
                var sb = new StringBuilder(32);
                foreach (byte b in md5.ComputeHash(picked)) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
