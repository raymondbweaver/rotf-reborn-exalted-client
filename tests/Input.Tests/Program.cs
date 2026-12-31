using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RotfReborn;
using RotfReborn.Controls;
using RotfReborn.Protocol;

// Walks the real AIR client's captured sessions through our movement: every step it reported must be one our PlayerMover would make.
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }

    static int Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : FindUp("_local"), data = Path.Combine(FindUp("client"), "client", "Assets", "StreamingAssets", "Data");
        var defs = new GameDefs(data);
        Units(defs);
        foreach (string f in Directory.GetFiles(Path.Combine(root, "_local"), "*.frames").OrderBy(f => f)) { Console.WriteLine(Path.GetFileName(f)); Replay(f, defs); }
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    sealed class GameDefs
    {
        public readonly Dictionary<int, GroundDef> Grounds = new Dictionary<int, GroundDef>(); public readonly Dictionary<int, ObjectDef> Objects = new Dictionary<int, ObjectDef>();
        static int Int(string s) => s.StartsWith("0x") ? Convert.ToInt32(s, 16) : int.Parse(s, CultureInfo.InvariantCulture);
        static float F(XElement x, string n, float none) => x.Element(n) is XElement e && float.TryParse(e.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : none;
        public GameDefs(string dir)
        {
            foreach (string file in Directory.GetFiles(dir, "*.xml"))
            {
                XElement x; try { x = XElement.Load(file); } catch (System.Xml.XmlException) { continue; }
                foreach (var g in x.Elements("Ground"))
                {
                    var a = g.Element("Animate");
                    Grounds[Int((string)g.Attribute("type"))] = new GroundDef
                    {
                        Id = (string)g.Attribute("id"), NoWalk = g.Element("NoWalk") != null, Push = g.Element("Push") != null, Sink = g.Element("Sink") != null, Sinking = g.Element("Sinking") != null, Speed = F(g, "Speed", 1),
                        AnimateDx = a == null ? 0 : float.Parse((string)a.Attribute("dx") ?? "0", CultureInfo.InvariantCulture), AnimateDy = a == null ? 0 : float.Parse((string)a.Attribute("dy") ?? "0", CultureInfo.InvariantCulture),
                    };
                }
                foreach (var o in x.Elements("Object"))
                    if (o.Attribute("type") != null) Objects[Int((string)o.Attribute("type"))] = new ObjectDef { Id = (string)o.Attribute("id"), Static = o.Element("Static") != null, OccupySquare = o.Element("OccupySquare") != null, FullOccupy = o.Element("FullOccupy") != null, IsPlayer = o.Element("Player") != null };
            }
        }
    }

    sealed class TestMap : IMoveMap
    {
        public World World; public GameDefs Defs; public Dictionary<int, Entity> Standing = new Dictionary<int, Entity>();
        public bool Inside(int x, int y) => World.Inside(x, y);
        public int TileAt(int x, int y) => World.TileAt(x, y);
        public GroundDef Ground(int t) => Defs.Grounds.TryGetValue(t, out var g) ? g : null;
        public ObjectDef StandingAt(int x, int y) => Standing.TryGetValue(y * World.Width + x, out var e) ? e.Def : null;
    }

    static void Units(GameDefs defs)
    {
        Check("game XML", defs.Grounds.Count > 300 && defs.Objects.Count > 3000, $"{defs.Grounds.Count} tiles, {defs.Objects.Count} objects");
        Check("analog", MoveReport.Analog(false, false, false, false) == 17 && MoveReport.Analog(true, false, true, false) == 0 && MoveReport.Analog(true, true, true, true) == 34);
        Check("camera byte", MoveReport.EncodeAngle(5.497787143782138) == 223 && MoveReport.EncodeAngle(-Math.PI / 4) == 223 && MoveReport.EncodeAngle(double.NaN) == 0 && MoveReport.EncodeAngle(0) == 0);
        Check("mouse byte", MoveReport.EncodeMouse(0, 400) == 128 && MoveReport.EncodeMouse(-900, 400) == 0 && MoveReport.EncodeMouse(900, 300) == 255 && MoveReport.EncodeMouse(double.NaN, 300) == 128);

        var m = new MoveReport(); m.Add(5, 1, 1); Check("no records before the first Move", m.Records.Count == 0); m.Clear(1000);
        for (int t = 1016; t <= 1208; t += 16) m.Add(t, t, 0);
        Check("the record nearest to each 100 ms", m.Records.Count == 2 && m.Records[0].Time == 1096 && m.Records[1].Time == 1192, string.Join(",", m.Records.Select(i => i.Time)));

        Options();

        // A 10 x 10 room with a full wall at (5,5).
        var world = new World(new MapInfo { Width = 10, Height = 10, Name = "", DisplayName = "", Music = "" }); int floor = defs.Grounds.First(g => !g.Value.NoWalk && !g.Value.Push && !g.Value.Sinking && g.Value.Speed == 1).Key;
        for (int y = 0; y < 10; y++) for (int x = 0; x < 10; x++) world.SetTile(x, y, floor);
        var map = new TestMap { World = world, Defs = defs }; map.Standing[55] = new Entity { Def = new ObjectDef { Static = true, OccupySquare = true, FullOccupy = true } };
        PlayerMover At(double x, double y, double dx, double dy, ulong cond = 0) { var p = new PlayerMover(map) { Speed = 75, Conditions = cond }; p.Place(x, y); p.SetInput(0, dx, dy); return p; }
        var a = At(3.2, 5.5, 1, 0); for (int i = 0; i < 100; i++) a.Update(16); Check("stops half a tile before a wall", Math.Abs(a.X - 4.5) < 0.011 && a.Y == 5.5, a.X.ToString());
        a = At(8.2, 8.2, 1, 1); for (int i = 0; i < 100; i++) a.Update(16); Check("stops at the map's edge", a.X < 10 && a.X > 9.4 && a.Y > 9.4, $"{a.X} {a.Y}");
        a = At(1, 1, 1, 0); a.Update(10); Check("speed 75 walks 0.0096 tiles a ms", Math.Abs(a.X - 1.096) < 1e-9);
        a = At(1, 1, 1, 0, PlayerMover.Speedy); a.Update(10); Check("speedy x 1.35", Math.Abs(a.X - 1.1296) < 1e-9);
        a = At(1, 1, 1, 0, PlayerMover.Slowed | PlayerMover.Speedy); a.Update(10); Check("slowed walks 0.004", Math.Abs(a.X - 1.04) < 1e-9);
        a = At(1, 1, 1, 0, PlayerMover.Petrified); a.Update(10); Check("petrified stands", a.X == 1);
        a = At(2, 2, 1, 0, PlayerMover.Confused); a.Update(10); Check("confused: right goes up", Math.Abs(a.X - 2) < 1e-9 && Math.Abs(a.Y - 1.904) < 1e-9);
        a = At(1, 1, 0, 0); a.SetForce(StatType.Forcetargetx, 4); a.SetForce(StatType.Forcetargety, 1); a.SetForce(StatType.Forcespeed, 10); a.Update(100); bool one = Math.Abs(a.X - 2) < 1e-9; for (int i = 0; i < 9; i++) a.Update(100); Check("forced walk ends on its point", one && Math.Abs(a.X - 4) < 1e-9);

        var o = new ObjectMover(0, 0); o.OnTick(2, 0, 200, 1, 0, 1000); o.Update(1100, 0); bool half = o.X == 1; o.Update(1500, 1); bool full = o.X == 2; o.Update(1600, 2);
        Check("others glide over the tick and then stand", half && full && o.X == 2 && o.MoveX == 0 && !o.Moving);
    }

    static void Options()
    {
        var o = new OptionsStore(); int changes = 0; o.Changed += _ => changes++;
        Check("AIR defaults", o.Get("moveUp", 0) == 87 && o.Get("musicVolume", 0f) == 0.5f && o.Get("fps", 0) == 60 && o.Get("cursorSelect", "") == "4" && !o.Has("playMusic") && !o.Get("playMusic", false) && o.Get("cameraAngle", 0.0) == 5.497787143782138);
        o.SetKey("interact", 87); Check("a key has one use", o.Get("interact", 0) == 87 && o.Get("moveUp", 1) == 0 && changes == 2);
        o.Set("playMusic", true); o.Set("odd", "a\"b\\c\n"); o.Set("chatScale", 1.5);
        var p = new OptionsStore(); p.Load(o.ToJson());
        Check("saved and read back", p.Get("interact", 0) == 87 && p.Get("moveUp", 1) == 0 && p.Get("playMusic", false) && p.Get("odd", "") == "a\"b\\c\n" && p.Get("cameraAngle", 0.0) == 5.497787143782138);
        Check("a chat scale of 150 % does not outlive a restart", p.Get("chatScale", 0f) == 1);
        double z = 1; for (int i = 0; i < 20; i++) z = Zoom.Next(z, 1); double far = z; for (int i = 0; i < 20; i++) far = Zoom.Next(far, -1);
        Check("Zoom steps", Zoom.Next(1, 1) == 1.2 && Zoom.Next(1, -1) == 0.85 && Zoom.Next(1.3, -1) == 1.2 && Zoom.Next(1.3, 1) == 1.4 && z == 3 && far == 0.5 && Zoom.Next(5, 1) == 5 && Zoom.Next(5, -1) == 3);
        float slow = 1, fast = 1; for (int i = 0; i < 10; i++) slow = Zoom.Glide(slow, 2, 20); for (int i = 0; i < 40; i++) fast = Zoom.Glide(fast, 2, 5); float end = 1; for (int i = 0; i < 60; i++) end = Zoom.Glide(end, 0.5f, 16);
        Check("Zoom glide", System.Math.Abs(slow - fast) < 0.01f && slow > 1.9f && slow < 2 && end == 0.5f);
        var fresh = new OptionsStore(); var used = new System.Collections.Generic.HashSet<int>(); bool twice = false; foreach (string k in OptionsStore.KeyNames) { int c = fresh.Get(k, 0); if (c != 0 && !used.Add(c) && c != 116) twice = true; }
        Check("Zoom keys are free", !twice && fresh.Get("zoomIn", 0) == 221 && fresh.Get("zoomOut", 0) == 219 && fresh.Get("MouseWheelMScale", false));
        const string tip = "minimapTooltipPriority"; var v23 = new OptionsStore(); v23.Load("{\"" + tip + "\": \"Quest\", \"fps\": 144}"); var chosen = new OptionsStore(); chosen.Set(tip, "Quest"); var again = new OptionsStore(); again.Load(chosen.ToJson()); var after = new OptionsStore(); after.Load(v23.ToJson());
        Check("minimap: players before the quest, also for files of v2.3; a choice of Quest stays", fresh.Get(tip, "") == "Players" && v23.Get(tip, "") == "Players" && v23.Get("fps", 0) == 144 && again.Get(tip, "") == "Quest" && after.Get(tip, "") == "Players");
        p.Reset(new[] { "moveUp", "interact", "playMusic" }); Check("Reset", p.Get("moveUp", 0) == 87 && p.Get("interact", 0) == 48 && !p.Has("playMusic"));
        var q = new OptionsStore(); q.Load("{\"fps\": 144, \"hpBars\": fal"); Check("a damaged file keeps what it can", q.Get("fps", 0) == 144 && q.Get("hpBars", false)); q.Load(""); q.Load(null);
    }

    static void Replay(string frames, GameDefs defs)
    {
        var conns = new Dictionary<int, Session>();
        var all = new Tally(); var r = new BinaryReader(System.IO.File.OpenRead(frames));
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            int c = r.ReadInt32(); r.ReadDouble(); bool server = r.ReadByte() == 'S'; byte[] f = r.ReadBytes(r.ReadInt32());
            if (!conns.TryGetValue(c, out var s)) conns[c] = s = new Session(defs, all);
            if (server) { InPacket p = PacketFactory.Incoming(f[0]); if (p == null) continue; p.Read(new WireReader(f, 1, f.Length - 1)); s.Server(p); }
            else if (f[0] == (byte)PacketId.Move) s.Move(new WireReader(f, 1, f.Length - 1));
        }
        Check("no step is longer than our speed allows", all.TooFar == 0 && all.Steps > 100, $"{all.Steps} steps, longest {all.Longest:F4} of the allowed distance, {all.TooFar} over");
        Check("each reported spot is a valid position", all.Invalid == 0, $"{all.Invalid} of {all.Steps}");
        Check("steps with the same keys held land where ours do", all.Same > 50 && all.Missed <= all.Same * 0.02, $"{all.Same} compared, {all.Missed} off by over 0.02 tiles, mean {all.Off / Math.Max(1, all.Same):F5}");
        Check("our records fall on the captured ones", all.RecordsOdd == 0, $"{all.Records} records, {all.RecordsOdd} outside their slots");
        Console.WriteLine("      camera bytes: " + string.Join(", ", all.Angles.Select((n, i) => (n, i)).Where(a => a.n > 0).OrderByDescending(a => a.n).Take(6).Select(a => a.i + " x" + a.n)));
        foreach (string l in all.Log.Take(12)) Console.WriteLine("      " + l);
    }

    sealed class Tally { public int Steps, TooFar, Invalid, Same, Missed, Records, RecordsOdd; public double Longest, Off; public int[] Angles = new int[256]; public List<string> Log = new List<string>(); }

    sealed class Session
    {
        readonly GameDefs defs; readonly Tally all; readonly TestMap map; PlayerMover me; int myId = -1, lastTime = -1, lastInput = -1, lastAngle = -1; bool jumped = true;
        public Session(GameDefs d, Tally t) { defs = d; all = t; map = new TestMap { Defs = d }; }

        // The client answers tick N with Move N before it reads tick N's stats, and a packet may be on the wire while the client still sends for the one
        // before. So server packets wait here until the Move of their tick shows how far the client had read.
        readonly Queue<InPacket> unread = new Queue<InPacket>();
        public void Server(InPacket p) { if (p is MapInfo) { while (unread.Count > 0) Apply(unread.Dequeue()); Apply(p); } else unread.Enqueue(p); }
        void ReadTo(int tick, bool through)
        {
            while (unread.Count > 0 && !(unread.Peek() is NewTick t && t.TickId >= tick)) Apply(unread.Dequeue());
            if (through && unread.Count > 0) Apply(unread.Dequeue());
        }

        void Apply(InPacket p)
        {
            switch (p)
            {
                case MapInfo m: map.World = new World(m); map.Standing.Clear(); me = new PlayerMover(map); jumped = true; lastTime = -1; break;
                case CreateSuccess c: myId = c.ObjectId; if (map.World.Entities.TryGetValue(myId, out var e0)) Mine(e0); break;
                case Update u:
                    foreach (var t in u.Tiles) map.World.SetTile(t.X, t.Y, t.Type);
                    foreach (var n in u.NewObjects)
                    {
                        var e = new Entity { Id = n.Status.ObjectId, Type = n.ObjectType, Def = defs.Objects.TryGetValue(n.ObjectType, out var d) ? d : null, X = n.Status.Pos.X, Y = n.Status.Pos.Y };
                        foreach (var v in n.Status.Stats) e.Set(v);
                        map.World.Add(e); if (e.Def != null && e.Def.Static) map.Standing[(int)e.Y * map.World.Width + (int)e.X] = e;
                        if (e.Id == myId) Mine(e);
                    }
                    foreach (int id in u.Drops)
                    {
                        if (map.World.Entities.TryGetValue(id, out var e) && e.Def != null && e.Def.Static) { int at = (int)e.Y * map.World.Width + (int)e.X; if (map.Standing.TryGetValue(at, out var o) && o == e) map.Standing.Remove(at); }
                        map.World.Remove(id);
                    }
                    break;
                case Goto g when g.ObjectId == myId: me.Place(g.Pos.X, g.Pos.Y); jumped = true; break;
                case NewTick t:
                    foreach (var s in t.Statuses) if (map.World.Entities.TryGetValue(s.ObjectId, out var e)) { foreach (var v in s.Stats) e.Set(v); if (e.Id == myId) Stats(e); }
                    break;
            }
        }

        void Mine(Entity e) { me.Place(e.X, e.Y); Stats(e); jumped = true; }
        void Stats(Entity e)
        {
            me.Speed = e.Int(StatType.Speed); me.Conditions = e.Conditions;
            if (e.Float(StatType.Forcespeed) > 0) jumped = true;
        }

        public void Move(WireReader w) { int tick = w.I32(); ReadTo(tick, false); Step(w); ReadTo(tick, true); }

        void Step(WireReader w)
        {
            int time = w.I32(); var at = WorldPos.Read(w); var spots = new List<MoveRecord>();
            for (int n = w.I16(); n > 0; n--) spots.Add(new MoveRecord { Time = w.I32(), X = w.F32(), Y = w.F32() });
            int input, angle; { var f = new WireReader(Tail(w)); input = f.U8(); angle = f.U8(); }
            if (at.X < 0 || me == null) { lastTime = time; jumped = true; return; }
            foreach (var s in spots)
            {
                all.Records++; int since = s.Time - lastTime, slot = (since + 50) / 100;
                if (lastTime < 0 || slot < 1 || slot > 10 || s.Time >= time - 25 || time - lastTime <= 125) all.RecordsOdd++;
            }
            spots.Add(new MoveRecord { Time = time, X = at.X, Y = at.Y });
            if (!jumped && lastTime >= 0)
            {
                double x = me.X, y = me.Y; int t = lastTime; var g = me.GroundAt(x, y); double push = 0;
                foreach (var s in spots)
                {
                    double d = Math.Sqrt((s.X - x) * (s.X - x) + (s.Y - y) * (s.Y - y));
                    foreach (var (px, py) in new[] { (x, y), (s.X, (double)s.Y) }) { var q = me.GroundAt(px, py); if (q != null && q.Push) push = Math.Max(push, Math.Sqrt(q.AnimateDx * q.AnimateDx + q.AnimateDy * q.AnimateDy) / 1000); }
                    double may = (me.MoveSpeed() + push) * (s.Time - t); all.Steps++;
                    if (d > 0.01) all.Longest = Math.Max(all.Longest, d / Math.Max(may, 1e-9));
                    if (d > may * 1.0005 + 0.001) { all.TooFar++; all.Log.Add($"{map.World.Info.Name} {d:F4} > {may:F4} in {s.Time - t} ms, speed {me.Speed}, tile x{me.Multiplier:F2}, conditions {me.Conditions:X}"); }
                    if (!me.Valid(s.X, s.Y)) { all.Invalid++; all.Log.Add($"{map.World.Info.Name} not valid: {s.X} {s.Y}"); }
                    x = s.X; y = s.Y; t = s.Time;
                }
                // The same keys and camera at both ends, at one of the two default angles (bytes 223 and 0): walk it ourselves, at 60 frames a second.
                if (input == lastInput && input != 17 && angle == lastAngle && (angle == 223 || angle == 0))
                {
                    me.CameraAngle = angle == 0 ? 0 : 5.497787143782138; me.SetInput(0, (input >> 4) - 1, (input & 15) - 1);
                    for (int left = time - lastTime; left > 0; left -= 16) me.Update(Math.Min(16, left));
                    double off = Math.Sqrt((me.X - at.X) * (me.X - at.X) + (me.Y - at.Y) * (me.Y - at.Y)); all.Same++; all.Off += off;
                    if (off > 0.02) { all.Missed++; all.Log.Add($"{map.World.Info.Name} {off:F4} off after {time - lastTime} ms, keys {input:X2}, at {at.X:F2} {at.Y:F2}"); }
                }
            }
            me.Place(at.X, at.Y); me.AfterMovePacket(); jumped = false; lastTime = time; lastInput = input; lastAngle = angle; all.Angles[angle]++;
        }

        static byte[] Tail(WireReader w) { byte[] b = w.Bytes(w.BytesAvailable); return b[^4..]; }
    }

    static string FindUp(string name) { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !Directory.Exists(Path.Combine(d.FullName, name))) d = d.Parent; return d?.FullName ?? throw new Exception("No " + name + " folder; pass the root"); }
}
