using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using RotfReborn.Combat;
using RotfReborn.Protocol;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Development only: "-offline port -theatre scene folder" plays a living scene for people who judge the game; "-first" through our own eyes. This class is the server of a made-up world: it
    /// says everything with the packets a server would send (MapInfo, Update, NewTick, EnemyShoot, AllyShoot, Damage, ShowEffect...), so the session, movement, combat, sounds and pictures are the
    /// game's own. Our own character walks, shoots and uses his ability through the same calls the keys make. Nothing goes out: there is no connection. docs/THEATRE.md says how to add a scene.
    /// Switches: "-cast Name,Name" other enemies for the scene, "-gear Knight=Sword;Shield;Armour;Ring|..." other gear, "-noclip" stills only, "-boss Name".
    /// </summary>
    [GameSystem(45)] // after keys and view, before movement
    public sealed partial class Theatre : GameSystem
    {
        private const int TickMs = 200; private const float CX = 60.5f, CY = 60.5f; // the middle of every stage; "ahead" is north, up on the picture
        private static readonly string[] args = Environment.GetCommandLineArgs();
        private static readonly bool free = Array.IndexOf(Environment.GetCommandLineArgs(), "-fps") >= 0; private readonly List<float> paces = new List<float>();
        private static string Arg(string name, string none = null) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : none; }
        internal static Theatre Now; internal bool Playing { get; private set; }

        private string scene, folder; private bool on, eyes, built, ended; private int nextId = 1000, tickId, nextTick, startedAt, readySince, builtAt, quitAt; private System.Random dice = new System.Random(7);
        private IGameData data; private IOptions options; private WorldViewSystem view; private CombatSystem combat; private Controls.MovementSystem movement;
        private readonly Dictionary<int, BodyDef> bodies = new Dictionary<int, BodyDef>(); private BodyDef Body(int type) { if (!bodies.TryGetValue(type, out var b)) { var d = data.Object(type); bodies[type] = b = d == null ? null : new BodyDef(d); } return b; }

        public override void Start()
        {
            int at = Array.IndexOf(args, "-theatre"); if (at < 0 || at + 2 >= args.Length || Array.IndexOf(args, "-offline") < 0) return;
            scene = args[at + 1]; folder = args[at + 2]; Directory.CreateDirectory(folder); eyes = Array.IndexOf(args, "-first") >= 0; on = true; Now = this;
            data = Ctx.Get<IGameData>(); options = Ctx.Get<IOptions>(); view = (WorldViewSystem)Ctx.Get<IWorldView>(); combat = (CombatSystem)Ctx.Get<ICombat>(); movement = (Controls.MovementSystem)Ctx.Get<IMovement>();
        }

        // ---- the cast

        internal sealed class Strike { public int Bullet, N = 1, Every = 1000, Next; public float Gap, Turn, Spin; public int Bursts, Pause; internal int Shot; public bool Straight; }
        internal sealed class Actor
        {
            public int Id; public ObjectDef Def; public Entity E; public string Name; public float X, Y, Speed = 3, Range = 6, Near = 1.4f, Tall = 1; public bool Hero, Ally, Foe, Still, Peace, Mortal, Gone, Shown, Bold = true;
            public List<Vector2> Way = new List<Vector2>(); public bool Loop; public Actor Target; public Strike[] Strikes = new Strike[0]; public int NextShot, NextUse = int.MaxValue, UseEvery = 4000, Bullet = 1, ShownHp, Potions = 3, DrinkAt; public float Side = 1; public int TurnAt, WaitUntil;
            public List<StatValue> News = new List<StatValue>(); public float Tough = 1; /* what a shot takes of it */ public string[] Loot; public string Bag; public bool Moved; public Vector2 Home; public float Leash = 4;
            public Dictionary<int, int> Ills = new Dictionary<int, int>(); // condition number, until when
        }
        private readonly List<Actor> cast = new List<Actor>(); private readonly Dictionary<int, Actor> byId = new Dictionary<int, Actor>(); private Actor hero;
        private readonly HashSet<int> solid = new HashSet<int>();

        private ObjectDef Def(string name) { var d = data.Object(name); if (d == null) Debug.LogWarning("theatre: nobody is called " + name); return d; }
        private int ItemType(string name) => string.IsNullOrEmpty(name) ? -1 : Def(name)?.Type ?? -1;
        private static StatValue Stat(byte type, int value) => new StatValue { Type = type, Int = value };
        private static StatValue Words(byte type, string value) => new StatValue { Type = type, Text = value };

        /// <summary>Somebody of ours, x east and y south of the middle of the stage. gear: "weapon;ability;armour;ring" by the exact names of the items.</summary>
        private Actor Person(string job, string name, float x, float y, string gear, string skin = null, int stars = 30, int tex1 = 0, int tex2 = 0)
        {
            var d = Def(job); string other = Arg("-gear"); if (other != null) foreach (var part in other.Split('|')) if (part.StartsWith(job + "=")) gear = part.Substring(job.Length + 1);
            var a = new Actor { Id = nextId += 7, Def = d, Name = name, X = CX + x, Y = CY + y, Ally = true, Speed = 4.4f, Home = new Vector2(CX + x, CY + y) }; int hp = 820; a.ShownHp = hp;
            var n = a.News; n.Add(Stat(StatType.MaxHp, hp)); n.Add(Stat(StatType.Hp, hp)); n.Add(Stat(StatType.MaxMp, 385)); n.Add(Stat(StatType.Mp, 385)); n.Add(Stat(StatType.Level, 20)); n.Add(Words(StatType.Name, name)); n.Add(Stat(StatType.NumStars, stars)); n.Add(Stat(StatType.NameChosen, 1));
            n.Add(Stat(StatType.Attack, 55)); n.Add(Stat(StatType.Defense, d.SlotTypes != null && d.SlotTypes.Length > 2 ? d.SlotTypes[2] == 7 ? 72 : d.SlotTypes[2] == 6 ? 52 : 42 : 40)); /* what such gear gives a grown one: heavy, leather, robe */ n.Add(Stat(StatType.Speed, 30)); n.Add(Stat(StatType.Dexterity, 48)); n.Add(Stat(StatType.Vitality, 40)); n.Add(Stat(StatType.Wisdom, 50)); n.Add(Stat(StatType.Size, 100)); n.Add(Stat(StatType.Condition, 0)); n.Add(Stat(StatType.AccountId, a.Id)); n.Add(Stat(StatType.Exp, 20000)); n.Add(Stat(StatType.Fame, 900));
            var g = gear.Split(';'); for (int i = 0; i < 12; i++) n.Add(Stat((byte)(StatType.Inventory0 + i), i < g.Length ? ItemType(g[i].Trim()) : -1));
            if (skin != null) { var s = data.Skins.FirstOrDefault(k => k.Name == skin && k.ClassType == d.Type); if (s != null) n.Add(Stat(StatType.Texture, s.Type)); else Debug.LogWarning("theatre: no skin " + skin); } if (tex1 != 0) n.Add(Stat(StatType.Tex1, tex1)); if (tex2 != 0) n.Add(Stat(StatType.Tex2, tex2));
            var w = Body(ItemType(g[0].Trim())); if (w != null && w.Def.Projectiles.TryGetValue(0, out var p)) { float far = p.Speed / 10000f * p.Lifetime; a.Range = far * 0.86f; a.Near = far * (far < 5 ? 0.42f : 0.55f); }
            return Join(a);
        }

        private Actor Hero(string job, string name, float x, float y, string gear, string skin = null)
        {
            var a = Person(job, name, x, y, gear, skin); a.Hero = true; a.Potions = 6; hero = a; var n = a.News; n.Add(Stat(StatType.HealthPotionStack, 6)); n.Add(Stat(StatType.MagicPotionStack, 6)); n.Add(Stat(StatType.CurrFame, 1204)); n.Add(Stat(StatType.NextClassQuestFame, 2000)); n.Add(Stat(StatType.Credits, 1450)); n.Add(Stat(StatType.MaxHpBoost, 100)); n.Add(Stat(StatType.MaxMpBoost, 60)); n.Add(Stat(StatType.DefenseBoost, 8));
            var bag = new[] { "Potion of Defense", "Potion of Attack", "Ring of Unbound Attack", "Potion of Speed" }; for (int i = 0; i < bag.Length; i++) { int t = ItemType(bag[i]); if (t >= 0) n.Add(Stat((byte)(StatType.Inventory4 + i), t)); } return a;
        }

        /// <summary>An enemy. hp: how much it can take, 0: what the data says. Strikes: how it attacks, see S.</summary>
        private Actor Enemy(string name, float x, float y, int hp, params Strike[] strikes)
        {
            var d = Def(name); if (d == null) return null; if (hp <= 0) hp = d.MaxHitPoints; var a = new Actor { Id = nextId += 7, Def = d, Name = name, X = CX + x, Y = CY + y, Foe = true, Speed = 2.6f, Strikes = strikes, ShownHp = hp, Home = new Vector2(CX + x, CY + y), Side = nextId % 2 == 0 ? 1 : -1, Mortal = true };
            if (strikes.Length > 0) { a.Range = strikes.Max(s => d.Projectiles.TryGetValue(s.Bullet, out var p) ? p.Speed / 10000f * p.Lifetime * 0.85f : 1); a.Range = Mathf.Min(a.Range, 5.2f); a.Near = Mathf.Min(3.3f, a.Range * 0.6f); }
            a.News.Add(Stat(StatType.MaxHp, hp)); a.News.Add(Stat(StatType.Hp, hp)); a.News.Add(Stat(StatType.Defense, Math.Min(d.Defense, 45))); a.News.Add(Stat(StatType.Condition, 0)); a.News.Add(Stat(StatType.Size, d.RollSize())); return Join(a);
        }
        /// <summary>n shots gap degrees apart, every so many milliseconds; spin turns each volley a little further, straight ignores where the enemy stands.</summary>
        private static Strike S(int bullet, int n, float gap, int every, int first = 600, float spin = 0, float turn = 0) => new Strike { Bullet = bullet, N = n, Gap = gap, Every = every, Next = first, Spin = spin, Turn = turn, Straight = spin != 0 };
        private Actor Join(Actor a) { cast.Add(a); byId[a.Id] = a; return a; }

        private readonly List<NewObject> coming = new List<NewObject>(); private readonly List<int> going = new List<int>(); private readonly List<GroundTile> ground = new List<GroundTile>();
        /// <summary>It comes into sight: the next Update brings it.</summary>
        private void Enter(Actor a) { if (a == null || a.Shown) return; a.Shown = true; a.Gone = false; coming.Add(new NewObject { ObjectType = a.Def.Type, Status = new ObjectStatus { ObjectId = a.Id, Pos = new WorldPos(a.X, a.Y), Stats = a.News.ToArray() } }); a.News.Clear(); }
        private void Leave(Actor a) { if (a == null || !a.Shown) return; a.Shown = false; a.Gone = true; going.Add(a.Id); }
        private int Thing(string name, float x, float y, params StatValue[] stats)
        {
            var d = Def(name); if (d == null) return -1; int id = nextId += 7; coming.Add(new NewObject { ObjectType = d.Type, Status = new ObjectStatus { ObjectId = id, Pos = new WorldPos(x, y), Stats = stats } });
            if (d.OccupySquare || d.FullOccupy || d.EnemyOccupySquare) solid.Add((int)y * 400 + (int)x); return id;
        }
        private int Tile(string name) { var g = data.Ground(name); if (g == null) { Debug.LogWarning("theatre: no ground " + name); return 255; } return g.Type; }
        private void Lay(int x, int y, int type) { if (x < 0 || y < 0 || x > 119 || y > 119) return; ground.Add(new GroundTile { X = (short)x, Y = (short)y, Type = type }); }

        /// <summary>What a server would say at once: ground, newcomers, who is gone.</summary>
        private void Say()
        {
            if (ground.Count + coming.Count + going.Count == 0) return; Ctx.Packets.Raise(new Update { Tiles = ground.ToArray(), NewObjects = coming.ToArray(), Drops = going.ToArray() }); ground.Clear(); coming.Clear(); going.Clear();
            foreach (var a in cast) if (a.Shown) Ctx.World.Entities.TryGetValue(a.Id, out a.E);
        }

        // ---- the frame

        private readonly List<(float at, Action act)> cues = new List<(float, Action)>(); private readonly Queue<(float at, string name)> stills = new Queue<(float, string)>(); private float length = 14, clipFrom = 0, clipFor = 14; private bool rolling;
        private void At(float seconds, Action act) => cues.Add((seconds, act));
        /// <summary>Pictures at these moments; the clip runs from the start to the end unless Clip says otherwise.</summary>
        private void Stills(params float[] at) { foreach (float t in at) stills.Enqueue((t, "t" + t.ToString("00.00", CultureInfo.InvariantCulture))); }
        private float T => (Ctx.Now - startedAt) / 1000f;

        public override void Tick(int now, int dt)
        {
            if (!on) return; if (quitAt > 0) { if (now > quitAt && !ClipRecorder.ThBusy) { on = false; Application.Quit(); } return; }
            if (!built) { if (now > 1500 && data.Ready && Ctx.Screen != Screen.Loading) try { Build(now); } catch (Exception e) { Debug.LogException(e); quitAt = now + 500; } return; }
            if (!died) Ctx.Screen = Screen.Game; if (hero.E == null || Ctx.World.Player == null && !died) return;
            Clock(now); Look(dt); if (!Playing) { Warm(now); return; }
            for (int i = 0; i < cues.Count; i++) if (cues[i].at <= T) { var c = cues[i]; cues.RemoveAt(i--); try { c.act(); } catch (Exception e) { Debug.LogException(e); } }
            foreach (var a in cast) if (a.Shown && !Dead(a)) { if (a.Foe) Fight(a, now); else if (a.Ally && !a.Hero) Help(a, now); } if (!Dead(hero)) Lead(now, dt); for (int i = 0; i < later.Count; i++) if (later[i].at <= now) { var l = later[i]; later.RemoveAt(i--); l.act(); }
            Note();
            if (free && !ended && T > 2) { float ms = Time.unscaledDeltaTime * 1000; paces.Add(ms); } // -fps: how fast it is drawn, from its second second on
            if (!ended && T > length) { if (free && paces.Count > 9) { paces.Sort(); float sum = 0; foreach (float q in paces) sum += q; Debug.Log($"theatre: {scene} at {1000 * paces.Count / sum:F0} fps, half of the frames under {paces[paces.Count / 2]:F1} ms, one in a hundred over {paces[paces.Count * 99 / 100]:F1}, the longest {paces[paces.Count - 1]:F0}"); } ended = true; quitAt = now + 1200; Debug.Log($"theatre: {scene} is over, {Mathf.RoundToInt(length * 15)} frames due"); }
        }
        private readonly List<(int at, Action act)> later = new List<(int, Action)>(); private void After(int ms, Action act) => later.Add((Ctx.Now + ms, act));
        private static bool Dead(Actor a) => a == null || a.E == null || a.E.Dead || a.Gone;

        /// <summary>The world stands, everybody who will ever appear is in sight, and we wait until each has his model. Then they go to their places and the curtain opens.</summary>
        private void Warm(int now)
        {
            int asked = Asked(); bool waiting = asked > 0; string s = view.FigureStats ?? "";
            if (waiting) readySince = now; if (curtainAt == 0 && (now - readySince < 4000 || now - builtAt < 9000) && now - builtAt < 110000) return; if (curtainAt == 0) Debug.Log($"theatre: ready after {(now - builtAt) / 1000f:F1} s; {s}");
            if (curtainAt == 0)
            {
                foreach (var a in cast) if (a.Shown && !a.Hero && opening.TryGetValue(a.Id, out var o)) { a.X = o.x; a.Y = o.y; if (o.shown) Ctx.Packets.Raise(new Goto { ObjectId = a.Id, Pos = new WorldPos(o.x, o.y) }); else { Leave(a); a.Gone = false; } } foreach (int id in props) going.Add(id); Say();
                foreach (var a in cast) if (!a.Shown) { a.News.Clear(); a.News.AddRange(kept[a.Id]); }
                curtainAt = now + 1500; return;
            }
            if (now < curtainAt) return; Playing = true; startedAt = now; foreach (var a in cast) { foreach (var k in a.Strikes) k.Next += now; if (a.NextUse != int.MaxValue) a.NextUse += now; a.NextShot += now; }
            try { using (var me = System.Diagnostics.Process.GetCurrentProcess()) me.PriorityClass = System.Diagnostics.ProcessPriorityClass.AboveNormal; } catch (Exception) { } // for these seconds only: work in the background must not tear holes into the clip
            if (Array.IndexOf(args, "-noclip") < 0) { ClipRecorder.ThRoll(Path.Combine(folder, "clip"), length, 15, 1920); rolling = true; }
        }
        /// <summary>How many models somebody in sight still waits for; what is only made ahead for the disk does not count.</summary>
        private int Asked()
        {
            const BindingFlags any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; var stock = typeof(WorldObjects).GetField("stock", any)?.GetValue(view.Objects); if (!(stock?.GetType().GetField("wanted", any)?.GetValue(stock) is System.Collections.ICollection wanted)) return 0;
            int n = 0; lock (wanted) foreach (object o in wanted) { var entry = o.GetType().GetField("Item2").GetValue(o); if (entry.GetType().GetField("Near", any)?.GetValue(entry) is float near && near < 1e5f) n++; } return n;
        }
        private int curtainAt; private bool died; private readonly Dictionary<int, (float x, float y, bool shown)> opening = new Dictionary<int, (float, float, bool)>(); private readonly Dictionary<int, StatValue[]> kept = new Dictionary<int, StatValue[]>(); private readonly List<int> props = new List<int>();

        private void Build(int now)
        {
            built = true; builtAt = readySince = now; options.Set("viewMode", int.TryParse(Arg("-view", ""), out int flat) ? flat : eyes ? 3 : 2); /* -view 0 or 1: the flat views */ options.Set("showTips", false); for (int o = 0; o + 2 < args.Length; o++) if (args[o] == "-set") options.Set(args[o + 1], float.Parse(args[o + 2], CultureInfo.InvariantCulture)); /* any option */ QualitySettings.vSyncCount = 0; Application.targetFrameRate = free ? -1 : 60; var play = Scenes().FirstOrDefault(s => s.name == scene).play; if (play == null) { Debug.LogError("theatre: no scene " + scene + "; there are " + string.Join(", ", Scenes().Select(s => s.name))); quitAt = now + 100; return; }
            play(); if (hero == null) throw new InvalidOperationException("a scene needs a Hero");
            Ctx.Packets.Raise(new MapInfo { Width = 120, Height = 120, Name = mapName, DisplayName = mapTitle, Seed = 1234567, Background = 2, Music = "", ShowDisplays = true }); Ctx.Packets.Raise(new CreateSuccess { ObjectId = hero.Id, CharId = 1 });
            view.CameraAngle = 0; aim = -Mathf.PI / 2; options.Set("cameraAngle", 0f); options.Set("mscale", zoom); foreach (var a in cast) kept[a.Id] = a.News.ToArray();
            // the wardrobe: whoever comes later stands in sight until his model is there
            int k = 0; foreach (var a in cast.ToArray()) { bool shown = !hidden.Contains(a); if (!a.Hero) opening[a.Id] = (a.X, a.Y, shown); if (!shown) { a.X = hero.X + (k % 7 - 3) * 1.6f; a.Y = hero.Y - 2.5f - k / 7 * 1.7f; k++; } Enter(a); }
            foreach (string p in new[] { "Loot Bag 6", "Loot Bag 4", "Gravestone 3" }) props.Add(Thing(p, hero.X + 1.5f + props.Count * 0.7f, hero.Y - 1.6f)); Say(); solid.RemoveWhere(q => q == (int)(hero.Y - 1.6f) * 400 + (int)(hero.X + 1.5f));
        }
        private readonly HashSet<Actor> hidden = new HashSet<Actor>(); private float zoom = 1.3f; private string mapName = "Realm", mapTitle = "Realm";
        /// <summary>It is not there when the curtain opens; a cue says Enter.</summary>
        private Actor Later(Actor a) { if (a != null) hidden.Add(a); return a; }

        // ---- the server's clock: 200 ms, as the real one's

        private void Clock(int now)
        {
            if (now < nextTick) return; nextTick = now - nextTick > 400 ? now + TickMs : nextTick + TickMs; tickId++; var news = new List<ObjectStatus>();
            foreach (var a in cast)
            {
                if (!a.Shown || a.E == null) continue; if (a.Hero) { a.X = a.E.X; a.Y = a.E.Y; } else if (Playing && !a.E.Dead) Walk(a, now); int left = combat.HpLeft(a.E);
                int has = a.E.Int(StatType.Condition); for (int c = 1; c < 32; c++) if ((has >> c - 1 & 1) != 0 && !a.Ills.ContainsKey(c)) a.Ills[c] = now + 2200; // what a hit did, the client shows until the server ends it
                foreach (var ill in a.Ills.Where(i => i.Value <= now).ToArray()) { a.Ills.Remove(ill.Key); Conditions(a); }
                if (Playing && !a.E.Dead)
                {
                    if ((a.Foe || a.Mortal) && left <= 0) { Fall(a); if (!a.Hero) continue; }
                    if (!a.Foe && a.Mortal == false && left < a.E.MaxHp * (a.Hero ? 0.45f : 0.34f) && a.Potions > 0 && now > a.DrinkAt) { a.Potions--; a.DrinkAt = now + 900; left = Math.Min(a.E.MaxHp, left + 180); Tell(a, "+180", 0x00FF00); if (a.Hero) { Ctx.Get<IAudio>()?.Sfx("use_potion"); a.News.Add(Stat(StatType.HealthPotionStack, a.Potions)); } }
                    if (!a.Foe) { left = Math.Min(a.E.MaxHp, left + 2); if (tickId % 2 == 0 && a.E.Mp < a.E.MaxMp) a.News.Add(Stat(StatType.Mp, Math.Min(a.E.MaxMp, a.E.Mp + 4))); if (!a.Mortal && left < 40) left = 40; }
                }
                if (a.E.Dead && a.Hero && a.News.Count > 0) { news.Add(new ObjectStatus { ObjectId = a.Id, Pos = new WorldPos(a.X, a.Y), Stats = a.News.ToArray() }); a.News.Clear(); }
                if (left != a.ShownHp && !a.E.Dead) { a.ShownHp = left; a.News.Add(Stat(StatType.Hp, left)); }
                if (a.News.Count > 0 || a.Moved && !a.Hero) news.Add(new ObjectStatus { ObjectId = a.Id, Pos = new WorldPos(a.X, a.Y), Stats = a.News.ToArray() }); a.News.Clear();
            }
            Echo(news); Ctx.Packets.Raise(new NewTick { TickId = tickId, TickTime = TickMs, Statuses = news.ToArray() }); Say();
        }

        private void Conditions(Actor a) { uint bits = 0; foreach (int c in a.Ills.Keys) if (c < 32) bits |= ConditionNames.Bit(c); a.News.Add(Stat(StatType.Condition, (int)bits)); }
        private void Ill(Actor a, int condition, int ms) { if (Dead(a)) return; a.Ills[condition] = Ctx.Now + ms; Conditions(a); }
        private void Tell(Actor a, string text, int rgb) => Ctx.Packets.Raise(new Notification { ObjectId = a.Id, Message = text, Color = rgb });
        private void Speak(Actor a, string text, int seconds = 4) => Ctx.Packets.Raise(new Text { Name = a.Foe ? "#" + a.Def.Name : a.Name, ObjectId = a.Id, NumStars = a.Foe ? -1 : 30, BubbleTime = (byte)seconds, Recipient = "", Message = text, CleanText = text, NameColor = 0, TextColor = 0 });
        private void Show(int effect, int who, float x1, float y1, float x2, float y2, uint rgb, int ms = 0) => Ctx.Packets.Raise(new ShowEffect { EffectType = (byte)effect, TargetObjectId = who, Pos1 = new WorldPos(x1, y1), Pos2 = new WorldPos(x2, y2), Color = unchecked((int)(0xFF000000 | rgb)), Duration = ms });

        /// <summary>The server's word that somebody was hurt; the client works out our own shots' hits itself.</summary>
        private void Hurt(Actor a, int amount, Actor by, int bullet = 0, int[] effects = null, bool pierce = false)
        {
            if (Dead(a) || a.E.Is(Cond.Stasis | Cond.Invincible)) return; int left = combat.HpLeft(a.E); if (!a.Mortal) amount = Math.Min(amount, left - 30); if (amount <= 0) return; bool kill = amount >= left;
            Ctx.Packets.Raise(new Damage { TargetId = a.Id, Amount = amount, Kill = kill, BulletId = bullet, ObjectId = by?.Id ?? -1, Effects = effects == null ? new byte[0] : Array.ConvertAll(effects, i => (byte)i), Pierce = pierce }); if (kill) Fall(a);
        }

        private void Fall(Actor a)
        {
            if (a.Gone) return; if (!a.E.Dead) Ctx.Packets.Raise(new Damage { TargetId = a.Id, Amount = 0, Kill = true, BulletId = 0, ObjectId = -1, Effects = new byte[0] }); Ctx.Get<IAudio>()?.Sfx(a.Def.DeathSound); a.Gone = true; int id = a.Id; float x = a.E.X, y = a.E.Y; if (a.Hero) { movement.SetInput(0, 0, 0); a.News.Add(Stat(StatType.Hp, 0)); fell?.Invoke(a); return; } After(TickMs, () => { going.Add(id); a.Shown = false; });
            if (a.Foe && !Dead(hero)) { int exp = hero.E.Int(StatType.Exp) + 90, fame = hero.E.Int(StatType.Fame) + (a.Def.MaxHitPoints >= 1000 ? 3 : 1); hero.News.Add(Stat(StatType.Exp, exp)); hero.News.Add(Stat(StatType.Fame, fame)); hero.News.Add(Stat(StatType.CurrFame, 1204 + fame - 900)); }
            if (a.Loot != null) After(450, () => { Drop(a.Bag ?? "Loot Bag 4", x, y, a.Loot); }); if (a.Ally) After(500, () => Thing("Gravestone 3", x, y, Words(StatType.Name, a.Name)));
            fell?.Invoke(a);
        }
        /// <summary>The scene is over so many seconds from now, if not before: no two fights last equally long.</summary>
        private void Close(float seconds) { length = Mathf.Min(length, T + seconds); ClipRecorder.ThCut(length); }
        private Action<Actor> fell;
        private void Drop(string bag, float x, float y, params string[] items) { var s = new List<StatValue>(); for (int i = 0; i < 8; i++) s.Add(Stat((byte)(StatType.Inventory0 + i), i < items.Length ? ItemType(items[i]) : -1)); Thing(bag, x, y, s.ToArray()); Ctx.Get<IAudio>()?.Sfx("loot_appears"); }

        // ---- where they walk

        private bool Free(float x, float y) { if (solid.Contains((int)y * 400 + (int)x)) return false; var g = data.Ground(Ctx.World.TileAt((int)x, (int)y)); return g != null && !g.NoWalk; }
        private void Walk(Actor a, int now)
        {
            a.Moved = false; if (a.Still || a.E.Is(Cond.Stasis) || now < a.WaitUntil) return; Vector2 me = new Vector2(a.X, a.Y), to; float step = a.Speed * TickMs / 1000f;
            if (a.Way.Count > 0) { to = a.Way[0]; if ((to - me).sqrMagnitude < (a.Way.Count > 1 ? 0.6f : 0.05f)) { a.Way.RemoveAt(0); if (a.Loop) a.Way.Add(to); if (a.Way.Count == 0) return; to = a.Way[0]; } }
            else
            {
                if (a.Peace) return; var foe = a.Target != null && !Dead(a.Target) ? a.Target : Nearest(a); if (foe == null) { if (a.Foe || (a.Home - me).sqrMagnitude < 0.3f) return; to = a.Home; }
                else
                {
                    Vector2 d = new Vector2(foe.X, foe.Y) - me; float far = d.magnitude; if (now > a.TurnAt) { a.TurnAt = now + 900 + dice.Next(1500); if (dice.Next(3) > 0) a.Side = -a.Side; if (dice.Next(4) == 0) a.WaitUntil = now + 400; } var n = d / Mathf.Max(0.01f, far); var across = new Vector2(-n.y, n.x) * a.Side;
                    if (far > a.Range) to = me + (n + across * 0.25f).normalized * 2; else if (far < a.Near) to = me + (across - n * 0.9f).normalized * 2; else { to = me + (across + n * (far > (a.Range + a.Near) / 2 ? 0.35f : -0.2f)).normalized * 2; step *= 0.72f; }
                    if (a.Ally && (to - a.Home).magnitude > a.Leash) to = me + ((a.Home - me).normalized + across * 0.6f).normalized * 2;
                }
            }
            Vector2 go = to - me; float len = go.magnitude; if (len < 0.02f) return; go = go / len * Mathf.Min(step, len);
            foreach (var o in cast) if (o != a && o.Shown && !Dead(o)) { Vector2 d = me + go - new Vector2(o.X, o.Y); float room = (a.Def.IsPlayer && o.Def.IsPlayer ? 0.95f : 0.75f + 0.45f * (a.Tall + o.Tall) / 2); float m = d.magnitude; if (m < room && m > 0.001f) go += d / m * Mathf.Min(step * 0.8f, room - m); }
            var next = me + go; if (!Free(next.x, next.y)) { if (Free(next.x, me.y)) next.y = me.y; else if (Free(me.x, next.y)) next.x = me.x; else { a.Side = -a.Side; return; } } a.X = next.x; a.Y = next.y; a.Moved = true;
        }
        private Actor Nearest(Actor a) { Actor best = null; float far = 24 * 24; foreach (var o in cast) { if (o.Foe == a.Foe || !o.Shown || Dead(o) || o.Peace || o.E.Is(Cond.Stasis | Cond.Invincible) || a.Foe && o.E.Is(Cond.Invisible)) continue; float x = o.X - a.X, y = o.Y - a.Y, d = x * x + y * y; if (a.Foe && o.Hero) d *= 0.8f; if (d < far) { far = d; best = o; } } return best; }

        // ---- how they fight

        private void Fight(Actor a, int now)
        {
            if (a.Peace || a.E.Is(Cond.Stasis | Cond.Stunned)) { foreach (var k in a.Strikes) if (k.Next < now) k.Next = now + 200; return; } var foe = a.Target != null && !Dead(a.Target) ? a.Target : Nearest(a); if (foe == null) return;
            foreach (var k in a.Strikes)
            {
                if (now < k.Next) continue; if (!a.Def.Projectiles.TryGetValue(k.Bullet, out var p)) { k.Next = int.MaxValue; continue; } float reach = p.Speed / 10000f * p.Lifetime + 1, x = foe.E.X - a.E.X, y = foe.E.Y - a.E.Y; if (!k.Straight && x * x + y * y > reach * reach) { k.Next = now + 100; continue; } k.Next = Math.Max(now, k.Next) + k.Every - (now - k.Next < 60 ? now - k.Next : 0); k.Shot++; if (k.Bursts > 0 && k.Shot % k.Bursts == 0) k.Next += k.Pause;
                float inc = k.Gap * Mathf.Deg2Rad, to = (k.Straight ? k.Shot * k.Spin * Mathf.Deg2Rad : Mathf.Atan2(y, x)) + k.Turn * Mathf.Deg2Rad;
                Ctx.Packets.Raise(new EnemyShoot { OwnerId = a.Id, BulletId = a.Bullet, BulletType = (byte)k.Bullet, StartingPos = new WorldPos(a.E.X, a.E.Y), Angle = to - inc * (k.N - 1) / 2, AngleInc = inc, NumShots = (byte)k.N, Damage = p.MinDamage + dice.Next(Math.Max(1, p.MaxDamage - p.MinDamage + 1)) }); a.Bullet = (a.Bullet + k.N) % 200 + 1;
            }
        }

        private void Help(Actor a, int now)
        {
            if (a.Peace) return; var foe = a.Target != null && !Dead(a.Target) ? a.Target : Nearest(a); if (foe == null) return; float x = foe.E.X - a.E.X, y = foe.E.Y - a.E.Y, far = Mathf.Sqrt(x * x + y * y);
            bool freeze = Body(a.E.Item(1))?.Def.SlotType == HandMoves.Orb; if (now >= a.NextUse && far < 11 && (!freeze || cast.Count(o => o.Foe && o.Shown && !Dead(o)) > 2)) { /* nobody holds the last one still */ a.NextUse = now + a.UseEvery; Ability(a, foe.E.X, foe.E.Y); a.NextShot = Math.Max(a.NextShot, now + 420); return; }
            if (now < a.NextShot) return; if (far > a.Range + 0.8f) { a.NextShot = now + 80; return; } var w = Body(a.E.Item(0)); if (w == null) return; a.NextShot = now + Math.Max(140, Volley.Period(a.E, w)); if (dice.Next(9) == 0) a.NextShot += 250; Shot(a, w, Mathf.Atan2(y, x) + (float)(dice.NextDouble() - 0.5) * 0.06f);
        }
        private void Shot(Actor a, BodyDef w, float to)
        {
            int n = Math.Max(1, w.NumShots); float gap = (float)w.ArcGap * Mathf.Deg2Rad; Ctx.Packets.Raise(new AllyShoot { OwnerId = a.Id, ContainerType = w.Def.Type, BulletId = (ushort)a.Bullet, NumShots = (byte)n, StartAngle = to - gap * (n - 1) / 2, AngleInc = gap }); a.Bullet = (a.Bullet + n) % 200 + 1;
        }

        // Whom the shots of the others hit: the client only works that out for us, the server says the rest. Kept before combat moves the shots (Note), read after it (Hits).
        private struct Flight { public Shot S; public int Owner, Bullet, Start; public Dictionary<int, int> Known; } private readonly List<Flight> air = new List<Flight>(); private readonly Dictionary<Shot, HashSet<int>> pierced = new Dictionary<Shot, HashSet<int>>();
        private void Note() { air.Clear(); if (combat.Flying == null) return; foreach (var s in combat.Flying) if (s.OwnerId != hero.Id) air.Add(new Flight { S = s, Owner = s.OwnerId, Bullet = s.BulletId, Start = s.StartTime }); }
        internal void Hits()
        {
            if (!Playing) return; foreach (var f in air)
            {
                var s = f.S; if (!byId.TryGetValue(f.Owner, out var by) || s.BulletId != f.Bullet || s.StartTime != f.Start || s.OwnerId != f.Owner) continue; if (s.Props.MultiHit) { foreach (int id in s.Struck.Keys.ToArray()) { if (!pierced.TryGetValue(s, out var seen)) pierced[s] = seen = new HashSet<int>(); if (seen.Add(id ^ f.Start) && byId.TryGetValue(id, out var hit)) Struck(hit, by, s); } if (!s.Live) pierced.Remove(s); continue; }
                if (s.Live || s.End != ShotEnd.Target) continue; Actor best = null; float near = 0.75f * 0.75f; foreach (var o in cast) { if (!o.Shown || o.Foe != s.HitsEnemies || Dead(o)) continue; float x = (float)s.X - o.E.X, y = (float)s.Y - o.E.Y, d = x * x + y * y; if (Mathf.Abs(x) > 0.55f || Mathf.Abs(y) > 0.55f) continue; if (o.Hero) { best = null; break; } if (d < near) { near = d; best = o; } } if (best != null) Struck(best, by, s);
            }
        }
        private void Struck(Actor hit, Actor by, Shot s)
        {
            if (hit.Hero) return; int roll = by.Foe ? Math.Max(s.Damage, s.Props.MinDamage) : (int)((s.Props.MinDamage + dice.Next(Math.Max(1, s.Props.MaxDamage - s.Props.MinDamage + 1))) * CombatMath.AttackMultiplier(by.E.Int(StatType.Attack), 0, by.E.Conditions, false)); Ctx.Get<IAudio>()?.Sfx(hit.Def.HitSound, 0.5f);
            Hurt(hit, CombatMath.DamageWithDefense(roll, hit.E.Int(StatType.Defense), s.Props.ArmorPiercing, hit.E.Conditions), by, f(s), null, s.Props.ArmorPiercing); int f(Shot q) => q.Live ? q.BulletId : 0;
        }

        // ---- our own character: where he goes and looks, what he shoots at

        private Vector2? heroGoal; private readonly List<Vector2> heroWay = new List<Vector2>(); private Func<Vector2> eyesOn; private float eyesHigh = 0.55f, aim = -Mathf.PI / 2, turning, heroPitch = 0.12f, pitching, haste = 0.17f; private bool firing, dodging; private float dodge = 1; private int dodgeAt;
        private static readonly PropertyInfo pitchOf = typeof(FirstPerson).GetProperty("Pitch"), lookingOf = typeof(FirstPerson).GetProperty("Looking");
        private void Go(params float[] xy) { heroWay.Clear(); for (int i = 0; i + 1 < xy.Length; i += 2) heroWay.Add(new Vector2(CX + xy[i], CY + xy[i + 1])); }
        /// <summary>He turns to somebody and keeps his eyes on him; high is how tall that is, for where to look.</summary>
        private void Watch(Actor a) { if (a != null) { eyesOn = () => a.E != null ? new Vector2(a.E.X, a.E.Y) : new Vector2(a.X, a.Y); eyesHigh = a.Tall * 0.55f; } }
        private void Watch(float x, float y, float high = 0.6f) { eyesOn = () => new Vector2(CX + x, CY + y); eyesHigh = high; }
        private Actor quarry; private void Attack(Actor a) { quarry = a; firing = a != null; if (a != null) Watch(a); }
        private bool hunting; /// <summary>He takes the nearest enemy, and when that is dead the next.</summary>
        private void Hunt(bool on) { hunting = on; firing = on; }

        private void Look(int dt)
        {
            if (hero.E == null) return; float s = Mathf.Min(0.05f, dt / 1000f); if (eyesOn != null && s > 0)
            {
                var to = eyesOn(); float x = to.x - hero.E.X, y = to.y - hero.E.Y, far = Mathf.Sqrt(x * x + y * y); if (far > 0.2f) { float want = Mathf.Atan2(y, x), next = Mathf.SmoothDampAngle(aim * Mathf.Rad2Deg, want * Mathf.Rad2Deg, ref turning, haste, 330, s) * Mathf.Deg2Rad; aim = next; }
                heroPitch = Mathf.SmoothDamp(heroPitch, Mathf.Clamp(Mathf.Atan2(0.86f - eyesHigh, Mathf.Max(1, far)), -0.5f, 0.6f), ref pitching, 0.25f, 4, s);
            }
            if (!eyes) return; view.CameraAngle = aim + Mathf.PI / 2; pitchOf?.SetValue(null, heroPitch); if (Playing && !Dead(hero)) lookingOf?.SetValue(null, true); // on a desktop nobody sees, the window never has the focus
        }

        private void Lead(int now, int dt)
        {
            if (firing && !hunting && quarry != null && Dead(quarry)) hunting = true; // on to the next
            if (hunting && (quarry == null || Dead(quarry))) { var n = Nearest(hero); quarry = n; if (n != null) Watch(n); }
            Vector2 me = new Vector2(hero.E.X, hero.E.Y), go = Vector2.zero; if (heroWay.Count > 0) { go = heroWay[0] - me; if (go.magnitude < 0.16f) { heroWay.RemoveAt(0); go = heroWay.Count > 0 ? heroWay[0] - me : Vector2.zero; } }
            else if (dodging && quarry != null && !Dead(quarry)) { Vector2 d = new Vector2(quarry.E.X, quarry.E.Y) - me; float far = d.magnitude; d /= Mathf.Max(0.1f, far); if (now > dodgeAt) { dodgeAt = now + 650 + dice.Next(700); dodge = -dodge; } go = new Vector2(-d.y, d.x) * dodge + d * (far > hero.Range * 0.8f ? 0.8f : far < hero.Near ? -0.7f : 0); if ((me + go - hero.Home).magnitude > hero.Leash) go = hero.Home - me; }
            float w = go.sqrMagnitude < 1e-4f ? 0 : Mathf.Atan2(go.y, go.x) - view.CameraAngle; if (go.sqrMagnitude < 1e-4f) movement.SetInput(0, 0, 0); else movement.SetInput(0, Mathf.Cos(w), Mathf.Sin(w));
            if (firing && quarry != null && !Dead(quarry)) { float x = quarry.E.X - me.x, y = quarry.E.Y - me.y; if (Mathf.Abs(Mathf.DeltaAngle(aim * Mathf.Rad2Deg, Mathf.Atan2(y, x) * Mathf.Rad2Deg)) < 14 && x * x + y * y < (hero.Range + 1.5f) * (hero.Range + 1.5f)) combat.Shoot(aim - view.CameraAngle); }
        }

        /// <summary>The key of our ability, aimed at a place; what the server would answer follows.</summary>
        private void Use(float x, float y)
        {
            if (Dead(hero)) return; float dx = x - hero.E.X, dy = y - hero.E.Y, c = Mathf.Cos(view.CameraAngle), s = Mathf.Sin(view.CameraAngle); hero.E.Set(Stat(StatType.Mp, Math.Max(hero.E.Mp, 200))); if (!combat.UseAbility(new Vector2(dx * c + dy * s, dy * c - dx * s) * 50, true)) { Debug.LogWarning("theatre: the ability was refused"); return; }
            hero.News.Add(Stat(StatType.Mp, Math.Max(0, hero.E.Mp - (Body(hero.E.Item(1))?.MpCost ?? 50)))); Ability(hero, x, y); if (Body(hero.E.Item(1))?.MultiPhase == true) After(300, () => combat.UseAbility(new Vector2(dx, dy) * 50, false));
        }
        /// <summary>Another class, another ability: it is ready at once.</summary>
        private void Ready() { const BindingFlags any = BindingFlags.Instance | BindingFlags.NonPublic; typeof(CombatSystem).GetField("ability", any)?.SetValue(combat, new Ability()); }
        private void Use(Actor at) { if (!Dead(at)) Use(at.E.X, at.E.Y); }
    }

    /// <summary>The theatre's second look at each frame, after the shots have flown; it also takes the pictures.</summary>
    [GameSystem(996)]
    public sealed class TheatreEar : GameSystem { public override void Tick(int now, int dt) { var t = Theatre.Now; if (t == null) return; t.Hits(); t.Snap(); } }

    public sealed partial class Theatre { internal void Snap() { if (Playing && stills.Count > 0 && T >= stills.Peek().at) ClipRecorder.ThStill(Path.Combine(folder, stills.Dequeue().name + ".png")); } }
}
