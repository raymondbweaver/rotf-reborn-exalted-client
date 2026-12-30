using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace RotfReborn.Screens
{
    // The /char/list reply and what the menus work out from it. No Unity types here, so tests/Screens.Tests runs all of it.

    internal static class X
    {
        /// <summary>int() of ActionScript: decimal or 0x, and 0 for anything else.</summary>
        public static int Int(string s, int none = 0)
        {
            s = s?.Trim(); if (string.IsNullOrEmpty(s)) return none;
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return int.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int h) ? h : none;
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) && Math.Abs(d) <= int.MaxValue ? (int)d : none;
        }
        public static double Num(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : 0;
        public static int Int(XElement e, string child, int none = 0) => Int((string)e?.Element(child), none);
        public static int Attr(XElement e, string name) => Int((string)e?.Attribute(name));
        public static string Text(XElement e, string child) => (string)e?.Element(child) ?? "";
        public static int[] Ints(string s) => string.IsNullOrWhiteSpace(s) ? Array.Empty<int>() : s.Split(',').Select(v => Int(v)).ToArray();
    }

    /// <summary>com.company.assembleegameclient.util.FameUtil.</summary>
    public static class FameUtil
    {
        public static readonly int[] Stars = { 20, 150, 400, 800, 2000 };
        /// <summary>Star colours by rank: light blue, dark blue, red, orange, yellow.</summary>
        public static readonly int[] Colors = { 0x8A98DE, 0x314DDB, 0xC1272D, 0xF7931E, 0xFFFF00 };
        public static int NumStars(int fame) { int n = 0; while (n < Stars.Length && fame >= Stars[n]) n++; return n; }
        /// <summary>The fame of the next star, or -1 when all are earned.</summary>
        public static int NextStar(int best, int fame) { int f = Math.Max(best, fame); foreach (int s in Stars) if (s > f) return s; return -1; }
        /// <summary>The colour of a player's star: one step per number of classes, white when every star is earned.</summary>
        public static int StarColor(int stars, int classes) => classes > 0 && stars / classes < Colors.Length ? Colors[Math.Max(0, stars / classes)] : 0xFFFFFF;
    }

    /// <summary>One player class from PlayersCXML (kabam.rotmg.classes.model.CharacterClass).</summary>
    public sealed class ClassInfo
    {
        public int Type; public string Id, Description, File; public int Index; public int[] SlotTypes;
        /// <summary>Top values in the order of the "x/8" on a card: hp, mp, attack, defense, speed, dexterity, vitality, wisdom.</summary>
        public readonly int[] Max = new int[8];
        public readonly List<(int type, string id, int level)> Unlocks = new List<(int, string, int)>();
        private static readonly string[] statNames = { "MaxHitPoints", "MaxMagicPoints", "Attack", "Defense", "Speed", "Dexterity", "HpRegen", "MpRegen" };
        public static IReadOnlyList<string> StatNames => statNames;

        public static ClassInfo Parse(XElement x)
        {
            var c = new ClassInfo { Type = X.Attr(x, "type"), Id = (string)x.Attribute("id"), Description = X.Text(x, "Description"), SlotTypes = X.Ints(X.Text(x, "SlotTypes")) };
            var tex = x.Element("AnimatedTexture"); c.File = X.Text(tex, "File"); c.Index = X.Int(tex, "Index");
            for (int i = 0; i < 8; i++) c.Max[i] = X.Attr(x.Element(statNames[i]), "max");
            foreach (var u in x.Elements("UnlockLevel")) c.Unlocks.Add((X.Attr(u, "type"), u.Value.Trim(), X.Attr(u, "level")));
            return c;
        }
    }

    public enum SkinState { Owned, Purchasable, Purchasing, Locked }

    /// <summary>One skin of one class. Id 0 is the class's own look, "Classic".</summary>
    public sealed class Skin
    {
        public int Id, UnlockLevel, Cost = 300, Index; public string Name, File; public bool Is16, Hidden; public SkinState State;
    }

    /// <summary>kabam.rotmg.classes.model.ClassesModel with its parse commands: every class, its skins, what is owned and what a skin costs.</summary>
    public sealed class ClassesModel
    {
        private const int WizardId = 782;
        private readonly Dictionary<int, List<Skin>> skins = new Dictionary<int, List<Skin>>();
        private readonly List<int> order = new List<int>(); // as the AIR client makes them: a class an unlock names comes before its own XML
        private readonly Dictionary<int, int> maxLevel = new Dictionary<int, int>();
        public readonly List<ClassInfo> Classes = new List<ClassInfo>();
        public int SelectedClass = WizardId, SelectedSkin;

        public ClassesModel(IEnumerable<XElement> players, IEnumerable<XElement> skinXml)
        {
            void Know(int type) { if (!order.Contains(type)) order.Add(type); }
            foreach (var p in players)
            {
                var c = ClassInfo.Parse(p); Classes.Add(c); Know(c.Type); foreach (var u in c.Unlocks) Know(u.type);
                skins[c.Type] = new List<Skin> { new Skin { Name = "Classic", File = c.File, Index = c.Index, State = SkinState.Owned } };
            }
            foreach (var s in skinXml)
            {
                int owner = X.Int(s, "PlayerClassType");
                Add(owner, s);
                if (s.Element("MultiClass") != null) foreach (int t in order) if (t != owner) Add(t, s);
            }
        }

        private void Add(int type, XElement s)
        {
            if (!skins.TryGetValue(type, out var list)) return;
            var tex = s.Element("AnimatedTexture"); string file = X.Text(tex, "File");
            list.Add(new Skin { Id = X.Attr(s, "type"), Name = (string)s.Attribute("id"), UnlockLevel = X.Int(s, "UnlockLevel"), Cost = X.Int(s, "Cost", 300), File = file, Index = X.Int(tex, "Index"), Is16 = file.Contains("16"), Hidden = s.Element("Hidden") != null, State = SkinState.Locked });
        }

        public ClassInfo Class(int type) => Classes.FirstOrDefault(c => c.Type == type);
        public IReadOnlyList<Skin> Skins(int type) => skins.TryGetValue(type, out var l) ? l : (IReadOnlyList<Skin>)Array.Empty<Skin>();
        /// <summary>A skin of the class, or its own look when it has none of that id.</summary>
        public Skin SkinOf(int type, int id) { var l = Skins(type); return l.FirstOrDefault(s => s.Id == id) ?? l.FirstOrDefault(); }
        private Skin FirstWith(int id) { foreach (int t in order) { var s = Skins(t).FirstOrDefault(v => v.Id == id); if (s != null) return s; } return null; }

        public void Select(int type, int skin) { SelectedClass = type; SelectedSkin = SkinOf(type, skin)?.Id ?? 0; }

        /// <summary>ResetClassDataCommand then ParseCharListXmlCommand.</summary>
        public void ReadCharList(XElement list)
        {
            foreach (var l in skins.Values) foreach (var s in l) if (s.Id != 0) s.State = SkinState.Locked;
            maxLevel.Clear();
            foreach (var m in list.Elements("MaxClassLevelList").Elements("MaxClassLevel")) maxLevel[X.Attr(m, "classType")] = X.Attr(m, "maxLevel");
            foreach (var pair in skins) { maxLevel.TryGetValue(pair.Key, out int top); foreach (var s in pair.Value) if (s.State == SkinState.Locked && top >= s.UnlockLevel) s.State = SkinState.Purchasable; }
            foreach (var c in list.Elements("ItemCosts").Elements("ItemCost")) { var s = FirstWith(X.Attr(c, "type")); if (s != null) s.Cost = X.Int(c.Value); }
            foreach (int id in X.Ints(X.Text(list, "OwnedSkins"))) { var s = FirstWith(id); if (s != null) s.State = SkinState.Owned; }
        }
    }

    /// <summary>com.company.assembleegameclient.appengine.SavedCharacter: one &lt;Char&gt;.</summary>
    public sealed class SavedChar
    {
        public XElement Xml; public int Id, Type, Skin, Level, Exp, Fame, Tex1, Tex2, SkillPoints; public bool Favorite; public string CreationDate;
        /// <summary>Same order as ClassInfo.Max.</summary>
        public int[] Stats; public int[] Runes, Equipment;
        public Metrics Metrics;

        public static SavedChar Parse(XElement x) => new SavedChar
        {
            Xml = x, Id = X.Attr(x, "id"), Type = X.Int(x, "ObjectType"), Skin = X.Int(x, "Texture"), Level = X.Int(x, "Level"), Exp = X.Int(x, "Exp"), Fame = X.Int(x, "CurrentFame"),
            Tex1 = X.Int(x, "Tex1"), Tex2 = X.Int(x, "Tex2"), SkillPoints = X.Int(x, "SkillPoints"), Favorite = X.Int(x, "Favorite") == 1, CreationDate = x.Element("CreationDate") == null ? "Unknown" : X.Text(x, "CreationDate"),
            Stats = ClassInfo.StatNames.Select(n => X.Int(x, n)).ToArray(), Runes = X.Ints(X.Text(x, "CoreRunesSlots")), Equipment = X.Ints(X.Text(x, "Equipment")), Metrics = Metrics.Parse(X.Text(x, "PCStats")),
        };

        public int MaxedStats(ClassInfo c) { int n = 0; if (c != null) for (int i = 0; i < 8; i++) if (Stats[i] >= c.Max[i]) n++; return n; }

        /// <summary>Favourites first, then the last played, then by experience.</summary>
        public static int Compare(SavedChar a, SavedChar b, IReadOnlyDictionary<int, long> lastUse)
        {
            if (a.Favorite != b.Favorite) return a.Favorite ? -1 : 1;
            long ua = 0, ub = 0; lastUse?.TryGetValue(a.Id, out ua); lastUse?.TryGetValue(b.Id, out ub);
            return ua != ub ? ub.CompareTo(ua) : b.Exp.CompareTo(a.Exp);
        }
    }

    internal static class MenuRules
    {
        /// <summary>ServerBox: what it says and in which colour.</summary>
        public static (string text, uint color) Status(Session.ServerInfo s)
            => (!string.IsNullOrEmpty(s.UsageText) ? s.UsageText : s.Full ? "Full" : s.Crowded ? "Crowded" : "Normal", s.Full ? 0xFF0000u : s.Crowded ? 0xFC8642u : 0x00FF00u);
    }

    /// <summary>One line of the graveyard or of the news in /char/list.</summary>
    public sealed class NewsItem
    {
        public string Icon, Title, Tagline, Link; public int Date, CharId;
        public bool IsDeath => Icon == "fame";
        public static List<NewsItem> ParseAll(XElement root) => root.Elements("News").Elements("Item").Select(i => new NewsItem
        { Icon = X.Text(i, "Icon"), Title = X.Text(i, "Title"), Tagline = X.Text(i, "TagLine"), Link = X.Text(i, "Link"), Date = X.Int(i, "Date"), CharId = X.Int(i, "CharId") }).ToList();

        /// <summary>GraveyardLine.getTimeDiff.</summary>
        public string Age(long nowSeconds)
        {
            long d = nowSeconds - Date;
            return d <= 0 ? "now" : d < 60 ? d + " seconds ago" : d < 3600 ? d / 60 + " minutes ago" : d < 86400 ? d / 3600 + " hours ago" : d / 86400 + " days ago";
        }
    }

    /// <summary>SavedCharactersList and PlayerModel.</summary>
    public sealed class AccountModel
    {
        public int AccountId = -1, Credits, Fame, TotalFame, BestCharFame, Legion, SlotPrice, MaxChars, NextCharId, GuildFameBoost, GuildRank, Stars;
        public string Name = "", GuildName = "", MenuMusic = "", BanNotice = ""; public bool SlotCostsFame, NameChosen, Admin, Verified;
        public readonly List<SavedChar> Chars = new List<SavedChar>();
        public readonly Dictionary<int, (int level, int fame)> Best = new Dictionary<int, (int, int)>();
        public List<NewsItem> News = new List<NewsItem>();
        private readonly Dictionary<string, string> availability = new Dictionary<string, string>();

        public static AccountModel Parse(XElement list, IReadOnlyDictionary<int, long> lastUse = null)
        {
            var m = new AccountModel(); if (list == null) return m;
            var a = list.Element("Account"); var stats = a?.Element("Stats"); var guild = a?.Element("Guild");
            m.AccountId = X.Int(a, "AccountId", -1); m.Name = X.Text(a, "Name"); m.NameChosen = a?.Element("NameChosen") != null; m.Admin = a?.Element("Admin") != null; m.Verified = X.Text(a, "Verified") == "true";
            m.Credits = X.Int(a, "Credits"); m.Legion = X.Int(a, "Legion"); m.SlotPrice = X.Int(a, "NextCharSlotPrice"); m.SlotCostsFame = X.Int(a, "NextCharSlotCurrency") == 1; m.MenuMusic = X.Text(a, "MenuMusic");
            m.Fame = X.Int(stats, "Fame"); m.TotalFame = X.Int(stats, "TotalFame"); m.BestCharFame = X.Int(stats, "BestCharFame");
            m.GuildName = X.Text(guild, "Name"); m.GuildRank = X.Int(guild, "Rank"); m.GuildFameBoost = X.Int(guild, "FameBoost");
            m.MaxChars = X.Attr(list, "maxNumChars"); m.NextCharId = X.Attr(list, "nextCharId"); m.BanNotice = X.Text(list, "BanNotice");
            if (stats != null) foreach (var c in stats.Elements("ClassStats")) { int fame = X.Int(c, "BestFame"); m.Best[X.Attr(c, "objectType")] = (X.Int(c, "BestLevel"), fame); m.Stars += FameUtil.NumStars(fame); }
            foreach (var c in list.Elements("Char")) m.Chars.Add(SavedChar.Parse(c));
            // List.Sort is not stable; OrderBy is, so equal characters keep the server's order.
            var sorted = m.Chars.OrderBy(c => c, Comparer<SavedChar>.Create((p, q) => SavedChar.Compare(p, q, lastUse))).ToList(); m.Chars.Clear(); m.Chars.AddRange(sorted);
            foreach (var c in list.Elements("ClassAvailabilityList").Elements("ClassAvailability")) m.availability[(string)c.Attribute("id") ?? ""] = c.Value.Trim();
            m.News = NewsItem.ParseAll(list);
            return m;
        }

        public int FreeSlots => Math.Max(0, MaxChars - Chars.Count);
        public int BestLevel(int type) => Best.TryGetValue(type, out var b) ? b.level : 0;
        public int BestFame(int type) => Best.TryGetValue(type, out var b) ? b.fame : 0;
        public bool Unavailable(ClassInfo c) => Is(c, "unavailable");
        /// <summary>May a character of this class be made: opened by the server, or every class it asks for is far enough.</summary>
        public bool Unlocked(ClassInfo c) => Is(c, "unrestricted") || LevelsMet(c);
        public bool LevelsMet(ClassInfo c) => c.Unlocks.All(u => BestLevel(u.type) >= u.level);
        private bool Is(ClassInfo c, string what) => availability.TryGetValue(c.Id, out string v) && v == what;
        public int SlotFunds => SlotCostsFame ? Fame : Credits;
    }
}
