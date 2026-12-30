using System;
using System.Collections.Generic;
using System.IO;
using RotfReborn.Magic;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// Part "world": the port of map/Map's drawing. Tick places the camera; after every part has ticked, Render draws the frame in the AIR client's
    /// order: ground, flat objects, shadows, objects by depth, shots, upper ground layers, overlays, balloons and texts, arrows.
    /// </summary>
    [GameSystem(100)]
    public sealed class WorldViewSystem : GameSystem, IWorldView
    {
        private const int Layer = 31; // only our camera looks at it
        private readonly WorldCamera cam = new WorldCamera(); private readonly System.Random random = new System.Random();
        private WorldAtlas atlas; private PixelSource source; private SpriteBaker baker; private WorldBatch batch; private WorldFont font; private WorldText text; private WorldGround ground; private WorldObjects objects; private WorldOverlay overlay; private WorldBackground background;
        private Material material, over; private MagicView magic; private Scene3D scene; private bool Solid => scene != null && scene.On; /// <summary>Whether the world is drawn as a real 3D one just now.</summary>
        internal bool Deep => Solid; internal PixelSource Pixels => source; private readonly int gallery = GalleryPage(); private WorldDriver driver; private IOptions options; private IInput input; private IInventory inventory; private ISocial social; private ISprites sprites; private IGameData data;
        private World world; private float angle = 7 * Mathf.PI / 4, jitter; private bool jittering, placed; private double followX, followY; private int frame;
        private readonly List<WorldObjects.Extra> extras = new List<WorldObjects.Extra>(), shots = new List<WorldObjects.Extra>(); private readonly List<long> shotOrder = new List<long>(); private long[] shotKeys = new long[256];
        private readonly List<Vector3> shotShadows = new List<Vector3>(); private readonly List<int> shotShadowColors = new List<int>(); private readonly List<Entity> hoveredPlayers = new List<Entity>();
        private static readonly int viewId = Shader.PropertyToID("_View"), greyId = Shader.PropertyToID("_Grey");

        protected override void Init()
        {
            Ctx.Provide<IWorldView>(this);
            Ctx.Packets.On<Text>(OnText); Ctx.Packets.On<Notification>(OnNotification);
            Ctx.Packets.On<ReceiveUniversal>(p => { if (p.ActionId == 1) objects?.StartTeleport(p.ActionType, Ctx.Now); });
        }

        public override void Start()
        {
            options = Ctx.Get<IOptions>(); input = Ctx.Get<IInput>(); social = Ctx.Get<ISocial>(); inventory = Ctx.Get<IInventory>(); sprites = Ctx.Get<ISprites>(); data = Ctx.Get<IGameData>();
            var root = new GameObject("World view"); UnityEngine.Object.DontDestroyOnLoad(root); root.layer = Layer;
            Camera = root.AddComponent<Camera>(); Camera.orthographic = true; Camera.clearFlags = CameraClearFlags.SolidColor; Camera.backgroundColor = Color.black; Camera.cullingMask = 1 << Layer; Camera.depth = -10; Camera.allowHDR = false; Camera.allowMSAA = true;
            Camera.nearClipPlane = -1; Camera.farClipPlane = 1; Camera.useOcclusionCulling = false;
            foreach (var c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude)) if (c != Camera) c.cullingMask &= ~(1 << Layer);
            QualitySettings.antiAliasing = 4; // Flash smooths the edges of turned squares and walls
            driver = root.AddComponent<WorldDriver>(); driver.Render = Render;
            if (sprites == null || data == null) { Debug.LogError("The world needs the data part"); return; }
            atlas = new WorldAtlas(); source = new PixelSource(); baker = new SpriteBaker(atlas, source, (sheet, i) => SheetCell(sheet, i)); batch = new WorldBatch(atlas);
            font = new WorldFont(); font.Load(Path.Combine(Application.streamingAssetsPath, "Fonts", "MyriadProBold.bin")); text = new WorldText(atlas, font);
            var blender = new TileBlender(t => data.Ground(t), TileCell, SheetCell); ground = new WorldGround(baker, blender, t => data.Ground(t), TileCell);
            objects = new WorldObjects(batch, cam, baker, ground, text, sprites, data) { Options = options, Social = social };
            overlay = new WorldOverlay(batch, cam, text, baker, objects, sprites, data) { Options = options, Social = social }; background = new WorldBackground(baker, SheetCell);
            material = new Material(Resources.Load<Shader>("World")) { mainTexture = atlas.Texture, hideFlags = HideFlags.HideAndDontSave };
            root.AddComponent<MeshFilter>().sharedMesh = batch.Mesh; var r = root.AddComponent<MeshRenderer>(); over = new Material(material) { hideFlags = HideFlags.HideAndDontSave, renderQueue = 3003 }; r.sharedMaterials = new[] { material, over }; magic = new MagicView(cam); magic.Start(root); Ctx.Provide(magic); scene = new Scene3D(cam, baker, atlas, t => data.Ground(t)); objects.Scene = scene; if ((options?.Get("worldLook", 0f) ?? 0) == 0) scene.Prepare(root); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.allowOcclusionWhenDynamic = false;
            r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            angle = options?.Get("cameraAngle", angle) ?? angle;
        }

        private static int GalleryPage() { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-gallery"); return i < 0 ? -1 : i + 1 < a.Length && int.TryParse(a[i + 1], out int n) ? n : 0; }
        private Cell SheetCell(string sheet, int index) { var s = sprites.Get(sheet, index); return s.Valid ? baker.CellOf(s.Texture, s.Uv, s.Width, s.Height) : default; }
        private Cell TileCell(TextureDef t, int seed) { var s = sprites.Of(t, seed); return s.Valid ? baker.CellOf(s.Texture, s.Uv, s.Width, s.Height) : default; }

        public override void EnterWorld()
        {
            Leave(); if (ground == null) return; Slow.Part("e.leave");
            world = Ctx.World; world.TileChanged += ground.Changed; world.Added += OnAdded; world.Removed += OnRemoved;
            ground.Enter(world); Slow.Part("e.ground"); scene.Enter(); scene.Indoors = world.Info.Width < 1000 && Array.IndexOf(outdoors, world.Info.Name) < 0; objects.Enter(world); overlay.Enter(world); Slow.Part("e.objects"); background.Enter(world.Info.Background); Slow.Part("e.background"); jittering = false; jitter = 0; placed = false;
            angle = options?.Get("cameraAngle", angle) ?? angle;
        }
        private static readonly string[] outdoors = { "Nexus", "Vault", "Market", "Guild Hall", "GuildHall", "Realm", "Pet Yard", "Daily Quest Room", "Beachzone", "Tutorial", "Arena" };
        public override void LeaveWorld() { Leave(); options?.Set("cameraAngle", angle); }
        public override void Quit() { options?.Set("cameraAngle", angle); batch?.Dispose(); magic?.Dispose(); scene?.Dispose(); }

        private void Leave()
        {
            if (world == null) return;
            world.TileChanged -= ground.Changed; world.Added -= OnAdded; world.Removed -= OnRemoved; world = null; placed = false; extras.Clear(); shots.Clear(); magic?.Clear();
        }
        private void OnAdded(Entity e) => objects.Add(e);
        private void OnRemoved(Entity e) { if (objects.ById.TryGetValue(e.Id, out var v)) overlay.Forget(v); objects.Remove(e); }

        // ---- camera

        /// <summary>Screen pixels per map unit: the window's size times mscale (the /mscale command). The AIR client keeps tiles at a fixed size instead.</summary>
        private float PixelsPerUnit
        {
            get
            {
                return StageUi.WorldPixels * (zoom > 0 ? zoom : ZoomGoal);
            }
        }

        private float ZoomGoal => Mathf.Clamp((options?.Get("mscale", 1f) ?? 1) * Mathf.Max(1, WorldObjects.ShowcaseZoom), 0.5f, 8);
        private float zoom; // on its way to the goal

        public override void Tick(int now, int dt)
        {
            zoom = zoom > 0 && placed ? Controls.Zoom.Glide(zoom, ZoomGoal, dt) : ZoomGoal;
            extras.Clear(); shots.Clear(); shotOrder.Clear(); shotShadows.Clear(); shotShadowColors.Clear();
            var me = world?.Player; if (me == null) return;
            if (jittering) jitter = Mathf.Min(0.5f, jitter + dt * 0.5f / 10000);
            double x = me.X, y = me.Y; if (jittering) { x += (random.NextDouble() * 2 - 1) * jitter; y += (random.NextDouble() * 2 - 1) * jitter; }
            bool solid = (options?.Get("worldLook", 0f) ?? 0) == 0;
            if (solid)
            {
                // the 3D camera follows a moment behind, and trembles when a blow lands near us
                bool eyes = FirstPerson.On; double fx = me.X - followX, fy = me.Y - followY; if (!placed || eyes || fx * fx + fy * fy > 9) { followX = me.X; followY = me.Y; } else { double k = 1 - Math.Exp(-dt * 0.016); followX += fx * k; followY += fy * k; }
                magic.Quake = Mathf.Max(0, magic.Quake - dt * 0.004f); float q = magic.Quake * magic.Quake * (eyes ? 0.03f : 0.09f), t = now * 0.045f; x += followX - me.X + q * Mathf.Sin(t * 1.7f); y += followY - me.Y + q * Mathf.Cos(t * 2.3f);
            }
            cam.Configure(x, y, angle, UnityEngine.Screen.width, UnityEngine.Screen.height, PixelsPerUnit, options?.Get("centerOnPlayer", true) ?? true, FirstPerson.PanelRoom * StageUi.Scale); placed = true; atlas.Frame = frame + 1;
            scene.Detail = options?.Get("worldDetail", 0) ?? 0; scene.Begin(solid, driver.gameObject, now); bool even = solid && !Slow.Off("smooth"); if (Camera.allowMSAA == even) Camera.allowMSAA = !even; /* over the finished 3D picture lie only shots, texts and bars, whose edges are soft of themselves: smoothing them again cost a weak card a sixth of its frame */ if (!solid) cam.Flat(); else if (FirstPerson.On) { float walk = me.MoveX != 0 || me.MoveY != 0 ? 0.022f * Mathf.Sin(now * 0.013f) : 0.004f * Mathf.Sin(now * 0.002f); cam.Eyes(FirstPerson.Pitch + HandMoves.Nod, 0.86f + Scene3D.Hill(x, y) + walk - (me.Int(StatType.SinkLevel) > 0 ? 0.15f : 0), FirstPerson.Fov); } else cam.Orbit(56 * Mathf.Deg2Rad, 21); magic.Lights = solid ? scene.Lights : null; magic.Marks = solid ? scene.Marks : null; if (solid) scene.Lights.Add(new Light3 { At = Scene3D.At(me.X, me.Y, 1.6), Reach = scene.Indoors ? 8 : 6, Color = new Color(1, 0.82f, 0.6f) * (scene.Indoors ? 1.5f : 0.45f) });
            magic.Begin((options?.Get("magicShots", 0f) ?? 0) == 0, options?.Get("magicGlow", 0.5f) ?? 0.5f, now); if (gallery >= 0) magic.Gallery(gallery);
        }

        public Camera Camera { get; private set; }
        public float CameraAngle { get => angle; set => angle = value; }
        public void ResetCamera() => angle = options?.Get("defaultCameraAngle", 7 * Mathf.PI / 4) ?? 7 * Mathf.PI / 4;
        public void StartJitter() { jittering = true; jitter = 0; }
        /// <summary>Screen pixels in 600 stage units: the window height, unless it is narrower than 4:3.</summary>
        private static float StagePixels => StageUi.Scale * 600;
        public float StagePerUnit => cam.StagePerUnit(StagePixels);
        public Vector2 PlayerStage => cam.ToStage(cam.Tilted && world?.Player != null ? cam.Project(world.Player.X, world.Player.Y) : Vector2.zero, StagePixels);
        public Vector2 Aim(Vector2 stage, float z = 0)
        {
            if (!cam.Tilted || world?.Player == null) return (stage - PlayerStage) / Mathf.Max(1e-3f, StagePerUnit);
            Vector2 w = cam.Unproject(cam.FromStage(stage, StagePixels), z); float dx = w.x - world.Player.X, dy = w.y - world.Player.Y, c = Mathf.Cos(angle), s = Mathf.Sin(angle); return new Vector2(dx * c + dy * s, dy * c - dx * s) * WorldCamera.Tile;
        }
        public Vector2 WorldToStage(float x, float y, float z = 0) => cam.ToStage(cam.Project(x, y, z), StagePixels);
        public Vector2 StageToWorld(Vector2 stage) => cam.Unproject(cam.FromStage(stage, StagePixels));
        public bool IsDrawn(Entity e) => e != null && objects != null && objects.ById.TryGetValue(e.Id, out var v) && v.Drawn;

        // ---- other parts' drawing

        public void DrawSprite(SpriteRef s, float x, float y, float z, float size, float rotation, Color tint, bool flip = false)
        {
            if (!placed || !s.Valid || size <= 0) return;
            var ground0 = cam.Project(x, y); if (!Near(ground0)) return;
            var p = baker.Raw(baker.CellOf(s.Texture, s.Uv, s.Width, s.Height)); if (p == null) return;
            extras.Add(new WorldObjects.Extra { Picture = p, Ground = ground0, At = cam.Tilted ? cam.Project(x, y, z) : new Vector2(ground0.x, ground0.y - z * WorldCamera.Tile), Scale = 5 * size / 100 * cam.ScaleAt(x, y, z), Rotation = rotation, Flip = flip, Tint = tint });
        }

        public void DrawProjectile(in WorldSprite s)
        {
            if (!placed || !s.Sprite.Valid || s.Size <= 0) return;
            var at = cam.Project(s.X, s.Y); if (!Near(at)) return;
            var p = baker.Get(new Look { Cell = baker.CellOf(s.Sprite.Texture, s.Sprite.Uv, s.Sprite.Width, s.Sprite.Height), Size = (int)s.Size, Glow = s.GlowRgb, Flags = Look.Flag.Large }); if (p == null) return;
            shotOrder.Add((long)s.SortKey << 32 | (uint)shots.Count);
            shots.Add(new WorldObjects.Extra { Picture = p, Ground = at, At = cam.Tilted ? cam.Project(s.X, s.Y, s.Z) : new Vector2(at.x, at.y - s.Z * WorldCamera.Tile), Scale = cam.ScaleAt(s.X, s.Y, s.Z), Rotation = s.Rotation, Flip = s.Flip, Tint = s.Tint });
            if (s.ShadowSize > 0) { shotShadows.Add(new Vector3(at.x, at.y, s.Size / 100f * (s.ShadowSize / 100f))); shotShadowColors.Add(s.ShadowRgb); }
        }
        private bool Near(Vector2 p) => p.x > cam.Left - 100 && p.x < cam.Right + 100 && p.y > cam.Top - 100 && p.y < cam.Bottom + 200;

        // ---- texts

        public void StatusText(Entity e, string s, int rgb, int lifetimeMs, int delayMs = 0, bool randomized = false) => overlay?.AddStatus(e, s, rgb, lifetimeMs, delayMs, randomized);
        public void QueueText(Entity e, string s, int rgb, int lifetimeMs, int delayMs = 0) => overlay?.AddQueued(e, s, rgb, lifetimeMs, delayMs);
        public void SpeechBalloon(Entity e, string s, int back, int outline, int textRgb, int seconds, bool hideable = true) => overlay?.AddBalloon(e, s, back, outline, textRgb, seconds, hideable);

        // GameServerConnection.onText: the balloon; the chat line is the social part's
        private void OnText(Text p)
        {
            if (p.ObjectId < 0 || p.BubbleTime == 0 || !Ctx.World.Entities.TryGetValue(p.ObjectId, out var e)) return;
            BalloonColors(e, p.Recipient, out int back, out int line, out int rgb);
            SpeechBalloon(e, p.Message, back, line, rgb, p.BubbleTime);
        }
        private static void BalloonColors(Entity e, string to, out int back, out int line, out int rgb)
        {
            if (e.Def != null && e.Def.IsEnemy) { back = 5644060; line = 16549442; rgb = 13484223; }
            else if (to == "*Guild*") { back = 4098560; line = 10944349; rgb = 13891532; }
            else if (to == "*Party*") { back = 0x8D5CA5; line = 14257919; rgb = 16772846; } // the party colour darkened by 0.35
            else if (!string.IsNullOrEmpty(to)) { back = 2493110; line = 61695; rgb = 13880567; }
            else { back = 14802908; line = 16777215; rgb = 5526612; }
        }

        private void OnNotification(Notification p)
        {
            if (!Ctx.World.Entities.TryGetValue(p.ObjectId, out var e)) return;
            if (e == Ctx.World.Player) { if (p.Message == "Quest Complete!") overlay?.QuestCompleted(Ctx.Now); }
            else if (!(e.Def != null && e.Def.IsEnemy) && (options?.Get("noAllyNotifications", false) ?? false)) return;
            QueueText(e, p.Message, p.Color, 1000);
        }

        // ---- the frame

        private double drawMs; private int drawn; private long garbage;
        /// <summary>For "-stats": what the drawing costs.</summary>
        internal string Stats { get { string r = $"world {drawMs / Math.Max(1, drawn):F2} ms a frame, {batch?.Quads} quads, {objects?.List.Count} objects, {atlas?.Baked} pictures baked, {atlas?.Evicted} dropped, {magic?.Stats}, {scene?.Drawn} solids, {scene?.Bodies.Count} bodies, {objects?.Props.Drawn} props of {objects?.Props.Count} models with {objects?.Props.Triangles} triangles, {garbage / Math.Max(1, drawn)} bytes of garbage a frame"; drawMs = 0; drawn = 0; garbage = 0; return r; } }

        private void Render() { long from = System.Diagnostics.Stopwatch.GetTimestamp(); long heap = GC.GetTotalMemory(false); Frame(); garbage += Math.Max(0, GC.GetTotalMemory(false) - heap); LastMs = (System.Diagnostics.Stopwatch.GetTimestamp() - from) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; drawMs += LastMs; drawn++; }
        internal double LastMs { get; private set; } internal string FigureStats => objects?.FigureStats; internal string FigureShares => objects?.LastShares;

        private void Frame()
        {
            if (batch == null) return;
            batch.Begin(); int now = Ctx.Now; var me = objects.Player; bool on = placed && world != null && me != null && Ctx.Screen == Screen.Game;
            if (on) try
            {
                frame++; text.Scale = StageUi.WorldPixels * ZoomGoal; /* names are drawn once for where a zoom ends, not at each step of its glide */ batch.Lap = 0.35f / cam.PixelsPerUnit; objects.Mouse = Mouse();
                Slow.Start(); if (Solid) ground.Visit(scene, frame, me.E.X, me.E.Y);
                else { background.Draw(batch, cam, now); ground.Draw(batch, cam, frame, now, me.E.X, me.E.Y); }
                Slow.Part("ground"); objects.Begin(frame, now, extras);
                if (!Solid) objects.DrawShadows(); for (int i = 0; i < shotShadows.Count; i++) objects.DrawShadow(shotShadows[i], shotShadows[i].z, shotShadowColors[i]);
                Slow.Part("sort"); objects.DrawSorted(extras); Slow.Part("objects"); DrawShots(); batch.Split(); if (magic != null && magic.On) objects.OverGlare(magic.Aloft); if (Solid) foreach (var v in objects.List) if (v.Drawn && !v.Def.IsEnemy && !v.Def.IsPlayer) { hearths.Clear(); int n = objects.FlamesOf(v, hearths); for (int i = 0; i < n; i++) magic.Fire(hearths[i].At, hearths[i].Size, hearths[i].Color, v.E.Id * 7 + i); } if (hitBoxes) HitBoxes();
                ground.DrawTops(batch, cam, now); DrawBreathless(me, now);
                overlay.Draw(now); overlay.DrawArrows(now, objects.Mouse, (inventory?.SidePanel.width ?? StageUi.PanelWidth) / StagePerUnit); Click();
            }
            catch (Exception e) { Debug.LogException(e); } // what is drawn so far is shown: the last frame's mesh must never stay while the atlas under it changes
            atlas.Flush(); atlas.Check(); batch.End(); atlas.Tidy();
            Vector2 s = new Vector2(2 / Mathf.Max(1, cam.Width), -2 / Mathf.Max(1, cam.Height)); var view = new Vector4(s.x, s.y, -1 - cam.Left * s.x, 1 - cam.Top * s.y); material.SetVector(viewId, view); over.SetVector(viewId, view);
            // Renderer's filters while paused, blind or drunk; the AIR client only has them with hardware rendering on (option GPURender, its default)
            bool filters = on && (options?.Get("GPURender", true) ?? true);
            Vector4 grey = filters && me.Paused ? new Vector4(0.3f, 0.59f, 0.11f, 1) : filters && me.Blind ? new Vector4(0.05f, 0.05f, 0.05f, 1) : Vector4.zero; material.SetVector(greyId, grey); over.SetVector(greyId, grey); Slow.Part("texts"); magic.End(on, view, grey); Slow.Part("magic"); if (on) scene.End(grey); Slow.Part("scene");
            driver.Drunk(filters && !me.Paused && !me.Blind && me.Drunk);
        }

        // "-hitboxes" (development): the squares the hit rule really uses, half a tile round everybody at the height shots fly, and every shot's true place
        private readonly bool hitBoxes = Array.IndexOf(Environment.GetCommandLineArgs(), "-hitboxes") >= 0;
        private void HitBoxes()
        {
            foreach (var v in objects.List) if (v.Drawn && (v.Def.IsEnemy || v.Def.IsPlayer)) { var c = v.Def.IsPlayer ? new Color32(90, 255, 130, 255) : new Color32(255, 80, 80, 255); for (int k = 0; k < 4; k++) { float a = k < 2 ? 0.5f : -0.5f, b = k == 0 || k == 3 ? -0.5f : 0.5f, d = k == 1 || k == 2 ? -0.5f : 0.5f, f = k < 1 || k == 1 ? 0.5f : -0.5f; f = k == 0 ? 0.5f : k == 1 ? 0.5f : k == 2 ? -0.5f : -0.5f; Line(cam.Project(v.E.X + a, v.E.Y + b, 0.5), cam.Project(v.E.X + d, v.E.Y + f, 0.5), c); } var m = cam.Project(v.E.X, v.E.Y); batch.Rect(m.x - 2, m.y - 2, 4, 4, c); }
            var flying = (Ctx.Get<ICombat>() as Combat.CombatSystem)?.Flying; if (flying == null) return; for (int i = 0; i < flying.Count; i++) { var s = flying[i]; var p = cam.Project(s.X, s.Y, s.Z); batch.Rect(p.x - 3, p.y - 3, 6, 6, new Color32(0, 0, 0, 255)); batch.Rect(p.x - 2, p.y - 2, 4, 4, s.HitsPlayers ? new Color32(255, 230, 60, 255) : new Color32(120, 220, 255, 255)); }
        }
        private void Line(Vector2 a, Vector2 b, Color32 c) { Vector2 d = b - a; if (d.sqrMagnitude > 1e6f) return; d = new Vector2(-d.y, d.x).normalized * 0.9f; batch.Quad(null, a - d, b - d, b + d, a + d, default, default, default, default, c, WorldBatch.None, WorldBatch.Solid); }

        private readonly List<PropFlame> hearths = new List<PropFlame>();
        private void DrawShots()
        {
            int n = shotOrder.Count; if (n == 0) return; if (shotKeys.Length < n) shotKeys = new long[Mathf.NextPowerOfTwo(n)];
            shotOrder.CopyTo(shotKeys); Array.Sort(shotKeys, 0, n); // sortByTexture
            for (int i = 0; i < n; i++) { var x = shots[(int)(shotKeys[i] & uint.MaxValue)]; batch.Turned(x.Picture, x.At.x, x.At.y, x.Scale, x.Rotation, x.Flip, x.Tint); }
        }

        // map/HurtOverlay: the edges pulse red while we drown
        private void DrawBreathless(ObjectView me, int now)
        {
            int breath = me.E.Int(StatType.Breath, -1); if (breath < 0 || breath >= 20) return;
            float alpha = (20 - breath) / 20f * Mathf.Abs(Mathf.Sin(now / 300f)) * 0.75f, r = cam.Height / Mathf.Sin(Mathf.PI / 4) / 2, x = cam.Left + 200 + 0.425f * cam.Width - 200, y = cam.Top + cam.Height / 2;
            float w = cam.Width; batch.Quad(null, new Vector2(cam.Left, cam.Top), new Vector2(cam.Left + w, cam.Top), new Vector2(cam.Left + w, cam.Bottom), new Vector2(cam.Left, cam.Bottom),
                new Vector2((cam.Left - x) / r, (cam.Top - y) / r), new Vector2((cam.Left + w - x) / r, (cam.Top - y) / r), new Vector2((cam.Left + w - x) / r, (cam.Bottom - y) / r), new Vector2((cam.Left - x) / r, (cam.Bottom - y) / r),
                new Color32(255, 55, 0, (byte)(alpha * 255)), WorldBatch.None, WorldBatch.Hurt);
        }

        internal WorldObjects Objects => objects; internal WorldOverlay Overlay => overlay;
        private Vector2 Mouse() => cam.FromStage(input != null ? input.StageMouse : StageUi.FromScreen(UnityEngine.Input.mousePosition), StagePixels);

        // GameObjectArrow.onMouseDown
        private void Click()
        {
            if (social == null || !UnityEngine.Input.GetMouseButtonDown(0) || (input?.Captured ?? false)) return;
            if (overlay.Hovered(out _, hoveredPlayers) && hoveredPlayers.Count > 0) social.PlayersMenu(new List<Entity>(hoveredPlayers));
        }
    }

    /// <summary>Draws after every part has ticked, and bends the picture while drunk (Renderer.blurPostProcessing_).</summary>
    public sealed class WorldDriver : MonoBehaviour
    {
        public Action Render; private Material bend; private float power = 1.5f, step = 0.01f; private DrunkBlit blit;
        private void LateUpdate() => Render?.Invoke();

        public void Drunk(bool on)
        {
            if (!on) { if (blit != null) blit.enabled = false; return; }
            if (blit == null) { var s = Resources.Load<Shader>("WorldDrunk"); if (s == null) return; bend = new Material(s); blit = gameObject.AddComponent<DrunkBlit>(); blit.Material = bend; }
            blit.enabled = true; if (power <= 0.2f || power >= 1.8f) step = -step;
            power += step; bend.SetFloat("_Power", power);
        }
    }

    [RequireComponent(typeof(Camera))]
    public sealed class DrunkBlit : MonoBehaviour { public Material Material; private void OnRenderImage(RenderTexture from, RenderTexture to) => Graphics.Blit(from, to, Material); }
}
