using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RotfReborn.Protocol;
using RotfReborn.Social;

// The social part's logic, and every chat packet of the captures (argument: the folder that has _local; without it those are skipped).
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }
    static void Same(string name, object got, object want) => Check(name, Equals(got, want), Equals(got, want) ? "" : $"got '{got}', want '{want}'");

    static EmoteTable emotes;
    static string Show(ChatLine l) => string.Join("|", ChatFormat.Pieces(l, emotes.Has).Select(p => p.Kind == ChatPieceKind.Star ? "*" : (p.Kind == ChatPieceKind.Emote ? "E:" : "") + p.Text + "/" + p.Color.ToString("X6")));

    static int Main(string[] args)
    {
        string here = AppContext.BaseDirectory; while (!Directory.Exists(Path.Combine(here, "client", "Assets"))) here = Path.GetDirectoryName(here);
        emotes = new EmoteTable(XElement.Load(Path.Combine(here, "client", "Assets", "StreamingAssets", "Data", "EmotesXML.xml")));
        Format(); Wrapping(); Log(); Commands(); Emotes(); Trade(); Guild(); Nearby();
        string local = args.Length > 0 ? Path.Combine(args[0], "_local") : null;
        if (local != null && Directory.Exists(local)) foreach (string f in Directory.GetFiles(local, "*.frames")) Capture(f); else Console.WriteLine("SKIP  captures (no _local folder given)");
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    static void Format()
    {
        Same("server line", Show(new ChatLine { Text = "Welcome" }), "Welcome/FFFF00");
        Same("client line", Show(new ChatLine { Name = "*Client*", Text = "Connected!" }), "Connected!/0000FF");
        Same("help line", Show(new ChatLine { Name = "*Help*", Text = "x" }), "x/FF5B05");
        Same("error line", Show(new ChatLine { Name = "*Error*", Text = "x" }), "x/FF0000");
        Same("subtext line", Show(new ChatLine { Name = "&", Text = "x" }), "x/CCBB00");
        Same("player", Show(new ChatLine { Name = "Bob", Stars = 6, Text = "hi all" }), "*|<Bob>/00FF00| /363636|hi all/FFFFFF");
        Same("enemy", Show(new ChatLine { Name = "#Oryx", Text = "die" }), "<Oryx>/FFA800| /363636|die/FFFFFF");
        Same("admin", Show(new ChatLine { Name = "@Mod", Text = "hey" }), "<Mod>/FFFF00| /363636|hey/FFFF00");
        Same("coloured", Show(new ChatLine { Name = "Beholder", NameColor = 0xffff00, TextColor = 0xff8800, Text = "x" }), "<Beholder>/FFFF00| /363636|x/FF8800");
        Same("name colour 0x123456", Show(new ChatLine { Name = "A", NameColor = 0x123456, Text = "x" }), "<A>/00FE00| /363636|x/FFFFFF");
        Same("guild", Show(new ChatLine { Name = "Bob", Stars = 1, Recipient = "*Guild*", Text = "x" }), "*|<Bob>/A6FF5D| /363636|x/A6FF5D");
        Same("party", Show(new ChatLine { Name = "Bob", Stars = 1, Recipient = "*Party*", Text = "x" }), "*|<Bob>/D98EFF| /363636|x/D98EFF");
        Same("tell to me", Show(new ChatLine { Name = "Bob", Stars = 1, Recipient = "Me", ToMe = true, Text = "x" }), "*|<Bob>/00F0FF| /363636|x/00F0FF");
        Same("tell from me", Show(new ChatLine { Name = "Me", Stars = 1, Recipient = "Bob", Text = "x" }), "To: /00F0FF|<Bob>/00F0FF| /363636|x/00F0FF");
        Same("emote", Show(new ChatLine { Text = "ha :D yes" }), "ha /FFFFFF|E::D/FFFFFF|yes /FFFFFF");
    }

    // every letter 10 wide
    static float Measure(ChatPiece p) => p.Kind == ChatPieceKind.Text ? p.Text.Length * 10 : 18;
    static string Rows(string text, float width, bool star = false)
    {
        var into = new List<ChatPiece>(); int rows = ChatFormat.Wrap(ChatFormat.Pieces(new ChatLine { Text = text, Stars = star ? 1 : -1 }, emotes.Has), width, 20, Measure, into);
        return rows + ":" + string.Join("/", into.GroupBy(p => p.Row).Select(g => g.First().X + " " + string.Concat(g.Select(p => p.Text ?? "*"))));
    }
    static void Wrapping()
    {
        Same("one row", Rows("aaa bbb", 100), "1:0 aaa bbb");
        Same("breaks at a space, second row indented", Rows("aaa bbb ccc", 80), "2:0 aaa bbb /20 ccc");
        Same("three rows", Rows("aaaa bbbb cccc dddd", 70), "4:0 aaaa /20 bbbb /20 cccc /20 dddd");
        Same("line feed", Rows("join.\n  type", 400), "2:0 join./20   type");
        Same("a long word is cut, not lost", Rows("abcdefghijkl", 80), "2:0 abcdefgh/20 ijkl");
        Same("star first", Rows("aaa bbb", 100, true), "1:0 *aaa bbb");
        Same("star pushes the last word down", Rows("aaa bbb", 80, true), "2:0 *aaa /20 bbb");
        Same("empty", Rows("", 80).Substring(0, 1), "1");
    }

    static void Log()
    {
        var log = new ChatLog(); log.ResetTeller();
        Same("no tellers", log.TellPrefix(false), "/tell ");
        foreach (string who in new[] { "Ann", "Bob", "Bob", "Cid" }) log.Add(new ChatLine { Time = 0, Name = who, Recipient = "Me", Text = "x" }, "Me");
        log.Add(new ChatLine { Name = "Me", Recipient = "Dan", Text = "x" }, "Me");
        log.Add(new ChatLine { Name = "Zed", Recipient = "*Guild*", Text = "x" }, "Me");
        log.ResetTeller();
        Same("tab: newest", log.TellPrefix(false), "/tell Dan "); Same("tab: one back", log.TellPrefix(false), "/tell Cid ");
        Same("tab: Bob once", log.TellPrefix(false), "/tell Bob "); Same("tab: Ann", log.TellPrefix(false), "/tell Ann "); Same("tab: stays at the first", log.TellPrefix(false), "/tell Ann ");
        Same("shift tab: forward", log.TellPrefix(true), "/tell Bob ");
        log.NewWorld(); log.ResetTeller(); Same("new world forgets", log.TellPrefix(false), "/tell ");

        log = new ChatLog(); for (int i = 0; i < 30; i++) log.Add(new ChatLine { Time = i * 1000, Text = "l" + i }, "Me");
        log.Range(out int a, out int b); Same("shows 8 lines", a + "-" + b, "22-30");
        Check("fades after 20 s", log.Visible(log.Lines[22], 42000) && !log.Visible(log.Lines[22], 42001));
        log.ScrollUp(); log.Range(out a, out b); Same("page up shows old ones first", a + " " + log.ShowAll, "22 True"); Check("old lines stay", log.Visible(log.Lines[0], 999999));
        log.ScrollUp(); log.Range(out a, out b); Same("page up", a + "-" + b, "15-23");
        for (int i = 0; i < 9; i++) log.ScrollUp(); log.Range(out a, out b); Same("page up to the top", a + "-" + b, "0-8");
        for (int i = 0; i < 5; i++) log.ScrollDown(); Check("page down to the end ends it", !log.ShowAll);
    }

    static void Commands()
    {
        Check("only mscale is local", ChatCommands.IsLocal("/mscale 2") && !ChatCommands.IsLocal("/tell Bob hi") && !ChatCommands.IsLocal("hello"));
        Same("mscale alone", ChatCommands.Run("/MSCALE", "1.0", out var s), "Map Scale: 1.0 - Usage: /mscale <any decimal number from 0.5 to 5>."); Same("changes nothing", s, null);
        ChatCommands.Run("/mscale 1.5", "", out s); Same("mscale 1.5", s, 1.5f); ChatCommands.Run("/mscale 9", "", out s); Same("at most 5", s, 5f);
        ChatCommands.Run("/mscale .1", "", out s); Same("at least 0.5", s, 0.5f); Same("nonsense says nothing", ChatCommands.Run("/mscale x", "", out s), null);
    }

    static void Emotes()
    {
        Check("exact before any case", emotes.Find(":S").Frames[0] == 10 && emotes.Find(":s").Frames[0] == 27);
        Check("any case", emotes.Find(":KAPPA:").Frames[0] == 31 && emotes.Has(":d")); Check("unknown", !emotes.Has("hello") && !emotes.Has(""));
        var b = emotes.Find(":bocchi:"); Check("animated", b != null && b.Animated && b.Sheet == "animEmotes" && b.Scale == 0.5f, b?.Frames.Length + " frames");
    }

    static TradeItem Item(int type) => new TradeItem { Item = type, Tradeable = type != -1, ItemData = "" };
    static void Trade()
    {
        var full = Enumerable.Range(0, 12).Select(i => Item(100 + i)).ToArray(); full[0].Tradeable = false;
        var half = Enumerable.Range(0, 12).Select(i => Item(i < 11 ? 200 + i : -1)).ToArray();
        var t = new TradeState("Me", new TradeStart { MyItems = full, YourName = "Bob", YourItems = half }, 1000);
        Check("starts counting down", t.State == TradeState.Button.Countdown && !t.Accept());
        t.Tick(3998); Check("still waiting at 2998 ms", t.State == TradeState.Button.Countdown); t.Tick(3999); Check("ready at 2999 ms", t.State == TradeState.Button.Normal);
        Check("untradeable stays", !t.Toggle(0, 4000) && !t.Mine.Items[0].Included);
        Check("one item fits", t.Toggle(5, 4000) && t.Mine.Offer()[5] && t.State == TradeState.Button.Countdown && t.Theirs.Says == TradeSide.Message.Waiting);
        t.Toggle(6, 4100); Check("two do not fit their one free slot", t.Theirs.Says == TradeSide.Message.NotEnoughSpace && t.State == TradeState.Button.Disabled);
        t.Tick(99999); Check("stays disabled", t.State == TradeState.Button.Disabled);
        var offer = new bool[12]; offer[4] = true; t.TheirOffer(offer, 5000); Check("their item makes room", t.State == TradeState.Button.Countdown && t.Mine.Says == TradeSide.Message.ClickItems);
        t.TheyAccepted(new bool[12], offer); Check("their accept of an old offer is ignored", t.Theirs.Says == TradeSide.Message.Waiting);
        t.TheyAccepted(t.Mine.Offer(), offer); Check("their accept", t.Theirs.Says == TradeSide.Message.Accepted);
        t.Tick(9000); Check("our accept", t.Accept() && t.State == TradeState.Button.Waiting && t.Mine.Says == TradeSide.Message.Accepted && !t.Accept());
        t.TheirOffer(new bool[12], 9100); Check("a changed offer cancels both", t.State != TradeState.Button.Waiting && t.Theirs.Says != TradeSide.Message.Accepted && t.Mine.Says != TradeSide.Message.Accepted);
        var none = new TradeState("Me", new TradeStart { MyItems = full.Select(x => Item(x.Item)).ToArray(), YourName = "Bob", YourItems = full.Select(x => Item(x.Item)).ToArray() }, 0);
        offer = new bool[12]; offer[7] = true; none.TheirOffer(offer, 0); Check("no room for us", none.Mine.Says == TradeSide.Message.NotEnoughSpace && none.State == TradeState.Button.Disabled);
    }

    static void Guild()
    {
        Check("officer", GuildRules.CanPromote(20, 0) && !GuildRules.CanPromote(20, 10) && GuildRules.CanRemove(20, 10) && !GuildRules.CanRemove(20, 20));
        Check("leader", GuildRules.CanPromote(30, 20) && !GuildRules.CanPromote(30, 30) && !GuildRules.CanDemote(30, 30) && GuildRules.CanDemote(30, 20));
        Check("founder", GuildRules.CanDemote(40, 30) && !GuildRules.CanPromote(40, 30) && !GuildRules.CanDemote(40, 40) && !GuildRules.CanDemote(40, 0));
        Check("member", !GuildRules.CanPromote(10, 0) && !GuildRules.CanRemove(10, 0));
        Check("rank icons", GuildRules.RankIcon(0) == 20 && GuildRules.RankIcon(40) == 16 && GuildRules.RankIcon(5) == -1);
        Check("upgrades", GuildRules.UpgradeCost(3) == 20000 && GuildRules.CanUpgrade(5000, 0) && !GuildRules.CanUpgrade(4999, 0) && !GuildRules.CanUpgrade(9999999, 100));
        var now = new DateTime(2026, 6, 15, 12, 30, 0);
        Same("me", GuildRules.LastSeen(now.AddYears(-3), now, true), "Online"); Same("years", GuildRules.LastSeen(now.AddYears(-2), now, false), "last seen: 2 years ago");
        Same("one month has no number", GuildRules.LastSeen(now.AddMonths(-1), now, false), "last seen:  month ago"); Same("hour", GuildRules.LastSeen(now.AddHours(-1), now, false), "last seen: 1 hour ago");
        Same("minutes", GuildRules.LastSeen(now.AddMinutes(-9), now, false), "last seen: 9 minutes ago"); Same("now", GuildRules.LastSeen(now, now, false), "Online");
    }

    static void Nearby()
    {
        string Of(string name, string to, int id) => new ChatLine { Name = name, Recipient = to, ObjectId = id }.Channel ?? "always";
        Same("chat channels", string.Join(" ", Of("Dio", "*Guild*", 5), Of("Dio", "*Party*", 5), Of("Dio", "Cid", -1), Of("Dio", "", 5), Of("", "", -1), Of("*Error*", "", -1), Of("#Oryx", "", -1)), "showGuildChat showPartyChat showTellChat showGlobalChat always always always");
        var n = new NearbyPlayers(); n.SetList(0, new[] { "1", "425" }); n.SetList(1, new[] { "7" }); n.SetList(1, new[] { "8" });
        Check("locks add up, ignores are replaced", n.Locked.Count == 2 && n.Ignored.Count == 1 && n.Ignored.Contains(8));
        var list = new List<NearbyPlayers.Candidate>();
        for (int i = 0; i < 11; i++) list.Add(new NearbyPlayers.Candidate { ObjectId = 100 + i, AccountId = 50 + i, DistSq = 110 - i * 10 });
        list.Add(new NearbyPlayers.Candidate { ObjectId = 1, AccountId = 425, DistSq = 9000 }); list.Add(new NearbyPlayers.Candidate { ObjectId = 2, AccountId = 99, DistSq = 2501 });
        n.Pick(list); Same("locked first, then nearest, eight in all", string.Join(",", list.Select(p => p.ObjectId)), "1,110,109,108,107,106,105,104");
    }

    static void Capture(string file)
    {
        int lines = 0, stars = 0, lists = 0; bool ok = true; var n = new NearbyPlayers(); var into = new List<ChatPiece>();
        using var r = new BinaryReader(System.IO.File.OpenRead(file));
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            r.ReadInt32(); r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32()); if (dir != 'S') continue;
            var p = PacketFactory.Incoming(f[0]); if (!(p is Text) && !(p is AccountList)) continue;
            p.Read(new WireReader(f, 1, f.Length - 1));
            if (p is AccountList l) { n.SetList(l.ListId, l.AccountIds); lists++; continue; }
            var t = (Text)p; lines++; if (t.NumStars >= 0) stars++;
            var line = new ChatLine { Name = t.Name, ObjectId = t.ObjectId, Stars = t.NumStars, Recipient = t.Recipient, Text = t.Message, NameColor = t.NameColor, TextColor = t.TextColor };
            var pieces = ChatFormat.Pieces(line, emotes.Has); ChatFormat.Wrap(pieces, 596, 20, x => x.Kind == ChatPieceKind.Text ? x.Text.Length * 7 : 18, into);
            string all = string.Concat(into.Where(x => x.Kind == ChatPieceKind.Text).Select(x => x.Text));
            if (!all.Replace("\n", "").EndsWith(t.Message.Replace("\n", "")) && !emotes.Has(t.Message) || into.Any(x => x.X + x.Width > 596 + 7)) { ok = false; Console.WriteLine("      bad line, " + t.Message.Length + " letters"); }
        }
        Check(Path.GetFileName(file) + ": every chat line laid out", ok && lines > 0, $"{lines} lines, {stars} from players, {lists} account lists, {n.Locked.Count} locked");
    }
}
