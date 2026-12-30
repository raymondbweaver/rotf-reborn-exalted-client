using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>What tells one face from another. 1 is the common measure; Age 0 to 1.</summary>
    internal struct Visage { public float Jaw, Chin, Nose, NoseWide, Hook, Cheek, Hollow, Brow, Eyes, Lips, Age, Long, Neck, Ears; public bool Broken; public int Scar; /* 0 none, 1 through a brow and down the cheek, 2 across the cheekbone, 3 from the lip to the chin */ }

    /// <summary>
    /// Heads of people, sculpted to true measure: skull, brow, sockets with eyeballs under lids, nose with nostrils, lips, jaw, ears and the cords of the neck. Places are in millimetres
    /// from the point between the eyes, on a head 230 high; Mm turns them into the figure's units.
    /// </summary>
    public static partial class Sculptor
    {
        private const float Mm = 0.000632f, EyeLine = 0.9272f;
        private static Vector3 P(float x, float y, float z) => new Vector3(x * Mm, EyeLine + y * Mm, z * Mm);
        private static Vector3 R3(float x, float y, float z) => new Vector3(x * Mm, y * Mm, z * Mm);

        private static readonly Visage[] men =
        {
            new Visage { Jaw = 1, Chin = 1, Nose = 1, NoseWide = 1, Hook = 0, Cheek = 1, Hollow = 0.3f, Brow = 1, Eyes = 1, Lips = 1, Age = 0.15f, Long = 1, Neck = 1, Ears = 1 }, // plain and young
            new Visage { Jaw = 1.16f, Chin = 1.15f, Nose = 1.05f, NoseWide = 1.18f, Hook = 0.1f, Cheek = 1.08f, Hollow = 0.2f, Brow = 1.35f, Eyes = 0.92f, Lips = 0.9f, Age = 0.35f, Long = 0.97f, Neck = 1.2f, Ears = 0.95f, Broken = true }, // a fighter
            new Visage { Jaw = 0.92f, Chin = 0.95f, Nose = 1.22f, NoseWide = 0.92f, Hook = 0.8f, Cheek = 1.12f, Hollow = 1, Brow = 1.1f, Eyes = 0.95f, Lips = 0.7f, Age = 0.9f, Long = 1.05f, Neck = 0.86f, Ears = 1.15f }, // old and gaunt
            new Visage { Jaw = 1.05f, Chin = 1.05f, Nose = 1.10f, NoseWide = 1.05f, Hook = 0.45f, Cheek = 1, Hollow = 0.55f, Brow = 1.15f, Eyes = 0.95f, Lips = 0.8f, Age = 0.6f, Long = 1.02f, Neck = 1.02f, Ears = 1.05f }, // weathered
            new Visage { Jaw = 0.95f, Chin = 0.92f, Nose = 0.95f, NoseWide = 0.9f, Hook = 0.2f, Cheek = 1.1f, Hollow = 0.7f, Brow = 0.85f, Eyes = 1.05f, Lips = 0.95f, Age = 0.1f, Long = 1.03f, Neck = 0.92f, Ears = 1 }, // lean
            new Visage { Jaw = 1.14f, Chin = 0.92f, Nose = 1.02f, NoseWide = 1.38f, Hook = -0.2f, Cheek = 1.12f, Hollow = 0, Brow = 0.8f, Eyes = 0.94f, Lips = 1.15f, Age = 0.3f, Long = 0.94f, Neck = 1.22f, Ears = 1.08f }, // round and good-natured
            new Visage { Jaw = 0.88f, Chin = 1.12f, Nose = 1.26f, NoseWide = 0.78f, Hook = 0.6f, Cheek = 1.14f, Hollow = 0.9f, Brow = 1.2f, Eyes = 0.96f, Lips = 0.65f, Age = 0.4f, Long = 1.08f, Neck = 0.9f, Ears = 0.9f }, // sharp and haughty
            new Visage { Jaw = 0.90f, Chin = 0.86f, Nose = 0.80f, NoseWide = 1.02f, Hook = -0.3f, Cheek = 1.02f, Hollow = 0.1f, Brow = 0.6f, Eyes = 1.12f, Lips = 1.15f, Age = 0, Long = 0.96f, Neck = 0.86f, Ears = 1.12f }, // hardly grown
            new Visage { Jaw = 1.20f, Chin = 1.22f, Nose = 1.12f, NoseWide = 1.22f, Hook = 0.3f, Cheek = 1.04f, Hollow = 0.6f, Brow = 1.5f, Eyes = 0.9f, Lips = 0.8f, Age = 0.65f, Long = 1.03f, Neck = 1.2f, Ears = 1.05f, Broken = true, Scar = 1 }, // an old soldier
        };
        private static readonly Visage[] women =
        {
            new Visage { Jaw = 0.86f, Chin = 0.84f, Nose = 0.84f, NoseWide = 0.84f, Hook = 0, Cheek = 1.05f, Hollow = 0.25f, Brow = 0.35f, Eyes = 1.10f, Lips = 1.25f, Age = 0.05f, Long = 0.96f, Neck = 0.76f, Ears = 0.88f },
            new Visage { Jaw = 0.90f, Chin = 0.92f, Nose = 0.94f, NoseWide = 0.86f, Hook = 0.35f, Cheek = 1.14f, Hollow = 0.6f, Brow = 0.45f, Eyes = 1.04f, Lips = 1.05f, Age = 0.25f, Long = 1, Neck = 0.78f, Ears = 0.9f },
            new Visage { Jaw = 0.88f, Chin = 0.9f, Nose = 0.98f, NoseWide = 0.94f, Hook = 0.4f, Cheek = 1.08f, Hollow = 0.7f, Brow = 0.5f, Eyes = 0.98f, Lips = 0.85f, Age = 0.75f, Long = 1, Neck = 0.78f, Ears = 0.98f },
            new Visage { Jaw = 0.98f, Chin = 0.82f, Nose = 0.80f, NoseWide = 1.08f, Hook = -0.2f, Cheek = 1.12f, Hollow = 0, Brow = 0.3f, Eyes = 1.12f, Lips = 1.45f, Age = 0.05f, Long = 0.94f, Neck = 0.80f, Ears = 0.9f },
            new Visage { Jaw = 1.00f, Chin = 1.05f, Nose = 1.02f, NoseWide = 0.88f, Hook = 0.2f, Cheek = 1.16f, Hollow = 0.75f, Brow = 0.6f, Eyes = 1.0f, Lips = 1.1f, Age = 0.3f, Long = 1.03f, Neck = 0.84f, Ears = 0.92f, Scar = 2 },
        };
        private static Visage LookOf(Person p)
        {
            var kinds = p.Woman ? women : men; int seed = p.Seed & 0x7FFFFFFF; var l = kinds[p.Look >= 0 ? p.Look % kinds.Length : seed / 3 % kinds.Length]; var rnd = new System.Random(seed / 17 % 4 * 31 + 7); float J(float v, float by) => v * (1 + by * (2 * (float)rnd.NextDouble() - 1)); l.Jaw = J(l.Jaw, 0.05f); l.Chin = J(l.Chin, 0.08f); l.Nose = J(l.Nose, 0.08f); l.NoseWide = J(l.NoseWide, 0.08f); l.Cheek = J(l.Cheek, 0.04f); l.Brow = J(l.Brow, 0.12f); l.Eyes = J(l.Eyes, 0.04f); l.Lips = J(l.Lips, 0.12f); l.Long = J(l.Long, 0.015f);
            if (l.Scar == 0 && seed / 41 % 7 == 0) l.Scar = 1 + seed / 287 % 3; if (p.Beard && !p.Woman && p.Look < 0) l.Age = Math.Max(l.Age, 0.45f); if (p.Bulk > 1.3f) { l.Jaw *= 1.06f; l.Neck *= 1.15f; } if (p.Face == Face.Orc) { l.Jaw *= 1.28f; l.Brow = 1.9f; l.NoseWide = 1.7f; l.Nose = 0.85f; l.Cheek = 1.2f; l.Chin = 1.25f; l.Neck = 1.4f; l.Eyes = 0.85f; } if (p.Face == Face.Goblin) { l.Jaw = 0.86f; l.Nose = 1.9f; l.Hook = 1.2f; l.NoseWide = 1.25f; l.Brow = 1.5f; l.Hollow = 1; l.Eyes = 1.25f; l.Chin = 1.2f; } return l;
        }

        private static float Bump(Vector3 p, Vector3 at, Vector3 r) { float x = (p.x - at.x) / r.x, y = (p.y - at.y) / r.y, z = (p.z - at.z) / r.z; return (float)Math.Exp(-(x * x + y * y + z * z)); }

        /// <summary>The bare head and neck. glow: eyes that shine instead of seeing.</summary>
        private static void HeadOf(Statue s, Kit kit, Person p, int skin, int glow)
        {
            if (p.Job == null && PeOf(p) is PeMien mien && PeHead(s, kit, p, mien)) return; // enemies: CreaturesPeopleNet.cs
            if (glow < 0 && FaceOf(s, kit, p, out int face)) { if (p.Hat != Hat.Great) HairPiece(s, kit, p, face); if (p.Beard && !p.Woman && p.Hat != Hat.Great) BeardPiece(s, kit, p, face); return; } var l = LookOf(p); if (p.Hide == Stuff.Skin && p.Face == Face.Man && !p.Glow && !p.Undead) skin = kit.Of(Stuff.Skin, p.Skin, 1, 0, (p.Woman ? 4 : 2) + 0.95f * l.Age); /* the shader knows a face by its size, and paints the lips by these measures */ bool painted = p.Hide == Stuff.Skin && p.Face == Face.Man && !p.Glow && !p.Undead; if (painted) { var q = kit.Slots[skin]; q.Tone = new Color32((byte)Mathf.Clamp(26.5f * (0.72f + 0.28f * l.Jaw) * 5, 0, 255), (byte)Mathf.Clamp(l.Lips * 125, 0, 255), (byte)Mathf.Clamp((l.Long - 0.5f) * 250, 0, 255), 255); q.Lie = 0; kit.Slots[skin] = q; } bool wild = p.Face == Face.Orc || p.Face == Face.Goblin, open = p.Hat != Hat.Great; float age = l.Age, j = l.Jaw, yl = l.Long; var f = s.Add(skin, open ? 0.0024f : 0.006f); f.Dear = true; f.Head = true; f.Salt = p.Woman ? 2 : 1; var L = f.Lumps; Vector3 Y(float x, float y, float z) => P(x, y * yl, z); void Both(Func<float, Lump> make) { L.Add(make(-1)); L.Add(make(1)); }
            // skull, forehead, the hollow of the temples
            L.Add(Ball(Y(0, 34, -8), R3(73, 81, 93), Head)); L.Add(Ball(Y(0, 40, 40), R3(58, 48, 46), Head, 0.016f)); L.Add(Ball(Y(0, -30, 30), R3(54, 58, 52), Head, 0.018f)); Both(m => Cut(Ball(Y(m * 84, 14, 50), R3(16, 26, 26), Head), 0.012f));
            // mid-face, cheekbones, the hollow under them, jaw and chin
            L.Add(Ball(Y(0, -34, 62), R3(36, 34, 28), Head, 0.014f)); Both(m => Cone(Y(m * 34, -20, 72), Y(m * 60 * l.Cheek, -10, 28), 15 * Mm, 9 * Mm, Head, 0.018f)); Both(m => Ball(Y(m * 44, -21, 66), R3(17, 12, 15), Head, 0.012f)); Both(m => Ball(Y(m * 38 * (0.5f + 0.5f * j), -50, 54), R3(20, 26, 24) * (1.10f - 0.16f * l.Hollow), Head, 0.020f)); Both(m => Cone(Y(m * 54 * j, -22, 20), Y(m * 48 * j, -62, 28), 12 * Mm, 13 * Mm, Jaw, 0.018f)); if (l.Hollow > 0.35f) Both(m => Cut(Ball(Y(m * 70, -48, 58), R3(14, 20, 20) * (0.55f + 0.45f * l.Hollow), Head), 0.022f));
            Both(m => Cone(Y(m * 56 * j, -18, 4), Y(m * 50 * j, -64, 16), 13 * Mm, 12 * Mm, Jaw, 0.012f)); Both(m => Cone(Y(m * 50 * j, -64, 16), Y(m * 15 * j, -103, 76), 12.5f * Mm, 12 * Mm, Jaw, 0.012f)); L.Add(Ball(Y(0, -104, 79), R3(20 * j, 13, 14) * l.Chin, Jaw, 0.010f)); if (!p.Woman) Both(m => Ball(Y(m * 9, -107, 88), R3(9, 8, 6) * l.Chin, Jaw, 0.006f)); L.Add(Ball(Y(0, -78, 44), R3(42 * j, 30, 42), Jaw, 0.016f)); L.Add(Ball(Y(0, -68, 73), R3(31, 24, 19), Head, 0.014f));
            // the brow over deep sockets
            float br = l.Brow; Both(m => Cone(Y(m * 9, 15, 88), Y(m * 38, 20, 79), 7.5f * Mm * (0.55f + 0.45f * br), 7 * Mm * (0.55f + 0.45f * br), Head, 0.009f)); Both(m => Cone(Y(m * 38, 20, 79), Y(m * 58, 11, 58), 7 * Mm * (0.6f + 0.4f * br), 5.5f * Mm, Head, 0.009f)); if (br > 0.7f) L.Add(Ball(Y(0, 13, 91), R3(11, 8, 6) * br, Head, 0.008f));
            Both(m => Cut(Ball(Y(m * 33, 0.5f, 95), R3(20, 13.5f, 18), Head), 0.0080f)); Both(m => Cut(Ball(Y(m * 19, 5, 91), R3(6.5f, 9, 9), Head), 0.006f)); Both(m => Cut(Cone(Y(m * 20, -14, 94), Y(m * 40, -21, 88), (1.2f + 1.4f * age) * Mm, (0.8f + age) * Mm, Head), 0.007f)); // beside the nose, the trough under the eye
            // eyes: a lid all round each ball, then the slit; the upper lid casts its fold
            float e = 12.7f * l.Eyes; Vector3 eye = Y(32, -1, 73.4f); float slit = (wild ? 5.8f : glow >= 0 ? 5.6f : p.Woman ? 5.3f : 5.0f - 0.9f * age) * l.Eyes; if (open)
            {
                Both(m => Ball(M(eye, m), Vector3.one * (e + 2.3f) * Mm, Head, 0.0022f)); Both(m => Cone(M(eye, m) + R3(-m * 14, 9.5f, 9), M(eye, m) + R3(m * 15, 7.5f, 5), 2.6f * Mm, 3.0f * Mm, Head, 0.005f)); if (age > 0.4f) Both(m => Ball(M(eye, m) + R3(m * 1, -13, 8), R3(13, 5, 6), Head, 0.004f)); // bags
                Both(m => Cut(Cone(M(eye, m) + R3(-m * 6.5f, -0.5f, 13), M(eye, m) + R3(m * 6.0f, 0.5f, 12), slit * Mm, slit * Mm * 0.95f, Head), 0.0010f)); Both(m => Cut(Cone(M(eye, m) + R3(-m * 13.8f, -1.8f, 12), M(eye, m) + R3(m * 13.6f, 0.8f, 9), 1.5f * Mm, 1.2f * Mm, Head), 0.0022f)); Both(m => Cut(Cone(M(eye, m) + R3(-m * 11, 7.2f, 14.5f), M(eye, m) + R3(m * 13, 6.4f, 10.5f), 0.7f * Mm, 0.7f * Mm, Head), 0.0018f));
            }
            // nose: bridge, back, tip, wings, nostrils
            float n = l.Nose, nw = l.NoseWide, tip = 99 + 14 * n, low = -40 - 3 * n - (wild && n > 1.4f ? 6 : 0), bend = l.Broken ? 2.5f : 0; L.Add(Cone(Y(0, 8, 84), Y(bend, -16, 92 + 9 * n + 5 * l.Hook), 6.2f * Mm * nw, 6.6f * Mm * nw, Head, 0.006f)); L.Add(Cone(Y(bend, -16, 92 + 9 * n + 5 * l.Hook), Y(0, low + 3, tip - 5), 6.4f * Mm * nw, 7.4f * Mm * nw, Head, 0.004f)); L.Add(Ball(Y(0, low, tip - 4), R3(8.6f * nw, 7.6f, 8.2f), Head, 0.004f)); Both(m => Cone(Y(m * 7, -10, 82), Y(m * 11 * nw, -36, 88), 5 * Mm, 6 * Mm, Head, 0.008f)); Both(m => Ball(Y(m * 13.2f * nw, low - 1, 93 + 2 * n), R3(6 * nw, 6.4f, 8.6f), Head, 0.0032f)); L.Add(Cone(Y(0, low - 4, tip - 9), Y(0, low - 9, 88), 3.4f * Mm, 5 * Mm, Head, 0.006f));
            if (open) Both(m => Cut(Cone(Y(m * 7.6f * nw, low - 10, 95 + 3 * n), Y(m * 7.8f * nw, low - 1.5f, 95 + 3 * n), 3.0f * Mm, 2.4f * Mm, Head), 0.0018f)); if (open) Both(m => Cut(Cone(Y(m * 20.5f * nw, low + 4, 92), Y(m * 19.5f * nw, low - 6, 91), 1.1f * Mm, 1.1f * Mm, Head), 0.0028f));
            float lip = l.Lips, wide = 26.5f * (0.72f + 0.28f * j); if (open)
            {
                float Z(float x) => 95.2f - 10.5f * (x / 26.5f) * (x / 26.5f); foreach (float m in new[] { -1f, 1 })
                {
                    for (int i = 0; i < 4; i++) { float x0 = wide * i / 4, x1 = wide * (i + 1) / 4, u0 = i / 4f, u1 = (i + 1) / 4f; float Top(float u) => -66.6f + (u < 0.3f ? 0.6f * u / 0.3f : 0.6f) - 1.9f * u * u; L.Add(Cone(Y(m * x0, Top(u0), Z(x0) - 1.6f), Y(m * x1, Top(u1), Z(x1) - 1.6f), 2.6f * Mm * lip * (1.02f - 0.62f * u0 * u0), 2.6f * Mm * lip * (1.02f - 0.62f * u1 * u1), Head, 0.0040f)); L.Add(Cone(Y(m * x0, -74.0f + 3.9f * u0 * u0, Z(x0) - 2.4f), Y(m * x1, -74.0f + 3.9f * u1 * u1, Z(x1) - 2.4f), 3.5f * Mm * lip * (1.02f - 0.68f * u0 * u0), 3.5f * Mm * lip * (1.02f - 0.68f * u1 * u1), Jaw, 0.0040f)); L.Add(Cut(Cone(Y(m * x0, -70.1f + 0.6f * u0 * u0, Z(x0) + 1.2f), Y(m * x1, -70.1f + 0.6f * u1 * u1, Z(x1) + 1.0f), 1.0f * Mm, 0.9f * Mm, Head), 0.0016f)); }
                    L.Add(Ball(Y(m * (wide + 6), -72, 74), R3(8, 9, 8), Head, 0.010f));
                }
                L.Add(Cut(Cone(Y(0, low - 12, 100), Y(0, -60, 103), 2.4f * Mm, 2.8f * Mm, Head), 0.005f)); L.Add(Cut(Cone(Y(-13, -85.5f, 98), Y(13, -85.5f, 98), 3.4f * Mm, 3.4f * Mm, Jaw), 0.008f)); // the furrow above, the dip below
                Both(m => Cut(Cone(Y(m * 20 * nw, -42, 95), Y(m * (wide + 9), -66, 86), (0.6f + 1.0f * age) * Mm, (0.3f + 0.5f * age) * Mm, Head), 0.0050f + 0.0035f * age)); Both(m => Ball(Y(m * 34, -45, 80), R3(9, 14, 8) * (0.8f + 0.35f * age), Head, 0.012f)); if (age > 0.3f) for (int i = 0; i < 3; i++) { float h = 36 + 12 * i; L.Add(Cut(Cone(Y(-30 + 3 * i, h, 88.5f - 2.4f * i), Y(30 - 5 * i, h + 1, 88.5f - 2.4f * i), 0.5f * Mm, 0.5f * Mm, Head), 0.0032f)); } // from the nose to the corners
            }
            f.Ready(); s.Crooked = new System.Random(p.Seed * 3 + 11).Next(1, 9999); float Front0(float x, float y) { float z = 125; while (z > 40 && f.Far(Y(x, y, z)) > 0) z -= 1; for (int i = 0; i < 6; i++) z += f.Far(Y(x, y, z)) > 0 ? -1f / (1 << i + 1) : 1f / (1 << i + 1); return z; } // where the skin is, seen from in front
            if (open && !painted) { int gap = kit.Of(Stuff.Flesh, Read.Plain(0x3A1512), 1, 0, 1, true); s.Loft(gap, Curve(14, t => { float u = 2 * t - 1, x = u * wide * 0.97f, y = -70.1f - 1.5f * u * u; return Y(x, y, Front0(x, y) - 0.25f); }), t => new Vector2(0.85f, 0.75f) * Mm * (0.30f + 0.80f * (float)Math.Sin(t * Math.PI)), Statue.Circle6, Vector3.up, One(Head), false); }
            // ears
            bool bare = p.Hat != Hat.Hood && p.Hat != Hat.Cowl && p.Hat != Hat.Great && p.Hat != Hat.Nemes; if (p.Pointed || wild) { bool g = p.Face == Face.Goblin; Both(m => Cone(Y(m * 70, -6, -4), Y(m * (g ? 190 : 118), g ? 26 : 52, -46), 22 * Mm, 4 * Mm, Head, 0.006f, -1, 0.42f, V(0.3f * m, 0, 1))); Both(m => Cut(Cone(Y(m * 80, -4, 4), Y(m * (g ? 160 : 104), g ? 18 : 34, -28), 11 * Mm, 2 * Mm, Head), 0.004f)); }
            else if (bare) { float q = l.Ears; foreach (float m in new[] { -1f, 1 }) { float x = m; var t = Turn.Yaw(m * -0.55f) * Turn.Nod(-0.18f); Vector3 o = Y(m * 77, -9, -8); L.Add(Ball(o + t * R3(0, 5, 0), R3(4.2f, 25, 16.5f) * q, Head, 0.004f, t)); L.Add(Ball(o + t * R3(0, -21 * q, 4), R3(4, 8, 7), Head, 0.004f, t)); L.Add(Cut(Ball(o + t * R3(m * 5.5f, 5, 1), R3(4.2f, 18, 10.5f) * q, Head, 0, t), 0.0035f)); L.Add(Cone(o + t * R3(m * 1.5f, 13, -3), o + t * R3(m * 1.5f, -7, 3), 2.2f * Mm, 2.6f * Mm, Head, 0.004f)); L.Add(Cut(Ball(o + t * R3(m * 4, -4, 7), R3(5, 6, 4.5f), Head, 0, t), 0.003f)); s.Loft(skin, Curve(16, u => { double a = 2.5 - 4.6 * u; return o + t * R3(x * 3.2f, 5 + 22.5f * q * (float)Math.Sin(a), 14 * q * (float)Math.Cos(a)); }), u => Vector2.one * 2.5f * Mm * (0.7f + 0.5f * Mathf.Sin(u * 3.1f)), Statue.Circle8, Vector3.right, One(Head), false, 128, 0, 190); } }
            // the neck: its cords, the apple, the pit between the collarbones
            float w = l.Neck * (0.72f + 0.28f * p.Bulk); L.Add(Cone(Y(0, -62, -10), P(0, -200, -22), 47 * Mm * w, 52 * Mm * w, Neck, 0.014f, Neck)); Both(m => Cone(Y(m * 56, -42, -14), P(m * 13, -196, 28), 10 * Mm * w, 8 * Mm * w, Neck, 0.010f)); Both(m => Cone(Y(m * 20, -58, -46), P(m * 50 * w, -200, -40), 19 * Mm * w, 24 * Mm * w, Neck, 0.02f, Chest)); if (!p.Woman) L.Add(Ball(P(0, -146, 30 * w + 6), R3(8, 11, 10), Neck, 0.007f)); L.Add(Cone(P(0, -120, 22 * w), P(0, -196, 18 * w), 22 * Mm * w, 24 * Mm * w, Neck, 0.012f));

            // where the blood shows: lips, the nose's tip and wings, cheeks, ears, lids
            f.Blush = q => { float x = Math.Abs(q.x) / Mm, y = (q.y - EyeLine) / Mm / yl, z = q.z / Mm; float inside = 0; if (open && z > 74) { float u = x / (wide + 0.5f); if (u < 1) { float top = -69.8f + (6.3f - 1.2f * (float)Math.Exp(-x * x / 12)) * lip * (float)Math.Sqrt(1 - u * u) * (1 - 0.22f * u), under = -70.2f - 9.2f * lip * (float)Math.Pow(1 - u * u, 0.55); float d = Math.Min(top - y, y - under); inside = Mathf.Clamp01(d / 2.0f + 0.4f); } } var c = V(Math.Abs(q.x), q.y, q.z); float red = 0.40f * Bump(c, Y(4, low, tip), R3(15, 11, 14)) + 0.24f * Bump(c, Y(42, -30, 72), R3(20, 17, 22)) + 0.34f * Bump(c, Y(78, -4, -8), R3(16, 34, 24)) + 0.26f * Bump(c, Y(32, -5, 86), R3(17, 9, 9)) + 0.12f * Bump(c, Y(0, -104, 90), R3(18, 14, 14)); return Math.Max(red, painted ? 0 : inside * (p.Woman ? 0.74f : 0.60f)); };

            if (open && painted && l.Scar > 0)
            {
                // an old cut: a pale ridge with a red seam, hopping over the eye
                float m = (p.Seed & 1) == 0 ? 1 : -1; var line = l.Scar == 1 ? new[] { new Vector2(20, 40), new Vector2(27, 22), new Vector2(33, 9), new Vector2(38, -20), new Vector2(41, -36), new Vector2(47, -50) } : l.Scar == 2 ? new[] { new Vector2(18, -22), new Vector2(34, -27), new Vector2(48, -24), new Vector2(60, -30) } : new[] { new Vector2(14, -60), new Vector2(17, -74), new Vector2(15, -88), new Vector2(20, -99) }; int pale = kit.Of(Stuff.Skin, p.Skin, 1.12f), seam = kit.Of(Stuff.Skin, new Swatch { Color = new Color32((byte)Math.Min(255, p.Skin.Color.r * 0.86f), (byte)(p.Skin.Color.g * 0.56f), (byte)(p.Skin.Color.b * 0.54f), 255), Count = 1 });
                Vector3 At(float t, float o) { float k = t * (line.Length - 1); int i = Math.Min(line.Length - 2, (int)k); var q = Vector2.Lerp(line[i], line[i + 1], k - i); float x = m * (q.x + 0.8f * (float)Math.Sin(t * 23)); return Y(x, q.y, Front0(x, q.y) + o); } void Cut(float from, float to) { s.Loft(pale, Curve(9, t => At(Mathf.Lerp(from, to, t), -0.1f)), t => new Vector2(2.1f, 0.7f) * Mm * (0.35f + 0.75f * (float)Math.Sin(t * Math.PI)), Statue.Circle6, Vector3.right, One(Head), false); s.Loft(seam, Curve(9, t => At(Mathf.Lerp(from, to, t), 0.45f)), t => new Vector2(0.7f, 0.35f) * Mm * (0.3f + 0.8f * (float)Math.Sin(t * Math.PI)), Statue.Circle6, Vector3.right, One(Head), false); } if (l.Scar == 1) { Cut(0, 0.36f); Cut(0.62f, 1); } else Cut(0, 1);
            }
            if (!open) return; Eyes(s, kit, p, eye, e * Mm, glow, slit); Brows(s, kit, p, l, Y, Front0);
        }

        /// <summary>No face has two halves alike: a brow, a corner of the mouth, the nose and the chin stand a little off.</summary>
        internal static Vector3 Askew(Vector3 v, int seed)
        {
            float x = v.x / Mm, y = (v.y - EyeLine) / Mm, z = v.z / Mm; if (y < -150 || y > 110 || z < 0) return v; var rnd = new System.Random(seed); float J() => 2 * (float)rnd.NextDouble() - 1; float Big() { float j = J(); return j + Math.Sign(j) * 0.5f; } float side = Mathf.Clamp(x / 14, -1, 1), front = Mathf.Clamp01(z / 45), dx = 0, dy = 0; dy += Big() * 1.3f * side * Hill(y, 20, 13) + Big() * 0.6f * side * Hill(y, -72, 14) + Big() * 0.55f * side * Hill(y, 0, 13); dx += Big() * 1.5f * Hill(y, -42, 22) * Hill(x, 0, 24) + Big() * 2.0f * Hill(y, -100, 30) + J() * 1.2f * Hill(y, -72, 12) * Hill(x, 0, 40); return new Vector3(v.x + dx * front * Mm, v.y + dy * front * Mm, v.z);
        }
        private static float Hill(float v, float at, float wide) { float n = (v - at) / wide; return (float)Math.Exp(-n * n); }

        private static void Eyes(Statue s, Kit kit, Person p, Vector3 eye, float r, int glow, float slit)
        {
            int white = glow >= 0 ? glow : kit.Of(Stuff.Eye, Read.Plain(0xC9C0B4), 1, 0, 1, true), iris = glow >= 0 ? glow : kit.Of(Stuff.Eye, Read.Plain(irises[(p.Seed >> 2 & 0xFFFF) % irises.Length]), 1, 0, 1, true), pupil = glow >= 0 ? glow : kit.Of(Stuff.Eye, Read.Plain(0x050404), 1, 0, 1, true), lash = kit.Of(Stuff.Hair, Read.Plain(0x120D0A), 1, 0, 1, true), pink = kit.Of(Stuff.Flesh, Read.Plain(0xB06A5C), 1, 0, 1, true);
            foreach (float m in new[] { -1f, 1 })
            {
                float x = m; var c = M(eye, m); s.Loft(white, Curve(14, t => c + V(0, r * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle(20), Vector3.right, One(Head), false); if (glow >= 0) continue;
                // the iris, darker at its rim, a touch turned out; its upper edge under the lid
                Vector3 On(double a, double d, float o) { double sx = Math.Sin(d) * Math.Cos(a) + x * 0.02, sy = Math.Sin(d) * Math.Sin(a) - 0.02; return c + V((float)sx, (float)sy, (float)Math.Sqrt(Math.Max(0, 1 - sx * sx - sy * sy))) * (r + o); }
                s.Sheet(iris, 22, 4, (u, v) => On(u * Tau, 0.16 + 0.34 * v, 0.00022f + 0.00010f * (1 - v)), (u, v) => (Head, Head, 0), (u, v) => v > 0.85f ? 0.05f : 0.55f + 0.45f * Sn(u * 44) * Sn(u * 17 + 1) * (1 - v * 0.5f)); s.Sheet(pupil, 14, 1, (u, v) => On(u * Tau, 0.185 * v, 0.00036f), (u, v) => (Head, Head, 0));
                s.Loft(lash, Curve(9, t => { float u = 2 * t - 1; return c + V(x * u * 13.2f * Mm, (slit * 0.93f * (1 - u * u) + 0.6f + 0.6f * u) * Mm, (float)Math.Sqrt(Math.Max(0, 1 - 0.80f * u * u)) * (r + 2.4f * Mm)); }), t => new Vector2(p.Woman ? 1.1f : 0.65f, 0.9f) * Mm * (0.35f + 0.8f * (float)Math.Sin(t * Math.PI)), Statue.Circle6, Vector3.up, One(Head), false); // the lashes' shadowed edge
                s.Loft(pink, Curve(3, t => c + V(-x * (12.2f + 1.6f * t) * Mm, -0.9f * Mm, r * (0.62f - 0.10f * t))), t => Vector2.one * 1.5f * Mm * (1.1f - 0.5f * t), Statue.Circle6, Vector3.up, One(Head), false);
            }
        }

        private static void Brows(Statue s, Kit kit, Person p, Visage l, Func<float, float, float, Vector3> Y, Func<float, float, float> skin)
        {
            if (p.Face == Face.Orc) return; var tone = p.Hair.Any && !(Read.Light(p.Hair.Color) > 0.75f && l.Age < 0.5f) ? p.Hair : Read.Plain(0x3A2A1A); int hair = kit.Of(Stuff.Hair, tone, 0.62f), under = kit.Of(Stuff.Hair, tone, 0.50f); var rnd = new System.Random(p.Seed + 5); float thin = p.Woman ? 0.62f : 1;
            foreach (float m in new[] { -1f, 1 })
            {
                float q = m; Vector3 On(float t, float up, float o) { float x = q * (10 + 37 * t), y = 12.6f + 6.4f * (float)Math.Sin(t * 2.4f) - 5.5f * t * t - 1.9f * (1 - t) * (1 - t) * (1 - t) + (p.Woman ? 1.6f : 0) + up; return Y(x, y, skin(x, y) + o); } s.Loft(under, Curve(8, t => On(t, 0, 0)), t => new Vector2(4.6f * thin * (1.0f - 0.70f * t * t), 0.62f) * Mm, Statue.Circle6, Vector3.up, One(Head), false);
                for (int i = 0; i < 110; i++) { float t = (i + (float)rnd.NextDouble()) / 114, up = ((float)rnd.NextDouble() * 9.6f - 5.0f) * thin * (1 - 0.6f * t); var a = On(t, up - 1, 0.4f); var b = On(Math.Min(1, t + 0.11f), up * 0.5f + 1.8f * (1 - 1.5f * t), 1.0f); s.Loft(hair, new[] { a, Vector3.Lerp(a, b, 0.5f) + R3(0, 0.3f, 0.7f), b }, u => new Vector2(0.70f, 0.55f) * Mm * (1.05f - 0.75f * u), Statue.Edge4, Vector3.up, One(Head), false); }
            }
        }

        // ---- hair, lock by lock

        /// <summary>A lock grows from a place on the skull: it follows its way, sinks with its weight and never enters the head. at in millimetres.</summary>
        private static void Lock(Statue s, int slot, Vector3 at, Vector3 way, float len, float wide, float sink, float lift, float curl, int seed, int root, int end, float cling = 0, byte shade = 255)
        {
            int n = len < 45 ? 4 : len < 120 ? 7 : 10; var line = new List<Vector3>(n + 1); var p = at; var d = way.normalized; float step = len / n; for (int i = 0; i <= n; i++) { line.Add(P(p.x, p.y, p.z)); d = (d + new Vector3(0, -sink * 9 / n, 0) + new Vector3((float)Math.Sin(i * 9.9 / n + seed), 0, (float)Math.Cos(i * 11.7 / n + seed * 2)) * (curl * 9 / n)).normalized; p += d * step; Clear(ref p, ref d, lift * (0.6f + 0.4f * i / n)); if (cling > 0 && p.y > -30) { var o = p - new Vector3(0, 34, -8); var q = new Vector3(74 + lift, 82 + lift, 94 + lift); float k = (float)Math.Sqrt(o.x * o.x / (q.x * q.x) + o.y * o.y / (q.y * q.y) + o.z * o.z / (q.z * q.z)); if (k > 1) { var on = new Vector3(0, 34, -8) + o / k; p = Vector3.Lerp(p, on, cling); var v = new Vector3(o.x / (q.x * q.x), o.y / (q.y * q.y), o.z / (q.z * q.z)).normalized; d = (d - v * (Vector3.Dot(d, v) * cling)).normalized; } } }
s.Hairs(slot, line, wide * 1.15f * Mm, P(0, 20, -8), t => (root, end, Mathf.Clamp01(t * 1.6f - 0.5f)), seed * 7 + (int)Math.Abs(at.x * 3 + at.y), shade);
        }
        private static void Clear(ref Vector3 p, ref Vector3 d, float lift)
        {
            void Ball(Vector3 c, Vector3 r, ref Vector3 q, ref Vector3 v) { var o = q - c; float k = (float)Math.Sqrt(o.x * o.x / (r.x * r.x) + o.y * o.y / (r.y * r.y) + o.z * o.z / (r.z * r.z)); if (k >= 1 || k < 1e-4f) return; q = c + o / k; var n = new Vector3(o.x / (r.x * r.x), o.y / (r.y * r.y), o.z / (r.z * r.z)).normalized; float into = Vector3.Dot(v, n); if (into < 0) v = (v - n * into).normalized; }
            Ball(new Vector3(0, 34, -8), new Vector3(75 + lift, 83 + lift, 95 + lift), ref p, ref d); Ball(new Vector3(0, -40, 20), new Vector3(60 + lift, 60, 60 + lift), ref p, ref d); Ball(new Vector3(0, -150, -22), new Vector3(50 + lift, 90, 52 + lift), ref p, ref d); Ball(new Vector3(0, -262, -20), new Vector3(200, 62 + lift, 92 + lift), ref p, ref d);
        }
        /// <summary>Styles: 0 cropped, 1 swept back, 2 tousled with a fringe, 3 long and loose, 4 tied behind, 5 a braid, 6 thinning at the crown.</summary>
        private static void Tresses(Statue s, Kit kit, Person p)
        {
            var rnd = new System.Random(p.Seed * 7 + 1); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); int hair = kit.Of(Stuff.Hair, p.Hair, 0.95f), deep = kit.Of(Stuff.Hair, p.Hair, 0.62f), light = kit.Of(Stuff.Hair, p.Hair, 1.18f); int style = p.Style >= 0 ? p.Style : p.Woman ? new[] { 3, 4, 5, 3 }[(p.Seed >> 3 & 3)] : p.LongHair ? new[] { 3, 4 }[p.Seed >> 3 & 1] : LookOf(p).Age > 0.5f ? new[] { 6, 1, 3, 0, 4 }[(p.Seed >> 3 & 0xFF) % 5] : new[] { 0, 2, 1, 4, 2, 0, 3 }[(p.Seed >> 3 & 0xFF) % 7]; bool under = p.Hat != Hat.None && p.Hat != Hat.Band && p.Hat != Hat.Crown;
            // the scalp's shade under the locks, back from the hairline
            var cap = s.Add(deep, 0.0042f); cap.Dear = true; float thick = style == 0 ? 3.5f : 5; cap.Lumps.Add(Ball(P(0, 34, -8), R3(73 + thick, 81 + thick, 93 + thick), Head)); if (style == 6) cap.Lumps.Add(Cut(Ball(P(0, 112, 20), R3(58, 70, 84), Head), 0.006f)); cap.Lumps.Add(Cut(Ball(P(0, 0, 100), R3(66, 74, 62), Head), 0.006f)); cap.Lumps.Add(Cut(Box(P(0, -86, 40), R3(120, 60, 62), 0.004f, Head), 0.008f)); foreach (float m in new[] { -1f, 1 }) cap.Lumps.Add(Cut(Ball(P(m * 78, -12, 2), R3(20, 26, 21), Head), 0.004f)); cap.Lumps.Add(Cut(Box(P(0, -130, -40), R3(120, 62, 120), 0.004f, Head), 0.006f)); cap.Shy = true;
            Vector3 Root(double a, double h, float o) { double c = Math.Cos(h); return new Vector3((float)(Math.Sin(a) * c) * (74 + o), 34 + (float)Math.Sin(h) * (82 + o), -8 + (float)(Math.Cos(a) * c) * (94 + o)); } int Pick() => rnd.Next(5) switch { 0 => deep, 1 => light, _ => hair };
            if (!under)
            {
                bool crop = style == 0 || style == 6; int rows = crop ? 14 : style == 3 ? 9 : 10; for (int k = 0; k < rows; k++) { double h = 1.50 - k * (crop ? 0.128 : style == 3 ? 0.19 : 0.17); int n = crop ? 10 + 5 * k : 9 + 4 * k; for (int i = 0; i < n; i++)
                {
                    double a = (i + 0.5 * (k & 1) + 0.35 * rnd.NextDouble()) * Tau / n; double front = Math.Cos(a), aside = Math.Abs(Math.Sin(a)); double line0 = 0.66 + 0.10 * aside + 0.05 * Math.Sin(a * 7); if (front > 0.30 && h < line0) continue; if (aside > 0.70 && front > -0.50 && h < 0.14) continue; bool edge = front > 0.24 && h < line0 + 0.17; if (style == 6 && (h > 0.62 || front > 0.25)) continue; var at = Root(a, h, 1); Vector3 o = (at - new Vector3(0, 34, -8)).normalized, fall = new Vector3(o.x * 0.5f, -1, o.z * 0.35f); int seed = rnd.Next(99);
                    switch (style)
                    {
                        case 0: case 6: Lock(s, Pick(), at, h > 0.70 ? new Vector3(0.55f + o.x * 0.5f, 0.25f, front > 0 ? 0.55f : -0.8f) : fall, edge ? R(16, 24) : R(24, 36), R(9, 13), 0.10f, 3.0f + R(0, 2.5f), 0.12f, seed, Head, Head, 0.75f); break;
                        case 1: Lock(s, Pick(), at, new Vector3(o.x * 0.35f, 0.05f, -1), R(70, 105), edge ? R(8, 12) : R(12, 18), 0.09f, R(4, 9), 0.05f, seed, Head, Head, 0.85f); break;
                        case 2: Lock(s, Pick(), at, front > 0.15 ? new Vector3(0.75f + o.x * 0.4f, 0, 0.8f) : fall, R(50, 82), R(10, 16), 0.15f, R(5, 11), 0.15f, seed, Head, Head, 0.66f); break;
                        case 3: Lock(s, Pick(), at, new Vector3(Math.Sign(at.x + 0.01f) * (0.8f + Math.Abs(o.x)), -0.2f, front > 0 ? -0.5f : -0.25f), R(190, 275), R(14, 21), 0.34f, R(5, 11), 0.06f, seed, Head, Neck, 0.78f); break;
                        default: { var knot = new Vector3(0, 28, -106); Lock(s, Pick(), at, (knot - at).normalized, (knot - at).magnitude * 1.12f, edge ? R(8, 12) : R(12, 17), 0, R(3, 6.5f), 0.015f, seed, Head, Head, 0.94f); break; }
                    }
                } }
                if (style == 4 || style == 5) { int ring = kit.Of(Stuff.Leather, p.Belt.Any ? p.Belt : Read.Plain(0x5A3A20)); s.Loft(ring, new[] { P(0, 30, -104), P(0, 27, -120) }, t => Vector2.one * 12 * Mm, Statue.Circle10, Vector3.right, One(Head), false); }
                if (style == 4) for (int i = 0; i < 34; i++) { double a = i * 2.4; Lock(s, Pick(), new Vector3((float)Math.Sin(a) * 6, 27 + (float)Math.Cos(a) * 6, -114), new Vector3((float)Math.Sin(a) * 0.35f, 0.25f + 0.2f * (float)Math.Cos(a), -1), R(130, 195), R(11, 16), 0.34f, R(5, 14), 0.05f, rnd.Next(99), Head, Hood); }
                if (style == 5) for (int i = 0; i < 3; i++) { int q = i; s.Loft(i == 1 ? light : hair, Curve(26, t => { double a = t * 21 + q * Tau / 3; var c = P(0, 27 - 190 * t, -116 - 16 * (float)Math.Sin(t * 2.6f)); return c + R3((float)Math.Sin(a) * 9 * (1.1f - 0.5f * t), 0, (float)Math.Sin(a * 2) * 4.5f); }), t => new Vector2(9.5f, 7) * Mm * (1.05f - 0.55f * t), Statue.Circle8, Vector3.right, t => (Head, Hood, Mathf.Clamp01(t * 1.5f - 0.3f)), false); }
            }
            else if (p.Hat != Hat.Great) { int n = p.Woman || p.LongHair ? 44 : 40; for (int i = 0; i < n; i++) { double a = (i + 0.5) / n * 4.0 - 2.0 + Math.PI; Lock(s, Pick(), Root(a, 0.02 - 0.14 * (i % 3), 0), new Vector3((float)Math.Sin(a) * 0.3f, -1, (float)Math.Cos(a) * 0.3f), p.Woman || p.LongHair ? R(170, 220) : R(38, 60), R(13, 18), 0.3f, 6, 0.08f, rnd.Next(99), Head, Neck); } }
        }
        /// <summary>What a hood lets one see: locks at the temples and a few strands on the brow.</summary>
        private static void Fringe(Statue s, Kit kit, Person p)
        {
            var rnd = new System.Random(p.Seed * 5 + 3); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); int hair = kit.Of(Stuff.Hair, p.Hair, 0.95f), deep = kit.Of(Stuff.Hair, p.Hair, 0.62f); bool longer = p.Woman || p.LongHair || (p.Seed >> 4 & 1) == 0;
            foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 26; i++) { float t = i / 25f; var at = new Vector3(m * R(62, 73), 58 - 62 * t + R(-4, 4), 30 + 14 * (1 - t) + R(-9, 8)); Lock(s, i % 3 == 0 ? deep : hair, at, new Vector3(m * -0.10f, -1, 0.30f), longer ? R(75, 125) : R(26, 46), R(6, 10), 0.22f, R(1.5f, 5), 0.10f, rnd.Next(99), Head, Head); }
            for (int i = 0; i < 24; i++) { float x = R(-44, 44); Lock(s, i % 3 == 0 ? deep : hair, new Vector3(x, 92 - Math.Abs(x) * 0.35f, 62), new Vector3(x * 0.012f + 0.25f, -0.55f, 0.6f), R(26, 44), R(5, 9), 0.18f, R(1, 4), 0.14f, rnd.Next(99), Head, Head); }
        }
        /// <summary>A beard: moustache, cheeks and chin; long with old men, dwarves and those who read.</summary>
        private static void Whiskers(Statue s, Kit kit, Person p)
        {
            var rnd = new System.Random(p.Seed * 13 + 3); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); var c = p.Hair.Any ? p.Hair : p.Trim; int hair = kit.Of(Stuff.Hair, c, 1), deep = kit.Of(Stuff.Hair, c, 0.66f), light = kit.Of(Stuff.Hair, c, 1.2f); int Pick() => rnd.Next(4) switch { 0 => deep, 1 => light, _ => hair }; int kind = p.Hat == Hat.Cone || p.High < 0.9f || p.Look == 2 ? 2 : (p.Seed >> 5 & 0xFF) % 4; float len = kind == 2 ? 135 : kind == 1 ? 62 : kind == 3 ? 34 : 24; bool goatee = kind == 3; var look = LookOf(p); float jaw = 0.12f + 0.90f * look.Jaw, out_ = 1.5f + 4 * Math.Max(0, look.Jaw - 1) * 5;
            var under = s.Add(deep, 0.0048f); under.Shy = true; under.Lumps.Add(Ball(P(0, -97, (goatee ? 72 : 56) + out_ * 0.6f), goatee ? R3(19, 17, 20) : R3(45, 21, 36), Jaw, 0.006f)); if (!goatee) foreach (float m in new[] { -1f, 1 }) { under.Lumps.Add(Cone(P(m * (62 * jaw + out_), -28, 14), P(m * (55 * jaw + out_), -68, 24), 11.5f * Mm, 15 * Mm, Jaw, 0.008f)); under.Lumps.Add(Cone(P(m * (55 * jaw + out_), -68, 24), P(m * 26 * jaw, -99, 74 + out_ * 0.6f), 15 * Mm, 15.5f * Mm, Jaw, 0.008f)); } under.Lumps.Add(Cut(Ball(P(0, -66, 98), R3(27, 17, 22), Jaw), 0.004f));
            for (int row = 0; row < 5; row++) for (int i = 0; i < 27; i++) { float a = (i - 13 + 0.5f * (row & 1)) / 13.5f, q = Math.Abs(a), x = (60 * jaw + out_) * (float)Math.Sin(a * 1.45f), z = 24 + out_ * 0.6f + 68 * (float)Math.Cos(a * 1.45f), y = -80 - 7 * row + 50 * q * q * q; if (goatee && q > 0.34f) continue; var at = new Vector3(x * (1 - 0.04f * row), y, z - 3 * row); float l = len * (1 - 0.62f * q) * R(0.85f, 1.12f) * (1 - 0.08f * row); Lock(s, Pick(), at, new Vector3(a * 0.28f, -1, 0.42f * (1 - q)), Math.Max(15, l), R(7, 11), 0.10f, R(1, 4), 0.09f, rnd.Next(99), Jaw, kind == 2 ? Chest : Jaw); }
            foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 16; i++) { float t = (i % 8) / 7f; Lock(s, Pick(), new Vector3(m * (2.0f + 14 * t), -54.5f - 3 * t - 2.5f * (i / 8), 101.5f - 6 * t), new Vector3(m * (0.9f + 0.5f * t), -0.55f - 0.5f * t, 0.12f - 0.5f * t), R(13, 20) * (kind == 2 ? 1.6f : 1), R(4.5f, 6.5f), 0.16f, R(0.5f, 2), 0.05f, rnd.Next(99), Head, Head); }
        }
    }
}
