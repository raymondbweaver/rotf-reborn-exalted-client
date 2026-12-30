using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RotfReborn.Hud
{
    /// <summary>The JSON of an item's data (Invdata stats, trade items, market offers): only the fields the AIR client reads.</summary>
    public sealed class ItemDataText
    {
        public int Stack; public string ObjectId; public bool Soulbound;
        private static readonly ItemDataText none = new ItemDataText();
        private static readonly Dictionary<string, ItemDataText> read = new Dictionary<string, ItemDataText>();

        /// <summary>Never null; empty for "", "null" and anything unreadable.</summary>
        public static ItemDataText Read(string json)
        {
            if (string.IsNullOrEmpty(json) || json == "null" || json == "{}") return none;
            if (read.TryGetValue(json, out var d)) return d;
            if (read.Count > 500) read.Clear();
            d = new ItemDataText();
            var m = Regex.Match(json, "\"Stack\"\\s*:\\s*(-?[\\d.]+)"); if (m.Success && double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double n)) d.Stack = (int)n;
            m = Regex.Match(json, "\"ObjectId\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""); if (m.Success) d.ObjectId = Regex.Unescape(m.Groups[1].Value);
            m = Regex.Match(json, "\"Soulbound\"\\s*:\\s*(true|[1-9])"); d.Soulbound = m.Success;
            return read[json] = d;
        }
    }
}
