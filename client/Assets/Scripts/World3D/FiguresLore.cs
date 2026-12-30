using System;
using System.Collections.Generic;

namespace RotfReborn.World3D
{
    /// <summary>What the wiki tells of an enemy or an item, boiled down to the words the rules know: StreamingAssets/Data/Lore.tsv, made by tools/side/lore.py.</summary>
    public static class Lore
    {
        private static Dictionary<string, string> words = new Dictionary<string, string>();
        public static void Load(string tsv) { var d = new Dictionary<string, string>(); foreach (string l in tsv.Split('\n')) { int i = l.IndexOf('\t'); if (i > 0) d[l.Substring(0, i)] = l.Substring(i + 1).TrimEnd('\r'); } words = d; }
        public static string Of(string id) => id != null && words.TryGetValue(id, out string s) ? s : "";
    }
}
