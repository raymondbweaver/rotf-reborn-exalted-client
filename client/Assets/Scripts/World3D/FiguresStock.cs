using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using RotfReborn.Magic;
using RotfReborn.Protocol;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// The figures in use. Two lines of helpers fill it: a quick one fetches what comes with the game or was made before (milliseconds), a slow one models what nobody has yet (a second or more), the nearest first.
    /// A figure has two halves: the coarse one for all who are seen across the field, and the fine one, fetched when somebody is large on the screen and dropped when he no longer is.
    /// </summary>
    public sealed class FigureStock
    {
        public sealed class Entry
        {
            /// <summary>Mesh: every rivet, only while somebody stands close, and Half, a lighter one for not quite so close; Close and Closer are what to show then. Mid: across the field. Small: far away, and all shadows.</summary>
            public Mesh Mesh, Half, Mid, Small; public Rig Rig; public Slot[] Slots; public Plan Plan; public float High, Wide; public bool None; public int Used; public Paint Own; /* a worn piece's colours, which no dye reaches */ public float Near = 1e6f; /* how urgent: tiles away */
            public bool Ready => Mid != null; public Mesh Close => Mesh ?? Mid; public Mesh Closer => Half ?? Mesh ?? Mid; /// <summary>In no store: it is being modelled, which takes a while.</summary>
            public volatile bool Slow; internal Subject Who; internal string File; internal int CloseAt; internal byte Asked; /* for the fine half: 1 on its way, 2 there, 3 there is no finer one */ internal bool Gone;
        }
        /// <summary>Colours, written into a frame's buffer once for all who have them.</summary>
        public sealed class Paint { public Color32[] Colors; private int epoch = -1, row; public int Row(Slot[] slots) { int now = FigureInk.Epoch; if (epoch == now) return row; epoch = now; row = FigureInk.Room(slots.Length * FigureInk.PerColor); FigureInk.Colors(FigureInk.Rows, row, slots, Colors); return row; } }
        /// <summary>What a picture says at a glance, before anything is modelled.</summary>
        public sealed class Info { public Things.Kind Kind; public float FillH, FillW; public Color32 Mean; public bool Blank; public int Dummy; public Swatch[] Parts; public Entry Stood; public readonly Dictionary<long, Paint> Paints = new Dictionary<long, Paint>(); /* the stand-in as this one wears it, by dyes */ }
        public readonly struct Key : IEquatable<Key> { private readonly Cell cell; private readonly int type, hold; public Key(Cell c, int type, int hold) { cell = c; this.type = type; this.hold = hold; } public bool Equals(Key o) => type == o.type && hold == o.hold && cell.Equals(o.cell); public override bool Equals(object o) => o is Key k && Equals(k); public override int GetHashCode() => (cell.GetHashCode() * 397 ^ type) * 397 ^ hold; }
        private readonly Dictionary<Key, Entry> entries = new Dictionary<Key, Entry>(); private readonly ConcurrentQueue<(Entry, Finished)> ready = new ConcurrentQueue<(Entry, Finished)>(), readyFine = new ConcurrentQueue<(Entry, Finished)>(); private readonly List<Key> old = new List<Key>(); private readonly List<Entry> close = new List<Entry>(); private int now, sweptAt;
        public int Count => entries.Count; private static readonly bool Talk = Array.IndexOf(Environment.GetCommandLineArgs(), "-stats") >= 0;

        public FigureStock()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-cold") < 0) Helpers.Warm(); People.Ready(); string home = Application.streamingAssetsPath; FigureStore.Folder = System.IO.Path.Combine(People.Shelf, "figures"); if (Array.IndexOf(Environment.GetCommandLineArgs(), "-nostock") < 0) Shipped.Open(System.IO.Path.Combine(home, "World3D", "figures.stock")); try { Lore.Load(System.IO.File.ReadAllText(System.IO.Path.Combine(home, "Data", "Lore.tsv"))); } catch (System.IO.IOException) { } try { Note.Load(System.IO.File.ReadAllText(System.IO.Path.Combine(home, "Data", "Figures.tsv"))); } catch (System.IO.IOException) { }
            Stood(Plan.Human); for (int i = 1; i <= Planner.Dummies; i++) Start(Planner.DummyOf(i), dummies[i] = new Entry { Near = -2 });
            slow.Add(() => { foreach (Plan p in new[] { Plan.Human, Plan.Naga }) { var s = Planner.Example(p); var r = new Read(s.Front); Planner.KindOf(s, r); Planner.DummyFor(s, r); } }, new Entry { Near = -3 }); // the first call of all this compiles it: not while somebody plays
        }
        private readonly Entry[] simple = new Entry[(int)Plan.Thing + 1], dummies = new Entry[Planner.Dummies + 1]; private Entry Stood(Plan p) { var e = simple[(int)p]; if (e == null) { simple[(int)p] = e = new Entry { Near = p == Plan.Human ? -2 : -1 }; Start(Planner.Example(p), e); } return e; }
        /// <summary>A plain body of a plan, for who has come into view this moment and is not modelled yet. Null only in the first moments after the program's start.</summary>
        public Entry StandIn(Plan p) { var e = Stood(p == Plan.Thing ? Plan.Lodestone : p); if (!e.Ready) e = simple[(int)Plan.Human]; return e.Ready ? e : null; }

        private readonly Dictionary<Key, Info> infos = new Dictionary<Key, Info>();
        public bool Knows(in Key key) => infos.ContainsKey(key);
        /// <summary>Somebody's stand-in with his own colours, null for whoever is not a person.</summary>
        public Entry Dummy(Info i, long dyes, Func<(Color32[] picture, Color32[] plain)> look, out Paint paint)
        {
            paint = null; if (i.Kind.Plan != Plan.Human || i.Parts == null) return null; var e = i.Stood ?? dummies[i.Dummy]; if (e == null || !e.Ready) return null; e.Used = Now; i.Stood = e; if (i.Paints.TryGetValue(dyes, out paint)) return e; var (picture, plain) = look(); var c = new Color32[e.Slots.Length];
            for (int k = 0; k < c.Length; k++) { var s = e.Slots[k]; int role = Planner.Role(s.Fixed); s.Pixels = s.Dye = null; if (role >= 0 && role < i.Parts.Length) { var w = i.Parts[role]; s.Fixed = w.Color; s.Pixels = w.At; s.Dye = w.Dye; } c[k] = Planner.Of(s, picture, plain); } if (i.Paints.Count > 12) i.Paints.Clear(); i.Paints[dyes] = paint = new Paint { Colors = c }; return e;
        }
        public Info About(in Key key, Cell front, string name, string job, bool keeper, bool skin = false, Gear gear = null)
        {
            if (infos.TryGetValue(key, out var i)) return i; if (infos.Count > 2000) infos.Clear(); var f = FigureInk.FlatOf(front); var r = new Read(f); int n = 0, red = 0, green = 0, blue = 0; foreach (var c in f.Px) if (c.a > 90) { n++; red += c.r; green += c.g; blue += c.b; } n = Math.Max(1, n);
            var who = new Subject { Name = name, Job = job, Skin = skin, Gear = gear, Front = f, Keeper = keeper, Seed = key.GetHashCode() & 0xFFFF }; var kind = Planner.KindOf(who, r); if (kind.Plan == Plan.Thing && job == null && Sculptor.Own(name)) kind.Plan = Plan.Beast; /* somebody made it a body, whatever its picture says */ var (dummy, parts) = kind.Plan == Plan.Human ? Planner.DummyFor(who, r) : (0, null);
            return infos[key] = new Info { Dummy = dummy, Parts = parts, Kind = kind, FillH = r.H / (float)f.H, FillW = r.W / (float)f.H, Mean = new Color32((byte)(red / n), (byte)(green / n), (byte)(blue / n), 255), Blank = r.Solid == 0 };
        }

        public bool Has(in Key key) => entries.ContainsKey(key);
        public Entry Of(in Key key, Func<Subject> subject, float near = 0)
        {
            if (entries.TryGetValue(key, out var e)) { e.Used = now; if (near < e.Near) e.Near = near; return e; } entries[key] = e = new Entry { Used = now, Near = near }; Start(subject(), e); return e;
        }

        // ---- fetching and making

        private void Start(Subject s, Entry to)
        {
            to.Who = s; quick.Add(() =>
            {
                long t = Clock(); to.File = FigureStore.Name(s); var o = FigureStore.Load(to.File, FigureStore.Coarse); if (o != null) { Take(to, o); if (Talk) Debug.Log($"figure {s.Job ?? s.Name}: {o.Plan}, kept, {Ms(t)} ms"); return; }
                to.Slow = true; slow.Add(() => { long t1 = Clock(); var made = Model(to, false); if (Talk) Debug.Log($"figure {s.Job ?? s.Name}{(s.Skin ? " in a skin" : "")}{(s.Gear?.Name?.Length > 0 ? ", " + s.Gear.Name : "")}{(s.Form > 0 ? " #" + s.Form : "")}{(s.Dummy > 0 ? " dummy" : "")}: {to.Plan}, made, {Ms(t1)} ms ({Statue.Clock}; cloth so far {Drape.Spent}) [{FigureStore.Why(s)}]"); }, to);
            }, to);
        }
        private static long Clock() => System.Diagnostics.Stopwatch.GetTimestamp(); private static long Ms(long since) => (Clock() - since) * 1000 / System.Diagnostics.Stopwatch.Frequency;
        private void Take(Entry to, Finished o) { to.Plan = o.Plan; if (o.One) to.Asked = 3; ready.Enqueue((to, o.Pressed())); }
        /// <summary>Models somebody whole, keeps him, and hands over the half that is waited for.</summary>
        private Finished Model(Entry to, bool fine)
        {
            var o = Made(to.Who, out bool sound); if (fine) { if (o.One) to.Asked = 3; else readyFine.Enqueue((to, new Finished { Lent = true, Corners = o.Corners, Index = o.Index, Many = o.Many, ManyIndex = o.ManyIndex, Half = o.Half, HalfIndex = o.HalfIndex, Halves = o.Halves, HalvesIndex = o.HalvesIndex }.Pressed())); }
            else Take(to, new Finished { Lent = true, Plan = o.Plan, Rig = o.Rig, Slots = o.Slots, High = o.High, Wide = o.Wide, One = o.One, Mid = o.Mid, MidIndex = o.MidIndex, Some = o.Some, SomeIndex = o.SomeIndex, Small = o.Small, SmallIndex = o.SmallIndex, Few = o.Few, FewIndex = o.FewIndex }); if (sound) FigureStore.Save(to.File, o); return o; // seen first, kept afterwards
        }
        /// <summary>sound false: the modeller failed and this is only a stone in its place, not to be kept.</summary>
        private static Finished Made(Subject s, out bool sound)
        {
            Statue m = null; Plan plan = Plan.Lodestone; try { m = Sculptor.Make(s, out plan); } catch (Exception x) when (!(x is System.Threading.ThreadAbortException)) { Debug.LogError($"figure \"{s.Name}\": {x}"); } sound = m != null; if (!sound) m = Sculptor.Make(Planner.Example(Plan.Lodestone), out plan); return m.Finish(plan);
        }
        /// <summary>Somebody stands so close that every rivet counts. False while the fine half is on its way; Close shows the coarse one until then.</summary>
        public bool Fine(Entry e)
        {
            e.CloseAt = now; if (!e.Ready) return false; if (e.Asked >= 2) return true; if (e.Asked == 1 || e.File == null) return false; e.Asked = 1; quick.Add(() =>
            {
                long t = Clock(); var o = FigureStore.Load(e.File, FigureStore.Fine); if (o != null) { readyFine.Enqueue((e, o.Pressed())); if (Talk) Debug.Log($"fine {e.Who.Job ?? e.Who.Name}: kept, {Ms(t)} ms"); return; } slow.Add(() => { long t1 = Clock(); Model(e, true); if (Talk) Debug.Log($"fine {e.Who.Job ?? e.Who.Name}: made, {Ms(t1)} ms"); }, e, 20); // first everybody has a body, then the rivets
            }, e); return false;
        }
        /// <summary>Makes a figure for the disk only, when there is nothing better to do.</summary>
        public void Prepare(Subject s) { var e = new Entry { Near = 1e5f, Who = s }; slow.Add(() => { e.File = FigureStore.Name(s); if (FigureStore.Has(e.File, FigureStore.Fine)) return; if (FigureStore.Has(e.File, FigureStore.Coarse)) { var c = FigureStore.Load(e.File, FigureStore.Coarse); if (c == null || c.One) return; c.Spent(); } var o = Made(s, out bool sound); if (sound) FigureStore.Save(e.File, o); }, e); }
        /// <summary>A worn piece: made once for everybody who wears it.</summary>
        public Entry Piece(ObjectDef item, Cell cell, float near = 0)
        {
            var key = new Key(cell, item.Type, -1); if (entries.TryGetValue(key, out var e)) { e.Used = now; return e; } if (++begun > 3) return null; entries[key] = e = new Entry { Used = now, Near = near + 0.5f, Asked = 3 }; Start(item, cell, e); return e;
        }
        // apart, since a lambda's captures are allocated where the method begins, found or not
        private void Start(ObjectDef item, Cell cell, Entry to)
        {
            var f = FigureInk.FlatOf(cell); string name = item.Id; int slot = item.SlotType, seed = item.Type; quick.Add(() => { var o = Sculptor.Trinket(name, slot, f, seed); if (o == null) { to.None = true; return; } var own = new Color32[o.Slots.Length]; for (int i = 0; i < own.Length; i++) own[i] = Planner.Of(o.Slots[i], f.Px); to.Own = new Paint { Colors = own }; var small = o.Lighter(700); ready.Enqueue((to, new Finished { Rig = o.Rig, Slots = o.Slots, High = o.High, Wide = o.Wide, Corners = o.Corners.ToArray(), Index = o.Index.ToArray(), Small = small.corners, SmallIndex = small.index }.Whole().Pressed())); }, to, 15);
        }

        /// <summary>Some helpers with a list of what is wanted, the most urgent first.</summary>
        private sealed class Line
        {
            private readonly List<(Action make, Entry to, float later)> wanted = new List<(Action, Entry, float)>(); private readonly int hands; private int working; public Line(int hands) { this.hands = hands; } public int Waiting { get { lock (wanted) return wanted.Count; } }
            /// <summary>later: so many tiles farther away it counts as.</summary>
            public void Add(Action make, Entry to, float later = 0) { lock (wanted) { wanted.Add((make, to, later)); if (working >= hands) return; working++; } new System.Threading.Thread(Work) { IsBackground = true, Name = "Figures" }.Start(); }
            private void Work()
            {
                Helpers.Modest(); while (true)
                {
                    (Action make, Entry to, float later) job; bool idle; lock (wanted) { if (wanted.Count == 0) { working--; return; } int best = 0; for (int i = 1; i < wanted.Count; i++) if (wanted[i].to.Near + wanted[i].later < wanted[best].to.Near + wanted[best].later) best = i; idle = wanted[best].to.Near >= 1e5f; if (idle && working > 1) { working--; return; } /* what nobody asked for keeps one hand busy, no more */ job = wanted[best]; wanted[best] = wanted[wanted.Count - 1]; wanted.RemoveAt(wanted.Count - 1); }
                    if (job.to.Gone) continue; long t = Clock(); try { job.make(); } catch (Exception x) { job.to.None = true; Debug.LogException(x); } if (idle && Cores < 9) System.Threading.Thread.Sleep((int)Math.Min(3000, Ms(t)));
                }
            }
        }
        private static int Cores => Helpers.Cores;
        private readonly Line quick = new Line(Cores < 6 ? 1 : Cores < 12 ? 2 : 4), slow = new Line(Math.Max(1, Math.Min(9, (Cores - 1) * 2 / 5))); private int begun;
        public int Waiting => slow.Waiting; internal string Says { get { int c = 0, f = 0; foreach (var e in entries.Values) { if (e.Ready) c++; if (e.Mesh != null) f++; } return $"{c} of {entries.Count} coarse, {f} fine; waiting {quick.Waiting} to fetch, {slow.Waiting} to make; {Shipped.Taken} from the game's stock, {Cores} cores"; } }

        // ---- to the card, and away

        /// <summary>Its own clock: portraits are asked for where no world runs.</summary>
        public int Now => now;
        private const float Spend = 1.0f; // milliseconds a frame for new meshes; at least one goes through
        public void Tick()
        {
            now = (int)(Time.realtimeSinceStartup * 1000); begun = 0; long t = Clock(); double ms = 0; while (ms < Spend) { if (ready.TryDequeue(out var q)) Coarse(q.Item1, q.Item2); else if (readyFine.TryDequeue(out q)) Fine(q.Item1, q.Item2); else break; ms = (Clock() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; }
            if (now - sweptAt > 1000) Sweep();
        }
        private static Bounds Place(float high, float wide) => new Bounds(new Vector3(0, high / 2, 0), Vector3.one * Mathf.Max(high, wide) * 2.4f);
        private static void Coarse(Entry e, Finished s) { if (e.Gone) { s.Spent(); return; } e.Rig = s.Rig; e.Slots = s.Slots; e.High = s.High; e.Wide = s.Wide; var place = Place(s.High, s.Wide); e.Small = FigureInk.ToMesh(s.Small, s.Few, s.SmallIndex, s.SmallNarrow, s.FewIndex, place); e.Mid = FigureInk.ToMesh(s.Mid, s.Some, s.MidIndex, s.MidNarrow, s.SomeIndex, place); s.Spent(); }
        private void Fine(Entry e, Finished s) { if (!e.Gone) { e.Mesh = FigureInk.ToMesh(s.Corners, s.Many, s.Index, s.Narrow, s.ManyIndex, Place(e.High, e.Wide)); if (s.Half != null) e.Half = FigureInk.ToMesh(s.Half, s.Halves, s.HalfIndex, s.HalfNarrow, s.HalvesIndex, Place(e.High, e.Wide)); e.Asked = 2; close.Add(e); } s.Spent(); }
        private void Sweep()
        {
            sweptAt = now; for (int i = close.Count - 1; i >= 0; i--) { var e = close[i]; if (e.Gone || e.Mesh != null && now - e.CloseAt > (close.Count > 24 ? 4000 : 30000)) { FigureInk.Forget(e.Mesh); FigureInk.Forget(e.Half); e.Mesh = e.Half = null; if (!e.Gone) e.Asked = 0; close[i] = close[close.Count - 1]; close.RemoveAt(close.Count - 1); } }
            if (entries.Count < 420) return; old.Clear(); foreach (var p in entries) if (now - p.Value.Used > 20000) old.Add(p.Key); foreach (var k in old) { var e = entries[k]; e.Gone = true; FigureInk.Forget(e.Mid); FigureInk.Forget(e.Small); e.Mid = e.Small = null; entries.Remove(k); }
        }
    }
}
