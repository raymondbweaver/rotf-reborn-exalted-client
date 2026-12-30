using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Which model shows an item in the interface, and how it is turned. Weapons and abilities are the ones WeaponsForge makes for the hand; armour, rings, amulets, keys,
    /// bottles and the like are made here, for pictures only: they stand round 0 and look toward -z. Null: its picture says it best (IconRelief).
    /// </summary>
    public static partial class Sculptor
    {
        public struct Look3 { public float Yaw, Pitch, Roll, Stout; }

        public static Statue Icon(string name, int kind, int tier, Flat f, int seed, out Look3 look)
        {
            look = new Look3 { Yaw = 22, Pitch = 16 }; int solid = 0; for (int i = 0; i < f.Px.Length; i++) if (f.Px[i].a > 90) solid++; if (solid < 4) return null;
            switch (kind)
            {
                case ISword: look = new Look3 { Yaw = 66, Roll = 45, Stout = 1.75f }; break; case IDagger: look = new Look3 { Yaw = 66, Roll = 45, Stout = 1.15f }; break; case IKatana: look = new Look3 { Yaw = 66, Roll = 45, Stout = 1.7f }; break; case IWaki: look = new Look3 { Yaw = 66, Roll = 45, Stout = 1.35f }; break; case IStaff: look = new Look3 { Yaw = 30, Pitch = 12, Roll = 45, Stout = 1.75f }; break; case IWand: case IScepter: look = new Look3 { Yaw = 30, Pitch = 12, Roll = 45, Stout = 1.35f }; break;
                case IBow: look = new Look3 { Yaw = 72, Pitch = 0, Roll = 40 }; break; case IShield: look = new Look3 { Yaw = 155, Pitch = 6 }; break; case ITome: look = new Look3 { Yaw = 30, Pitch = 16, Roll = -6 }; break; case ISpell: look = new Look3 { Yaw = 20, Pitch = 10, Roll = 14 }; break; case ISeal: look = new Look3 { Yaw = 20, Pitch = 6 }; break;
                case IQuiver: look = new Look3 { Yaw = 30, Pitch = 14, Roll = 28 }; break; case IHelm: look = new Look3 { Yaw = 32, Pitch = 8 }; break; case ISkull: look = new Look3 { Yaw = 30, Pitch = 10 }; break; case ITrap: look = new Look3 { Yaw = 24, Pitch = 38 }; break; case IStar: look = new Look3 { Yaw = 16, Pitch = 62 }; break; case ILute: look = new Look3 { Yaw = 24, Pitch = 4, Roll = 38 }; break; case IOrb: case IPrism: case IPoison: look = new Look3 { Yaw = 20, Pitch = 14 }; break;
                case 13: look = new Look3 { Yaw = 24, Pitch = 6 }; return Crafted(name, kind, f, seed, true, out _) ?? Garment(name, kind, tier, f, seed);
                case 6: case 7: case 14: look = new Look3 { Yaw = 20, Pitch = 8 }; return Crafted(name, kind, f, seed, true, out _) ?? Garment(name, kind, tier, f, seed); case 9: { look = new Look3 { Yaw = 20, Pitch = 14 }; var own = Crafted(name, kind, f, seed, true, out _); if (own != null) return own; } look = new Look3 { Yaw = 22, Pitch = 16 }; return Jewel(name, tier, f, seed, ref look); case 10: look = new Look3 { Yaw = 30, Pitch = 24 }; return Crafted(name, kind, f, seed, true, out _); default: return null;
            }
            return Item(name, kind, f, seed, true, out _);
        }

        private static Statue Done(Statue s, Kit k, float high) { s.Slots = k.Slots.ToArray(); s.High = high; s.Wide = high; s.Goal = 14000; s.Fire(); return s; }
        private static Statue Fresh() { var s = new Statue { Rig = new Rig() }; for (int i = 0; i < 3; i++) s.Rig.Bone(Vector3.zero, 0); return s; }

        // ---- armour, as on a stand

        private static Statue Garment(string name, int kind, int tier, Flat f, int seed)
        {
            var s = Fresh(); var k = new Kit(); var r = new Read(f); var words = ShotStyle.Words(name); bool Is(params string[] any) { foreach (string w in any) if (words.Contains(w)) return true; return false; }
            var main = r.All(0, c => Read.Light(c) > 0.09f); if (!main.Any) main = r.All(); var second = r.All(0, c => !Read.Near(c, main.Color, 46) && Read.Light(c) > 0.09f); if (!second.Any) second = Read.Plain(kind == 14 ? 0xC09A4A : kind == 6 ? 0x6A4A2E : 0xB08C46); var vivid = r.All(0, c => Strong(c) && !Read.Near(c, main.Color, 60)); var gem = vivid.Any ? vivid : Strong(main.Color) ? main : Read.Plain(0x58A8FF);
            int rich = tier < 0 ? 3 : tier < 4 ? 0 : tier < 8 ? 1 : tier < 11 ? 2 : 3; var weave = Is("dragon", "dragonhide", "dragonscale", "drake", "wyvern", "wyrmhide", "snake", "basilisk", "hydra", "leviathan", "chimera") ? Stuff.Scale : Is("bearskin", "wolfskin", "minotaur", "lycaon", "griffon", "hippogriff", "roc", "yeti") ? Stuff.Fur : Is("bone", "bonemail", "boneplate") ? Stuff.Bone : (Stuff?)null;
            bool goldish = Goldish(second.Color) || !Read.Greyish(second.Color) && !Strong(second.Color); int dark = k.Of(Stuff.Leather, Read.Plain(0x14100E)), metal = k.Of(goldish ? Stuff.Gold : Stuff.Steel, goldish ? Goldish(second.Color) ? second : Read.Plain(0xC29A4C) : second), stone = k.Of(Stuff.Crystal, gem, 1.15f, rich > 1 ? 1.1f : 0.5f);
            if (kind == 13) Mantle(s, k, main, second, metal, stone, dark); else if (kind == 14) Robe(s, k, main, second, metal, stone, dark, rich, seed); else if (kind == 7) Cuirass(s, k, main, second, weave, metal, stone, dark, rich, seed); else Jerkin(s, k, main, second, weave, metal, stone, dark, rich, seed);
            return Done(s, k, 0.62f);
        }

        private static void Set(Statue s, int gold, int gem, Vector3 at, float q, int sides = 8)
        {
            s.Loft(gold, Curve(20, t => at + V(Cs(t * Tau) * q * 1.18f, Sn(t * Tau) * q * 1.18f, 0)), t => Vector2.one * q * 0.26f, Statue.Circle6, Vector3.forward, thing, false, 175); s.Loft(gem, new[] { at + V(0, 0, q * 0.35f), at - V(0, 0, q * 0.10f), at - V(0, 0, q * 0.70f) }, t => Vector2.one * q * (t < 0.7f ? 1.02f : 0.50f), Statue.Circle(sides), Vector3.right, thing, true, 160);
        }

        /// <summary>A cloak on nobody: hood up, open in front a little, hanging in deep folds from a clasp.</summary>
        private static void Mantle(Statue s, Kit k, Swatch main, Swatch second, int metal, int stone, int dark)
        {
            int cloth = k.Of(Stuff.Cloth, main), hem = k.Of(Stuff.Cloth, second, 0.9f); var b = s.Add(cloth, 0.0080f); var L = b.Lumps; b.Rough = 0.0012f; b.RoughSize = 40;
            L.Add(Skirt(V(0, 0.150f, 0), 0.42f, new Vector2(0.092f, 0.062f), new Vector2(0.190f, 0.120f), 8, 0.0150f, 0, 0, 0.85f)); L.Add(Ball(V(0, 0.150f, 0), V(0.112f, 0.062f, 0.070f), 0, 0.04f)); L.Add(Ball(V(0, 0.262f, -0.010f), V(0.066f, 0.078f, 0.070f), 0, 0.03f)); L.Add(Cone(V(0, 0.31f, -0.030f), V(0, 0.27f, -0.085f), 0.040f, 0.012f, 0, 0.03f)); L.Add(Cut(Ball(V(0, 0.252f, 0.052f), V(0.043f, 0.056f, 0.052f), 0), 0.012f));
            var n = s.Add(dark, 0.010f); n.Lumps.Add(Ball(V(0, 0.252f, 0.014f), V(0.050f, 0.062f, 0.048f), 0)); s.Loft(hem, Curve(26, t => V(Cs(t * Tau) * 0.046f, 0.252f + Sn(t * Tau) * 0.059f, 0.050f)), t => Vector2.one * 0.0075f, Statue.Circle6, Vector3.forward, thing, false, 150);
            Set(s, metal, stone, V(0, 0.176f, 0.074f), 0.016f);
        }

        private static void Robe(Statue s, Kit k, Swatch main, Swatch second, int metal, int stone, int dark, int rich, int seed)
        {
            int cloth = k.Of(Stuff.Cloth, main), under = k.Of(Stuff.Cloth, second, 0.92f), deep = k.Of(Stuff.Cloth, main, 0.62f);
            var b = s.Add(cloth, 0.0080f); var L = b.Lumps; b.Rough = 0.0012f; b.RoughSize = 40; L.Add(Skirt(V(0, 0.02f, 0), 0.34f, new Vector2(0.088f, 0.062f), new Vector2(0.196f, 0.128f), 9, 0.0125f, 0, 0, 0.85f)); L.Add(Ball(V(0, 0.155f, 0), V(0.112f, 0.080f, 0.066f), 0, 0.03f)); L.Add(Cone(V(0, 0.13f, 0), V(0, 0.01f, 0), 0.068f, 0.062f, 0, 0.03f, -1, 1.34f));
            foreach (float m in new[] { -1f, 1 })
            {
                Vector3 a = V(m * 0.106f, 0.188f, 0), e = V(m * 0.186f, 0.055f, -0.012f), h = V(m * 0.226f, -0.060f, -0.030f); L.Add(Cone(V(m * 0.04f, 0.212f, 0), a, 0.040f, 0.048f, 0, 0.03f)); L.Add(Cone(a, e, 0.048f, 0.048f, 0, 0.022f)); L.Add(Cone(e, h, 0.046f, 0.066f, 0, 0.014f)); L.Add(Cut(Cone(Vector3.Lerp(e, h, 0.72f), h + (h - e) * 0.7f, 0.036f, 0.074f, 0), 0.004f)); // a wide sleeve, open below
                var i = s.Add(deep, 0.010f); i.Lumps.Add(Cone(e, Vector3.Lerp(e, h, 0.70f), 0.036f, 0.050f, 0)); var w = (h - e).normalized; var x = Vector3.Cross(w, Vector3.forward).normalized; var y = Vector3.Cross(w, x); var c = h + w * 0.040f; s.Loft(under, Curve(26, t => c + (x * Cs(t * Tau) + y * Sn(t * Tau)) * 0.0725f), t => new Vector2(0.0085f, 0.0150f), Statue.Circle8, w, thing, false, 150);
            }
            L.Add(Cut(Cone(V(0, 0.262f, 0.01f), V(0, 0.150f, -0.076f), 0.036f, 0.012f, 0), 0.012f));
            var n = s.Add(dark, 0.010f); n.Lumps.Add(Ball(V(0, 0.190f, 0.006f), V(0.052f, 0.030f, 0.040f), 0));
            // the hood lies back on the shoulders, a mantle over them
            var c0 = s.Add(rich > 0 ? under : cloth, 0.0078f); c0.Lumps.Add(Skirt(V(0, 0.236f, 0.002f), 0.112f, new Vector2(0.050f, 0.040f), new Vector2(0.158f, 0.100f), 7, 0.0085f, 0, 0, 0.62f)); c0.Lumps.Add(Cut(Skirt(V(0, 0.205f, 0.002f), 0.14f, new Vector2(0.036f, 0.030f), new Vector2(0.140f, 0.080f), 0, 0, 0, 0, 0.66f), 0.004f)); c0.Lumps.Add(Cut(Cone(V(0, 0.250f, -0.030f), V(0, 0.105f, -0.120f), 0.030f, 0.026f, 0), 0.010f));
            var hood = s.Add(cloth, 0.0085f); hood.Lumps.Add(Band(V(0, 0.236f, 0.010f), 0.0560f, 0.0520f, 0.0200f, 0.0170f, 0, 0.01f, Turn.Nod(0.42f))); hood.Lumps.Add(Ball(V(0, 0.232f, 0.066f), V(0.056f, 0.044f, 0.036f), 0, 0.02f));
            // a stole down the front, the sash, the hem
            float Z(float y) { float t = Mathf.Clamp01((0.02f - y) / 0.34f), q = (float)Math.Pow(t, 0.85); return -(y > 0.02f ? Mathf.Lerp(0.066f, 0.076f, (y - 0.02f) / 0.12f) : 0.066f + (0.128f - 0.066f) * q) - 0.0045f; }
            s.Sheet(under, 6, 26, (u, v) => { float y = Mathf.Lerp(0.105f, -0.312f, v), x = (u - 0.5f) * Mathf.Lerp(0.050f, 0.088f, v); return V(x, y, Z(y) - 0.006f * (1 - 3 * x * x / 0.006f) - 0.004f); }, (u, v) => (0, 0, 0), (u, v) => 0.92f + 0.08f * Sn(v * 15));
            foreach (float m in new[] { -1f, 1 }) s.Loft(metal, Curve(24, t => { float y = Mathf.Lerp(0.108f, -0.314f, t), x = m * Mathf.Lerp(0.026f, 0.045f, t); return V(x, y, Z(y) - 0.0085f); }), t => new Vector2(0.0045f, 0.0036f), Statue.Circle6, Vector3.right, thing, false, 170); s.Loft(metal, new[] { V(-0.046f, -0.314f, Z(-0.314f) - 0.008f), V(0, -0.316f, Z(-0.314f) - 0.014f), V(0.046f, -0.314f, Z(-0.314f) - 0.008f) }, t => new Vector2(0.005f, 0.0045f), Statue.Circle6, Vector3.up, thing, false, 170);
            var belt = s.Add(k.Of(Stuff.Leather, Read.Plain(0x4A3020)), 0.0075f); belt.Lumps.Add(Band(V(0, 0.012f, 0), 0.0905f, 0.0680f, 0.0165f, 0.0085f, 0, 0.004f)); Set(s, metal, stone, V(0, 0.012f, -0.0830f), 0.0205f, 6);
            if (rich > 0) for (int i = 0; i < 4 + rich; i++) { float y = -0.055f - 0.040f * i; s.Loft(stone, new[] { V(0, y, Z(y) - 0.0075f), V(0, y, Z(y) - 0.0165f) }, t => Vector2.one * 0.0125f, Statue.Edge4, Vector3.right, thing, true, 180); }
            if (rich > 1) { Set(s, metal, stone, V(0, 0.150f, -0.0960f), 0.0190f); foreach (float m in new[] { -1f, 1 }) s.Loft(metal, Curve(16, t => V(m * (0.022f + 0.105f * t), 0.158f + 0.044f * Sn(t * 1.9f), -0.092f + 0.060f * t * t)), t => Vector2.one * 0.0046f * (1 + 0.3f * Sn(t * 90)), Statue.Circle6, Vector3.up, thing, false, 170); }
            if (rich > 2) foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 2; i++) { float q = i; s.Loft(metal, Curve(8, t => V(m * (0.112f + 0.075f * t), 0.196f - 0.012f * q + (0.080f - 0.036f * q) * t * t, 0.002f + 0.014f * q)), t => new Vector2(0.023f, 0.0058f) * (1.04f - t), Statue.Edge6, Vector3.forward, thing, true, 180); }
        }

        /// <summary>The trunk that leather and plate go round.</summary>
        private static void Trunk(Part p, float wide, float deep, float waist)
        {
            var L = p.Lumps; L.Add(Ball(V(0, 0.150f, 0), V(0.128f * wide, 0.098f, 0.080f * deep), 0, 0.03f)); L.Add(Cone(V(0, 0.120f, 0), V(0, -0.035f, 0), 0.082f * deep, 0.070f * deep * waist, 0, 0.05f, -1, 1.40f)); foreach (float m in new[] { -1f, 1 }) L.Add(Cone(V(m * 0.060f, 0.236f, 0.004f), V(m * 0.105f, 0.205f, 0.002f), 0.030f, 0.040f, 0, 0.03f));
        }
        private static void Holes(Part p, float neck) { var L = p.Lumps; L.Add(Cut(Ball(V(0, 0.270f, -0.008f), V(neck, 0.062f, 0.060f), 0), 0.010f)); L.Add(Cut(Box(V(0, -0.150f, 0), V(0.3f, 0.075f, 0.3f), 0.004f, 0), 0.006f)); }

        private static void Jerkin(Statue s, Kit k, Swatch main, Swatch second, Stuff? weave, int metal, int stone, int dark, int rich, int seed)
        {
            int hide = k.Of(weave ?? Stuff.Leather, main), second_ = k.Of(Stuff.Leather, second, 0.92f), strap = k.Of(Stuff.Leather, Read.Plain(Read.Light(main.Color) > 0.25f ? 0x3A2618 : 0x7A5636)); var b = s.Add(hide, 0.0078f); Trunk(b, 1, 0.98f, 0.92f); Holes(b, 0.056f); if (weave == Stuff.Fur) { b.Rough = 0.0045f; b.RoughSize = 90; } var n = s.Add(dark, 0.010f); n.Lumps.Add(Ball(V(0, 0.170f, 0.004f), V(0.064f, 0.050f, 0.046f), 0));
            // the opening down the breast, laced
            b.Lumps.Add(Cut(Cone(V(0, 0.250f, -0.092f), V(0, 0.070f, -0.092f), 0.022f, 0.005f, 0), 0.006f)); int lace = k.Of(Stuff.Leather, Read.Plain(0xC9A874)); for (int i = 0; i < 4; i++) foreach (float m in new[] { -1f, 1 }) { float y = 0.190f - 0.030f * i, w = 0.026f - 0.004f * i; s.Loft(lace, Curve(6, t => V(m * w * (1 - 2 * t), y - 0.026f * t, -0.090f - 0.006f * Sn(t * 3.14f))), t => Vector2.one * 0.0034f, Statue.Circle6, Vector3.forward, thing, false, 160); }
            // shoulders of overlapping leaves
            foreach (float m in new[] { -1f, 1 }) { var a = V(m * 0.128f, 0.196f, 0); int leaves = 2 + Math.Min(rich, 2); for (int i = 0; i < leaves; i++) { var o = s.Add(i % 2 == 0 ? hide : second_, 0.0070f); var q = a + V(m * (0.014f + 0.020f * i), 0.010f - 0.036f * i, 0); var t = Turn.Roll(m * (-0.38f - 0.18f * i)); o.Lumps.Add(Ball(q, V(0.058f - 0.002f * i, 0.042f, 0.072f - 0.003f * i), 0, 0.003f, t)); o.Lumps.Add(Cut(Box(q + V(m * 0.004f, -0.038f, 0), V(0.12f, 0.027f, 0.12f), 0.002f, 0, 0, t), 0.004f)); } if (rich > 0) for (int i = 0; i < 3; i++) Stud(s, metal, a + V(m * (0.020f + 0.012f * i), 0.034f - 0.022f * i, -0.052f + 0.004f * i), 0.0068f); if (rich > 2) for (int i = 0; i < 2; i++) { float q = i; s.Loft(metal, Curve(6, t => a + V(m * (0.022f + 0.050f * t + 0.02f * q), 0.040f + (0.070f - 0.03f * q) * t, -0.012f + 0.02f * q)), t => Vector2.one * 0.0135f * (1.04f - t), Statue.Circle8, Vector3.forward, thing, false, 175); } }
            // a belt across, one round the waist, flaps below it
            s.Loft(strap, Curve(22, t => { float x = Mathf.Lerp(0.104f, -0.092f, t), y = Mathf.Lerp(0.215f, 0.005f, t); return V(x, y, -0.082f * (float)Math.Sqrt(Math.Max(0.1, 1 - x * x / 0.0235)) - 0.0075f); }), t => new Vector2(0.0150f, 0.0050f), Statue.Square, V(0.6f, 0.8f, 0), thing, true, 165); Buckle(s, metal, V(0.032f, 0.138f, -0.094f), 0.0185f, 0);
            for (int row = 0; row < 2; row++) for (int i = 0; i < 9; i++) { float a = (i + 0.5f * row - 4) * 0.42f, rx = 0.112f + 0.012f * row, rz = 0.084f + 0.010f * row; if (Math.Abs(a) > 1.95f) continue; var side = V(Cs(a), 0, Sn(a)); var o = V(Sn(a) * rx, 0, -Cs(a) * rz); float len = 0.108f + 0.026f * (1 - row) + 0.010f * Cs(i * 2.1f); float d = row; s.Loft(row == 0 ? second_ : hide, Curve(7, t => V(o.x * (1 + 0.18f * t), -0.040f - 0.006f * d - len * t, o.z * (1 + 0.22f * t))), t => new Vector2(0.0245f * (t > 0.82f ? 0.55f + 2.5f * (1 - t) : 1), 0.0052f), Statue.Edge6, side, thing, true, 165); if (rich > 0 && row == 1) Stud(s, metal, V(o.x * 1.16f, -0.040f - len * 0.78f, o.z * 1.20f - 0.006f), 0.0058f); }
            var belt = s.Add(strap, 0.0070f); belt.Lumps.Add(Band(V(0, -0.038f, 0), 0.1080f, 0.0800f, 0.0170f, 0.0090f, 0, 0.004f)); Buckle(s, metal, V(0, -0.038f, -0.0915f), 0.0235f, 0); if (rich > 1) Set(s, metal, stone, V(-0.052f, 0.110f, -0.0880f), 0.0150f, 6);
            var trim = s.Add(second_, 0.0070f); trim.Lumps.Add(Band(V(0, 0.224f, 0), 0.0600f, 0.0560f, 0.0095f, 0.0090f, 0, 0.004f, Turn.Nod(-0.30f)));
        }
        private static void Stud(Statue s, int slot, Vector3 at, float r) => s.Loft(slot, new[] { at + V(0, 0, r * 0.8f), at, at - V(0, 0, r * 0.75f) }, t => Vector2.one * r * (1.05f - 0.65f * t * t), Statue.Circle8, Vector3.right, thing, false, 185);

        private static void Cuirass(Statue s, Kit k, Swatch main, Swatch second, Stuff? weave, int metal, int stone, int dark, int rich, int seed)
        {
            var stuff = weave ?? (Goldish(main.Color) ? Stuff.Gold : Stuff.Steel); int plate = k.Of(stuff, main), lame = k.Of(stuff, main, 0.80f), rim = metal, mail = k.Of(Stuff.Steel, Read.Plain(0x5C626C), 0.8f, 0, 0.5f), cloth = k.Of(Stuff.Cloth, Strong(second.Color) ? second : Strong(main.Color) ? main : Read.Plain(0x7A2226), 0.8f);
            var b = s.Add(plate, 0.0072f); Trunk(b, 1.02f, 1.04f, 0.90f); foreach (float m in new[] { -1f, 1 }) { b.Lumps.Add(Ball(V(m * 0.052f, 0.146f, -0.040f), V(0.060f, 0.052f, 0.046f), 0, 0.016f)); for (int i = 0; i < 2; i++) b.Lumps.Add(Ball(V(m * 0.024f, 0.058f - i * 0.040f, -0.058f), V(0.024f, 0.021f, 0.022f), 0, 0.014f)); } b.Lumps.Add(Cone(V(0, 0.196f, -0.084f), V(0, -0.045f, -0.078f), 0.006f, 0.008f, 0, 0.016f)); Holes(b, 0.058f); b.Lumps.Add(Cut(Box(V(0, 0.094f, -0.110f), V(0.09f, 0.0028f, 0.05f), 0.002f, 0, 0, null, 0, 0.012f), 0.005f));
            var n = s.Add(dark, 0.010f); n.Lumps.Add(Ball(V(0, 0.170f, 0.004f), V(0.066f, 0.050f, 0.050f), 0)); var g = s.Add(rim, 0.0070f); g.Lumps.Add(Band(V(0, 0.236f, -0.002f), 0.0590f, 0.0560f, 0.0180f, 0.0060f, 0, 0.004f, Turn.Nod(-0.18f)));
            // shoulders: a great shell and lames below it, edged
            foreach (float m in new[] { -1f, 1 })
            {
                var a = V(m * 0.140f, 0.205f, 0); float big = 1 + 0.07f * rich; for (int i = 2; i >= 0; i--) { var o = s.Add(i == 0 ? plate : lame, 0.0070f); var q = a + V(m * (0.008f + 0.013f * i), 0.012f - 0.036f * i, 0); var t = Turn.Roll(m * (-0.30f - 0.16f * i)); o.Lumps.Add(Ball(q, V(0.071f - 0.005f * i, i == 0 ? 0.060f : 0.045f, 0.086f - 0.005f * i) * big, 0, 0.003f, t)); o.Lumps.Add(Cut(Box(q + V(m * 0.006f, -0.046f, 0) * big, V(0.13f, 0.032f, 0.14f), 0.002f, 0, 0, t), 0.004f)); }
                var e = a + V(m * 0.010f, -0.0035f, 0); var tr = Turn.Roll(m * -0.30f); s.Loft(rim, Curve(40, t => { var q = V(Cs(t * Tau) * 0.0720f * big, 0, Sn(t * Tau) * 0.0872f * big); return e + tr.X * q.x + tr.Z * q.z; }), t => new Vector2(0.0052f, 0.0068f), Statue.Circle6, Vector3.up, thing, false, 175);
                if (rich > 0) { var c = a + V(m * 0.036f, 0.030f, -0.058f) * big; Stud(s, rim, c, 0.0125f); if (rich > 1) Stone(s, stone, c - V(0, 0, 0.010f), 0.0100f, 0.020f, 6); } if (rich > 2) for (int i = 0; i < 3; i++) { float q = i - 1; s.Loft(rim, Curve(6, t => a + V(m * (0.030f + 0.058f * t), 0.056f + 0.078f * t - 0.02f * q * q * t, q * (0.030f + 0.014f * t))), t => Vector2.one * 0.0165f * (1.04f - t), Statue.Circle8, Vector3.forward, thing, false, 175); }
            }
            // chain below, tassets over it, a strip of cloth
            var c1 = s.Add(mail, 0.0085f); c1.Lumps.Add(Skirt(V(0, -0.040f, 0), 0.120f, new Vector2(0.104f, 0.078f), new Vector2(0.132f, 0.100f), 8, 0.006f, 0, 0, 0.9f)); for (int j = 0; j < 3; j++) { var o = s.Add(j == 0 ? plate : lame, 0.0070f); float y = -0.034f - 0.030f * j; o.Lumps.Add(Skirt(V(0, y, 0), 0.040f, new Vector2(0.106f + 0.010f * j, 0.081f + 0.008f * j), new Vector2(0.122f + 0.011f * j, 0.094f + 0.009f * j), 0, 0, 0, 0, 1, 0.0045f)); if (rich > 0) o.Lumps.Add(Cut(Cone(V(0, y - 0.052f, -0.05f), V(0, y - 0.052f, -0.16f), 0.018f, 0.018f, 0), 0.006f)); }
            s.Sheet(cloth, 4, 14, (u, v) => V((u - 0.5f) * (0.062f + 0.012f * v), -0.045f - 0.165f * v - (v > 0.9f ? 0.10f * (v - 0.9f) * (1 - Math.Abs(u - 0.5f) * 2) : 0), -0.108f - 0.020f * v - 0.005f * Sn(u * 8 + v * 4)), (u, v) => (0, 0, 0), (u, v) => 0.82f + 0.18f * Sn(u * 9 + v * 3)); var belt = s.Add(rim, 0.0070f); belt.Lumps.Add(Band(V(0, -0.038f, 0), 0.1060f, 0.0815f, 0.0105f, 0.0080f, 0, 0.004f)); Set(s, rim, stone, V(0, -0.038f, -0.0960f), 0.0200f, 6);
            if (rich > 0) { foreach (float m in new[] { -1f, 1 }) s.Loft(rim, Curve(18, t => { float x = m * (0.012f + 0.098f * t), y = 0.098f + 0.012f * Sn(t * 3) + 0.020f * t; return V(x, y, -0.0880f * (float)Math.Sqrt(Math.Max(0.05, 1 - x * x / 0.0172)) - 0.0035f); }), t => new Vector2(0.0042f, 0.0050f), Statue.Circle6, Vector3.up, thing, false, 175); s.Loft(rim, Curve(10, t => V(0, Mathf.Lerp(0.205f, -0.020f, t), -0.0905f - 0.006f * Sn(t * 3.1f) + 0.004f * t)), t => new Vector2(0.0050f, 0.0045f), Statue.Circle6, Vector3.right, thing, false, 175); }
            if (rich > 1) Set(s, rim, stone, V(0, 0.150f, -0.0985f), 0.0225f);
        }

        // ---- the fourth slot

        private static Statue Jewel(string name, int tier, Flat f, int seed, ref Look3 look)
        {
            var words = ShotStyle.Words(name); bool Is(params string[] any) { foreach (string w in any) if (words.Contains(w)) return true; return false; } var r = new Read(f); if (r.Solid < 3) return null; var place = PlaceOf(name, f);
            var main = r.All(0, c => Read.Light(c) > 0.09f); if (!main.Any) main = r.All(); // a ring wears its stone on top, a chain below
            bool hangs = place == Place.Chest; Swatch Part(bool first, int rank, Func<Color32, bool> which) => (hangs != first) ? r.Main(-9, 0, 9, 0.42f, rank, which) : r.Main(-9, 0.48f, 9, 1, rank, which); var band = Part(false, 0, c => Read.Light(c) > 0.12f); if (!band.Any) band = main; var gem = Part(true, 0, c => Read.Vivid(c) > 0.3f && !Read.Near(c, band.Color, 50) && Read.Light(c) > 0.08f); if (!gem.Any) gem = Part(true, 0, c => !Read.Near(c, band.Color, 50) && Read.Light(c) > 0.10f); if (!gem.Any) gem = r.All(0, c => Strong(c) && !Read.Near(c, band.Color, 40)); if (!gem.Any) gem = main; if (Read.Near(gem.Color, band.Color, 40)) band = Read.Plain(0xB9924A);
            var s = Fresh(); var k = new Kit(); int metal = k.Of(Goldish(band.Color) || Brown(band.Color) || Read.Hue(band.Color) > 33 && Read.Hue(band.Color) < 68 && !Read.Greyish(band.Color) ? Stuff.Gold : Stuff.Steel, band), stone = k.Of(Stuff.Crystal, gem, 1.15f, 0.7f), small = k.Of(Stuff.Crystal, Read.Plain(0xEAF4FF), 1, 0.2f), dark = k.Of(Stuff.Steel, band, 0.45f); int rich = tier < 0 ? 4 : tier < 2 ? 0 : tier < 3 ? 1 : tier < 4 ? 2 : tier < 5 ? 3 : 4;
            switch (place)
            {
                case Place.Finger:
                {
                    look = new Look3 { Yaw = 28, Pitch = 24, Roll = 8 }; const float R = 0.105f; s.Loft(metal, Curve(56, t => V(Cs(t * Tau - 1.5708f) * R, Sn(t * Tau - 1.5708f) * R, 0)), t => { float up = 0.5f - 0.5f * Cs(t * Tau); return new Vector2(0.0125f + 0.0050f * up, 0.0165f + 0.0135f * up * up); }, Ring(14, a => 1), Vector3.forward, thing, false, 160);
                    if (rich > 0) foreach (float m in new[] { -1f, 1 }) s.Loft(dark, Curve(20, t => V(m * Cs(t * 1.5f - 0.6f) * (R + 0.0135f), Sn(t * 1.5f - 0.6f) * (R + 0.0135f), 0)), t => new Vector2(0.0045f, 0.0085f), Statue.Circle6, Vector3.forward, thing, false, 130);
                    var top = V(0, R + 0.016f, 0); float q = 0.036f + 0.0055f * rich; s.Loft(metal, new[] { top - V(0, 0.016f, 0), top, top + V(0, 0.018f, 0), top + V(0, 0.024f, 0) }, t => Vector2.one * q * (0.52f + 0.58f * t), Statue.Circle(18), Vector3.right, thing, false, 170); Stone(s, stone, top + V(0, 0.030f, 0), q, q * 1.35f, 8, 0.42f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.7854f; s.Loft(metal, Curve(5, t => top + V(Cs(a) * q * (0.98f + 0.10f * Sn(t * 3.1f) - 0.22f * t * t), 0.006f + 0.046f * t * q / 0.040f, Sn(a) * q * (0.98f + 0.10f * Sn(t * 3.1f) - 0.22f * t * t))), t => Vector2.one * 0.0068f * (1.1f - 0.45f * t), Statue.Circle8, Vector3.right, thing, false, 175); }
                    for (int i = 1; i <= Math.Min(rich, 3); i++) foreach (float m in new[] { -1f, 1 }) { float a = 1.5708f - m * (0.44f + 0.235f * i); var at = V(Cs(a), Sn(a), 0) * (R + 0.017f); Stone(s, rich > 3 ? stone : small, at, 0.0135f - 0.0020f * i, 0.021f, 6, 0.5f); } if (rich > 3) foreach (float m in new[] { -1f, 1 }) s.Loft(metal, Curve(9, t => V(m * (0.030f + 0.058f * t), R + 0.012f + 0.058f * t * t - 0.004f * t, 0)), t => new Vector2(0.0125f * (1.05f - t), 0.016f * (1.05f - t)), Statue.Circle8, Vector3.forward, thing, false, 175); return Done(s, k, 0.30f);
                }
                case Place.Chest:
                {
                    look = new Look3 { Yaw = 16, Pitch = 6 }; s.Loft(metal, Curve(90, t => { float a = t * Tau; return V(Sn(a) * 0.092f * (1 - 0.25f * (1 - Cs(a)) * 0.5f), 0.028f + Cs(a) * 0.103f, 0.012f * Cs(a)); }), t => new Vector2(0.0062f, 0.0056f) * (1 + 0.42f * Sn(t * 270)), Statue.Circle6, Vector3.forward, thing, false, 165); s.Loft(metal, Curve(14, t => V(Cs(t * Tau) * 0.013f, -0.088f + Sn(t * Tau) * 0.013f, -0.003f)), t => Vector2.one * 0.0042f, Statue.Circle6, Vector3.forward, thing, false, 170); var c = V(0, -0.156f, -0.004f);
                    if (Is("medal", "trophy")) { s.Loft(metal, new[] { c + V(0, 0, 0.011f), c + V(0, 0, 0.008f), c - V(0, 0, 0.006f), c - V(0, 0, 0.010f) }, t => Vector2.one * 0.066f * (t > 0.1f && t < 0.9f ? 1 : 0.93f), Statue.Circle(30), Vector3.right, thing, true, 165); for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 1.5708f; s.Loft(metal, new[] { c + V(0, 0, -0.010f), c + V(Cs(a), Sn(a), 0) * 0.046f + V(0, 0, -0.010f) }, t => new Vector2(0.019f * (1.02f - t), 0.007f), Statue.Edge4, V(-Sn(a), Cs(a), 0), thing, true, 185); } }
                    else { float q = 0.054f; Set(s, metal, stone, c, q, 10); for (int i = 0; i < 8; i++) { float a = i * 0.7854f; var o = V(Cs(a), Sn(a), 0); s.Loft(metal, new[] { c + o * q * 1.20f, c + o * q * (i % 2 == 0 ? 1.62f : 1.40f) }, t => Vector2.one * 0.0088f * (1.05f - t * 0.8f), Statue.Circle6, Vector3.forward, thing, false, 175); } if (rich > 2) foreach (float m in new[] { -1f, 1 }) Stone(s, stone, V(m * 0.046f, -0.056f, -0.004f), 0.0130f, 0.030f, 6); } return Done(s, k, 0.36f);
                }
                case Place.Belt:
                {
                    if (Is("key")) { look = new Look3 { Yaw = 24, Pitch = 6, Roll = 38 }; Key(s, k, metal, stone); return Done(s, k, 0.34f); }
                    if (Is("egg")) { look = new Look3 { Yaw = 20, Pitch = 10 }; Egg(s, k, r, main); return Done(s, k, 0.24f); }
                    if (Is("horn")) { look = new Look3 { Yaw = 18, Pitch = 10 }; Horn(s, k, main, metal); return Done(s, k, 0.30f); }
                    if (Is("skull")) { look = new Look3 { Yaw = 30, Pitch = 10 }; return Item(name, ISkull, f, seed, true, out _); } if (Is("bottle", "water")) { look = new Look3 { Yaw = 20, Pitch = 12 }; return Item(name, IPoison, f, seed, true, out _); } return null;
                }
                case Place.Head:
                    look = new Look3 { Yaw = 26, Pitch = 20 }; if (Is("helmet", "helm", "horns")) { look.Pitch = 8; return Item(name, IHelm, f, seed, true, out _); } if (Is("hat", "cap")) { look = new Look3 { Yaw = 180 - 24, Pitch = 10 }; return Trinket(name, 9, f, seed); }
                    {
                        const float R = 0.110f; var o = new[] { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) }; s.Loft(metal, Curve(60, t => V(Cs(t * Tau) * R, 0, Sn(t * Tau) * R)), t => new Vector2(0.024f, 0.0060f), o, Vector3.up, thing, false, 150); foreach (float y in new[] { -0.024f, 0.022f }) s.Loft(metal, Curve(60, t => V(Cs(t * Tau) * R * 1.03f, y, Sn(t * Tau) * R * 1.03f)), t => new Vector2(0.0060f, 0.0070f) * (1 + (y < 0 ? 0.25f * Sn(t * Tau * 30) : 0)), Statue.Circle8, Vector3.up, thing, false, 175);
                        for (int i = 0; i < 10; i++) { float a = i * Tau / 10 - 1.5708f, high = i % 2 == 0 ? 0.105f : 0.062f; var way = V(Cs(a), 0, Sn(a)); var at = way * R; s.Loft(metal, Curve(8, t => at + way * (0.020f * t * t) + V(0, 0.016f + high * t, 0)), t => new Vector2(0.0285f * (1.03f - t) * (1 + 0.45f * Sn(t * 3.1f)), 0.0060f), Statue.Edge6, V(-way.z, 0, way.x), thing, true, 180); var tip = at + way * 0.021f + V(0, 0.018f + high, 0); Knob(s, metal, tip, i % 2 == 0 ? 0.0095f : 0.0070f, 1); if (i % 2 == 0) { float q = i == 0 ? 0.0165f : 0.0110f; var c = at * 1.06f + V(0, i == 0 ? 0.012f : 0, 0); s.Loft(stone, new[] { c - way * 0.004f, c + way * 0.004f, c + way * (0.004f + q * 0.6f) }, t => Vector2.one * q * (t < 0.7f ? 1 : 0.45f), Statue.Circle8, Vector3.up, thing, true, 160); } } return Done(s, k, 0.26f);
                    }
                case Place.Face:
                {
                    look = new Look3 { Yaw = 24, Pitch = 6 }; var m = s.Add(k.Of(Goldish(main.Color) ? Stuff.Gold : Stuff.Bone, main), 0.0052f); var L = m.Lumps; L.Add(Ball(V(0, 0.010f, 0.030f), V(0.084f, 0.112f, 0.088f), 0)); L.Add(Ball(V(0, -0.060f, -0.012f), V(0.050f, 0.050f, 0.046f), 0, 0.03f)); L.Add(Cone(V(0, 0.030f, -0.058f), V(0, -0.016f, -0.074f), 0.010f, 0.016f, 0, 0.022f)); foreach (float x in new[] { -1f, 1 }) { L.Add(Cone(V(x * 0.012f, 0.044f, -0.054f), V(x * 0.058f, 0.056f, -0.028f), 0.013f, 0.009f, 0, 0.014f)); L.Add(Ball(V(x * 0.044f, -0.022f, -0.028f), V(0.026f, 0.020f, 0.022f), 0, 0.02f)); if (Is("anubis")) { L.Add(Cone(V(x * 0.050f, 0.095f, 0.010f), V(x * 0.066f, 0.215f, 0.004f), 0.028f, 0.006f, 0, 0.018f)); } }
                    L.Add(Cut(Box(V(0, 0, 0.100f), V(0.2f, 0.3f, 0.086f), 0.004f, 0), 0.004f)); L.Add(Cut(Ball(V(0, 0.004f, 0.034f), V(0.072f, 0.100f, 0.074f), 0), 0.003f)); foreach (float x in new[] { -1f, 1 }) L.Add(Cut(Ball(V(x * 0.034f, 0.020f, -0.058f), V(0.0205f, 0.0115f, 0.05f), 0, 0, Turn.Roll(x * 0.18f)), 0.004f)); L.Add(Cut(Box(V(0, -0.062f, -0.060f), V(0.026f, 0.0045f, 0.04f), 0.003f, 0), 0.003f)); var behind = s.Add(k.Of(Stuff.Leather, Read.Plain(0x0C0A0A)), 0.010f); behind.Lumps.Add(Ball(V(0, 0.004f, 0.030f), V(0.066f, 0.092f, 0.060f), 0)); s.Loft(stone, new[] { V(0, 0.078f, -0.050f), V(0, 0.078f, -0.060f), V(0, 0.078f, -0.066f) }, t => Vector2.one * 0.0150f * (t < 0.7f ? 1 : 0.4f), Statue.Edge4, Vector3.right, thing, true, 170); foreach (float x in new[] { -1f, 1 }) s.Loft(metal, Curve(14, t => V(x * (0.018f + 0.058f * t), 0.078f - 0.018f * t * t, -0.052f + 0.062f * t * t)), t => new Vector2(0.0050f, 0.0044f), Statue.Circle6, Vector3.up, thing, false, 170); return Done(s, k, 0.26f);
                }
                case Place.Wrist: { look = new Look3 { Yaw = 30, Pitch = 22, Roll = 16 }; var o = new[] { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) }; s.Loft(metal, Curve(44, t => V(Cs(t * Tau) * 0.066f, 0, Sn(t * Tau) * 0.066f)), t => new Vector2(0.078f, 0.0065f), o, Vector3.up, thing, false, 150); foreach (float m in new[] { -1f, 1 }) s.Loft(dark, Curve(60, t => V(Cs(t * Tau) * 0.0735f, m * 0.040f + 0.010f * Sn(t * Tau * 7), Sn(t * Tau) * 0.0735f)), t => Vector2.one * 0.0042f, Statue.Circle6, Vector3.up, thing, false, 140); foreach (float y in new[] { -0.076f, 0.078f }) s.Loft(metal, Curve(36, t => V(Cs(t * Tau) * 0.069f, y, Sn(t * Tau) * 0.069f)), t => new Vector2(0.0088f, 0.0110f), Statue.Circle8, Vector3.up, thing, false, 175); Set(s, metal, stone, V(0, 0.004f, -0.0705f), 0.0260f); for (int i = -1; i < 2; i += 2) Stone(s, small, V(0, 0.048f * i, -0.0700f - 0.002f * i), 0.0095f, 0.018f, 6); return Done(s, k, 0.22f); }
                default: return null;
            }
        }

        private static void Key(Statue s, Kit k, int metal, int stone)
        {
            s.Loft(metal, Rise(16, -0.150f, 0.055f), t => Vector2.one * (0.0125f + 0.0045f * (t < 0.06f || t > 0.92f ? 1 : 0)), Statue.Circle(12), Vector3.right, thing, false, 165); for (int i = 0; i < 3; i++) { float a = i * 2.0944f + 1.5708f; var c = V(Cs(a) * 0.034f, 0.105f + Sn(a) * 0.034f, 0); s.Loft(metal, Curve(20, t => c + V(Cs(t * Tau) * 0.026f, Sn(t * Tau) * 0.026f, 0)), t => Vector2.one * 0.0098f, Statue.Circle8, Vector3.forward, thing, false, 170); }
            Set(s, metal, stone, V(0, 0.105f, -0.006f), 0.0175f, 6); var b = s.Add(metal, 0.0050f); b.Lumps.Add(Box(V(0.034f, -0.118f, 0), V(0.030f, 0.026f, 0.0075f), 0.003f, 0)); b.Lumps.Add(Cut(Box(V(0.050f, -0.118f, 0), V(0.016f, 0.005f, 0.03f), 0.001f, 0), 0.002f)); b.Lumps.Add(Cut(Box(V(0.036f, -0.134f, 0), V(0.005f, 0.008f, 0.03f), 0.001f, 0), 0.002f)); foreach (float y in new[] { 0.055f, 0.030f, -0.090f }) s.Loft(metal, Rise(3, y - 0.005f, y + 0.005f), t => Vector2.one * 0.0200f, Statue.Circle(14), Vector3.right, thing, true, 175);
        }
        private static void Egg(Statue s, Kit k, Read r, Swatch main)
        {
            var spot = r.All(0, c => !Read.Near(c, main.Color, 46)); int shell = k.Of(Stuff.Bone, main), dots = k.Of(Stuff.Bone, spot.Any ? spot : main, spot.Any ? 1 : 0.7f); float Wide(float t) => 0.082f * (float)Math.Pow(Math.Max(0.0005, Math.Sin(t * 3.14159)), 0.62) * (1.10f - 0.26f * t); s.Loft(shell, Rise(34, -0.105f, 0.115f), t => Vector2.one * Wide(t), Statue.Circle(36), Vector3.right, thing, false);
            for (int i = 0; i < 22; i++) { float t = 0.12f + 0.76f * ((i * 0.618f) % 1), a = i * 2.4f, w = Wide(t); var o = V(Cs(a), 0.15f, Sn(a)); var at = V(Cs(a) * w, Mathf.Lerp(-0.105f, 0.115f, t), Sn(a) * w); s.Loft(dots, new[] { at - o * 0.004f, at + o * 0.0022f }, u => Vector2.one * (0.0085f + 0.006f * ((i * 7) % 5) / 5f), Ring(12, b => 1 + 0.18f * Sn(b * 3 + i)), Vector3.up, thing, false); }
        }
        private static void Horn(Statue s, Kit k, Swatch main, int metal)
        {
            int bone = k.Of(Stuff.Bone, main); Vector3 At(float t) { float a = -0.5f + t * 2.5f; return V(0.105f * Cs(a) - 0.02f, 0.105f * Sn(a) - 0.055f, 0.02f * t); } float W(float t) => 0.046f * (1.04f - 0.86f * t); s.Loft(bone, Curve(36, At), t => Vector2.one * W(t) * (1 + 0.025f * Sn(t * 70)), Statue.Circle(20), Vector3.forward, thing, false); foreach (float t0 in new[] { 0.02f, 0.40f, 0.82f }) s.Loft(metal, Curve(3, t => At(t0 + 0.035f * t)), t => Vector2.one * W(t0) * 1.12f, Statue.Circle(20), Vector3.forward, thing, true, 170);
        }
    }
}
