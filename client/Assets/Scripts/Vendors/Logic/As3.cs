using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace RotfReborn.Vendors
{
    /// <summary>The few ActionScript habits the vendor classes rely on: int("0x1F"), XML reads that never fail, and Dictionary order.</summary>
    public static class As3
    {
        /// <summary>int(string): decimal or 0x hex, cut toward zero; anything else is 0.</summary>
        public static int Int(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return uint.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint h) ? (int)h : 0;
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) && Math.Abs(d) < 1e15 ? unchecked((int)(long)d) : 0;
        }
        public static int Int(XElement x, string child) => Int(x?.Element(child)?.Value);
        public static int Attr(XElement x, string attribute) => Int((string)x?.Attribute(attribute));
        public static bool Has(XElement x, string child) => x?.Element(child) != null;
        public static string Id(XElement x) => (string)x?.Attribute("id") ?? "";

        /// <summary>
        /// The order "for each" walks a Dictionary with int keys: slot by slot of the player's open hash table (a key starts at key modulo the table size,
        /// the first step is 8 and each next one longer by one, the table doubles at 80% full). The market's item list is shown in exactly this order.
        /// </summary>
        public static List<int> DictionaryOrder(IEnumerable<int> keys)
        {
            int[] table = NewTable(4); int count = 0;
            foreach (int key in keys)
            {
                if (key < 0 || !Insert(table, key)) continue;
                count++;
                if (5 * (count + 1) <= 4 * table.Length) continue;
                int[] bigger = NewTable(table.Length * 2);
                foreach (int k in table) if (k >= 0) Insert(bigger, k);
                table = bigger;
            }
            return table.Where(k => k >= 0).ToList();
        }
        private static int[] NewTable(int size) { var t = new int[size]; for (int i = 0; i < size; i++) t[i] = -1; return t; }
        private static bool Insert(int[] t, int key)
        {
            int at = key & (t.Length - 1);
            for (int step = 8; t[at] >= 0; at = (at + step++) & (t.Length - 1)) if (t[at] == key) return false;
            t[at] = key; return true;
        }
    }
}
