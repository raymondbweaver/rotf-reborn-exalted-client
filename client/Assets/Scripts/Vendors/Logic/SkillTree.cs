using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using RotfReborn.Protocol;

namespace RotfReborn.Vendors
{
    /// <summary>One &lt;Rune&gt; of SkillTreeNodes.xml (AIR desc/NodeAttributes).</summary>
    public sealed class SkillNode
    {
        public struct Boost { public string Type, Stat; public int Value; }
        public int Id, Amount; public string AddType, Stat; public bool IsMain, IsBig; public readonly List<Boost> Boosts = new List<Boost>();

        public SkillNode(XElement x)
        {
            string A(XElement e, string n) => (string)e.Attribute(n) ?? "";
            Id = As3.Attr(x, "id"); Amount = As3.Attr(x, "amount"); AddType = A(x, "addType"); Stat = A(x, "stat"); IsMain = A(x, "type") == "Main"; IsBig = !IsMain && AddType != "Raw";
            foreach (var b in x.Elements("MainBoost")) Boosts.Add(new Boost { Type = A(b, "type"), Stat = A(b, "stat"), Value = As3.Attr(b, "value") });
        }
        public static List<SkillNode> Parse(string xml) => Parse(XElement.Parse(xml));
        public static List<SkillNode> Parse(XElement root) => root.Elements("Rune").Select(x => new SkillNode(x)).ToList();

        /// <summary>NodeUtil.convertNodeStatName.</summary>
        public static string ShortName(string stat)
        {
            switch (stat)
            {
                case "Dexterity": return "DEX"; case "Attack": return "ATK"; case "Speed": return "SPD"; case "Health": return "HP"; case "Mana": return "MP";
                case "Wisdom": return "WIS"; case "Vitality": return "VIT"; case "Defense": return "DEF"; case "Evasion": return "EVA"; case "rof": return "Fire Rate"; default: return stat;
            }
        }
        public string TipTitle => IsMain ? Stat : "Node";
        public string TipText => IsMain ? string.Concat(Boosts.Select(b => (b.Value >= 0 ? "+" : "") + b.Value + (b.Type == "Raw" ? "" : "%") + " " + ShortName(b.Stat) + "\n")) : Amount + (AddType == "Raw" ? "" : "%") + " " + ShortName(Stat);
        /// <summary>Cell of the sheet skillTreeNodes8x8 (NodeUtil.getNodeIconByTYPE and getMainNodeIconByTYPE).</summary>
        public int Icon
        {
            get
            {
                int i = IsMain ? Array.IndexOf(MainIcons, Stat) : Array.IndexOf(Icons, Stat);
                return IsMain ? (i < 0 ? 23 : 16 + i) : Math.Max(i, 0);
            }
        }
        private static readonly string[] Icons = { "Health", "Mana", "Attack", "Defense", "Speed", "Dexterity", "Vitality", "Wisdom", "rof", "Evasion", "LootBoost" };
        private static readonly string[] MainIcons = { "Survivor", "Infiltrator", "Sentinel", "Looter", "Maniac", "Butcher", "Juggernaut", "Adept" };
        public int BackSize => IsMain ? 50 : IsBig ? 35 : 28;
        public int IconSize => IsMain ? 80 : IsBig ? 60 : 40;
    }

    /// <summary>State behind MemSkilltree and NodeDisplayScreen: a grid 13 wide, one main node, and nodes that must touch what is already taken.</summary>
    public sealed class SkillTreeModel
    {
        public const int Columns = 13, MaxNodes = 82;
        public const int Taken = 1, Free = 2, Hidden = 3; // NodeIcon.state_

        public readonly IReadOnlyList<SkillNode> Nodes; private readonly Dictionary<int, int> indexOf = new Dictionary<int, int>();
        public int Main { get; private set; } public readonly List<int> Selected = new List<int>();
        /// <summary>Asked each time, for the player's stats change while the screen is open.</summary>
        public Func<bool> Maxed = () => false; public Func<int> Points = () => 0;
        public bool Loaded { get; private set; }

        public SkillTreeModel(IReadOnlyList<SkillNode> nodes) { Nodes = nodes; for (int i = 0; i < nodes.Count; i++) if (!indexOf.ContainsKey(nodes[i].Id)) indexOf[nodes[i].Id] = i; }

        /// <summary>The /char/grabNodes reply: the main node, then the others.</summary>
        public void Load(string reply)
        {
            if (string.IsNullOrEmpty(reply)) return;
            int[] v = reply.Split(',').Select(As3.Int).ToArray();
            Main = v[0]; Selected.Clear(); Selected.AddRange(v.Skip(1).Where(i => i > 0).Take(MaxNodes)); Loaded = true;
        }

        public string Header => Selected.Count + "/" + Points();
        private bool CanTakeMain => Maxed() && Main == 0;
        private bool CanTakeNode => Maxed() && Main != 0 && Selected.Count < Points();

        private static bool Touch(int a, int b) => a / Columns == b / Columns && Math.Abs(a % Columns - b % Columns) == 1 || a % Columns == b % Columns && Math.Abs(a / Columns - b / Columns) == 1;
        private int Index(int id) => indexOf.TryGetValue(id, out int i) ? i : -1;
        private bool TouchesTaken(int index)
        {
            int main = Main == 0 ? -1 : Index(Main);
            if (main >= 0 && Touch(main, index)) return true;
            foreach (int id in Selected) { int i = Index(id); if (i >= 0 && Touch(i, index)) return true; }
            return false;
        }

        public int State(int index)
        {
            var n = Nodes[index];
            if (n.IsMain) return n.Id == Main ? Taken : CanTakeMain ? Free : Hidden;
            if (Selected.Contains(n.Id)) return Taken;
            bool show = Main != 0 && (CanTakeNode || Selected.Count >= Points());
            return show && TouchesTaken(index) ? Free : Hidden;
        }

        /// <summary>A click on a node. Returns the sound the AIR client plays, or null.</summary>
        public string Click(int index)
        {
            var n = Nodes[index];
            if (State(index) != Free || !Maxed()) return "error";
            if (Main == 0)
            {
                if (!n.IsMain) return null;
                Main = n.Id; return null;
            }
            if (n.IsMain) return null;
            if (!CanTakeNode) return "error";
            if (Selected.Contains(n.Id) || !TouchesTaken(index) || Selected.Count >= MaxNodes) return null;
            Selected.Add(n.Id); return "button_click";
        }

        public SaveSkillTreeNodes Packet() => new SaveSkillTreeNodes { MainNode = Main, Nodes = Selected.Where(i => i > 0).ToArray() };

        /// <summary>MyTree.RotF: big endian ints, the main node first. Null when there is nothing to export.</summary>
        public byte[] Export()
        {
            if (!Maxed() || Main <= 0) return null;
            var w = new WireWriter(); w.I32(Main); foreach (int i in Selected) if (i > 0) w.I32(i);
            return w.ToArray();
        }
        /// <summary>Takes a tree from a file, but only one that adds to what is taken, is in one piece and is paid for by the free points.</summary>
        public bool Import(byte[] file)
        {
            if (!Loaded || !Maxed() || file == null || file.Length < 4) return false;
            var r = new WireReader(file, 0, file.Length); int main = r.I32(); var all = new List<int>();
            for (int k = 0; k < MaxNodes && r.BytesAvailable >= 4; k++)
            {
                int id = r.I32(), i = Index(id);
                if (id > 0 && !all.Contains(id) && i >= 0 && !Nodes[i].IsMain) all.Add(id);
            }
            int at = Index(main);
            if (at < 0 || !Nodes[at].IsMain || Main != 0 && main != Main) return false;
            var add = all.Where(i => !Selected.Contains(i)).ToList();
            if (add.Count > Points() - Selected.Count || Selected.Any(i => !all.Contains(i)) || !Connected(main, all)) return false;
            Main = main; Selected.AddRange(add.Take(MaxNodes - Selected.Count)); return true;
        }
        private bool Connected(int main, List<int> ids)
        {
            var reached = new List<int> { Index(main) }; var left = ids.Select(Index).ToList();
            for (bool more = true; more && left.Count > 0;)
            {
                more = false;
                for (int i = left.Count - 1; i >= 0; i--)
                    if (reached.Any(r => Touch(r, left[i]))) { reached.Add(left[i]); left.RemoveAt(i); more = true; }
            }
            return left.Count == 0;
        }

        /// <summary>The "Check" button: the sum of all boosts, raw ones first, each group by name.</summary>
        public string Overview()
        {
            if (Main <= 0) return "";
            var raw = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase); var percent = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            void Add(SortedDictionary<string, int> to, string stat, int v) { to.TryGetValue(stat, out int old); to[stat] = old + v; }
            foreach (int id in Selected)
            {
                int i = Index(id); if (i < 0 || Nodes[i].IsMain) continue;
                if (Nodes[i].AddType == "Raw") Add(raw, Nodes[i].Stat, Nodes[i].Amount); else if (Nodes[i].AddType == "Percentage") Add(percent, Nodes[i].Stat, Nodes[i].Amount);
            }
            int m = Index(Main);
            if (m >= 0 && Nodes[m].IsMain) foreach (var b in Nodes[m].Boosts) Add(percent, b.Stat, b.Value); // even Evasion's raw 25 is shown as percent, as in the AIR client
            string Name(string s) => s == "rof" ? "Rate of Fire" : s == "LootBoost" ? "Loot Boost" : s;
            string Lines(SortedDictionary<string, int> d, string end) => string.Concat(d.Where(k => k.Value != 0).Select(k => Name(k.Key) + (k.Value > 0 ? ": +" : ": ") + k.Value + end + "\n"));
            return Lines(raw, "") + Lines(percent, "%");
        }
    }
}
