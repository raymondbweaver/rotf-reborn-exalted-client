using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using RotfReborn;
using RotfReborn.Protocol;
using RotfReborn.Session;

// The session part's plain logic, and both captures through the entity code. Pass the main checkout's folder (it holds _local) from a worktree.
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }

    static int Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : FindRoot(), local = Path.Combine(root, "_local");
        Randomness(); Entities(); MoveRules(); Servers(local); Web(); Login(); Switches(local);
        foreach (string frames in Directory.GetFiles(local, "*.frames")) { Console.WriteLine(Path.GetFileName(frames)); Replay(frames); }
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    static void Randomness()
    {
        var r = new GameRandom(1); for (int i = 0; i < 10000; i++) r.NextInt();
        Check("random is the minimal standard generator", r.Seed == 1043618065, r.Seed.ToString());
        r = new GameRandom(77); uint before = r.Seed;
        Check("certain answers draw nothing", !r.RollChance(0) && r.RollChance(100) && r.NextIntRange(5, 5) == 5 && r.Seed == before);
        r.RollAlways(0); Check("evasion always draws", r.Seed != before);
        r = new GameRandom(uint.MaxValue); Check("ranges hold", Enumerable.Range(0, 10000).All(_ => { uint v = r.NextIntRange(40, 60); return v >= 40 && v < 60; }));
    }

    // ---- entities ----

    static readonly ObjectDef Player = new ObjectDef { Type = 1, IsPlayer = true }, Thing = new ObjectDef { Type = 2 };
    static StatValue S(byte t, int v) => new StatValue { Type = t, Int = v };
    static NewObject N(int id, int type, float x, float y, params StatValue[] s) => new NewObject { ObjectType = type, Status = St(id, x, y, s) };
    static ObjectStatus St(int id, float x, float y, params StatValue[] s) => new ObjectStatus { ObjectId = id, Pos = new WorldPos(x, y), Stats = s };
    static Update U(NewObject[] add, params int[] drop) => new Update { Tiles = new GroundTile[0], NewObjects = add, Drops = drop };
    static NewTick T(int id, params ObjectStatus[] s) => new NewTick { TickId = id, TickTime = 200, Statuses = s };
    static World Map(int size = 10) => new World(new MapInfo { Width = size, Height = size, Name = "t" });

    sealed class FakeMovement : IMovement
    {
        public int Ticks, Gotos, LastSeen = -99;
        public int Analog => 17; public int CameraByte => 0; public int MouseXByte => 0; public int MouseYByte => 0; public IReadOnlyList<MoveRecord> Records => null; public int LastClearTime => -1;
        public void ClearRecords(int time) { } public void OnMove(int time) { }
        public void OnTickPos(Entity e, float x, float y, int tickTime, int tickId) { Ticks++; LastSeen = e.LastTickId; }
        public void OnGoto(Entity e, float x, float y, int time) => Gotos++;
    }

    static void Entities()
    {
        var w = Map(); w.PlayerId = 1; var log = new List<string>();
        w.Added += e => log.Add("+" + e.Id); w.Removed += e => log.Add("-" + e.Id); w.LeveledUp += e => log.Add("L" + e.Id); w.Gained += (e, x, f) => log.Add($"G{e.Id}:{x}:{f}");
        var u = new WorldUpdater(w) { Defs = t => t == 1 ? Player : t == 2 ? Thing : null }; int odd = 0; u.UnknownType += _ => odd++;
        u.Apply(U(new[] { N(1, 1, 5, 5, S(StatType.Level, 3), S(StatType.Exp, 100), S(StatType.Fame, 7), S(StatType.Tf, 9), S(StatType.SinkLevel, 9)), N(2, 1, 6, 6, S(StatType.Level, 3), S(StatType.Exp, 10), S(StatType.Tf, 9), S(StatType.Evade, 1)), N(3, 2, 7, 7), N(4, 99, 1, 1), N(5, 99, 1, 1), N(6, 2, 10, 1), N(7, 2, float.NaN, 1) }));
        Check("unknown types and places outside the map are left out", w.Entities.Keys.OrderBy(k => k).SequenceEqual(new[] { 1, 2, 3 }) && odd == 1);
        Check("first stats are no gain", !log.Any(l => l[0] == 'L' || l[0] == 'G'));
        Check("own and other players' stats are told apart", !w.Player.Has(StatType.Tf) && !w.Player.Has(StatType.SinkLevel) && w.Entities[2].Int(StatType.Tf) == 9 && !w.Entities[2].Has(StatType.Evade));

        log.Clear(); var first = w.Entities[3];
        u.Apply(U(new[] { N(3, 2, 1, 1, S(StatType.Hp, 50)) }));
        Check("an id that is still there keeps its object and place", ReferenceEquals(w.Entities[3], first) && first.Hp == 50 && first.X == 7 && log.Count == 0);
        u.Apply(U(new[] { N(3, 2, 2, 2) }, 3));
        Check("drops come last", !w.Entities.ContainsKey(3) && string.Join(" ", log) == "-3");
        log.Clear(); u.Apply(U(new[] { N(3, 2, 2, 2) }));
        Check("a dropped id comes back clean", !ReferenceEquals(w.Entities[3], first) && !w.Entities[3].Has(StatType.Hp) && string.Join(" ", log) == "+3");
        u.Apply(U(new NewObject[0], 3, 3, 1234)); Check("double and unknown drops are harmless", w.Entities.Count == 2);

        log.Clear(); u.Apply(T(1, St(1, 9, 9, S(StatType.Exp, 150), S(StatType.Fame, 8)), St(2, 6.5f, 6, S(StatType.Exp, 20)), St(777, 1, 1)), 1000);
        Check("our gains are told, others' are not", string.Join(" ", log) == "G1:50:1", string.Join(" ", log));
        Check("without the input part others move and we do not", w.Entities[2].X == 6.5f && w.Player.X == 5 && w.Player.ServerX == 9 && w.Entities[2].LastTickTime == 1000);
        log.Clear(); u.Apply(T(2, St(1, 9, 9, S(StatType.Level, 4), S(StatType.Exp, 0)), St(2, 6, 6, S(StatType.Level, 4))), 1200); Check("our level up is told, others' are not", string.Join(" ", log) == "L1");
        log.Clear(); u.NoAllyNotifications = true; u.Apply(T(3, St(2, 6, 6, S(StatType.Level, 5)), St(2, 6, 6, S(StatType.Exp, 30))), 1400); Check("others' with the option on, as the AIR client", string.Join(" ", log) == "L2 G2:10:0", string.Join(" ", log));

        var m = new FakeMovement(); u.Movement = m; float x0 = w.Entities[2].X;
        u.Apply(T(4, St(1, 1, 1), St(2, 3, 3)), 1600);
        Check("the input part moves the others", m.Ticks == 1 && m.LastSeen == 3 && w.Entities[2].X == x0 && w.Entities[2].ServerX == 3 && w.Entities[2].LastTickId == 4);
        u.Apply(new Goto { ObjectId = 2, Pos = new WorldPos(4, 4) }, 1); u.Apply(new Goto { ObjectId = 9999 }, 1); Check("goto goes through it", m.Gotos == 1);
        u.Apply(T(5, St(2, 3, 3, S(StatType.Ispartyleader, 1), S(StatType.Partyid, 0))), 1); Check("no party, no leader", w.Entities[2].Int(StatType.Ispartyleader, -1) == 0);
    }

    static void MoveRules()
    {
        var me = new Entity { X = 3, Y = 4 }; var r = Enumerable.Range(1, 14).Select(i => new MoveRecord { Time = 1000 + i * 100, X = i }).ToList();
        Check("no records before the first move", MoveBuilder.Build(1, 5000, me, r, -1).Records.Count == 0);
        Check("no records for a short gap", MoveBuilder.Build(1, 1125, me, r, 1000).Records.Count == 0);
        Check("records stop 25 ms before now", MoveBuilder.Build(1, 1325, me, r, 1000).Records.Count == 2);
        Check("at most ten records", MoveBuilder.Build(1, 9000, me, r, 1000).Records.Count == 10);
        Check("nobody yet or paused is at -1, -1", MoveBuilder.Build(1, 1, null, null, -1).NewPosition.X == -1 && Paused().NewPosition.Y == -1 && MoveBuilder.Build(1, 1, me, null, -1).NewPosition.Y == 4);
        Move Paused() { var e = new Entity { X = 3, Y = 4 }; e.Set(S(StatType.Condition, 1 << 20)); return MoveBuilder.Build(1, 1, e, null, -1); }
    }

    // ---- captures ----

    static void Replay(string frames)
    {
        World w = null; WorldUpdater u = null; int worlds = 0, updates = 0, ticks = 0, readds = 0, added = 0, removed = 0, bad = 0, orphans = 0, noPlayer = 0, most = 0, moves = 0, recorded = 0, badRecords = 0, lastMove = -1;
        int playerId = -1; var tiles = new Dictionary<(int, int), int>(); var model = new Dictionary<int, (int type, Dictionary<byte, StatValue> stats)>();
        var r = new BinaryReader(System.IO.File.OpenRead(frames));
        void Keep(int id, StatValue[] stats) { foreach (var s in stats) if (WorldUpdater.Applies(s.Type, id == playerId)) { model[id].stats[s.Type] = s; if (s.Type == StatType.Partyid && s.Int < 1) model[id].stats[StatType.Ispartyleader] = S(StatType.Ispartyleader, 0); } }
        // The world must hold exactly what an independent book of the packets holds.
        void Compare()
        {
            if (w == null) return;
            if (w.Entities.Count != model.Count) bad++;
            foreach (var m in model)
            {
                if (!w.Entities.TryGetValue(m.Key, out var e) || e.Type != m.Value.type) { bad++; continue; }
                for (int t = 0; t < 256; t++) if (e.Has((byte)t) != m.Value.stats.ContainsKey((byte)t)) bad++;
                foreach (var s in m.Value.stats.Values) if (StatType.IsString(s.Type) ? e.Text(s.Type) != s.Text : StatType.IsFloat(s.Type) ? e.Float(s.Type) != s.Float : e.Int(s.Type) != s.Int) bad++;
            }
            foreach (var t in tiles) if (w.TileAt(t.Key.Item1, t.Key.Item2) != t.Value) bad++;
            if (w.Player == null) noPlayer++;
            most = Math.Max(most, w.Entities.Count);
        }
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            r.ReadInt32(); r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32());
            if (dir == 'C')
            {
                if ((PacketId)f[0] != PacketId.Move) continue;
                var c = new WireReader(f, 1, f.Length - 1); c.I32(); int time = c.I32(); WorldPos.Read(c); int n = c.I16(); moves++;
                if (n > 0) { recorded++; if (n > 10 || lastMove < 0 || time - lastMove <= 125) badRecords++; for (int i = 0; i < n; i++) { int at = c.I32(); c.F32(); c.F32(); if (at >= time - 25 || at < lastMove) badRecords++; } }
                lastMove = time; continue;
            }
            InPacket p = PacketFactory.Incoming(f[0]); p.Read(new WireReader(f, 1, f.Length - 1));
            switch (p)
            {
                case MapInfo m: Compare(); w = new World(m); u = new WorldUpdater(w); worlds++; w.Added += _ => added++; w.Removed += _ => removed++; model.Clear(); tiles.Clear(); playerId = -1; lastMove = -1; break;
                case CreateSuccess c: w.PlayerId = playerId = c.ObjectId; break;
                case Update x:
                    updates++;
                    foreach (var t in x.Tiles) tiles[(t.X, t.Y)] = t.Type;
                    foreach (var n in x.NewObjects) { int id = n.Status.ObjectId; if (model.ContainsKey(id)) readds++; else model[id] = (n.ObjectType, new Dictionary<byte, StatValue>()); Keep(id, n.Status.Stats); }
                    foreach (int id in x.Drops) model.Remove(id);
                    u.Apply(x); if (updates % 20 == 0) Compare(); break;
                case NewTick x: ticks++; foreach (var s in x.Statuses) if (model.ContainsKey(s.ObjectId)) Keep(s.ObjectId, s.Stats); else orphans++; u.Apply(x, ticks); break;
                case Goto g: u.Apply(g, ticks); if (w.Entities.TryGetValue(g.ObjectId, out var e) && (e.X != g.Pos.X || e.Y != g.Pos.Y)) bad++; break;
            }
        }
        Compare();
        Check("the world matches the packets", bad == 0, $"{worlds} worlds, {updates} updates, {ticks} ticks, +{added} -{removed}, at most {most} at once, {readds} re-adds, {orphans} statuses of unknown ids, {bad} wrong");
        Check("our character is in every world", noPlayer == 0, noPlayer + " times missing");
        Check("the AIR client's own moves follow the record rules", badRecords == 0, $"{recorded} of {moves} carry records, {badRecords} break a rule");
    }

    // ---- servers, web, login ----

    static void Servers(string local)
    {
        XElement X(string usage, string more = "", string player = "") => XElement.Parse($"<Chars nextCharId=\"2\"><Account><Name>a</Name>{player}</Account><Lat>0</Lat><Long>0</Long><Servers><Server><Name>Far</Name><DNS> h1 </DNS><Port>1</Port><Lat>50</Lat><Long>50</Long><Usage>{usage}</Usage></Server><Server><Name>Near</Name><DNS>h2</DNS><Port>2</Port><Lat>1</Lat><Long>1</Long><Usage>0.5</Usage>{more}</Server></Servers></Chars>");
        var m = new ServerModel(); Check("no servers, no choice", m.Choose(null) == null);
        void Set(XElement x) { m.SetPlayer(x); m.SetServers(x); }
        Set(X("0.1")); Check("nearest server", m.Choose(null).Name == "Near" && m.Choose("Far").Address == "h1" && m.Choose("Gone").Port == 2);
        Set(X("0.1", "<AdminOnly>false</AdminOnly>")); Check("any AdminOnly tag comes last", m.Choose(null).Name == "Far");
        Set(X("0.7")); Check("crowded after free", m.Choose(null).Name == "Near"); Set(X("1")); Check("a full preferred server is passed over", m.Choose("Far").Name == "Near");
        Set(X("1", "", "<Admin>false</Admin>")); Check("any Admin tag opens full servers", m.Choose("Far").Name == "Far");
        m.SetServers(null); Check("a failed refresh empties the list", m.Servers.Count == 0);
        foreach (string f in new[] { "http/char_list.txt", "http2/serverList(1)" })
        {
            m.SetServers(XElement.Parse(System.IO.File.ReadAllText(Path.Combine(local, f)))); Check("captured " + f, m.Servers.Count == 1 && m.Choose(null) != null && m.Choose(null).Port == 3250 && m.Servers[0].UsageText.EndsWith("/500"));
        }
    }

    static void Web()
    {
        Check("form", AppEngine.Form(5, new Dictionary<string, string> { ["guid"] = "a b@c.d", ["password"] = "x&y=z+é", ["n"] = null }) == "ignore=5&guid=a%20b%40c.d&password=x%26y%3Dz%2B%C3%A9&n=null");
        string big = string.Concat(Enumerable.Repeat("a😀 ", 20000)); Check("long form", Uri.UnescapeDataString(AppEngine.Form(1, new Dictionary<string, string> { ["b"] = big })) == "ignore=1&b=" + big);
        Check("verdicts", AppEngine.Judge("<Error>x</Error>") == AppEngine.Verdict.Retry && AppEngine.Judge("<FatalError>x</FatalError>") == AppEngine.Verdict.Fatal && AppEngine.Judge("<FatalError/>") == AppEngine.Verdict.Ok && AppEngine.Judge("") == AppEngine.Verdict.Ok);
        Check("error text", AppEngine.ErrorText("<Error>Bad login</Error>") == "Bad login" && AppEngine.ErrorText("plain") == "plain" && AppEngine.ErrorText("<FatalError/>") == "<FatalError/>");

        var asked = new List<string>(); var replies = new Queue<(int, string)>(); string prefix = $"http://127.0.0.1:{FreePort()}/";
        var l = new HttpListener(); l.Prefixes.Add(prefix); l.Start();
        Task.Run(() => { try { while (true) { var c = l.GetContext(); lock (asked) asked.Add(c.Request.HttpMethod + " " + c.Request.ContentType + " " + new StreamReader(c.Request.InputStream).ReadToEnd()); var (code, text) = replies.Dequeue(); c.Response.StatusCode = code; var b = Encoding.UTF8.GetBytes(text); c.Response.OutputStream.Write(b, 0, b.Length); c.Response.Close(); } } catch (Exception e) when (e is HttpListenerException || e is ObjectDisposedException) { } });
        int clock = 0; (bool ok, string body, int calls) Send(int retries, params (int, string)[] r) { asked.Clear(); replies.Clear(); foreach (var x in r) replies.Enqueue(x); bool ok = AppEngine.Send(prefix + "x", new Dictionary<string, string> { ["a"] = "b" }, retries, () => ++clock, out string b); return (ok, b, asked.Count); }
        Check("reply", Send(0, (200, "<Ok>é</Ok>")) == (true, "<Ok>é</Ok>", 1) && asked[0] == "POST application/x-www-form-urlencoded ignore=1&a=b", asked[0]);
        Check("errors are retried", Send(2, (200, "<Error>1</Error>"), (500, ""), (200, "good")) == (true, "good", 3));
        Check("the last error is told", Send(1, (200, "<Error>1</Error>"), (200, "<Error>2</Error>")) == (false, "2", 2));
        Check("fatal errors are not retried", Send(3, (200, "<FatalError>no</FatalError>")) == (false, "no", 1));
        Check("http errors", Send(0, (500, "")) == (false, "Unable to contact server", 1) && Send(0, (404, "<Error>gone</Error>")) == (false, "gone", 1));
        l.Close(); Check("nobody there", !AppEngine.Send($"http://127.0.0.1:{FreePort()}/", null, 1, () => 0, out string none) && none == "Unable to contact server");
    }

    static int FreePort() { var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); int p = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); return p; }

    static void Login()
    {
        string dir = Path.Combine(Path.GetTempPath(), "rotf-login-" + Guid.NewGuid().ToString("N")), path = Path.Combine(dir, "login.dat"); const string mail = "made.up@example.com", pass = "Made-up pässword 1";
        try
        {
            Check("no login yet", !LoginStore.TryLoad(path, out _, out _));
            LoginStore.Save(path, "older@example.com", "older"); LoginStore.Save(path, mail, pass);
            Check("login comes back", LoginStore.TryLoad(path, out string m, out string p) && m == mail && p == pass);
            byte[] raw = System.IO.File.ReadAllBytes(path); bool Has(string s) => new[] { Encoding.UTF8, Encoding.Unicode }.Any(e => raw.AsSpan().IndexOf(e.GetBytes(s)) >= 0);
            Check("the file shows neither value", !Has(mail) && !Has(pass) && !Has("made.up") && Directory.GetFiles(dir).Length == 1);
            raw[raw.Length / 2] ^= 1; System.IO.File.WriteAllBytes(path, raw); Check("a damaged file is no login", !LoginStore.TryLoad(path, out m, out p) && m == null && p == null);
            LoginStore.Delete(path); LoginStore.Delete(path); Check("removed", !System.IO.File.Exists(path));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    static void Switches(string local)
    {
        LaunchOptions P(params string[] a) => LaunchOptions.Parse(new[] { "exe" }.Concat(a).ToArray());
        var o = P(); Check("live by default", o.BaseUrl == "http://rotfreborn.xyz:8080" && !o.Local && !o.Replay);
        o = P("-replay", "-port", "3300"); Check("-replay never leaves this PC", o.Replay && o.Local && o.Port == 3300 && new Uri(o.BaseUrl).IsLoopback);
        o = P("-offline", "8099", "-autoplay"); Check("-offline", o.BaseUrl == "http://127.0.0.1:8099" && o.Local && o.AutoPlay); Check("-autoplay never on the live server", !P("-autoplay").AutoPlay);
        o = P("-app", "http://localhost:81/"); Check("-app", o.BaseUrl == "http://localhost:81" && o.Local && P("-app", "nonsense").BaseUrl == LaunchOptions.LiveUrl);
        var d = PlayedMap.Parse(PlayedMap.Format(new Dictionary<int, double> { [3] = 1798000000123, [-1] = 5 })); Check("last played", d.Count == 2 && d[3] == 1798000000123 && PlayedMap.Parse("x,1:,:2,4:7").Count == 1 && PlayedMap.Parse(null).Count == 0);
        var s = LanguageStrings.Parse(System.IO.File.ReadAllText(Path.Combine(local, "http", "app_getLanguageStrings.txt"))); Check("language strings", s.Count > 2400 && s["textiles.Large_Purple_Pinstripe_Cloth"] == "Large Purple Pinstripe Cloth", s.Count.ToString());
        s = LanguageStrings.Parse("[[\"a\\\"b\",\"x\\n\\u00e9\\/\",\"en\"] , [ \"c\" , \"\" , \"en\"]]"); Check("string escapes", s["a\"b"] == "x\né/" && s["c"] == "");
    }

    static string FindRoot() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !Directory.Exists(Path.Combine(d.FullName, "_local"))) d = d.Parent; return d?.FullName ?? throw new Exception("No _local folder; pass the root"); }
}
