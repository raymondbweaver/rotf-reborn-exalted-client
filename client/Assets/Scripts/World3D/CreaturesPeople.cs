using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>Which face an enemy gets who has no body of his own: by the words of his name, then by his seed. The same enemy always looks the same.</summary>
    public static partial class Sculptor
    {
        /// <summary>Whether somebody who is no player is alive and whole enough to move as real people do. For Rig.Acts in Human: p.Job != null || PeLives(p).</summary>
        internal static bool PeLives(Person p) => PeOf(p) is PeMien m && m.Kin != PeKin.Zombie && m.Kin != PeKin.Ghoul && m.Kin != PeKin.Mummy && m.Kin != PeKin.Skull && !p.Undead && !p.Ghost;

        internal static void PeThink(Person p, Subject s, List<string> words)
        {
            bool Is(params string[] any) { foreach (string w in any) if (words.Contains(w)) return true; return false; } if (p.Ghost || p.Glow || p.OneEye || p.Snake || p.Dress == Dress.Rock || p.Dress == Dress.Bark || p.Dress == Dress.Fur || Is("statue", "effigy", "puppet", "snowman", "snowy", "bot", "cyborg", "golem", "colossus", "demon", "imp", "devil", "cube", "tower", "obelisk", "pillar", "idol", "totem")) return;
            if (p.Face != Face.Man && p.Face != Face.Orc && p.Face != Face.Goblin && p.Face != Face.Skull && p.Face != Face.Void && !(p.Face == Face.Mask && Is("bandit")) || p.Hide != Stuff.Skin && !(p.Hide == Stuff.Bone && p.Face == Face.Skull) && !(p.Hide == Stuff.Cloth && p.Undead)) return; if (Is("oryx") && !Is("assassin")) return;
            var rnd = new System.Random(p.Seed * 31 + 11); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); bool Luck(float k) => rnd.NextDouble() < k; var m = new PeMien { Kin = p.Face == Face.Skull ? PeKin.Skull : Is("goblin", "peon") || p.Face == Face.Goblin ? PeKin.Goblin : Is("ogre", "troll") ? PeKin.Ogre : Is("orc") || p.Face == Face.Orc ? PeKin.Orc : Is("elf") ? PeKin.Elf : Is("dwarf") ? PeKin.Dwarf : Is("hobbit", "gnome", "leprechaun") ? PeKin.Hobbit : Is("mummy") || p.Hide == Stuff.Cloth ? PeKin.Mummy : Is("vampire", "nosferatu", "feratu", "ruthven") ? PeKin.Vampire : Is("ghoul", "corpse") ? PeKin.Ghoul : p.Undead ? PeKin.Zombie : PeKin.Man };
            m.Sea = Is("pirate", "piratess", "sailor", "docks", "bilgewater", "davy", "admiral"); if (s.Keeper) { m.Honest = true; if (m.Kin == PeKin.Man || m.Kin == PeKin.Elf || m.Kin == PeKin.Dwarf || m.Kin == PeKin.Hobbit) PeSet(p, m); m.Frown = 0; return; } // honest people
            bool dark = p.Face == Face.Void, undead = Is("undead", "soulless", "risen"); if (m.Kin != PeKin.Skull && m.Kin != PeKin.Mummy) p.Face = Face.Man; if (m.Kin == PeKin.Skull) p.Face = Face.Man; p.Pointed = false; m.Frown = R(0.5f, 1.1f); m.Bone = PeRgb(new[] { 0xC9B98E, 0xBFA878, 0xD0C4A0, 0xA89468 }[rnd.Next(4)]); m.Gaps = rnd.Next() & rnd.Next() & rnd.Next();
            if (p.Eye.Any && Read.Vivid(p.Eye.Color) > 0.45f && Read.Light(p.Eye.Color) > 0.18f) { m.Iris = p.Eye.Color; m.Coloured = true; } switch (m.Kin)
            {
                case PeKin.Orc: case PeKin.Ogre: PeOrcish(p, m, rnd, Is("king", "queen", "mage", "wizard")); break; case PeKin.Goblin: PeGoblin(p, m, rnd); break; case PeKin.Elf: PeElven(p, m, rnd, Is("night") || dark); break; case PeKin.Dwarf: case PeKin.Hobbit: PeDwarven(p, m, rnd, undead); break; case PeKin.Vampire: PeVampire(p, m, rnd); break; case PeKin.Zombie: case PeKin.Ghoul: PeZombie(p, m, rnd, Is("zombie")); break; case PeKin.Mummy: PeMummy(p, m, rnd); break;
                case PeKin.Skull: p.Hide = Stuff.Bone; m.Right = m.Left = PeEye.Ember; if (!m.Coloured) m.Iris = PeRgb(0xFF5A20); m.Lit = 2.2f; m.Gape = R(0.02f, 0.16f); p.Skin = Read.Plain(m.Bone.r << 16 | m.Bone.g << 8 | m.Bone.b); p.Bald = true; break;
                default: if (dark || Read.Light(p.Skin.Color) < 0.10f) PeShade(p, m, rnd); else PeVillain(p, m, rnd, Is("mage", "wizard", "archmage", "necromancer", "sorcerer", "warlock", "cultist", "caretaker", "malus", "gaius", "argus", "basaran", "dirge", "deathmage", "shaman"), Is("bandit", "pirate", "robber", "thief", "brawler", "plunderer", "piratess", "moll", "hunchback", "butcher", "bonegrind")); break;
            }
            PeSet(p, m); PeWorn(p);
        }

        /// <summary>Clothes that have been slept in, bled on and rained on: the picture's colours, but duller; white is no longer white.</summary>
        private static void PeWorn(Person p) { Swatch W(Swatch c) { if (!c.Any) return c; float l = Read.Light(c.Color), to = l > 0.60f ? 0.54f + (l - 0.60f) * 0.35f : l * 0.90f; return PeMuted(c.Color, Math.Max(0.06f, to), 0.14f, 0x4A3A26, 0.10f); } p.Top = W(p.Top); p.Trim = W(p.Trim); p.Cap = W(p.Cap); p.Legs = W(p.Legs); p.Boots = W(p.Boots); p.CapeColor = W(p.CapeColor); p.Belt = W(p.Belt); if (p.Metal.Any) { var m = p.Metal.Color; p.Metal = Read.Plain(m.r * 4 / 5 << 16 | m.g * 4 / 5 << 8 | m.b * 4 / 5); } }

        /// <summary>The loud colour of a picture as a hide of the same hue: dull, dark, with earth in it.</summary>
        private static Swatch PeMuted(Color32 c, float light, float dull = 0.45f, int earth = 0x6A5636, float dirt = 0.16f) { float l = Math.Max(0.04f, Read.Light(c)) * 255; float M(byte v) => l + (v - l) * (1 - dull); float k = light * 255 / l; var o = new Color32((byte)Mathf.Clamp(M(c.r) * k, 0, 255), (byte)Mathf.Clamp(M(c.g) * k, 0, 255), (byte)Mathf.Clamp(M(c.b) * k, 0, 255), 255); o = Color32.Lerp(o, PeRgb(earth), dirt); return Read.Plain(o.r << 16 | o.g << 8 | o.b); }

        private static readonly float[][] peCuts = { new float[] { 20, 46, 26, 24, 30, 13 }, new float[] { 37, -17, 42, -34, 47, -52 }, new float[] { 16, -20, 33, -27, 48, -24, 61, -31 }, new float[] { 8, -48, 13, -62 }, new float[] { 15, -80, 20, -90, 18, -103 }, new float[] { 28, -71, 39, -63, 49, -50, 57, -35 }, new float[] { -22, 54, -4, 45, 15, 51, 33, 40 }, new float[] { -26, -15, -7, -12, 10, -17, 32, -21 }, new float[] { 50, -40, 40, -62, 30, -92 } };
        private static float[] PeSide(float[] xy, float side) { var o = (float[])xy.Clone(); for (int i = 0; i < o.Length; i += 2) o[i] *= side; return o; }

        /// <summary>Robbers and murderers; bookish: those who read what they should not have.</summary>
        private static void PeVillain(Person p, PeMien m, System.Random rnd, bool bookish, bool low)
        {
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); bool Luck(float k) => rnd.NextDouble() < k; float side = Luck(0.5f) ? 1 : -1; m.Gaunt = R(0, 0.55f) + (bookish ? 0.4f : 0); m.Snarl = Luck(0.6f) ? R(0.15f, 0.65f) : 0; m.Marks.Add(PeLines(R(0.6f, 1.1f))); if (!p.Woman && p.Look < 0) p.Look = m.Look = new[] { 1, 8, 3, 2, 6, 8, 1, 4 }[rnd.Next(8)]; if (!bookish && Luck(0.55f)) m.Broken = true;
            if (bookish)
            {
                m.Marks.Add(PeVeins(0x3A2440, 0.6f, 8)); m.Marks.Add(PeSoil(0x2A1420, 0.75f, peSunken)); if (Luck(0.4f)) { if (side > 0) m.Right = PeEye.Blank; else m.Left = PeEye.Blank; } if (Luck(0.5f)) m.Marks.Add(PeInk(0x1A1A2A, 1.1f, true, 0, 62, 0, 30, PeGap, 0, 46, 14, 54, 26, 46, PeGap, 0, -86, 0, -108, PeGap, 30, -20, 33, -40, 30, -58)); return;
            }
            // cuts: a few, never the same
            int cut = rnd.Next(5); if (cut == 0) { m.Marks.Add(PeScar(2.0f, false, PeSide(peCuts[0], side))); m.Marks.Add(PeScar(2.0f, false, PeSide(peCuts[1], side))); if (Luck(0.6f)) { var blind = Luck(0.4f) ? PeEye.Blank : Luck(0.5f) ? PeEye.Patch : PeEye.Sewn; if (side > 0) m.Right = blind; else m.Left = blind; } } else if (cut == 1) m.Marks.Add(PeScar(2.2f, Luck(0.4f), PeSide(peCuts[5], side))); else if (cut == 2) { m.Marks.Add(PeScar(1.8f, false, PeSide(peCuts[3], side))); m.Marks.Add(PeScar(1.8f, false, PeSide(peCuts[4], side))); } else if (cut == 3) m.Marks.Add(PeScar(2.0f, Luck(0.5f), PeSide(peCuts[2], side))); else m.Marks.Add(PeScar(2.0f, true, PeSide(peCuts[8], side)));
            if (Luck(0.45f)) m.Marks.Add(PeScar(1.6f, false, PeSide(peCuts[Luck(0.5f) ? 6 : 7], side))); if (low || Luck(0.6f)) m.Marks.Add(PeSoil(0x2E2016, 0.62f, peGrimy)); m.Marks.Add(PeSoil(0x3A1A1C, 0.55f, peSunken)); if (Luck(0.12f)) m.Marks.Add(PeBurn(-side * 46, -30, 34)); if (Luck(0.22f)) m.Marks.Add(PeInk(0x1C2A38, 1.3f, false, side * 40, -14, side * 46, -24, side * 40, -34, side * 34, -24, side * 40, -14, PeGap, side * 40, -34, side * 40, -52, PeGap, side * 35, -44, side * 45, -44)); if (Luck(0.2f)) m.Marks.Add(PeWarts(4, 3.4f));
        }
        /// <summary>Black faces in black hoods; only their eyes are seen from afar.</summary>
        private static void PeShade(Person p, PeMien m, System.Random rnd) { m.Right = m.Left = PeEye.Ember; if (!m.Coloured) m.Iris = PeRgb(0xFF3010); m.Lit = 2.4f; m.Gaunt = 0.9f; m.NoBrows = true; p.Bald = true; p.Beard = false; p.Skin = Read.Plain(0x2A2426); m.Snarl = 0.5f; m.Look = 2; m.Marks.Add(PeLines(1)); m.Marks.Add(PeSoil(0x0A0608, 0.8f, q => 0.4f + 0.6f * peSunken(q))); }

        private static void PeOrcish(Person p, PeMien m, System.Random rnd, bool high)
        {
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); bool Luck(float k) => rnd.NextDouble() < k; float side = Luck(0.5f) ? 1 : -1; bool ogre = m.Kin == PeKin.Ogre; p.Skin = ogre ? Read.Plain(new[] { 0xA57A60, 0x9A7058, 0xB08468 }[rnd.Next(3)]) : PeMuted(p.Skin.Color, 0.42f, 0.40f, 0x4A4A28, 0.18f); m.Look = p.Woman ? 1 : new[] { 1, 8, 3 }[rnd.Next(3)]; m.Skin = p.Woman ? -1 : 2; m.Tusk = p.Woman ? 15 : ogre ? R(14, 20) : R(24, 34); m.Frown = 1.3f; m.Snarl = R(0.5f, 0.9f); m.Teeth = true; if (!m.Coloured) { m.Coloured = true; m.Iris = PeRgb(ogre ? 0x8A6A20 : 0xC89A20); }
            m.Marks.Add(PeLines(1.2f)); m.Marks.Add(PeScar(2.4f, Luck(0.3f), PeSide(peCuts[Luck(0.5f) ? 2 : 5], side))); m.Marks.Add(PeSoil(ogre ? 0x4A2E1A : 0x20260E, 0.7f, q => 0.35f + 0.65f * peGrimy(q))); if (ogre) m.Marks.Add(PeWarts(9, 4.2f, 0x8A5038)); else if (Luck(0.7f)) m.Marks.Add(PePaint(Luck(0.5f) ? 0xB03020 : 0xCFC8B4, 0.9f, 0.55f, q => { float x = q.x * side; return q.z < 20 ? 9 : Math.Min(Math.Abs(x - 30 - 0.10f * q.y) - 7, Math.Abs(x - 10 - 0.05f * q.y) - 3.5f + (q.y < 8 ? 9 : 0)) + (q.y < -58 ? -(q.y + 58) * 0.5f : 0); })); if (Luck(0.3f)) { if (side > 0) m.Right = PeEye.Blank; else m.Left = PeEye.Blank; }
        }
        private static void PeGoblin(Person p, PeMien m, System.Random rnd)
        {
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); bool Luck(float k) => rnd.NextDouble() < k; p.Skin = PeMuted(p.Skin.Color, 0.43f, 0.34f, 0x5A5A20, 0.16f); p.Bald = true; p.Beard = false; m.Look = new[] { 4, 6, 2 }[rnd.Next(3)]; m.Skin = 2; m.Needles = m.Teeth = true; m.Snarl = R(0.7f, 1.15f); m.Gape = R(0.02f, 0.10f); m.Frown = 1.1f; m.Gaunt = 0.45f; m.NoBrows = true; m.Right = m.Left = PeEye.Ember; m.Slit = true; m.Lit = 0.9f; if (!m.Coloured) m.Iris = PeRgb(0xF0C020); m.Bone = PeRgb(0xB8A468); m.Gaps &= rnd.Next(); m.Marks.Add(PeLines(1.3f)); m.Marks.Add(PeWarts(7, 3.4f, 0x5A6A28)); m.Marks.Add(PeSoil(0x1E240C, 0.75f, q => 0.30f + 0.5f * peGrimy(q) + 0.5f * peSunken(q))); if (Luck(0.5f)) m.Marks.Add(PeScar(1.8f, true, PeSide(peCuts[Luck(0.5f) ? 2 : 6], Luck(0.5f) ? 1 : -1)));
        }
        private static void PeElven(Person p, PeMien m, System.Random rnd, bool night)
        {
            bool Luck(float k) => rnd.NextDouble() < k; float side = Luck(0.5f) ? 1 : -1; p.Beard = false; m.Look = p.Woman ? rnd.Next(2) * 4 : new[] { 6, 4, 0 }[rnd.Next(3)]; m.Skin = p.Woman ? -1 : 0; m.Gaunt = 0.35f; m.Frown = 0.9f; m.Snarl = Luck(0.4f) ? 0.35f : 0; p.LongHair = true; if (night) { p.Skin = Read.Plain(0x4A4456); p.Hair = Read.Plain(0xB9B6C2); p.Bald = false; m.Right = m.Left = PeEye.Ember; m.Iris = PeRgb(0xFF2414); m.Lit = 1.6f; m.Fang = 3; m.Snarl = 0.4f; m.Marks.Add(PePaint(0x101018, 0.95f, 0.35f, q => q.z < 10 ? 9 : Math.Abs(q.y + 1 - 0.10f * Math.Abs(q.x)) - 12)); m.Marks.Add(PeInk(0x9A90C0, 1.0f, true, 24, -18, 26, -40, 22, -56, PeGap, 34, -18, 38, -44, PeGap, 0, 62, 0, 34)); return; }
            m.Coloured = true; m.Iris = PeRgb(new[] { 0x4F8A3A, 0x8A9A30, 0x3A7A6A }[rnd.Next(3)]); m.Marks.Add(PeLines(0.6f)); m.Marks.Add(PeSoil(0x24200E, 0.4f, peSunken)); if (Luck(0.6f)) m.Marks.Add(PePaint(0x24381A, 0.92f, 0.45f, q => q.z < 5 ? 9 : Math.Abs(q.y - 1 - 0.12f * Math.Abs(q.x)) - 10)); else m.Marks.Add(PeInk(0x24381A, 1.4f, true, 20, -22, 34, -30, 50, -26, 62, -14, PeGap, 26, -30, 38, -38, 52, -34, PeGap, 14, 32, 24, 44, 40, 48, PeGap, 0, -84, 0, -106)); m.Marks.Add(PeScar(1.4f, false, PeSide(peCuts[2], side)));
        }
        private static void PeDwarven(Person p, PeMien m, System.Random rnd, bool undead)
        {
            bool Luck(float k) => rnd.NextDouble() < k; float side = Luck(0.5f) ? 1 : -1; bool hobbit = m.Kin == PeKin.Hobbit; m.Look = hobbit ? new[] { 7, 5, 0 }[rnd.Next(3)] : new[] { 5, 8, 3 }[rnd.Next(3)]; if (!hobbit) { p.Beard = true; m.Beard = 2; } m.Frown = 1.2f; m.Marks.Add(PeLines(1)); m.Marks.Add(PeSoil(0x1E1812, 0.7f, peGrimy)); if (Luck(0.6f)) m.Marks.Add(PeScar(2.0f, Luck(0.4f), PeSide(peCuts[Luck(0.5f) ? 7 : 2], side)));
            if (undead) { p.Skin = PeMuted(new Color32(96, 140, 176, 255), 0.42f, 0.45f, 0x3A4650, 0.2f); m.Right = m.Left = PeEye.Ember; m.Iris = PeRgb(0xFF1810); m.Lit = 1.9f; m.Gaunt = 0.9f; m.Skin = 2; m.Marks.Add(PeVeins(0x1A2440, 0.75f, 10)); m.Marks.Add(PeHole(PeOval(side * 46, -30, 60, 17, 14, 22), false)); m.Marks.Add(PeRotten(0x1C2A34, 0.6f)); } else if (!hobbit) m.Marks.Add(PeInk(0x1C3050, 1.5f, true, 12, 34, 22, 48, 34, 34, PeGap, 22, 48, 22, 64, PeGap, 0, 30, 0, 66)); else { m.Snarl = 0.4f; }
        }
        private static void PeVampire(Person p, PeMien m, System.Random rnd)
        {
            bool bald = p.Bald; p.Skin = Read.Plain(0xC2BCB4); m.Look = bald ? 2 : 6; m.Skin = 0; m.Gaunt = bald ? 1.15f : 0.8f; m.Fang = bald ? 7 : 5.5f; m.Snarl = 0.85f; m.Frown = 1.3f; m.Right = m.Left = PeEye.Ember; m.Iris = p.Eye.Any && Read.Vivid(p.Eye.Color) > 0.5f ? p.Eye.Color : PeRgb(0xFF2018); m.Lit = 1.5f; m.Gaps = 0; m.Bone = PeRgb(0xDDD4BC); p.Beard = false; if (bald) m.NoBrows = true; m.Marks.Add(PeLines(1.1f)); m.Marks.Add(PeVeins(0x4A3A6A, 0.55f, 12)); m.Marks.Add(PeSoil(0x3A1220, 0.95f, peSunken)); m.Marks.Add(PeSoil(0x6A0A0A, 1.0f, q => q.z < 60 ? 0 : 1.2f * (float)Math.Exp(-(q.x * q.x / 260 + (q.y + 88) * (q.y + 88) / 260)))); // he has just drunk
        }
        private static void PeZombie(Person p, PeMien m, System.Random rnd, bool green)
        {
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); bool Luck(float k) => rnd.NextDouble() < k; float side = Luck(0.5f) ? 1 : -1; bool ghoul = m.Kin == PeKin.Ghoul; p.Skin = PeMuted(p.Skin.Color, 0.40f, 0.55f, 0x4A4A3A, 0.25f); if (p.Hair.Any) p.Hair = PeMuted(p.Hair.Color, 0.16f, 0.7f, 0x2A2418, 0.4f); if (Luck(0.35f)) p.Bald = true; if (green) p.Skin = Read.Plain(new[] { 0x6E8E4A, 0x5E8248, 0x7A8E52 }[rnd.Next(3)]); p.Boots = Read.Plain(0x3A2C1E); m.Look = p.Woman ? 2 : new[] { 2, 3, 6 }[rnd.Next(3)]; m.Skin = p.Woman ? 5 : 2; m.Rot = 1; m.Gaunt = ghoul ? 1.3f : 1.0f; m.Gape = R(0.10f, 0.30f); m.Snarl = 0.4f; m.Frown = 0.2f; m.NoBrows = ghoul || Luck(0.5f); m.Bone = PeRgb(0xA8976A); if (Luck(0.6f) && !ghoul) { m.Right = side > 0 ? PeEye.Blank : PeEye.Ember; m.Left = side > 0 ? PeEye.Ember : PeEye.Blank; } else { m.Right = m.Left = PeEye.Ember; if (Luck(0.35f)) { if (side > 0) m.Right = PeEye.Socket; else m.Left = PeEye.Socket; } } if (!m.Coloured) m.Iris = PeRgb(0xE03020); m.Lit = 1.7f;
            m.Marks.Add(PeRotten(0x20281A, 0.75f)); m.Marks.Add(PeVeins(0x1C1A2A, 0.6f, 8)); m.Marks.Add(PeHole(PeOval(side * 45, -56, 58, 19, 21, 30), true)); if (Luck(0.5f) || ghoul) m.Marks.Add(PeLipless(ghoul ? 1.1f : 0.92f)); if (Luck(0.4f) || ghoul) PeCutNose(m); m.Marks.Add(PeHole(PeOval(-side * R(24, 44), R(38, 60), 70, R(12, 22), R(9, 16), 34), true)); m.Marks.Add(PeHole(PeOval(-side * 40, -120, 20, 16, 13, 30), false));
        }
        private static void PeMummy(Person p, PeMien m, System.Random rnd)
        {
            p.Face = Face.Man; p.Bald = true; m.Look = 2; m.Skin = 2; m.Rot = 1; m.Gaunt = 1.35f; m.Gape = 0.16f; m.NoBrows = true; m.Frown = 0; m.Bone = PeRgb(0xA89060); m.Right = PeEye.Ember; m.Left = rnd.Next(2) == 0 ? PeEye.Socket : PeEye.Ember; if (!m.Coloured) m.Iris = PeRgb(0xFFB020); m.Lit = 2; m.Marks.Add(PeLipless(0.95f)); PeCutNose(m); m.Marks.Add(PeRotten(0x2A1C10, 0.6f));
        }
    }
}
