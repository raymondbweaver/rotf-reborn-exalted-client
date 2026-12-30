using System;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>Hair and beards for the sculpted heads, made by tools/people/hair.py: sheets of hairs, one net a style and a set of places for every face it suits. Millimetres from between the eyes.</summary>
    public sealed class HairBook
    {
        public sealed class Style { public int Layer; public ushort[] U, V; public int[] Index; public byte[] Open, Pull, Way; /* Pull: Head, Jaw, Neck, Chest, Hood; Way: which way the hairs run */ public Vector3[][] At, Normal; }
        public Style[] Hair, Beards; public static HairBook Book;

        public static void Load(byte[] raw)
        {
            try
            {
                int p = 0; int I() { p += 4; return BitConverter.ToInt32(raw, p - 4); } short S() { p += 2; return BitConverter.ToInt16(raw, p - 2); } if (I() != 0x32524148) return; int hair = I(), beards = I(), looks = I(); var b = new HairBook { Hair = new Style[hair], Beards = new Style[beards] };
                for (int k = 0; k < hair + beards; k++)
                {
                    var s = new Style { Layer = I() }; int n = I(), tris = I(); s.U = new ushort[n]; s.V = new ushort[n]; s.Index = new int[tris * 3]; s.Open = new byte[n]; s.Pull = new byte[n * 5]; s.Way = new byte[n * 2]; s.At = new Vector3[looks][]; s.Normal = new Vector3[looks][]; for (int i = 0; i < n; i++) { s.U[i] = (ushort)S(); s.V[i] = (ushort)S(); } for (int i = 0; i < s.Index.Length; i++) s.Index[i] = (ushort)S();
                    Buffer.BlockCopy(raw, p, s.Open, 0, n); p += n; Buffer.BlockCopy(raw, p, s.Pull, 0, n * 5); p += n * 5; Buffer.BlockCopy(raw, p, s.Way, 0, n * 2); p += n * 2;
                    for (int l = 0; l < looks; l++) { if (raw[p++] == 0) continue; var at = s.At[l] = new Vector3[n]; var no = s.Normal[l] = new Vector3[n]; for (int i = 0; i < n; i++) at[i] = new Vector3(S(), S(), S()) / 50f; for (int i = 0; i < n; i++, p += 3) no[i] = Statue.Unit(new Vector3((sbyte)raw[p], (sbyte)raw[p + 1], (sbyte)raw[p + 2]), Vector3.up); }
                    if (k < hair) b.Hair[k] = s; else b.Beards[k - hair] = s;
                }
                Book = b;
            }
            catch (ArgumentException) { } catch (IndexOutOfRangeException) { } // cut short: they stay bald
        }
    }

    public static partial class Sculptor
    {
        private const int Tousled = 0, Parted = 1, Swept = 2, Tail = 3, Bob = 4, Long = 5, Braid = 6, Crop = 7;
        /// <summary>The hair of somebody with a sculpted head. under: something covers the head, so it lies flat.</summary>
        private static void HairPiece(Statue s, Kit kit, Person p, int face)
        {
            var book = HairBook.Book; if (book == null || p.Bald) return; bool hood = p.Hat == Hat.Hood || p.Hat == Hat.Cowl, open = p.Hat == Hat.None || p.Hat == Hat.Band || p.Hat == Hat.Crown; int k = p.Seed >> 3 & 0xFF; float age = LookOf(p).Age; int style = hood ? p.Woman ? Swept : (k & 1) == 0 ? Swept : Crop : !open ? p.Woman || p.LongHair ? Long : Swept : p.Style >= 0 ? new[] { Crop, Swept, Tousled, Long, Tail, p.Woman ? Braid : Tail, Swept }[p.Style % 7] : p.Woman ? new[] { Tail, Braid, Long, Bob }[k % 4] : p.LongHair ? new[] { Long, Tail }[k & 1] : age > 0.5f ? new[] { Swept, Long, Swept, Tail }[k % 4] : new[] { Tousled, Parted, Crop, Swept, Tail }[k % 5];
            if (book.Hair[style].At[face] == null) style = Swept; Strands(s, kit, p, book.Hair[style], face, p.Hair, 0.95f, false);
        }
        private static void BeardPiece(Statue s, Kit kit, Person p, int face)
        {
            var book = HairBook.Book; if (book == null || p.Mask) return; int kind = BeardOf(p); if (book.Beards[kind].At[face] == null) return; Strands(s, kit, p, book.Beards[kind], face, p.Hair.Any ? p.Hair : p.Trim, 1.02f, true);
        }
        /// <summary>0 short, 1 full, 2 long, 3 round the mouth.</summary>
        private static int BeardOf(Person p) => p.Look == 2 ? 2 : p.Look == 8 ? 1 : new[] { 0, 1, 3, 0 }[(p.Seed >> 5 & 0xFF) % 4];

        private static void Strands(Statue s, Kit kit, Person p, HairBook.Style h, int face, Swatch tone, float light, bool beard)
        {
            int slot = kit.Of(Stuff.Strand, tone, light, 0, h.Layer + 1), from = s.Corners.Count; Span<int> bone = stackalloc int[] { Head, Jaw, Neck, Chest, Hood }; var at = h.At[face]; var normal = h.Normal[face]; bool draped = p.Mantle || p.Hat == Hat.Hood || p.Hat == Hat.Cowl;
            for (int i = 0; i < at.Length; i++)
            {
                var q = at[i]; if (!beard) q = Pressed(q, p.Hat); if (q.y < -118) q = Lying(q, beard, draped, p.Cape, p.Dress == Dress.Plate); var c = new Corner { At = P(q.x, q.y, q.z), Normal = normal[i], Slot = (byte)slot, Open = (byte)Math.Max(beard ? 120 : 70, (int)h.Open[i]), Edge = h.Way[i * 2], Shade = h.Way[i * 2 + 1], U = h.U[i], V = h.V[i] }; int left = 255, k = 0; for (int b = 0; b < 5; b++) { int w = Math.Min(left, (int)h.Pull[i * 5 + b]); if (w == 0) continue; left -= w; if (k == 0) { c.B0 = (byte)bone[b]; c.W0 = (byte)w; } else if (k == 1) { c.B1 = (byte)bone[b]; c.W1 = (byte)w; } else if (k == 2) { c.B2 = (byte)bone[b]; c.W2 = (byte)w; } else if (k == 3) { c.B3 = (byte)bone[b]; c.W3 = (byte)w; } else left += w; k++; } c.W0 = (byte)(c.W0 + left); s.Corners.Add(c);
            }
            foreach (int i in h.Index) s.Index.Add(from + i); s.Kept.Add((from, s.Corners.Count));
        }
        /// <summary>Hair under a hat lies flat, and a band draws it in.</summary>
        private static Vector3 Pressed(Vector3 q, Hat hat)
        {
            if (hat == Hat.None) return q; Vector3 mid = new Vector3(0, 34, -8), room; float much; if (hat == Hat.Band || hat == Hat.Crown) { float n = (q.y - (hat == Hat.Band ? 33 : 66)) / 24; much = (float)Math.Exp(-n * n); room = hat == Hat.Band ? new Vector3(80, 400, 96) : new Vector3(82, 400, 100); } else if (hat == Hat.Hood || hat == Hat.Cowl) { much = Mathf.Clamp01((q.y + 70) / 40); room = new Vector3(92, 90, 106); } else { much = Mathf.Clamp01((q.y + 45) / 40); room = new Vector3(83, 88, 99); }
            var o = q - mid; float k = (float)Math.Sqrt(o.x * o.x / (room.x * room.x) + o.y * o.y / (room.y * room.y) + o.z * o.z / (room.z * room.z)); if (k <= 1 || much <= 0) return q; return Vector3.Lerp(q, mid + o / k * (1 + 0.03f * Math.Min(1, (k - 1) * 4)), much);
        }
        /// <summary>What hangs below the chin lies on the clothes, not in them.</summary>
        private static Vector3 Lying(Vector3 q, bool beard, bool draped, bool cape, bool plate)
        {
            float down = -118 - q.y; if (beard) { float front = draped ? 88 + down * 1.10f : 78 + down * (plate ? 0.85f : 0.42f); q.z = Math.Max(q.z, front + 0.12f * (q.z - 80)); return q; }
            float r = draped ? 84 + down * 1.25f : 76 + down * (cape || plate ? 0.95f : 0.50f); r = Math.Min(r, draped ? 215 : cape || plate ? 168 : 128); float x = q.x, z = (q.z + 16) * 1.12f, l = (float)Math.Sqrt(x * x + z * z); if (l >= r || l < 1) return q; float by = 1 + (r / l - 1); q.x *= by; q.z = (q.z + 16) * by - 16; return q;
        }
    }
}
