using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace RotfReborn.Social
{
    public sealed class Emote { public string Name, Sheet; public int[] Frames; public float Scale = 1; public bool Animated => Frames.Length > 1; }

    /// <summary>The AIR client's Emotes: what a word in the chat turns into. Looked up as written first, then without regard to case.</summary>
    public sealed class EmoteTable
    {
        public const int FrameTime = 100;
        private readonly Dictionary<string, Emote> exact = new Dictionary<string, Emote>(), animated = new Dictionary<string, Emote>();
        private readonly Dictionary<string, Emote> lower = new Dictionary<string, Emote>(), lowerAnimated = new Dictionary<string, Emote>();

        public EmoteTable(XElement xml = null)
        {
            if (xml != null)
            {
                foreach (var e in xml.Elements("Emote"))
                    Add(exact, lower, ":" + (string)e.Attribute("id") + ":", (string)e.Element("Texture")?.Element("File"), Scale(e), Int((string)e.Element("Texture")?.Element("Index")));
                foreach (var e in xml.Elements("AnimatedEmote"))
                {
                    var frames = new List<int>(); string sheet = null;
                    foreach (var f in e.Element("Animation")?.Elements("Frame") ?? Array.Empty<XElement>()) { sheet = (string)f.Element("File"); frames.Add(Int((string)f.Element("Index"))); }
                    if (frames.Count > 0) Add(animated, lowerAnimated, ":" + (string)e.Attribute("id") + ":", sheet, Scale(e), frames.ToArray());
                }
            }
            // Emotes.load. 13 is not used, and the second "o.o" replaces the first.
            string[] names = { ":)", ":P", ":|", ":*(", ">:(", ":D", ":(", ":i", ";)", "8)", ":S", ":?", ":O", null, "x.x", "8D", ":sick:", ":Z", "o.o", ">:O", ":X", ":*", "o.o", ";|", ":/", ".-.", ":C", ":s",
                ":pirate:", ":ninja:", "<3", ":k", ":3", ":monkey:", ":fire:", ":a:", ":ross:", ":angy:", ":mad:", ":DDD" };
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] != null) Add(exact, lower, names[i], "emotes", 1, i);
                if (i == 30) Add(exact, lower, ":heart:", "emotes", 1, 30);
                if (i == 31) Add(exact, lower, ":kappa:", "emotes", 1, 31);
            }
            Add(exact, lower, ":pbag:", "lofiObj4", 1.5f, 145); Add(exact, lower, ":cyanbag:", "lofiObj4", 1.5f, 146);
            Add(exact, lower, ":bluebag:", "lofiObj4", 1.5f, 147); Add(exact, lower, ":whitebag:", "lofiObj4", 1.5f, 148);
            Add(exact, lower, ":rip:", "lofiChar216x16", 0.75f, 39);
        }

        public Emote Find(string word)
        {
            if (string.IsNullOrEmpty(word)) return null;
            if (exact.TryGetValue(word, out var e) || animated.TryGetValue(word, out e)) return e;
            word = word.ToLowerInvariant();
            return lower.TryGetValue(word, out e) || lowerAnimated.TryGetValue(word, out e) ? e : null;
        }
        public bool Has(string word) => Find(word) != null;

        private static void Add(Dictionary<string, Emote> names, Dictionary<string, Emote> lowerNames, string name, string sheet, float scale, params int[] frames)
        {
            var e = new Emote { Name = name, Sheet = sheet, Scale = scale, Frames = frames };
            names[name] = e; string low = name.ToLowerInvariant();
            if (!lowerNames.ContainsKey(low)) lowerNames[low] = e;
        }
        private static float Scale(XElement e) => float.TryParse((string)e.Attribute("scale"), NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : 1;
        private static int Int(string s)
        {
            if (s == null) return 0; s = s.Trim();
            return s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? int.Parse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) : int.Parse(s, CultureInfo.InvariantCulture);
        }
    }
}
