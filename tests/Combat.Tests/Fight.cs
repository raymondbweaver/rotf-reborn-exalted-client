using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RotfReborn;
using RotfReborn.Combat;
using RotfReborn.Data;
using RotfReborn.Protocol;
using RotfReborn.Session;

/// <summary>
/// One captured world played through our combat code: the server's packets as they came, our character where the AIR client had it, its trigger
/// pulled when it was. What our code reports must be what the AIR client reported.
/// </summary>
sealed class Fight : ICombatEvents
{
    sealed class Always : Random { public override double NextDouble() => 0.99; } // no 2 % misses: they are the AIR client's own dice
    sealed class Mover { public float X0, Y0, X1, Y1; public int At, Span; }
    sealed class Report { public string Kind; public int Time, Bullet, Owner, Target; public bool Used; public override string ToString() => $"{Kind} t={Time} bullet={Bullet} owner={Owner} target={Target}"; }

    readonly List<Report> ours = new List<Report>(), theirs = new List<Report>();
    readonly Dictionary<int, Mover> movers = new Dictionary<int, Mover>();
    int now;

    public void Send(OutPacket p) => Note(p, ours);
    public void Queue(OutPacket p) => Note(p, ours);
    void Note(OutPacket p, List<Report> to)
    {
        if (p is SquareHit s) to.Add(new Report { Kind = "square", Time = s.Time, Bullet = s.BulletId, Owner = s.ObjectId });
        else if (p is OtherHit o) to.Add(new Report { Kind = "other", Time = o.Time, Bullet = o.BulletId, Owner = o.ObjectId, Target = o.TargetId });
        else if (p is PlayerHit h) to.Add(new Report { Kind = "player", Time = now, Bullet = h.BulletId, Owner = h.ObjectId });
        else if (p is EnemyHit e) to.Add(new Report { Kind = "enemy", Time = e.Time, Bullet = e.BulletId, Target = e.TargetId });
    }
    public void Miss(Entity target) { }
    public void Damage(Entity target, int amount, int[] effects, bool kill, Shot by, bool pierce) { }
    public void WallSparks(Shot s) { }
    public void CountDamage(Entity target, int amount) { }

    sealed class Frame { public double Time; public char Dir; public byte[] Data; }

    /// <summary>What the server says of other players' gear: how many came into sight, how many of them with all four things they wear, and how often each of these changed while they were in sight.</summary>
    static int others, dressed; static readonly int[] changed = new int[4]; public static bool Gear() { Console.WriteLine($"{(others == 0 || dressed == others ? "PASS" : "FAIL")}  other players' gear is told: {dressed} of {others} came with all four, changed in sight: weapon {changed[0]}, ability {changed[1]}, armour {changed[2]}, ring {changed[3]} times"); return others == 0 || dressed == others; }
    public static void Run(string file, int conn, Library defs) => new Fight().Play(file, conn, defs);

    void Play(string file, int conn, Library defs)
    {
        string name = Path.GetFileNameWithoutExtension(file) + " " + conn;
        var frames = new List<Frame>();
        using (var r = new BinaryReader(System.IO.File.OpenRead(file)))
            while (r.BaseStream.Position < r.BaseStream.Length)
            {
                int c = r.ReadInt32(); double t = r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32());
                if (c == conn) frames.Add(new Frame { Time = t * 1000, Dir = dir, Data = f });
            }
        // the AIR client's clock against the capture's: a Move leaves right after it is stamped, so the smallest gap is the offset
        double offset = double.MaxValue; var path = new List<(int t, float x, float y)>(); var pulls = new List<PlayerShoot>();
        foreach (var f in frames.Where(f => f.Dir == 'C'))
        {
            var w = new WireReader(f.Data, 1, f.Data.Length - 1);
            switch ((PacketId)f.Data[0])
            {
                case PacketId.Move:
                    w.I32(); int t = w.I32(); var at = WorldPos.Read(w); offset = Math.Min(offset, f.Time - t);
                    for (int n = w.I16(); n > 0; n--) path.Add((w.I32(), w.F32(), w.F32()));
                    path.Add((t, at.X, at.Y));
                    for (int n = w.I16(); n > 0; n--)
                        if (w.U8() == (byte)PacketId.PlayerShoot) pulls.Add(new PlayerShoot { Time = w.I32(), BulletId = w.I32(), ContainerType = w.I32(), StartingPos = WorldPos.Read(w), Angle = w.F32(), CameraAngle = w.U8(), MouseX = w.U8(), MouseY = w.U8() });
                        else Note(new EnemyHit { Time = w.I32(), BulletId = w.I32(), TargetId = w.I32() }, theirs);
                    break;
                case PacketId.SquareHit: Note(new SquareHit { Time = w.I32(), BulletId = w.I32(), ObjectId = w.I32() }, theirs); break;
                case PacketId.OtherHit: Note(new OtherHit { Time = w.I32(), BulletId = w.I32(), ObjectId = w.I32(), TargetId = w.I32() }, theirs); break;
                case PacketId.PlayerHit: now = (int)(f.Time - offset); Note(new PlayerHit { BulletId = w.I32(), ObjectId = w.I32() }, theirs); break;
            }
        }
        path.RemoveAll(p => p.x < 0); path.Sort((a, b) => a.t.CompareTo(b.t));

        World world = null; ShotField field = null; Volley volley = null; var bodies = new BodyLibrary(t => defs.Objects.TryGetValue(t, out var d) ? d : null);
        int pull = 0, sameShots = 0, rightPeriod = 0, periods = 0, shotAt = int.MinValue; var bad = new List<string>();
        void Until(int end)
        {
            for (; now < end; now += 7) // about the AIR client's frames; a finer step finds corner touches it skipped
            {
                foreach (var kv in movers)
                {
                    if (!world.Entities.TryGetValue(kv.Key, out var e) || e.Id == world.PlayerId) continue;
                    double k = kv.Value.Span <= 0 ? 1 : Math.Min(1, (now - kv.Value.At) / (double)kv.Value.Span);
                    e.X = (float)(kv.Value.X0 + (kv.Value.X1 - kv.Value.X0) * k); e.Y = (float)(kv.Value.Y0 + (kv.Value.Y1 - kv.Value.Y0) * k);
                }
                Entity me = world.Player; if (me != null) Place(me, path, now);
                field.Update(now, false);
                while (pull < pulls.Count && pulls[pull].Time <= now)
                {
                    PlayerShoot want = pulls[pull++]; if (me == null) continue;
                    BodyDef item = bodies.Get(want.ContainerType);
                    if (shotAt > int.MinValue) { periods++; int need = Volley.Period(me, item); if (want.Time - shotAt >= need) rightPeriod++; else bad.Add($"period {want.Time - shotAt} < {need}"); }
                    shotAt = want.Time;
                    // stand where the AIR client stood: the packet's own start, taken back by the 0.3
                    me.X = (float)(want.StartingPos.X - Math.Cos(want.Angle) * 0.3); me.Y = (float)(want.StartingPos.Y - Math.Sin(want.Angle) * 0.3);
                    var got = volley.Fire(field, me, bodies.Of(me), item, want.Time, want.Angle, false);
                    if (got != null && got.BulletId == want.BulletId && got.ContainerType == want.ContainerType && got.Time == want.Time && got.Angle == want.Angle &&
                        Math.Abs(got.StartingPos.X - want.StartingPos.X) < 0.001 && Math.Abs(got.StartingPos.Y - want.StartingPos.Y) < 0.001) sameShots++;
                    else bad.Add($"shot {want.BulletId}: ours {got?.BulletId}");
                }
            }
        }
        foreach (var f in frames.Where(f => f.Dir == 'S'))
        {
            InPacket p = PacketFactory.Incoming(f.Data[0]); if (p == null) continue;
            p.Read(new WireReader(f.Data, 1, f.Data.Length - 1));
            int at = (int)(f.Time - offset);
            if (p is MapInfo m) { world = new World(m); field = new ShotField(world, bodies, t => defs.Grounds.TryGetValue(t, out var g) ? g : null, this, new GameRandom(m.Seed), new Always()); volley = new Volley(new GameRandom(m.Seed)); now = at; continue; }
            if (world == null) continue;
            Until(at);
            switch (p)
            {
                case CreateSuccess c: world.PlayerId = c.ObjectId; break;
                case Update u:
                    foreach (var t in u.Tiles) world.SetTile(t.X, t.Y, t.Type);
                    foreach (var n in u.NewObjects)
                    {
                        if (world.Entities.ContainsKey(n.Status.ObjectId)) continue;
                        var e = new Entity { Id = n.Status.ObjectId, Type = n.ObjectType, Def = bodies.Get(n.ObjectType)?.Def, X = n.Status.Pos.X, Y = n.Status.Pos.Y };
                        foreach (var v in n.Status.Stats) e.Set(v); world.Add(e); if (e.IsPlayer && e.Id != world.PlayerId) { others++; bool all = true; for (int i = 0; i < 4; i++) all &= e.Has((byte)(StatType.Inventory0 + i)); if (all) dressed++; }
                    }
                    foreach (int id in u.Drops) { world.Remove(id); movers.Remove(id); }
                    break;
                case NewTick t:
                    volley.LastMove = at;
                    foreach (var s in t.Statuses)
                    {
                        if (!world.Entities.TryGetValue(s.ObjectId, out var e)) continue;
                        foreach (var v in s.Stats) { if (e.IsPlayer && e.Id != world.PlayerId && v.Type >= StatType.Inventory0 && v.Type < StatType.Inventory0 + 4 && e.Int(v.Type) != v.Int) changed[v.Type - StatType.Inventory0]++; e.Set(v); }
                        if (e.Id != world.PlayerId) movers[e.Id] = new Mover { X0 = e.X, Y0 = e.Y, X1 = s.Pos.X, Y1 = s.Pos.Y, At = at, Span = t.TickTime };
                    }
                    break;
                case Goto g: if (world.Entities.TryGetValue(g.ObjectId, out var moved)) { moved.X = g.Pos.X; moved.Y = g.Pos.Y; movers.Remove(g.ObjectId); } break;
                case EnemyShoot s:
                    if (world.Entities.TryGetValue(s.OwnerId, out var who) && !who.Dead)
                        for (int i = 0; i < s.NumShots; i++) field.Add(who.Type, s.BulletType, s.OwnerId, s.BulletId + i, s.Angle + s.AngleInc * i, now, s.StartingPos.X, s.StartingPos.Y, s.Damage);
                    break;
                case ServerPlayerShoot s: if (s.OwnerId == world.PlayerId) field.Add(s.ContainerType, 0, s.OwnerId, s.BulletId, s.Angle, now, s.StartingPos.X, s.StartingPos.Y, s.Damage); break;
                case Damage d: field.Struck(d.ObjectId, d.BulletId); if (d.Kill && world.Entities.TryGetValue(d.TargetId, out var dead)) dead.Dead = true; break;
            }
        }
        if (world == null) { Program.Check(name + ": no world", false); return; }
        ours.RemoveAll(r => r.Time > path[path.Count - 1].t); // the AIR client had left by then

        Program.Check(name + ": every PlayerShoot", sameShots == pulls.Count, $"{sameShots} of {pulls.Count}");
        Program.Check(name + ": never faster than our rate of fire", rightPeriod == periods, $"{rightPeriod} of {periods}");
        foreach (string s in bad.Take(5)) Console.WriteLine("      " + s);
        foreach (string kind in new[] { "enemy", "player", "other", "square" })
        {
            var want = theirs.Where(r => r.Kind == kind).ToList(); var got = ours.Where(r => r.Kind == kind).ToList();
            if (want.Count == 0 && got.Count == 0) continue;
            int same = 0; var gaps = new List<int>();
            foreach (var w in want)
            {
                var g = got.FirstOrDefault(r => !r.Used && r.Bullet == w.Bullet && r.Owner == w.Owner && r.Target == w.Target && Math.Abs(r.Time - w.Time) < 150);
                if (g == null) { Console.WriteLine("      missing " + w); continue; }
                g.Used = w.Used = true; same++; gaps.Add(w.Time - g.Time);
            }
            foreach (var g in got.Where(r => !r.Used)) Console.WriteLine("      extra   " + g + " (or one of the AIR client's 2 % misses)");
            gaps.Sort();
            Console.WriteLine($"      {kind}: {same} of {want.Count} the same, {got.Count - same} extra, ms later than ours: {(gaps.Count > 0 ? gaps[0] + " / " + gaps[gaps.Count / 2] + " / " + gaps[gaps.Count - 1] : "-")}");
            // a shot that touches a corner for a few ms is a matter of where the frames fall: up to 10 % either way
            Program.Check($"{name}: {kind} hits as reported", same >= want.Count * 0.9 && got.Count - same <= 1 + want.Count * 0.1);
        }
    }

    static void Place(Entity me, List<(int t, float x, float y)> path, int now)
    {
        int lo = 0, hi = path.Count; while (lo < hi) { int mid = (lo + hi) / 2; if (path[mid].t < now) lo = mid + 1; else hi = mid; }
        if (lo == 0 || lo >= path.Count) return;
        var (a, b) = (path[lo - 1], path[lo]); float k = b.t == a.t ? 1 : (now - a.t) / (float)(b.t - a.t);
        if (Math.Abs(b.x - a.x) + Math.Abs(b.y - a.y) > 5) k = 0; // a teleport
        me.X = a.x + (b.x - a.x) * k; me.Y = a.y + (b.y - a.y) * k;
    }
}
