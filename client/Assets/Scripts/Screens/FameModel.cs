using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace RotfReborn.Screens
{
    /// <summary>io.decagames.rotmg.characterMetrics: the counters of a character, base64 of (byte id, int32 value) pairs in &lt;PCStats&gt;.</summary>
    public sealed class Metrics
    {
        public const int Shots = 0, Hits = 1, Abilities = 2, Tiles = 3, Teleports = 4, Potions = 5, Kills = 6, Assists = 7, GodKills = 8, GodAssists = 9, CubeKills = 10, OryxKills = 11, Quests = 12, LevelUps = 19, SecondsActive = 20;
        private readonly Dictionary<int, int> values = new Dictionary<int, int>();
        public int this[int id] { get => values.TryGetValue(id, out int v) ? v : 0; set => values[id] = value; }

        public static Metrics Parse(string text)
        {
            var m = new Metrics(); if (string.IsNullOrWhiteSpace(text)) return m;
            text = text.Trim().TrimEnd('=').Replace('-', '+').Replace('_', '/'); text += new string('=', (4 - text.Length % 4) % 4);
            byte[] b; try { b = Convert.FromBase64String(text); } catch (FormatException) { return m; }
            for (int i = 0; i + 5 <= b.Length; i += 5) m[(sbyte)b[i]] = b[i + 1] << 24 | b[i + 2] << 16 | b[i + 3] << 8 | b[i + 4];
            return m;
        }
        /// <summary>Every dungeon counter: 13 to 72 but for the two in between that are not dungeons.</summary>
        public int Dungeons { get { int n = 0; for (int i = 13; i <= 72; i++) if (i != LevelUps && i != SecondsActive) n += this[i]; return n; } }

        /// <summary>FameContentPopupMediator.showCompletedDungeons: name, the dungeon whose portal is its icon, counter.</summary>
        public static readonly (string name, string portal, int id)[] DungeonList =
        {
            ("Pirate Cave", null, 13), ("Undead Lair", null, 14), ("Abyss of Demons", null, 15), ("Malphas' Hideout", null, 60), ("Stheno's Den", null, 59), ("Limon's Fantasy", null, 61), ("Twilight Necropolis", null, 66), ("Icy Peaks", null, 67),
            ("Anubis' Lair", null, 64), ("The Showcase", null, 63), ("Illusion", null, 65), ("Asgard", null, 68), ("Craig's Castle", "Craigs Castle", 69), ("Tomb of Decaying Death", null, 71), ("Oryx's Ruins", null, 70), ("Snake Pit", null, 16),
            ("Spider Den", null, 17), ("Sprite World", null, 18), ("Tomb of the Ancients", null, 21), ("Scorched Plains", null, 72), ("Ocean Trench", null, 22), ("Forbidden Jungle", null, 23), ("Manor of the Immortals", null, 24), ("Forest Maze", null, 25),
            ("The Hive", null, 43), ("Haunted Cemetery", null, 28), ("Cave of a Thousand Treasures", "Cave of A Thousand Treasures", 29), ("Mad Lab", null, 30), ("Davy Jones' Locker", null, 31), ("Deadwater Docks", null, 35), ("The Crawling Depths", null, 36),
            ("Woodland Labyrinth", null, 37), ("The Shatters", null, 39), ("Puppet Master's Theatre", null, 41), ("Toxic Sewers", null, 42), ("Lost Halls", null, 47), ("Puppet Master's Encore", null, 50),
        };

        /// <summary>FameContentPopupMediator.showStats: label, value, tooltip.</summary>
        public IEnumerable<(string label, string value, string tip)> StatLines()
        {
            double accuracy = this[Hits] > 0 && this[Shots] > 0 ? 100.0 * this[Hits] / this[Shots] : 0;
            yield return ("Shots Fired", this[Shots].ToString(), "The total number of shots fired by this character.");
            yield return ("Shots Hit", this[Hits].ToString(), "The total number of enemy hitting shots fired by this character.");
            yield return ("Potions Drunk", this[Potions].ToString(), "The number of potions this character has consumed.");
            yield return ("Abilities Used", this[Abilities].ToString(), "The number of times this character used their abilities.");
            yield return ("Teleported", this[Teleports].ToString(), "The number of times this character has teleported.");
            yield return ("Dungeons Completed", Dungeons.ToString(), "The number of dungeons completed by this character.");
            yield return ("Monster Kills", this[Kills].ToString(), "Total number of monsters killed by this character.");
            yield return ("God Kills", this[GodKills].ToString(), "Total number of Gods killed by this character.");
            yield return ("Oryx Kills", this[OryxKills].ToString(), "Total number of Oryx kills for this character.");
            yield return ("Monster Assists", this[Assists].ToString(), "Total number of monster kills assisted by this character.");
            yield return ("God Assists", this[GodAssists].ToString(), "Total number of God kills assisted by this character.");
            yield return ("Party Level Ups", this[LevelUps].ToString(), "Total number of level ups assisted by this character.");
            yield return ("Quests Completed", this[Quests].ToString(), "Total number of quests completed by this character.");
            yield return ("Cube Kills", this[CubeKills].ToString(), "Total number of Cube Enemies killed by this character.");
            yield return ("Accuracy", accuracy.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "%", "");
            yield return ("Tiles Seen", this[Tiles].ToString(), "");
            yield return ("Minutes Active", (this[SecondsActive] / 60).ToString(), "Time spent actively defeating Oryx's minions.");
        }
    }

    /// <summary>io.decagames.rotmg.fame.data: what a living character would earn on death.</summary>
    public sealed class TotalFame
    {
        public sealed class Bonus { public int Id, Percent, Flat, Level, Fame; public string Name, Text; public bool Earned; }

        // FameBonusConfig, with the names and texts of the server's language list.
        private static readonly (int percent, int flat, int level, string name, string text)[] config =
        {
            (10, 10, 2, "Legacy Builder", "Beat previous best level for this class."), (25, 0, 20, "Thirsty", "Never drank a potion."), (25, 0, 20, "Pacifist", "Never dealt any damage with shots."), (25, 0, 20, "Mundane", "Never used special ability."),
            (25, 0, 20, "Boots on the Ground", "Never teleported."), (10, 0, 1, "Tunnel Rat", "Completed the Pirate Cave, Spider Den, Forbidden Jungle, Snake Pit, Sprite World, Undead Lair, Abyss of Demons, Tomb of The Ancients, Ocean Trench and Manor of the Immortals."),
            (10, 0, 20, "Enemy of the Gods", "More than 10% of kills are gods."), (10, 0, 20, "Slayer of the Gods", "More than 50% of kills are gods."), (10, 0, 1, "Oryx Slayer", "Dealt the killing blow to Oryx."), (10, 0, 20, "Accurate", "Accuracy of better than 25%."),
            (10, 0, 20, "Sharpshooter", "Accuracy of better than 50%."), (10, 0, 20, "Sniper", "Accuracy of better than 75%."), (5, 0, 1, "Explorer", "More than 1 million tiles uncovered."), (5, 0, 1, "Cartographer", "More than 4 million tiles uncovered."),
            (5, 0, 20, "Friend of the Cubes", "Never killed a cube."), (5, 0, 20, "", ""), (10, 0, 1, "First Born", "Best fame of any of your previous incarnations."), (10, 0, 1, "", ""), (10, 0, 1, "Team Player", "More than 100 party member level ups."),
            (10, 0, 1, "Leader of Men", "More than 1000 party member level ups."), (10, 20, 1, "Ancestor", "The first in a long line of heroes."), (5, 0, 1, "Doer of Deeds", "More than 1000 quests completed."), (-1, -1, 1, "Well Equipped", "Combined Fame Bonus of all worn equipment."),
        };
        private static readonly int[] shown = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16, 18, 19, 20, 21, 22 };
        private static readonly int[] tunnelRat = { 13, 14, 15, 16, 17, 18, 21, 22, 23, 24 };
        private readonly Dictionary<int, Bonus> earned = new Dictionary<int, Bonus>();
        public int Base { get; } public int OnDeath { get; private set; }
        private readonly int level;

        /// <summary>FameTracker.getCurrentTotalFame. equipment is the sum of FameBonus of the four worn items.</summary>
        public TotalFame(int baseFame, int level, Metrics m, int equipment, int accountTotalFame, int bestCharFame, int guildBoost)
        {
            Base = OnDeath = baseFame; this.level = level;
            if (accountTotalFame == 0) Add(20);
            if (m[Metrics.Potions] == 0) Add(1);
            if (m[Metrics.Hits] == 0) Add(2);
            if (m[Metrics.Abilities] == 0) Add(3);
            if (m[Metrics.Teleports] == 0) Add(4);
            if (tunnelRat.All(d => m[d] > 0)) Add(5);
            double kills = m[Metrics.Kills], gods = m[Metrics.GodKills];
            if (kills + gods > 0) { if (gods / (kills + gods) > 0.1) Add(6); if (gods / (kills + gods) > 0.5) Add(7); }
            if (m[Metrics.OryxKills] > 0) Add(8);
            if (m[Metrics.Hits] > 0 && m[Metrics.Shots] > 0) { double a = (double)m[Metrics.Hits] / m[Metrics.Shots]; if (a > 0.25) Add(9); if (a > 0.5) Add(10); if (a > 0.75) Add(11); }
            if (m[Metrics.Tiles] > 1000000) Add(12);
            if (m[Metrics.Tiles] > 4000000) Add(13);
            if (m[Metrics.CubeKills] == 0) Add(14);
            if (m[Metrics.LevelUps] > 100) Add(18);
            if (m[Metrics.LevelUps] > 1000) Add(19);
            if (m[Metrics.Quests] > 1000) Add(21);
            Add(Make(22), (int)Math.Floor(equipment * OnDeath / 100.0));
            if (OnDeath > bestCharFame) Add(16);
            if (guildBoost > 0) OnDeath += (int)Math.Floor(OnDeath * (1 + guildBoost / 100.0)) - OnDeath;
        }

        private static Bonus Make(int id) { var c = config[id]; return new Bonus { Id = id, Percent = c.percent, Flat = c.flat, Level = c.level, Name = c.name, Text = c.text }; }
        private void Add(int id) { var b = Make(id); if (level >= b.Level) Add(b, (int)Math.Floor(b.Percent * OnDeath / 100.0 + b.Flat)); }
        private void Add(Bonus b, int fame) { b.Fame = fame; b.Earned = true; earned[b.Id] = b; OnDeath += fame; }

        /// <summary>FameContentPopupMediator.showBonuses: those of our level by fame, then the ones still locked by level.</summary>
        public List<(Bonus bonus, bool locked)> List()
        {
            var all = shown.Select(i => earned.TryGetValue(i, out var b) ? b : Make(i)).OrderBy(b => b.Level).ToList();
            return all.Where(b => level >= b.Level).OrderByDescending(b => b.Fame).Select(b => (b, false)).Concat(all.Where(b => level < b.Level).Select(b => (b, true))).ToList();
        }
    }

    /// <summary>One counting line of the fame screen (ScoreTextLine).</summary>
    public struct ScoreLine { public string Name, Tip, Prefix, Unit; public int Value; public bool Fame; }

    /// <summary>The /char/fame reply (RequestCharacterFameTask, ScoringBox).</summary>
    public sealed class FameReply
    {
        public string Name = "", KilledBy = ""; public int Level, Type, Skin, Tex1, Tex2, Total; public DateTime Date;
        public readonly List<ScoreLine> Lines = new List<ScoreLine>();
        public string Title(string className) => $"{Name}, Level {Level} {className}";
        public string DeathLine => (KilledBy.Length > 0 ? $"killed on {DateText} by {KilledBy}" : "died " + DateText);
        private string DateText => Date.ToString("MMMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Null when the reply does not hold the character.</summary>
        public static FameReply Parse(XElement x, int charId)
        {
            var c = x?.Elements("Char").FirstOrDefault(e => X.Attr(e, "id") == charId); if (c == null) return null;
            var f = new FameReply
            {
                Name = X.Text(c.Element("Account"), "Name"), Level = X.Int(c, "Level"), Type = X.Int(c, "ObjectType"), Skin = X.Int(c, "Texture"), Tex1 = X.Int(c, "Tex1"), Tex2 = X.Int(c, "Tex2"),
                KilledBy = X.Text(x, "KilledBy"), Total = X.Int(x, "TotalFame"), Date = DateTimeOffset.FromUnixTimeSeconds(X.Int(x, "CreatedOn")).LocalDateTime,
            };
            int shots = X.Int(x, "Shots");
            f.Stat("Shots", shots);
            if (shots != 0) f.Lines.Add(new ScoreLine { Name = "Accuracy", Value = (int)(100.0 * X.Int(x, "ShotsThatDamage") / shots), Prefix = "", Unit = "%" });
            f.Stat("Tiles Seen", X.Int(x, "TilesUncovered"));
            f.Stat("Monster Kills", X.Int(x, "MonsterKills"));
            f.Stat("God Kills", X.Int(x, "GodKills"));
            f.Stat("Oryx Kills", X.Int(x, "OryxKills"));
            f.Stat("Quests Completed", X.Int(x, "QuestsCompleted"));
            f.Stat("Dungeons Completed", new[] { "PirateCaves", "UndeadLairs", "AbyssOfDemons", "SnakePits", "SpiderDens", "SpriteWorlds", "Tombs" }.Sum(d => X.Int(x, d + "Completed")));
            f.Stat("Party Member Level Ups", X.Int(x, "LevelUpAssists"));
            f.Lines.Add(new ScoreLine { Name = "Base Fame Earned", Value = X.Int(x, "BaseFame"), Prefix = "", Unit = "", Fame = true });
            foreach (var b in x.Elements("Bonus")) f.Lines.Add(new ScoreLine { Name = "Bonus: " + (string)b.Attribute("id"), Tip = (string)b.Attribute("desc"), Value = X.Int(b.Value), Prefix = "+", Unit = "", Fame = true });
            return f;
        }
        private void Stat(string name, int value) { if (value != 0) Lines.Add(new ScoreLine { Name = name, Value = value, Prefix = "", Unit = "" }); }

        /// <summary>How many lines show after so many ms: one more each second (ScoringBox.onEnterFrame).</summary>
        public int LinesAt(int ms) => Math.Min(Lines.Count, Math.Max(0, ms) / 1000 + 1);
        /// <summary>The scrollbar comes a second after the last line.</summary>
        public bool DoneAt(int ms) => ms > 1000 * (Lines.Count - 1) + 1000;
        /// <summary>A line counts up for half a second from when it appeared.</summary>
        public static int Counted(int value, int msShown) => (int)(value * Math.Min(1.0, Math.Max(0, msShown) / 500.0));
    }

    /// <summary>One row of /fame/list (LegendFactory).</summary>
    public sealed class Legend
    {
        public int Place, AccountId, CharId, Type, Skin, Tex1, Tex2, Fame; public string Name; public int[] Equipment; public string[] ItemData; public bool Own, Focus;

        public static List<Legend> ParseAll(XElement x, int ownAccount)
        {
            var all = new List<Legend>();
            foreach (string tag in new[] { "FameListElem", "MyFameListElem" })
                foreach (var e in x.Elements(tag))
                {
                    int account = X.Attr(e, "accountId"), character = X.Attr(e, "charId");
                    if (all.Any(l => l.AccountId == account && l.CharId == character)) continue;
                    all.Add(new Legend
                    {
                        Place = all.Count + 1, AccountId = account, CharId = character, Type = X.Int(e, "ObjectType"), Skin = X.Int(e, "Texture"), Tex1 = X.Int(e, "Tex1"), Tex2 = X.Int(e, "Tex2"), Fame = X.Int(e, "TotalFame"), Name = X.Text(e, "Name"),
                        Equipment = X.Ints(X.Text(e, "Equipment")), ItemData = X.Text(e, "ItemDatas").Split(';'), Own = account == ownAccount, Focus = tag == "MyFameListElem",
                    });
                }
            return all;
        }
    }
}
