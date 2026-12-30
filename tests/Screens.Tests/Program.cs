using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RotfReborn;
using RotfReborn.Screens;

// The menus' parsing and flow. Made-up replies cover every rule; the real ones in _local (this PC only) are read too, and only pass or fail is printed of them.
// usage: dotnet run --project tests/Screens.Tests [folder that has _local]
static class Program
{
    static int failed;
    static void Check(string name, bool ok) { if (!ok) failed++; Console.WriteLine((ok ? "PASS  " : "FAIL  ") + name); }
    static void Same<T>(string name, T got, T want) { bool ok = EqualityComparer<T>.Default.Equals(got, want); Check(ok ? name : $"{name}: {got} instead of {want}", ok); }

    static int Main(string[] args)
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        string local = Path.Combine(args.Length > 0 ? args[0] : root, "_local"), data = Path.Combine(root, "client", "Assets", "StreamingAssets", "Data");
        CharList(); Servers(); Classes(data); Fame(); Legends(); Bonuses(); Flow(); Input();
        if (Directory.Exists(Path.Combine(local, "http2"))) Real(local, data); else Console.WriteLine("SKIP  real replies: no " + local);
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    const string List = @"<Chars nextCharId='9' maxNumChars='3'>
      <Char id='4'><ObjectType>768</ObjectType><Level>5</Level><Exp>100</Exp><CurrentFame>12</CurrentFame><Favorite>0</Favorite><MaxHitPoints>720</MaxHitPoints><MaxMagicPoints>100</MaxMagicPoints><Attack>70</Attack><CoreRunesSlots>3,0,0,0</CoreRunesSlots></Char>
      <Char id='5'><ObjectType>782</ObjectType><Level>20</Level><Exp>900</Exp><CreationDate>May 1</CreationDate></Char>
      <Char id='6'><ObjectType>0x30e</ObjectType><Level>1</Level><Favorite>1</Favorite></Char>
      <Account><AccountId>7</AccountId><Name>Tester</Name><NameChosen/><Verified>true</Verified><Credits>40</Credits><Legion>16</Legion><NextCharSlotPrice>500</NextCharSlotPrice><NextCharSlotCurrency>1</NextCharSlotCurrency>
        <Stats><Fame>499</Fame><TotalFame>600</TotalFame><BestCharFame>450</BestCharFame><ClassStats objectType='768'><BestLevel>20</BestLevel><BestFame>450</BestFame></ClassStats><ClassStats objectType='782'><BestLevel>4</BestLevel><BestFame>19</BestFame></ClassStats></Stats>
        <Guild><Name>G</Name><Rank>10</Rank></Guild></Account>
      <ClassAvailabilityList><ClassAvailability id='Rogue'>unrestricted</ClassAvailability><ClassAvailability id='Ninja'>unavailable</ClassAvailability></ClassAvailabilityList>
      <News><Item><Icon>fame</Icon><Title>T</Title><TagLine>L</TagLine><Link>fame:3</Link><Date>1000</Date><CharId>3</CharId></Item><Item><Icon>forum</Icon></Item></News>
      <Servers><Server><Name>A</Name><DNS>1.2.3.4</DNS><Port>2050</Port><Lat>1</Lat><Long>1</Long><Usage>0.7</Usage></Server></Servers>
      <OwnedSkins>834</OwnedSkins><ItemCosts><ItemCost type='916'>77</ItemCost></ItemCosts></Chars>";

    static void CharList()
    {
        var m = AccountModel.Parse(XElement.Parse(List));
        Same("account id", m.AccountId, 7); Same("name", m.Name, "Tester"); Check("name chosen", m.NameChosen); Check("verified", m.Verified); Check("not admin", !m.Admin);
        Same("stars: 3 of 450 fame, none of 19", m.Stars, 3); Same("guild", m.GuildName + m.GuildRank, "G10"); Check("slot costs fame", m.SlotCostsFame); Same("slot funds", m.SlotFunds, 499);
        Same("free slots", m.FreeSlots, 0);
        Same("order: favourite, then experience", string.Join(",", m.Chars.Select(c => c.Id)), "6,5,4");
        m = AccountModel.Parse(XElement.Parse(List), new Dictionary<int, long> { [4] = 50 });
        Same("order: favourite, then last played", string.Join(",", m.Chars.Select(c => c.Id)), "6,4,5");
        Same("hex object type", m.Chars[0].Type, 782); Same("no creation date", m.Chars[1].CreationDate, "Unknown"); Same("runes", m.Chars[1].Runes[0], 3);
        Same("graveyard items", m.News.Count(n => n.IsDeath), 1);
        var item = m.News[0]; Same("age now", item.Age(1000), "now"); Same("age s", item.Age(1059), "59 seconds ago"); Same("age m", item.Age(1000 + 3599), "59 minutes ago"); Same("age h", item.Age(1000 + 7200), "2 hours ago"); Same("age d", item.Age(1000 + 86400 * 3), "3 days ago");
        var none = AccountModel.Parse(null); Same("no list", none.AccountId, -1); Same("no list, no characters", none.Chars.Count, 0);
        Same("star colours", string.Join(",", new[] { 0, 13, 14, 28, 42, 56, 70 }.Select(s => FameUtil.StarColor(s, 14).ToString("X6"))), "8A98DE,8A98DE,314DDB,C1272D,F7931E,FFFF00,FFFFFF");
        Same("next star", FameUtil.NextStar(19, 0), 20); Same("next star from this character", FameUtil.NextStar(0, 150), 400); Same("no next star", FameUtil.NextStar(2000, 0), -1);
    }

    static void Servers()
    {
        RotfReborn.Session.ServerInfo S(double usage, string text = "") => new RotfReborn.Session.ServerInfo { Usage = usage, UsageText = text };
        Same("server status", MenuRules.Status(S(1)).text + MenuRules.Status(S(.7)).text + MenuRules.Status(S(.1)).text, "FullCrowdedNormal"); Same("server status text", MenuRules.Status(S(.1, "3/500")), ("3/500", 0x00FF00u)); Same("full is red", MenuRules.Status(S(1)).color, 0xFF0000u);
    }

    static ClassesModel Load(string data) => new ClassesModel(XDocument.Load(Path.Combine(data, "PlayersCXML.xml")).Root.Elements("Object"), XDocument.Load(Path.Combine(data, "SkinsCXML.xml")).Root.Elements("Object"));

    static void Classes(string data)
    {
        var c = Load(data); var list = XElement.Parse(List); var m = AccountModel.Parse(list); c.ReadCharList(list);
        Same("classes", c.Classes.Count, 14); var rogue = c.Class(768); Same("rogue", rogue.Id, "Rogue"); Same("hp max", rogue.Max[0], 720); Same("weapon slot", rogue.SlotTypes[0], 2);
        Same("maxed stats", m.Chars.First(v => v.Id == 4).MaxedStats(rogue), 2);
        Check("unrestricted is unlocked", m.Unlocked(rogue)); Check("ninja is hidden", m.Unavailable(c.Classes.First(v => v.Id == "Ninja")));
        var locked = ClassInfo.Parse(XElement.Parse("<Object type='1' id='Z'><UnlockLevel level='20' type='768'>Rogue</UnlockLevel><UnlockLevel level='5' type='782'>Wizard</UnlockLevel></Object>"));
        Check("one level short stays locked", !m.Unlocked(locked)); m.Best[782] = (5, 0); Check("both levels unlock", m.Unlocked(locked));
        var skins = c.Skins(768); Same("own look first", skins[0].Name, "Classic"); Same("own look owned", skins[0].State, SkinState.Owned);
        Same("owned skin", c.SkinOf(768, 834).State, SkinState.Owned); Same("skin cost", c.SkinOf(768, 916).Cost, 77); Same("skin for sale", c.SkinOf(768, 916).State, SkinState.Purchasable); Same("unknown skin gives the own look", c.SkinOf(768, 99999).Id, 0);
        c.ReadCharList(XElement.Parse("<Chars/>")); Same("another account does not keep the skin", c.SkinOf(768, 834).State, SkinState.Purchasable); Same("wizard is chosen first", c.SelectedClass, 782);
    }

    static void Fame()
    {
        const string xml = @"<Fame><Char id='1'/><Char id='2'><ObjectType>768</ObjectType><Level>1</Level><Texture>834</Texture><Account><Name>Tester</Name></Account></Char><BaseFame>0</BaseFame><TotalFame>20</TotalFame><Shots>75</Shots><ShotsThatDamage>29</ShotsThatDamage>
          <TilesUncovered>11392</TilesUncovered><MonsterKills>3</MonsterKills><GodKills>0</GodKills><SnakePitsCompleted>1</SnakePitsCompleted><TombsCompleted>2</TombsCompleted><CreatedOn>1700000000</CreatedOn><KilledBy>Djinn</KilledBy><Bonus id='Ancestor' desc='first'>20</Bonus></Fame>";
        var f = FameReply.Parse(XElement.Parse(xml), 2);
        Same("title", f.Title("Rogue"), "Tester, Level 1 Rogue"); Check("killed by", f.DeathLine.StartsWith("killed on November 1") && f.DeathLine.EndsWith(", 2023 by Djinn"));
        Same("lines", string.Join("|", f.Lines.Select(l => $"{l.Name}={l.Prefix}{l.Value}{l.Unit}")), "Shots=75|Accuracy=38%|Tiles Seen=11392|Monster Kills=3|Dungeons Completed=3|Base Fame Earned=0|Bonus: Ancestor=+20"); Same("bonus tip", f.Lines[6].Tip, "first");
        Same("lines come one a second", f.LinesAt(0) + "," + f.LinesAt(999) + "," + f.LinesAt(1000) + "," + f.LinesAt(99000), "1,1,2,7"); Check("done", !f.DoneAt(7000) && f.DoneAt(7001));
        Same("counting", FameReply.Counted(75, 250), 37); Same("counted", FameReply.Counted(75, 900), 75);
        Check("no such character", FameReply.Parse(XElement.Parse(xml), 3) == null); f.KilledBy = ""; Check("died", f.DeathLine.StartsWith("died November"));
    }

    static void Legends()
    {
        var l = Legend.ParseAll(XElement.Parse(@"<FameList><FameListElem accountId='1' charId='2'><Name>A</Name><ObjectType>768</ObjectType><TotalFame>9</TotalFame><Equipment>1,2,-1,3</Equipment><ItemDatas>{};{}</ItemDatas></FameListElem>
          <FameListElem accountId='7' charId='3'><Name>Me</Name></FameListElem><MyFameListElem accountId='7' charId='3'/><MyFameListElem accountId='7' charId='4'><Name>Me</Name></MyFameListElem></FameList>"), 7);
        Same("rows, each character once", string.Join("|", l.Select(e => $"{e.Place}{e.Name}{(e.Own ? "*" : "")}{(e.Focus ? "!" : "")}")), "1A|2Me*|3Me*!"); Same("worn", l[0].Equipment[2], -1);
    }

    static void Bonuses()
    {
        var m = new Metrics { [Metrics.Shots] = 100, [Metrics.Hits] = 60, [Metrics.Potions] = 1, [Metrics.Abilities] = 1, [Metrics.Teleports] = 1, [Metrics.Kills] = 1, [Metrics.GodKills] = 1, [Metrics.CubeKills] = 1 };
        // 1000: god enemy 100, then accurate 110, sharpshooter 121, well equipped 5% of 1331 = 66, first born 139
        var f = new TotalFame(1000, 20, m, 5, 1, 0, 0); Same("bonuses stack in order", f.OnDeath, 1000 + 100 + 110 + 121 + 66 + 139);
        f = new TotalFame(1000, 19, m, 0, 1, 5000, 10); Same("below level 20 only the guild adds", f.OnDeath, 1100);
        f = new TotalFame(0, 1, new Metrics(), 0, 0, 100, 0); Same("ancestor", f.OnDeath, 20);
        var list = f.List(); Same("all bonuses shown", list.Count, 20); Same("best first", list[0].bonus.Name, "Ancestor"); Check("locked ones last", list.SkipWhile(b => !b.locked).All(b => b.locked) && list.Last().locked);
        Same("metrics", Metrics.Parse("AAAAASwBAAAABw")[1], 7); Same("metrics, first", Metrics.Parse("AAAAASwBAAAABw")[0], 300); Same("bad metrics", Metrics.Parse("*").Dungeons, 0);
        var d = new Metrics { [13] = 2, [19] = 5, [20] = 5, [72] = 1 }; Same("dungeons leave out the two that are none", d.Dungeons, 3);
    }

    /// <summary>Stands in for the session part: a stale list goes through Loading.</summary>
    sealed class Nav : INavigator
    {
        public Screen Current { get; set; } = Screen.Title; public bool Stale; public Screen After; public int Loads;
        public void Show(Screen s) => Current = s;
        public void ShowWithList(Screen s) { if (Stale) { After = s; Current = Screen.Loading; } else Current = s; }
        public void Invalidate() => Stale = true;
        public Screen Load() { if (Current == Screen.Loading) { Stale = false; Loads++; Current = After; } return Current; }
    }

    static void Flow()
    {
        var n = new Nav(); var f = new ScreenFlow(n);
        Same("no servers", f.Play(0, true), ScreenFlow.PlayResult.NoServers); Same("stays", n.Current, Screen.Title); Same("guest", f.Play(1, false), ScreenFlow.PlayResult.NewGuest); Same("the caller makes the guest's character", n.Current, Screen.Title);
        f.Play(1, true); Same("play opens the characters", n.Current, Screen.Characters);
        f.Classes(); f.ClassChosen(); Check("skins", n.Current == Screen.NewCharacter && f.ChoosingSkin); f.BackFromClasses(); Check("back to classes", n.Current == Screen.NewCharacter && !f.ChoosingSkin); f.BackFromClasses(); Same("back to characters", n.Current, Screen.Characters);
        n.Current = Screen.Game; f.Died(7, 5, false); Check("death", n.Current == Screen.Death && f.FreshDeath && f.FameChar == 5); f.Died(7, 6, true); Check("a second death shows the first", f.FameChar == 5 && !f.FakeDeath);
        f.FameClosed(); Same("then the legends", n.Current, Screen.Legends); f.LegendsClosed(); Check("then the characters", n.Current == Screen.Loading && !f.DeathPending); Same("loaded again", n.Load(), Screen.Characters);
        f.ShowFame(7, 3); Check("graveyard", n.Current == Screen.Death && !f.FreshDeath); f.FameClosed(); Same("back to it", n.Current, Screen.Characters);
        f.Title(); f.Legends(); f.ShowFame(1, 2); f.FameClosed(); Same("back to the legends", n.Current, Screen.Legends); f.LegendsClosed(); Same("legends close to the title", n.Current, Screen.Title);
        n.Current = Screen.Game; f.Died(7, 5, true); Check("fake death", f.FakeDeath); f.FameClosed(); f.ShowFame(1, 2); f.FameClosed(); n.Load(); f.LegendsClosed(); Same("looking at a legend ends the death", n.Current, Screen.Title);
    }

    static void Input()
    {
        Check("email", AccountRules.IsEmail("a.b@c-d.co") && !AccountRules.IsEmail("a@b") && !AccountRules.IsEmail("a b@c.de"));
        Same("register, all wrong", string.Join("|", AccountRules.Register("", "x", "1", "2")), "Not a valid email address|The password is too short|The password did not match|Invalid Player Name"); Same("register, fine", AccountRules.Register("Name", "a@b.cd", "12345", "12345").Count, 0);
        Check("discord id", AccountRules.DiscordId("12345678901234567") == null && AccountRules.DiscordId("") == "Please enter your Discord ID" && AccountRules.DiscordId("123") == "Discord ID must be 17 to 19 digits");
        Check("discord code", AccountRules.DiscordCode("abcDEF1234") == null && AccountRules.DiscordCode("abc") != null);
        Same("error text", AccountRules.ErrorText("<Error>Bad thing</Error>"), "Bad thing"); Same("plain error", AccountRules.ErrorText("Bad thing"), "Bad thing");
    }

    // Only results are printed: the files hold a test account's data.
    static void Real(string local, string data)
    {
        XElement Xml(string f) => XElement.Parse(File.ReadAllText(Path.Combine(local, f)));
        var c = Load(data);
        foreach (string f in new[] { "http/char_list.txt", "http/char_list_2.txt", "http2/list(1)", "http2/list(15)" })
        {
            var x = Xml(f); var m = AccountModel.Parse(x); c.ReadCharList(x); int chars = x.Elements("Char").Count();
            Check("real " + f, m.Chars.Count == chars && m.Best.Count == 14 && m.MaxChars > 0 && m.Chars.All(v => c.Class(v.Type) != null && c.SkinOf(v.Type, v.Skin) != null && v.Level > 0));
        }
        var fame = Xml("http2/fame(1)"); var r = FameReply.Parse(fame, (int)fame.Element("Char").Attribute("id")); Check("real fame", r != null && r.Total == 20 && r.Lines[0].Value == 75 && r.Lines[1].Value == 38 && r.Lines.Count == 5 + fame.Elements("Bonus").Count());
        foreach (string f in new[] { "http2/list(9)", "http2/list(11)", "http2/list(13)" }) { var l = Legend.ParseAll(Xml(f), -1); Check("real legends " + f, l.Count > 10 && l.All(e => e.Name != "" && e.Fame > 0 && c.Class(e.Type) != null && e.Equipment.Length >= 4) && l.Zip(l.Skip(1), (a, b) => a.Fame >= b.Fame).All(v => v)); }
        Same("real error", AccountRules.ErrorText(File.ReadAllText(Path.Combine(local, "http2/list(3)"))) != null, true);
    }
}
