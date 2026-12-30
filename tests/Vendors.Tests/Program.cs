using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using RotfReborn;
using RotfReborn.Protocol;
using RotfReborn.Vendors;

// Market, rune, skill tree, skin and shop rules, checked against the AIR client's data, the captured session and what its video shows.
// Argument: the project root with _local (from a worktree: C:\temp\rotf-reborn-port).
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }
    static string data, repo;

    static int Main(string[] args)
    {
        repo = Up("client"); data = Path.Combine(repo, "client", "Assets", "StreamingAssets", "Data"); string root = args.Length > 0 ? args[0] : Up("_local");
        var objects = Objects(); Console.WriteLine(objects.Count + " objects");
        Market(objects, root); Runes(root); Tree(); Skins(objects, root); Shops(objects, root);
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    static void Market(List<ObjectDef> objects, string root)
    {
        var items = MarketRules.Items(objects); var byType = items.GroupBy(i => i.Type).ToDictionary(g => g.Key, g => g.First());
        // The first six rows of the list in the video, second 76.
        string[] video = { "Orb of Sweet Demise", "HoneyScepter", "Legacy Etherite Dagger", "Legacy Mantle of Skuld", "Legacy Ghastly Drape", "Legacy Spectral Ring of Horrors", "Legacy Sentient Staff", "Legacy Robe of Twilight",
            "Legacy Ancient Spell: Pierce", "Legacy Forgotten Ring", "Skull-splitter Sword", "Sadamune", "Kusanagi", "Ritual Robe", "Marble Seal", "Staff of Unholy Sacrifice", "Sourcestone", "TricksterST0", "TricksterST1", "TricksterST2",
            "Bow of the Void", "Armor of Nil", "Skull of Corrupted Souls", "Omnipotence Ring" };
        var all = MarketRules.Search(items, "");
        Check("item list in the order of the video", all.Take(video.Length).Select(t => byType[t].Id).SequenceEqual(video), all.Count + " items");
        Check("search is by id, any case", MarketRules.Search(items, "SADAMUNE").Select(t => byType[t].Id).SequenceEqual(new[] { "Sadamune" }));
        Check("health and magic potions are banned", MarketRules.IsBanned(2594, byType[2594].Xml) && MarketRules.IsBanned(2595, byType[2595].Xml));
        Check("soulbound is banned", items.Where(i => i.Xml.Element("Soulbound") != null).All(i => MarketRules.IsBanned(i.Type, i.Xml)));
        XElement Item(string inner) => XElement.Parse("<Object id=\"x\"><Class>Equipment</Class>" + inner + "</Object>");
        Check("weapons sell from tier 8, abilities from 4, armour from 9", MarketRules.IsBanned(1, Item("<SlotType>1</SlotType><Tier>7</Tier>")) && !MarketRules.IsBanned(1, Item("<SlotType>1</SlotType><Tier>8</Tier>"))
            && MarketRules.IsBanned(1, Item("<SlotType>4</SlotType><Tier>3</Tier>")) && !MarketRules.IsBanned(1, Item("<SlotType>4</SlotType><Tier>4</Tier>")) && MarketRules.IsBanned(1, Item("<SlotType>6</SlotType><Tier>8</Tier>")) && !MarketRules.IsBanned(1, Item("<SlotType>6</SlotType><Tier>9</Tier>")));
        Check("rarity", MarketRules.Rarity(Item("<ItemGlow>6</ItemGlow>")) == "Primal" && MarketRules.Rarity(Item("<HighUT/>")) == "Heroic" && MarketRules.Rarity(Item("<Rarity>Galactic</Rarity>")) == "Galactic" && MarketRules.Rarity(Item("")) == "None");
        var o = new MarketOffer { StartTime = 1000, TimeLeft = 3600 * 47 };
        Check("time left", MarketRules.TimeText(MarketRules.HoursLeft(o, 1000e3)) == "47h" && MarketRules.TimeText(48.01) == "+48h" && MarketRules.TimeText(0.5) == "1h" && MarketRules.HoursLeft(o, 1e12) == 0);

        var sent = new List<OutPacket>(); var said = new List<string>(); var m = new MarketModel(sent.Add, (t, x) => said.Add(t + ": " + x)); int answers = 0, asked = 0;
        foreach (var f in Frames(root).Where(f => f.conn == 58717))
        {
            var id = (PacketId)f.data[0];
            if (!f.server && (id == PacketId.MarketSearch || id == PacketId.MarketMyOffers))
            {
                if (asked == 0) m.OpenBuy(); else if (asked == 1) m.Search(306); else if (asked == 2) m.OpenSell(); else m.AskMyOffers(); // what the user did in the video
                Check("captured " + id, Bytes(sent[^1]).SequenceEqual(f.data)); asked++;
            }
            if (!f.server) continue;
            var p = PacketFactory.Incoming(f.data[0]); if (!(p is MarketSearchResult || p is MarketMyOffersResult)) continue;
            p.Read(new WireReader(f.data, 1, f.data.Length - 1)); answers++;
            if (p is MarketMyOffersResult mine) { m.On(mine); continue; }
            m.On((MarketSearchResult)p, 0);
            if (answers == 1) Check("40 offers, cheapest first", m.CountText == "40 Auction(s)" && m.Results.Count == 40 && m.Results.Zip(m.Results.Skip(1), (a, b) => a.Price <= b.Price).All(x => x));
            else Check("one ring for 25 fame, 47 h left as in the video", m.CountText == "1 Auction(s)" && m.Results.Count == 1 && m.Results[0].Price == 25 && m.Results[0].TimeLeft == 172800 && !m.CanBuy(m.Results[0]));
        }
        Check("all market packets of the session seen", asked == 4 && answers == 4);

        sent.Clear(); said.Clear();
        m.On(new MarketSearchResult { Results = new[] { new MarketOffer { Id = 1, Price = 50 }, new MarketOffer { Id = 2, Price = 10 }, new MarketOffer { Id = 3, Price = 90 } }, Description = "" }, 60); m.ShownFame = 60;
        m.Buy(m.Results[2]); Check("too dear: nothing is sent", sent.Count == 0);
        m.Buy(m.Results[0]); Check("buy", Bytes(sent[0]).SequenceEqual(new byte[] { 78, 0, 0, 0, 2 }));
        m.On(new MarketBuyResult { Code = -1, OfferId = 2, Description = "Bought" }); Check("bought: offer gone, fame and count down", m.Results.Count == 2 && m.ShownFame == 50 && m.CountText == "2 Auction(s)" && said[^1] == "Success: Bought");
        m.On(new MarketBuyResult { Code = 2, Description = "Gone" }); Check("buy error", m.Results.Count == 2 && said[^1] == "Error: Gone");
        m.OpenSell(); Check("price is checked first", !m.CanPlace("", out _) && said[^1] == "Error: Invalid price."); Check("then the items", !m.CanPlace("5", out _) && said[^1] == "Error: You must select at least 1 item.");
        m.Toggle(13); m.Toggle(4); m.Toggle(5); m.Toggle(5); Check("ready to place", m.CanPlace("300", out int price) && price == 300);
        m.Place(price); Check("add packet: slots, price, fame, 48 h", Bytes(sent[^1]).SequenceEqual(new byte[] { 80, 2, 4, 13, 0, 0, 1, 44, 0, 0, 0, 1, 0, 0, 0, 48 }));
        m.On(new MarketAddResult { Code = -1, Description = "Added" }); Check("added: slots empty, offers asked again", m.Sold.SetEquals(new[] { 4, 13 }) && m.Picked.Count == 0 && sent[^1] is MarketMyOffers);
        m.Remove(new MarketOffer { Id = 258 }); Check("remove", Bytes(sent[^1]).SequenceEqual(new byte[] { 82, 0, 0, 1, 2 }));
    }

    static void Runes(string root)
    {
        var frame = Frames(root).First(f => !f.server && f.data[0] == (byte)PacketId.SaveSelectedRunes).data;
        var m = new RuneModel("0,0,0,0", "0,0,0,0,0,0,0,0"); m.SetUnlocked(System.IO.File.ReadAllText(Path.Combine(root, "_local", "http2", "grabRunes(1)")));
        Check("only minis 1-3 unlocked, as in the video", m.Choices.Count == 26 && m.Choices.Where(c => c.Unlocked).Select(c => c.Item).SequenceEqual(new[] { 20760, 20761, 20762 }));
        RuneModel.Choice Mini(int id) => m.Choices.First(c => !c.Core && c.Id == id); RuneModel.Choice Core(int id) => m.Choices.First(c => c.Core && c.Id == id);
        m.ClickSlot(false, 4); Check("fitting runes light up", Mini(2).Highlighted && !Mini(4).Highlighted && Core(1).Dark); m.ClickRune(Mini(2)); m.ClickSlot(false, 5); m.ClickRune(Mini(3)); m.ClickSlot(false, 7); m.ClickRune(Mini(1));
        Check("captured SaveSelectedRunes, byte for byte", Bytes(m.Packet()).SequenceEqual(frame), string.Join(",", m.Mini));
        m.ClickSlot(false, 0); m.ClickRune(Mini(2)); Check("a rune moves, it is never in two slots", m.Mini.SequenceEqual(new[] { 2, 0, 0, 0, 0, 3, 0, 1 }));
        m.ClickSlot(true, 0); Check("a locked rune is not placed", !m.ClickRune(Core(1)) && m.Core.All(c => c == 0));
        foreach (var c in m.Choices) c.Unlocked = true;
        m.ClickSlot(true, 0); m.ClickRune(Core(1)); m.ClickSlot(true, 1); m.ClickRune(Core(18)); Check("red and green slots", m.Core.SequenceEqual(new[] { 1, 18, 0, 0 }));
        m.ClickSlot(true, 2); m.ClickRune(Core(8)); Check("a wrong colour lands in the yellow slot, as in the AIR client", m.Core.SequenceEqual(new[] { 1, 18, 0, 8 }));
        m.ClickSlot(true, 3); Check("a filled slot empties", m.Core[3] == 0 && m.Selected == -1);
        Check("items and colours", RuneRules.CoreItem(18) == 20759 && RuneRules.MiniItem(8) == 20767 && RuneRules.CoreItem(0) == 1 && RuneRules.CoreOrder.Take(6).All(i => RuneRules.CoreColor(i) == RuneColor.Red) && RuneRules.Parse("", 4).Length == 4);
    }

    static void Tree()
    {
        var nodes = SkillNode.Parse(System.IO.File.ReadAllText(Path.Combine(data, "SkillTreeNodes.xml")));
        Check("195 nodes, 8 main", nodes.Count == 195 && nodes.Count(n => n.IsMain) == 8);
        bool maxed = false; int points = 3; var m = new SkillTreeModel(nodes) { Maxed = () => maxed, Points = () => points };
        m.Load("0"); int main = nodes.FindIndex(n => n.Id == 17), right = main + 1, far = main + 5;
        Check("nothing to take before the player is maxed", Enumerable.Range(0, 195).All(i => m.State(i) == SkillTreeModel.Hidden) && m.Click(main) == "error" && m.Export() == null);
        maxed = true; Check("first a main node", m.State(main) == SkillTreeModel.Free && m.State(right) == SkillTreeModel.Hidden); m.Click(main);
        Check("then its neighbours", m.Main == 17 && m.State(right) == SkillTreeModel.Free && m.State(main + SkillTreeModel.Columns) == SkillTreeModel.Free && m.State(far) == SkillTreeModel.Hidden && m.Click(far) == "error");
        Check("a second main node is not offered", m.State(nodes.FindIndex(n => n.Id == 23)) == SkillTreeModel.Hidden);
        m.Click(right); m.Click(main + SkillTreeModel.Columns); m.Click(main - 1); Check("points run out", m.Header == "3/3" && m.Click(main - 2) == "error");
        var p = Bytes(m.Packet()); Check("save packet: main, count, ids", p.Length == 1 + 4 * 5 && p[4] == 17 && p[8] == 3);
        byte[] file = m.Export(); var other = new SkillTreeModel(nodes) { Maxed = () => true, Points = () => points }; other.Load("0");
        Check("export and import", file.Length == 16 && other.Import(file) && other.Selected.OrderBy(i => i).SequenceEqual(m.Selected.OrderBy(i => i)) && other.Main == 17);
        points = 2; other.Load("0"); Check("import needs the points", !other.Import(file)); points = 9;
        var w = new WireWriter(); w.I32(17); w.I32(nodes[far].Id); Check("import needs one piece", !other.Import(w.ToArray()));
        m.Load("17,18"); Check("overview", m.Overview() == "Attack: +1\nAttack: -9%\nHealth: +18%\nMana: +18%\nRate of Fire: +4%\n", m.Overview().Replace("\n", "|"));
        Check("tooltip", nodes[main].TipText == "+18% HP\n+18% MP\n-9% ATK\n+4% Fire Rate\n" && nodes[0].TipText == "3 WIS" && nodes[main].Icon == 16 && nodes[0].Icon == 7);
    }

    static void Skins(List<ObjectDef> objects, string root)
    {
        var chars = XElement.Parse(System.IO.File.ReadAllText(Path.Combine(root, "_local", "http2", "list(15)")));
        var skins = SkinRules.For(0x0300, objects, chars);
        string[] video = { "Classic", "Bandit", "Brigand", "Eligible Bachelor", "Platinum Rogue", "Slime Rogue" };
        Check("rogue skins in the order of the video", skins.Take(6).Select(s => s.Name).SequenceEqual(video), string.Join(", ", skins.Take(8).Select(s => s.Name + " " + s.State)));
        var frame = Frames(root).First(f => !f.server && f.data[0] == (byte)PacketId.Reskin).data; int id = frame[1] << 24 | frame[2] << 16 | frame[3] << 8 | frame[4];
        Check("the skin chosen in the capture is one of them", skins.Any(s => s.Id == id && s.State == SkinState.Owned), skins.FirstOrDefault(s => s.Id == id)?.Name);
        Check("captured Reskin", Bytes(new Reskin { SkinId = id }).SequenceEqual(frame));
        Check("no pets owned", SkinRules.Pets(t => objects.FirstOrDefault(d => d.Type == t), chars).Count == 0);
    }

    static void Shops(List<ObjectDef> objects, string root)
    {
        Entity E(string cls, params (byte, int)[] stats) { var e = new Entity { Def = objects.First(d => d.Class == cls) }; foreach (var (t, v) in stats) e.Set(new StatValue { Type = t, Int = v }); return e; }
        var stand = E("Merchant", (StatType.MerchandiseType, 100), (StatType.MerchandisePrice, 51), (StatType.MerchandiseCurrency, 1), (StatType.MerchandiseRankReq, 3));
        Check("stand", ShopRules.Price(stand, 60) == 51 && ShopRules.Currency(stand) == ShopRules.Fame && ShopRules.Merchandise(stand) == 100);
        Check("stars", ShopRules.Blocked(stand, E("Player", (StatType.NumStars, 2))) == ShopRules.Block.Stars && ShopRules.Blocked(stand, E("Player", (StatType.NumStars, 3))) == ShopRules.Block.None);
        var guild = E("GuildMerchant"); Check("guild stand", ShopRules.Price(guild, 0) == 10000 && ShopRules.Currency(guild) == ShopRules.GuildFame && ShopRules.Blocked(guild, E("Player", (StatType.GuildRank, 20))) == ShopRules.Block.GuildRank && ShopRules.Blocked(guild, E("Player", (StatType.GuildRank, 30))) == ShopRules.Block.None);
        Check("vault chest by rank", ShopRules.VaultPrice(0, 500) == 500 && ShopRules.VaultPrice(20, 500) == 125 && ShopRules.VaultPrice(60, 500) == 0);
        Check("balloons", ShopRules.Messages(int.MaxValue, 1, 10).SequenceEqual(new[] { 1, 3, 4 }) && ShopRules.Messages(5, 3, 0).SequenceEqual(new[] { 2 }) && ShopRules.Messages(-1, -1, 0).Count == 0 && ShopRules.Balloon(2, 1, 0, 0).text == "Going in 1 min!");
        var byType = objects.GroupBy(d => d.Type).ToDictionary(g => g.Key, g => g.Last()); var stands = new List<Entity>();
        foreach (var f in Frames(root).Where(f => f.server && f.conn == 58717 && f.data[0] == (byte)PacketId.Update))
        {
            var u = new Update(); u.Read(new WireReader(f.data, 1, f.data.Length - 1));
            foreach (var n in u.NewObjects) if (byType.TryGetValue(n.ObjectType, out var d) && d.Class == "Merchant") { var e = new Entity { Def = d }; foreach (var v in n.Status.Stats) e.Set(v); stands.Add(e); }
        }
        Check("the captured market's stands all sell a known item for a price", stands.Count > 0 && stands.All(e => byType.ContainsKey(ShopRules.Merchandise(e)) && ShopRules.Price(e, 0) > 0 && ShopRules.CurrencyName(ShopRules.Currency(e)) != ""),
            stands.Count + " stands, " + string.Join(", ", stands.GroupBy(e => string.Join("+", ShopRules.Messages(e.Int(StatType.MerchandiseMinsLeft, -1), e.Int(StatType.MerchandiseCount, -1), e.Int(StatType.MerchandiseDiscount)))).Select(g => g.Count() + " say [" + g.Key + "]")));
        var sent = new List<OutPacket>(); var m = new ShopModel(sent.Add);
        foreach (var f in Frames(root, "capture").Where(f => f.data[0] == (byte)PacketId.Buy || f.data[0] == (byte)PacketId.BuyResult))
        {
            if (!f.server) { int id = new WireReader(f.data, 1, 4).I32(); m.Buy(id); m.Buy(id); Check("captured Buy, once", sent.Count == 1 && Bytes(sent[0]).SequenceEqual(f.data) && m.Waiting); continue; }
            var r = new BuyResult(); r.Read(new WireReader(f.data, 1, f.data.Length - 1)); Check("captured BuyResult opens the dialog", m.Answer(r, out _) && !m.Waiting, r.Message);
        }
        Check("other results are chat lines", !m.Answer(new BuyResult { Result = 0 }, out string a) && a == "" && !m.Answer(new BuyResult { Result = 3 }, out string b) && b == "*Error*");
        Check("fuel must be more than the cost", !StarforceRules.CanFly(0, 500) && StarforceRules.CanFly(0, 501) && StarforceRules.Packet(2).Text == "/starforce 2");
    }

    static byte[] Bytes(OutPacket p) { var w = new WireWriter(); w.U8((byte)p.Id); p.Write(w); return w.ToArray(); }

    static IEnumerable<(int conn, bool server, byte[] data)> Frames(string root, string name = "videocapture")
    {
        using var r = new BinaryReader(System.IO.File.OpenRead(Path.Combine(root, "_local", name + ".frames")));
        while (r.BaseStream.Position < r.BaseStream.Length) { int c = r.ReadInt32(); r.ReadDouble(); bool s = (char)r.ReadByte() == 'S'; yield return (c, s, r.ReadBytes(r.ReadInt32())); }
    }

    /// <summary>The object files in the AIR client's load order (EmbeddedData.objectFiles).</summary>
    static List<ObjectDef> Objects()
    {
        string src = System.IO.File.ReadAllText(Directory.GetFiles(Path.Combine(repo, "docs", "air"), "EmbeddedData.txt", SearchOption.AllDirectories)[0]);
        var list = new List<ObjectDef>();
        foreach (Match m in Regex.Matches(Regex.Match(src, @"\n      objectFiles = \[(.*)\]").Groups[1].Value, @"new (\w+)\("))
        {
            string n = m.Groups[1].Value; if (n.StartsWith("custom")) n = "C" + n.Substring(1);
            foreach (var x in XElement.Load(Path.Combine(data, n + ".xml")).Elements("Object")) list.Add(new ObjectDef { Type = As3.Attr(x, "type"), Id = As3.Id(x), Class = x.Element("Class")?.Value, DisplayId = x.Element("DisplayId")?.Value, Xml = x });
        }
        return list;
    }

    static string Up(string folder) { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !Directory.Exists(Path.Combine(d.FullName, folder))) d = d.Parent; return d?.FullName ?? throw new Exception("No folder " + folder + "; pass the root"); }
}
