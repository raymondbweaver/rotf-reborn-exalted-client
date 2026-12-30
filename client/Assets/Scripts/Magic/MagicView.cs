using System;
using System.Collections.Generic;
using RotfReborn.Combat;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.Magic
{
    /// <summary>
    /// RotF Exalted's shots: heads, trails, sparks, bursts and the light they throw. Looks only: where a shot is, what it hits and when is ShotField's
    /// business, and a head sits on its shot's true place at its picture's size. World view owns it; combat calls Draw and Ended while it ticks.
    /// </summary>
    public sealed class MagicView
    {
        private struct HeadDraw { public float Dim; /* how much of its halo is held back */ public Vector2 At, Ahead; public float Half, K, Turn, Seed; public ShotStyle Style; public float Power; public Vector4 Color; public float Far, Own; }
        private struct Spark { public float X, Y, Z, Vx, Vy, Vz, Pull, Size, Seed, Kind, Power; public int Born, Life; public Vector4 Color; }
        private struct Boom { public float X, Y, Z, Radius, Seed, Element, Power, Wide; public int Born, Life; public Vector4 Color; } // Wide: a nova on the ground, its reach in tiles
        private struct Ray { public float X0, Y0, X1, Y1, Z, Seed; public int Element, Born, Life; public Vector4 Color; }
        private struct Toss { public float X0, Y0, X1, Y1, High; public int Born, Life; public ShotStyle Style; }
        private readonly List<Ray> rays = new List<Ray>(); private readonly List<Toss> tosses = new List<Toss>(); private readonly Dictionary<int, ShotStyle> plain = new Dictionary<int, ShotStyle>();
        /// <summary>How an element trails and what it sheds. TrailMs: how long ago the trail's end was. Every: ms between a shot's sparks.</summary>
        private readonly struct Habit { public readonly int TrailMs, Every; public readonly float Width, Light; public Habit(int trail, int every, float width, float light) { TrailMs = trail; Every = every; Width = width; Light = light; } }
        private static readonly Habit[] habits =
        {
            new Habit(230, 60, 0.85f, 0.55f), new Habit(310, 34, 1.15f, 0.95f), new Habit(230, 70, 0.95f, 0.45f), new Habit(170, 45, 1.3f, 0.9f), // arcane, fire, ice, lightning
            new Habit(200, 70, 0.8f, 0.35f), new Habit(200, 60, 0.85f, 0.3f), new Habit(210, 60, 0.8f, 0.9f), new Habit(260, 55, 1.05f, 0.2f), // nature, water, holy, dark
            new Habit(200, 60, 0.75f, 0.25f), new Habit(130, 110, 0.7f, 0.75f), new Habit(110, 0, 0.75f, 0), // blood, energy, steel
        };
        private const int Steps = 9;

        private readonly WorldCamera cam; private readonly System.Random random = new System.Random();
        private readonly MagicBatch light = new MagicBatch("Magic light"), front = new MagicBatch("Magic"); private Material lightMaterial, material; private MagicGlow glow; private Camera camera;
        private readonly List<HeadDraw> ours = new List<HeadDraw>(), theirs = new List<HeadDraw>(); private readonly Vector2[] path = new Vector2[Steps + 1];
        private Spark[] sparks = new Spark[4096]; private int sparkCount; private readonly Boom[] booms = new Boom[192]; private int boomCount; private int before, crowd;
        private static readonly int viewId = Shader.PropertyToID("_View"), greyId = Shader.PropertyToID("_Grey"), timeId = Shader.PropertyToID("_T"), noiseId = Shader.PropertyToID("_Noise");

        public MagicView(WorldCamera cam) { this.cam = cam; World3D.Blows.Magic = this; }
        public bool On { get; private set; }
        /// <summary>The 3D world's lights: shots shine there instead of on the flat ground. Null in the flat world.</summary>
        /// <summary>0 to 1: how much the ground shakes from blows near the middle of the view.</summary>
        public float Quake;
        public List<World3D.Light3> Lights; public List<World3D.Scene3D.Mark> Marks;
        private void Shine(double x, double y, double z, float reach, Vector4 c) => Lights.Add(new World3D.Light3 { At = World3D.Scene3D.At(x, y, z), Reach = reach, Color = new Color(c.x * c.x, c.y * c.y, c.z * c.z) * c.w });
        private Vector2 Place(double x, double y, float up) { if (cam.Tilted) return cam.Project(x, y, up / WorldCamera.Tile); Vector2 p = cam.Project(x, y); p.y -= up; return p; }
        public string Stats => $"magic {front.Quads} quads, {light.Quads} lights, {sparkCount} sparks";

        /// <summary>Two meshes after the world's first part and before its second (render queues 3000 and 3003).</summary>
        public void Start(GameObject world)
        {
            camera = world.GetComponent<Camera>(); glow = world.AddComponent<MagicGlow>(); glow.enabled = false;
            lightMaterial = Layer(world, light, "MagicLight", 3001); material = Layer(world, front, "Magic", 3002); material.SetTexture(noiseId, MagicNoise.Make());
        }
        private static Material Layer(GameObject world, MagicBatch batch, string shader, int queue)
        {
            var go = new GameObject(shader) { layer = world.layer }; go.transform.SetParent(world.transform, false); go.AddComponent<MeshFilter>().sharedMesh = batch.Mesh;
            var m = new Material(Resources.Load<Shader>(shader)) { hideFlags = HideFlags.HideAndDontSave, renderQueue = queue }; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.allowOcclusionWhenDynamic = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return m;
        }

        public void Clear() { World3D.ShotModels.Clear(); hearths.Clear(); sparkCount = boomCount = 0; rays.Clear(); tosses.Clear(); ours.Clear(); theirs.Clear(); }

        /// <summary>Once a frame, when the camera stands: before combat ticks.</summary>
        public void Begin(bool on, float strength, int now)
        {
            if (on != On) { On = on; Clear(); camera.allowHDR = on; glow.enabled = on; }
            glow.Strength = strength; hearths.Clear(); ours.Clear(); theirs.Clear(); front.Begin(); light.Begin(); before = this.now; this.now = now; if (before == 0 || now - before > 200) before = now;
        }
        private int now;

        // ---- shots

        public void Crowd(int shots) { Slow.Note("shots", shots); Slow.Note("of them drawn", shown); Slow.Note("quads", quads); Slow.Note("k triangles of bodies", World3D.FigureInk.Triangles / 1000); Slow.Note("k of them shots", World3D.ShotModels.Triangles / 1000); shown = 0; crowd = shots; }
        private int shown, quads;

        /// <summary>What stays the same while a shot is in the air, worked out once: hundreds are drawn every frame, each from nine places of its way.</summary>
        private sealed class Flown
        {
            public int Start = int.MinValue, Owner, Bullet; public ShotStyle Style; public bool Deep, Straight; public double Cos, Sin; public float Reach, Seed, Tail, Big, Long, Beat1, Beat2; public Vector4 Hue; public Vector3 Way;
            /// <summary>ShotPath.PositionAt; for one that flies straight without its sines.</summary>
            public void At(Shot s, int age, out double x, out double y)
            {
                if (!Straight) { s.Props.PositionAt(age, s.StartX, s.StartY, s.Angle, s.BulletId, s.SpeedMul, out x, out y); return; }
                double life = Math.Max(1, s.Props.Lifetime), dist = s.Props.Progress(age / life) * life * (s.Props.Speed / 10000.0) * s.SpeedMul; x = s.StartX + dist * Cos; y = s.StartY + dist * Sin;
            }
        }
        private Flown Know(Shot s, ShotStyle style)
        {
            bool deep = Lights != null; if (!(s.Notes is Flown f)) s.Notes = f = new Flown(); else if (f.Start == s.StartTime && f.Owner == s.OwnerId && f.Bullet == s.BulletId && f.Style == style && f.Deep == deep) return f;
            var p = s.Props; f.Start = s.StartTime; f.Owner = s.OwnerId; f.Bullet = s.BulletId; f.Style = style; f.Deep = deep; f.Cos = Math.Cos(s.Angle); f.Sin = Math.Sin(s.Angle); f.Straight = !p.Wavy && !p.Parametric && !p.Boomerang && p.Amplitude == 0 && p.Speed > 0 && s.SpeedMul > 0; f.Way = new Vector3((float)f.Cos, 0, -(float)f.Sin);
            float seed = f.Seed = Seed(s.OwnerId * 31 + s.BulletId); f.Tail = 0.85f + 0.35f * Part(seed, 3); f.Big = 0.88f + 0.26f * Part(seed, 1); f.Long = 0.88f + 0.26f * Part(seed, 2); f.Beat1 = 17 + 9 * Part(seed, 7); f.Beat2 = 31 + 14 * Part(seed, 8); f.Hue = Vary(style.Rgb, seed);
            f.Reach = 130 + Math.Abs((float)(p.Speed / 10000.0 * s.SpeedMul)) * 1.6f * habits[(int)style.Element].TrailMs * 1.2f * WorldCamera.Tile + (float)p.Amplitude * WorldCamera.Tile; return f; // how far outside the view it can still be seen
        }

        /// <summary>One shot in flight. size: the AIR client's size for its picture, 100 making a pixel 5 map units.</summary>
        public void Draw(Shot s, ShotStyle style, float size, bool ally = false, World3D.ShotDesign design = null)
        {
            solid = false; headed = 1; ribbon = 1; int age = now - s.StartTime; if (age < 0) return; if (s.HitsPlayers && age < 90) World3D.Blows.Hue(s.OwnerId, style.Rgb); var habit = habits[(int)style.Element]; float up = (float)s.Z * WorldCamera.Tile;
            bool mine = !ally && !s.HitsPlayers && cam.First; double sx = s.X, sy = s.Y; if (mine) { World3D.HandInk.Leave(s, age, ref sx, ref sy, ref up, ref size); own = 0.3f; pale = 1 - 0.45f * Mathf.Clamp01((cam.FarAt(s.X, s.Y, s.Z) - 1.5f) / 2); } Vector2 at = Place(sx, sy, up); if (at.x < cam.Left - 250 || at.x > cam.Right + 250 || at.y < cam.Top - 250 || at.y > cam.Bottom + 250) return;
            var f = Know(s, style); float seed = f.Seed; int full = (int)(habit.TrailMs * f.Tail), trail = Math.Min(age, full); float away = cam.First ? cam.FarAt(sx, sy, up / WorldCamera.Tile) : 0; if (cam.First && away < 0.25f) { pale = 1; own = 0; return; } bool seen = cam.First || at.x > cam.Left - f.Reach && at.x < cam.Right + f.Reach && at.y > cam.Top - f.Reach && at.y < cam.Bottom + f.Reach; if (!seen) { pale = 1; own = 0; return; } front.Far = away; float length = 0; path[0] = at;
            int steps = !f.Straight || mine || cam.First && away < 5 ? Steps : 3; // what flies straight leaves a straight wake: three pieces show the same as nine
            for (int i = 1; i <= steps; i++)
            {
                f.At(s, age - trail * i / steps, out double x, out double y); float up1 = (float)s.Z * WorldCamera.Tile, none = 0; if (mine) World3D.HandInk.Leave(s, age - trail * i / steps, ref x, ref y, ref up1, ref none);
                path[i] = cam.First && cam.FarAt(x, y, up1 / WorldCamera.Tile) < 0.3f ? path[i - 1] : Place(x, y, up1); length += (path[i] - path[i - 1]).magnitude;
            }
            Vector2 ahead; double x0 = 0, y0 = 0, x1 = 0, y1 = 0; if (steps == 3 && !cam.First && age > 24) ahead = (path[0] - path[1]).normalized; else { int then = Math.Max(0, age - 8); f.At(s, then, out x0, out y0); f.At(s, then + 8, out x1, out y1); ahead = Heading(s, x0, y0, x1, y1); } float flicker = Flicker(style.Element, seed, f.Beat1, f.Beat2); Measures(style, size, out float half, out float k); float shedHalf = half; half *= cam.ScaleAt(sx, sy, up / WorldCamera.Tile); half *= f.Big; k = Math.Max(1, k * f.Long); if (mine) { float gone = Mathf.Clamp01((age - 25) / 75f), mid = Mathf.Exp(-at.sqrMagnitude / (0.02f * cam.Height * cam.Height)); half *= style.Form == Form.Slash ? 0.8f : Mathf.Lerp(0.54f, 0.38f, gone); if (style.Form != Form.Slash) k = Mathf.Min(6, k * Mathf.Lerp(1.5f, 2.4f, gone)); pale *= 1 - (style.Form == Form.Slash ? 0.45f : 0.62f) * mid * gone; } // its own build, near enough the true size
            if (Lights != null && design != null) { var way = f.Straight ? f.Way : new Vector3((float)(x1 - x0), 0, (float)(y0 - y1)); if (!f.Straight) way = way.sqrMagnitude > 1e-9f ? way.normalized : f.Way; Embody(s, design, style, size, sx, sy, up / WorldCamera.Tile, way, age, seed, mine, ally); }
            if (s.HitsPlayers) { float gone = Out(s); half *= 0.45f + 0.55f * gone; pale *= 0.42f + 0.58f * gone; ribbon *= (0.25f + 0.75f * gone) * Mathf.Clamp(1 - (crowd - 90) / 420f, 0.42f, 1); } // who shoots stays to be seen under what leaves him, and where very many fly their wakes are thinner; the heads are not
            friend = ally; Show(style, f.Hue, flicker, at, ahead, half, k, seed, length, steps, age, full, s.HitsPlayers, habit); friend = false; shown++; pale = 1; own = 0; if (!solid && (!mine || age > 260)) Shed(s, style, shedHalf, age, habit);
            if (Lights != null && habit.Light > 0 && (!ally || crowd < 60)) { Vector4 c = style.Element == Element.Fire ? new Vector4(1, 0.62f, 0.27f, 1) : f.Hue; c.w = (ally ? 0.30f : 1) * (solid ? design.Light : 1) * habit.Light * flicker * 2.6f / (1 + crowd / 55f); if (mine) c.w *= Mathf.Clamp01(away / 3.5f - 0.1f); /* no flash on our own arms */ Shine(s.X, s.Y, s.Z + 0.15, 2.3f + shedHalf * 0.07f, c); }
        }

        /// <summary>How far an enemy's shot has come out of him: 0 at his middle, 1 a tile and a half away. It leaves him small, else thirty of them hide who shoots.</summary>
        private static float Out(Shot s) { float dx = (float)(s.X - s.StartX), dy = (float)(s.Y - s.StartY); return Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / 1.5f); }
        public int Aloft => crowd;

        // ---- designed shots: a body, what it sheds and what is left of the energy shape round it
        private bool solid; private float headed = 1, ribbon = 1;
        /// <summary>Whether the last shot drawn had a body of its own.</summary>
        public bool Solid => solid;
        private void Embody(Shot s, World3D.ShotDesign d, ShotStyle style, float size, double x, double y, float z, Vector3 way, int age, float seed, bool mine, bool ally)
        {
            float tiles = Mathf.Clamp(Math.Max(style.Length, style.Width) * 0.1f * size / 100, 0.18f, 3.2f) * (style.Form == Form.Thing ? 1 : 1.12f) * (mine ? 0.72f : 1) * Mathf.Clamp01(0.4f + age / 90f); if (s.HitsPlayers) tiles *= 0.45f + 0.55f * Out(s); if (ally) { float most = cam.First ? 0.75f : 1.4f; if (tiles > most) tiles = most + (tiles - most) * 0.2f; } /* another player's shot harms nobody here: it may not hide what does */ if (cam.First) { float near = Mathf.Clamp01((cam.FarAt(x, y, z) - 0.35f) / 1.5f); tiles *= 0.16f + 0.84f * near * near * (3 - 2 * near); } /* right before the eye it is small and grows on its way: nothing may fill the view */ var at = World3D.Scene3D.At(x, y, z); if (!World3D.ShotModels.Fly(d, at, way, tiles, age, seed, 1)) return;
            solid = true; headed = d.Head; ribbon = d.Ribbon; float dt = Math.Min(60, now - before) / 1000f, thin = (ally ? 0.4f : 1) / (1 + crowd / 60f); if (mine && age < 90) return; foreach (var t in d.Trail) { float want = t.Many * dt * thin; int n = (int)want + (random.NextDouble() < want - (int)want ? 1 : 0); if (n > 0) Scatter(t, x, y, z, way, n, tiles * 0.14f); }
        }
        private void Scatter(in World3D.Shed t, double x, double y, double z, Vector3 way, int n, float spread)
        {
            if (World3D.ShotModels.Throw(t, World3D.Scene3D.At(x, y, z), way, n, spread, now)) return; float px = t.Size * WorldCamera.Tile * 0.5f; var c = Tint(t.Rgb, 1); for (int i = 0; i < n && sparkCount < sparks.Length; i++)
            {
                float kind = MagicBatch.Spark, power = 1; switch (t.What) { case World3D.Bit.Smoke: kind = MagicBatch.Smoke; power = 0.6f; break; case World3D.Bit.Flake: kind = MagicBatch.Flake; break; case World3D.Bit.Drop: kind = MagicBatch.Drop; power = 1.3f; break; case World3D.Bit.Splinter: kind = MagicBatch.Shard; break; case World3D.Bit.Glow: kind = MagicBatch.Glow; power = 1.1f; break; case World3D.Bit.Mist: kind = MagicBatch.Smoke; power = 0.34f; break; }
                float a = In(0, 6.2832), f = t.Force * In(0.3, 1.1); sparks[sparkCount++] = new Spark { X = (float)x + Pm(spread), Y = (float)y + Pm(spread), Z = (float)z + Pm(spread * 0.6), Vx = Mathf.Cos(a) * f, Vy = Mathf.Sin(a) * f, Vz = t.Rise * In(0.6, 1.2), Pull = t.Pull, Size = px * In(0.75, 1.3), Seed = In(0, 1), Born = now, Life = (int)(t.Life * 1000 * In(0.75, 1.2)), Kind = kind, Power = power, Color = c };
            }
        }

        // Its true way on the screen, from where it was a moment ago; as aimed when it hardly moves.
        private bool friend; private float pale = 1, own; // our own shots stand back once they are on their way; own: added to the kind, so that Magic.shader keeps their colour
        private Vector2 Heading(Shot s, double x0, double y0, double x1, double y1)
        {
            Vector2 way = cam.Project(x1, y1) - cam.Project(x0, y0); if (way.sqrMagnitude > 1e-4f) return way.normalized;
            float turn = (float)s.Angle - cam.Angle; return new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        }

        /// <summary>half: the shape's unit in map units. k: how long it is in those, half its length.</summary>
        private static void Measures(ShotStyle style, float size, out float half, out float k)
        {
            float px = 5 * size / 100, l = style.Length * px / 2, w = style.Width * px / 2; k = 1;
            switch (style.Form)
            {
                case Form.Slash: half = Math.Max(12, Math.Max(l, w) * 0.95f); return;
                case Form.Star: half = Math.Max(9, Math.Max(l, w)); return;
                case Form.Wave: half = Math.Max(10, w); return;
                case Form.Orb: case Form.Thing: half = Math.Max(8, (l + w) / 2); return;
                default: half = Math.Max(7, w); k = Mathf.Clamp(l / half, 1.25f, 6); return;
            }
        }

        private void Show(ShotStyle style, Vector2 at, Vector2 ahead, float half, float k, float seed, float length, int age, int trailMs, bool enemy, in Habit habit) => Show(style, Vary(style.Rgb, seed), Flicker(style.Element, seed), at, ahead, half, k, seed, length, Steps, age, trailMs, enemy, habit);
        private void Show(ShotStyle style, Vector4 color, float flicker, Vector2 at, Vector2 ahead, float half, float k, float seed, float length, int steps, int age, int trailMs, bool enemy, in Habit habit)
        {
            color.w *= pale; if (friend) color.w = Lights == null ? 0.5f : cam.First ? 0.20f * Mathf.Clamp01(front.Far / 3 - 0.2f) : 0.30f; /* others' shots stay in the background */ float element = style.Prism ? -1 : (int)style.Element;
            if (length > 1 && ribbon > 0.02f && !Slow.Off("wakes"))
            {
                float full_ = color.w; color.w *= ribbon;
                float width = half * habit.Width * (style.Form == Form.Star || style.Form == Form.Slash ? 0.7f : 1), run = age * length / Math.Max(1, Math.Min(age, trailMs)) / half; var data = new Vector4(run, length / half, element, (int)style.Form);
                Vector2 side = Side(path[0], path[1], ahead) * width;
                for (int i = 0; i < steps; i++)
                {
                    float u0 = i / (float)steps, u1 = (i + 1) / (float)steps; Vector2 next = (i + 2 <= steps ? Side(path[i], path[i + 2], ahead) : Side(path[i], path[i + 1], ahead)) * (width * (1 - 0.55f * u1));
                    front.Quad(path[i] - side, path[i] + side, path[i + 1] + next, path[i + 1] - next, new Vector2(u0, -1), new Vector2(u0, 1), new Vector2(u1, 1), new Vector2(u1, -1), MagicBatch.Trail + own, seed, color, data); side = next;
                }
                color.w = full_;
            }
            if (habit.Light > 0 && Lights == null) light.Shape(at + new Vector2(0, 0.35f * WorldCamera.Tile), ahead, 55 + half * 3, 1, 1, 0, 0, new Vector4(color.x, color.y, color.z, habit.Light * 0.8f * flicker / (1 + crowd / 40f)), Vector4.zero);
            if (style.Form == Form.Thing || headed < 0.02f) return;
            var head = new HeadDraw { At = at, Ahead = ahead, Turn = Mathf.Atan2(ahead.y, ahead.x), Half = half, K = k, Seed = seed, Style = style, Power = Math.Min(1, 0.35f + age / 60f) * flicker * color.w * headed, Color = color, Far = front.Far, Own = own, Dim = Lights != null && enemy ? 0.85f * (1 - Mathf.Clamp01((age - 60) / 260f)) : 0 /* many fresh ones on one spot would drown whoever shoots them */ }; (enemy ? theirs : ours).Add(head);
        }
        // Every shot has its own hue, build and flicker, drawn from its seed so that it keeps them.
        private static float Part(float seed, int which) { double d = seed * 97.31 * which + which * 0.377; return (float)(d - Math.Floor(d)); }
        private Vector4 Vary(int rgb, float seed)
        {
            Color.RGBToHSV(new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255), out float h, out float s, out float v);
            if (Lights != null && s > 0.12f) s = Mathf.Max(s, 0.62f); /* a pale hue drowns in snow and sun */ Color c = Color.HSVToRGB(Mathf.Repeat(h + (Part(seed, 4) - 0.5f) * 0.05f, 1), Mathf.Clamp01(s * (0.88f + 0.22f * Part(seed, 5))), v * (0.9f + 0.1f * Part(seed, 6))); return new Vector4(c.r, c.g, c.b, 1);
        }
        private float Flicker(Element e, float seed) => Flicker(e, seed, 17 + 9 * Part(seed, 7), 31 + 14 * Part(seed, 8));
        private float Flicker(Element e, float seed, float beat1, float beat2)
        {
            float t = now / 1000f, deep = e == Element.Lightning ? 0.22f : e == Element.Fire ? 0.13f : e == Element.Arcane || e == Element.Holy || e == Element.Energy ? 0.07f : 0;
            return deep == 0 ? 1 : 1 + deep * (Mathf.Sin(t * beat1 + seed * 40) * 0.6f + Mathf.Sin(t * beat2 + seed * 90) * 0.4f);
        }
        private static Vector2 Side(Vector2 a, Vector2 b, Vector2 otherwise) { Vector2 d = a - b; d = d.sqrMagnitude > 1e-4f ? d.normalized : otherwise; return new Vector2(-d.y, d.x); }

        private void Heads(List<HeadDraw> list)
        {
            if (list == theirs && Lights != null && !Slow.Off("rims")) for (int i = 0; i < list.Count; i++) { var h = list[i]; front.Far = h.Far; if (h.Style.Form != Form.Slash) front.Shape(h.At, h.Ahead, h.Half, h.K + 1.7f, 2.3f, MagicBatch.Rim, h.Seed, new Vector4(h.Color.x, h.Color.y, h.Color.z, (cam.First ? 0.55f : 0.80f) * Mathf.Min(1, h.Power)), new Vector4(h.Turn, h.K, (int)h.Style.Element, (int)h.Style.Form)); } // what can hurt us stands out from any ground
            for (int i = 0; i < list.Count; i++)
            {
                var h = list[i]; front.Far = h.Far; float element = h.Style.Prism ? -1 : (int)h.Style.Element; bool dull = h.Style.Element == Element.Steel || h.Style.Form == Form.Slash;
                if (!dull && !Slow.Off("halos")) front.Shape(h.At, h.Ahead, h.Half * (h.K + 2.2f), 1, 1, MagicBatch.Glow, 0, new Vector4(h.Color.x, h.Color.y, h.Color.z, (h.Style.Element == Element.Dark ? 0.3f : Lights != null ? 0.36f : 0.6f) * h.Power * (1 - h.Dim)), Vector4.zero);
                front.Shape(h.At, h.Ahead, h.Half, h.K + 1.7f, 2.3f, MagicBatch.Head + h.Own, h.Seed, new Vector4(h.Color.x, h.Color.y, h.Color.z, h.Power), new Vector4(h.Turn, h.K, element, (int)h.Style.Form));
            }
        }

        // ---- sparks: thrown once, then their place follows from their age

        private void Shed(Shot s, ShotStyle style, float half, int age, in Habit habit)
        {
            if (habit.Every == 0 || style.Form == Form.Slash && style.Element == Element.Arcane) return;
            int every = habit.Every * Math.Max(1, crowd / 80), n = Math.Min(3, age / every - Math.Max(0, age - (now - before)) / every); float r = half / WorldCamera.Tile;
            for (int i = 0; i < n; i++) Throw(style, s.X + Pm(r * 0.6f), s.Y + Pm(r * 0.6f), s.Z, 0.5f, half);
        }

        private float Pm(double by) => (float)((random.NextDouble() * 2 - 1) * by);
        private float In(double lo, double hi) => (float)(lo + random.NextDouble() * (hi - lo));

        /// <summary>One spark of an element, in tiles and seconds. force: how fast it scatters.</summary>
        private void Throw(ShotStyle style, double x, double y, double z, float force, float half)
        {
            if (sparkCount == sparks.Length) return;
            var p = new Spark { X = (float)x, Y = (float)y, Z = (float)z, Vx = Pm(force), Vy = Pm(force), Seed = In(0, 1), Born = now, Color = Tint(style.Prism ? Wheel(In(0, 1)) : style.Rgb, 1), Power = 1, Kind = MagicBatch.Spark }; float fine = Mathf.Clamp(half / 12, 0.8f, 1.8f);
            switch (style.Element)
            {
                case Element.Fire: if (random.Next(5) == 0) { p.Kind = MagicBatch.Smoke; p.Vz = 0.9f; p.Life = 620; p.Size = 11 * fine; p.Color = new Vector4(0.13f, 0.11f, 0.1f, 1); p.Power = 0.55f; } else { p.Vz = In(0.5, 1.7); p.Life = random.Next(260, 560); p.Size = In(1.6, 3) * fine; } break;
                case Element.Ice: if (random.Next(3) == 0) { p.Kind = MagicBatch.Flake; p.Size = In(4, 7) * fine; } else p.Size = In(1.4, 2.4) * fine; p.Vz = In(-0.1, 0.3); p.Pull = 0.9f; p.Life = random.Next(350, 700); break;
                case Element.Lightning: p.Vx *= 5; p.Vy *= 5; p.Vz = Pm(1.6); p.Life = random.Next(70, 170); p.Size = In(1.4, 2.6) * fine; break;
                case Element.Nature: case Element.Blood: case Element.Water: p.Kind = MagicBatch.Glow; p.Vz = In(0.1, 0.8); p.Pull = 4.5f; p.Life = random.Next(280, 480); p.Size = In(2.4, 4.4) * fine; p.Power = 1.3f; break;
                case Element.Dark: if (random.Next(2) == 0) { p.Kind = MagicBatch.Smoke; p.Size = In(8, 13) * fine; p.Color *= 0.35f; p.Color.w = 1; p.Power = 0.6f; p.Life = 520; } else { p.Size = In(1.6, 2.6) * fine; p.Life = 420; } p.Vz = In(0, 0.6); break;
                case Element.Holy: p.Vz = In(0.2, 0.9); p.Life = random.Next(300, 620); p.Size = In(1.5, 2.9) * fine; break;
                case Element.Steel: p.Vx *= 2; p.Vy *= 2; p.Pull = 5; p.Vz = In(0.5, 1.5); p.Life = random.Next(90, 220); p.Size = In(1.2, 2.2) * fine; p.Color = Tint(0xFFD9A0, 1); break;
                default: p.Vz = In(-0.2, 0.6); p.Life = random.Next(220, 460); p.Size = In(1.5, 2.8) * fine; break;
            }
            sparks[sparkCount++] = p;
        }
        /// <summary>What a hard blow leaves in the air: chips that fly and fall, and after fire a cloud of smoke.</summary>
        private void Debris(double x, double y, double z, float half, bool smoke)
        {
            float big = Mathf.Clamp(half / 14, 0.7f, 2);
            for (int i = 0; i < 5 && sparkCount < sparks.Length; i++) { float g = In(0.05, 0.16); sparks[sparkCount++] = new Spark { X = (float)x, Y = (float)y, Z = (float)z, Vx = Pm(3.4), Vy = Pm(3.4), Vz = In(2, 5), Pull = 11, Size = In(1.3, 2.9) * big, Seed = In(0, 1), Born = now, Life = random.Next(380, 620), Kind = MagicBatch.Chip, Power = 1, Color = new Vector4(g, g * 0.92f, g * 0.82f, 1) }; }
            for (int i = 0; smoke && i < 3 && sparkCount < sparks.Length; i++) { float g = In(0.10, 0.19); sparks[sparkCount++] = new Spark { X = (float)x + Pm(0.2), Y = (float)y + Pm(0.2), Z = (float)z, Vx = Pm(0.5), Vy = Pm(0.5), Vz = In(0.9, 1.7), Size = In(17, 26) * big, Seed = In(0, 1), Born = now, Life = random.Next(850, 1400), Kind = MagicBatch.Smoke, Power = 0.75f, Color = new Vector4(g, g * 0.95f, g * 0.9f, 1) }; }
        }
        private static int Wheel(float h) { Color c = Color.HSVToRGB(h, 0.75f, 1); return (int)(c.r * 255) << 16 | (int)(c.g * 255) << 8 | (int)(c.b * 255); }

        private void Sparks()
        {
            for (int i = 0; i < sparkCount; i++)
            {
                ref Spark p = ref sparks[i]; int age = now - p.Born; if (age >= p.Life || age < 0) { sparks[i--] = sparks[--sparkCount]; continue; }
                float t = age / 1000f, left = 1 - age / (float)p.Life, slow = (1 - Mathf.Exp(-3 * t)) / 3, z = Math.Max(0, p.Z + p.Vz * slow - p.Pull * t * t / 2); Vector2 at = cam.Project(p.X + p.Vx * slow, p.Y + p.Vy * slow, z);
                if (cam.First) { front.Far = cam.FarAt(p.X, p.Y, p.Z); if (front.Far < 0.3f) continue; } Vector4 c = p.Color; float size = p.Size * cam.ScaleAt(p.X, p.Y, p.Z); var ahead = new Vector2(1, 0); if (p.Kind >= MagicBatch.Drop) { Flying(p, at, t, left, size, c); continue; }
                if (p.Kind == MagicBatch.Smoke) { size *= 1.7f - 0.9f * left; c.w = p.Power * left * Mathf.Min(1, (1 - left) * 9); }
                else if (p.Kind == MagicBatch.Chip) { float a = p.Seed * 40 + t * (9 + p.Seed * 14); ahead = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); c.w = Math.Min(1, left * 4); }
                else if (p.Kind == MagicBatch.Flake) { float a = p.Seed * 6 + t * 2.5f; ahead = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); c.w = Math.Min(1, left * 2); }
                else { c.w = p.Power * left * (p.Kind == MagicBatch.Spark ? 1.6f : 1); if (p.Kind == MagicBatch.Spark) { size *= 1.5f; ahead = new Vector2(0.707f, 0.707f); } }
                if (p.Kind == MagicBatch.Billow) { size *= 0.55f + 0.75f * (1 - left * left); ahead = new Vector2(1, 0); c.w = p.Power * Math.Min(1, (1 - left) * 14); }
                front.Shape(at, ahead, size, 1, 1, p.Kind, p.Seed, c, new Vector4(1 - left, 0, 0, 0));
            }
        }

        /// <summary>A drop, drawn out along its way while it is fast; a splinter that tumbles.</summary>
        private void Flying(in Spark p, Vector2 at, float t, float left, float size, Vector4 c)
        {
            float u = t + 0.03f, slow = (1 - Mathf.Exp(-3 * u)) / 3; Vector2 d = cam.Project(p.X + p.Vx * slow, p.Y + p.Vy * slow, Math.Max(0, p.Z + p.Vz * slow - p.Pull * u * u / 2)) - at; float far = d.magnitude; c.w = Math.Min(1, left * 4);
            if (p.Kind == MagicBatch.Drop) { float reach = p.Power > 1.5f ? Mathf.Clamp(1 + far / Math.Max(0.5f, size) * 0.5f, 1.2f, 2.8f) : 1.12f; front.Shape(at, far > 1e-3f ? d / far : new Vector2(1, 0), size, reach, 1, p.Kind, p.Seed, c, new Vector4(reach, 0, 0, 0)); }
            else { float a = p.Seed * 40 + t * (6 + p.Seed * 15); front.Shape(at, new Vector2(Mathf.Cos(a), Mathf.Sin(a)), size, 1.5f, 1, p.Kind, p.Seed, c, new Vector4(t * (5 + 9 * p.Seed), 0, 0, 0)); }
        }

        /// <summary>One of the AIR client's square particles as a glowing mote, for this frame.</summary>
        public void Mote(double x, double y, double z, float size, Color c)
        {
            Vector2 at = cam.Project(x, y, z); if (cam.First) { front.Far = cam.FarAt(x, y, z); size *= Mathf.Min(2.4f, cam.ScaleAt(x, y, z)); if (front.Far < 0.3f) return; } if (Lights != null) size *= 0.5f; if (at.x < cam.Left - 20 || at.x > cam.Right + 20 || at.y < cam.Top - 20 || at.y > cam.Bottom + 20) return;
            front.Shape(at, new Vector2(0.707f, 0.707f), size * 0.85f, 1, 1, MagicBatch.Spark, 0, new Vector4(c.r, c.g, c.b, c.a), Vector4.zero);
        }

        /// <summary>One chip, drop, spark or puff that flies by itself: at and way in tiles of the map, z up.</summary>
        public void Fly(float kind, Vector3 at, Vector3 way, float pull, float size, Vector4 color, int life, float power) { if (sparkCount < sparks.Length) sparks[sparkCount++] = new Spark { X = at.x, Y = at.y, Z = at.z, Vx = way.x, Vy = way.y, Vz = way.z, Pull = pull, Size = size, Seed = In(0, 1), Born = now, Life = life, Kind = kind, Power = power, Color = color }; }

        // ---- fires that stand: torches, candles, braziers

        private static readonly ShotStyle hearth = new ShotStyle { Element = Element.Fire, Form = Form.Bolt, Rgb = 0xFF6A1A }; private readonly List<HeadDraw> hearths = new List<HeadDraw>();
        /// <summary>A flame licking up from a place of the 3D world, that many tiles high.</summary>
        public void Fire(Vector3 at, float size, Color color, int id)
        {
            double x = at.x, y = -at.z; float z = at.y + size * 0.42f, far = cam.First ? cam.FarAt(x, y, z) : 0; if (cam.First && far < 0.3f) return; Vector2 p = cam.Project(x, y, z); if (p.x < cam.Left - 40 || p.x > cam.Right + 40 || p.y < cam.Top - 40 || p.y > cam.Bottom + 60) return;
            float seed = Seed(id), t = now / 1000f, lean = Mathf.Sin(t * 2.1f + seed * 40) * 0.10f + Mathf.Sin(t * 5.3f + seed * 90) * 0.05f, half = Mathf.Max(3.2f, size * 50 * 0.30f) * cam.ScaleAt(x, y, z) * (0.94f + 0.08f * Mathf.Sin(t * 9 + seed * 60)); bool strange = color.b > color.r || color.g > color.r;
            hearths.Add(new HeadDraw { At = p, Ahead = new Vector2(lean, 1).normalized, Turn = Mathf.Atan2(1, lean), Half = half, K = 1.9f, Seed = seed, Style = hearth, Power = 0.95f + 0.1f * Mathf.Sin(t * 13 + seed * 30), Color = strange ? new Vector4(color.r, color.g, color.b, 1) : new Vector4(1, 0.42f, 0.10f, 1), Far = far });
            if (random.Next(90) == 0) Throw(hearth, x, y, z, 0.25f, size * 9);
        }

        // ---- the end of a shot

        public void Ended(Shot s, ShotStyle style, float size, ShotEnd how, World3D.ShotDesign design = null)
        {
            if (!On || how == ShotEnd.Edge) return; bool made = Lights != null && design != null; if (made && how != ShotEnd.Range) { float thin = 1 / (1 + crowd / 70f); foreach (var h in design.Hit) { float want = h.Many * thin; int n = (int)want + (random.NextDouble() < want - (int)want ? 1 : 0); if (n > 0) Scatter(h, s.X, s.Y, s.Z, Vector3.zero, n, 0.08f); } if (design.Wave > 0 && crowd < 90) Pulse(design.Rgb, s.X, s.Y, design.Wave); } Measures(style, size, out float half, out _); bool hit = how != ShotEnd.Range; if (!hit) { if (cam.First && !s.HitsPlayers) return; for (int i = crowd > 150 ? 1 : 4; i > 0; i--) Throw(style, s.X, s.Y, s.Z, 0.9f, half); return; }
            float seed = Seed(s.OwnerId + s.BulletId * 7); Blow(style, s.X, s.Y, s.Z, (0.85f + 0.35f * Part(seed, 1)) * (hit ? Mathf.Clamp(half * 3.4f, 34, 95) : Mathf.Clamp(half * 1.7f, 14, 45)), (int)((hit ? 380 : 220) * (0.85f + 0.3f * Part(seed, 2))), (hit ? 1 : 0.55f) * (made ? design.Burst : 1), seed);
            if (hit && s.HitsPlayers == false || how == ShotEnd.Target) { Vector2 p = cam.Project(s.X, s.Y); if (p.magnitude < 200) Quake = Math.Min(1, Quake + (s.HitsPlayers ? 0.35f : 0.12f)); }
            if (hit && Marks != null && Marks.Count < 40 && style.Element != Element.Steel && style.Element != Element.Holy) Marks.Add(new World3D.Scene3D.Mark { X = (float)s.X + Pm(0.1), Y = (float)s.Y + Pm(0.1), Size = Mathf.Clamp(half / 22, 0.35f, 1.1f) * In(0.8, 1.2), Element = (int)style.Element, Born = now, Life = 5200, Color = new Color((style.Rgb >> 16 & 255) / 255f, (style.Rgb >> 8 & 255) / 255f, (style.Rgb & 255) / 255f) });
            if (hit && crowd < 150 && (style.Element == Element.Fire || style.Element == Element.Steel || style.Element == Element.Lightning)) Debris(s.X, s.Y, s.Z, half, style.Element == Element.Fire);
            if (hit && !made) for (int i = crowd > 150 ? 3 : 8; i > 0; i--) Throw(style, s.X, s.Y, s.Z, 2.6f, half);
        }
        /// <summary>A thin ring that runs over the ground from where something heavy hit.</summary>
        private void Pulse(int rgb, double x, double y, float tiles) { if (boomCount == booms.Length) return; booms[boomCount++] = new Boom { X = (float)x, Y = (float)y, Z = 0.05f, Wide = tiles, Radius = tiles * WorldCamera.Tile, Seed = In(0, 1), Element = (int)Element.Arcane, Power = 0.5f, Born = now, Life = 380, Color = Tint(rgb, 1) }; }
        private void Blow(ShotStyle style, double x, double y, double z, float radius, int life, float power, float seed)
        {
            if (boomCount == booms.Length) return;
            booms[boomCount++] = new Boom { X = (float)x, Y = (float)y, Z = (float)z, Radius = radius, Seed = seed, Element = style.Prism ? -1 : (int)style.Element, Power = power, Born = now, Life = life, Color = Vary(style.Rgb, seed) };
        }
        private void Booms()
        {
            for (int i = 0; i < boomCount; i++)
            {
                ref Boom b = ref booms[i]; float age = (now - b.Born) / (float)b.Life; if (age >= 1 || age < 0) { booms[i--] = booms[--boomCount]; continue; } if (b.Wide > 0) { Ground(ref b, age); continue; }
                if (cam.First) { front.Far = cam.FarAt(b.X, b.Y, b.Z); if (front.Far < 0.3f) continue; } Vector4 c = b.Color; c.w = b.Power; Vector2 at = cam.Project(b.X, b.Y, b.Z); front.Shape(at, new Vector2(1, 0), b.Radius * cam.ScaleAt(b.X, b.Y, b.Z), 1, 1, MagicBatch.Burst, b.Seed, c, new Vector4(age, 0, b.Element, 0));
                if (b.Element != (int)Element.Steel) { c.w = b.Power * (1 - age) * 0.8f / (1 + boomCount / 20f); if (Lights != null) { c.w *= 4; Shine(b.X, b.Y, b.Z + 0.3, b.Radius / 16, c); } else light.Shape(at, new Vector2(1, 0), b.Radius * 2.4f, 1, 1, 0, 0, c, Vector4.zero); }
            }
        }

        // ---- what abilities do besides shots: the AIR client's ShowEffect

        /// <summary>What a bare colour stands for when nothing else says it.</summary>
        private ShotStyle Of(uint rgb)
        {
            int c = (int)(rgb & 0xFFFFFF); if (plain.TryGetValue(c, out var s)) return s; Color.RGBToHSV(new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255), out float h, out float sat, out float v); h *= 360;
            var e = v < 0.25f ? Element.Dark : sat < 0.2f ? Element.Holy : h < 42 || h > 345 ? Element.Fire : h < 68 ? Element.Holy : h < 165 ? Element.Nature : h < 205 ? Element.Ice : Element.Arcane; if (plain.Count > 500) plain.Clear();
            return plain[c] = new ShotStyle { Element = e, Form = Form.Orb, Rgb = v < 0.25f ? 0x8A3BFF : sat < 0.2f ? 0xFFF0C8 : c, Length = 6, Width = 6 };
        }

        /// <summary>A blast over the ground, as far as it reaches. inward: it falls in on itself.</summary>
        public void Nova(uint rgb, double x, double y, double tiles, bool inward = false)
        {
            var s = Of(rgb); if (boomCount == booms.Length || tiles <= 0) return; int busy = 0; for (int i = 0; i < boomCount; i++) if (booms[i].Wide > 0) busy++; booms[boomCount++] = new Boom { X = (float)x, Y = (float)y, Z = 0.05f, Wide = Mathf.Clamp((float)tiles, 0.5f, 14), Radius = (float)tiles * WorldCamera.Tile, Seed = In(0, 1), Element = inward ? (int)Element.Dark : (int)s.Element, Power = 1 / (1 + busy * 0.22f), Born = now, Life = 420 + (int)(tiles * 45), Color = Vary(s.Rgb, In(0, 1)) };
            if (s.Element == Element.Fire && !inward)
            {
                // a real ball of it: billows in the round, thrown outward and up
                booms[boomCount - 1].Life = 150; booms[boomCount - 1].Power *= 0.45f; int many = Math.Min(26, 9 + (int)(tiles * 6)) / (1 + busy / 2); float reach = Mathf.Min(6, (float)tiles), wide = 0.7f + reach * 0.24f;
                void Put(float kind, float px, float py, float pz, Vector3 way, float pull, float size, int life, float power, Vector4 color) { if (sparkCount < sparks.Length) sparks[sparkCount++] = new Spark { X = px, Y = py, Z = pz, Vx = way.x, Vy = way.y, Vz = way.z, Pull = pull, Size = size, Seed = In(0, 1), Born = now, Life = life, Kind = kind, Power = power, Color = color }; }
                // smoke stands behind and outlives the fire; dust runs out low; earth is thrown; the fire rolls over it; first of all a flash
                for (int i = many / 2; i > 0; i--) { float a = In(0, 6.283), far = In(0.1, 0.8), g = In(0.13, 0.24); Put(MagicBatch.Smoke, (float)x + Mathf.Cos(a) * reach * 0.40f * far, (float)y + Mathf.Sin(a) * reach * 0.40f * far, In(0.2, 0.7), new Vector3(Mathf.Cos(a) * reach * 0.8f * far, Mathf.Sin(a) * reach * 0.8f * far, In(1.0, 2.4)), 0, In(20, 32) * wide, random.Next(1500, 2600), 0.66f, new Vector4(g, g * 0.96f, g * 0.92f, 1)); }
                for (int i = 0; i < 8 + tiles * 2; i++) { float a = In(0, 6.283), v = In(1.6, 2.6) * reach; Put(MagicBatch.Smoke, (float)x, (float)y, 0.05f, new Vector3(Mathf.Cos(a) * v, Mathf.Sin(a) * v, In(0.05, 0.35)), 0, In(8, 14) * wide, random.Next(480, 900), 0.34f, new Vector4(0.24f, 0.20f, 0.16f, 1)); }
                for (int i = 0; i < 12 + tiles * 4; i++) { float a = In(0, 6.283), v = In(0.8, 3.4) * Mathf.Sqrt(reach), g = In(0.035, 0.10); Put(MagicBatch.Shard, (float)x, (float)y, 0.1f, new Vector3(Mathf.Cos(a) * v, Mathf.Sin(a) * v, In(2.4, 6.4)), 12, In(0.8, 2.4), random.Next(520, 940), 1, new Vector4(g, g * 0.82f, g * 0.64f, 1)); }
                for (int i = 0; i < many; i++) { float a = In(0, 6.283), far = Mathf.Sqrt(In(0, 1)); Put(MagicBatch.Billow, (float)x + Mathf.Cos(a) * reach * 0.30f * far, (float)y + Mathf.Sin(a) * reach * 0.30f * far, In(0.1, 0.5), new Vector3(Mathf.Cos(a) * reach * 1.6f * far, Mathf.Sin(a) * reach * 1.6f * far, In(0.9, 2.6) * (1.2f - far * 0.7f)), 0, In(22, 36) * wide, random.Next(380, 820), 0.95f, Vary(s.Rgb, In(0, 1))); }
                Put(MagicBatch.Glow, (float)x, (float)y, 0.4f, Vector3.zero, 0, 62 * wide, 120, 1.5f, new Vector4(1, 0.88f, 0.66f, 1)); Put(MagicBatch.Glow, (float)x, (float)y, 0.4f, Vector3.zero, 0, 30 * wide, 80, 2.2f, new Vector4(1, 0.97f, 0.90f, 1));
            }
            for (int i = 0; i < 10 + tiles * 5; i++) { float a = In(0, 6.283), r = (float)tiles * In(0.2, 0.9); Throw(s, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, 0.1, 1.2f, 16); }
            if (Marks != null && Marks.Count < 40 && !inward && s.Element != Element.Holy) Marks.Add(new World3D.Scene3D.Mark { X = (float)x, Y = (float)y, Size = Mathf.Clamp((float)tiles * 0.7f, 0.6f, 4), Element = (int)s.Element, Born = now, Life = 5200, Color = s.Element == Element.Fire ? new Color(1, 0.42f, 0.10f) : new Color((s.Rgb >> 16 & 255) / 255f, (s.Rgb >> 8 & 255) / 255f, (s.Rgb & 255) / 255f) });
            Vector2 p = cam.Project(x, y); if (p.magnitude < 300) Quake = Math.Min(1, Quake + 0.12f * (float)tiles);
        }
        private void Ground(ref Boom b, float age)
        {
            // laid on the ground: its corners go through the camera one by one
            float c = Mathf.Cos(cam.Angle) * b.Wide, s = Mathf.Sin(cam.Angle) * b.Wide; if (cam.First) { front.Far = cam.FarAt(b.X, b.Y, b.Z); for (int k = 0; k < 4; k++) if (cam.FarAt(b.X + (k % 2 == 0 ? c - s : -c - s), b.Y + (k % 2 == 0 ? s + c : -s + c), b.Z) < 0.3f || cam.FarAt(b.X - (k % 2 == 0 ? c - s : -c - s), b.Y - (k % 2 == 0 ? s + c : -s + c), b.Z) < 0.3f) return; }
            Vector2 p0 = cam.Project(b.X - c + s, b.Y - s - c, b.Z), p1 = cam.Project(b.X + c + s, b.Y + s - c, b.Z), p2 = cam.Project(b.X + c - s, b.Y + s + c, b.Z), p3 = cam.Project(b.X - c - s, b.Y - s + c, b.Z);
            Vector4 color = b.Color; color.w = b.Power; front.Quad(p0, p1, p2, p3, new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1), MagicBatch.Burst, b.Seed, color, new Vector4(age, 0, b.Element, 0));
            if (Lights != null) { color.w = (1 - age) * 5; Shine(b.X, b.Y, 0.8, b.Wide * 1.5f + 2, color); }
        }

        /// <summary>A bolt or beam between two places.</summary>
        public void Strike(uint rgb, double x0, double y0, double x1, double y1, bool lightning)
        {
            var s = Of(rgb); if (rays.Count > 60) return; rays.Add(new Ray { X0 = (float)x0, Y0 = (float)y0, X1 = (float)x1, Y1 = (float)y1, Z = 0.55f, Seed = In(0, 1), Element = lightning ? (int)Element.Lightning : (int)Element.Energy, Born = now, Life = lightning ? 330 : 260, Color = Vary(s.Rgb, In(0, 1)) });
            if (lightning) { Blow(new ShotStyle { Element = Element.Lightning, Rgb = s.Rgb }, x1, y1, 0.5, 46, 300, 1, In(0, 1)); for (int i = 0; i < 8; i++) Throw(new ShotStyle { Element = Element.Lightning, Rgb = s.Rgb }, x1, y1, 0.5, 2.4f, 14); }
        }
        private void Rays()
        {
            for (int i = rays.Count - 1; i >= 0; i--)
            {
                var r = rays[i]; float age = (now - r.Born) / (float)r.Life; if (age >= 1 || age < 0) { rays.RemoveAt(i); continue; } if (cam.First && (cam.FarAt(r.X0, r.Y0, r.Z) < 0.3f || cam.FarAt(r.X1, r.Y1, r.Z) < 0.3f)) continue;
                Vector2 a = cam.Project(r.X0, r.Y0, r.Z), b = cam.Project(r.X1, r.Y1, r.Z), d = b - a; float length = d.magnitude; if (length < 1) continue; front.Far = cam.First ? cam.FarAt((r.X0 + r.X1) / 2, (r.Y0 + r.Y1) / 2, r.Z) : 0; float half = 15 * cam.ScaleAt((r.X0 + r.X1) / 2, (r.Y0 + r.Y1) / 2); Vector2 side = new Vector2(-d.y, d.x) / length * half; Vector4 c = r.Color; c.w = (1 - age) * (r.Element == (int)Element.Lightning ? 1.5f : 1.2f);
                // from both ends, because a trail fades along its way
                front.Quad(b - side, b + side, a + side, a - side, new Vector2(0, -1), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, -1), MagicBatch.Trail, r.Seed, c, new Vector4(0, length / half, r.Element, 0)); front.Quad(a - side, a + side, b + side, b - side, new Vector2(0, -1), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, -1), MagicBatch.Trail, r.Seed + 0.3f, c, new Vector4(0, length / half, r.Element, 0));
                if (Lights != null) for (int k = 0; k <= 2; k++) { c.w = (1 - age) * 2.2f; Shine(Mathf.Lerp(r.X0, r.X1, k / 2f), Mathf.Lerp(r.Y0, r.Y1, k / 2f), 0.6, 3, c); }
            }
        }

        /// <summary>Something thrown in an arc, that long under way.</summary>
        public void Lob(uint rgb, double x0, double y0, double x1, double y1, int ms) { if (tosses.Count < 60) tosses.Add(new Toss { X0 = (float)x0, Y0 = (float)y0, X1 = (float)x1, Y1 = (float)y1, High = 1.7f, Born = now, Life = Math.Max(150, ms), Style = Of(rgb) }); }
        private void Tosses()
        {
            for (int i = tosses.Count - 1; i >= 0; i--)
            {
                var o = tosses[i]; float t = (now - o.Born) / (float)o.Life; if (t >= 1 || t < 0) { tosses.RemoveAt(i); if (t >= 1) Blow(o.Style, o.X1, o.Y1, 0.2, 55, 340, 1, In(0, 1)); if (o.Style.Element == Element.Fire) Debris(o.X1, o.Y1, 0.2, 18, true); continue; }
                Vector2 Spot(float q) => cam.Project(Mathf.Lerp(o.X0, o.X1, q), Mathf.Lerp(o.Y0, o.Y1, q), 0.4 + o.High * 4 * q * (1 - q)); float x = Mathf.Lerp(o.X0, o.X1, t), y = Mathf.Lerp(o.Y0, o.Y1, t), z = 0.4f + o.High * 4 * t * (1 - t); float far = cam.First ? cam.FarAt(x, y, z) : 0; if (cam.First && far < 0.35f) continue; front.Far = far;
                path[0] = Spot(t); float length = 0; for (int k = 1; k <= Steps; k++) { path[k] = Spot(Math.Max(0, t - 0.22f * k / Steps)); length += (path[k] - path[k - 1]).magnitude; } Vector2 way = path[0] - path[1]; if (way.sqrMagnitude < 1e-4f) way = Vector2.up;
                Show(o.Style, path[0], way.normalized, 11 * cam.ScaleAt(x, y, z), 1, Seed(o.Born), length, now - o.Born, 260, false, habits[(int)o.Style.Element]); if (Lights != null) { Vector4 c = Tint(o.Style.Rgb, 1.6f); Shine(x, y, z, 2.6f, c); } if (random.Next(3) == 0) Throw(o.Style, x, y, z, 0.4f, 10);
            }
        }

        /// <summary>A burst of light where somebody appears, heals or is hit by something.</summary>
        public void Flash(uint rgb, double x, double y, int motes, float size = 50) { var s = Of(rgb); Blow(s, x, y, 0.45, size, 420, 0.9f, In(0, 1)); for (int i = 0; i < motes; i++) Throw(s, x + Pm(0.3), y + Pm(0.3), In(0, 0.8), 0.7f, 14); }
        public void Motes(uint rgb, double x, double y, int count) { var s = Of(rgb); for (int i = 0; i < count; i++) Throw(s, x + Pm(0.35), y + Pm(0.35), In(0, 0.9), 0.3f, 13); if (Lights != null) Shine(x, y, 0.7, 2.6f, Tint(s.Rgb, 0.9f)); }

        // ---- the frame

        /// <summary>After every part has ticked: sparks and bursts, our heads, and the enemies' on top so nothing hides them.</summary>
        public void End(bool visible, Vector4 view, Vector4 grey)
        {
            if (!visible) { front.Begin(); light.Begin(); } else if (On && !Slow.Off("magic")) { Heads(hearths); Rays(); Tosses(); Booms(); if (!Slow.Off("sparks")) Sparks(); if (!Slow.Off("heads")) { Heads(ours); Heads(theirs); } if (grey.w > 0) light.Begin(); }
            quads = front.Quads; front.End(); light.End(); glow.Busy = front.Quads > 0 && !Slow.Off("bloom"); material.SetVector(viewId, view); lightMaterial.SetVector(viewId, view); material.SetVector(greyId, grey); material.SetFloat(timeId, now % 3600000 / 1000f);
        }
        public void Dispose() { front.Dispose(); light.Dispose(); }

        private static float Seed(int n) { double d = n * 0.61803398875; return (float)(d - Math.Floor(d)); }
        private static Vector4 Tint(int rgb, float a) => new Vector4((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, a);

        // ---- "-gallery" (development): every element in every shape round the player

        private ShotStyle[] gallery;
        /// <summary>page 1 to 4: three elements close up on a dark ground, 5: five of one kind beside each other. 0: all of them where we stand.</summary>
        public void Gallery(int page)
        {
            int elements = habits.Length, forms = 8;
            if (gallery == null)
            {
                gallery = new ShotStyle[elements * forms]; int[] rgb = { 0xB050FF, 0xFF6A1A, 0x8FDCFF, 0x9FC4FF, 0x7CE03A, 0x3FA0FF, 0xFFE08A, 0x8A3BFF, 0xE01830, 0x30FF70, 0xDDE6F2 };
                for (int e = 0; e < elements; e++) for (int f = 0; f < forms; f++) gallery[e * forms + f] = new ShotStyle { Element = (Element)e, Form = (Form)f, Rgb = rgb[e], Length = f == 0 || f == 4 ? 6 : f == 5 || f == 6 ? 4 : 9, Width = f == 5 || f == 6 ? 7 : f == 0 || f == 4 ? 6 : 3.5f };
            }
            if (page > 0)
            {
                front.Quad(new Vector2(cam.Left, cam.Top), new Vector2(cam.Right, cam.Top), new Vector2(cam.Right, cam.Bottom), new Vector2(cam.Left, cam.Bottom), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, MagicBatch.Plain, 0, Tint(0x24262C, 1), Vector4.zero);
                int[] show = page > 4 ? new[] { 0, 0, 0, 0, 0 } : new[] { 0, 1, 2, 4, 6 }; float w = cam.Width * 0.79f / show.Length, h = cam.Height / 3;
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < show.Length; i++)
                    {
                        int e = page > 4 ? new[] { 1, 0, 10 }[row] : Math.Min(elements - 1, (page - 1) * 3 + row), f = page > 4 ? new[] { 0, 4, 6 }[row] : show[i]; var style = gallery[e * forms + f]; var at = new Vector2(cam.Left + w * (i + 0.72f), cam.Top + h * (row + 0.36f)); float length = w * 0.62f;
                        for (int j = 0; j <= Steps; j++) path[j] = at - new Vector2(length * j / Steps, 0);
                        Measures(style, 100 * cam.Width / 1000, out float half, out float k); float seed = Seed(e * 9 + f + i * (page > 4 ? 1 : 0)); half *= 0.88f + 0.26f * Part(seed, 1); Show(style, at, new Vector2(1, 0), half, k, seed, length, now % 100000 + 300, habits[e].TrailMs, true, habits[e]);
                        float age = page > 4 ? 0.4f : (i + 0.6f) / 6; Vector4 c = Tint(style.Rgb, 1); front.Shape(at + new Vector2(-w * 0.2f, h * 0.46f), new Vector2(1, 0), h * 0.24f, 1, 1, MagicBatch.Burst, page > 4 ? seed : 0.3f, c, new Vector4(age, 0, e, 0));
                    }
                return;
            }
            float cw = (cam.Width - 160 / cam.PixelsPerUnit) / forms * 0.78f, ch = cam.Height / (elements + 0.5f); crowd = 0;
            for (int e = 0; e < elements; e++)
                for (int f = 0; f < forms; f++)
                {
                    var style = gallery[e * forms + f]; var at = new Vector2(cam.Left + cw * (f + 0.75f), cam.Top + ch * (e + 0.7f)); float length = 90; for (int i = 0; i <= Steps; i++) path[i] = at - new Vector2(length * i / Steps, 0);
                    Measures(style, 170, out float half, out float k); Show(style, at, new Vector2(1, 0), half, k, Seed(e * 9 + f), length, now % 100000 + 300, habits[e].TrailMs, true, habits[e]);
                    if (now / 900 != before / 900 && f % 2 == e % 2) { var w = cam.Unproject(at + new Vector2(cw * 0.42f, 0)); Blow(style, w.x, w.y, 0, 42, 700, 1, Seed(e + f)); for (int i = 0; i < 6; i++) Throw(style, w.x, w.y, 0, 2, half); }
                }
        }
    }
}
