using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RotfReborn;
using RotfReborn.Combat;
using RotfReborn.Data;
using RotfReborn.Protocol;
using RotfReborn.Session;

static class Program
{
    static int failed;
    public static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }
    static bool Near(double a, double b, double by = 1e-9) => Math.Abs(a - b) <= by;

    static int Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : @"C:\temp\rotf-reborn-port";
        RandomSequence(); Damage(); Paths(); Encodings(); Runes_(); Abilities(); Unlocks(); Walls();
        string data = Path.Combine(FindRepo(), "client", "Assets", "StreamingAssets", "Data");
        var defs = Library.Load(n => System.IO.File.ReadAllBytes(Path.Combine(data, n + ".xml")));
        CapturedAbilities(root, defs);
        Fight.Run(Path.Combine(root, "_local", "capture.frames"), 55050, defs);
        Fight.Run(Path.Combine(root, "_local", "videocapture.frames"), 58730, defs);
        foreach (int c in new[] { 64206, 55037 }) Fight.Run(Path.Combine(root, "_local", "capture.frames"), c, defs);
        foreach (int c in new[] { 58699, 58726, 57707 }) Fight.Run(Path.Combine(root, "_local", "videocapture.frames"), c, defs);
        if (!Fight.Gear()) failed++; Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    static string FindRepo()
    {
        string d = AppContext.BaseDirectory;
        while (d != null && !Directory.Exists(Path.Combine(d, "client", "Assets"))) d = Path.GetDirectoryName(d);
        return d ?? throw new DirectoryNotFoundException("client/Assets");
    }

    static void RandomSequence()
    {
        // Park and Miller's published check: seed 1, the 10000th number is 1043618065
        var r = new GameRandom(1); uint v = 0; for (int i = 0; i < 10000; i++) v = r.NextInt();
        Check("random: 10000th number", v == 1043618065, v.ToString());
        r = new GameRandom(99); r.NextIntRange(5, 5); r.RollChance(0); r.RollChance(100);
        Check("random: sure results draw nothing", r.Seed == 99);
        r.RollAlways(0); Check("random: evasion always draws", r.Seed != 99);
    }

    static void Damage()
    {
        Check("defence", CombatMath.DamageWithDefense(100, 30, false, 0) == 70);
        Check("a tenth always gets through", CombatMath.DamageWithDefense(105, 500, false, 0) == 10);
        Check("pierce", CombatMath.DamageWithDefense(100, 30, true, 0) == 100 && CombatMath.DamageWithDefense(100, 30, false, Cond.ArmorBroken) == 100);
        Check("armored", CombatMath.DamageWithDefense(100, 31, false, Cond.Armored) == 54);
        Check("exposed", CombatMath.DamageWithDefense(100, 30, true, Cond.Exposed) == 120);
        Check("invulnerable", CombatMath.DamageWithDefense(100, 0, false, Cond.Invulnerable) == 0);
        Check("petrified and cursed", CombatMath.DamageWithDefense(99, 0, false, Cond.Petrified | Cond.Cursed) == 111);
        Check("weak", CombatMath.AttackMultiplier(75, 0, Cond.Weak, false) == 0.5 && CombatMath.AttackMultiplier(75, 0, Cond.Weak, true) == 2);
        Check("damaging", CombatMath.AttackMultiplier(75, 0, Cond.Damaging, false) == 2.5);
        Check("attack period, dexterity 15 and 53", CombatMath.AttackPeriod(CombatMath.AttackFrequency(15, 0, 0), 1) == 357 && CombatMath.AttackPeriod(CombatMath.AttackFrequency(53, 0, 0), 1) == 164);
        Check("dazed", CombatMath.AttackPeriod(CombatMath.AttackFrequency(75, 50, Cond.Dazed), 1) == 666);
        Check("health colours", CombatMath.HealthColor(100) == 0x00FF00 && CombatMath.HealthColor(50) == 0xFFFF00 && CombatMath.HealthColor(0) == 0xFF0500, CombatMath.HealthColor(0).ToString("X"));
    }

    static ProjectileDef Shot(string xml) => DefReader.Projectile(XElement.Parse("<Projectile><LifetimeMS>1000</LifetimeMS><Speed>100</Speed>" + xml + "</Projectile>"));
    static (double x, double y) At(ProjectileDef p, int age, int id = 0, double angle = 0, double mul = 1) { p.PositionAt(age, 0, 0, angle, id, mul, out double x, out double y); return (x, y); }

    static void Paths()
    {
        var p = At(Shot(""), 500); Check("straight", Near(p.x, 5) && Near(p.y, 0));
        p = At(Shot(""), 500, 0, 0, 1.25); Check("inspired is faster", Near(p.x, 6.25));
        p = At(Shot("<Boomerang/>"), 750); Check("boomerang comes back", Near(p.x, 2.5));
        p = At(Shot("<Boomerang/>"), 1000); Check("boomerang ends where it began", Near(p.x, 0));
        p = At(Shot("<Amplitude>1</Amplitude>"), 250, 0); var q = At(Shot("<Amplitude>1</Amplitude>"), 250, 1);
        Check("amplitude: even and odd ids mirror", Near(p.y, 1) && Near(q.y, -1), $"{p} {q}");
        p = At(Shot("<Parametric/>"), 125, 1); Check("parametric", Near(p.x, 3 * Math.Sin(Math.PI / 4)) && Near(p.y, 3), p.ToString());
        p = At(Shot("<Wavy/>"), 100, 0); double a = Math.PI / 64 * Math.Sin(0.6 * Math.PI); Check("wavy", Near(p.x, Math.Cos(a)) && Near(p.y, Math.Sin(a)));
        p = At(Shot("<Easing>quadIn</Easing>"), 500); Check("easing", Near(p.x, 2.5));
        bool ends = true; for (int e = 0; e <= 12; e++) ends &= Near(ProjectileDef.Ease(e, 0), 0) && Near(ProjectileDef.Ease(e, 1), 1);
        Check("every easing runs 0 to 1", ends);
        p = At(Shot("<SpeedProfile><Point t=\"0\" m=\"0\"/><Point t=\"1\" m=\"2\"/></SpeedProfile>"), 500); Check("speed profile", Near(p.x, 2.5), p.ToString());
        p = At(Shot("<SpeedProfile><Point t=\"0.5\" m=\"1\"/></SpeedProfile>"), 700); Check("speed profile fills its ends", Near(p.x, 7), p.ToString());
    }

    static void Encodings()
    {
        Check("camera byte", CombatMath.EncodeAngle(0) == 0 && CombatMath.EncodeAngle(-Math.PI / 4) == 223 && CombatMath.EncodeAngle(double.NaN) == 0);
        Check("mouse byte", CombatMath.EncodeMouse(0, 400) == 128 && CombatMath.EncodeMouse(-900, 400) == 0 && CombatMath.EncodeMouse(900, 300) == 255);
        Check("angle bound", Near(CombatMath.BoundToPi(5.5), 5.5 - 2 * Math.PI) && Near(CombatMath.BoundToPi(-10), -10 + 4 * Math.PI));
        Check("condition names", ConditionNames.Name(27) == "Armor Broken" && ConditionNames.Bit(48) == 65536 && ConditionNames.Bit(59) == 134217728 && ConditionNames.Name(35) == "Paralyzed Immune");
    }

    static void Runes_()
    {
        var r = Runes.Parse("12,0,2,9"); Check("runes", r.BloodPact && r.Onslaught && r.NarrowSighted && !r.Perfectionist && !r.PotHead);
        Check("perfectionist", CombatMath.RuneMultiplier(false, false, true, 100, 100) == 1.35 && CombatMath.RuneMultiplier(false, false, true, 69, 100) == 0.7 && CombatMath.RuneMultiplier(true, true, true, 1, 100) == 1.4);
    }

    static ObjectDef Def(int type, string xml, bool enemy = false, bool player = false, bool still = false) =>
        DefReader.Object(XElement.Parse($"<Object type='{type}' id='{type}'>{(enemy ? "<Enemy/>" : "")}{(player ? "<Player/>" : "")}{(still ? "<Static/><OccupySquare/>" : "")}{xml}</Object>"));
    static void Stat(Entity e, byte stat, int v) => e.Set(new StatValue { Type = stat, Int = v });

    static void Abilities()
    {
        var item = new BodyDef(Def(9, "<Usable/><MpCost>50</MpCost><Cooldown>0.2</Cooldown><Activate>Teleport</Activate>")); var two = new BodyDef(Def(9, "<Usable/><MultiPhase/><MpCost>50</MpCost>"));
        var gun = new BodyDef(Def(9, "<Usable/><Activate>Shoot</Activate>"));
        var me = new Entity { Id = 7 }; Stat(me, StatType.Mp, 60); Stat(me, StatType.Hp, 100); Stat(me, StatType.MaxHp, 100);
        var a = new Ability(); (double, double)? spot = (3.5, 4.5);
        Ability.Answer Go(BodyDef i, int now, bool start = true, bool stand = true, Runes r = default, (double, double)? at = null) => a.Use(me, null, i, r, now, 10, 0, at ?? spot, 0.5, start, (x, y) => stand);
        var u = Go(item, 1000);
        Check("ability: used", u.Used && u.Packet.Slot.SlotId == 1 && u.Packet.Slot.ObjectId == 7 && u.Packet.UsePos.X == 3.5f && u.Packet.UseType == 1 && u.Packet.Angle == 0.5f && !u.Shoots);
        Check("ability: ready again at", a.NextUse == 1200, a.NextUse.ToString());
        Check("ability: cooling down", Go(item, 1199).Sound == "error" && Go(item, 1200).Used);
        Check("ability: no way to stand there", Go(item, 5000, stand: false).Sound == "error");
        Check("ability: off the map", a.Use(me, null, item, default, 5000, 0, 0, null, 0, true, (x, y) => true).Sound == "error");
        Check("ability: letting go sends only for two phases", Go(item, 5000, false).Packet == null && Go(item, 5000, false).Used && Go(two, 5000, false).Packet.UseType == 2);
        Stat(me, StatType.Mp, 49); Check("ability: no mana", Go(item, 5000).Sound == "no_mana");
        var pact = Runes.Parse("12"); Check("ability: blood pact pays with health", Go(item, 5000, r: pact).Used);
        Stat(me, StatType.Hp, 19); Check("ability: blood pact stops at a fifth", !Go(item, 9000, r: pact).Used && Go(two, 9000, r: pact).Used);
        Stat(me, StatType.Condition2, 65536); Check("ability: silenced", !Go(gun, 20000).Used); Stat(me, StatType.Condition2, 0);
        Stat(me, StatType.Condition, 64); var s = Go(gun, 20000); Check("ability: stunned shots are lost with the cooldown", !s.Used && Go(gun, 20400).Sound == "error");
        Stat(me, StatType.Condition, 0); Check("ability: shoots here", Go(gun, 20500).Shoots);
    }

    static void Unlocks()
    {
        ObjectDef C(int t, string x) => Def(t, x, player: true);
        var classes = new[] { C(1, ""), C(2, "<UnlockLevel level='5'>One</UnlockLevel>"), C(3, "<UnlockLevel level='20'>One</UnlockLevel><UnlockLevel level='20'>Two</UnlockLevel>") };
        int Type(string n) => n == "One" ? 1 : 2;
        XElement List(int one, int two) => XElement.Parse($"<Chars><Account><Stats><ClassStats objectType='0x1'><BestLevel>{one}</BestLevel></ClassStats><ClassStats objectType='0x2'><BestLevel>{two}</BestLevel></ClassStats></Stats></Account></Chars>");
        Check("class unlocked", ClassUnlocks.Any(classes, Type, List(4, 0), 1, 5) && !ClassUnlocks.Any(classes, Type, List(4, 0), 1, 4) && !ClassUnlocks.Any(classes, Type, List(5, 0), 1, 5));
        Check("class that needs two others", !ClassUnlocks.Any(classes, Type, List(19, 3), 1, 20) && ClassUnlocks.Any(classes, Type, List(19, 20), 1, 20));
    }

    sealed class Log : ICombatEvents
    {
        public readonly List<string> Lines = new List<string>();
        public void Send(OutPacket p) => Lines.Add("send " + p.Id); public void Queue(OutPacket p) => Lines.Add("queue " + p.Id);
        public void Miss(Entity target) => Lines.Add("miss " + target.Id); public void WallSparks(Shot s) => Lines.Add("sparks");
        public void Damage(Entity target, int amount, int[] effects, bool kill, Shot by, bool pierce) => Lines.Add($"damage {target.Id} {amount}"); public void CountDamage(Entity target, int amount) => Lines.Add("count " + amount);
        public string Take() { string s = string.Join(", ", Lines); Lines.Clear(); return s; }
    }
    sealed class Never : Random { public override double NextDouble() => 0.5; }

    /// <summary>A small room: who reports what when a shot meets a wall, an enemy, several enemies, an ally.</summary>
    static void Walls()
    {
        const string shot = "<Projectile id='0'><LifetimeMS>1000</LifetimeMS><Speed>100</Speed><MinDamage>10</MinDamage><MaxDamage>10</MaxDamage>";
        var defs = new Dictionary<int, ObjectDef>
        {
            [1] = Def(1, "", player: true), [2] = Def(2, shot + "</Projectile><Defense>3</Defense><Quest/>", enemy: true), [3] = Def(3, "", still: true), [4] = Def(4, shot + "</Projectile>"),
            [5] = Def(5, shot + "<MultiHit/><PassesCover/></Projectile>"), [6] = Def(6, shot + "<MultiHit/><Boomerang/></Projectile>"),
        };
        var log = new Log(); World w = null; ShotField f = null;
        void Room(params (int id, int type, float x, float y)[] who)
        {
            w = new World(new MapInfo { Width = 20, Height = 20, Name = "", DisplayName = "", Music = "" }) { PlayerId = 100 }; for (int i = 0; i < 400; i++) if (i % 20 != 19) w.SetTile(i % 20, i / 20, 1);
            f = new ShotField(w, new BodyLibrary(t => defs[t]), t => null, log, new GameRandom(5), new Never()); log.Lines.Clear();
            foreach (var (id, type, x, y) in who) w.Add(new Entity { Id = id, Type = type, Def = defs[type], X = x, Y = y });
        }
        string Fly(int type, int owner, double x, double y, int until = 1000) { f.Add(type, 0, owner, 1, 0, 0, x, y, 10); for (int t = 0; t <= until; t += 10) f.Update(t, false); return log.Take(); }

        Room((100, 1, 2.5f, 2.5f), (3, 3, 5.5f, 2.5f)); Check("own shot at a wall", Fly(4, 100, 2.5, 2.5) == "sparks" && f.Shots.Count == 0);
        Room((100, 1, 2.5f, 9.5f), (3, 3, 5.5f, 2.5f), (2, 2, 2.5f, 2.5f)); Check("enemy shot at a wall", Fly(2, 2, 2.5, 2.5) == "send OtherHit");
        Room((100, 1, 2.5f, 9.5f), (3, 3, 5.5f, 2.5f)); Check("cover passed", Fly(5, 100, 2.5, 2.5) == "" && f.Shots.Count == 1);
        Room((100, 1, 2.5f, 9.5f)); Check("enemy shot over unknown ground", Fly(2, 2, 15.5, 2.5) == "send SquareHit");
        Room((100, 1, 5.5f, 2.5f)); string mine = Fly(2, 2, 2.5, 2.5); Check("enemy shot at us", mine == "damage 100 10, send PlayerHit", mine);
        Room((100, 1, 5.5f, 9.5f), (8, 1, 5.5f, 2.5f)); Check("enemy shot at an ally", Fly(2, 2, 2.5, 2.5) == "send OtherHit");
        Room((100, 1, 5.5f, 2.5f)); Stat(w.Player, StatType.Condition, 8388608); Check("invincible: passes through", Fly(2, 2, 2.5, 2.5, 600) == "");
        Room((100, 1, 2.5f, 2.5f), (20, 2, 5.5f, 2.5f), (21, 2, 7.5f, 2.5f)); string one = Fly(4, 100, 2.5, 2.5); Check("own shot stops at the first enemy", one == "queue EnemyHit, damage 20 7, count 7", one);
        Room((100, 1, 2.5f, 2.5f), (20, 2, 5.5f, 2.5f), (21, 2, 7.5f, 2.5f)); Check("multi hit: each enemy once", Fly(5, 100, 2.5, 2.5).Split("EnemyHit").Length - 1 == 2);
        Room((100, 1, 2.5f, 2.5f), (20, 2, 5.5f, 2.5f)); Check("boomerang: once each way", Fly(6, 100, 2.5, 2.5).Split("EnemyHit").Length - 1 == 2);
        Room((100, 1, 2.5f, 9.5f), (20, 2, 5.5f, 2.5f)); Check("an ally's shot reports nothing", Fly(4, 77, 2.5, 2.5) == "" && f.Shots.Count == 0);
        Room((100, 1, 2.5f, 9.5f)); f.Add(4, 0, 100, 1, 0, 0, 2, 2, 5); f.Add(4, 0, 100, 1, 0, 0, 2, 2, 5); Check("the server took a shot away", f.Struck(100, 1) != null && f.Shots.Count == 1 && f.Struck(100, 1) == null);
    }

    /// <summary>Every UseItem of the ability slot in both captures: ours must be the same bytes.</summary>
    static void CapturedAbilities(string root, Library defs)
    {
        int all = 0, same = 0;
        foreach (string file in new[] { "capture.frames", "videocapture.frames" })
            using (var r = new BinaryReader(System.IO.File.OpenRead(Path.Combine(root, "_local", file))))
                while (r.BaseStream.Position < r.BaseStream.Length)
                {
                    r.ReadInt32(); r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32());
                    if (dir != 'C' || f[0] != (byte)PacketId.UseItem) continue;
                    var w = new WireReader(f, 1, f.Length - 1); int time = w.I32(); var slot = SlotObject.Read(w); var pos = WorldPos.Read(w); int type = w.U8(); float angle = w.F32();
                    if (slot.SlotId != 1) continue;
                    var me = new Entity { Id = slot.ObjectId }; Stat(me, StatType.Mp, 1000); all++;
                    var u = new Ability().Use(me, null, new BodyDef(defs.Objects[slot.ObjectType]), default, time, Math.Cos(angle), Math.Sin(angle), (Math.Floor(pos.X) + 0.5, Math.Floor(pos.Y) + 0.5), 0, type == 1, (x, y) => true);
                    if (u.Packet == null) { Console.WriteLine("      nothing sent for " + slot.ObjectType); continue; }
                    u.Packet.Angle = Math.Abs(CombatMath.BoundToPi(u.Packet.Angle - angle)) < 1e-5 ? angle : u.Packet.Angle; // the mouse is not in the packet, only the whole angle
                    var o = new WireWriter(); o.U8((byte)PacketId.UseItem); u.Packet.Write(o); if (o.ToArray().SequenceEqual(f)) same++;
                }
        Check("captured abilities", all > 0 && same == all, $"{same} of {all}");
    }
}
