using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using RotfReborn.Magic;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using RotfReborn.WorldView;
using UnityEngine;
using Motion = RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>What a character looks like in 3D and what it does, kept with its ObjectView.</summary>
    public sealed class Shown : Life { public bool Stands; /* a stand-in, till his own body is made */ public FigureStock.Entry Body; public FigureStock.Paint Colors; public FigureStock.Info Info; internal float Owed, GoSpeed; internal Vector3 GoWay; internal bool Walks; internal Vector4[] Rows; internal FigureStock.Entry RowsOf; /* the latest pose, and whose it is */ public Vector3 At; public float Scale, Solid, FallAt; public FigureStock.Entry Want, Bare; /* as his class or skin comes, till his own clothes are made */ internal int WantAt, TypeShown; public Cell Front, Mask; internal long IdWorn; internal int IdSkin; internal object IdTexture, IdHex; internal int Form, FormShown = int.MinValue, ShiftAt = -100000; /* which of its forms it has and shows, and since when */ internal float Bow; public ObjectDef Item, Ring; public new ObjectDef Tool; public int Tool_; public Cell ItemCell, ToolCell, RingCell; public int DrawnAt = -1000, BornAt, SeenFirst; public bool Falling; }
}

namespace RotfReborn.WorldView
{
    /// <summary>Characters as figures: which one it is, what it holds, and what the game says it does at this moment.</summary>
    public sealed partial class WorldObjects
    {
        /// <summary>Everybody who lives: players, enemies, pets, and whoever keeps a shop or an office. Not the things that share their classes.</summary>
        private static bool IsBeing(ObjectView v) => v.Def.IsEnemy || v.Kind == ObjectView.Kinds.Player || v.Def.Class == "Pet" || v.Def.Class == "Character" || IsOffice(v.Def.Class);
        private static bool IsOffice(string c) => c != null && (c.EndsWith("NPC", StringComparison.Ordinal) && c != "MarketNPC" || c.EndsWith("Changer", StringComparison.Ordinal) || c == "PetUpgrader" || c == "FortuneTeller");
        private const float Shear = 0.30f; // a figure's upper parts lie a little farther back, so that somebody seen from above keeps face and height; its feet stay where they are
        private readonly FigureStock stock = new FigureStock(); private readonly List<Shown> fallen = new List<Shown>(); private readonly Dictionary<(FigureStock.Entry, int), FigureStock.Paint> paints = new Dictionary<(FigureStock.Entry, int), FigureStock.Paint>(); private int stockAt = -1; private Func<string> meterSays;
        internal string FigureStats => $"{FigureInk.Drawn} figures and weapons with {FigureInk.Triangles / 1000} k triangles in {FigureInk.Calls} calls, {stock.Count} kinds, {stock.Waiting} waiting; {Shares()}";

        private static Hold HoldOf(int slot) => slot == Sword ? Hold.Sword : slot == Dagger ? Hold.Dagger : slot == Bow ? Hold.Bow : slot == Wand ? Hold.Wand : slot == Staff ? Hold.Staff : slot == Katana ? Hold.Katana : Hold.None;

        /// <summary>The front picture that tells who somebody is, whatever frame it shows now. False: only the picture itself will do.</summary>
        private bool Identity(ObjectView v, Cell shown, out Cell front, out Cell mask, out string name, out string job, out int type)
        {
            front = shown; mask = default; name = v.Def.Id; job = null; type = v.E.Type; if (hallucinating) { name = ""; type = -1; return true; } string sheet = v.Texture?.Sheet; int index = v.Texture?.Index ?? 0; bool animated = v.Texture?.Animated ?? false;
            if (v.Kind == ObjectView.Kinds.Player)
            {
                job = v.Def.Id; if (v.Hexed) { var t = v.HexedAs?.Texture?.Pick(0); if (t == null) return false; name = v.HexedAs.Id; type = v.HexedAs.Type; job = null; if (!t.Animated) return true; sheet = t.Sheet; index = t.Index; }
                else { int skin = v.E.Int(StatType.Texture); if (skin != 0 && skins.TryGetValue(skin, out var s) && (s.MultiClass || s.ClassType == v.E.Type) && sprites.HasCharacter(s.Sheet, s.SheetIndex)) { sheet = s.Sheet; index = s.SheetIndex; type = skin; } }
            }
            else if (!animated) { if (v.Texture != null) { var c = CellOf(sprites.Of(v.Texture, v.E.Id), out mask); if (c.Valid && !Blank(c)) front = c; } return true; }
            var f = CellOf(sprites.Character(sheet, index, Mathf.PI / 2, CharAction.Stand, 0, out _), out mask); if (f.Valid) front = f; return true;
        }
        // ---- enemies whose texture changes: a body for every form, not for every picture (Forms)
        private sealed class Guises { public Dictionary<int, int> Of; public readonly Dictionary<int, float> High = new Dictionary<int, float>(); public List<int> Roots = new List<int>(); }
        private readonly Dictionary<int, Guises> guises = new Dictionary<int, Guises>();
        private Cell Guise(ObjectView v, int alt, out Cell mask) { mask = default; var t = v.Def.Texture?.AltOrSelf(alt)?.Pick(v.E.Id); if (t == null) return default; return t.Animated ? CellOf(sprites.Character(t.Sheet, t.Index, Mathf.PI / 2, CharAction.Stand, 0, out _), out mask) : CellOf(sprites.Of(t, v.E.Id), out mask); }
        private Guises GuisesOf(ObjectView v)
        {
            if (!v.Def.IsEnemy || v.Def.Texture?.Alt == null) return null; if (guises.TryGetValue(v.E.Type, out var g)) return g; g = new Guises(); var all = new Dictionary<int, Flat>(); void Add(int alt) { var c = Guise(v, alt, out _); all[alt] = c.Valid ? FigureInk.FlatOf(c) : null; } Add(0); foreach (int alt in v.Def.Texture.Alt.Keys) Add(alt);
            g.Of = Forms.Of(all); foreach (var q in g.Of) { if (q.Value == Forms.Gone) continue; if (q.Key == q.Value) g.Roots.Add(q.Key); g.High[q.Key] = Forms.Stature(all[q.Value], all[q.Key]); } return guises[v.E.Type] = g;
        }
        /// <summary>Finds the body for somebody as he is now. The stock starts making it when it is new.</summary>
        private bool Recognise(ObjectView v, Shown l, Cell cell, int size)
        {
            if (!Identity(v, cell, out var front, out l.Mask, out string name, out string job, out int type)) return false; l.Front = front; l.Item = l.Ring = l.Tool = null; bool keeper = job == null && !v.Def.IsEnemy && v.Def.Class != "Pet" && v.Def.Class != "Character"; l.Info = stock.About(new FigureStock.Key(front, type, 0), front, name, job, keeper, job != null && type != v.E.Type); l.Form = 0; l.Bow = 0; var g = job == null && type == v.E.Type ? GuisesOf(v) : null; if (g != null && g.Of.TryGetValue(v.Alt, out int form) && form != Forms.Gone) { l.Form = form; if (form != v.Alt) { var c = Guise(v, form, out var m); if (c.Valid) { front = c; l.Front = c; l.Mask = m; l.Info = stock.About(new FigureStock.Key(front, type, form << 8), front, name, job, keeper); } } l.Bow = Mathf.Clamp((0.86f - g.High[v.Alt]) * 0.45f, 0, 0.20f); } l.WantAt = now; l.TypeShown = type; l.Bare = null; if (l.Info.Kind.Plan == Plan.Thing) return true; Learn(v, type); Hold hold = Hold.None; int look = 0; ObjectDef armour = null; bool known = false, head = false, back = false;
            if (job != null)
            {
                l.Item = Worn(v, 0, out l.ItemCell); hold = HoldOf(l.Item?.SlotType ?? 0); if (hold == Hold.None) l.Item = null; known = v.E.Has(StatType.Inventory0 + 2); armour = Worn(v, 2, out _); if (armour != null && armour.SlotType != 6 && armour.SlotType != 7 && armour.SlotType != 14) armour = null; l.Tool = Worn(v, 1, out l.ToolCell); l.Ring = Worn(v, 3, out l.RingCell); if (l.Ring != null && l.Ring.SlotType != 9) l.Ring = null;
                head = OnHead(l.Ring, l.RingCell) || OnHead(l.Tool, l.ToolCell); back = l.Tool != null && (l.Tool.SlotType == Cloak || l.Tool.SlotType == Quiver); l.Shield = l.Tool != null && l.Tool.SlotType == Shield; look = (known ? 32 : 0) | (l.Tool != null && l.Tool.SlotType == Cloak ? 16 : 0) | (head ? 64 : 0) | (back ? 128 : 0) | (armour?.Type ?? 0) << 8;
            }
            if (g != null)
            {
                int now_ = l.Form; string its = name; Subject Guised(Cell c, int f) { var s = Describe(v, c, its, null, type, size, Hold.None, false, null, false, false); s.Form = f; return s; }
                l.Want = stock.Of(new FigureStock.Key(front, type, now_ << 8), () => Guised(front, now_), Away(v)); if (l.Fresh) foreach (int f in g.Roots) { if (f == now_ || g.Roots.Count > 9) continue; var c = Guise(v, f, out _); if (c.Valid && stock.About(new FigureStock.Key(c, type, f << 8), c, name, null, keeper).Kind.Plan != Plan.Thing) stock.Of(new FigureStock.Key(c, type, f << 8), () => Guised(c, f), Away(v) + 12); } /* the others are made while the fight has not come to them */ return true;
            }
            if (armour != null) l.Info = stock.About(new FigureStock.Key(front, type, armour.Type << 8 | 1), front, name, job, keeper, type != v.E.Type, GearOf(armour)); // a stand-in wears its colours too
            l.Want = stock.Of(new FigureStock.Key(front, type, (int)hold | look), () => Describe(v, front, name, job, type, size, hold, known, armour, head, back), Away(v)); return true;
        }
        private ObjectDef Worn(ObjectView v, int slot, out Cell cell) { cell = default; int t = v.E.Item(slot); var d = t <= 0 ? null : data.Object(t); if (d != null) cell = CellOf(sprites.Of(d), out _); return cell.Valid ? d : null; }
        private readonly Dictionary<int, bool> onHead = new Dictionary<int, bool>(); private bool OnHead(ObjectDef d, Cell c) { if (d == null || d.SlotType != 9 && d.SlotType != Helm) return false; if (!onHead.TryGetValue(d.Type, out bool on)) onHead[d.Type] = on = Sculptor.OnHead(d.Id, d.SlotType, FigureInk.FlatOf(c)); return on; }
        private Subject Describe(ObjectView v, Cell front, string name, string job, int type, int size, Hold hold, bool known, ObjectDef armour, bool head, bool back)
        {
            var s = new Subject { Name = name, Job = job, Skin = job != null && type != v.E.Type, Front = FigureInk.FlatOf(front), Flying = v.Def.Flying, Seed = type * 7919 & 0xFFFF, Size = size, HeadTaken = head, BackTaken = back, Cloaked = back && v.Figure?.Tool != null && v.Figure.Tool.SlotType == Cloak, Keeper = job == null && !v.Def.IsEnemy && v.Def.Class != "Pet" && v.Def.Class != "Character" }; if (job == null) return s; s.Arms = new Arming { Hold = hold, Apart = true }; if (!known) return s;
            s.Gear = armour == null ? new Gear() : GearOf(armour); return s;
        }
        private Gear GearOf(ObjectDef d) => new Gear { Slot = d.SlotType, Tier = d.Tier, Name = d.Id, Picture = FigureInk.FlatOf(CellOf(sprites.Of(d), out _)) };
        private static bool Blank(Cell c) { int n = 0; for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) if (c.At(x, y).a > 90 && ++n > 3) return false; return true; }

        private float Away(ObjectView v) { float x = v.E.X - (float)cam.X, y = v.E.Y - (float)cam.Y; return Mathf.Sqrt(x * x + y * y); }
        private readonly System.Diagnostics.Stopwatch thinking = new System.Diagnostics.Stopwatch();

        private bool Figure(ObjectView v, Cell cell, int size, int tex1, int tex2, Look.Flag flags, byte low, int sink, in Scene3D.Skin skin) { long a = Clock(); bool done = Figure1(v, cell, size, tex1, tex2, flags, low, sink, skin); looking += Clock() - a; if (Meter.On) { var l = v.Figure; if (!done) { if (l?.Info?.Kind.Plan != Plan.Thing) Meter.Saw(v, v.Def.Id, Meter.As.Puffed); } else if (l.Info == null) Meter.Saw(v, v.Def.Id, Meter.As.Nothing); else if (!l.Info.Blank && l.Info.Kind.Plan != Plan.Thing) Meter.Saw(v, v.Def.Id, l.Body == null ? Meter.As.Nothing : !l.Stands && l.Body.Ready ? Meter.As.Real : l.Body == l.Bare ? Meter.As.Bare : l.Info.Stood != null && l.Body == l.Info.Stood ? Meter.As.Stand : Meter.As.Grey); } return done; }
        private bool Figure1(ObjectView v, Cell cell, int size, int tex1, int tex2, Look.Flag flags, byte low, int sink, in Scene3D.Skin skin)
        {
            if (stockAt != now) { stockAt = now; if (Meter.On) Meter.Frame(world, world?.Info?.Name, meterSays ?? (meterSays = () => $"{stock.Says}; {FigureInk.Drawn} drawn with {FigureInk.Triangles / 1000} k triangles")); long t0 = Clock(); stock.Tick(); uploading = Clock() - t0; thinking.Reset(); painting = 0; t0 = Clock(); Ahead(); preparing = Clock() - t0; } var l = v.Figure ?? (v.Figure = new Shown { Seed = (v.E.Id & 1023) / 163f, Time = v.E.Id % 97, LastHp = v.Hp });
            // who it is and what it wears, worked out again only when something of it changes; many new ones in one frame take turns
            var e = v.E; long worn = ((long)(e.Item(0) & 0xFFFF) << 48) | ((long)(e.Item(1) & 0xFFFF) << 32) | ((long)(e.Item(2) & 0xFFFF) << 16) | (long)(e.Item(3) & 0xFFFF); int skinned = e.Int(StatType.Texture) * 4 + (v.Hexed ? 2 : 0) + (hallucinating ? 1 : 0); bool dying = v.Death != null && v.Hp <= 0 && l.Info != null;
            if (!dying && (l.Info == null || l.IdWorn != worn || l.IdSkin != skinned || !ReferenceEquals(l.IdTexture, v.Texture) || !ReferenceEquals(l.IdHex, v.HexedAs) || hallucinating && !l.Front.Equals(cell) || v.Texture == null && !l.Front.Equals(cell)))
            {
                if (thinking.Elapsed.TotalMilliseconds < 1.2) { thinking.Start(); l.IdWorn = worn; l.IdSkin = skinned; l.IdTexture = v.Texture; l.IdHex = v.HexedAs; bool who = Recognise(v, l, cell, size); thinking.Stop(); if (!who) { l.Info = null; return false; } } else if (l.Info == null) return true;
            }
            var info = l.Info; if (info.Blank) return true; if (info.Kind.Plan == Plan.Thing) return Prop(v, l, size, sink, skin); FigureStock.Paint colors; var front = l.Front; var body = l.Want; body.Used = stock.Now; if (!body.Ready) { float near = Away(v); if (near < body.Near) body.Near = near; }
            if (!body.Ready && (l.Body?.Ready != true || l.Stands || v.Hexed || hallucinating || body.None)) { body = Meanwhile(v, l, body, info, tex1, tex2, out colors); if (body == null) return now - l.WantAt < 150 && !l.Want.None; l.Stands = true; }
            else
            {
                if (!body.Ready) body = l.Body; else l.Stands = false; // what it wore a moment ago, until the new clothes are made
                int mood = (flags & Look.Flag.Grey) != 0 ? 1 : (flags & Look.Flag.Red) != 0 ? 2 : 0; var mask = tex1 == 0 && tex2 == 0 ? default : l.Mask; var paint = (body, (tex1 * 397 ^ tex2) * 4 + mood); if (!paints.TryGetValue(paint, out colors)) { long t0 = Clock(); paints[paint] = colors = Colored(body, front, mask, tex1, tex2, mood); painting += Clock() - t0; }
            }
            if (l.FormShown != l.Form && body == l.Want) { if (l.FormShown != int.MinValue) { l.ShiftAt = now; if (l.Body?.Ready == true) Burst(l); } l.FormShown = l.Form; } // it becomes something else: a flash, and what it was flies off
            // how large: as its picture is high and wide, a man of 8 pixels 1.14 tiles high; what is much longer than its picture gives way a little
            float tiles = 0.1f * size / 100 * front.H, byHigh = tiles * info.FillH * (front.H <= 8 ? 1.42f : 1.30f) / body.High, byWide = tiles * info.FillW * 1.15f / body.Wide, scale = byWide >= byHigh ? byHigh : Mathf.Min(Mathf.Sqrt(byHigh * byWide), byWide * 1.35f); if (Scene.First) scale *= 0.83f; float shift = Mathf.Clamp01((now - l.ShiftAt) / 700f); scale *= l.Grown * (1 + 0.16f * (1 - shift) * (1 - shift) * Mathf.Cos(shift * 14)); l.Body = body; l.Colors = colors; l.Scale = scale; l.Solid = skin.Tint.w;

            Live(v, l); l.At = Scene3D.At(v.E.X, v.E.Y, v.Z - sink / 50f); { float room = Mathf.Clamp(body.Wide * scale * 0.62f, 0.22f, 2.4f), air = Mathf.Clamp01(1 - (float)v.Z * 0.6f); Scene.Under(v.E.X, v.E.Y, room * 1.25f, 0.62f * air * (v.Invisible ? 0.3f : 1)); Scene.Under(v.E.X, v.E.Y, room * 0.65f, 0.40f * air * (v.Invisible ? 0.3f : 1)); } float s = cam.ScaleAt(v.E.X, v.E.Y), high = body.High * scale, wide = Mathf.Max(0.5f * high, body.Wide * scale) * WorldCamera.Tile * s; float away = Scene.First ? 0 : Shear * high; Vector2 crown = cam.Project(v.E.X + away * Mathf.Sin(cam.Angle), v.E.Y - away * Mathf.Cos(cam.Angle), v.Z + high); v.Sprite = new Rect(v.Foot.x - wide / 2, crown.y, wide, v.Foot.y - crown.y);
            l.DrawnAt = now; if (!InView(v, Scene.First)) return true; var tint = skin.Tint; var flash = skin.Flash; if (v.Invisible && tint.w < 0.9f) tint.w += 1; /* cloaked: the shader turns him to glass */ if (low > 0) flash = new Vector4(0.9f, 0.05f, 0.03f, low / 10f * 0.45f); if (l.Hurt > 0 && flash.w <= 0) flash = new Vector4(1, 0.92f, 0.85f, l.Hurt * l.Hurt * (l.Matter == 255 ? 0.42f : 0.14f)); float lit = Mathf.Clamp01((now - l.ShiftAt) / 200f); if (lit < 1) flash = new Vector4(1, 0.96f, 0.86f, Mathf.Max(flash.w, 0.55f * (1 - lit) * (1 - lit))); Put(l, tint, flash); return true;
        }
        /// <summary>Whom to show while his own body is on its way. What is only fetched from the disk is there in a moment, and nobody stands in for it; a player whose clothes must be made first is seen as his class or skin comes, which is made already.</summary>
        private FigureStock.Entry Meanwhile(ObjectView v, Shown l, FigureStock.Entry want, FigureStock.Info info, int tex1, int tex2, out FigureStock.Paint colors)
        {
            colors = null; if (!want.Slow && !want.None && now - l.WantAt < 150 && l.Body == null) return null; if (want.Slow && !v.Hexed && !hallucinating && v.Kind == ObjectView.Kinds.Player) { if (l.Bare == null && Shipped.Count > 0) l.Bare = Bare(v, l); var bare = l.Bare ?? want; bare.Used = stock.Now; if (bare.Ready) { var paint = (bare, (tex1 * 397 ^ tex2) * 4); if (!paints.TryGetValue(paint, out colors)) paints[paint] = colors = Colored(bare, l.Front, tex1 == 0 && tex2 == 0 ? default : l.Mask, tex1, tex2, 0); return bare; } if (!bare.Slow && now - l.WantAt < 150 && l.Body == null) return null; }
            var body = StandIn(info, l, tex1, tex2, out colors); if (body == null) { body = stock.StandIn(info.Kind.Plan); if (body != null) colors = Grey(body, info.Mean); } return body;
        }
        private FigureStock.Entry Bare(ObjectView v, Shown l) { int type = l.TypeShown; var front = l.Front; return stock.Of(new FigureStock.Key(front, type, -3), () => Shipped.Of(v.Def.Id, type != v.E.Type, FigureInk.FlatOf(front), type, v.Def.SlotTypes, new Gear()), Away(v)); }
        private FigureStock.Entry StandIn(FigureStock.Info info, Shown l, int tex1, int tex2, out FigureStock.Paint colors)
        {
            long dyes = (long)tex1 << 32 | (uint)tex2; if (info.Paints.TryGetValue(dyes, out colors)) { info.Stood.Used = stock.Now; return info.Stood; } return Dress(info, l, dyes, tex1, tex2, out colors);
        }
        private FigureStock.Entry Dress(FigureStock.Info info, Shown l, long dyes, int tex1, int tex2, out FigureStock.Paint colors) // apart: what a lambda holds is allocated on entry
        {
            return stock.Dummy(info, dyes, () => (baker.Dyed(l.Front, l.Mask, tex1, tex2), tex1 == 0 && tex2 == 0 ? null : baker.Dyed(l.Front, default, 0, 0)), out colors);
        }
        private FigureStock.Paint Colored(FigureStock.Entry body, Cell front, Cell mask, int tex1, int tex2, int mood)
        {
            if (paints.Count > 3000) paints.Clear(); var picture = baker.Dyed(front, mask, tex1, tex2); var plain = tex1 == 0 && tex2 == 0 ? null : baker.Dyed(front, default, 0, 0); var colors = new Color32[body.Slots.Length];
            for (int i = 0; i < colors.Length; i++) { var c = Planner.Of(body.Slots[i], picture, plain); if (mood != 0) { byte g = (byte)(c.r * 0.3f + c.g * 0.59f + c.b * 0.11f); c = mood == 1 ? new Color32(g, g, g, 255) : new Color32((byte)Math.Min(255, g * 1.5f), (byte)(g * 0.18f), (byte)(g * 0.18f), 255); } colors[i] = c; } return new FigureStock.Paint { Colors = colors };
        }
        /// <summary>A stand-in's colours: its picture's own, mostly grey.</summary>
        private FigureStock.Paint Grey(FigureStock.Entry body, Color32 mean)
        {
            var key = (body, mean.r >> 4 << 8 | mean.g >> 4 << 4 | mean.b >> 4 | 1 << 30); if (paints.TryGetValue(key, out var p)) return p; float g = mean.r * 0.3f + mean.g * 0.59f + mean.b * 0.11f; var colors = new Color32[body.Slots.Length]; for (int i = 0; i < colors.Length; i++) { float k = 0.75f + 0.5f * Read.Light(body.Slots[i].Fixed); byte B(byte c) => (byte)Mathf.Clamp(Mathf.Lerp(g, c, 0.4f) * k, 12, 235); colors[i] = new Color32(B(mean.r), B(mean.g), B(mean.b), 255); } return paints[key] = new FigureStock.Paint { Colors = colors };
        }

        /// <summary>Something that is no creature at all: one of the props' models, as large as its picture.</summary>
        private bool Prop(ObjectView v, Shown l, int size, int sink, in Scene3D.Skin skin)
        {
            var form = l.Info.Kind.Form; var m = Props.Of(v.Def, l.Front, 0, (int)((uint)v.E.Id * 2654435761u >> 8) % Props.Variants, 0.1f, free: form); if (m.Poured) return false; l.DrawnAt = now; int hp = v.Hp; if (hp < l.LastHp && now - l.HitAt > 420) l.HitAt = now; l.LastHp = hp; bool first = Scene.First; var at = Scene3D.At(v.E.X, v.E.Y, v.Z - sink / 50f); float big = size / 100f, s = cam.ScaleAt(v.E.X, v.E.Y);
            if (!m.Ready) { var body = stock.StandIn(Plan.Thing); if (body == null) return true; float k = 0.1f * big * l.Front.H * l.Info.FillH / body.High; l.Body = body; l.Colors = Grey(body, l.Info.Mean); l.Scale = k; l.At = at; l.Yaw = cam.Angle + Mathf.PI; Put(l, skin.Tint, skin.Flash); l.Body = null; return true; }
            float hurt = Mathf.Clamp01(1 - (now - l.HitAt) / 300f), yaw = PropStyle.Faces(form) ? cam.Angle * Mathf.Rad2Deg : (v.E.Id * 47 & 255) * 1.41f; var turn = PropMaker.Spin(yaw) * Quaternion.Euler(hurt * hurt * 5 * Mathf.Sin(now * 0.047f), 0, hurt * hurt * 5 * Mathf.Sin(now * 0.041f)); Vector2 head = cam.Project(v.E.X, v.E.Y, v.Z + m.High * big); float wide = m.Wide * big * WorldCamera.Tile * s; v.Sprite = new Rect(v.Foot.x - wide / 2, head.y, wide, v.Foot.y - head.y);
            if (!InView(v, first)) return true; var flash = skin.Flash; if (hurt > 0 && flash.w <= 0) flash = new Vector4(1, 0.92f, 0.85f, hurt * hurt * 0.42f); Props.Draw(m, Matrix4x4.TRS(at, turn, Vector3.one * big), new Vector4(1, 1, 1, skin.Tint.w), flash, s * cam.PixelsPerUnit < 0.8f); foreach (var f in m.Flames) if (f.Size > 0) { Scene.Lights.Add(new Light3 { At = at + f.At * big + Vector3.up * 0.15f, Reach = 4, Color = f.Color * 2.6f }); break; } return true;
        }

        /// <summary>How long an ability's motion takes, as in our own hands.</summary>
        private static int Performs(int kind) => kind == Cloak || kind == Helm || kind == Lute || kind == Tome ? 900 : kind == Shield || kind == Star || kind == Waki || kind == Quiver ? 520 : 680;

        /// <summary>Position, speed and blows of the game become the pose's numbers.</summary>
        private void Live(ObjectView v, Shown l)
        {
            var e = v.E; float dt = l.Fresh ? 0.016f : Mathf.Clamp((now - l.SeenAt) / 1000f, 0, 0.25f); l.Low += (l.Bow - l.Low) * (1 - Mathf.Exp(-9 * dt)); l.SeenAt = now; bool player = v.Kind == ObjectView.Kinds.Player; var rig = l.Body.Rig; float To(double x, double y) => (float)Math.Atan2(x, -y); // a way on the map as a turn round Unity's y
            int period = player ? Math.Max(1, e.AttackPeriod) : 420; long since = (long)now - e.AttackStart; bool striking = since >= 0 && since < period; if (striking && l.LastAttack != e.AttackStart) { l.LastAttack = e.AttackStart; l.Left = !l.Left; }
            if (striking) { l.Swing = since / (float)period; l.AttackAt = now; } else l.Swing = Mathf.Min(1, l.Swing + dt * 2.5f); bool ready = now - l.AttackAt < (player ? 260 : 380); l.Fight += ((ready ? 1 : 0) - l.Fight) * (1 - Mathf.Exp(-(ready ? 26 : 7) * dt));
            l.Tool_ = l.Tool?.SlotType ?? 0; int lasts = Performs(l.Tool_); long used = (long)now - e.AbilityStart; bool performs = l.Tool != null && used >= 0 && used < lasts; if (performs) { l.UseAt = used / (float)lasts; ((Life)l).Tool = l.Tool_; } l.Use += ((performs && l.UseAt < 0.86f ? 1 : 0) - l.Use) * (1 - Mathf.Exp(-(performs && l.UseAt < 0.86f ? 24 : 9) * dt)); if (l.Use < 0.004f) l.Use = 0; if (performs && l.Tool_ == Cloak && used < 40) l.LooseSpeed += new Vector2(7, 16);
            // the way it goes, a little smoothed: others arrive in steps
            var go = new Vector2(e.MoveX, e.MoveY) * 1000; if (paused(v)) go = Vector2.zero; l.Going = Vector2.Lerp(l.Going, go, 1 - Mathf.Exp(-18 * dt)); float speed = l.Going.magnitude; bool walking = v.Moving && speed > 0.12f;
            float want = l.Yaw; if (l.Fresh) want = cam.Angle + Mathf.PI + (player ? 0 : (l.Seed % 1.4f - 0.7f) * 0.8f); if (ready && (player || !v.Def.DontFaceAttacks)) want = To(Mathf.Cos(e.AttackAngle), Mathf.Sin(e.AttackAngle)); else if (walking) want = To(l.Going.x, l.Going.y); else if (player && l.Fresh) want = To(Mathf.Cos(e.Facing), Mathf.Sin(e.Facing));
            if (!player) Mind(v, l, dt, walking, ready, ref want);
            float turn = Mathf.DeltaAngle(l.Yaw * Mathf.Rad2Deg, want * Mathf.Rad2Deg) * Mathf.Deg2Rad; if (l.Fresh) { l.Yaw = want; turn = 0; } float by = turn * (1 - Mathf.Exp(-(ready ? 24 : rig.Heavy ? 7 : 13) * dt)); l.Yaw += by; if (l.Yaw > 100 || l.Yaw < -100) l.Yaw = Mathf.Repeat(l.Yaw, 2 * Mathf.PI); l.Turned += (Mathf.Clamp(dt > 0 ? by / dt * 0.12f : 0, -1, 1) - l.Turned) * (1 - Mathf.Exp(-10 * dt));
            var way = Vector3.zero; if (speed > 0.01f) { float x = l.Going.x / speed, z = -l.Going.y / speed, c = Mathf.Cos(l.Yaw), s = Mathf.Sin(l.Yaw); way = new Vector3(x * c - z * s, 0, x * s + z * c); }
            int hp = v.Hp; if (hp < l.LastHp && now - l.HitAt > 420) { l.Struck = true; l.HitAt = now; } l.LastHp = hp; l.Owed += paused(v) ? 0 : dt; l.GoSpeed = speed / Mathf.Max(0.01f, l.Scale); l.GoWay = l.Flip ? new Vector3(-way.x, way.y, way.z) : way; l.Walks = walking; l.Fresh = false;
            bool paused(ObjectView o) => o.Paused || o.Stasis || o.Petrified;
        }

        // Everybody in view is noted down and shown in the pose worked out last, a few milliseconds old, which nobody can see: place and direction are of this moment.
        // Then the crew works out the next poses while the game goes on. It is never waited for: is it late, because the computer is busy, everybody keeps his pose for another frame.
        private struct Turn3 { public Shown L; public FigureStock.Entry Body; public FigureStock.Paint Colors; public float Px, Owed; public bool New; public Vector4 Tint, Flash; } private Turn3[] turns = new Turn3[256], later = new Turn3[256]; private int turnCount; private readonly Crew crew = new Crew(); private Action<int> pose;

        private void Put(Shown l, Vector4 tint, Vector4 flash)
        {
            float px = l.Body.High * l.Scale * WorldCamera.Tile * cam.PixelsPerUnit * cam.ScaleAt(l.At.x, -l.At.z); int every = px < 44 ? 3 : px < 84 ? 2 : 1; if (turnCount == turns.Length) Array.Resize(ref turns, turnCount * 2);
            turns[turnCount++] = new Turn3 { L = l, Body = l.Body, Colors = l.Colors, Px = px, New = every == 1 || (Time.frameCount + (int)(l.Seed * 163)) % every == 0, Tint = tint, Flash = flash };
        }
        private void PoseOne(int i)
        {
            ref var t = ref later[i]; if (!t.New) return; var l = t.L; var rig = t.Body.Rig; Motion.Advance(rig, l, t.Owed, l.GoSpeed, l.GoWay, l.Walks); if (l.Rows.Length >= rig.Count * 3 && l.RowsOf == t.Body) Motion.Pose(rig, l, l.Rows, 0);
        }
        /// <summary>After everything that stands was shown.</summary>
        private void FiguresEnd()
        {
            long a = Clock(), b, c; bool free = crew.Free; int first = 0;
            for (int i = 0; i < turnCount; i++)
            {
                ref var t = ref turns[i]; var l = t.L; int n = t.Body.Rig.Count * 3; if (l.RowsOf != t.Body) // a new body: no pose yet
                { var rows = l.Rows == null || l.Rows.Length < n || !free ? new Vector4[Math.Max(n, 90)] : l.Rows; if (++first <= 24) Motion.Pose(t.Body.Rig, l, rows, 0); else for (int k = 0; k < n; k += 3) { rows[k] = new Vector4(1, 0, 0, 0); rows[k + 1] = new Vector4(0, 1, 0, 0); rows[k + 2] = new Vector4(0, 0, 1, 0); } l.Rows = rows; l.RowsOf = t.Body; }
                ShowOne(t); if (!free) t.New = false; else if (t.New) { t.Owed = l.Owed; l.Owed = 0; }
            }
            b = Clock(); FigureInk.Flush(); c = Clock(); if (free) { var x = later; later = turns; turns = x; crew.Start(turnCount, pose ?? (pose = PoseOne)); } turnCount = 0; showBefore = b - a; sendBefore = c - b; lookBefore = Math.Max(0, looking - lookingFrom); lookingFrom = looking; showing += b - a; sending += c - b; posing += Clock() - c; timed++;
        }
        private long looking, posing, showing, sending, uploading, painting, preparing, lookBefore, showBefore, sendBefore; /// <summary>The frame just drawn, in parts.</summary>
        internal string LastShares { get { double k = 1000.0 / System.Diagnostics.Stopwatch.Frequency; return $"upload {uploading * k:F1} ahead {preparing * k:F1} recognise {thinking.Elapsed.TotalMilliseconds:F1} paint {painting * k:F1} who {lookBefore * k:F1} show {showBefore * k:F1} send {sendBefore * k:F1}"; } }
        private long lookingFrom; private int timed; private static long Clock() => System.Diagnostics.Stopwatch.GetTimestamp();
        private string Shares() { double k = 1000.0 / System.Diagnostics.Stopwatch.Frequency / Math.Max(1, timed); string s = $"who {looking * k:F2} pose {posing * k:F2} show {showing * k:F2} send {sending * k:F2} ms"; looking = posing = showing = sending = lookingFrom = 0; timed = 0; return s; }

        private void ShowOne(in Turn3 t)
        {
            var l = t.L; var tint = t.Tint; var flash = t.Flash; float px = t.Px; var b = t.Body; int rows = b.Rig.Count * 3, bones = FigureInk.Room(rows); Array.Copy(l.Rows, 0, FigureInk.Rows, bones, rows); bool person = b.Rig.Gait == Gait.Human; int colors = t.Colors.Row(b.Slots);
            float c = Mathf.Cos(l.Yaw) * l.Scale, s = Mathf.Sin(l.Yaw) * l.Scale, k = Scene.First ? 0 : Shear * l.Scale, broad = person ? Broad : 1; var at = Matrix4x4.identity; at.SetColumn(0, l.Flip ? new Vector4(-c * broad, 0, s * broad, 0) : new Vector4(c * broad, 0, -s * broad, 0)); at.SetColumn(1, new Vector4(Mathf.Sin(cam.Angle) * k, l.Scale, Mathf.Cos(cam.Angle) * k, 0)); at.SetColumn(2, new Vector4(s * broad, 0, c * broad, 0)); at.SetColumn(3, new Vector4(l.At.x, l.At.y, l.At.z, 1));
            Wear(l, b, at, bones, colors, broad, tint, flash, px);
        }
        /// <summary>The body in the fineness its size on the screen deserves, and all it wears and holds.</summary>
        private void Wear(Shown l, FigureStock.Entry b, in Matrix4x4 at, int bones, int colors, float broad, Vector4 tint, Vector4 flash, float px)
        {
            bool person = b.Rig.Gait == Gait.Human, small = px < 62; float seed = l.Seed / 6.3f; if (px > 150 && (b == l.Want || FigureInk.Studio)) stock.Fine(b); FigureInk.Draw(small ? b.Small : px < 210 ? b.Mid : px < 430 ? b.Closer : b.Close, b.Small, at, bones, colors, l.Scale, Mathf.Min(seed, 0.999f) + l.Wounds, tint, flash); if (l.Told && px > 40) Charge(l, b, at, bones); if (px < 28) return;
            // worn pieces share the bones; the ability's item sits where its kind is carried, and in the off hand while it is used
            if (l.Ring != null) Piece(l.Ring, l.RingCell, l, at, bones, seed, tint, flash, small); var skin = Scene3D.Figure; skin.Tint = tint; skin.Flash = flash; if (l.Tool != null && person) Carry(l, b, at, bones, seed, skin, tint, flash, small);
            if (l.Item == null) return; bool bow = b.Rig.Hold == Hold.Bow; int hand = bow ? Motion.Off : Motion.Weapon; if (b.Rig.Count > hand) Weapons.Draw(l.Item, l.ItemCell, at * Bone(b, bones, hand, Vector3.zero) * Matrix4x4.Scale(new Vector3(1.10f / broad, 1.10f, 1.10f / broad)), skin, bow ? Motion.Drawn(l) : 0, FigureInk.Studio, l.Scale * 1.1f);
        }
        private const float Broad = 1.12f; // people fill the width of their old pictures

        /// <summary>A bone's place in this frame, at an offset from its joint.</summary>
        private static Matrix4x4 Bone(FigureStock.Entry b, int bones, int bone, Vector3 off) { var r = FigureInk.Rows; int i = bones + bone * 3; var m = Matrix4x4.identity; m.SetRow(0, r[i]); m.SetRow(1, r[i + 1]); m.SetRow(2, r[i + 2]); return m * Matrix4x4.Translate(b.Rig.Joint[bone] + off); }
        private void Piece(ObjectDef d, Cell cell, Shown l, in Matrix4x4 at, int bones, float seed, Vector4 tint, Vector4 flash, bool small) { var e = stock.Piece(d, cell); if (e?.Mid == null) return; int colors = e.Own.Row(e.Slots); FigureInk.Draw(small ? e.Small : e.Mid, at, bones, colors, l.Scale, seed, tint, flash, !small); }

        private void Carry(Shown l, FigureStock.Entry b, in Matrix4x4 at, int bones, float seed, in Scene3D.Skin skin, Vector4 tint, Vector4 flash, bool small)
        {
            int kind = l.Tool.SlotType; if (kind == Cloak || kind == Quiver || kind == Helm) { if (kind == Helm && OnHead(l.Ring, l.RingCell)) return; Piece(l.Tool, l.ToolCell, l, at, bones, seed, tint, flash, small); if (kind != Quiver) return; if (l.Use < 0.02f) return; }
            int bone = Motion.Hips; Vector3 off; Quaternion turn; float size = 0.62f;
            if (kind == Shield) { bone = Motion.Off; off = new Vector3(0, 0, -0.01f); turn = Quaternion.identity; size = 0.95f; }
            else if (l.Use > 0.25f && kind != Quiver)
            {
                if ((kind == Trap || kind == Poison) && l.UseAt > 0.52f || kind == Star && l.UseAt > 0.43f) return; /* it has left the hand */ bone = Motion.LHand; bool held = kind == Scepter || kind == Waki; off = held ? new Vector3(0, -0.032f, 0.010f) : kind == Lute ? new Vector3(0.10f, -0.10f, 0.06f) : new Vector3(0, -0.030f, 0.045f); size = held || kind == Lute ? 1 : 0.85f;
                // read and shown things keep upright whatever the hand does
                var m = at * Bone(b, bones, bone, off); Vector3 p = m.GetColumn(3); float grow = l.Scale * size; var face = Quaternion.Euler(0, l.Yaw * Mathf.Rad2Deg, 0); turn = kind == Scepter || kind == Waki ? face * Quaternion.Euler(Mathf.Lerp(-20, 80, Mathf.Clamp01((l.UseAt - 0.25f) * 4)), kind == Waki ? Mathf.Lerp(60, -70, Mathf.Clamp01((l.UseAt - 0.25f) * 4)) : 0, 0) : kind == Lute ? face * Quaternion.Euler(0, 180, 0) * Quaternion.Euler(0, 0, -62) : kind == Orb || kind == Prism ? face * Quaternion.Euler(0, now * 0.4f, 0) : kind == Tome ? face * Quaternion.Euler(-35, 0, 0) : kind == Spell ? face * Quaternion.Euler(-20, 0, 0) : kind == Skull || kind == Seal ? face * Quaternion.Euler(0, 180, 0) : face * Quaternion.Euler(now * 0.7f, 0, 0);
                Weapons.Draw(l.Tool, l.ToolCell, Matrix4x4.TRS(p, turn, Vector3.one * grow), skin, 0, false, grow); if (!small && !FigureInk.Studio) { float shine = Mathf.Sin(Mathf.PI * l.UseAt) * (kind == Waki || kind == Trap || kind == Star || kind == Lute ? 0.4f : 1.5f); Scene.Lights.Add(new Light3 { At = p, Reach = 2.6f, Color = Hue(l.Tool.Type, l.ToolCell) * shine }); } return;
            }
            else switch (kind)
            {
                case Tome: off = new Vector3(-0.112f, 0.000f, 0.010f); turn = Quaternion.Euler(0, 82, 6); size = 0.52f; break; case Spell: off = new Vector3(-0.105f, 0.030f, -0.030f); turn = Quaternion.Euler(0, 80, 78); size = 0.50f; break; case Seal: off = new Vector3(-0.070f, -0.005f, 0.082f); turn = Quaternion.Euler(8, 152, 0); size = 0.42f; break; case Skull: off = new Vector3(-0.112f, -0.005f, 0.020f); turn = Quaternion.Euler(0, 105, 0); size = 0.40f; break;
                case Poison: off = new Vector3(-0.112f, -0.004f, 0.016f); turn = Quaternion.identity; size = 0.46f; break; case Trap: off = new Vector3(0.02f, 0.010f, -0.090f); turn = Quaternion.Euler(-85, 0, 0); size = 0.62f; break; case Orb: off = new Vector3(-0.108f, 0.000f, 0.030f); turn = Quaternion.identity; size = 0.42f; break; case Prism: off = new Vector3(-0.108f, -0.010f, 0.030f); turn = Quaternion.identity; size = 0.44f; break; case Star: off = new Vector3(-0.105f, 0.000f, -0.020f); turn = Quaternion.Euler(0, 0, 82); size = 0.55f; break;
                case Scepter: off = new Vector3(-0.100f, 0.040f, -0.010f); turn = Quaternion.Euler(152, 0, 8); size = 0.80f; break; case Waki: off = new Vector3(-0.098f, 0.055f, 0.055f); turn = Quaternion.Euler(-118, 0, 6); size = 0.85f; break; case Lute: bone = Motion.Chest; off = new Vector3(0, 0.02f, -0.135f); turn = Quaternion.Euler(0, 0, 148); size = 0.95f; break; default: return;
            }
            if (kind != Quiver) Weapons.Draw(l.Tool, l.ToolCell, at * Bone(b, bones, bone, off) * Matrix4x4.TRS(Vector3.zero, turn, new Vector3(size, size, size)), skin, 0, false, l.Scale * size);
        }

        /// <summary>Somebody we saw a moment ago is gone. If it was killed, it falls and fades.</summary>
        private void Fell(ObjectView v)
        {
            var l = v.Figure; if (l?.Body?.Ready != true || l.Falling || now - l.DrawnAt > 150 || !Solid) return; bool killed = v.E.Dead || v.Hp <= 0 || now - l.HitAt < 700; v.Figure = null; if (!killed || fallen.Count > 60) return; l.Falling = true; l.FallAt = now; l.Fight = 0; fallen.Add(l);
        }
        internal static FiguresGallery Gallery;
        private void Fallen()
        {
            Gallery?.DrawShelf(d => CellOf(sprites.Of(d), out _)); ShotModels.Draw(now, Scene);
            for (int i = fallen.Count - 1; i >= 0; i--)
            {
                var l = fallen[i]; float t = (now - l.FallAt) / 1000f; if (l.Matter != 255 && t >= 0 && t < 5 && Dying(l, t)) continue; if (t > 2.1f || t < 0 || l.Matter != 255) { fallen[i] = fallen[fallen.Count - 1]; fallen.RemoveAt(fallen.Count - 1); continue; } float dt = Mathf.Clamp((now - l.SeenAt) / 1000f, 0, 0.1f); l.SeenAt = now; l.Owed += dt; l.GoSpeed = l.Speed; l.GoWay = l.Way; l.Walks = false; float drop = Mathf.Clamp01(t / 0.48f); l.Fall = l.Body != null && Motion.Acts(l.Body.Rig) ? Mathf.Clamp01(t / 1.45f) : drop * drop * (1.12f - 0.12f * drop) + (t > 0.48f && t < 0.66f ? -0.035f * Mathf.Sin((t - 0.48f) / 0.18f * Mathf.PI) : 0); /* a small bounce, then it lies */ float left = l.Solid * Mathf.Clamp01((2.1f - t) / 0.6f); Put(l, new Vector4(1, 1, 1, left), new Vector4(0.25f, 0.20f, 0.16f, Mathf.Clamp01(t - 1.2f) * 0.6f));
            }
        }
    }
}
