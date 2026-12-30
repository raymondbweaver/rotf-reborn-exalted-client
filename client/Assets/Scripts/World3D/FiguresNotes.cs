using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What is known of an enemy from its description: StreamingAssets/Data/Figures.tsv, made by tools/make_figures.py. It goes before every rule of names and pictures.</summary>
    public sealed class Note
    {
        public Plan? Plan, Else; /* Else: when no rule finds a body */ public readonly HashSet<string> Marks = new HashSet<string>(); public readonly List<Swatch> Colors = new List<Swatch>(); public Swatch Glow; public int Rank = 5000; /* how well known: 0 the best */
        private static Dictionary<string, Note> all = new Dictionary<string, Note>();
        public static int Count => all.Count;
        public static Note Of(string id) => id != null && all.TryGetValue(id, out var n) ? n : null;

        public static void Load(string text)
        {
            var d = new Dictionary<string, Note>(); foreach (string line in text.Split('\n'))
            {
                var a = line.TrimEnd('\r').Split('\t'); if (a.Length < 5) continue; var n = new Note(); if (a[1].Length > 0 && Enum.TryParse(a[1].TrimStart('?'), out Plan p)) { if (a[1][0] == '?') n.Else = p; else n.Plan = p; } foreach (string w in a[2].Split(' ')) if (w.Length > 0) n.Marks.Add(w); foreach (string c in a[3].Split(',')) if (c.Length == 6) n.Colors.Add(Read.Plain(Convert.ToInt32(c, 16))); if (a[4].Length == 6) n.Glow = Read.Plain(Convert.ToInt32(a[4], 16)); if (a.Length > 5 && int.TryParse(a[5], out int rank)) n.Rank = rank; d[a[0]] = n;
            }
            all = d;
        }
        /// <summary>The value of a kind such as "Hat.Hood", or none.</summary>
        private T? Value<T>() where T : struct { string kind = typeof(T).Name + "."; foreach (string m in Marks) if (m.StartsWith(kind, StringComparison.Ordinal) && Enum.TryParse(m.Substring(kind.Length), out T v)) return v; return null; }

        /// <summary>Makes a person what the description says.</summary>
        public void Dress(Person p, Read r)
        {
            bool Is(string m) => Marks.Contains(m); if (Value<Face>() is Face f && !(f == Face.Mask && p.Face != Face.Man)) { p.Face = f; if (f != Face.Man && f != Face.Void && f != Face.Skull && f != Face.Mask) { p.Bald = true; p.Beard = false; } if (f == Face.Skull) { p.Hide = Stuff.Bone; p.Skin = Read.Plain(0xD9CFB2); p.Bald = true; } }
            if (Is("stone") || Is("steel") || Is("paper")) { p.Hide = Is("stone") ? Stuff.Stone : Is("steel") ? Stuff.Steel : Stuff.Cloth; p.Dress = World3D.Dress.Rock; p.Bulk = 1.9f; p.Heavy = true; p.Bald = true; p.Hat = Hat.None; p.HeadSize = 0.92f; if (Colors.Count > 0) p.Skin = Colors[0]; if (p.Arms.Hold == Hold.None) p.Arms.Hold = Hold.Claws; }
            else if (Value<Dress>() is Dress d && !(d == World3D.Dress.Tunic && p.Dress == World3D.Dress.Robe)) { if (d == World3D.Dress.Plate && p.Dress != d) p.Bulk = Math.Max(p.Bulk, 1.15f); p.Dress = d; if (d == World3D.Dress.Robe) p.Mantle = true; }
            if (Value<Hat>() is Hat h) { p.Hat = h; if (h != Hat.Hood && h != Hat.Great) p.Bald &= Is("bald") || p.Face != Face.Man; } else if (Is("bald")) { p.Hat = Hat.None; p.Bald = true; } if (Value<Hold>() is Hold w) p.Arms.Hold = w;
            p.OneEye = Is("oneeye") && p.Face != Face.Skull; p.Horns |= Is("horns"); p.Beard |= Is("beard") && (p.Face == Face.Man || p.Face == Face.Orc); p.LongHair |= Is("longhair"); if (Is("longhair")) p.Bald = false; p.Cape |= Is("cape"); p.Shield |= Is("shield"); p.Wings |= Is("wings"); p.Tail |= Is("tail"); p.Hunched |= Is("hunched"); p.Mask |= Is("mask") && p.Face == Face.Man; if (Is("heavy")) { p.Heavy = true; p.Bulk = Math.Max(p.Bulk, 1.7f); } if (Is("belly")) { p.Belly = 1.1f; p.Bulk = Math.Max(p.Bulk, 1.25f); } if (Is("stocky") && !p.Heavy) { p.High = Math.Min(p.High, 0.88f); p.Bulk = Math.Max(p.Bulk, 1.38f); p.HeadSize = Math.Max(p.HeadSize, 1.12f); } if (Is("slim") && !p.Heavy) { p.Bulk = Math.Min(p.Bulk, 0.80f); p.HeadSize = Math.Min(p.HeadSize, 0.92f); } if (p.Heavy && p.Dress == World3D.Dress.Plate) { p.Rich = 3; if (!p.Gem.Any) p.Gem = p.Eye.Any ? p.Eye : p.Trim; } if (Glow.Any) p.Eye = Glow;
        }
    }
}
