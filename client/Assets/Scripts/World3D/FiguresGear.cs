using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>The armour somebody wears: its SlotType (6 leather, 7 plate, 14 robe, 0 none), picture, tier and name.</summary>
    public sealed class Gear { public int Slot, Tier = -1; public Flat Picture; public string Name = ""; }

    /// <summary>What people wear over their looks: armour changes the clothes, everything smaller is a piece of its own that hangs on the same bones.</summary>
    public static partial class Sculptor
    {
        /// <summary>Puts the armour on: its kind, colours and motif; the richer the higher its tier. The skin's own colours stay behind the dyes.</summary>
        internal static void Clothe(Person p, Gear g)
        {
            p.Shield = p.Quiver = p.Tabard = p.Cape = false; Swatch Cloth(Swatch item, Swatch own) => new Swatch { Color = item.Color, Count = item.Count, Dye = own.At }; Swatch top = p.Top, trim = p.Trim, legs = p.Legs; bool robed = p.Dress == Dress.Robe;
            if (g.Slot == 0 || g.Picture == null) { p.Rich = 0; p.Mantle = false; p.Shield = false; if (p.Skinned) return; /* without armour the picture alone decides */ if (!robed) p.Dress = Dress.Tunic; p.Bulk = Math.Min(p.Bulk, 1); if (Read.Greyish(p.Top.Color) && !robed) p.Top = Read.Plain(0x8A7A62); return; }
            var r = new Read(g.Picture); var main = r.All(0, c => Read.Light(c) > 0.10f); if (!main.Any) main = r.All(); var second = r.All(0, c => !Read.Near(c, main.Color, 46) && Read.Light(c) > 0.10f); if (!second.Any) second = Read.Plain(g.Slot == 14 ? 0xC09A4A : 0x8A6A40); var vivid = r.All(0, c => Strong(c) && !Read.Near(c, main.Color, 60)); var words = ShotStyle.Words(g.Name); bool Is(params string[] any) { foreach (string w in any) if (words.Contains(w)) return true; return false; }
            p.Rich = g.Tier < 0 ? 3 : g.Tier < 4 ? 1 : g.Tier < 9 ? 2 : 3; p.Gem = vivid.Any ? new Swatch { Color = vivid.Color, Count = 1 } : new Swatch { Color = (Strong(main.Color) ? main : Read.Plain(0x58A8FF)).Color, Count = 1 }; p.Weave = Is("dragon", "dragonhide", "dragonscale", "drake", "wyvern", "wyrmhide", "snake", "basilisk", "hydra", "leviathan", "chimera") ? Stuff.Scale : Is("bearskin", "wolfskin", "minotaur", "lycaon", "griffon", "hippogriff", "yeti") ? Stuff.Fur : Is("bone", "bonemail", "boneplate") ? Stuff.Bone : (Stuff?)null; p.Top = Cloth(main, top); p.Trim = Cloth(second, trim); p.CapeColor = Cloth(second, trim); if (Read.Near(p.Legs.Color, top.Color, 30)) p.Legs = Cloth(second, legs);
            if (p.Robed && g.Slot != 14) { p.Dress = Dress.Robe; p.Mantle = p.Rich > 1; p.Weave = null; }
            else if (g.Slot == 14) { p.Dress = Dress.Robe; p.Mantle = p.Rich > 1; p.Bulk = Math.Min(p.Bulk, 1); }
            else if (g.Slot == 7) { p.Dress = Dress.Plate; p.Bulk = Math.Max(p.Bulk, p.Woman ? 1.04f : 1.12f); p.Metal = new Swatch { Color = main.Color, Count = 1 }; p.Top = top; p.Tabard = p.Rich > 1; p.Cape = p.Rich > 2; p.Legs = new Swatch { Color = new Color32(70, 62, 56, 255), Count = 1, Dye = legs.At }; }
            else { p.Dress = Dress.Tunic; p.Bulk = Math.Min(Math.Max(p.Bulk, 1), 1.05f); p.Mantle = false; p.Cape = p.Rich > 2; }
            p.Gear = g; if (relics.Value.Armours.TryGetValue(g.Name ?? "", out var own)) own(p, g);
        }

        /// <summary>What better armour has more of: pads, studs, spikes, a stone that glows.</summary>
        private static void Riches(Statue s, Kit kit, Person p, int metal, int rivet, int belt, float sh, float b, Vector3 arm)
        {
            if (p.Gear?.Picture != null && relics.Value.Plates.TryGetValue(p.Gear.Name ?? "", out var ownPlates)) { int corner = s.Corners.Count, index = s.Index.Count, part = s.Parts.Count; ownPlates(new Forge { S = s, K = kit, F = p.Gear.Picture, R = new Read(p.Gear.Picture), Name = p.Gear.Name, Slot = p.Gear.Slot, Tier = p.Gear.Tier, Seed = p.Seed, Bone = Chest }, p); if (p.Cloaked) UnderCloak(s, corner, index, part); if (p.Plain) return; } if (p.Rich < 1) return; float d = 0.55f + 0.45f * b, z = p.Dress == Dress.Plate ? 0.092f * d : 0.070f * d; int gem = kit.Of(Stuff.Crystal, p.Gem, 1.1f, 1.2f), hide = kit.Of(p.Weave ?? Stuff.Leather, p.Trim, 0.9f, 0, p.Weave == Stuff.Scale ? 0.34f : 1);
            if (p.Dress == Dress.Tunic)
            {
                // a jerkin of layers over the shoulders, a row of studs down the front
                foreach (float m in new[] { -1f, 1 }) { int A = m > 0 ? RArm : LArm; var a = M(arm, m); int plates = p.Hat == Hat.Hood || p.Hat == Hat.Cowl ? 0 : p.Rich > 1 ? 3 : 1;
                    Lames(s, hide, rivet, a + V(m * 0.002f, -0.008f, 0.001f), m, A, 0.0535f, plates, 0.90f, 0.34f, 2.9f, 0.0026f);
                }
                for (int i = 0; i < 4; i++) foreach (float m in new[] { -1f, 1 }) { var q = V(m * (0.036f - 0.004f * i), 0.765f - 0.043f * i, z + 0.004f - 0.0022f * i * i); s.Loft(rivet, new[] { q - V(0, 0, 0.004f), q + V(0, 0, 0.0035f) }, t => Vector2.one * 0.0058f * (1.1f - 0.5f * t), Statue.Circle6, Vector3.right, One(i < 2 ? Chest : Spine), false, 180); }
            }
            else if (p.Dress == Dress.Robe && p.Rich > 1)
            {
                // a collar of gold where no hood or mantle covers the neck
                if (!p.Mantle && p.Hat != Hat.Hood && p.Hat != Hat.Cowl) s.Loft(rivet, Curve(30, t => { double a = t * Tau; return V((float)Math.Sin(a) * 0.052f, 0.838f - 0.006f * (float)Math.Cos(a), -0.012f + (float)Math.Cos(a) * 0.050f); }), t => new Vector2(0.0090f, 0.0032f), Statue.Circle6, Vector3.up, One(Chest), false, 175);
            }
            if (p.Rich > 2 && !p.Mantle && p.Hat != Hat.Hood && p.Hat != Hat.Cowl) { var at = V(0, 0.752f, z + 0.002f); s.Loft(rivet, new[] { at - V(0, 0, 0.006f), at + V(0, 0, 0.004f) }, t => Vector2.one * 0.0195f, Statue.Circle10, Vector3.right, One(Chest), true, 180); s.Loft(gem, new[] { at, at + V(0, 0, 0.0065f), at + V(0, 0, 0.0115f) }, t => Vector2.one * 0.0140f * (t < 0.6f ? 1 : 0.45f), Statue.Circle6, Vector3.right, One(Chest), true, 160); }
        }

        // ---- the fourth slot, and abilities that are worn

        public enum Place : byte { Finger, Chest, Head, Face, Wrist, Belt, Back, Legs }
        private static readonly (Place place, string words)[] places =
        {
            (Place.Head, "crown tiara circlet coronation helmet helm horns hat cap diadem halo"), (Place.Face, "mask monocle cranium eyes goggles glasses"), (Place.Wrist, "bracer bracers bracelet bracelets gauntlet gauntlets gloves cuff"), (Place.Back, "wings banner tail spikes"), (Place.Legs, "walkers boots greaves"),
            (Place.Chest, "necklace amulet medal pendant trophy ornament ornaments gem talisman locket core reactor affection beetle mist sourcestone gemstone treasure"), (Place.Belt, "bottle candlestick key horn egg skull rod pommel shard target flames lodestone frimarra shroom water belt"), (Place.Finger, "ring band signet"),
        };
        public static Place PlaceOf(string name, Flat f)
        {
            var words = ShotStyle.Words(name); foreach (var (place, list) in places) { var set = list.Split(' '); foreach (string w in words) if (Array.IndexOf(set, w) >= 0) return place; }
            // no word tells: a hole in the middle is a ring; a cord that ends in something in one corner hangs on the chest
            var r = new Read(f); float low = r.Full(0.5f, 0.55f, 1, 1), hole = r.Full(0.34f, 0.40f, 0.66f, 0.80f); return hole < 0.35f ? low > 0.72f ? Place.Chest : Place.Finger : Place.Chest;
        }
        /// <summary>Whether an accessory or ability takes the place of the skin's own headgear.</summary>
        public static bool OnHead(string name, int slot, Flat f) => slot == IHelm || slot == 9 && (relics.Value.OnHead.Contains(name) || PlaceOf(name, f) == Place.Head);

        /// <summary>A worn piece on the bones of a person: the accessory (slot 9), a helm, a cloak, a quiver.</summary>
        public static Statue Trinket(string name, int slot, Flat f, int seed)
        {
            var s = new Statue(); var r = s.Rig = new Rig(); var k = new Kit(); var rd = new Read(f); if (rd.Solid < 3) return null; if (relics.Value.Worn.TryGetValue(name, out var own)) { Skeleton0(s); var g = Bench(s, k, f, name, slot, seed, true); g.Bone = Chest; own(g); s.Slots = k.Slots.ToArray(); s.High = 1; s.Goal = 5000; s.Fire(); if (slot == ICloak) Settled(s); return s; } var words = ShotStyle.Words(name); bool Is(params string[] any) { foreach (string w in any) if (words.Contains(w)) return true; return false; } var main = rd.All(0, c => Read.Light(c) > 0.09f); if (!main.Any) main = rd.All(); var gemcolor = rd.All(0, c => Strong(c) && !Goldish(c)); if (!gemcolor.Any) gemcolor = Or(rd.All(0, c => !Read.Near(c, main.Color, 60)), main); Stuff Metals(Color32 c) => Goldish(c) || Brown(c) ? Stuff.Gold : Stuff.Steel; bool tinted = Strong(main.Color) && !Goldish(main.Color);
            var band = tinted ? Or(rd.All(0, c => !Read.Near(c, gemcolor.Color, 60) && Read.Light(c) > 0.2f), 0xC09A48) : main; int metal = k.Of(Metals(band.Color), band, 1.05f), gem = k.Of(Stuff.Crystal, gemcolor, 1.15f, 1.6f), gold = k.Of(Stuff.Gold, Read.Plain(0xC09844)), dark = k.Of(Stuff.Leather, Read.Plain(0x2A1C14));
            void Drop(Vector3 at, float q, int bone) { s.Loft(gem, new[] { at + V(0, 0, -0.004f), at + V(0, 0, 0.003f), at + V(0, 0, 0.008f) }, t => Vector2.one * q * (t < 0.6f ? 1 : 0.45f), Statue.Circle8, Vector3.right, One(bone), true, 160); s.Loft(metal, Curve(16, t => at + V(Cs(t * Tau) * q * 1.12f, Sn(t * Tau) * q * 1.12f, 0)), t => Vector2.one * 0.0032f, Statue.Circle6, Vector3.forward, One(bone), false, 175); }
            void Chainlet(Vector3 left, Vector3 low, Vector3 right, int bone) => s.Loft(gold, Curve(20, t => { var p = Vector3.Lerp(left, right, t); float u = 4 * t * (1 - t); return new Vector3(p.x, Mathf.Lerp(p.y, low.y, u), Mathf.Lerp(p.z, low.z, u)); }), t => new Vector2(0.0030f, 0.0024f) * (1 + 0.25f * Sn(t * 125)), Statue.Circle6, Vector3.forward, One(bone), false, 170);
            var place = slot == 9 ? PlaceOf(name, f) : slot == IHelm ? Place.Head : Place.Back; Person Head(Hat hat) => new Person { Hat = hat, Face = Face.None, Cap = main, Metal = main, Trim = gemcolor, Seed = seed | 1, Bald = true };
            if (slot == ICloak) { var second = Or(rd.All(0, c => !Read.Near(c, main.Color, 40) && Read.Light(c) > 0.08f), main); CapeOf(s, k, k.Of(Stuff.Cloth, main, 0.95f), 1.12f, 0.60f, seed, true, true); var m = s.Add(k.Of(Stuff.Cloth, main, 1.05f), 0.0135f); m.Rough = 0.002f; m.RoughSize = 36; m.Lumps.Add(Skirt(V(0, 0.856f, -0.014f), 0.120f, new Vector2(0.054f, 0.056f), new Vector2(0.176f, 0.126f), 9, 0.0085f, Chest, Chest, 0.62f)); m.Lumps.Add(Cut(Skirt(V(0, 0.812f, -0.012f), 0.13f, new Vector2(0.045f, 0.035f), new Vector2(0.150f, 0.098f), 0, 0, Chest, Chest, 0.7f), 0.004f)); m.Arms = 0.6f; Drop(V(0, 0.822f, 0.062f), 0.0115f, Chest); }
            else if (slot == IQuiver) QuiverOf(s, k, k.Of(Read.Greyish(main.Color) ? Stuff.Steel : Goldish(main.Color) ? Stuff.Gold : Stuff.Leather, main, 1.1f), gold, k.Of(Stuff.Feather, gemcolor));
            else switch (place)
            {
                case Place.Finger: { Vector3 h = M(V(0.118f + 0.152f, 0.539f, 0.022f), -1) + V(-0.004f, -0.040f, 0.012f); s.Loft(metal, Curve(18, t => h + V(Cs(t * Tau) * 0.0100f, 0, Sn(t * Tau) * 0.0100f)), t => new Vector2(0.0042f, 0.0030f), Statue.Circle6, Vector3.up, One(LHand), false, 175); Stone(s, gem, h + V(-0.0125f, 0, 0), 0.0085f, 0.017f, 6, 0.5f, LHand); break; }
                case Place.Head:
                    if (Is("horns")) { var h = s.Add(metal, 0.0085f); h.Lumps.Add(Band(V(0, 0.955f, -0.010f), 0.0705f, 0.0795f, 0.0085f, 0.0045f, Head_)); foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 4; i++) { float x = m, q = i; s.Loft(metal, Curve(10, t => V(x * (0.056f + 0.012f * q + (0.055f + 0.022f * q) * Sn(t * 2.3f)), 0.965f - 0.006f * q + (0.150f - 0.022f * q) * t, 0.030f - 0.028f * q - 0.03f * t)), t => Vector2.one * 0.0115f * (1.03f - t), Statue.Circle6, Vector3.forward, One(Head_), false, 175); } }
                    else if (slot == IHelm || Is("helmet", "helm")) { var p = Head(Hat.Helm); HatOf(s, k, p, metal, k.Of(Goldish(main.Color) ? Stuff.Steel : Stuff.Gold, Read.Plain(Goldish(main.Color) ? 0xC0C4CC : 0xB88F40)), dark, dark); if (Is("thor", "asgardian", "demon")) foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 3; i++) { float x = m, q = i; s.Sheet(k.Of(Stuff.Feather, Read.Plain(0xE8E4D8)), 1, 4, (u, v) => V(x * (0.074f + 0.018f * v), 0.945f + 0.022f * q + (u - 0.5f) * 0.024f * (1.1f - v) + 0.085f * v, -0.01f - (0.040f + 0.028f * q) * v), (u, v) => (Head_, Head_, 0)); } else if (gemcolor.Any && !Read.Near(gemcolor.Color, main.Color, 50)) Plume(s, k.Of(Stuff.Feather, gemcolor), V(0, 1.012f, -0.01f)); }
                    else if (Is("hat", "cap")) HatOf(s, k, Head(Hat.Brim), metal, gold, dark, dark); else { var p = Head(Hat.Crown); p.Cap = band; HatOf(s, k, p, metal, gold, dark, dark); if (Is("ice", "tiara", "coronation")) Drop(V(0, 0.985f, 0.076f), 0.0120f, Head_); } break;
                case Place.Face:
                    if (Is("monocle")) { var c = V(0.0235f, 0.910f, 0.078f); s.Loft(metal, Curve(18, t => c + V(Cs(t * Tau) * 0.0170f, Sn(t * Tau) * 0.0170f, 0)), t => Vector2.one * 0.0030f, Statue.Circle6, Vector3.forward, One(Head_), false, 175); Chainlet(c + V(0.017f, 0, 0), V(0.06f, 0.84f, 0.05f), V(0.058f, 0.885f, 0.01f), Head_); }
                    else { var m = s.Add(k.Of(Metals(main.Color) == Stuff.Gold ? Stuff.Gold : Stuff.Bone, main), 0.0078f); var L = m.Lumps; L.Add(Ball(V(0, 0.905f, 0.012f), V(0.0605f, 0.072f, 0.0705f), Head_)); L.Add(Cone(V(0, 0.918f, 0.076f), V(0, 0.893f, 0.090f), 0.008f, 0.012f, Head_, 0.015f)); foreach (float x in new[] { -1f, 1 }) { L.Add(Ball(V(x * 0.024f, 0.928f, 0.072f), V(0.022f, 0.008f, 0.012f), Head_, 0.012f)); if (Is("anubis")) L.Add(Cone(V(x * 0.036f, 0.960f, 0.010f), V(x * 0.048f, 1.060f, 0.0f), 0.018f, 0.005f, Head_, 0.01f)); } L.Add(Cut(Box(V(0, 0.90f, -0.075f), V(0.1f, 0.12f, 0.088f), 0.005f, Head_), 0.004f)); L.Add(Cut(Ball(V(0, 0.905f, 0.004f), V(0.0560f, 0.067f, 0.0655f), Head_), 0.003f)); foreach (float x in new[] { -1f, 1 }) L.Add(Cut(Ball(V(x * 0.0235f, 0.910f, 0.080f), V(0.0135f, 0.0080f, 0.03f), Head_), 0.003f)); s.Loft(gem, new[] { V(0, 0.948f, 0.070f), V(0, 0.948f, 0.080f) }, t => Vector2.one * 0.0095f, Statue.Edge4, Vector3.right, One(Head_), true, 170); } break;
                case Place.Wrist: foreach (float m in new[] { -1f, 1 }) { Vector3 e = V(m * 0.206f, 0.665f, -0.014f), h = V(m * 0.270f, 0.539f, 0.022f); var t0 = Turn.Along(h - e, Vector3.forward); int F = m > 0 ? RFore : LFore; var c = s.Add(metal, 0.0085f); c.Lumps.Add(Cone(Vector3.Lerp(e, h, 0.45f), Vector3.Lerp(e, h, 0.95f), 0.0395f, 0.0310f, F)); foreach (float q in new[] { 0.45f, 0.93f }) c.Lumps.Add(Band(Vector3.Lerp(e, h, q), 0.0405f - 0.0160f * (q - 0.45f), 0.0405f - 0.0160f * (q - 0.45f), 0.0050f, 0.0050f, F, 0.004f, t0)); var g0 = Vector3.Lerp(e, h, 0.68f) + t0.X * (m * 0.037f); Stone(s, gem, g0, 0.0100f, 0.022f, 6, 0.5f, F); } break;
                case Place.Back:
                    if (Is("wings")) WingsOf(s, r = Skeleton0(s), k.Of(Stuff.Feather, main), k.Of(Stuff.Feather, main, 0.8f), V(0.05f, 0.76f, -0.07f), Chest, 0.42f, true);
                    else if (Is("banner")) { int pole = k.Of(Stuff.Wood, Read.Plain(0x5A3C24)), cloth = k.Of(Stuff.Cloth, main); s.Loft(pole, new[] { V(0.05f, 0.56f, -0.105f), V(0.075f, 1.36f, -0.135f) }, t => Vector2.one * 0.0085f, Statue.Circle8, Vector3.right, One(Chest), false); s.Loft(pole, new[] { V(-0.065f, 1.330f, -0.134f), V(0.185f, 1.340f, -0.134f) }, t => Vector2.one * 0.0062f, Statue.Circle6, Vector3.up, One(Chest), false); Stone(s, gold, V(0.076f, 1.385f, -0.136f), 0.013f, 0.05f, 4, 0.5f, Chest); s.Sheet(cloth, 6, 8, (u, v) => V(-0.055f + 0.225f * u, 1.328f - (0.30f - 0.06f * Math.Abs(u - 0.5f) * 2) * v, -0.140f - 0.018f * Sn(u * 7 + v * 5) * v), (u, v) => (Chest, Cape, 0.5f * v), (u, v) => 0.85f + 0.15f * Sn(u * 7 + v * 5)); }
                    else for (int i = 0; i < 5; i++) { float q = i; s.Loft(metal, Curve(6, t => V(0, 0.835f - 0.055f * q + 0.045f * t, -0.075f - 0.004f * q - 0.095f * t)), t => new Vector2(0.007f, 0.020f) * (1.04f - t), Statue.Edge6, Vector3.right, One(i < 3 ? Chest : Spine), true, 175); } break;
                case Place.Legs: { int fur = k.Of(Stuff.Fur, main); foreach (float m in new[] { -1f, 1 }) { var c = s.Add(fur, 0.0115f); c.Rough = 0.004f; c.RoughSize = 70; int S = m > 0 ? RShin : LShin; c.Lumps.Add(Cone(V(m * 0.064f, 0.250f, 0.010f), V(m * 0.068f, 0.075f, -0.006f), 0.0500f, 0.0420f, S)); c.Lumps.Add(Ball(V(m * 0.069f, 0.040f, 0.030f), V(0.038f, 0.034f, 0.068f), S + 1, 0.01f)); c.Lumps.Add(Cut(Box(V(m * 0.068f, -0.05f, 0.02f), V(0.1f, 0.052f, 0.2f), 0.001f, S), 0.002f)); } break; }
                case Place.Belt:
                {
                    var at = V(-0.098f, 0.500f, 0.052f); Chainlet(V(-0.090f, 0.592f, 0.040f), V(-0.098f, 0.545f, 0.052f), V(-0.104f, 0.592f, 0.030f), Hips); if (Is("skull")) Death(s, k.Of(Stuff.Bone, Read.Plain(0xD8CDB0)), gem, at, 0.026f, 1.6f, false, Hips); else if (Is("key")) { s.Loft(metal, new[] { at + V(0, 0.03f, 0), at + V(0, -0.045f, 0) }, t => Vector2.one * 0.0045f, Statue.Circle6, Vector3.right, One(Hips), false, 170); s.Loft(metal, Curve(14, t => at + V(Cs(t * Tau) * 0.016f, 0.042f + Sn(t * Tau) * 0.016f, 0)), t => Vector2.one * 0.0042f, Statue.Circle6, Vector3.forward, One(Hips), false, 170); s.Loft(metal, new[] { at + V(0, -0.038f, 0), at + V(0.018f, -0.038f, 0) }, t => new Vector2(0.008f, 0.004f), Statue.Square, Vector3.up, One(Hips), true, 170); }
                    else if (Is("horn")) s.Loft(k.Of(Stuff.Bone, main), Curve(9, t => at + V(0.035f - 0.075f * t, -0.035f * Sn(t * 3.1f), 0.01f)), t => Vector2.one * 0.021f * (1.05f - 0.85f * t), Statue.Circle8, Vector3.forward, One(Hips), false, 160); else { s.Loft(gem, Curve(7, t => at + V(0, 0.030f * (2 * t - 1), 0)), t => Vector2.one * 0.0215f * Bead(t), Statue.Circle8, Vector3.right, One(Hips), Is("shard", "lodestone"), 160); s.Loft(metal, new[] { at + V(0, 0.024f, 0), at + V(0, 0.036f, 0) }, t => Vector2.one * 0.0105f, Statue.Circle8, Vector3.right, One(Hips), true, 170); } break;
                }
                default: Chainlet(V(-0.058f, 0.842f, 0.012f), V(0, 0.745f, 0.108f), V(0.058f, 0.842f, 0.012f), Chest); if (Is("medal", "trophy", "ornament", "ornaments")) { var at = V(0, 0.735f, 0.108f); s.Loft(metal, new[] { at + V(0, 0, -0.003f), at + V(0, 0, 0.004f) }, t => Vector2.one * 0.0230f, Statue.Circle(16), Vector3.right, One(Chest), true, 170); s.Loft(gem, new[] { at + V(0, 0, 0.003f), at + V(0, 0, 0.0075f) }, t => Vector2.one * 0.0110f, Statue.Edge4, Vector3.right, One(Chest), true, 170); } else Drop(V(0, 0.735f, 0.108f), 0.0170f, Chest); break;
            }
            s.Slots = k.Slots.ToArray(); s.High = 1; s.Goal = 2600; s.Fire(); if (slot == ICloak) Settled(s); return s;
        }
        private const int Head_ = Motion.Head;
        /// <summary>A cloak's upper part lies on the shoulders and goes with the arms, as a collar does; where a shoulder is inside it, it is as wide as that.</summary>
        /// <summary>
        /// What an armour has on the shoulders, when a cloak lies over them: pieces that would stand out through it are left away, what lies flat is drawn close to the shoulder.
        /// So every armour goes with every cloak without knowing of it.
        /// </summary>
        private static void UnderCloak(Statue s, int corner, int index, int part)
        {
            const float close = 0.0430f; Vector3 Ball(float x) => V(x > 0 ? 0.1180f : -0.1180f, 0.7930f, -0.0100f);
            bool Out(Vector3 q) => q.y > 0.745f && q.y < 0.93f && Math.Abs(q.x) > 0.066f && (q - Ball(q.x)).magnitude > close + 0.004f || q.y > 0.56f && q.y < 0.93f && q.z < -0.082f; // beside and over the shoulder, or behind the back
            for (int i = s.Parts.Count - 1; i >= part; i--) { var l = s.Parts[i].Lumps; l.RemoveAll(q => Out(q.A) || q.Kind == Lump.Kinds.Cone && Out(q.B) || q.A.y > 0.755f && q.A.y < 0.90f && Math.Abs(q.A.x) > 0.088f && q.Op != Lump.Ops.Cut); if (!l.Exists(q => q.Op != Lump.Ops.Cut)) s.Parts.RemoveAt(i); }
            int n = s.Corners.Count - corner; if (n <= 0) return; var root = new int[n]; for (int i = 0; i < n; i++) root[i] = i; int Root(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
            for (int i = index; i + 2 < s.Index.Count; i += 3) { int a = s.Index[i] - corner, b = s.Index[i + 1] - corner, c = s.Index[i + 2] - corner; if (a < 0 || b < 0 || c < 0) continue; root[Root(b)] = Root(a); root[Root(c)] = Root(a); }
            var whole = new int[n]; var proud = new int[n]; for (int i = 0; i < n; i++) { int r = Root(i); whole[r]++; if (Out(s.Corners[corner + i].At)) proud[r]++; }
            int kept = index; for (int i = index; i + 2 < s.Index.Count; i += 3) { int a = s.Index[i] - corner; if (a >= 0) { int r = Root(a); if (proud[r] * 5 > whole[r] * 2) continue; } s.Index[kept] = s.Index[i]; s.Index[kept + 1] = s.Index[i + 1]; s.Index[kept + 2] = s.Index[i + 2]; kept += 3; } s.Index.RemoveRange(kept, s.Index.Count - kept);
            for (int i = 0; i < n; i++)
            {
                var c = s.Corners[corner + i]; if (c.At.y < 0.700f || c.At.y > 0.862f || Math.Abs(c.At.x) < 0.050f) continue; var a = Ball(c.At.x); var d = c.At - a; float far = d.magnitude; if (far <= close) continue; float side = c.At.x > 0 ? 1 : -1, much = Soft01((Math.Abs(c.At.x) - 0.050f) / 0.030f) * Soft01((c.At.y - 0.700f) / 0.040f);
                if (d.x * side < -0.030f && d.y < 0.030f) much *= Mathf.Clamp01(1 - (-0.030f - d.x * side) / 0.030f); c.At = Vector3.Lerp(c.At, a + d * (close / far), much);
                if (much > 0.35f && (c.B0 == Chest || c.B0 == RArm || c.B0 == LArm)) { float down = Mathf.Clamp01((0.846f - c.At.y) / 0.05f), t = 0.80f * Soft01((Math.Abs(c.At.x) - 0.058f) / 0.075f) * down * (1 - 0.45f * Soft01((-0.005f - c.At.z) / 0.07f)); int w = (int)(t * 255); c.B0 = (byte)Chest; c.W0 = (byte)(255 - w); c.B1 = (byte)(side > 0 ? RArm : LArm); c.W1 = (byte)w; c.B2 = c.B3 = 0; c.W2 = c.W3 = 0; } /* it goes along as the cloth over it does */
                s.Corners[corner + i] = c;
            }
        }
        private static void Settled(Statue s)
        {
            const float round = 0.0600f; for (int i = 0; i < s.Corners.Count; i++)
            {
                var c = s.Corners[i]; if (c.At.y < 0.690f || c.At.y > 0.862f || Math.Abs(c.At.x) < 0.045f) continue; float side = c.At.x > 0 ? 1 : -1; var a = V(side * 0.1180f, 0.7930f, -0.0100f); var d = c.At - a; float far = d.magnitude; if (far < round && (d.y > -0.030f || d.x * side > 0)) { d = far < 0.004f ? V(side * 0.6f, 0.8f, 0) : d / far; c.At = Vector3.Lerp(c.At, a + V(d.x, Math.Max(d.y, -0.35f), d.z) * round, Soft01((c.At.y - 0.700f) / 0.030f)); }
                int arm = side > 0 ? RArm : LArm; int on = (c.B0 == Chest ? c.W0 : 0) + (c.B1 == Chest ? c.W1 : 0) + (c.B2 == Chest ? c.W2 : 0) + (c.B3 == Chest ? c.W3 : 0); if (on >= 250) { float down = Mathf.Clamp01((0.846f - c.At.y) / 0.05f), t = 0.80f * Soft01((Math.Abs(c.At.x) - 0.058f) / 0.075f) * down * (1 - 0.45f * Soft01((-0.005f - c.At.z) / 0.07f)); int w = (int)(t * 255); c.B0 = (byte)Chest; c.W0 = (byte)(255 - w); c.B1 = (byte)arm; c.W1 = (byte)w; c.B2 = c.B3 = 0; c.W2 = c.W3 = 0; } s.Corners[i] = c;
            }
        }
        /// <summary>A stand-in for the person's skeleton, for pieces that add bones of their own: they start where a person's end.</summary>
        private static Rig Skeleton0(Statue s) { while (s.Rig.Count < Free) s.Rig.Bone(Vector3.zero, 0); return s.Rig; }
    }
}
