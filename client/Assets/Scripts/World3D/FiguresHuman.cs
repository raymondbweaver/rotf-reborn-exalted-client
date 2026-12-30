using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>A weapon as it lies in the hand: its kind, and the colours of the item's picture.</summary>
    public struct Arming { public Hold Hold; public Swatch Blade, Haft, Gem; public bool Apart; } // Apart: the weapon is a model of its own (Weapons.cs)

    public enum Hat : byte { None, Hood, Cowl, Helm, Great, Crown, Cone, Brim, Band, Horned, Nemes, Samurai, Tricorn, Skull, Turban }
    public enum Face : byte { Man, Void, Skull, Dog, Cat, Bird, Lizard, Orc, Goblin, Bull, Mask, Squid, Pumpkin, None }
    public enum Dress : byte { Tunic, Robe, Plate, Bare, Rags, Bones, Rock, Bark, Fur, Suit }

    /// <summary>Everything that tells one person from another.</summary>
    public sealed class Person
    {
        public string Job; // a player's class
        internal Gear Gear; public bool Plain; /* the armour's own pieces are all there is: no collar, pads or stone of ours */
        public Hat Hat; public Face Face; public Dress Dress; public Arming Arms; public bool Cloaked, Shield, Cape, Woman, Beard, LongHair, Bald, Mask, Mantle, Quiver, Pointed, Horns, Wings, Tail, Snake, Glow, Ghost, Undead, Hunched, Heavy, Tabard, Locks, OneEye, Skinned, Robed; /* Robed: his skin's own robe, whatever armour he has */ /* Locks: snakes for hair */ public float Bulk = 1, HeadSize = 1, Belly, High = 1; public float Wide = 0.25f, Low, Stoop, Side = 0.18f, Shift = 0.6f; /* see Rig */ public int Seed, Look = -1, Style = -1; /* which face and which hair; -1: by the seed */ public Stuff Hide = Stuff.Skin;
        public int Rich = -1; /* 0 plain clothes to 3 */ public Stuff? Weave; public Swatch Gem, Skin, Hair, Cap, Top, Trim, Belt, Legs, Boots, Eye, CapeColor, Metal, Extra;
    }

    /// <summary>People: a skeleton with skin, clothes and armour in layers. Feet at 0, the crown of the head at 1, looking along +z.</summary>
    public static partial class Sculptor
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static Lump Cone(Vector3 a, Vector3 b, float ra, float rb, int bone, float k = 0.02f, int bone2 = -1, float flat = 1, Vector3? side = null) => new Lump { Kind = Lump.Kinds.Cone, A = a, B = b, Ra = ra, Rb = rb, K = k, Bone = (byte)bone, Bone2 = (byte)(bone2 < 0 ? bone : bone2), Size = V(flat, 1, 1), X = side ?? Vector3.right };
        private static Lump Ball(Vector3 a, Vector3 r, int bone, float k = 0.02f, Turn? t = null) { var o = t ?? Turn.None; return new Lump { Kind = Lump.Kinds.Ball, A = a, Size = r, K = k, Bone = (byte)bone, Bone2 = (byte)bone, X = o.X, Y = o.Y, Z = o.Z }; }
        private static Lump Box(Vector3 a, Vector3 r, float round, int bone, float k = 0.01f, Turn? t = null, float taper = 0, float bend = 0) { var o = t ?? Turn.None; return new Lump { Kind = Lump.Kinds.Box, A = a, Size = r, Round = round, K = k, Taper = taper, Deep = bend, Bone = (byte)bone, Bone2 = (byte)bone, X = o.X, Y = o.Y, Z = o.Z }; }
        private static Lump Band(Vector3 a, float rx, float rz, float high, float thick, int bone, float k = 0.004f, Turn? t = null) { var o = t ?? Turn.None; return new Lump { Kind = Lump.Kinds.Band, A = a, Size = V(rx, high, rz), Ra = thick, Round = Math.Min(high, thick) * 0.7f, K = k, Bone = (byte)bone, Bone2 = (byte)bone, X = o.X, Y = o.Y, Z = o.Z }; }
        private static Lump Skirt(Vector3 top, float high, Vector2 up, Vector2 down, float folds, float deep, int bone, int bone2, float curve = 1, float shell = 0) => new Lump { Kind = Lump.Kinds.Skirt, A = top, Size = V(up.x, high, up.y), B = V(down.x, 0, down.y), Folds = folds, Deep = deep, Taper = curve, Ra = shell, Round = 0.006f, Bone = (byte)bone, Bone2 = (byte)bone2, K = 0.01f };
        private static Lump Cut(Lump l, float k = 0.006f) { l.Op = Lump.Ops.Cut; l.K = k; return l; }
        private static Vector3 M(Vector3 v, float m) => V(v.x * m, v.y, v.z);
        private static Func<float, (int, int, float)> One(int bone) => t => (bone, bone, 0);
        private static List<Vector3> Curve(int n, Func<float, Vector3> f) { var l = new List<Vector3>(n + 1); for (int i = 0; i <= n; i++) l.Add(f(i / (float)n)); return l; }

        internal sealed class Kit { public readonly List<Slot> Slots = new List<Slot>(); public int Of(Stuff s, in Swatch w, float light = 1, float glow = 0, float size = 1, bool plain = false) { Slots.Add(new Slot { Stuff = s, Pixels = plain ? null : w.At, Dye = w.Dye, Fixed = w.Color, Light = light, Glow = glow, Size = size }); return Slots.Count - 1; } }

        public static Statue Human(Person p)
        {
            var s = new Statue(); var r = s.Rig = new Rig { Gait = p.Snake ? Gait.Naga : Gait.Human, Hold = p.Arms.Hold, Shield = p.Shield, Robe = p.Dress == Dress.Robe, Hunched = p.Hunched, Heavy = p.Heavy, Undead = p.Undead, Stride = 0.46f, Wide = p.Dress == Dress.Robe ? p.Wide * 0.15f : p.Wide, Low = p.Low, Stoop = p.Stoop, Side = p.Side, Shift = p.Heavy ? p.Shift * 0.4f : p.Shift }; var kit = new Kit(); var rnd = new System.Random(p.Seed); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            p.HeadSize *= 0.95f; float b = p.Bulk, sh = (p.Woman ? 0.90f : 1) * (0.55f + 0.45f * b) , hs = p.HeadSize, waist = p.Woman ? 0.80f : 0.93f + 0.25f * p.Belly; bool robe = p.Dress == Dress.Robe, plate = p.Dress == Dress.Plate, bare = p.Dress == Dress.Bare || p.Dress == Dress.Fur || p.Dress == Dress.Rock || p.Dress == Dress.Bark, bones = p.Dress == Dress.Bones;
            // the skeleton
            float ax = 0.118f * sh, limb = 0.8f + 0.2f * b; Vector3 arm = V(ax, 0.795f, -0.010f), elbow = arm + V(0.088f, -0.130f, -0.004f), hand = elbow + V(0.064f, -0.126f, 0.036f), thigh = V(0.056f * (0.6f + 0.4f * b), 0.505f, 0), knee = V(thigh.x + 0.008f, 0.275f, 0.014f), foot = V(thigh.x + 0.012f, 0.048f, -0.012f), neck = V(0, 0.825f, -0.010f), head = V(0, 0.862f, 0);
            r.Bone(V(0, 0.53f, 0), 0); r.Bone(V(0, 0.60f, -0.004f), Hips); r.Bone(V(0, 0.70f, -0.008f), Spine); r.Bone(neck, Chest); r.Bone(head, Neck); r.Bone(arm, Chest); r.Bone(elbow, RArm); r.Bone(hand, RFore); r.Bone(M(arm, -1), Chest); r.Bone(M(elbow, -1), LArm); r.Bone(M(hand, -1), LFore);
            r.Bone(thigh, Hips); r.Bone(knee, RThigh); r.Bone(foot, RShin); r.Bone(M(thigh, -1), Hips); r.Bone(M(knee, -1), LThigh); r.Bone(M(foot, -1), LShin); var down = (hand - elbow).normalized; bool bow = p.Arms.Hold == Hold.Bow; float fists = b > 1.25f ? 1.25f : p.Woman ? 0.90f : 1; Held((int)FistOf(p.Arms.Hold), hand, down, fists, 1, out Vector3 palm, out r.GripAlong, out r.GripAhead); r.HandDown = down; r.Bone(palm, RHand); r.Bone(bow ? M(palm, -1) : M(hand, -1) + V(-0.02f, 0.02f, 0.03f), LHand);
            r.Bone(V(0, 0.80f, -0.075f), Chest); r.Bone(V(0, 0.62f, -0.105f), Cape); r.Bone(V(0, 0.43f, -0.125f), Cape + 1); r.Bone(V(0, 0.45f, 0), Hips); r.Bone(V(0, 0.95f, -0.08f), Head); r.Bone(V(0, 0.885f, 0.015f), Head); r.Bone(M(palm, -1) + V(0, 0, -0.06f), LHand); r.Jaw = Jaw;
            r.Bone(V(0, 0.545f, 0.050f), Hips); r.Bone(V(0, 0.300f, 0.095f), Front); r.Bone(V(0, 0.545f, -0.050f), Hips); r.Bone(V(0, 0.300f, -0.100f), Back); r.Bone(V(0.070f, 0.545f, 0), Hips); r.Bone(V(-0.070f, 0.545f, 0), Hips); foreach (float m in new[] { 1f, -1 }) { int first = m > 0 ? CapeR : CapeL; r.Bone(V(m * 0.090f, 0.800f, -0.066f), Chest); r.Bone(V(m * 0.130f, 0.620f, -0.095f), first); r.Bone(V(m * 0.155f, 0.430f, -0.110f), first + 1); }
            if (p.Dress == Dress.Rock) r.LongArm = 1.14f;

            r.Acts = p.Job != null && !p.Snake && !p.Undead && !p.Ghost; // moves as a real body does

            // materials
            var hide = p.Hide; int skin = kit.Of(hide, p.Skin, 1, p.Glow ? 0.5f : 0), top = kit.Of(plate && p.Job != null ? Stuff.Scale : plate ? Stuff.Leather : p.Weave ?? (p.Dress == Dress.Tunic && (p.Rich > 0 || p.Rich < 0 && (p.Seed & 1) == 0) ? Stuff.Leather : Stuff.Cloth), plate && p.Job != null ? Read.Plain(0x83868C) : p.Top, plate ? 0.7f : 1, 0, plate && p.Job != null ? 0.22f : p.Weave == Stuff.Scale ? 0.34f : 1), trim = kit.Of(Stuff.Cloth, p.Trim), belt = kit.Of(Stuff.Leather, p.Belt, 0.9f), legs = kit.Of(p.Dress == Dress.Plate ? Stuff.Cloth : Stuff.Cloth, p.Legs, 0.75f), boots = kit.Of(Stuff.Leather, p.Boots, 0.85f), metal = kit.Of(Metal(p.Metal.Color), p.Metal), rivet = kit.Of(Warm(p.Metal.Color) ? Stuff.Steel : Stuff.Gold, Read.Plain(Warm(p.Metal.Color) ? 0xB0B4BC : 0xC79A45), 1, 0, 1, true);
            float eye = p.HeadSize;

            Heads(s, kit, p, r, skin, metal, rivet, belt);
            Body(s, kit, p, skin, top, trim, belt, legs, boots, metal, rivet, sh, b, limb, waist, arm, elbow, hand, palm, down, thigh, knee, foot);
            if (p.Cape) CapeOf(s, kit, kit.Of(Stuff.Cloth, p.CapeColor, 0.9f), sh * (plate ? 1.15f : 1), robe ? 0.60f : 0.56f, p.Seed, !plate && !p.Mantle && p.Hat != Hat.Hood && p.Hat != Hat.Cowl, p.Mantle || p.Hat == Hat.Hood || p.Hat == Hat.Cowl);
            if (p.Wings) WingsOf(s, r, kit.Of(p.Ghost ? Stuff.Feather : Stuff.Leather, p.Extra.Any ? p.Extra : p.Skin, 0.8f), kit.Of(p.Ghost ? Stuff.Feather : hide, p.Skin, 0.8f), V(0.05f, 0.76f, -0.06f), Chest, 0.62f, p.Ghost);
            if (p.Tail && !p.Snake) TailOf(s, r, kit.Of(hide, p.Skin, 0.9f), V(0, 0.52f, -0.05f), Hips, 0.42f, 0.024f);
            if (p.Snake) Coils(s, r, kit, p, hide);
            Weapons(s, kit, p, r, palm, bow ? M(palm, -1) : palm);
            if (p.Shield) ShieldOf(s, kit, p, metal, rivet, r.Joint[Off]);
            s.Slots = kit.Slots.ToArray(); s.High = 1; s.Wide = 0.5f; s.Goal = 15000 + s.Index.Count / 3; /* so much for the clay, whatever hair and rings need */ s.Fire(); if (s.Crooked != 0) for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; if (c.At.y < 0.83f || c.At.z < 0) continue; c.At = Askew(c.At, s.Crooked); s.Corners[i] = c; } if (p.Hat == Hat.Hood || p.Hat == Hat.Cowl || p.Hat == Hat.Helm || p.Hat == Hat.Horned || p.Hat == Hat.Brim || p.Hat == Hat.Cone || p.Hat == Hat.Tricorn || p.Hat == Hat.Samurai || p.Hat == Hat.Great) Overcast(s, p.Hat == Hat.Hood || p.Hat == Hat.Cowl || p.Hat == Hat.Great ? 1 : 0.6f); if (p.Face == Face.Void && p.Job != null) for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; if ((c.B0 == Head || c.B0 == Jaw) && s.Slots[c.Slot].Stuff == Stuff.Cloth && Read.Light(s.Slots[c.Slot].Fixed) < 0.06f) { c.Open = (byte)(c.Open / 8); s.Corners[i] = c; } } /* nothing to be seen but the eyes */ if (hs != 1) { if (r.Eyes < 0) Resize(s, r.Joint[Neck], hs, Neck, Head, Hood, Jaw); else Resize(s, r.Joint[Neck], hs, Neck, Head, Hood, Jaw, r.Eyes, r.Eyes + 1, r.Eyes + 2, r.Eyes + 3); } return s;
        }

        /// <summary>A hood or brim keeps the sky from the face: deep over the brow, less toward the chin.</summary>
        private static void Overcast(Statue s, float much)
        {
            for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; if (c.B0 != Head && c.B0 != Jaw || c.At.z < 0.012f || c.At.z > 0.080f || Math.Abs(c.At.x) > 0.050f) continue; var stuff = s.Slots[c.Slot].Stuff; if (stuff != Stuff.Skin && stuff != Stuff.Eye && stuff != Stuff.Flesh && stuff != Stuff.Hair && stuff < Stuff.Face) continue; float y = (c.At.y - EyeLine) / Mm, t = Mathf.Clamp01((y + 85) / 130), side = Mathf.Clamp01((Math.Abs(c.At.x) / Mm - 34) / 40); c.Open = (byte)(c.Open * (1 - much * Math.Min(0.78f, 0.70f * t * t + 0.35f * side))); s.Corners[i] = c; }
        }
        private static bool Warm(Color32 c) => Read.Vivid(c) > 0.3f && Read.Hue(c) > 20 && Read.Hue(c) < 66;
        private static Stuff Metal(Color32 c) => Warm(c) ? Stuff.Gold : Stuff.Steel;

        /// <summary>A bigger or smaller head on the finished figure.</summary>
        private static void Resize(Statue s, Vector3 from, float by, params int[] bones)
        {
            for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; float w = 0; foreach (int b in bones) w += (c.B0 == b ? c.W0 : 0) + (c.B1 == b ? c.W1 : 0) + (c.B2 == b ? c.W2 : 0) + (c.B3 == b ? c.W3 : 0); if (w <= 0) continue; w = Mathf.Min(1, w / 255f) * Mathf.Clamp01((c.At.y - from.y + 0.02f) / 0.04f); c.At = Vector3.Lerp(c.At, from + (c.At - from) * by, w); s.Corners[i] = c; }
            foreach (int b in bones) if (b != Neck) s.Rig.Joint[b] = from + (s.Rig.Joint[b] - from) * by; s.High += 0.17f * (by - 1);
        }

        /// <summary>How far the right fist closes: as thick as what it holds.</summary>
        private static Fist FistOf(Hold h) => h == Hold.Dagger || h == Hold.Bow || h == Hold.None || h == Hold.Cast || h == Hold.Claws ? Fist.Grip : Fist.Thick;

        // ---- heads

        private static void Heads(Statue s, Kit kit, Person p, Rig r, int skin, int metal, int rivet, int belt)
        {
            var hide = p.Hide; bool glows = p.Face == Face.Void || p.Eye.Any && (Read.Light(p.Eye.Color) > 0.22f && Read.Vivid(p.Eye.Color) > 0.45f || p.Face == Face.Void || p.Undead || p.Ghost) && !p.OneEye; if (p.Face == Face.None) return; float fine = 0.0085f;
            int dark = kit.Of(p.Face == Face.Void ? Stuff.Cloth : Stuff.Leather, Read.Plain(p.Face == Face.Void ? 0x08070A : 0x15110F), 1, 0, 1, true), eyes = glows ? kit.Of(Stuff.Glow, p.Eye.Any && Read.Light(p.Eye.Color) > 0.12f ? p.Eye : Read.Plain(0xFF3010), 1, 1.6f) : kit.Of(Stuff.Eye, Read.Plain(0xA8A094), 1, 0, 1, true); int iris = glows ? eyes : kit.Of(Stuff.Eye, Read.Plain(irises[(p.Seed >> 2 & 0xFFFF) % irises.Length]), 1, 0, 1, true), pupil = glows ? eyes : kit.Of(Stuff.Eye, Read.Plain(0x060404), 1, 0, 1, true);
            if ((p.Face == Face.Man || p.Face == Face.Orc || p.Face == Face.Goblin) && !p.OneEye) { HeadOf(s, kit, p, skin, glows ? eyes : -1); if (p.Face == Face.Orc) foreach (float m in new[] { -1f, 1 }) s.Loft(kit.Of(Stuff.Bone, Read.Plain(0xE8DDBE)), Curve(4, t => P(m * (17 + 5 * t), -74 + 34 * t, 88 + 9 * t)), t => Vector2.one * 0.0062f * (1.05f - t), Statue.Circle8, Vector3.right, One(Jaw), false); Above(s, kit, p, metal, rivet, belt, dark); return; }
            var f = s.Add(p.Face == Face.Void ? dark : skin, fine); var L = f.Lumps; float neckR = 0.034f * (0.5f + 0.5f * p.Bulk) * (p.Woman ? 0.85f : 1); L.Add(Cone(V(0, 0.79f, -0.014f), V(0, 0.875f, -0.006f), neckR * 1.15f, neckR, Neck, 0.02f, Head)); Vector3 at = V(0.0235f, 0.910f, 0.056f); float er = 0.0115f; bool pupils = !glows;
            switch (p.Face)
            {
                case Face.Skull:
                    L.Add(Ball(V(0, 0.935f, -0.006f), V(0.062f, 0.068f, 0.074f), Head)); L.Add(Ball(V(0, 0.892f, 0.030f), V(0.040f, 0.034f, 0.040f), Head, 0.02f)); L.Add(Box(V(0, 0.863f, 0.038f), V(0.026f, 0.012f, 0.026f), 0.010f, Jaw, 0.006f)); foreach (float m in new[] { -1f, 1 }) { L.Add(Ball(V(m * 0.040f, 0.895f, 0.034f), V(0.016f, 0.010f, 0.020f), Head, 0.01f)); L.Add(Cut(Ball(V(m * 0.024f, 0.914f, 0.066f), V(0.0175f, 0.0165f, 0.024f), Head), 0.005f)); }
                    L.Add(Cut(Cone(V(0, 0.898f, 0.075f), V(0, 0.888f, 0.072f), 0.004f, 0.009f, Head), 0.003f)); L.Add(Cut(Box(V(0, 0.8765f, 0.06f), V(0.03f, 0.0022f, 0.02f), 0.001f, Head), 0.002f)); for (int i = -2; i <= 2; i++) L.Add(Cut(Box(V(i * 0.0095f, 0.876f, 0.075f), V(0.0012f, 0.010f, 0.012f), 0.0008f, Head), 0.002f)); at.z = 0.050f; er = glows ? 0.010f : 0; pupils = false; f.Cell = 0.0075f; break;
                case Face.Dog:
                    L.Add(Ball(V(0, 0.925f, -0.006f), V(0.060f, 0.058f, 0.068f), Head)); L.Add(Cone(V(0, 0.905f, 0.04f), V(0, 0.888f, 0.125f), 0.036f, 0.019f, Head, 0.03f, -1, 0.85f)); L.Add(Ball(V(0, 0.899f, 0.140f), V(0.011f, 0.009f, 0.009f), Head, 0.006f)); L.Add(Cone(V(0, 0.872f, 0.03f), V(0, 0.868f, 0.108f), 0.020f, 0.011f, Jaw, 0.006f)); L.Add(Cone(V(0, 0.80f, -0.02f), V(0, 0.92f, -0.02f), 0.058f, 0.052f, Neck, 0.04f, Head));
                    foreach (float m in new[] { -1f, 1 }) { L.Add(Cone(V(m * 0.036f, 0.965f, -0.018f), V(m * 0.052f, 1.045f, -0.022f), 0.022f, 0.004f, Head, 0.012f, -1, 1, V(0, 0, 1))); L.Add(Cut(Cone(V(m * 0.040f, 0.970f, 0.004f), V(m * 0.052f, 1.025f, -0.006f), 0.010f, 0.003f, Head), 0.006f)); L.Add(Ball(V(m * 0.022f, 0.936f, 0.046f), V(0.016f, 0.007f, 0.016f), Head, 0.01f)); } at = V(0.027f, 0.926f, 0.052f); er = 0.010f; break;
                case Face.Cat:
                    L.Add(Ball(V(0, 0.925f, -0.004f), V(0.066f, 0.062f, 0.066f), Head)); L.Add(Ball(V(0, 0.895f, 0.056f), V(0.034f, 0.026f, 0.034f), Head, 0.02f)); L.Add(Ball(V(0, 0.908f, 0.092f), V(0.010f, 0.007f, 0.007f), Head, 0.006f)); L.Add(Ball(V(0, 0.872f, 0.05f), V(0.022f, 0.012f, 0.026f), Jaw, 0.008f));
                    foreach (float m in new[] { -1f, 1 }) { L.Add(Cone(V(m * 0.045f, 0.965f, -0.010f), V(m * 0.060f, 1.015f, -0.014f), 0.022f, 0.006f, Head, 0.012f)); L.Add(Ball(V(m * 0.024f, 0.938f, 0.050f), V(0.015f, 0.006f, 0.012f), Head, 0.008f)); } at = V(0.027f, 0.924f, 0.054f); break;
                case Face.Bird:
                    L.Add(Ball(V(0, 0.93f, -0.002f), V(0.056f, 0.062f, 0.066f), Head)); L.Add(Cone(V(0, 0.80f, -0.014f), V(0, 0.90f, -0.008f), 0.050f, 0.044f, Neck, 0.03f, Head)); { int beak = kit.Of(Stuff.Bone, p.Extra.Any ? p.Extra : Read.Plain(0xE0A030)); s.Loft(beak, Curve(5, t => V(0, 0.918f - 0.055f * t * t, 0.045f + 0.085f * t)), t => new Vector2(0.020f * (1 - t * 0.95f), 0.024f * (1 - t * 0.9f)), Statue.Circle6, Vector3.right, One(Head), false); } at = V(0.036f, 0.934f, 0.038f); er = 0.012f; break;
                case Face.Lizard:
                    L.Add(Ball(V(0, 0.925f, -0.006f), V(0.052f, 0.048f, 0.070f), Head)); L.Add(Cone(V(0, 0.91f, 0.03f), V(0, 0.900f, 0.115f), 0.038f, 0.022f, Head, 0.03f, -1, 1.15f)); L.Add(Cone(V(0, 0.880f, 0.02f), V(0, 0.882f, 0.105f), 0.024f, 0.014f, Jaw, 0.006f, -1, 1.2f)); for (int i = 0; i < 5; i++) L.Add(Cone(V(0, 0.965f - i * 0.022f, -0.03f - i * 0.018f), V(0, 0.995f - i * 0.025f, -0.055f - i * 0.022f), 0.010f, 0.002f, i < 3 ? Head : Neck, 0.008f)); at = V(0.0435f, 0.9350f, 0.0480f); er = 0.0125f; foreach (float m in new[] { -1f, 1 }) { L.Add(Ball(V(m * 0.0380f, 0.9480f, 0.0440f), V(0.0165f, 0.0090f, 0.0230f), Head, 0.008f)); L.Add(Ball(V(m * 0.013f, 0.9135f, 0.1330f), V(0.0075f, 0.0060f, 0.0080f), Head, 0.006f)); } f.Dear = true; break;
                case Face.Squid:
                    L.Add(Ball(V(0, 0.955f, -0.014f), V(0.066f, 0.080f, 0.076f), Head)); for (int i = 0; i < 6; i++) { float x = (i - 2.5f) * 0.017f; int k = i; s.Loft(skin, Curve(7, t => V(x * (1 + 0.8f * t), 0.895f - 0.13f * t, 0.052f + 0.030f * (float)Math.Sin(t * 5 + k * 1.3f))), t => Vector2.one * 0.011f * (1.05f - t), Statue.Circle6, Vector3.right, One(Jaw), false); } at = V(0.030f, 0.925f, 0.052f); break;
                case Face.Bull:
                    L.Add(Ball(V(0, 0.93f, -0.006f), V(0.060f, 0.056f, 0.066f), Head)); L.Add(Cone(V(0, 0.91f, 0.03f), V(0, 0.880f, 0.098f), 0.042f, 0.032f, Head, 0.03f)); L.Add(Box(V(0, 0.858f, 0.062f), V(0.022f, 0.010f, 0.03f), 0.009f, Jaw, 0.006f)); L.Add(Cone(V(0, 0.79f, -0.02f), V(0, 0.92f, -0.02f), 0.068f, 0.056f, Neck, 0.04f, Head)); foreach (float m in new[] { -1f, 1 }) { L.Add(Cut(Ball(V(m * 0.013f, 0.880f, 0.128f), V(0.006f, 0.006f, 0.01f), Head), 0.003f)); L.Add(Cone(V(m * 0.055f, 0.935f, -0.01f), V(m * 0.095f, 0.920f, -0.012f), 0.014f, 0.005f, Head, 0.01f)); } at = V(0.034f, 0.930f, 0.046f); break;
                case Face.Mask: case Face.Pumpkin:
                {
                    bool gourd = p.Face == Face.Pumpkin; if (gourd) { L.Clear(); L.Add(Cone(V(0, 0.79f, -0.014f), V(0, 0.86f, -0.006f), 0.03f, 0.03f, Neck, 0.01f)); for (int i = 0; i < 9; i++) { var q = Turn.Yaw(i * 6.2832f / 9) * V(0, 0, 0.042f); L.Add(Ball(V(q.x, 0.93f, q.z), V(0.045f, 0.066f, 0.045f), Head, 0.012f)); } }
                    else { L.Add(Ball(V(0, 0.925f, 0.0f), V(0.066f, 0.080f, 0.070f), Head)); }
                    foreach (float m in new[] { -1f, 1 }) L.Add(Cut(Cone(V(m * 0.018f, 0.930f, 0.085f), V(m * 0.040f, 0.945f, 0.070f), 0.010f, 0.012f, Head), 0.004f)); L.Add(Cut(Box(V(0, 0.893f, 0.085f), V(0.036f, 0.010f, 0.030f), 0.006f, Head, 0.01f, null, 0, 0.01f), 0.004f)); at = V(0.028f, 0.936f, 0.056f); er = gourd ? 0.016f : 0.011f; if (gourd) { var g = s.Add(kit.Of(Stuff.Glow, Read.Plain(0xFFB030), 1, 1.8f, 1, true), 0.016f); g.Lumps.Add(Ball(V(0, 0.915f, 0.012f), V(0.052f, 0.040f, 0.052f), Head)); g.Shy = true; er = 0; } break;
                }
                default:
                {
                    bool orc = p.Face == Face.Orc, gob = p.Face == Face.Goblin, man = p.Face == Face.Man, wild = orc || gob; float jaw = p.Woman ? 0.86f : orc ? 1.42f : 1, soft = p.Woman ? 0.6f : 1; f.Cell = p.Face == Face.Void ? 0.0085f : 0.0060f; f.Dear = true; at = V(0.0215f, 0.9092f, 0.0565f); er = man ? 0.0100f : p.Face == Face.Void && p.Job != null ? 0.0078f : 0.0112f; float[] eyesAt = p.OneEye ? new[] { 0f } : new[] { -1f, 1f }; if (p.OneEye) { er = 0.0185f; at.y = 0.9130f; at.z = 0.0530f; }
                    L.Add(Ball(V(0, 0.937f, -0.010f), V(0.0600f, 0.0650f, 0.0730f), Head)); L.Add(Ball(V(0, 0.899f, 0.014f), V(0.0475f * (0.65f + 0.35f * jaw), 0.0580f, 0.0540f), Head, 0.025f)); L.Add(Ball(V(0, 0.8575f, 0.0450f), V(0.0135f * jaw, 0.0110f, 0.0112f), Jaw, 0.018f));
                    foreach (float m in new[] { -1f, 1 })
                    {
                        L.Add(Cone(V(m * 0.0400f * (0.6f + 0.4f * jaw), 0.884f, 0.010f), V(m * 0.010f, 0.8590f, 0.0420f), 0.0135f, 0.0125f, Jaw, 0.018f)); L.Add(Ball(V(m * 0.0335f, 0.8955f, 0.0455f), V(0.0150f, 0.0092f, 0.0140f), Head, 0.012f)); L.Add(Cone(V(m * 0.007f, 0.9215f, 0.0670f), V(m * 0.0395f, 0.9200f, 0.0495f), (wild ? 0.0115f : 0.0070f) * (0.5f + 0.5f * soft), wild ? 0.0085f : 0.0055f, Head, 0.010f));
                        if (p.Pointed || wild) L.Add(Cone(V(m * 0.058f, 0.908f, -0.004f), V(m * (gob ? 0.150f : 0.100f), gob ? 0.935f : 0.950f, -0.040f), 0.0155f, 0.003f, Head, 0.006f, -1, 0.55f, V(0, 0, 1))); else { L.Add(Ball(V(m * 0.0610f, 0.905f, -0.006f), V(0.0065f, 0.0170f, 0.0105f), Head, 0.004f, Turn.Yaw(m * 0.35f))); L.Add(Cut(Ball(V(m * 0.0680f, 0.9065f, -0.003f), V(0.0050f, 0.0105f, 0.0058f), Head), 0.004f)); }
                        if (orc) s.Loft(kit.Of(Stuff.Bone, Read.Plain(0xE8DDBE)), Curve(4, t => V(m * (0.022f + 0.004f * t), 0.868f + 0.034f * t, 0.060f + 0.008f * t)), t => Vector2.one * 0.007f * (1.05f - t), Statue.Circle6, Vector3.right, One(Jaw), false);
                    }
                    L.Add(Cone(V(0, p.OneEye ? 0.8990f : 0.9190f, 0.0670f), V(0, p.OneEye ? 0.8900f : 0.8965f, gob ? 0.108f : 0.0795f), 0.0052f, gob ? 0.0105f : orc ? 0.0120f : 0.0074f, Head, 0.009f)); if (!gob) foreach (float m in new[] { -1f, 1 }) L.Add(Ball(V(m * (orc ? 0.0110f : 0.0072f), 0.8942f, 0.0742f), V(0.0055f, 0.0048f, 0.0062f) * (orc ? 1.4f : 1), Head, 0.005f));
                    // sockets, then a lid round each eyeball with a slit in it
                    float es = er / 0.0100f; foreach (float m in eyesAt) L.Add(Cut(Ball(V(m * 0.0215f, at.y, 0.0790f), V(0.0150f, 0.0082f, 0.0125f) * (p.OneEye ? 1.7f : 1), Head), 0.008f)); if (p.Face != Face.Void) foreach (float m in eyesAt) L.Add(Ball(V(m * 0.0215f, at.y, at.z), Vector3.one * (er + 0.0016f), Head, 0.0035f)); if (p.Face != Face.Void) foreach (float m in eyesAt) L.Add(Cut(Ball(V(m * 0.0217f, at.y - (wild ? 0.0010f : 0.0006f), at.z + 0.0145f * es), V(0.0108f, glows ? 0.0062f : 0.0050f, 0.0115f) * es, Head, 0, Turn.Roll(m * (wild ? 0.35f : p.Woman ? 0.12f : 0.02f))), 0.0014f));
                    L.Add(Cut(Box(V(0, 0.8757f, 0.0730f), V(0.0145f * (0.6f + 0.4f * jaw), 0.0008f, 0.0080f), 0.0005f, Head), 0.0030f));
                    if (p.Face != Face.Void) { int lip = kit.Of(hide == Stuff.Skin ? Stuff.Skin : hide, p.Skin, p.Woman ? 0.66f : 0.76f); float wide = 0.0130f * (0.6f + 0.4f * jaw); for (int i = 0; i < 2; i++) { bool up = i == 0; s.Loft(lip, Curve(8, t => { float u = 2 * t - 1; return V(u * wide, (up ? 0.8772f + 0.0008f * (float)Math.Cos(u * 6.3) : 0.8735f + 0.0012f * u * u) - (up ? 0.0012f * u * u : 0), 0.0672f - 0.0072f * u * u - (up ? 0 : 0.0006f)); }), t => new Vector2(up ? 0.0019f : 0.0024f, 0.0020f) * (0.25f + 0.85f * (float)Math.Sin(t * Math.PI)), Statue.Circle6, Vector3.up, One(up ? Head : Jaw), false); } } break;
                }
            }
            if (er > 0) foreach (float m in p.OneEye ? new[] { 0f } : new[] { -1f, 1 }) { var c = M(at, m); s.Loft(eyes, Curve(10, t => c + V(0, er * (2 * t - 1), 0)), t => Vector2.one * er * (float)Math.Sqrt(Math.Max(0.002, 1 - (2 * t - 1) * (2 * t - 1))), Statue.Circle(16), Vector3.right, One(Head), false); if (pupils) { var q = c + V(0, 0, er * 0.88f); s.Loft(iris, new[] { q - V(0, 0, er * 0.10f), q + V(0, 0, er * 0.085f) }, t => Vector2.one * er * 0.50f, Statue.Circle10, Vector3.right, One(Head), false); s.Loft(pupil, new[] { q, q + V(0, 0, er * 0.13f) }, t => Vector2.one * er * 0.23f, Statue.Circle8, Vector3.right, One(Head), false); } }

            Above(s, kit, p, metal, rivet, belt, dark);
        }
        /// <summary>What grows and sits on a head.</summary>
        private static void Above(Statue s, Kit kit, Person p, int metal, int rivet, int belt, int dark)
        {
            bool covered = p.Hat == Hat.Hood || p.Hat == Hat.Cowl || p.Hat == Hat.Great || p.Hat == Hat.Skull; bool sculpted = s.Rig.Eyes >= 0; if (sculpted) { } else if (!p.Bald && !covered && (p.Face == Face.Man || p.Face == Face.Void)) { if (p.Locks) HairOf(s, kit, p); else Tresses(s, kit, p); } else if (!p.Bald && p.Face == Face.Man && (p.Hat == Hat.Hood || p.Hat == Hat.Cowl)) Fringe(s, kit, p); if (p.Beard && !p.Woman && !sculpted) Whiskers(s, kit, p);
            int before = s.Parts.Count, rings = s.Corners.Count; if (p.Mask) { var m = s.Add(kit.Of(Stuff.Cloth, p.Trim), 0.009f); m.Lumps.Add(Ball(V(0, 0.882f, 0.018f), V(0.0585f, 0.040f, 0.0650f), Head)); m.Lumps.Add(Ball(V(0, 0.890f, 0.066f), V(0.018f, 0.014f, 0.020f), Head, 0.02f)); m.Lumps.Add(Cut(Box(V(0, 0.935f, 0.03f), V(0.1f, 0.030f, 0.1f), 0.004f, Head))); bool under = p.Hat == Hat.Hood || p.Hat == Hat.Cowl; /* it stays inside the hood at the nape */ m.Lumps.Add(under ? Band(V(0, 0.836f, 0.012f), 0.060f, 0.056f, 0.018f, 0.012f, Neck, 0.02f) : Band(V(0, 0.836f, 0), 0.062f, 0.066f, 0.018f, 0.015f, Neck, 0.02f)); m.Lumps.Add(Cone(V(0.02f, 0.835f, 0.066f), V(0.035f, 0.755f, 0.088f), 0.018f, 0.010f, Chest, 0.015f, -1, 1.5f)); Snug(s, before, rings, 0.85f); }
            int parts = s.Parts.Count, corners = s.Corners.Count; float snug = p.Face == Face.Man || p.Face == Face.Void || p.Face == Face.Skull ? p.Hat == Hat.Hood || p.Hat == Hat.Cowl ? 0.90f : p.Hat == Hat.Cone || p.Hat == Hat.Brim || p.Hat == Hat.Tricorn ? 0.86f : p.Hat == Hat.Band ? sculpted ? 1 : 0.665f : sculpted && (p.Hat == Hat.Helm || p.Hat == Hat.Horned) ? 0.80f : 0.83f : 1; HatOf(s, kit, p, metal, rivet, belt, dark); Snug(s, parts, corners, snug);
            if (p.Horns || p.Face == Face.Bull || p.Hat == Hat.Horned) { int horn = kit.Of(Stuff.Bone, p.Extra.Any && !p.Wings ? p.Extra : Read.Plain(p.Face == Face.Bull ? 0xD8CBB0 : 0x4A3D34)); float big = p.Heavy ? 1.35f : 1; foreach (float m in new[] { -1f, 1 }) s.Loft(horn, Curve(9, t => V(m * (0.048f + (0.085f * (float)Math.Sin(t * 2.0f)) * big), 0.962f + (0.105f * t * t + 0.012f * t) * big, -0.005f + 0.05f * t * t * big)), t => Vector2.one * 0.0185f * (1.03f - t) * (1 + 0.12f * (float)Math.Sin(t * 40)), Statue.Circle8, Vector3.forward, One(Head), false); }
        }

        /// <summary>Hats were cut for a wide head: draws what was added since then closer about it.</summary>
        private static void Snug(Statue s, int part, int corner, float k)
        {
            if (k == 1) return; const float mid = -0.006f; Vector3 In(Vector3 v) => V(v.x * k, v.y, mid + (v.z - mid) * (0.5f + 0.5f * k)); float kz = 0.5f + 0.5f * k; for (int i = part; i < s.Parts.Count; i++) { var L = s.Parts[i].Lumps; for (int j = 0; j < L.Count; j++) { var l = L[j]; l.A = In(l.A); if (l.Kind == Lump.Kinds.Skirt) { l.B = V(l.B.x * k, l.B.y, l.B.z * kz); l.Size = V(l.Size.x * k, l.Size.y, l.Size.z * kz); } else if (l.Kind == Lump.Kinds.Cone) { l.B = In(l.B); l.Ra *= kz; l.Rb *= kz; } else l.Size = V(l.Size.x * k, l.Size.y, l.Size.z * kz); L[j] = l; } }
            for (int i = corner; i < s.Corners.Count; i++) { var c = s.Corners[i]; c.At = In(c.At); s.Corners[i] = c; }
        }
        private static readonly int[] irises = { 0x4E3420, 0x5A6C7C, 0x5C6446, 0x33221A, 0x6A583E, 0x66747C };
        private static void HairOf(Statue s, Kit kit, Person p)
        {
            if (p.Locks)
            {
                // living snakes: thick, each with a head, a paler throat and a will of its own
                int sn = kit.Of(Stuff.Scale, p.Hair, 0.9f, 0, 0.42f), throat = kit.Of(Stuff.Scale, p.Trim.Any ? p.Trim : p.Skin, 1.1f, 0, 0.6f), ey = kit.Of(Stuff.Glow, p.Eye, 1, 1.8f), tongue = kit.Of(Stuff.Flesh, Read.Plain(0xA01820)); const int n = 13; s.Rig.Locks = new int[n]; var scalp = s.Add(sn, 0.0095f); scalp.Lumps.Add(Ball(V(0, 0.946f, -0.018f), V(0.0665f, 0.066f, 0.0745f), Head)); scalp.Lumps.Add(Cut(Ball(V(0, 0.893f, 0.068f), V(0.0500f, 0.056f, 0.058f), Head), 0.008f));
                for (int i = 0; i < n; i++)
                {
                    float a = i * 2.4f + 0.4f, q = (float)Math.Sqrt((i + 0.6f) / n), long_ = 0.155f + 0.045f * ((i * 5 + 2) % 4) / 3f; Vector3 o = V((float)Math.Sin(a) * q * 1.1f, 0.62f - 0.55f * q, (float)Math.Cos(a) * q * 0.85f - 0.22f).normalized, at = V((float)Math.Sin(a) * 0.052f * q, 0.990f - 0.060f * q * q, -0.020f + (float)Math.Cos(a) * 0.054f * q); int k = i, bone = s.Rig.Locks[i] = s.Rig.Bone(at + o * 0.02f, Head); var side = Vector3.Cross(o, Math.Abs(o.y) < 0.9f ? Vector3.up : Vector3.right).normalized; var line = Curve(9, t => at + o * (long_ * t) + side * (0.034f * (float)Math.Sin(t * 6.5f + k * 1.7f) * t) + V(0, 0.030f * (float)Math.Sin(t * 4 + k) - 0.055f * t * t, 0)); Vector3 e = line[9], d = (line[9] - line[8]).normalized; d = (d + V(0, -0.2f, 0.35f)).normalized; var up = Vector3.Cross(side, d).normalized; if (up.y < 0) up = -up; var w = Vector3.Cross(up, d).normalized;
                    s.Loft(sn, Curve(12, t => Line(line, t)), t => Vector2.one * (0.0172f - 0.0050f * t), Statue.Circle8, side, t => (Head, bone, Mathf.Clamp01(t * 2.5f)), false, 150); s.Loft(sn, Curve(6, t => e + d * (0.046f * t - 0.006f)), t => new Vector2(0.0205f, 0.0135f) * (0.45f + 0.75f * (float)Math.Sin(0.5f + t * 2.3f)), Statue.Circle8, w, One(bone), false, 165); s.Loft(throat, Curve(3, t => e + d * (0.036f * t) - up * 0.0065f), t => new Vector2(0.0130f, 0.0085f) * (1.05f - 0.5f * t), Statue.Circle6, w, One(bone), false); foreach (float m in new[] { -1f, 1 }) { var y = e + d * 0.020f + w * (m * 0.0140f) + up * 0.0062f; s.Loft(ey, new[] { y - w * (m * 0.002f), y + w * (m * 0.0030f) }, t => Vector2.one * 0.0036f, Statue.Circle6, up, One(bone), true); s.Loft(tongue, new[] { e + d * 0.038f, e + d * 0.056f, e + d * 0.064f + w * (m * 0.005f) }, t => Vector2.one * 0.0012f, Statue.Edge4, up, One(bone), true); }
                }
            }
        }

        private static void HatOf(Statue s, Kit kit, Person p, int metal, int rivet, int belt, int dark)
        {
            if (p.Hat == Hat.None) return; int cap = kit.Of(Stuff.Cloth, p.Cap); float g = 0.0115f;
            switch (p.Hat)
            {
                case Hat.Hood: case Hat.Cowl: break; // HoodOf
                case Hat.Helm: case Hat.Horned:
                {
                    var h = s.Add(metal, 0.0095f); var L = h.Lumps; L.Add(Ball(V(0, 0.938f, -0.008f), V(0.0745f, 0.082f, 0.086f), Head)); L.Add(new Lump { Kind = Lump.Kinds.Skirt, A = V(0, 0.940f, -0.008f), Size = V(0.0742f, 0.075f, 0.0855f), B = V(0.0755f, 0, 0.0865f), Taper = 1, Round = 0.003f, K = 0.006f, Bone = Head, Bone2 = Head }); L.Add(Cone(V(0, 1.012f, 0.03f), V(0, 0.985f, -0.07f), 0.008f, 0.008f, Head, 0.02f)); Cheeks(s, metal, rivet, 0.80f);
                    L.Add(Cut(Box(V(0, 0.890f, 0.085f), V(0.044f, 0.044f, 0.05f), 0.02f, Head), 0.006f)); L.Add(Cut(Ball(V(0, 0.900f, 0.004f), V(0.0635f, 0.085f, 0.074f), Head), 0.004f)); L.Add(Cut(Box(V(0, 0.80f, -0.042f), V(0.2f, 0.080f, 0.078f), 0.004f, Head), 0.004f)); L.Add(Box(V(0, 0.915f, 0.083f), V(0.0058f, 0.026f, 0.007f), 0.004f, Head, 0.008f)); // nose guard
                    var rim = s.Add(rivet, 0.0085f); rim.Lumps.Add(Band(V(0, 0.941f, -0.007f), 0.0752f, 0.0868f, 0.0062f, 0.0030f, Head)); s.Loft(rivet, Curve(8, t => V(0, 0.945f + 0.080f * (float)Math.Sin(t * Math.PI), 0.079f - 0.160f * t)), t => new Vector2(0.0055f, 0.0070f), Statue.Edge4, Vector3.right, One(Head), true, 200); break;
                }
                case Hat.Great:
                {
                    var h = s.Add(metal, 0.0088f); var L = h.Lumps; L.Add(Box(V(0, 0.905f, 0.000f), V(0.0660f, 0.066f, 0.0740f), 0.055f, Head)); L.Add(Ball(V(0, 0.950f, -0.002f), V(0.0665f, 0.060f, 0.0745f), Head, 0.02f)); L.Add(Cone(V(0, 0.985f, 0.055f), V(0, 0.852f, 0.077f), 0.007f, 0.006f, Head, 0.012f)); // the ridge down the front
                    foreach (float m in new[] { -1f, 1 }) { L.Add(Cut(Box(V(m * 0.030f, 0.916f, 0.080f), V(0.0225f, 0.0058f, 0.035f), 0.003f, Head, 0.01f, Turn.Roll(m * 0.12f)), 0.003f)); for (int i = 0; i < 4; i++) L.Add(Cut(Cone(V(m * (0.017f + 0.010f * i), 0.880f - (i & 1) * 0.011f, 0.05f), V(m * (0.017f + 0.010f * i), 0.880f - (i & 1) * 0.011f, 0.12f), 0.0030f, 0.0030f, Head), 0.001f)); }
                    var i0 = s.Add(dark, 0.012f); if (s.Rig == null || s.Rig.Eyes < 0) i0.Lumps.Add(Ball(V(0, 0.912f, 0.004f), V(0.056f, 0.050f, 0.062f), Head)); var rim = s.Add(rivet, 0.0085f); rim.Lumps.Add(Band(V(0, 0.931f, 0), 0.0675f, 0.0755f, 0.0052f, 0.0038f, Head)); rim.Lumps.Add(Band(V(0, 0.846f, 0), 0.0625f, 0.070f, 0.0055f, 0.0045f, Head)); if (p.Cape || (p.Seed & 1) == 0) Plume(s, kit.Of(Stuff.Feather, p.Trim), V(0, 1.005f, -0.01f)); break;
                }
                case Hat.Crown:
                {
                    int gold = kit.Of(p.Face == Face.None ? Metal(p.Cap.Color) : Stuff.Gold, p.Face == Face.None || p.Cap.Any && Warm(p.Cap.Color) ? p.Cap : Read.Plain(0xE2B23C)); var c = s.Add(gold, 0.0085f); c.Lumps.Add(Band(V(0, 0.970f, -0.010f), 0.0690f, 0.0780f, 0.0110f, 0.0045f, Head)); for (int i = 0; i < 8; i++) { float a = i * 0.7854f; Vector3 q = V((float)Math.Sin(a) * 0.070f, 0.978f, -0.010f + (float)Math.Cos(a) * 0.079f), o = V((float)Math.Sin(a) * 0.010f, i % 2 == 0 ? 0.052f : 0.034f, (float)Math.Cos(a) * 0.010f); s.Loft(gold, Curve(3, t => q + o * t), t => new Vector2(0.0135f * (1.02f - t), 0.005f), Statue.Edge4, V((float)Math.Cos(a), 0, -(float)Math.Sin(a)), One(Head), true, 210); }
                    int gem = kit.Of(Stuff.Crystal, Read.Plain(0xC01828), 1, 0.35f, 1, true); s.Loft(gem, Curve(2, t => V(0, 0.960f + 0.02f * t, 0.074f)), t => Vector2.one * (t > 0.4f && t < 0.6f ? 0.0085f : 0.001f), Statue.Edge4, Vector3.right, One(Head), true); break;
                }
                case Hat.Cone: case Hat.Brim: case Hat.Tricorn:
                {
                    var h = s.Add(cap, 0.0125f); var L = h.Lumps; h.Rough = 0.0025f; h.RoughSize = 40; bool cone = p.Hat == Hat.Cone; float brim = cone ? 0.150f : p.Hat == Hat.Brim ? 0.145f : 0.120f; for (int i = 0; i < 18; i++) { float a = i * 6.2832f / 18, d = p.Hat == Hat.Tricorn ? 0.028f * (1 + (float)Math.Cos(a * 3)) : 0.008f * (float)Math.Sin(a * 2 + p.Seed); L.Add(Cone(V((float)Math.Sin(a) * 0.055f, 0.963f, -0.008f + (float)Math.Cos(a) * 0.062f), V((float)Math.Sin(a) * brim, 0.950f + d, -0.008f + (float)Math.Cos(a) * brim), 0.0095f, 0.0055f, Head, 0.022f)); }
                    if (cone) { var a = V(0, 0.965f, -0.008f); L.Add(Cone(a, V(0.004f, 1.060f, -0.030f), 0.071f, 0.042f, Head, 0.02f)); L.Add(Cone(V(0.004f, 1.060f, -0.030f), V(0.018f, 1.140f, -0.070f), 0.042f, 0.021f, Head, 0.02f, Hood)); L.Add(Cone(V(0.018f, 1.140f, -0.070f), V(0.045f, 1.165f, -0.130f), 0.021f, 0.006f, Hood, 0.02f)); s.High = 1.14f; } else L.Add(Ball(V(0, 0.975f, -0.008f), V(0.068f, 0.055f, 0.074f), Head, 0.02f));
                    L.Add(Cut(Ball(V(0, 0.900f, 0.004f), V(0.066f, 0.062f, 0.076f), Head), 0.004f)); var q = s.Add(p.Hat == Hat.Tricorn ? rivet : kit.Of(Stuff.Leather, p.Trim), 0.0095f); q.Lumps.Add(Band(V(0, 0.978f, -0.008f), 0.0700f, 0.0765f, 0.0085f, 0.0045f, Head)); break;
                }
                case Hat.Band: { if (s.Rig != null && s.Rig.Eyes >= 0) { var on = s.Add(cap, 0.0085f); on.Lumps.Add(Band(V(0, 0.9480f, -0.0052f), 0.0532f, 0.0640f, 0.0088f, 0.0024f, Head, 0.004f, Turn.Nod(-0.06f))); foreach (float m in new[] { -1f, 1 }) s.Sheet(cap, 3, 8, (u, v) => V(0.004f + m * 0.006f + m * 0.022f * v + (u - 0.5f) * (0.012f + 0.006f * v), 0.950f - 0.088f * v, -0.071f - 0.016f * (float)Math.Sin(v * 2.6f) - 0.004f * (float)Math.Sin(v * 7 + m)), (u, v) => (Head, Hood, Mathf.Clamp01(v * 1.3f))); s.Loft(cap, Curve(6, t => V(0.014f * (2 * t - 1) + 0.004f, 0.9515f, -0.0725f)), t => new Vector2(0.0085f, 0.0060f) * (0.75f + 0.4f * (float)Math.Abs(2 * t - 1)), Statue.Circle8, Vector3.up, One(Head), false); break; } var h = s.Add(cap, 0.0085f); h.Lumps.Add(Band(V(0, 0.948f, -0.012f), 0.0715f, 0.0825f, 0.0095f, 0.0062f, Head, 0.004f, Turn.Nod(-0.10f))); h.Lumps.Add(Cone(V(0.008f, 0.94f, -0.094f), V(0.035f, 0.865f, -0.118f), 0.009f, 0.005f, Head, 0.006f, Hood, 1.8f)); h.Lumps.Add(Cone(V(-0.004f, 0.94f, -0.094f), V(-0.010f, 0.850f, -0.125f), 0.009f, 0.005f, Head, 0.006f, Hood, 1.8f)); break; }
                case Hat.Turban: { var h = s.Add(cap, 0.0105f); for (int i = 0; i < 4; i++) h.Lumps.Add(Band(V(0, 0.948f + i * 0.0165f, -0.012f), 0.0640f - i * i * 0.0045f, 0.0730f - i * i * 0.005f, 0.0110f, 0.0125f, Head, 0.006f, Turn.Roll((i & 1) == 0 ? 0.20f : -0.20f))); h.Lumps.Add(Ball(V(0, 0.985f, -0.012f), V(0.055f, 0.032f, 0.060f), Head, 0.01f)); break; }
                case Hat.Nemes:
                {
                    var h = s.Add(cap, 0.0105f); var L = h.Lumps; L.Add(Ball(V(0, 0.945f, -0.014f), V(0.074f, 0.070f, 0.082f), Head)); foreach (float m in new[] { -1f, 1 }) { L.Add(Cone(V(m * 0.062f, 0.945f, -0.018f), V(m * 0.092f, 0.850f, -0.010f), 0.020f, 0.024f, Head, 0.02f, Neck)); L.Add(Cone(V(m * 0.088f, 0.858f, -0.004f), V(m * 0.058f, 0.755f, 0.062f), 0.022f, 0.015f, Neck, 0.02f, Chest, 1.5f)); } L.Add(Cut(Ball(V(0, 0.900f, 0.065f), V(0.050f, 0.054f, 0.055f), Head), 0.008f));
                    int gold = kit.Of(Stuff.Gold, Read.Plain(0xD9A336), 1, 0, 1, true); var q = s.Add(gold, 0.0085f); q.Lumps.Add(Band(V(0, 0.952f, -0.011f), 0.0755f, 0.0850f, 0.0065f, 0.0040f, Head)); s.Loft(gold, Curve(5, t => V(0, 0.955f + 0.045f * (float)Math.Sin(t * 2.2f), 0.074f + 0.022f * t)), t => new Vector2(0.008f + 0.006f * (float)Math.Sin(t * 3), 0.006f * (1.1f - t)), Statue.Circle6, Vector3.right, One(Head), false); break;
                }
                case Hat.Samurai:
                {
                    var h = s.Add(metal, 0.0095f); var L = h.Lumps; L.Add(Ball(V(0, 0.948f, -0.010f), V(0.0745f, 0.072f, 0.084f), Head)); L.Add(Cut(Ball(V(0, 0.900f, 0.03f), V(0.062f, 0.062f, 0.075f), Head), 0.004f)); var n = s.Add(kit.Of(Stuff.Leather, p.Top), 0.011f); for (int i = 0; i < 3; i++) n.Lumps.Add(Skirt(V(0, 0.930f - i * 0.026f, -0.012f), 0.036f, new Vector2(0.076f + i * 0.010f, 0.084f + i * 0.008f), new Vector2(0.094f + i * 0.012f, 0.100f + i * 0.010f), 0, 0, Head, Head, 1, 0.0045f)); n.Lumps.Add(Cut(Box(V(0, 0.88f, 0.09f), V(0.052f, 0.09f, 0.085f), 0.01f, Head), 0.004f));
                    foreach (float m in new[] { -1f, 1 }) s.Loft(rivet, Curve(6, t => V(m * (0.012f + 0.075f * t), 0.965f + 0.085f * t * (0.5f + 0.5f * t), 0.080f - 0.02f * t)), t => new Vector2(0.013f * (1.05f - t), 0.0035f), Statue.Edge4, Vector3.up, One(Head), true, 210); break;
                }
                case Hat.Skull: { var h = s.Add(kit.Of(Stuff.Bone, p.Cap.Any ? p.Cap : Read.Plain(0xDDD2B4)), 0.009f); var L = h.Lumps; L.Add(Ball(V(0, 0.965f, 0.004f), V(0.078f, 0.066f, 0.092f), Head)); L.Add(Cone(V(0, 0.955f, 0.06f), V(0, 0.935f, 0.120f), 0.040f, 0.024f, Head, 0.02f)); foreach (float m in new[] { -1f, 1 }) L.Add(Cut(Ball(V(m * 0.030f, 0.960f, 0.085f), V(0.016f, 0.013f, 0.02f), Head), 0.004f)); L.Add(Cut(Ball(V(0, 0.90f, 0.02f), V(0.064f, 0.060f, 0.080f), Head), 0.004f)); break; }
            }
        }
        /// <summary>Two hinged plates from the rim down over the ears to the jaw. k: how much Snug will draw them in afterwards.</summary>
        private static void Cheeks(Statue s, int metal, int rivet, float k)
        {
            float kz = 0.5f + 0.5f * k; foreach (float m in new[] { -1f, 1 })
            {
                float x = m; Vector3 On(float u, float v) { float y = Mathf.Lerp(0.942f, 0.864f, v), front = 0.047f + 0.008f * (float)Math.Sin(v * 2.6f) - 0.010f * v * v, back = -0.010f + 0.030f * v * v, z = Mathf.Lerp(front, back, u), n = (z + 0.004f) / 0.077f, w = 0.0605f * (float)Math.Sqrt(1 - n * n) * (1 - 0.13f * v * v); return V(x * w / k, y, -0.006f + (z + 0.006f) / kz); }
                s.Sheet(metal, 10, 10, (u, v) => On(m > 0 ? u : 1 - u, v), (u, v) => (Head, Head, 0), (u, v) => 0.85f + 0.15f * (float)Math.Sin(v * 3)); s.Sheet(metal, 8, 8, (u, v) => { var q = On(m > 0 ? u : 1 - u, v); return V(q.x * 0.955f, q.y, q.z); }, (u, v) => (Head, Head, 0), (u, v) => 0.35f);
                s.Loft(rivet, Curve(26, t => t < 0.36f ? On(0, t / 0.36f) : t < 0.64f ? On((t - 0.36f) / 0.28f, 1) : On(1, 1 - (t - 0.64f) / 0.36f)), t => Vector2.one * 0.0019f, Statue.Circle6, Vector3.right, One(Head), false, 185); for (int i = 0; i < 2; i++) { var q = On(0.32f + 0.36f * i, 0.13f); s.Loft(rivet, new[] { q, q + V(x * 0.0035f, 0, 0) }, t => Vector2.one * 0.0034f * (1.1f - 0.5f * t), Statue.Circle6, Vector3.up, One(Head), false, 180); }
            }
        }
        private static void Plume(Statue s, int slot, Vector3 at) { s.Sheet(slot, 2, 8, (u, v) => at + V((u - 0.5f) * 0.028f * (float)Math.Sin(0.4 + v * 2.4), 0.062f * (float)Math.Sin(v * 2.5) - 0.03f * v, 0.03f - 0.20f * v), (u, v) => (Head, Hood, v)); s.Sheet(slot, 2, 8, (u, v) => at + V(0.004f, 0.062f * (float)Math.Sin(v * 2.5) - 0.03f * v + (u - 0.6f) * 0.060f * (float)Math.Sin(0.3 + v * 2.5), 0.03f - 0.20f * v), (u, v) => (Head, Hood, v)); }

        // ---- bodies and clothes

        private static void Body(Statue s, Kit kit, Person p, int skin, int top, int trim, int belt, int legs, int boots, int metal, int rivet, float sh, float b, float limb, float waist, Vector3 arm, Vector3 elbow, Vector3 hand, Vector3 palm, Vector3 down, Vector3 thigh, Vector3 knee, Vector3 foot)
        {
            bool robe = p.Dress == Dress.Robe, plate = p.Dress == Dress.Plate, bones = p.Dress == Dress.Bones, naked = p.Dress == Dress.Bare || p.Dress == Dress.Fur || p.Dress == Dress.Rock || p.Dress == Dress.Bark, bulky = b > 1.25f, dressed = p.Dress == Dress.Bare; float d = 0.55f + 0.45f * b; int style = p.Snake ? (p.Woman ? 1 : 0) : (p.Seed >> 1) % 3, vest = !dressed ? skin : p.Undead ? kit.Of(Stuff.Cloth, p.Skin, 0.9f) : style == 1 ? kit.Of(Stuff.Scale, p.Legs.Any && p.Snake ? p.Legs : p.Top.Any ? p.Top : p.Trim, 0.8f, 0, 0.75f) : style == 0 ? kit.Of(Stuff.Gold, Read.Plain(0x8C5E30), 0.8f) : kit.Of(Stuff.Leather, Read.Plain(0x5E4028)); if (bones) { Skeleton(s, skin, arm, elbow, hand, thigh, knee, foot); Loin(s, p.Top.Any && Read.Vivid(p.Top.Color) > 0.2f ? trim : kit.Of(Stuff.Cloth, Read.Plain(0x54442F)), belt, 0.2f, 0.74f); return; }
            // the trunk
            var t = s.Add(dressed ? vest : naked ? skin : top, naked ? 0.0145f : 0.0125f); var L = t.Lumps; var form = FormOf(p, sh, d, b, limb, waist, arm, elbow, hand, thigh, knee, foot);
            L.Add(Ball(V(0, 0.742f, -0.004f), V(0.094f * sh, 0.080f, 0.064f * d), Chest, 0.03f)); L.Add(Cone(V(0, 0.700f, 0), V(0, 0.590f, 0.002f), 0.064f * d, 0.056f * d * waist, Chest, 0.04f, Spine, 1.38f)); L.Add(Ball(V(0, 0.545f, -0.002f), V(0.084f * (0.7f + 0.3f * b), 0.052f, 0.063f * d), Hips, 0.04f)); if (p.Belly > 0) L.Add(Ball(V(0, 0.625f, 0.022f), V(0.078f, 0.070f, 0.070f) * (0.7f + 0.5f * p.Belly) * d, Spine, 0.04f));
            foreach (float m in new[] { -1f, 1 })
            {
                int A = m > 0 ? RArm : LArm; L.Add(Cone(V(m * 0.030f, naked ? 0.822f : 0.815f, -0.014f), M(arm, m) + V(naked ? 0 : m * -0.010f, naked ? 0 : -0.006f, 0), 0.028f * d, (naked ? 0.040f : p.Mantle || p.Hat == Hat.Hood || p.Hat == Hat.Cowl ? 0.0330f : 0.0385f) * d, Chest, 0.035f, A)); if (p.Woman && !plate && !dressed) L.Add(Ball(V(m * 0.036f, 0.735f, 0.044f), V(0.032f, 0.030f, 0.028f), Chest, 0.02f));
                if (naked && !dressed && p.Dress != Dress.Rock) { L.Add(Ball(V(m * 0.044f * sh, 0.758f, 0.040f * d), V(0.050f * sh, 0.036f, 0.028f * d), Chest, 0.012f)); for (int i = 0; i < 3; i++) L.Add(Ball(V(m * 0.021f, 0.692f - i * 0.033f, 0.052f * d), V(0.019f, 0.0155f, 0.014f), Spine, 0.010f)); L.Add(Ball(V(m * 0.075f * sh, 0.74f, -0.028f), V(0.030f, 0.06f, 0.034f) * d, Chest, 0.03f)); L.Add(Cone(V(m * 0.02f, 0.81f, -0.035f), M(arm, m) + V(0, 0.02f, -0.01f), 0.034f * d, 0.036f * d, Chest, 0.03f, A)); }
            }
            if (!naked && !plate) { var c = new System.Random(p.Seed + 9); foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 4; i++) { float y = 0.735f - 0.026f * i + 0.008f * (float)c.NextDouble(), o = 0.100f * sh; L.Add(Cut(Cone(V(m * (o + 0.004f), y, 0.020f - 0.006f * i), V(m * (0.034f - 0.010f * i + 0.02f * (float)c.NextDouble()), y - 0.055f - 0.010f * i, 0.066f * d + 0.006f), 0.0042f, 0.0022f, Chest, 0.010f, Spine), 0.011f)); if (i < 3) L.Add(Cut(Cone(V(m * (o + 0.002f), y - 0.01f, -0.020f), V(m * 0.020f, y - 0.070f, -0.066f * d - 0.004f), 0.0042f, 0.0022f, Chest, 0.010f, Spine), 0.011f)); } } // drawn from the armpits to the belt
            if (dressed) Harness(s, kit, p, vest, style, belt, rivet, sh, d, waist, arm);
            else if (naked) L.Add(Cut(Cone(V(0, 0.765f, 0.075f * d), V(0, 0.60f, 0.070f * d), 0.004f, 0.004f, Chest, 0, Spine), 0.016f));
            // golems: slabs and blocks set on the body, arms like pillars
            if (p.Dress == Dress.Rock) { bool soft = p.Hide == Stuff.Cloth; float e0 = soft ? 0.004f : p.Hide == Stuff.Steel ? 0.007f : 0.014f; t.Rough = p.Hide == Stuff.Stone ? 0.006f : 0; t.RoughSize = 21; void Slab(Vector3 at, Vector3 r, int bone, Turn q) { var l = Box(at, r, e0, bone, 0.004f, q); l.Bone2 = l.Bone; L.Add(l); } Slab(V(0, 0.752f, 0.012f), V(0.118f * sh, 0.066f, 0.078f * d), Chest, Turn.Nod(0.08f)); Slab(V(0, 0.655f, 0.004f), V(0.082f * sh, 0.036f, 0.064f * d), Spine, Turn.Roll(0.05f)); Slab(V(0, 0.560f, 0), V(0.092f * sh, 0.044f, 0.068f * d), Hips, Turn.Roll(-0.04f)); foreach (float m in new[] { -1f, 1 }) { int A = m > 0 ? RArm : LArm; Slab(M(arm, m) + V(m * 0.018f, 0.020f, 0), V(0.062f, 0.052f, 0.066f) * (0.6f + 0.35f * b), A, Turn.Roll(m * -0.32f)); Slab(Vector3.Lerp(M(arm, m), M(elbow, m), 0.72f), V(0.034f, 0.046f, 0.038f) * (0.5f + 0.4f * b), A, Turn.Roll(m * 0.55f)); Slab(Vector3.Lerp(M(elbow, m), M(hand, m), 0.62f), V(0.044f, 0.066f, 0.048f) * (0.5f + 0.42f * b), A + 1, Turn.Along(M(elbow, m) - M(hand, m), Vector3.forward)); int T = m > 0 ? RThigh : LThigh; Slab(Vector3.Lerp(M(thigh, m), M(knee, m), 0.45f), V(0.044f, 0.072f, 0.048f) * (0.6f + 0.28f * b), T, Turn.Roll(m * 0.03f)); Slab(Vector3.Lerp(M(knee, m), M(foot, m), 0.52f), V(0.040f, 0.074f, 0.044f) * (0.6f + 0.28f * b), T + 1, Turn.None); Slab(M(foot, m) + V(0, -0.018f, 0.030f), V(0.040f, 0.028f, 0.066f) * (0.7f + 0.2f * b), T + 2, Turn.None); } }
            // arms
            int nails = p.Hide == Stuff.Skin ? kit.Of(Stuff.Skin, p.Skin, 1.08f) : -1; bool sleeves = !naked; int cloth = plate ? kit.Of(Stuff.Cloth, p.Legs, 0.7f) : top; bool barearms = !plate && !robe && !naked && (p.Seed & 3) == 0; foreach (float m in new[] { -1f, 1 })
            {
                int A = m > 0 ? RArm : LArm, F = A + 1, H = A + 2; Vector3 a = M(arm, m), e = M(elbow, m), h = M(hand, m); float slim = plate ? 0.86f : 1; float w = limb * 0.80f * slim * (p.Woman ? 0.90f : 1), al = limb * 0.86f; bool cloths = sleeves && !barearms; if (cloths) Sleeve(s, cloth, plate ? cloth : trim, a + V(m * -0.006f, 0.004f, 0), e, h, 0.0370f * limb * (plate ? 0.80f : robe ? 1.02f : 0.94f) * (p.Woman ? 0.90f : 1), robe ? 0.0400f : 0.0175f * limb, A, p.Seed + m, robe ? 0.93f : 0.60f, p.Mantle || p.Hat == Hat.Hood || p.Hat == Hat.Cowl); var g = s.Add(skin, 0.0140f); if (cloths) g.Lumps.Add(Cone(Vector3.Lerp(e, h, 0.45f), h, 0.018f, 0.0125f, F, 0.01f)); else {
                bool hid = p.Mantle || p.Hat == Hat.Hood || p.Hat == Hat.Cowl; g.Lumps.Add(Cone(a + V(0, hid ? -0.004f : 0.005f, 0), e, (hid ? 0.0300f : 0.0390f) * w, 0.0300f * w, A, 0.012f)); g.Lumps.Add(Ball(Vector3.Lerp(a, e, 0.45f) + V(0, 0, 0.007f), V(0.031f, 0.050f, 0.034f) * w, A, 0.02f)); if (robe) { g.Lumps.Add(Cone(e, Vector3.Lerp(e, h, 0.92f) + V(0, -0.008f, -0.004f), 0.033f * w, 0.058f * w, F, 0.015f, -1, 0.75f)); g.Lumps.Add(Cut(Cone(Vector3.Lerp(e, h, 0.65f), Vector3.Lerp(e, h, 1.25f), 0.016f, 0.043f, F), 0.006f)); } else { g.Lumps.Add(Cone(e, h, 0.0310f * w, 0.0165f * w, F, 0.012f)); g.Lumps.Add(Ball(Vector3.Lerp(e, h, 0.26f), V(0.0325f, 0.046f, 0.034f) * w, F, 0.02f)); }
                }
{ bool glove = plate || (p.Seed & 4) == 0 && !robe && !naked; var held = p.Arms.Hold; bool empty = held == Hold.None || held == Hold.Claws, both = held == Hold.Katana || held == Hold.Staff && m < 0; var fist = held == Hold.Cast ? Fist.Open : m > 0 ? empty ? Fist.Slack : held == Hold.Bow ? Fist.Hook : FistOf(held) : held == Hold.Bow || p.Shield ? Fist.Grip : both ? Fist.Thick : Fist.Slack; HandOf(s, plate ? kit.Of(Stuff.Leather, Read.Plain(0x3A3028), 0.9f) : glove ? belt : skin, m, h, (h - e).normalized, H, F, bulky ? 1.25f : p.Woman ? 0.90f : 1, naked && (p.Horns || p.Hide != Stuff.Skin) ? kit.Of(Stuff.Bone, Read.Plain(0x2A221E), 1, 0, 1, true) : -1, fist, glove || p.Hide != Stuff.Skin ? -1 : nails, glove); }
                if (!robe && !naked && !plate) { var br = s.Add(belt, 0.0095f); var tt = Turn.Along(h - e, Vector3.forward); br.Lumps.Add(Cone(Vector3.Lerp(e, h, 0.34f), Vector3.Lerp(e, h, 0.93f), 0.0335f * w, 0.0255f * w, F)); br.Lumps.Add(Band(Vector3.Lerp(e, h, 0.36f), 0.0325f * w, 0.0325f * w, 0.0060f, 0.0050f, F, 0.003f, tt)); br.Lumps.Add(Band(Vector3.Lerp(e, h, 0.90f), 0.0250f * w, 0.0250f * w, 0.0060f, 0.0045f, F, 0.003f, tt)); }
                if (plate)
                {
                    var axis = (h - e).normalized; var back = Statue.Unit(-Vector3.forward + V(m * 0.8f, 0, 0), Vector3.back); Shell(s, metal, rivet, Vector3.Lerp(e, h, 0.14f), Vector3.Lerp(e, h, 1.02f), V(m, 0, 0), t => (0.0345f - 0.0085f * Soft01(t * 1.15f) + 0.0075f * Bell(t, 1, 0.14f)) * al, 0.0030f, F); Cop(s, metal, rivet, e, -axis, back, Statue.Unit(Vector3.Cross(axis, back), Vector3.right) * m, 0.0385f * al, F);
                    { var q = HandSpace(M((h - e).normalized, m)); var hp = s.Add(metal, 0.0058f); hp.Lumps.Add(Ball(M(M(h, m) + q * V(0.001f, 0.0085f, 0.036f), m), V(0.0235f, 0.0085f, 0.0275f) * (bulky ? 1.2f : 1), H, 0.002f, new Turn(M(q.X, m), M(q.Y, m), M(q.Z, m)))); }
                    // shoulders in three overlapping plates with a rim
                    int plates0 = s.Corners.Count; Lames(s, metal, rivet, a + V(m * -0.014f, -0.004f, -0.001f), m, A, 0.0690f * (0.7f + 0.3f * b), 5, 0.95f, 0.28f, 3.1f, 0.0024f); Shouldered(s, plates0, A, a);
                }
            }
            if (p.Hat == Hat.Hood || p.Hat == Hat.Cowl) HoodOf(s, kit, p, form, kit.Of(Stuff.Cloth, p.Cap), trim, rivet, p.Hat == Hat.Cowl);
            Riches(s, kit, p, metal, rivet, belt, sh, b, arm); if (plate) Armour(s, kit, p, metal, rivet, belt, sh, b, thigh, knee, foot);
            bool trousers = dressed && p.Hide == Stuff.Skin; if (!p.Snake) LegsOf(s, kit, p, naked && !trousers ? skin : legs, naked && !trousers ? skin : plate ? metal : boots, belt, rivet, limb, thigh, knee, foot, naked && !trousers, robe);
            if (p.Undead && p.Hide == Stuff.Cloth) Linen(s, kit, p, limb, sh, d, arm, elbow, hand, thigh, knee, foot);
            // skirts, belts, straps
            if (robe)
            {
                RobeOf(s, kit, p, form, top, trim, rivet); if (p.Mantle && !p.Cloaked && p.Hat != Hat.Hood && p.Hat != Hat.Cowl) Capelet(s, kit, p, form, kit.Of(Stuff.Cloth, p.Cap.Any && p.Hat != Hat.None ? p.Cap : p.Trim, 0.95f), trim, rivet, new Vector2(0.0500f, 0.0520f), 0.836f, 0.175f, 0.98f, "mantle");
                var sash = s.Add(belt, 0.0100f); sash.Lumps.Add(Band(V(0, 0.602f, 0.001f), 0.0870f * (0.7f + 0.3f * b) * waist, 0.0690f * d, 0.0190f, 0.0070f, Spine)); Strap(s, belt, rivet, V(0.017f, 0.598f, 0.0760f * d), V(0.030f, 0.440f, 0.118f), 0.0120f); Buckle(s, rivet, V(0, 0.602f, 0.078f * d), 0.016f, Spine);
            }
            else if (!naked && !plate)
            {
                TunicOf(s, kit, p, form, top, trim, rivet);
                Belts(s, belt, rivet, b, d, waist, p.Seed); if ((p.Seed & 2) == 0 || p.Quiver) { var st = s.Add(belt, 0.0095f); st.Lumps.Add(Band(V(0, 0.700f, 0), 0.128f * sh, 0.0700f * d, 0.0100f, 0.0045f, Chest, 0.004f, Turn.Roll(-0.78f))); }
                if (p.Hat != Hat.Hood && p.Hat != Hat.Cowl) s.Add(trim, 0.0105f).Lumps.Add(Band(V(0, 0.829f, -0.012f), 0.0430f, 0.0420f, 0.0130f, 0.0070f, Chest, 0.004f, Turn.Nod(0.18f))); if (p.Mantle && !p.Cloaked && p.Hat != Hat.Hood && p.Hat != Hat.Cowl) Capelet(s, kit, p, form, kit.Of(Stuff.Cloth, p.Cap.Any && p.Hat != Hat.None ? p.Cap : p.Trim, 0.95f), trim, rivet, new Vector2(0.0500f, 0.0520f), 0.836f, 0.175f, 0.98f, "mantle");
            }
            else if (naked && !p.Snake) Loin(s, p.Top.Any && !Read.Near(p.Top.Color, p.Skin.Color, 50) ? trim : belt, belt, p.Dress == Dress.Rock ? 0 : 0.16f, d);
            if (p.Quiver) QuiverOf(s, kit, belt, rivet, trim);
        }

        /// <summary>What covers a chest that would be bare: a breastplate of bronze, scale mail or a leather jerkin, with collar, shoulder caps and straps.</summary>
        private static void Harness(Statue s, Kit kit, Person p, int vest, int style, int belt, int rivet, float sh, float d, float waist, Vector3 arm)
        {
            if (p.Undead) { for (int i = 0; i < 7; i++) { var w = s.Add(vest, 0.0125f); w.Lumps.Add(Band(V(0, 0.800f - i * 0.036f, -0.002f), (0.098f - 0.0045f * i) * sh, 0.0700f * d - 0.0012f * i, 0.0125f, 0.0060f, i < 4 ? Chest : Spine, 0.004f, Turn.Roll((i & 1) == 0 ? 0.16f : -0.13f))); } return; }
            var c = s.Add(style == 2 ? belt : rivet, 0.0095f); c.Lumps.Add(Band(V(0, 0.826f, -0.010f), 0.0560f * d, 0.0540f * d, 0.0110f, 0.0065f, Chest, 0.004f, Turn.Nod(0.16f))); c.Lumps.Add(Band(V(0, 0.612f, 0.001f), 0.0800f * d * waist, 0.0620f * d, 0.0075f, 0.0055f, Spine)); // rims at the neck and the waist
            if (style == 0) { var r = s.Add(vest, 0.0110f); r.Lumps.Add(Cone(V(0, 0.795f, 0.062f * d), V(0, 0.640f, 0.064f * d), 0.0075f, 0.0065f, Chest, 0.02f, Spine)); for (int i = 0; i < 3; i++) r.Lumps.Add(Band(V(0, 0.690f - 0.026f * i, 0.001f), (0.0885f - 0.003f * i) * d * waist, 0.0655f * d, 0.0105f, 0.0050f, Spine, 0.003f)); } else { foreach (float m in new[] { -1f, 1 }) { var r = s.Add(belt, 0.0095f); r.Lumps.Add(Band(V(0, 0.705f, 0), 0.1210f * sh, 0.0700f * d, 0.0095f, 0.0045f, Chest, 0.004f, Turn.Roll(m * 0.80f))); if (style == 1) break; } var k = V(0, 0.722f, 0.0720f * d); s.Loft(rivet, new[] { k - V(0, 0, 0.006f), k + V(0, 0, 0.004f) }, t => Vector2.one * 0.0205f, Statue.Circle10, Vector3.right, One(Chest), true, 175); }
            foreach (float m in new[] { -1f, 1 }) { int A = m > 0 ? RArm : LArm; var a = M(arm, m); var o = s.Add(vest, 0.0110f); for (int i = 0; i < 2; i++) { var q = a + V(m * (0.008f + 0.018f * i), 0.014f - 0.028f * i, 0); var t = Turn.Roll(m * (-0.30f - 0.2f * i)); o.Lumps.Add(Ball(q, V(0.0530f, 0.0370f, 0.0580f) * (0.55f + 0.45f * d), A, 0.003f, t)); o.Lumps.Add(Cut(Box(q + V(m * 0.004f, -0.032f * d, 0), V(0.12f, 0.022f, 0.12f), 0.002f, A, 0, t), 0.003f)); } }
        }

        /// <summary>A skirt goes with the legs under it.</summary>
        private static void Dressed(Part p, float hip, float much) { p.Hip = hip; p.Much = much; }

        private static void Buckle(Statue s, int slot, Vector3 at, float r, int bone) { var q = s.Add(slot, 0.0065f); q.Lumps.Add(Box(at, V(r, r * 1.05f, 0.0045f), 0.003f, bone)); q.Lumps.Add(Cut(Box(at, V(r * 0.60f, r * 0.60f, 0.02f), 0.002f, bone), 0.002f)); q.Lumps.Add(Box(at, V(r * 0.16f, r * 0.8f, 0.0045f), 0.002f, bone, 0.001f)); }
        /// <summary>The belt's loose end: a flat strap with a metal tip and holes.</summary>
        private static void Strap(Statue s, int belt, int rivet, Vector3 a, Vector3 b, float wide)
        {
            Vector3 On(float t) => Vector3.Lerp(a, b, t) + V(0, 0, 0.012f * (float)Math.Sin(t * 2.6) * (1 - t)); (int, int, float) Hold(float t) => (Hips, Front, Soft01(t * 1.2f)); s.Loft(belt, Curve(12, t => On(t)), t => new Vector2(wide, 0.0026f), Statue.Edge4, Vector3.right, Hold, false, 165); s.Loft(rivet, Curve(3, t => On(0.90f + 0.10f * t) + V(0, 0, 0.0004f)), t => new Vector2(wide * 1.06f, 0.0034f), Statue.Edge4, Vector3.right, Hold, false, 180);
            for (int i = 0; i < 3; i++) { var q = On(0.30f + 0.13f * i); s.Loft(rivet, new[] { q, q + V(0, 0, 0.0040f) }, t => Vector2.one * 0.0022f, Statue.Circle6, Vector3.right, Hold(0.30f + 0.13f * i) is var h ? (Func<float, (int, int, float)>)(t => h) : null, false, 180); }
        }
        private static void Belts(Statue s, int belt, int rivet, float b, float d, float waist, int seed)
        {
            var q = s.Add(belt, 0.0095f); float rx = 0.0880f * (0.7f + 0.3f * b) * waist, rz = 0.0690f * d; q.Lumps.Add(Band(V(0, 0.592f, 0), rx, rz, 0.0125f, 0.0058f, Hips)); q.Lumps.Add(Box(V(rx * 0.86f, 0.570f, rz * 0.62f), V(0.0180f, 0.0210f, 0.0130f), 0.006f, Hips, 0.003f, Turn.Yaw(0.8f))); q.Lumps.Add(Box(V(-rx * 0.80f, 0.568f, -rz * 0.70f), V(0.0220f, 0.0230f, 0.0140f), 0.006f, Hips, 0.003f, Turn.Yaw(-2.3f))); if ((seed & 1) == 0) q.Lumps.Add(Box(V(-rx * 0.95f, 0.572f, rz * 0.35f), V(0.0130f, 0.0190f, 0.0120f), 0.005f, Hips, 0.003f, Turn.Yaw(-1.2f))); Strap(s, belt, rivet, V(0.014f, 0.588f, rz + 0.007f), V(0.024f, 0.492f, 0.104f), 0.0095f); Buckle(s, rivet, V(0, 0.592f, rz + 0.0055f), 0.0150f, Hips);
        }
        private static void LegsOf(Statue s, Kit kit, Person p, int legs, int boots, int belt, int rivet, float limb, Vector3 thigh, Vector3 knee, Vector3 foot, bool naked, bool robe)
        {
            foreach (float m in new[] { -1f, 1 })
            {
                int T = m > 0 ? RThigh : LThigh, S = T + 1, F = T + 2; Vector3 a = M(thigh, m), k = M(knee, m), f = M(foot, m); var g = s.Add(legs, robe ? 0.022f : 0.0155f); if (!naked) { g.Rough = 0.002f; g.RoughSize = 38; } float lean = p.Dress == Dress.Plate ? 0.84f : robe ? 0.60f : 0.92f; if (robe) g.Lumps.Add(Cone(f + V(0, 0.030f, 0), f, 0.0200f * limb, 0.0215f * limb, S, 0.012f)); else { g.Lumps.Add(Cone(a + V(0, 0.01f, 0), k, 0.0540f * limb * lean, 0.0355f * limb * lean, T, 0.012f, T)); g.Lumps.Add(Cone(k, f, 0.0350f * limb * lean, 0.0215f * limb * lean, S, 0.012f)); } /* what a robe hides is not there */ if (!naked && !robe && p.Dress != Dress.Plate) Sleeve(s, legs, legs, a + V(0, 0.012f, 0), k, f, 0.0465f * limb, 0.0330f * limb, T, p.Seed + m * 3 + 20, 0.55f); else if (p.Dress != Dress.Plate && !robe) { g.Lumps.Add(Ball(Vector3.Lerp(k, f, 0.28f) + V(0, 0, -0.012f), V(0.031f, 0.060f, 0.032f) * limb, S, 0.02f)); g.Lumps.Add(Ball(Vector3.Lerp(a, k, 0.35f) + V(0, 0, 0.012f), V(0.040f, 0.075f, 0.036f) * limb, T, 0.02f)); g.Lumps.Add(Ball(k + V(0, 0, 0.014f), V(0.020f, 0.024f, 0.018f) * limb, S, 0.015f)); }
                var b = s.Add(boots, 0.0105f); if (!naked) { b.Lumps.Add(Cone(V(k.x, robe ? 0.092f : 0.225f, robe ? -0.004f : 0.004f), f + V(0, 0.01f, 0), (robe ? 0.0290f : 0.0385f) * limb, (robe ? 0.0270f : 0.0295f) * limb, S, 0.012f)); if (p.Dress != Dress.Plate && !robe) { var cuff = s.Add(belt, 0.0100f); cuff.Lumps.Add(Band(V(k.x, 0.222f, 0.004f), 0.0375f * limb, 0.0375f * limb, 0.0150f, 0.0060f, S, 0.004f, Turn.Nod(-0.12f))); cuff.Lumps.Add(Band(V(f.x, 0.085f, -0.006f), 0.0305f * limb, 0.0330f * limb, 0.0070f, 0.0050f, S, 0.004f, Turn.Nod(0.3f))); } }
                b.Lumps.Add(Ball(f + V(0, -0.012f, 0.000f), V(0.0270f, 0.0320f, 0.0330f) * (0.8f + 0.2f * limb), F, 0.012f)); b.Lumps.Add(Cone(f + V(0, -0.020f, 0.02f), f + V(m * 0.004f, -0.026f, 0.078f), 0.0265f, 0.0205f, F, 0.012f, -1, 1.15f)); b.Lumps.Add(Cut(Box(V(f.x, -0.05f, 0.03f), V(0.1f, 0.053f, 0.2f), 0.001f, F), 0.004f)); if (naked && p.Hide != Stuff.Skin) for (int i = -1; i <= 1; i++) { float x = i; s.Loft(kit.Of(Stuff.Bone, Read.Plain(0x2A221E), 1, 0, 1, true), Curve(3, t => f + V(m * 0.004f + x * 0.013f, -0.028f - 0.012f * t * t, 0.088f + 0.030f * t)), t => Vector2.one * 0.0085f * (1.05f - t), Statue.Circle6, Vector3.right, One(F), false); }
                if (!naked && p.Dress != Dress.Plate) { var so = s.Add(kit.Of(Stuff.Leather, Read.Plain(0x1A1411), 1, 0, 1, true), 0.014f); so.Lumps.Add(Box(f + V(m * 0.002f, -0.0425f, 0.030f), V(0.0275f, 0.0055f, 0.062f), 0.005f, F, 0, null)); }
            }
        }

        private static void Armour(Statue s, Kit kit, Person p, int metal, int rivet, int belt, float sh, float b, Vector3 thigh, Vector3 knee, Vector3 foot)
        {
            float d = 0.55f + 0.45f * b, limb = 0.8f + 0.2f * b; Cuirass(s, metal, rivet, sh, d, 0.7f + 0.3f * b, p.Rich); Belts(s, belt, rivet, b * 1.12f, d * 1.10f, 1, p.Seed);
            // plates over the thighs, knees, shins
            foreach (float m in new[] { -1f, 1 })
            {
                int T = m > 0 ? RThigh : LThigh, S = T + 1, F = T + 2; Vector3 k = M(knee, m), f = M(foot, m); foreach (float turn in new[] { 0.42f, 1.5708f, 2.72f })
                {
                    float a0 = m * turn, w = 0.052f * (0.7f + 0.3f * b); Vector3 Plate(float u, float v) { float a = a0 + (u - 0.5f) * 0.92f; float r = (0.088f + 0.030f * v) * (0.7f + 0.3f * b) + 0.004f * (float)Math.Sin(v * 9.4f); float drop = 0.118f - 0.030f * (2 * u - 1) * (2 * u - 1); return V((float)Math.Sin(a) * r, 0.578f - drop * v, (float)Math.Cos(a) * r * 0.80f * (0.6f + 0.4f * d)); } (int, int, float) On(float v) => (Hips, T, 0.35f + 0.5f * v);
                    s.Sheet(metal, 5, 6, Plate, (u, v) => On(v), (u, v) => 0.86f + 0.14f * (float)Math.Sin(v * 9.4f + 1)); s.Loft(rivet, Curve(14, t => t < 0.25f ? Plate(0, t * 4) : t < 0.75f ? Plate((t - 0.25f) * 2, 1) : Plate(1, (1 - t) * 4)), t => Vector2.one * 0.0042f, Statue.Circle6, Vector3.up, t => On(t < 0.25f ? t * 4 : t < 0.75f ? 1 : (1 - t) * 4), false, 180);
                }
                Shell(s, metal, rivet, Vector3.Lerp(M(thigh, m), k, 0.36f), Vector3.Lerp(M(thigh, m), k, 0.90f), Vector3.forward, t => (0.0520f - 0.0085f * t + 0.0025f * (float)Math.Sin(t * 3)) * limb, 0.0040f, T);
                Shell(s, metal, rivet, k + V(0, -0.024f, -0.002f), f + V(0, 0.020f, 0.001f), Vector3.forward, t => (0.0372f + 0.0050f * Bell(t, 0.24f, 0.26f) - 0.0085f * Soft01(t * 1.2f) + 0.0030f * Bell(t, 1, 0.12f)) * limb, 0.0055f, S);
                Cop(s, metal, rivet, k + V(0, 0, -0.002f), Vector3.up, Vector3.forward, V(m, 0, 0), 0.0440f * limb, S);
                // the foot in hoops, down to a blunt point
                for (int i = 5; i >= 0; i--) { float q = i; Vector3 Hoop(float u, float v) { double g = (u - 0.5) * 3.3; float at = -0.014f + 0.0215f * q + 0.0265f * v, z = Mathf.Clamp01((at + 0.01f) / 0.125f), wide = 0.0310f - 0.0125f * z * z * z, high = Mathf.Lerp(0.0300f, 0.0170f, Soft01(z * 1.15f)) - (z > 0.85f ? (z - 0.85f) * 0.05f : 0) + 0.0016f * (1 - v); return f + V((float)Math.Sin(g) * wide + m * 0.004f * z, -0.040f + Math.Max(0, (float)Math.Cos(g)) * high + 0.004f * Bell((float)g, 0, 0.25f), at); } s.Sheet(metal, 12, 3, Hoop, (u, v) => (F, F, 0), (u, v) => 0.74f + 0.26f * v); s.Loft(metal, Curve(13, t => Hoop(t, 1)), t => Vector2.one * 0.0017f, Statue.Circle6, Vector3.up, One(F), false, 195); }
                s.Add(metal, 0.0080f).Lumps.Add(Ball(f + V(m * 0.004f, -0.033f, 0.103f), V(0.0165f, 0.0125f, 0.0150f), F));
            }
            if (p.Tabard) { int cloth = kit.Of(Stuff.Cloth, p.Trim); foreach (float m in p.Cape ? new[] { 1f } : new[] { -1f, 1 }) s.Sheet(cloth, 4, 9, (u, v) => V((u - 0.5f) * (0.080f + 0.030f * v), 0.600f - 0.300f * v, m * (0.083f * d + 0.035f * v + 0.005f * (float)Math.Sin(u * 9 + v * 3))), (u, v) => (Hips, Hem, v), (u, v) => 0.9f + 0.1f * (float)Math.Sin(u * 14)); }
        }

        private static float Bell(float x, float at, float wide) { float n = (x - at) / wide; return (float)Math.Exp(-n * n); }
        /// <summary>Breast and back plate forged to a ridge, a gorget, hoops below the waist: thin steel with rolled edges, one piece over the other.</summary>
        private static void Cuirass(Statue s, int metal, int rivet, float sh, float d, float w, int rich)
        {
            Vector3 On(double a, float y, float off)
            {
                float t = Mathf.Clamp01((y - 0.612f) / 0.133f), up = Mathf.Clamp01((y - 0.752f) / 0.075f); t = t * t * (3 - 2 * t); float rx = Mathf.Lerp(0.0845f * w, 0.1030f * sh, t) * (1 - 0.30f * up * up), rz = Mathf.Lerp(0.0680f * d, 0.0850f * d, t) * (1 - 0.40f * up * up), c = (float)Math.Cos(a); bool front = c > 0; float ridge = front ? 0.0075f * Bell((float)Math.Sin(a), 0, 0.13f) * (1 - 0.5f * up) : -0.0045f * Bell((float)Math.Sin(a), 0, 0.10f), flute = rich > 1 ? 0.0011f * (float)Math.Cos(Math.Sin(a) * 34) * Bell(y, 0.690f, 0.055f) * Mathf.Clamp01(c * 2) : 0;
                return V((float)Math.Sin(a) * (rx + off), y, c * (rz + off + ridge + flute));
            }
            foreach (int side in new[] { 0, 1 })
            {
                // the arm's hole falls away at the sides
                double mid = side * Math.PI; const float half = 1.50f; float Top(float g) { float q = Math.Abs(g) / half; return Mathf.Lerp(side == 0 ? 0.806f : 0.824f, 0.728f, Soft01((q - 0.42f) / 0.50f)) + 0.012f * Bell(q, 0.42f, 0.16f); } const float low = 0.612f; Vector3 At(float u, float v, float off = 0) { float g = (2 * u - 1) * half; return On(mid + g, Mathf.Lerp(Top(g), low, v), 0.0035f + off - (side == 1 ? 0.0012f : 0)); }
                s.Sheet(metal, 48, 18, (u, v) => At(u, v), (u, v) => v < 0.6f ? (Chest, Chest, 0) : (Chest, Spine, Soft01((v - 0.6f) / 0.4f) * 0.7f), (u, v) => 0.90f + 0.10f * (float)Math.Sin(v * 3)); s.Loft(metal, Curve(44, t => At(t, 0, 0.0008f)), t => Vector2.one * 0.0036f, Statue.Circle8, Vector3.up, One(Chest), false, 195); s.Loft(rivet, Curve(44, t => At(t, 0.055f, 0.0008f)), t => Vector2.one * 0.0012f, Statue.Edge4, Vector3.up, One(Chest), false, 180);
                for (int i = 0; i < 7; i++) { float u = 0.08f + 0.14f * i; var q = At(u, 0.93f); var n = Statue.Unit(V(q.x, 0, q.z), Vector3.up); s.Loft(rivet, new[] { q - n * 0.001f, q + n * 0.0035f }, t => Vector2.one * 0.0036f * (1.1f - 0.5f * t), Statue.Circle6, Vector3.up, t => (Chest, Spine, 0.6f), false, 180); }
            }
            foreach (float m in new[] { -1f, 1 }) { var top = On(m * 0.72, 0.806f, 0.004f); var back = On(Math.PI - m * 0.72, 0.822f, 0.004f); s.Loft(rivet, Curve(10, t => Vector3.Lerp(top, back, t) + V(0, 0.030f * (float)Math.Sin(t * Math.PI), 0)), t => new Vector2(0.0085f, 0.0022f), Statue.Edge4, Vector3.right, One(Chest), false, 170); }
            // the gorget in two pieces
            for (int i = 0; i < 2; i++) { float k = i; Vector3 At(float u, float v) { double a = u * Tau; float q = k == 0 ? 0.0450f + 0.006f * v : 0.0505f + 0.040f * v * v + 0.006f * v; return V((float)Math.Sin(a) * q * 1.04f, (k == 0 ? 0.868f - 0.034f * v : 0.838f - 0.030f * v) - 0.006f * (float)Math.Cos(a) * v, -0.012f + (float)Math.Cos(a) * q * (k == 0 ? 1 : 0.92f)); } s.Sheet(metal, 30, 5, At, (u, v) => (Neck, Chest, k == 0 ? 0.4f + 0.6f * v : 1)); s.Loft(i == 0 ? rivet : metal, Curve(30, t => At(t, k == 0 ? 0 : 1)), t => Vector2.one * 0.0030f, Statue.Circle6, Vector3.up, t => (Neck, Chest, k == 0 ? 0.4f : 1), false, 190); }
            for (int i = 0; i < 4; i++) { float k = i; Vector3 At(float u, float v) { double a = u * Tau; float q = 0.0040f + 0.0022f * k + 0.0045f * v + (k + v) * 0.0020f; return On(a, 0.612f, q) + V(0, 0.018f - 0.021f * k - 0.027f * v - 0.004f * (float)Math.Cos(a), 0); } (int, int, float) Hold(float v) => (Spine, Hips, Mathf.Clamp01(0.25f + 0.25f * k)); s.Sheet(metal, 36, 4, At, (u, v) => Hold(v), (u, v) => 0.72f + 0.28f * v); s.Loft(metal, Curve(36, t => At(t, 1)), t => Vector2.one * 0.0024f, Statue.Circle6, Vector3.up, t => Hold(1), false, 195); }
        }
        /// <summary>A plate closed round a limb: a ridge along its front, a seam behind, both ends rolled.</summary>
        private static void Shell(Statue s, int metal, int rivet, Vector3 a, Vector3 b, Vector3 front, Func<float, float> r, float ridge, int bone)
        {
            var y = Statue.Unit(b - a, Vector3.down); var z = Statue.Unit(front - y * Vector3.Dot(front, y), Vector3.forward); var x = Vector3.Cross(y, z); Vector3 On(float u, float v, float off = 0) { double g = u * Tau; float c = -(float)Math.Cos(g), n = (float)Math.Sin(g), q = r(v) + off + (c > 0 ? ridge * Bell(n, 0, 0.16f) : 0); return Vector3.Lerp(a, b, v) + (x * n + z * c) * q; }
            s.Sheet(metal, 26, 9, (u, v) => On(1 - u, v), (u, v) => (bone, bone, 0), (u, v) => 0.90f + 0.10f * (float)Math.Sin(v * 3)); foreach (int e in new[] { 0, 1 }) { float v = e; s.Loft(metal, Curve(26, t => On(t, v)), t => Vector2.one * 0.0028f, Statue.Circle6, Vector3.up, One(bone), false, 195); s.Loft(rivet, Curve(26, t => On(t, 0.06f + 0.88f * v, 0.0006f)), t => Vector2.one * 0.0011f, Statue.Edge4, Vector3.up, One(bone), false, 175); }
            foreach (float side in new[] { 0.25f, 0.75f }) { s.Loft(metal, Curve(8, t => On(side, 0.08f + 0.84f * t, 0.0002f)), t => Vector2.one * 0.0010f, Statue.Edge4, z, One(bone), false, 90); foreach (float v in new[] { 0.22f, 0.78f }) { var q = On(side - 0.02f, v); var n = Statue.Unit(q - Vector3.Lerp(a, b, v), Vector3.up); s.Loft(rivet, new[] { q - n * 0.001f, q + n * 0.0030f }, t => Vector2.one * 0.0034f * (1.1f - 0.5f * t), Statue.Circle6, y, One(bone), false, 180); } }
        }
        /// <summary>A cap over a knee or elbow: a ridged bowl with a wing at its outer side.</summary>
        private static void Cop(Statue s, int metal, int rivet, Vector3 at, Vector3 up, Vector3 front, Vector3 side, float r, int bone)
        {
            Vector3 On(float u, float v) { double g = u * Tau; float q = v * 1.45f, n = (float)Math.Sin(q) * r; var c = side * ((float)Math.Cos(g) * n) + up * ((float)Math.Sin(g) * n * 0.95f) + front * ((float)Math.Cos(q) * r * 1.02f + 0.0045f * Bell((float)Math.Cos(g) * n, 0, 0.008f)); return at + c; }
            bool turn = Vector3.Dot(Vector3.Cross(side, up), front) > 0; s.Sheet(metal, 22, 7, (u, v) => On(turn ? 1 - u : u, v), (u, v) => (bone, bone, 0)); s.Loft(metal, Curve(22, t => On(t, 1)), t => Vector2.one * 0.0027f, Statue.Circle6, front, One(bone), false, 195);
            Vector3 Wing(float u, float v) { double g = (u - 0.5) * 2.5; float q = r * (0.35f + 0.75f * v) * (1 - 0.22f * v * (float)Math.Pow(Math.Abs(Math.Sin(g * 1.5)), 2)); return at + side * (r * (0.98f + 0.10f * v)) + up * ((float)Math.Sin(g) * q) - front * ((float)Math.Cos(g) * q - r * 0.30f); } s.Sheet(metal, 14, 4, Wing, (u, v) => (bone, bone, 0)); s.Loft(rivet, Curve(14, t => Wing(t, 1)), t => Vector2.one * 0.0018f, Statue.Circle6, side, One(bone), false, 190);
        }
        /// <summary>Bent plates over a shoulder, each lying on the next, with rolled rims and rivets.</summary>
        private static void Lames(Statue s, int hide, int rivet, Vector3 a, float m, int A, float R, int plates, float first, float step, float round, float shrink)
        {
            for (int i = plates - 1; i >= 0; i--)
            {
                float x = m, top = i == 0 ? -0.30f : first + step * (i - 1) - 0.10f, low = first + step * i, r0 = R - shrink * i; Vector3 On(float u, float v) { double g = (u - 0.5) * round; float h = Mathf.Lerp(top, low, v), o = r0 * (1 + 0.05f * v), up = (float)Math.Cos(Math.Min(h, 1.5708f)), side = (float)Math.Sin(Math.Min(h, 1.5708f)), down = Math.Max(0, h - 1.5708f); return a + V(x * (float)Math.Cos(g) * side * o, up * o * 0.92f - down * o, (float)Math.Sin(g) * side * o * 1.05f); }
                s.Sheet(hide, 20, 7, (u, v) => On(m > 0 ? 1 - u : u, v), (u, v) => (A, A, 0), (u, v) => 0.78f + 0.22f * v); s.Loft(hide, Curve(20, t => On(t, 1)), t => Vector2.one * 0.0029f, Statue.Circle6, Vector3.up, One(A), false, 190); s.Loft(rivet, Curve(20, t => { var q = On(0.03f + 0.94f * t, 0.84f); return a + (q - a) * 1.02f; }), t => Vector2.one * 0.0011f, Statue.Edge4, Vector3.up, One(A), false, 175); for (int j = 0; j < 2; j++) { var q = On(0.09f + 0.82f * j, 0.62f); var n = Statue.Unit(q - a, Vector3.up); s.Loft(rivet, new[] { q - n * 0.001f, q + n * 0.0035f }, t => Vector2.one * 0.0042f * (1.1f - 0.5f * t), Statue.Circle6, Vector3.right, One(A), false, 180); }
            }
        }
        /// <summary>What lies on a shoulder: above it stays with the chest, below it follows the arm.</summary>
        private static void Shouldered(Statue s, int from, int arm, Vector3 at) => s.Rebind(from, (q, pull) => { float t = 0.30f + 0.45f * Soft01((at.y + 0.035f - q.y) / 0.085f); pull[arm] = t; pull[Chest] = 1 - t; });
        private static void Loin(Statue s, int cloth, int belt, float len, float d = 1)
        {
            var q = s.Add(belt, 0.0105f); q.Lumps.Add(Band(V(0, 0.566f, 0), 0.090f * (0.6f + 0.4f * d), 0.0665f * d, 0.0150f, 0.0065f, Hips)); if (len <= 0) return; foreach (float m in new[] { -1f, 1 }) s.Sheet(cloth, 5, 7, (u, v) => V((u - 0.5f) * (0.125f - 0.030f * v), 0.572f - (len + 0.05f + 0.015f * (float)Math.Sin(u * 17)) * v, m * (0.072f * d + 0.045f * v - 0.030f * (u - 0.5f) * (u - 0.5f) * 4 + 0.006f * (float)Math.Sin(u * 12 + v * 2))), (u, v) => (Hips, Hem, v), (u, v) => 0.85f + 0.15f * (float)Math.Sin(u * 16));
        }

        private static void Skeleton(Statue s, int bone, Vector3 arm, Vector3 elbow, Vector3 hand, Vector3 thigh, Vector3 knee, Vector3 foot)
        {
            int At(float y) => y < 0.60f ? Hips : y < 0.69f ? Spine : y < 0.83f ? Chest : Neck; Vector3 Back(float y) => V(0, y, -0.026f - 0.012f * (float)Math.Sin((y - 0.55f) * 9)); void Long(Vector3 u, Vector3 v, float r, int b) => s.Loft(bone, Curve(14, t => Vector3.Lerp(u, v, t) + V(0, 0, 0.12f * r * (float)Math.Sin(t * Math.PI) * 4)), t => { float e = Math.Min(t, 1 - t); return Vector2.one * r * (e < 0.02f ? 0.55f : 0.62f + 0.78f * (float)Math.Exp(-e * e * 190)); }, Statue.Circle10, Vector3.right, One(b), false);
            // the spine, bead by bead, each with its thorn
            for (int i = 0; i < 12; i++) { float y = 0.560f + i * 0.0262f; int b = At(y); s.Loft(bone, Curve(4, t => Back(y + 0.0205f * t)), t => new Vector2(0.0140f, 0.0125f) * (t < 0.1f || t > 0.9f ? 1.1f : 0.86f), Statue.Circle8, Vector3.right, One(b), false); s.Loft(bone, new[] { Back(y + 0.012f), Back(y + 0.009f) + V(0, -0.004f, -0.022f) }, t => new Vector2(0.0040f, 0.0085f) * (1.1f - 0.6f * t), Statue.Circle6, Vector3.right, One(b), false); }
            // ribs that fall forward, the lowest two pairs loose
            for (int i = 0; i < 9; i++) { float y = 0.812f - i * 0.0205f, w = i == 0 ? 0.044f : i == 1 ? 0.064f : i < 6 ? 0.079f : 0.079f - (i - 5) * 0.0075f, deep = i == 0 ? 0.032f : 0.045f + 0.002f * Math.Min(i, 4), end = i < 7 ? 0.95f : 0.62f; foreach (float m in new[] { -1f, 1 }) s.Loft(bone, Curve(13, t => { double a = -1.5 + 3.0 * t * end; return V(m * w * (float)Math.Cos(a), y - 0.034f * t - (i > 4 ? 0.010f * t : 0), 0.004f + deep * (float)Math.Sin(a)); }), t => new Vector2(0.0040f, 0.0066f) * (1.05f - 0.25f * t), Statue.Circle6, Vector3.forward, One(Chest), false); }
            s.Loft(bone, new[] { V(0, 0.800f, 0.040f), V(0, 0.780f, 0.046f), V(0, 0.715f, 0.050f), V(0, 0.685f, 0.047f) }, t => new Vector2(0.0125f - 0.006f * t, 0.0045f), Statue.Circle8, Vector3.right, One(Chest), false);
            var t0 = s.Add(bone, 0.0088f); t0.Lumps.Add(Ball(V(0, 0.545f, -0.004f), V(0.066f, 0.034f, 0.040f), Hips, 0.01f)); t0.Lumps.Add(Cut(Ball(V(0, 0.560f, 0.026f), V(0.040f, 0.034f, 0.040f), Hips), 0.012f)); foreach (float m in new[] { -1f, 1 }) { t0.Lumps.Add(Cut(Ball(V(m * 0.026f, 0.524f, 0.012f), V(0.0125f, 0.014f, 0.05f), Hips), 0.004f)); t0.Lumps.Add(Ball(V(m * 0.054f, 0.572f, -0.006f), V(0.014f, 0.024f, 0.032f), Hips, 0.012f)); }
            foreach (float m in new[] { -1f, 1 })
            {
                int A = m > 0 ? RArm : LArm, F = A + 1, T = m > 0 ? RThigh : LThigh, S = T + 1, O = T + 2; Vector3 a = M(arm, m), e = M(elbow, m), h = M(hand, m), th = M(thigh, m), k = M(knee, m), f = M(foot, m); s.Loft(bone, Curve(8, t => Vector3.Lerp(V(m * 0.012f, 0.806f, 0.038f), a + V(0, 0.016f, 0), t) + V(0, 0.010f * (float)Math.Sin(t * Math.PI), 0.012f * (float)Math.Sin(t * 6))), t => Vector2.one * 0.0066f, Statue.Circle8, Vector3.up, One(Chest), false);
                s.Sheet(bone, 4, 5, (u, v) => V(m * (0.034f + 0.055f * u * (1 - 0.75f * v)), 0.812f - 0.100f * v, -0.056f - 0.010f * (float)Math.Sin(u * 3)), (u, v) => (Chest, Chest, 0)); // the shoulder blade
                Long(a, e, 0.0165f, A); Long(e + V(m * 0.006f, 0, 0.005f), h + V(m * 0.006f, 0, 0.004f), 0.0105f, F); Long(e - V(m * 0.007f, 0, 0.005f), h - V(m * 0.006f, 0, 0.004f), 0.0105f, F); Long(th + V(0, 0.006f, 0), k, 0.0215f, T); Long(k, f, 0.0170f, S); Long(k + V(m * 0.015f, -0.01f, -0.006f), f + V(m * 0.011f, 0, 0), 0.0065f, S);
                var g = s.Add(bone, 0.0085f); g.Lumps.Add(Ball(k + V(0, 0, 0.017f), V(0.013f, 0.015f, 0.008f), S, 0.004f)); g.Lumps.Add(Cone(f, f + V(0, -0.030f, 0.030f), 0.017f, 0.012f, O, 0.01f)); for (int i = -1; i <= 1; i++) g.Lumps.Add(Cone(f + V(i * 0.008f, -0.028f, 0.02f), f + V(i * 0.014f, -0.038f, 0.080f), 0.0075f, 0.0060f, O, 0.004f)); HandOf(s, bone, m, h, (h - e).normalized, A + 2, F, 0.84f, -1, m > 0 ? Fist.Grip : Fist.Slack);
            }
        }

        /// <summary>A mummy's linen: turns round every limb and the head, and ends that have come loose.</summary>
        private static void Linen(Statue s, Kit kit, Person p, float limb, float sh, float d, Vector3 arm, Vector3 elbow, Vector3 hand, Vector3 thigh, Vector3 knee, Vector3 foot)
        {
            int pale = kit.Of(Stuff.Cloth, p.Skin, 1.12f), old = kit.Of(Stuff.Cloth, p.Skin, 0.74f); int turn = 0; void Round(Vector3 u, Vector3 v, float r0, float r1, int n, int bone) { for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n; var w = s.Add((turn * 5 + 1) % 3 == 0 ? old : pale, 0.0125f); var q = Turn.Along(v - u, Vector3.forward) * Turn.Roll(((turn & 1) == 0 ? 0.30f : -0.24f) + 0.09f * (turn % 3)); float r = Mathf.Lerp(r0, r1, t); w.Lumps.Add(Band(Vector3.Lerp(u, v, t), r, r, 0.0115f, 0.0035f, bone, 0.003f, q)); turn++; } }
            foreach (float m in new[] { -1f, 1 }) { int A = m > 0 ? RArm : LArm, T = m > 0 ? RThigh : LThigh; Vector3 a = M(arm, m), e = M(elbow, m), h = M(hand, m), th = M(thigh, m), k = M(knee, m), f = M(foot, m); Round(Vector3.Lerp(a, e, 0.12f), e, 0.0385f * limb, 0.0320f * limb, 5, A); Round(e, h, 0.0325f * limb, 0.0235f * limb, 6, A + 1); Round(Vector3.Lerp(th, k, 0.15f), k, 0.0530f * limb, 0.0375f * limb, 7, T); Round(k, f, 0.0370f * limb, 0.0245f * limb, 8, T + 1); }
            foreach (var (y, tilt, r) in new[] { (0.972f, 0.10f, 0.0665f), (0.950f, -0.14f, 0.0725f), (0.893f, 0.12f, 0.0610f), (0.872f, -0.10f, 0.0535f) }) { var w = s.Add(turn++ % 2 == 0 ? pale : old, 0.0125f); w.Lumps.Add(Band(V(0, y, -0.004f), r * 0.90f, r * 1.07f, 0.0105f, 0.0032f, Head, 0.003f, Turn.Roll(tilt) * Turn.Nod(0.10f))); }
            void Loose(Vector3 at, Vector3 way, float len, int bone, int end, float k) => s.Sheet(k > 0.5f ? old : pale, 2, 10, (u, v) => at + way * (len * v) + V((u - 0.5f) * 0.022f * (1 - 0.3f * v) + 0.012f * (float)Math.Sin(v * 7 + k * 5), 0, 0.012f * (float)Math.Sin(v * 9 + k * 3)), (u, v) => (bone, end, v)); Loose(M(hand, 1) + V(0.012f, 0.03f, 0), V(0.10f, -1, -0.12f), 0.16f, RFore, RFore, 0.2f); Loose(M(elbow, -1), V(-0.15f, -1, -0.2f), 0.19f, LFore, LFore, 0.7f); Loose(V(0.05f * sh, 0.60f, -0.062f * d), V(0.05f, -1, -0.25f), 0.24f, Hips, Hem, 0.4f); Loose(V(-0.03f, 0.955f, -0.076f), V(-0.12f, -1, -0.35f), 0.15f, Head, Hood, 0.9f);
        }

        private static void QuiverOf(Statue s, Kit kit, int leather, int rivet, int feather)
        {
            Vector3 a = V(-0.055f, 0.640f, -0.092f), e = V(0.055f, 0.842f, -0.108f); var q = s.Add(leather, 0.0100f); q.Lumps.Add(Cone(a, e, 0.0235f, 0.0285f, Chest)); q.Lumps.Add(Cut(Cone(Vector3.Lerp(a, e, 0.8f), e + (e - a) * 0.4f, 0.018f, 0.024f, Chest), 0.003f)); var t = Turn.Along(e - a, Vector3.forward); var r = s.Add(rivet, 0.0080f); r.Lumps.Add(Band(e + (e - a) * 0.09f, 0.0280f, 0.0280f, 0.0045f, 0.0040f, Chest, 0.003f, t)); r.Lumps.Add(Band(Vector3.Lerp(a, e, 0.1f), 0.0245f, 0.0245f, 0.0045f, 0.0040f, Chest, 0.003f, t));
            int wood = kit.Of(Stuff.Wood, Read.Plain(0x7A5A3A), 1, 0, 1, true); for (int i = 0; i < 5; i++) { float g = i * 1.256f; var o = t.X * (float)Math.Cos(g) * 0.012f + t.Z * (float)Math.Sin(g) * 0.012f; Vector3 b = Vector3.Lerp(a, e, 0.9f) + o, c = e + (e - a).normalized * (0.075f + 0.008f * i) + o * 1.6f; s.Loft(wood, new[] { b, c }, x => Vector2.one * 0.0022f, Statue.Edge4, Vector3.right, One(Chest), true); var up = (c - b).normalized; for (int k = 0; k < 2; k++) { var side = k == 0 ? t.X : t.Z; s.Sheet(feather, 1, 2, (u, v) => c - up * (0.034f * v) + side * ((u - 0.5f) * 0.022f * (0.55f + 0.45f * v)), (u, v) => (Chest, Chest, 0)); } }
        }
        private static void ShieldOf(Statue s, Kit kit, Person p, int metal, int rivet, Vector3 at)
        {
            var c = at + V(-0.030f, 0.010f, 0.035f); bool round = (p.Seed & 1) == 1; int face = kit.Of(p.Arms.Hold == Hold.Axe || round ? Stuff.Wood : Metal(p.Metal.Color), p.Extra.Any ? p.Extra : p.Metal, 0.95f); var q = s.Add(face, 0.0105f); var rm = s.Add(rivet, 0.0090f); var t = Turn.Yaw(-0.35f);
            if (round) { q.Lumps.Add(Ball(c, V(0.112f, 0.112f, 0.024f), Off, 0, t)); q.Lumps.Add(Cut(Ball(c - t.Z * 0.018f, V(0.110f, 0.110f, 0.024f), Off, 0, t), 0.002f)); rm.Lumps.Add(Band(c, 0.1100f, 0.1100f, 0.0065f, 0.0060f, Off, 0.003f, new Turn(t.X, t.Z, -t.Y))); }
            else { q.Lumps.Add(Box(c + V(0, 0.018f, 0), V(0.0840f, 0.0900f, 0.0065f), 0.005f, Off, 0.03f, t, 0.06f, 0.026f)); var l = Cone(c + V(0, -0.05f, 0.004f), c + V(0, -0.150f, 0.000f), 0.070f, 0.006f, Off, 0.02f); l.X = t.Z; l.Size = V(0.13f, 1, 1); q.Lumps.Add(l); rm.Lumps.Add(Cone(c + t.Z * 0.032f + V(0, 0.105f, 0), c + t.Z * 0.026f + V(0, -0.120f, 0), 0.0060f, 0.0045f, Off)); rm.Lumps.Add(Cone(c + t * V(-0.078f, 0.040f, 0.006f), c + t * V(0, 0.040f, 0.034f), 0.0055f, 0.0060f, Off)); rm.Lumps.Add(Cone(c + t * V(0.078f, 0.040f, 0.006f), c + t * V(0, 0.040f, 0.034f), 0.0055f, 0.0060f, Off)); }
            rm.Lumps.Add(Ball(c + t.Z * (round ? 0.018f : 0.030f) + V(0, round ? 0 : 0.040f, 0), V(0.0260f, 0.0260f, 0.0200f), Off, 0.004f, t));
        }

        // ---- what they hold: modelled upright, the grip in the hand

        private static void Weapons(Statue s, Kit kit, Person p, Rig r, Vector3 right, Vector3 at)
        {
            var w = p.Arms; if (w.Apart || w.Hold == Hold.None || w.Hold == Hold.Claws || w.Hold == Hold.Cast) return; int bone = w.Hold == Hold.Bow ? Off : Weapon; bool lit = Read.Vivid(w.Blade.Color) > 0.42f && !Warm(w.Blade.Color); // a blade of a strong colour is magic
            int blade = kit.Of(lit ? Stuff.Crystal : Metal(w.Blade.Color), w.Blade, 1, lit ? 0.7f : 0), haft = kit.Of(Read.Greyish(w.Haft.Color) && Read.Light(w.Haft.Color) > 0.45f ? Stuff.Steel : Warm(w.Haft.Color) && Read.Light(w.Haft.Color) > 0.55f ? Stuff.Gold : Stuff.Wood, w.Haft), wrap = kit.Of(Stuff.Leather, Read.Plain(0x3A281B), 1, 0, 1, true), gold = kit.Of(Stuff.Gold, Read.Plain(0xBF9440), 1, 0, 1, true), gem = kit.Of(Stuff.Crystal, w.Gem, 1, 1.1f); var rnd = new System.Random(p.Seed + 5); var B = One(bone); Vector3 Up(float y) => at + V(0, y, 0);
            void Gem(Vector3 c, float r0) => s.Loft(gem, new[] { c + V(0, -r0 * 1.25f, 0), c + V(0, -r0 * 0.35f, 0), c + V(0, r0 * 0.45f, 0), c + V(0, r0 * 1.45f, 0) }, t => Vector2.one * r0 * (t < 0.1f || t > 0.9f ? 0.06f : t < 0.5f ? 0.92f : 0.80f), Statue.Circle6, Vector3.right, B, true);
            switch (w.Hold)
            {
                case Hold.Sword: case Hold.Dagger: case Hold.Katana:
                {
                    bool kat = w.Hold == Hold.Katana, dag = w.Hold == Hold.Dagger; float len = dag ? 0.205f : kat ? 0.470f : 0.440f, wide = dag ? 0.0140f : kat ? 0.0105f : 0.0195f, thick = kat ? 0.0040f : 0.0050f, g0 = kat ? -0.085f : -0.030f, g1 = 0.034f;
                    s.Loft(blade, Curve(9, t => Up(g1 + 0.006f + len * t) + V(0, 0, kat ? -0.050f * t * t : 0)), t => new Vector2(wide * (t > 0.86f ? (1.001f - t) / 0.14f : dag ? 1.05f - 0.25f * t : 1 - 0.18f * t), thick * (t > 0.9f ? (1.02f - t) / 0.12f : 1)), kat ? Statue.Edge4 : Statue.Edge6, Vector3.forward, B, true, 175); s.Loft(wrap, Curve(8, t => Up(Mathf.Lerp(g0, g1, t))), t => Vector2.one * (0.0072f + 0.0008f * (float)Math.Sin(t * 50)), Statue.Circle8, Vector3.right, B, false);
                    if (kat) s.Loft(gold, new[] { Up(g1), Up(g1 + 0.007f) }, t => Vector2.one * 0.0215f, Statue.Circle10, Vector3.right, B, true, 190); else { float gw = dag ? 0.032f : 0.058f; s.Loft(haft, Curve(6, t => Up(g1 + 0.004f + 0.014f * (2 * t - 1) * (2 * t - 1)) + V(0, 0, gw * (2 * t - 1))), t => new Vector2(0.0085f, 0.0065f + 0.004f * Math.Abs(2 * t - 1)), Statue.Edge6, Vector3.right, B, true, 180); s.Loft(gold, Curve(4, t => Up(g0 - 0.022f + 0.022f * t)), t => Vector2.one * 0.0125f * (float)Math.Sqrt(Math.Max(0.02, 1 - (2 * t - 1) * (2 * t - 1))), Statue.Circle8, Vector3.right, B, false, 170); } break;
                }
                case Hold.Wand:
                    s.Loft(haft, Curve(9, t => Up(-0.055f + 0.250f * t) + V(0, 0, 0.004f * (float)Math.Sin(t * 5))), t => Vector2.one * (0.0085f - 0.003f * t + 0.0012f * (float)Math.Sin(t * 30)), Statue.Circle8, Vector3.right, B, false); s.Loft(wrap, Curve(5, t => Up(-0.030f + 0.060f * t)), t => Vector2.one * 0.0098f, Statue.Circle8, Vector3.right, B, false); for (int i = 0; i < 3; i++) { float a = i * 2.094f; s.Loft(gold, Curve(6, t => Up(0.188f + 0.055f * t) + V((float)Math.Cos(a), 0, (float)Math.Sin(a)) * 0.022f * (float)Math.Sin(0.3f + t * 2.6f)), t => Vector2.one * 0.0045f * (1.1f - t), Statue.Circle6, Vector3.right, B, false); } Gem(Up(0.224f), 0.0150f); break;
                case Hold.Staff:
                {
                    float wob = 0.006f; s.Loft(haft, Curve(16, t => Up(-0.560f + 0.950f * t) + V(wob * (float)Math.Sin(t * 9 + 1), 0, wob * (float)Math.Cos(t * 7))), t => Vector2.one * (0.0098f + 0.0015f * (float)Math.Sin(t * 37) + 0.003f * t), Statue.Circle8, Vector3.right, B, false); s.Loft(wrap, Curve(8, t => Up(-0.050f + 0.100f * t)), t => Vector2.one * 0.0140f, Statue.Circle8, Vector3.right, B, false); s.Loft(gold, Curve(2, t => Up(-0.566f + 0.045f * t)), t => Vector2.one * 0.0135f, Statue.Circle8, Vector3.right, B, true); s.Loft(gold, Curve(3, t => Up(0.350f + 0.035f * t)), t => Vector2.one * (0.0170f + 0.004f * (float)Math.Sin(t * 3)), Statue.Circle8, Vector3.right, B, true, 190);
                    int prongs = 3 + rnd.Next(2); for (int i = 0; i < prongs; i++) { float a = i * 6.2832f / prongs; var o = V((float)Math.Cos(a), 0, (float)Math.Sin(a)); s.Loft(rnd.Next(2) == 0 ? gold : haft, Curve(8, t => Up(0.375f + 0.125f * t) + o * (0.046f * (float)Math.Sin(0.25f + t * 2.55f))), t => Vector2.one * 0.0085f * (1.08f - t), Statue.Circle6, Vector3.right, B, false, 170); } Gem(Up(0.448f), 0.0275f); break;
                }
                case Hold.Spear: s.Loft(haft, Curve(10, t => Up(-0.50f + 1.00f * t)), t => Vector2.one * 0.0088f, Statue.Circle8, Vector3.right, B, false); s.Loft(blade, Curve(5, t => Up(0.490f + 0.140f * t)), t => new Vector2(0.024f * (t < 0.3f ? 0.35f + t * 2.2f : (1.005f - t) * 1.43f), 0.0065f * (1.05f - t)), Statue.Edge4, Vector3.right, B, true, 190); s.Loft(wrap, Curve(4, t => Up(0.450f + 0.05f * t)), t => Vector2.one * 0.0120f, Statue.Circle8, Vector3.right, B, false); break;
                case Hold.Axe:
                    s.Loft(haft, Curve(8, t => Up(-0.10f + 0.40f * t) + V(0, 0, 0.008f * (float)Math.Sin(t * 5))), t => Vector2.one * 0.0095f, Statue.Circle8, Vector3.right, B, false); s.Loft(wrap, Curve(4, t => Up(-0.04f + 0.08f * t)), t => Vector2.one * 0.0115f, Statue.Circle8, Vector3.right, B, false); foreach (float m in p.Heavy ? new[] { -1f, 1 } : new[] { 1f }) s.Loft(blade, Curve(5, t => Up(0.255f) + V(0, 0, m * (0.006f + 0.090f * t))), t => new Vector2(0.024f + 0.062f * t * t, 0.0100f * (1.03f - t)), Statue.Edge6, Vector3.up, B, true, 185); if (!p.Heavy) s.Loft(blade, Curve(2, t => Up(0.255f) + V(0, 0, -0.045f * t)), t => new Vector2(0.017f * (1.05f - t), 0.009f * (1.05f - t)), Statue.Edge4, Vector3.up, B, true, 185); break;
                case Hold.Bow:
                {
                    Vector3 Limb(float t, float m) => at + V(0, m * (0.035f + 0.300f * (float)Math.Sin(t * 1.35f)), 0.022f + 0.030f * (float)Math.Sin(t * 3.1f) - 0.112f * t * t + 0.045f * (float)Math.Pow(t, 6)); r.Joint[Nock] = V(at.x, at.y, Limb(0.97f, 1).z); foreach (float m in new[] { -1f, 1 }) { s.Loft(haft, Curve(12, t => Limb(t, m)), t => new Vector2(0.0115f - 0.0062f * t, 0.0078f - 0.0035f * t), Statue.Circle6, Vector3.right, B, false, 150); s.Loft(gold, Curve(2, t => Limb(0.93f + 0.07f * t, m)), t => Vector2.one * 0.0068f, Statue.Circle6, Vector3.right, B, true); var tip = Limb(0.97f, m); int str = kit.Of(Stuff.Cloth, Read.Plain(0xD8D0BC), 1, 0, 1, true); s.Loft(str, new[] { tip, r.Joint[Nock] + V(0, 0, 0) }, t => Vector2.one * 0.0016f, Statue.Edge4, Vector3.right, t => (Off, Nock, t), true); }
                    s.Loft(wrap, Curve(6, t => at + V(0, -0.045f + 0.090f * t, 0.020f)), t => Vector2.one * (0.0125f - 0.003f * (float)Math.Sin(t * 3.1f)), Statue.Circle8, Vector3.right, B, false); break;
                }
            }
        }
    }
}
