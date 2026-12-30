using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>Everything that stands on the ground, in the order and with the looks of Map.draw and the draw methods of objects/*.</summary>
    public sealed partial class WorldObjects
    {
        public readonly List<ObjectView> List = new List<ObjectView>(); public readonly Dictionary<int, ObjectView> ById = new Dictionary<int, ObjectView>();
        private readonly WorldBatch batch; private readonly WorldCamera cam; private readonly SpriteBaker baker; private readonly WorldGround ground; private readonly WorldText text;
        private readonly ISprites sprites; private readonly IGameData data; private readonly System.Random random = new System.Random();
        private readonly Dictionary<int, SkinDef> skins = new Dictionary<int, SkinDef>();
        private readonly List<ObjectView> merchants = new List<ObjectView>();
        private World world; private int now; private bool hallucinating; private readonly Func<WorldShape.Face, bool> unseen; private ObjectView asked;
        public ObjectView Player; public IOptions Options; public ISocial Social; public Vector2 Mouse;

        // read once a frame
        private bool hpBars, shadows, smallIcons; private int hideList, preview, previewScope, barsFor;

        public WorldObjects(WorldBatch batch, WorldCamera cam, SpriteBaker baker, WorldGround ground, WorldText text, ISprites sprites, IGameData data)
        {
            this.batch = batch; this.cam = cam; this.baker = baker; this.ground = ground; this.text = text; this.sprites = sprites; this.data = data; unseen = Unseen;
            foreach (var s in data.Skins) if (s.Sheet != null) skins[s.Type] = s; World3D.Figures.Painter = PaintPortrait; World3D.Figures.Director = Direct;
        }

        public void Enter(World w) { world = w; List.Clear(); ById.Clear(); merchants.Clear(); welcomed.Clear(); Player = null; sorted = 0; }

        public void Add(Entity e)
        {
            if (ById.ContainsKey(e.Id)) return;
            var v = new ObjectView(e, sprites, data); ById[e.Id] = v; List.Add(v); Place(v);
            if (e.Id == world.PlayerId) Player = v;
            if (v.Kind == ObjectView.Kinds.Merchant) merchants.Add(v);
        }

        public void Remove(Entity e)
        {
            if (!ById.TryGetValue(e.Id, out var v)) return;
            ById.Remove(e.Id); merchants.Remove(v); welcomed.Remove(v); int i = List.IndexOf(v), last = List.Count - 1; List[i] = List[last]; List.RemoveAt(last); // Map.swapRemove
            if (v.Def.Static && v.Square?.Object == v) v.Square.Object = null;
            Fell(v); v.Square = null; v.Drawn = false; if (v == Player) Player = null;
        }

        // GameObject.moveTo
        private void Place(ObjectView v)
        {
            var s = ground.At((int)v.E.X, (int)v.E.Y); if (s == v.Square) return;
            if (v.Def.Static) { if (v.Square?.Object == v) v.Square.Object = null; if (s != null) s.Object = v; }
            v.Square = s;
        }

        public Cell CellOf(SpriteRef s, out Cell mask)
        {
            mask = s.Mask != null ? baker.CellOf(s.Mask, s.MaskUv, s.Width, s.Height) : default;
            return s.Valid ? baker.CellOf(s.Texture, s.Uv, s.Width, s.Height) : default;
        }

        // ---- the frame

        private ObjectView[] order = new ObjectView[256]; private long[] keys = new long[256]; private int sorted;
        private readonly List<ObjectView> under = new List<ObjectView>();

        /// <summary>Sorts what is in view, and draws what lies flat on the ground. extra: how many sprites of other parts are sorted in between (Extra).</summary>
        public void Begin(int frame, int now, IReadOnlyList<Extra> extras)
        {
            this.now = now; hallucinating = Player != null && Player.Hallucinating; under.Clear(); sorted = 0; float bottomless = 0;
            hpBars = Options?.Get("hpBars", true) ?? true; barsFor = Options?.Get("hpBarsFor", 0) ?? 0; smallIcons = Options?.Get("smallConditions", false) ?? false; shadows = Options?.Get("drawShadows", true) ?? true; hideList = Options?.Get("hideList", 0) ?? 0;
            preview = Options?.Get("containerPreview", 0) ?? 0; previewScope = Options?.Get("containerPreviewScope", 0) ?? 0;
            for (int i = 0; i < List.Count; i++)
            {
                var v = List[i]; v.Drawn = false; Place(v);
                if (v.Def.WhileMovingSet) { bool m = v.Moving; v.Z = m ? v.Def.WhileMovingZ : v.Def.Z; v.Flying = m ? v.Def.WhileMovingFlying : v.Def.Flying; }
                if (v.E.Dead || v.Square == null || v.Square.LastVisible != frame) { if (v.E.Dead) Fell(v); continue; }
                v.Drawn = true; v.Ground = cam.Project(v.E.X, v.E.Y); v.Foot = cam.Tilted ? cam.Project(v.E.X, v.E.Y, v.Z) : new Vector2(v.Ground.x, v.Ground.y - v.Z * WorldCamera.Tile + bottomless); v.SortValue = (int)v.Ground.y;
                v.UpdateTexture();
                if (v.Def.DrawOnGround) DrawFlat(v);
                else if (v.Def.DrawUnder) under.Add(v);
                else Push(v.SortValue, i);
            }
            for (int i = 0; i < extras.Count; i++) Push((int)extras[i].Ground.y, List.Count + i);
            if (Solid) Fallen(); if (under.Count > 0) { under.Sort(bySort); foreach (var v in under) Draw(v); }
            Array.Sort(keys, 0, sorted);
        }
        private static readonly Comparison<ObjectView> bySort = (a, b) => a.SortValue != b.SortValue ? a.SortValue.CompareTo(b.SortValue) : a.E.Id.CompareTo(b.E.Id);

        // sortByDepth: the screen height in the high part, the place in the list in the low one
        private void Push(int depth, int index)
        {
            if (sorted == keys.Length) Array.Resize(ref keys, sorted * 2);
            keys[sorted++] = ((long)depth + 1048576) << 32 | (uint)index;
        }

        public struct Extra { public Picture Picture; public Vector2 Ground, At; public float Scale, Rotation; public bool Flip; public Color32 Tint; }

        public void DrawShadows()
        {
            if (!shadows) return;
            for (int k = 0; k < sorted; k++)
            {
                int i = (int)(keys[k] & uint.MaxValue); if (i >= List.Count) continue;
                var v = List[i]; if (v.Shadow) DrawShadow(v.Ground, v.Size / 100f * (v.Def.ShadowSize / 100f) * v.SizeMult, v.Def.ShadowColor);
            }
        }
        public void DrawShadow(Vector2 at, float size, int rgb) { if (shadows) batch.Ellipse(at.x, at.y, 30 * size, 15 * size, WorldBatch.Rgb(rgb)); }

        public void DrawSorted(IReadOnlyList<Extra> extras)
        {
            meeting.Reset(); if (ShowProps()) { PropsEnd(); return; }
            for (int k = 0; k < sorted; k++)
            {
                int i = (int)(keys[k] & uint.MaxValue);
                if (i < List.Count) { if (Solid && !welcomed.Contains(List[i])) Meet(List[i]); else Draw(List[i]); continue; }
                var x = extras[i - List.Count]; batch.Turned(x.Picture, x.At.x, x.At.y, x.Scale, x.Rotation, x.Flip, x.Tint);
            }
            if (Solid) { PropsEnd(); FiguresEnd(); Slow.Part("figures"); }
        }

        // drawOnGround_: laid on the square's own face, a pixel as large as one of the tile's
        private void DrawFlat(ObjectView v)
        {
            var s = v.Square; if (!s.HasFace) return; if (Solid) { SolidFlat(v); return; }
            var c = Picture(v, out _, out _); var p = baker.Raw(c); if (p == null) return;
            Vector2 a = cam.Project(s.X, s.Y), b = cam.Project(s.X + 1, s.Y), d = cam.Project(s.X + 1, s.Y + 1), e = cam.Project(s.X, s.Y + 1); float w = s.Own.W, h = s.Own.H;
            batch.Quad(p, a, b, d, e, Vector2.zero, new Vector2(w, 0), new Vector2(w, h), new Vector2(0, h), WorldBatch.White, WorldBatch.None, WorldBatch.Clamp);
        }

        // what is seen for the first time costs most: about 3 ms of it a frame, the rest comes with the next ones
        private readonly HashSet<ObjectView> welcomed = new HashSet<ObjectView>(); private readonly System.Diagnostics.Stopwatch meeting = new System.Diagnostics.Stopwatch();
        private void Meet(ObjectView v) { if (v != Player && meeting.Elapsed.TotalMilliseconds > 3) return; meeting.Start(); Draw(v); meeting.Stop(); welcomed.Add(v); }
        private void Draw(ObjectView v)
        {
            switch (v.Kind)
            {
                case ObjectView.Kinds.Wall: case ObjectView.Kinds.DoubleWall: DrawWall(v); return;
                case ObjectView.Kinds.ConnectedWall: case ObjectView.Kinds.CaveWall: DrawConnected(v); return;
                case ObjectView.Kinds.Player: if (Hidden(v)) return; break;
                case ObjectView.Kinds.Web: if (!v.WallFound && !(v.WallFound = FindWall(v))) return; break;
                case ObjectView.Kinds.Sign: DrawSign(v); return;
            }
            if (DrawModel(v)) return;
            DrawSprite(v);
            if (v.Kind == ObjectView.Kinds.Player)
            {
                if (v != Player) DrawName(v, v.E.Name, NameColor(v), v.E.Int(StatType.NumStars));
                else if (world.Info.Name == "Ocean Trench") DrawBreath(v);
            }
            else if (v.Kind == ObjectView.Kinds.Portal && v.NexusPortal) DrawName(v, v.E.Name, 0xFFFFFF, -1);
            else if (v.Kind == ObjectView.Kinds.Container) DrawContainer(v);
        }

        // Player.draw: the option that shows only locked, guild or party players
        private bool Hidden(ObjectView v)
        {
            if (hideList == 0 || v == Player || Player == null) return false;
            bool locked = Social?.Locked(v.E) ?? false, guild = GuildMate(v), party = PartyMember(v);
            return hideList == 1 ? !locked : hideList == 2 ? !guild : hideList == 3 ? !party : hideList == 4 && !locked && !guild && !party;
        }
        private bool GuildMate(ObjectView v) { string g = Player?.E.Text(StatType.GuildName); return !string.IsNullOrEmpty(g) && v.E.Text(StatType.GuildName) == g; }
        private bool PartyMember(ObjectView v) { int p = Player?.E.Int(StatType.Partyid) ?? 0; return p != 0 && v.E.Int(StatType.Partyid) == p; }
        private int NameColor(ObjectView v) => PartyMember(v) ? 0xD98EFF : GuildMate(v) ? 0xA6FF5D : v.E.Int(StatType.NameChosen) != 0 ? 0xFCDF00 : 0xFFFFFF;

        // ---- which picture (getTexture)

        private Cell Picture(ObjectView v, out Cell mask, out bool dead)
        {
            dead = false; mask = default; int seed;
            if (v.Death != null && v.Hp <= 0) { var t = v.Death.AtDeath(now, out seed); if (t != null) { dead = true; return CellOf(sprites.Of(t, seed), out mask); } }
            var tex = v.Texture; if (tex == null) return default;
            if (tex.Animated) return CellOf(Character(v, tex.Sheet, tex.Index), out mask);
            if (v.Animation != null) { var t = v.Animation.At(now, out seed); if (t != null) return CellOf(sprites.Of(t, seed), out mask); }
            return CellOf(sprites.Of(tex, v.E.Id), out mask);
        }

        private SpriteRef Character(ObjectView v, string sheet, int index)
        {
            var e = v.E; var action = CharAction.Stand; float phase = 0; bool player = v.Kind == ObjectView.Kinds.Player; int period = player ? e.AttackPeriod : 300; long since = (long)now - e.AttackStart;
            if (since < period && period > 0)
            {
                if (player || !v.Def.DontFaceAttacks) e.Facing = e.AttackAngle;
                phase = since % period / (float)period; action = CharAction.Attack;
            }
            else if (v.Moving)
            {
                int step = player ? (int)(3.5 / MoveSpeed(v)) : Even((int)(0.5 / Math.Sqrt(e.MoveX * e.MoveX + e.MoveY * e.MoveY))); if (step < 1) step = 1;
                if (player || Math.Abs(e.MoveX) > 1e-5f || Math.Abs(e.MoveY) > 1e-5f) { e.Facing = Mathf.Atan2(e.MoveY, e.MoveX); action = CharAction.Walk; }
                phase = now % step / (float)step;
            }
            return sprites.Character(sheet, index, e.Facing - cam.Angle, action, phase, out _);
        }
        private static int Even(int n) => n + (400 - n % 400);
        private static double MoveSpeed(ObjectView v) => v.Slowed ? 0.004 : (0.004 + v.E.Int(StatType.Speed) / 75.0 * (0.0096 - 0.004)) * (v.Speedy ? 1.35 : 1);

        private Cell PlayerPicture(ObjectView v, out Cell mask, ref int size)
        {
            if (v == Player && TeleportFrame(out var frame)) { size = 100; return CellOf(frame, out mask); }
            string sheet = v.Texture?.Sheet; int index = v.Texture?.Index ?? 0;
            if (v.Hexed)
            {
                if (v.HexedAs == null && data.Hexable.Count > 0) v.HexedAs = data.Hexable[random.Next(data.Hexable.Count)];
                var t = v.HexedAs?.Texture?.Pick(0); if (t != null && t.Animated) { sheet = t.Sheet; index = t.Index; }
            }
            else
            {
                // CharacterSkins.getSkin: a skin of another class gives this class's own look
                v.HexedAs = null; int skin = v.E.Int(StatType.Texture);
                if (skin != 0 && skins.TryGetValue(skin, out var s) && (s.MultiClass || s.ClassType == v.E.Type) && sprites.HasCharacter(s.Sheet, s.SheetIndex)) { sheet = s.Sheet; index = s.SheetIndex; }
            }
            return CellOf(Character(v, sheet, index), out mask);
        }

        // util/TeleportAnimation, ours only
        private static readonly int[][] teleports =
        {
            new[] { 92, 93, 94, 95, 109, 110, 111, 79, 4, 5, 6, 7, 8, 9, 10, 11 }, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 12, 13, 14, 15, 16, 17, 18, 19 }, new[] { 32, 33, 34, 35, 36, 37, 38, 39, 60, 61, 62, 63, 64, 65, 66, 67 },
        };
        private int teleport, teleportStart;
        public void StartTeleport(int id, int at) { teleport = id; teleportStart = at; }
        private bool TeleportFrame(out SpriteRef s)
        {
            s = default; if (teleport < 1 || teleport > teleports.Length) return false;
            int f = (now - teleportStart) / 80; if (f >= 16 || f < 0) { teleport = 0; return false; }
            s = sprites.Get(f >= 8 ? "custom32x32" : teleport == 1 ? "custom16x16" : "animations16x16", teleports[teleport - 1][f]); return s.Valid;
        }

        // ---- sprites

        /// <summary>The flat views, where very many shots fly: whoever matters is laid thinly over their glare once more, so that a boss is never lost in what he shoots.</summary>
        public void OverGlare(int shots)
        {
            if (Solid || shots < 50) return; var thin = new Color32(255, 255, 255, (byte)(Mathf.Clamp01((shots - 50) / 150f) * 120));
            foreach (var v in List) if (v.ShownIn == Time.frameCount && v.Shown != null && v.Shown.Alive && v.Def.IsEnemy && (v.Def.IsQuest || v.MaxHp >= 8000)) batch.Upright(v.Shown, v.Sprite.x, v.Sprite.y, v.Sprite.height, thin, WorldBatch.None, v.ShownGrown);
        }

        private void DrawSprite(ObjectView v)
        {
            int size = v.Size, glow = 0, tex1 = 0, tex2 = 0; byte low = 0, alpha = 255; Look.Flag flags = 0; Cell cell, mask;
            if (v.Kind == ObjectView.Kinds.Player)
            {
                cell = PlayerPicture(v, out mask, ref size); tex1 = v.E.Int(StatType.Tex1); tex2 = v.E.Int(StatType.Tex2); TryDyes(v, ref tex1, ref tex2);
                if (v.Hp < v.MaxHp * 0.2) low = (byte)(Math.Abs(Math.Sin(now / 200.0)) * 10);
                glow = v.E.Int(StatType.GlowColor); if (v.Cursed) flags |= Look.Flag.Red;
                if (v.Paused || v.Stasis || v.Petrified) flags |= Look.Flag.Grey; else if (v.Invisible) alpha = 102;
            }
            else if (v.Kind == ObjectView.Kinds.Merchant) { if (!Merchandise(v, out cell, out mask, out size, out alpha, out tex1, out tex2)) return; }
            else
            {
                cell = Picture(v, out mask, out bool dead);
                if (!dead) { if (v.Stasis) flags |= Look.Flag.Grey; glow = v.E.Int(StatType.GlowEnemyColor); }
                if (!dead && (v.Def.IsEnemy || glow != 0)) { if (v.Def.IsEnemy && v.Cursed) flags |= Look.Flag.Red; }
                else if (!dead) { tex1 = v.E.Int(StatType.Tex1, v.Def.Tex1); tex2 = v.E.Int(StatType.Tex2, v.Def.Tex2); }
            }
            if (hallucinating && v.Kind != ObjectView.Kinds.Merchant)
            {
                int wide = cell.Valid ? cell.W : 8; if (v.HallucinateAs < 0) v.HallucinateAs = random.Next(239);
                cell = CellOf(sprites.Get("lofiChar8x8", v.HallucinateAs), out _); mask = default; if (v.Kind != ObjectView.Kinds.Player && cell.Valid) size = (int)(v.Size * Math.Min(1.5, wide / (double)cell.W));
            }
            if (!cell.Valid) return;
            v.TextureHeight = cell.H; if (cell.W <= cell.H || v.Texture == null || !v.Texture.Animated) v.TextureWidth = cell.W;
            if (Solid) { SolidSprite(v, cell, mask, size, glow, tex1, tex2, flags, low, alpha); Above(v); return; }
            int baked = v.SizeToBake(size, now); float grown = size / (float)Math.Max(1, baked); glow = v.GlowToBake(glow, now);
            var p = baker.Get(new Look { Cell = cell, Mask = tex1 != 0 || tex2 != 0 ? mask : default, Size = baked, Glow = glow, Tex1 = tex1, Tex2 = tex2, Flags = flags, Low = low }); if (p == null) return;

            int sink = v.Square.Sink + v.E.Int(StatType.SinkLevel) / 4;
            if (sink > 0 && (v.Flying || v.Square.Object != null && v.Square.Object.Def.ProtectFromSink)) sink = 0;
            float w = p.W * grown, h = p.H * grown, x = v.Foot.x - (int)w / 2f, y = v.Foot.y - h + sink; v.Sprite = new Rect(x, y, w, h - sink);
            Color32 tint = WorldBatch.White, add = WorldBatch.None; tint.a = alpha; Flash(v, ref tint, ref add);
            batch.Upright(p, x, y, h - sink, tint, add, grown); v.Shown = p; v.ShownGrown = grown; v.ShownIn = Time.frameCount; Above(v);
        }

        /// <summary>Icons, name and health bar.</summary>
        private void Above(ObjectView v)
        {
            if (Tags) { bool p = v.Def.IsPlayer; if (!v.Paused && (v.Conditions0 | v.Conditions1) != 0 && !(p && v == Player && cam.First)) TagOf(v).Signs = true; if (v.Def.ShowName && !string.IsNullOrEmpty(v.E.Name)) TagName(v, v.E.Name, 0xFFFFFF, -1); if (hpBars && BarFor(v, p) && !v.Def.NoHealth && (v.Def.IsEnemy || p) && !v.Invincible && (p || !v.Invulnerable) && !v.Def.NoMiniMap && !(v == Player && cam.First)) TagOf(v).Bar = true; return; }
            if (!v.Paused && (v.Conditions0 | v.Conditions1) != 0) DrawConditions(v);
            if (v.Def.ShowName && !string.IsNullOrEmpty(v.E.Name)) DrawName(v, v.E.Name, 0xFFFFFF, -1);
            bool player = v.Def.IsPlayer;
            if (hpBars && BarFor(v, player) && !v.Def.NoHealth && (v.Def.IsEnemy || player) && !v.Invincible && (player || !v.Invulnerable) && !v.Def.NoMiniMap) DrawHpBar(v, player && v != Player ? 21 : 5);
        }

        // FlashDescription: 12 steps toward the colour and back; not on other players
        private void Flash(ObjectView v, ref Color32 tint, ref Color32 add)
        {
            var e = v.E; if (e.FlashRepeats <= 0 || e.FlashPeriod <= 0 || v.Def.IsPlayer && v != Player || now > e.FlashStart + (long)e.FlashPeriod * e.FlashRepeats || now < e.FlashStart) return;
            int level = (int)(Math.Sin((now - e.FlashStart) % e.FlashPeriod / (double)e.FlashPeriod * Math.PI) * 12 + 0.5); if (level <= 0) return;
            float k = level / 24f; byte keep = (byte)((1 - k) * 255); tint.r = tint.g = tint.b = keep;
            add = new Color32((byte)(k * (e.FlashColor >> 16 & 255)), (byte)(k * (e.FlashColor >> 8 & 255)), (byte)(k * (e.FlashColor & 255)), 0);
        }

        /// <summary>Our option hpBarsFor: all, enemies, self, self and enemies, allies.</summary>
        private bool BarFor(ObjectView v, bool player) => barsFor == 0 || (barsFor == 1 ? !player : barsFor == 2 ? v == Player : barsFor == 3 ? !player || v == Player : player && v != Player);

        private void DrawHpBar(ObjectView v, float below)
        {
            float x = v.Ground.x, y = v.Ground.y + below; const float w = 20, h = 5, edge = 1.2f; int hp = v.Hp, max = v.MaxHp;
            if (Ui.Modern)
            {
                float wide = Mathf.Clamp(20 * Mathf.Sqrt(v.Size / 100f * v.SizeMult), 18, 44), k2 = max > 0 ? Mathf.Clamp01(hp / (float)max) : 0; if (cam.First) { var top = cam.Project(v.E.X, v.E.Y, v.Z + 1.25 * v.Size / 100 * v.SizeMult); x = top.x; y = top.y; }
                batch.Pill(x - wide - 1, y - 0.4f, 2 * wide + 2, 5.4f, new Color32(8, 9, 12, 190)); if (k2 <= 0) return; bool friend = v.Def.IsPlayer; int full = v == Player || friend ? 0x46D07A : 0xE5484D;
                v.ShownHp = v.ShownHp < 0 || v.ShownHp < k2 ? k2 : Mathf.MoveTowards(v.ShownHp, k2, Time.unscaledDeltaTime * 0.6f); if (v.ShownHp > k2 + 0.004f) batch.Pill(x - wide, y + 0.6f, 2 * wide * v.ShownHp, 3.4f, new Color32(255, 226, 170, 235)); // what was just lost lingers
                batch.Pill(x - wide, y + 0.6f, 2 * wide * k2, 3.4f, WorldBatch.Rgb(friend ? k2 > 0.5f ? full : k2 > 0.25f ? 0xF2A33A : 0xE5484D : full)); return;
            }
            batch.Rect(x - w - edge, y - edge, 2 * (w + edge), h + 2 * edge, WorldBatch.Rgb(0x111111)); if (hp <= 0 || max <= 0) return;
            float k = hp / (float)max;
            batch.Rect(x - w, y, 2 * w * k, h, WorldBatch.Rgb(k > 0.5f ? Lerp(0x10FF00, 0xFF8800, (1 - k) / 0.5f) : Lerp(0xFF8800, 0xFF0000, (0.5f - k) / 0.5f)));
        }
        private static int Lerp(int a, int b, float t)
        {
            t = Mathf.Clamp01(t); int C(int s) => (int)((a >> s & 255) + ((b >> s & 255) - (a >> s & 255)) * t);
            return C(16) << 16 | C(8) << 8 | C(0);
        }

        private void DrawBreath(ObjectView v)
        {
            float x = v.Ground.x, y = v.Ground.y + 13; int breath = v.E.Int(StatType.Breath, -1);
            batch.Rect(x - 21, y - 1, 42, 7, WorldBatch.Rgb(0x000044)); if (breath > 0 && breath <= 100) batch.Rect(x - 20, y, breath / 100f * 40, 5, WorldBatch.Rgb(0x3399FF));
        }

        private void DrawName(ObjectView v, string name, int rgb, int stars)
        {
            if (string.IsNullOrEmpty(name)) return; if (Tags) { TagName(v, name, rgb, stars); return; }
            if (v.Label == null || !v.Label.Alive || v.LabelText != name || v.LabelColor != rgb || v.LabelStars != stars || v.LabelScale != text.Scale)
            { v.LabelText = name; v.LabelColor = rgb; v.LabelStars = stars; v.LabelScale = text.Scale; v.Label = text.Name(name, rgb, stars, data.Classes.Count); if (v.Label == null) return; }
            batch.Upright(v.Label, Snap(v.Ground.x - (int)(v.Label.UnitsWide / 2 + 1), cam.Left), Snap(v.Ground.y, cam.Top), 30, WorldBatch.White, WorldBatch.None);
        }
        /// <summary>To a whole screen pixel, so text stays sharp.</summary>
        private float Snap(float x, float origin) => Mathf.Round((x - origin) * cam.PixelsPerUnit) / cam.PixelsPerUnit + origin;

        // ---- ConditionEffect's icons: cells of lofiInterface2, or of lofiInterfaceBig where the number is negative (-1 - cell)

        private static readonly int[][] icons0 =
        {
            null, new[] { 32 }, new[] { 34, 35, 36, 37 }, new[] { 1 }, new[] { 39 }, new[] { 44 }, new[] { 45 }, new[] { 41 }, new[] { 42 }, new[] { 43 }, new[] { 2 }, null, null, new[] { 53, 54 }, new[] { 0 }, new[] { 46 },
            null, new[] { 47 }, new[] { 49 }, new[] { 50 }, null, null, null, null, new[] { 17 }, new[] { 16 }, new[] { 55 }, new[] { 42 }, new[] { 0 }, new[] { 56 }, new[] { 57 }, null,
        };
        private static readonly int[] icons1 = { 99, 99, 99, 99, 99, 99, 58, 58, -33, -34, -35, -36, -37, -39, -40, -38, 33, 59, 60, -49, -50, -51, -52, -53, -55, -56, -54, 62, 99, 18, 99, 99 };

        private readonly List<Picture> icons = new List<Picture>();
        private void DrawConditions(ObjectView v)
        {
            icons.Clear(); int turn = now / 500; uint a = v.Conditions0, b = v.Conditions1;
            for (int i = 0; i < 32 && a >> i != 0; i++) if ((a >> i & 1) != 0 && icons0[i] != null) Icon("lofiInterface2", icons0[i][turn % icons0[i].Length]);
            for (int i = 0; i < 32 && b >> i != 0; i++) if ((b >> i & 1) != 0 && icons1[i] != 99) { if (icons1[i] < 0) Icon("lofiInterfaceBig", -1 - icons1[i]); else Icon("lofiInterface2", icons1[i]); }
            if (smallIcons) { for (int i = 0; i < icons.Count; i++) { var p = icons[i]; float half = p.W / 2f; batch.Turned(p, v.Foot.x + (i - (icons.Count - 1) / 2f) * half, v.Sprite.y - p.H / 8f, .5f, 0, false, WorldBatch.White); } return; }
            for (int i = 0; i < icons.Count; i++) { var p = icons[i]; batch.Upright(p, v.Foot.x - p.W * icons.Count / 2f + i * p.W, v.Sprite.y - p.H / 2f, p.H, WorldBatch.White, WorldBatch.None); }
        }
        private void Icon(string sheet, int index) { var p = baker.Get(new Look { Cell = CellOf(sprites.Get(sheet, index), out _), Flags = Look.Flag.Icon }); if (p != null) icons.Add(p); }

        // ---- containers and merchants

        private void DrawContainer(ObjectView v)
        {
            if (Tags && v.Loot) { if (lootFrame != Time.frameCount) { lootFrame = Time.frameCount; loot.Clear(); } loot.Add(v); }
            if (!v.Loot)
            {
                int full = 0; for (int i = 0; i < 8; i++) { int item = v.E.Item(i); if (item != -1 && item != 0) full++; }
                DrawName(v, counts[full], 0xFFFFFF, -1);
            }
            if (preview == 0 || !v.Loot && previewScope != 1 || preview != 1 && !v.Sprite.Contains(Mouse)) return;
            int last = -1; float wide = 0, high = 0;
            for (int i = 0; i < 8; i++) { var p = Item(v.E.Item(i), 50, true); if (p == null) continue; last = i; wide = Math.Max(wide, p.W); high = Math.Max(high, p.H); }
            if (last < 0) return;
            float w = 72 + wide, h = last / 4 * 24 + high; int x = (int)(v.Sprite.center.x - w / 2), y = (int)(v.Sprite.y - h + 20);
            for (int i = 0; i <= last; i++) { var p = Item(v.E.Item(i), 50, true); if (p != null) batch.Upright(p, x + i % 4 * 24, y + i / 4 * 24, p.H, WorldBatch.White, WorldBatch.None); }
        }
        private static readonly string[] counts = { "0/8", "1/8", "2/8", "3/8", "4/8", "5/8", "6/8", "7/8", "8/8" };

        // Parameters.itemTypes16: drawn at half size like those 16 pixels high
        private static readonly int[] items16 = { 5473, 5474, 5475, 5476, 10939, 19494, 19531, 6347, 5506 };
        private static bool Half(ObjectDef d, Cell c) => c.H == 16 || Array.IndexOf(items16, d.Type) >= 0;

        // ObjectLibrary.getRedrawnTextureFromType: a masked item (cloth, dye) shows its own Tex1 and Tex2
        private Picture Item(int type, int size, bool large)
        {
            var d = type <= 0 ? null : data.Object(type); if (d == null) return null;
            var c = CellOf(sprites.Of(d), out var mask); if (!c.Valid) return null;
            return baker.Get(new Look { Cell = c, Mask = mask, Tex1 = d.Tex1, Tex2 = d.Tex2, Size = Half(d, c) ? size / 2 : size, Flags = large ? Look.Flag.Large : 0 });
        }

        private bool Merchandise(ObjectView v, out Cell cell, out Cell mask, out int size, out byte alpha, out int tex1, out int tex2)
        {
            cell = mask = default; size = 100; alpha = 255; tex1 = tex2 = 0; int type = v.E.Int(StatType.MerchandiseType, -1); var d = type < 0 ? null : data.Object(type); if (d == null) return false;
            if (v.MerchantType != type) { v.MerchantType = type; v.MerchantSince = v.E.Int(StatType.MerchandiseMinsLeft) == int.MaxValue ? now : now - 10000; }
            float t = (now - v.MerchantSince) / 500f; // a new offer fades in while it swells to 150 % and back
            if (t < 1) { alpha = (byte)(255 * t); size = (int)(100 + 50 * Mathf.Sin(t * Mathf.PI / 2)); } else if (t < 2) size = (int)(150 - 50 * (1 - Mathf.Cos((t - 1) * Mathf.PI / 2)));
            cell = CellOf(sprites.Of(d), out mask); tex1 = d.Tex1; tex2 = d.Tex2; if (cell.Valid && Half(d, cell)) size /= 2;
            return cell.Valid;
        }

        // Player.getNearbyMerchant: standing at a dye shows how it would look
        private void TryDyes(ObjectView v, ref int tex1, ref int tex2)
        {
            foreach (var m in merchants)
            {
                float dx = m.E.X - v.E.X, dy = m.E.Y - v.E.Y; if (dx * dx + dy * dy >= 1) continue;
                var x = m.MerchantType < 0 ? null : data.Object(m.MerchantType)?.Xml; if (x == null || (string)x.Element("Activate") != "Dye") return;
                var d = data.Object(m.MerchantType); if (x.Element("Tex1") != null) tex1 = d.Tex1; if (x.Element("Tex2") != null) tex2 = d.Tex2; return;
            }
        }

        private void DrawSign(ObjectView v)
        {
            if (string.IsNullOrEmpty(v.E.Name)) return;
            if (v.Label == null || !v.Label.Alive || v.LabelText != v.E.Name || v.LabelScale != text.Scale) { v.LabelText = v.E.Name; v.LabelScale = text.Scale; v.Label = text.Sign(v.E.Name, v.Size); if (v.Label == null) return; }
            var p = v.Label; batch.Upright(p, Snap(v.Foot.x - p.UnitsWide / 2, cam.Left), Snap(v.Foot.y - p.UnitsHigh, cam.Top), p.UnitsHigh, WorldBatch.White, WorldBatch.None);
        }

        // ---- things with faces

        private bool DrawModel(ObjectView v)
        {
            if (!v.ShapeTried)
            {
                v.ShapeTried = true;
                if (v.Kind == ObjectView.Kinds.Stalagmite) v.Shape = WorldShape.Stalagmite(random);
                else if (v.Def.Model != null) { var m = sprites.Shape(v.Def.Model); if (m != null) v.Shape = WorldShape.Model(m, v.Kind == ObjectView.Kinds.Web ? webTurn : v.Degrees); }
            }
            if (v.Shape == null) return false;
            if (Solid) { SolidShape(v, Picture(v, out _, out _)); return true; }
            v.Shape.Draw(batch, cam, baker, v.E.X, v.E.Y, Picture(v, out _, out _), v.Color, null); return true;
        }

        // SpiderWeb.findWall: it hangs from the wall beside it
        private float webTurn;
        private bool FindWall(ObjectView v)
        {
            int x = (int)v.E.X, y = (int)v.E.Y; bool Wall(int px, int py) { var s = ground.At(px, py); return s?.Object != null && s.Object.IsWall; }
            webTurn = v.Degrees; if (Wall(x - 1, y)) return true;
            webTurn = 90; if (Wall(x, y - 1)) return true;
            webTurn = 180; if (Wall(x + 1, y)) return true;
            webTurn = 270; return Wall(x, y + 1);
        }

        private static readonly int[] wallX = { 0, 1, 0, -1 }, wallY = { -1, 0, 1, 0 };
        private static readonly float[] wallShade = MakeWallShades();
        private static float[] MakeWallShades()
        {
            var light = new Vector3(1, 3, 2).normalized; var r = new float[5];
            for (int i = 0; i < 4; i++) r[i] = 0.75f + 0.25f * Mathf.Max(0, Vector3.Dot(new Vector3(wallX[i], wallY[i], 0), light));
            r[4] = 0.75f + 0.25f * light.z; return r;
        }

        /// <summary>Wall and DoubleWall: the sides turned to us, black toward other walls and unseen squares, then the top.</summary>
        private void DrawWall(ObjectView v)
        {
            if (v.Texture == null) return;
            int x = (int)v.E.X, y = (int)v.E.Y, high = v.Kind == ObjectView.Kinds.DoubleWall ? 2 : 1; if (Solid) { SolidWall(v, high); return; }
            if (now >= v.NextWallCheck)
            {
                bool any = false;
                for (int i = 0; i < 4; i++)
                {
                    var s = world.Inside(x + wallX[i], y + wallY[i]) ? ground.At(x + wallX[i], y + wallY[i]) : null;
                    if (s == null || !s.HasTexture) { v.WallState[i] = 1; any = true; } else v.WallState[i] = (byte)(s.Object != null && s.Object.IsWall && !s.Object.E.Dead ? 2 : 0);
                }
                v.NextWallCheck = any ? now : now + 300 + (v.E.Id & 127);
            }
            var side = baker.Raw(Picture(v, out _, out _));
            for (int i = 0; i < 4; i++)
            {
                // the corners from the outside: left top to right top
                int lx = i == 1 || i == 2 ? x + 1 : x, ly = i >= 2 ? y + 1 : y, rx = i == 0 || i == 1 ? x + 1 : x, ry = i == 1 || i == 2 ? y + 1 : y;
                for (int level = high; level > 0; level--)
                {
                    Vector2 a = cam.Project(lx, ly, level), b = cam.Project(rx, ry, level), c = cam.Project(rx, ry, level - 1), d = cam.Project(lx, ly, level - 1);
                    if ((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) > 0) break; // turned away
                    if (v.WallState[i] != 0 || side == null) batch.Quad(null, a, b, c, d, default, default, default, default, new Color32(0, 0, 0, 255), WorldBatch.None, WorldBatch.Solid);
                    else Whole(side, a, b, c, d, wallShade[i]);
                }
            }
            var top = baker.Raw(CellOf(sprites.Of(v.Def.Top, v.E.Id), out _)); if (top == null) return;
            Whole(top, cam.Project(x, y, high), cam.Project(x + 1, y, high), cam.Project(x + 1, y + 1, high), cam.Project(x, y + 1, high), wallShade[4]);
        }

        private void Whole(Picture p, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float shade)
        {
            byte s = (byte)(shade * 255);
            batch.Face(p, a, b, c, d, Vector2.zero, new Vector2(p.W, 0), new Vector2(p.W, p.H), new Vector2(0, p.H), new Color32(s, s, s, 255), WorldBatch.Clamp);
        }

        private void DrawConnected(ObjectView v)
        {
            int type = v.E.Int(StatType.Connect, -1);
            if (type != v.ConnectType) { v.ConnectType = type; v.Shape = null; v.ShapeTried = false; }
            if (!v.ShapeTried) { v.ShapeTried = true; if (WorldShape.Pick(type, out int shape, out int turns)) v.Shape = v.Kind == ObjectView.Kinds.CaveWall ? WorldShape.CaveWall((int)v.E.X, (int)v.E.Y, shape, turns, random) : Fence(v, shape, turns); }
            if (v.Shape == null) return;
            if (Solid) { SolidShape(v, CellOf(sprites.Of(v.Texture, v.E.Id), out _)); return; }
            asked = v; v.Shape.Draw(batch, cam, baker, v.E.X, v.E.Y, CellOf(sprites.Of(v.Texture, v.E.Id), out _), 0, unseen);
        }

        // ConnectedObject.draw: a face toward a square we have not seen is black
        private bool Unseen(WorldShape.Face f)
        {
            if (f.LookX == 0 && f.LookY == 0) return false;
            var s = ground.At((int)(asked.E.X + f.LookX), (int)(asked.E.Y + f.LookY)); return s == null || !s.HasTexture;
        }

        private static readonly string[] topNames = { "DotTexture", "ShortLineTexture", "LTexture", "LineTexture", "TTexture", "CrossTexture" };
        private WorldShape Fence(ObjectView v, int shape, int turns)
        {
            var x = v.Def.Xml; float Num(string n, float none) => x.Element(n) == null ? none : (float)Data.Xml.ToNumber(x.Element(n).Value);
            float foot = 0.5f - Num("BaseIndent", 0), head = x.Element("TopIndent") == null ? 0.25f : 0.5f - Num("TopIndent", 0), high = Num("Height", 1);
            var t = x.Element(topNames[shape]); Cell top = default;
            if (t != null) top = CellOf(sprites.Get(((string)t.Element("File"))?.Trim(), Data.Xml.ToInt((string)t.Element("Index"))), out _);
            return WorldShape.ConnectedWall(shape, turns, foot, head, high, top, x.Element("NoWallTextureRepeat") == null, x.Element("NoTopTextureRepeat") == null);
        }
    }
}
