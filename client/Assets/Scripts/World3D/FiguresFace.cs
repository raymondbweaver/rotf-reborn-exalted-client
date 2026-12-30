using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>
    /// The sculpted heads that tools/people/heads.py made from MakeHuman's (CC0): one net for all, a set of places for every face. Millimetres from between the eyes, like all of FiguresHead.cs.
    /// </summary>
    public sealed class HeadBook
    {
        public sealed class One { public Vector3 Eye; public float Ball, Shut; public int Skin; public Vector3[] At, Normal; public byte[] Open, Pull; } // Eye: the one at +x; Shut: how far its lid turns to close; Pull: Head, Jaw, Neck, Chest, right lid, left lid
        public One[] All; public byte[] Beard; /* how much of one grows at a corner */ public byte[] Kind; /* 0 skin, 1 brow, 2 lash */ public ushort[] U, V; public int[] Index; public static HeadBook Book;

        public static void Load(byte[] raw)
        {
            try
            {
                int p = 0; int I() { p += 4; return BitConverter.ToInt32(raw, p - 4); } float F() { p += 4; return BitConverter.ToSingle(raw, p - 4); } short S() { p += 2; return BitConverter.ToInt16(raw, p - 2); } if (I() != 0x32444548) return; int heads = I(), n = I(), tris = I(); var b = new HeadBook { All = new One[heads], Kind = new byte[n], U = new ushort[n], V = new ushort[n], Index = new int[tris * 3] };
                Buffer.BlockCopy(raw, p, b.Kind, 0, n); p += n; for (int i = 0; i < n; i++) { b.U[i] = (ushort)S(); b.V[i] = (ushort)S(); } for (int i = 0; i < b.Index.Length; i++) b.Index[i] = (ushort)S(); b.Beard = new byte[n]; Buffer.BlockCopy(raw, p, b.Beard, 0, n); p += n;
                for (int h = 0; h < heads; h++)
                {
                    var o = b.All[h] = new One { Eye = new Vector3(F(), F(), F()), Ball = F(), Shut = F(), Skin = (int)F(), At = new Vector3[n], Normal = new Vector3[n], Open = new byte[n], Pull = new byte[n * 6] };
                    for (int i = 0; i < n; i++) o.At[i] = new Vector3(S(), S(), S()) / 100f; for (int i = 0; i < n; i++, p += 3) o.Normal[i] = Statue.Unit(new Vector3((sbyte)raw[p], (sbyte)raw[p + 1], (sbyte)raw[p + 2]), Vector3.up); Buffer.BlockCopy(raw, p, o.Open, 0, n); p += n; Buffer.BlockCopy(raw, p, o.Pull, 0, n * 6); p += n * 6;
                }
                Book = b;
            }
            catch (ArgumentException) { } // cut short: the clay heads do
        }
    }

    public static partial class Sculptor
    {
        /// <summary>A head from the book. False: there is none for such a face, model one of clay.</summary>
        private static bool FaceOf(Statue s, Kit kit, Person p, out int face)
        {
            face = -1; var book = HeadBook.Book; if (book == null || p.Job == null /* players only */ || p.Face != Face.Man || p.Hide != Stuff.Skin || p.Glow || p.Undead || p.OneEye || p.Pointed) return false; int seed = p.Seed & 0x7FFFFFFF, kinds = p.Woman ? women.Length : men.Length, which = (p.Look >= 0 ? p.Look % kinds : seed / 3 % kinds) + (p.Woman ? men.Length : 0); if (which >= book.All.Length) return false; var h = book.All[which]; var r = s.Rig;
            r.Eyes = r.Count; foreach (float m in new[] { 1f, -1 }) r.Bone(P(m * h.Eye.x, h.Eye.y, h.Eye.z), Head); foreach (float m in new[] { 1f, -1 }) r.Bone(P(m * h.Eye.x, h.Eye.y, h.Eye.z), Head); r.Shut = h.Shut;
            // what darkens the hood and hides what lies inside the head; it is never seen itself
            var clay = s.Add(kit.Of(Stuff.Skin, p.Skin), 0.01f); clay.Unseen = true; clay.Lumps.Add(Ball(P(0, 24, -12), R3(70, 78, 86), Head)); clay.Lumps.Add(Ball(P(0, -45, 38), R3(48, 60, 48), Head, 0.02f)); clay.Lumps.Add(Cone(P(0, -90, -18), P(0, -200, -26), 48 * Mm, 52 * Mm, Neck, 0.014f)); s.Inside = clay;

            var tone = p.Skin; tone.Color = Natural(p.Skin.Color); int skin = kit.Of(Stuff.Face, tone, 1, 0, 1 + h.Skin), shadow = p.Woman ? 0 : p.Beard ? 118 : (int)(18 + 34 * ((p.Seed >> 2 & 0xFF) / 255f)); { var q = kit.Slots[skin]; q.Tone = Beardy(p); kit.Slots[skin] = q; } int hair = Shade(kit, p, 1), lash = kit.Of(Stuff.Card, Read.Plain(0x0E0A08), 1, 0, 2, true); int from = s.Corners.Count; Span<int> bone = stackalloc int[] { Head, Jaw, Neck, Chest, r.Eyes + 2, r.Eyes + 3 };
            bool shut = p.Hat == Hat.Great; for (int i = 0; i < book.Kind.Length; i++)
            {
                var at = h.At[i]; if (at.y < -128 && p.Dress != Dress.Bare) { float s0 = Mathf.Clamp01((-128 - at.y) / 50); at.x *= 1 - 0.62f * s0; at.z = Mathf.Lerp(at.z, -24 + (at.z + 24) * 0.50f, s0); } /* shoulders under clothes: drawn in, or they come through the cloth */ if (shut) { if (at.z > 96) at.z = 96 + (at.z - 96) * 0.25f; float over = Math.Abs(at.x) - 72; if (over > 0 && at.y > -90) at.x = Math.Sign(at.x) * (72 + over * 0.2f); } /* no nose or ear comes through the helmet */ var c = new Corner { At = P(at.x, at.y, at.z), Normal = h.Normal[i], Slot = (byte)(book.Kind[i] == 0 ? skin : book.Kind[i] == 1 ? hair : lash), Open = h.Open[i], Edge = (byte)(128 + shadow * book.Beard[i] / 255), Shade = 255, U = book.U[i], V = book.V[i] }; int k = 0, left = 255;
                for (int turn = 0; turn < 4; turn++) { int best = -1; for (int q = 0; q < 6; q++) { int w = h.Pull[i * 6 + q]; if (w > 2 && (best < 0 || w > h.Pull[i * 6 + best])) { bool had = q == bone.IndexOf(c.B0) && c.W0 > 0 || q == bone.IndexOf(c.B1) && c.W1 > 0 || q == bone.IndexOf(c.B2) && c.W2 > 0; if (!had) best = q; } } if (best < 0) break; byte pull = (byte)Math.Min(left, (int)h.Pull[i * 6 + best]); left -= pull; if (k == 0) { c.B0 = (byte)bone[best]; c.W0 = pull; } else if (k == 1) { c.B1 = (byte)bone[best]; c.W1 = pull; } else if (k == 2) { c.B2 = (byte)bone[best]; c.W2 = pull; } else { c.B3 = (byte)bone[best]; c.W3 = pull; } k++; } c.W0 = (byte)Math.Min(255, c.W0 + left); s.Corners.Add(c);
            }
            foreach (int i in book.Index) s.Index.Add(from + i);
            // the eyeballs: whole pictures of their own, worked out by the shader from the way each place faces
            int iris = kit.Of(Stuff.Ball, Read.Plain(irises[(p.Seed >> 2 & 0xFFFF) % irises.Length]), 1, 0, 1, true); const int A = 22, B = 11; for (int e = 0; e < 2; e++) { float m = e == 0 ? 1 : -1; int f = s.Corners.Count; for (int j = 0; j <= B; j++) for (int a = 0; a <= A; a++) { double t = 1.75 * j / B, u = a * Tau / A; var d = V((float)(Math.Sin(t) * Math.Cos(u)), (float)(Math.Sin(t) * Math.Sin(u)), (float)Math.Cos(t)); s.Corners.Add(new Corner { At = P(m * h.Eye.x, h.Eye.y, h.Eye.z) + d * ((h.Ball - 0.25f) * Mm), Normal = d, Slot = (byte)iris, Open = 255, Edge = 128, Shade = 255, B0 = (byte)(r.Eyes + e), W0 = 255, U = (ushort)(e * 65535), V = 65535 }); }
                for (int j = 0; j < B; j++) for (int a = 0; a < A; a++) { int q = f + j * (A + 1) + a; s.Index.Add(q); s.Index.Add(q + A + 1); s.Index.Add(q + A + 2); s.Index.Add(q); s.Index.Add(q + A + 2); s.Index.Add(q + 1); } }
            s.Kept.Add((from, s.Corners.Count)); face = which; return true;
        }
        private static Color32 Beardy(Person p) { var c = (p.Hair.Any ? p.Hair : Read.Plain(0x3A2A1A)).Color; return new Color32(c.r, c.g, c.b, 255); }
        private static int Shade(Kit kit, Person p, int card) { var tone = p.Hair.Any && Read.Light(p.Hair.Color) < 0.75f ? p.Hair : Read.Plain(LookOf(p).Age > 0.6f ? 0x8A8078 : 0x3A2A1A); return kit.Of(Stuff.Card, tone, 0.62f, 0, card); }

        /// <summary>The sprites' skin is one loud colour: real skin of the same depth.</summary>
        internal static Color32 Natural(Color32 c)
        {
            if (!Read.Skinlike(c)) return c; float l = Read.Light(c); Color32 deep = new Color32(92, 60, 44, 255), mid = new Color32(178, 128, 100, 255), pale = new Color32(222, 178, 152, 255); var real = l < 0.5f ? Color32.Lerp(deep, mid, Mathf.Clamp01((l - 0.15f) / 0.35f)) : Color32.Lerp(mid, pale, Mathf.Clamp01((l - 0.5f) / 0.35f)); return Color32.Lerp(c, real, 0.78f);
        }
    }

    public static partial class Motion
    {
        /// <summary>Eyes that look at things, and lids that shut now and then and follow the eyes.</summary>
        private static void Look(Rig r, Life l)
        {
            if (r.Eyes < 0) return; double t = l.Time + l.Seed * 97; float down = Ease(l.Fall * 1.3f), busy = Mathf.Clamp01(l.Fight * 2 + l.Use * 2);
            // from one thing to the next in a twentieth of a second, and small jumps in between
            Vector2 At(int k) => new Vector2((Chance(k, l.Seed) - 0.5f) * 0.62f, (Chance(k + 7001, l.Seed) - 0.62f) * 0.26f); double beat = t / 1.7; int n = (int)Math.Floor(beat); double jump = 0.55 * Chance(n + 90, l.Seed), into = (beat - n - jump) * 1.7 / 0.055; var see = Vector2.Lerp(At(n - 1), At(n), Ease((float)into)); int q = (int)Math.Floor(t / 0.61); see += new Vector2(Chance(q, l.Seed + 0.3f) - 0.5f, Chance(q + 31, l.Seed) - 0.5f) * 0.035f; see *= 1 - 0.85f * busy;
            // a blink: shut in 80 ms, open again in 150, sometimes twice
            float shut = 0; for (int i = 0; i < 2; i++) { double w = 3.4; int b = (int)Math.Floor(t / w) - i; double from = (b + 0.75 * Chance(b + 500, l.Seed)) * w, since = t - from; if (since < 0) continue; shut = Math.Max(shut, Wink(since)); if (Chance(b + 900, l.Seed) > 0.8f) shut = Math.Max(shut, Wink(since - 0.32)); } if (Math.Abs(into - 0.5) < 1.2 && Chance(n + 44, l.Seed) > 0.6f) shut = Math.Max(shut, 0.35f); shut = Math.Max(shut, Math.Max(down, Mathf.Clamp01(l.Hurt * 1.4f)));
            for (int e = 0; e < 2; e++) { Set(r, r.Eyes + e, Turn.Yaw(see.x + (e == 0 ? -0.025f : 0.025f)) * Turn.Nod(-see.y)); Set(r, r.Eyes + 2 + e, Turn.Nod(r.Shut * Mathf.Clamp(shut + (1 - shut) * (-0.10f - see.y * 0.9f), -0.22f, 1))); }
        }
        private static float Wink(double t) => t < 0 || t > 0.24 ? 0 : t < 0.08 ? Ease((float)(t / 0.08)) : 1 - Ease((float)((t - 0.09) / 0.15));
        private static float Chance(int k, float seed) { uint h = (uint)(k * 7919 + (int)(seed * 1000) * 104729); h ^= h >> 13; h *= 0x5BD1E995; h ^= h >> 15; h *= 0x27D4EB2F; h ^= h >> 13; return (h & 0xFFFF) / 65535f; }
    }
}
