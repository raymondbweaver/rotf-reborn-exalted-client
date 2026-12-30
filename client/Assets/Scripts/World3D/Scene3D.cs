using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using RotfReborn.WorldView;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    public struct Light3 { public Vector3 At; public float Reach; public Color Color; }

    /// <summary>
    /// Exalted's world in three dimensions: a tilted camera, a sun, moving lights, a ground of real materials and round bodies. It draws into a picture
    /// that the flat camera lays behind the shots, names and bars. Map x is Unity's x, map y its -z, height its y; a tile is one unit.
    /// </summary>
    public sealed class Scene3D
    {
        public const int Layer = 30; private const int Map = 64, MaxLights = 48;
        private readonly WorldCamera cam; private readonly SpriteBaker baker; private readonly WorldAtlas atlas; private readonly Func<int, GroundDef> groundDef;
        private GameObject root, behind; private Camera eye; private Light sun; private Material lit, ground, grass, air, stones, track, behindMaterial; private RenderTexture tracks; private GraphicsBuffer stone; private readonly List<Vector2> barren = new List<Vector2>(); private readonly List<Vector4> steps = new List<Vector4>(); private RenderTexture picture; private Mesh sheet; private Post3D post;
        private readonly Texture2D kinds; private readonly FineTiles fine = new FineTiles(); private readonly Slot[] slots = new Slot[Map * Map]; private bool kindsChanged;
        private struct Slot { public int X, Y; public Cell Face; public bool Set; public Stuff Stuff; }
        public readonly Bodies Bodies = new Bodies(); public readonly List<Light3> Lights = new List<Light3>(); private readonly Vector4[] lightAt = new Vector4[MaxLights], lightColor = new Vector4[MaxLights];
        private readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); private readonly Dictionary<int, Stuff> soils = new Dictionary<int, Stuff>(); private readonly Dictionary<object, Mesh> shapes = new Dictionary<object, Mesh>();
        private static readonly int rectId = Shader.PropertyToID("_Rect"), tintId = Shader.PropertyToID("_Tint"), flashId = Shader.PropertyToID("_Flash"), surfaceId = Shader.PropertyToID("_Surface"), swayId = Shader.PropertyToID("_Sway"), stuffId = Shader.PropertyToID("_Stuff");
        public int Drawn { get; private set; }
        public bool On { get; private set; }

        public Scene3D(WorldCamera cam, SpriteBaker baker, WorldAtlas atlas, Func<int, GroundDef> groundDef)
        {
            this.cam = cam; this.baker = baker; this.atlas = atlas; this.groundDef = groundDef;
            kinds = New(Map);
        }
        private static Texture2D New(int n) { var t = new Texture2D(n, n, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat, hideFlags = HideFlags.HideAndDontSave }; t.SetPixels32(new Color32[n * n]); t.Apply(); return t; }

        private void Build(GameObject flat)
        {
            root = new GameObject("World 3D"); UnityEngine.Object.DontDestroyOnLoad(root); foreach (var c in Camera.allCameras) c.cullingMask &= ~(1 << Layer);
            var e = new GameObject("Eye"); e.transform.SetParent(root.transform, false); eye = e.AddComponent<Camera>(); eye.cullingMask = 1 << Layer; eye.clearFlags = CameraClearFlags.SolidColor; eye.backgroundColor = Color.black; eye.allowHDR = true; eye.allowMSAA = true;
            eye.depth = -20; eye.nearClipPlane = 1; eye.farClipPlane = 90; eye.renderingPath = RenderingPath.Forward; eye.depthTextureMode = DepthTextureMode.Depth; eye.useOcclusionCulling = false; post = e.AddComponent<Post3D>();
            var s = new GameObject("Sun"); s.transform.SetParent(root.transform, false); sun = s.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = 1; sun.shadowBias = 0.03f; sun.shadowNormalBias = 0.25f; sun.cullingMask = 1 << Layer; sun.renderMode = LightRenderMode.ForcePixel;
            lit = new Material(Resources.Load<Shader>("World3D/Lit3D")) { mainTexture = atlas.Texture, hideFlags = HideFlags.HideAndDontSave }; ground = new Material(Resources.Load<Shader>("World3D/Ground3D")) { hideFlags = HideFlags.HideAndDontSave }; Shader.SetGlobalTexture("_Colors", fine.Colors); Shader.SetGlobalTexture("_Kinds", kinds); grass = new Material(Resources.Load<Shader>("World3D/Grass3D")) { hideFlags = HideFlags.HideAndDontSave }; stones = new Material(Resources.Load<Shader>("World3D/Stones3D")) { hideFlags = HideFlags.HideAndDontSave }; track = new Material(Resources.Load<Shader>("World3D/Tracks3D")) { hideFlags = HideFlags.HideAndDontSave };
            tracks = new RenderTexture(2048, 2048, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave }; var was = RenderTexture.active; RenderTexture.active = tracks; GL.Clear(false, true, Color.clear); RenderTexture.active = was; Shader.SetGlobalTexture("_Tracks", tracks); air = new Material(Resources.Load<Shader>("World3D/Air3D")) { hideFlags = HideFlags.HideAndDontSave };
            noise = MagicNoise.Make(true); Shader.SetGlobalTexture("_Noise", noise); growth = Resources.Load<ComputeShader>("World3D/Growth3D"); maps = Maps; plain = New(Map); Shader.SetGlobalTexture("_Plain", plain); means = New(Map); trims = New(Map); Shader.SetGlobalTexture("_Mean", means); Shader.SetGlobalTexture("_Trim", trims); sheet = Sheet(29, 4); ring = Ring(); beyond = new Material(Resources.Load<Shader>("World3D/Beyond3D")) { hideFlags = HideFlags.HideAndDontSave }; foreach (var (name, id) in new[] { ("Alps", "_Alps"), ("Hills", "_Hills"), ("Mesas", "_Mesas") }) Shader.SetGlobalTexture(id, Resources.Load<Texture2D>("World3D/Horizon/" + name));
            behind = new GameObject("Behind") { layer = flat.layer }; behind.transform.SetParent(flat.transform, false); behindMaterial = new Material(Resources.Load<Shader>("World3D/Behind3D")) { hideFlags = HideFlags.HideAndDontSave, renderQueue = 1000 };
            var q = new Mesh { hideFlags = HideFlags.HideAndDontSave, vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f) }; behind.AddComponent<MeshFilter>().sharedMesh = q; behind.AddComponent<MeshRenderer>().sharedMaterial = behindMaterial;
        }

        private Mesh ring; private Material beyond;
        /// <summary>Land beyond the sheet: rings of growing size from 24 tiles to 75.</summary>
        private static Mesh Ring()
        {
            const int round = 160, rings = 30; var v = new Vector3[(round + 1) * rings]; var t = new List<int>(); for (int j = 0; j < rings; j++) for (int i = 0; i <= round; i++) { float a = i * Mathf.PI * 2 / round, r = 24 + 51 * Mathf.Pow(j / (rings - 1f), 1.35f); v[j * (round + 1) + i] = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); }
            for (int j = 0; j + 1 < rings; j++) for (int i = 0; i < round; i++) { int a = j * (round + 1) + i, b = a + round + 1; t.Add(a); t.Add(b); t.Add(a + 1); t.Add(a + 1); t.Add(b); t.Add(b + 1); }
            var m = new Mesh { hideFlags = HideFlags.HideAndDontSave, vertices = v }; m.SetTriangles(t, 0); m.RecalculateNormals(); m.bounds = new Bounds(Vector3.zero, new Vector3(160, 20, 160)); m.UploadMeshData(true); return m;
        }

        /// <summary>A flat sheet of (2 reach)Ãƒâ€šÃ‚Â² tiles, cut fine enough for the ground to sink at the water.</summary>
        private static Mesh Sheet(int reach, int cuts)
        {
            int n = reach * 2 * cuts + 1; var v = new Vector3[n * n]; var t = new int[(n - 1) * (n - 1) * 6]; for (int j = 0, k = 0; j < n; j++) for (int i = 0; i < n; i++) v[k++] = new Vector3(i / (float)cuts - reach, 0, j / (float)cuts - reach);
            for (int j = 0, k = 0; j + 1 < n; j++) for (int i = 0; i + 1 < n; i++) { int a = j * n + i; t[k++] = a; t[k++] = a + n; t[k++] = a + 1; t[k++] = a + 1; t[k++] = a + n; t[k++] = a + n + 1; }
            var m = new Mesh { indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = t }; m.RecalculateNormals(); m.bounds = new Bounds(Vector3.zero, new Vector3(reach * 2, 4, reach * 2)); m.UploadMeshData(true); return m;
        }

        /// <summary>At the start of the game: everything is made and the card's driver builds its programs, which would else stop the first moment in the world.</summary>
        public void Prepare(GameObject flat)
        {
            if (root != null) return; var watch = System.Diagnostics.Stopwatch.StartNew(); Build(flat); root.SetActive(false); behind.SetActive(false); foreach (var s in Resources.LoadAll<Shader>("World3D")) ready.Add(s); foreach (var s in Resources.LoadAll<Material>("World3D")) ready.Add(s); if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D12) Shader.WarmupAllShaders(); /* under Direct3D 12 it saves nothing, measured, and Intel's driver dies of it: the game did not start there */ if (grassland == null) grassland = new Growth(); for (int k = 0; k < 2; k++) grassland.Work(growth, k, new List<Vector2> { Vector2.one * k }, 1, 3, -1, maps); if (Slow.On) Debug.Log($"prepared in {watch.ElapsedMilliseconds} ms");
        }
        private readonly List<UnityEngine.Object> ready = new List<UnityEngine.Object>();

        /// <summary>On or off for this frame, before anything is drawn.</summary>
        public void Begin(bool on, GameObject flat, int now)
        {
            if (on && root == null) Build(flat);
            if (on != On) { On = on; if (root != null) { root.SetActive(on); behind.SetActive(on); } if (on) { QualitySettings.shadows = ShadowQuality.All; QualitySettings.shadowResolution = ShadowResolution.VeryHigh; QualitySettings.shadowCascades = 2; QualitySettings.shadowDistance = 45; QualitySettings.pixelLightCount = 1; } else if (picture != null) { picture.Release(); UnityEngine.Object.Destroy(picture); picture = null; } }
            this.now = now; Hills = on; Steep = on && cam.First && !Indoors ? 2.1f : 1; WorldCamera.Swell = Hill; Lights.Clear(); meadows.Clear(); barren.Clear(); underCount = 0; Drawn = 0; if (!on) return; Bodies.Tick(now); Shader.SetGlobalFloat("_Time3", now % 3600000 / 1000f);
        }
        public void Enter() { Array.Clear(slots, 0, slots.Length); Array.Clear(swell, 0, swell.Length); Marks.Clear(); fresh = freshly = kindsChanged = true; }
        public void Dispose() { if (picture != null) picture.Release(); grassland?.Dispose(); rubble?.Dispose(); stone?.Dispose(); fine.Dispose(); dueTiles?.Dispose(); underBuffer?.Dispose(); bake?.Release(); stuff?.Release(); form?.Release(); }

        /// <summary>What a blow leaves on the ground: scorched, frozen, wet.</summary>
        public struct Mark { public float X, Y, Size; public int Element, Born, Life; public Color Color; }
        public readonly List<Mark> Marks = new List<Mark>(); private readonly Vector4[] markAt = new Vector4[40], markLook = new Vector4[40]; private int now;
        /// <summary>Tufts of grass to a tile.</summary>
        public int Tufts => Detail == 0 ? 40 : Detail == 1 ? 16 : 0;
        /// <summary>The option World Detail: 0 all of it, 1 less grass and finer things, 2 what an old machine can draw.</summary>
        public int Detail; private const float LowPart = 0.7f; private int detailMade = -1;
        private readonly List<Vector2> meadows = new List<Vector2>();

        /// <summary>A foot set down at a place of the map, toward an angle, as long as it is.</summary>
        public void Step(float x, float y, float angle, float size) { if (steps.Count < 200) steps.Add(new Vector4(x, y, angle, size)); }

        private static Vector3[] Pebble()
        {
            // an octahedron cut finer twice and pushed out to a ball: 128 faces
            var t = new List<Vector3>(); Vector3 u = Vector3.up, f = Vector3.forward, r = Vector3.right; Vector3[] ring = { r, f, -r, -f }; for (int i = 0; i < 4; i++) { t.Add(u); t.Add(ring[(i + 1) % 4]); t.Add(ring[i]); t.Add(-u); t.Add(ring[i]); t.Add(ring[(i + 1) % 4]); }
            for (int pass = 0; pass < 2; pass++) { var o = new List<Vector3>(); for (int i = 0; i < t.Count; i += 3) { Vector3 a = t[i], b = t[i + 1], c = t[i + 2], ab = (a + b).normalized, bc = (b + c).normalized, ca = (c + a).normalized; o.AddRange(new[] { a, ab, ca, ab, b, bc, ca, bc, c, ab, bc, ca }); } t = o; }
            return t.ToArray();
        }

        /// <summary>One kind of growth: the tiles it stands on, and what the compute shader made of them.</summary>
        private sealed class Growth
        {
            public readonly GraphicsBuffer Tiles = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 2048, 8), Out = new GraphicsBuffer(GraphicsBuffer.Target.Append, 2048 * 40, 32), Args = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, 1, 16); private int seen, each = -1, map = -1; private readonly uint[] args = new uint[4];
            public void Work(ComputeShader c, int kernel, List<Vector2> tiles, int perTile, int corners, int mapVersion, Action<ComputeShader, int> maps)
            {
                int n = Math.Min(2048, tiles.Count), sum = n; for (int i = 0; i < n; i++) sum = sum * 31 + (int)tiles[i].x * 7919 + (int)tiles[i].y; if (sum == seen && perTile == each && map == mapVersion) return; seen = sum; each = perTile; map = mapVersion;
                Tiles.SetData(tiles, 0, 0, n); Out.SetCounterValue(0); maps(c, kernel); c.SetBuffer(kernel, "_Tiles", Tiles); c.SetBuffer(kernel, "_Out", Out); c.SetInt("_Count", n); c.SetInt("_Each", perTile); int groups = (n * perTile + 63) / 64; if (groups > 0) c.Dispatch(kernel, Math.Min(groups, 4096), 1, 1);
                args[0] = (uint)corners; Args.SetData(args); GraphicsBuffer.CopyCount(Out, Args, 4);
            }
            public void Dispose() { Tiles.Dispose(); Out.Dispose(); Args.Dispose(); }
        }
        private Growth grassland, rubble; private ComputeShader growth; private int mapVersion; private Texture2D noise; private Texture2D plain; private Action<ComputeShader, int> maps;
        private void Maps(ComputeShader c, int k) { c.SetTexture(k, "_Colors", fine.Colors); c.SetTexture(k, "_Kinds", kinds); c.SetTexture(k, "_Plain", plain); c.SetTexture(k, "_Mean", means); c.SetTexture(k, "_Trim", trims); c.SetTexture(k, "_Noise", noise); c.SetTexture(k, "_Tracks", tracks); c.SetFloat("_TilePx", 90); c.SetFloat("_Time3", 0); }

        private void Grow(Vector3 focus)
        {
            if (Tufts > 0 && meadows.Count > 0)
            {
                if (grassland == null) grassland = new Growth(); grassland.Work(growth, 0, meadows, Tufts, 15 * 5, mapVersion, maps); grass.SetBuffer("_Tufts", grassland.Out);
                Graphics.DrawProceduralIndirect(grass, new Bounds(focus, Vector3.one * 60), MeshTopology.Triangles, grassland.Args, 0, eye, null, ShadowCastingMode.Off, true, Layer);
            }
            if (barren.Count > 0 && Detail < 2)
            {
                if (stone == null) { var shape = Pebble(); stone = new GraphicsBuffer(GraphicsBuffer.Target.Structured, shape.Length, 12); stone.SetData(shape); stones.SetBuffer("_Stone", stone); rubble = new Growth(); }
                rubble.Work(growth, 1, barren, 5, stone.count, mapVersion, maps); stones.SetBuffer("_Tufts", rubble.Out); Graphics.DrawProceduralIndirect(stones, new Bounds(focus, Vector3.one * 60), MeshTopology.Triangles, rubble.Args, 0, eye, null, ShadowCastingMode.Off, true, Layer);
            }
        }

        /// <summary>What can be known beforehand about the land in the maps: where all neighbours are alike, where all is known, how much it may swell; and a guess at what lies where nobody has been.</summary>
        private void Learn()
        {
            mapVersion++; int cx = Mathf.FloorToInt((float)cam.X), cy = Mathf.FloorToInt((float)cam.Y); learntX = cx; learntY = cy; const int m = Map - 1, n = Map * Map; Array.Clear(shares, 0, shares.Length); wave.Clear();
            for (int y = cy - 31; y <= cy + 32; y++)
                for (int x = cx - 31; x <= cx + 32; x++)
                {
                    int i = (y & m) * Map + (x & m); ref Slot s = ref slots[i]; if (!s.Set || s.X != x || s.Y != y) { land[i] = default; steps0[i] = 255; continue; }
                    land[i] = real[i]; tone[i] = tones[i]; steps0[i] = 0; int far = (x - cx) * (x - cx) + (y - cy) * (y - cy); if (far < 100) shares[real[i].g > 0 ? 9 : real[i].r] += 1f / (1 + far * 0.03f); if (real[i].g == 0) wave.Add(i);
                }
            // the land most of it is, and its colour, for what lies farther than the maps reach
            float top = 0; for (int k = 1; k < 9; k++) if (shares[k] > top && !GroundStyle.Liquid((Soil)k)) { top = shares[k]; most = (byte)k; } if (top > 0) { Vector3 sum = Vector3.zero; int many = 0; for (int i = 0; i < n; i += 3) if (steps0[i] == 0 && land[i].r == most && land[i].g == 0) { sum += new Vector3(tone[i].r, tone[i].g, tone[i].b); many++; } if (many > 0) mostTone = sum / (many * 255); } else if (most == 0) most = (byte)Soil.Rock;
            { int white = 0, yellow = 0; for (int i = 0; i < n; i++) if (steps0[i] == 0) { if (land[i].r == (byte)Soil.Snow) white++; else if (land[i].r == (byte)Soil.Sand) yellow++; } bool snowy = white > 60, sands = yellow > 60 && !snowy; if (snowy != powder || sands != sands0) { powder = snowy; sands0 = sands; for (int i = 0; i < due.Length; i++) due[i] = true; dues = due.Length; } Shader.SetGlobalFloat("_Powder", snowy ? 1 : 0); Shader.SetGlobalFloat("_Sandy", sands ? 1 : 0); }
            // the guess: land runs on; past what was built there is rock in the dark, or the nearest land under the sky
            if (Indoors || wave.Count == 0) { wave.Clear(); for (int i = 0; i < n; i++) if (steps0[i] == 0) wave.Add(i); }
            for (int at = 0; at < wave.Count; at++)
            {
                int i = wave[at], x = i & m, y = i >> 6, s = steps0[i] + 1; if (s > 40) continue;
                for (int k = 0; k < 4; k++) { int o = (y + (k == 0 ? -1 : k == 1 ? 1 : 0) & m) * Map + (x + (k == 2 ? -1 : k == 3 ? 1 : 0) & m); if (steps0[o] != 255) continue; steps0[o] = (byte)s; bool laid = land[i].g > 0; land[o] = laid ? new Color32((byte)Soil.Rock, 0, 128, 128) : land[i]; tone[o] = laid ? new Color32(58, 56, 62, 255) : tone[i]; wave.Add(o); }
            }
            var kind = kinds.GetRawTextureData<Color32>(); var to = plain.GetRawTextureData<Color32>(); var mean = means.GetRawTextureData<Color32>(); var trim = trims.GetRawTextureData<Color32>();
            for (int y = 0; y < Map; y++)
                for (int x = 0; x < Map; x++)
                {
                    int i = y * Map + x; var own = land[i]; bool alike = true, firm = own.g == 0 && !GroundStyle.Liquid((Soil)own.r); for (int j = -1; j <= 1; j++) for (int k = -1; k <= 1; k++) { var o = land[(y + j & m) * Map + (x + k & m)]; if (o.r != own.r || (o.g > 0) != (own.g > 0)) alike = false; if (o.g > 0 || GroundStyle.Liquid((Soil)o.r)) firm = false; }
                    bool known = steps0[i] == 0; for (int j = -4; j <= 4 && known; j += 2) for (int k = -4; k <= 4; k += 2) if (steps0[(y + j & m) * Map + (x + k & m)] != 0) { known = false; break; }
                    swell[i] = firm ? 1 : 0; kind[i] = own; mean[i] = tone[i]; trim[i] = own.r == (byte)Soil.Cloth && slots[i].Stuff != null ? slots[i].Stuff.Trim : default; to[i] = new Color32((byte)(alike ? 255 : 0), (byte)(known ? 255 : 0), (byte)Math.Min(255, steps0[i] * 6), (byte)(firm ? 255 : 0));
                }
            // what looks other than when it was last baked, and everything two tiles round it, is due again
            for (int y = 0; y < Map; y++)
                for (int x = 0; x < Map; x++)
                {
                    int i = y * Map + x, wx = cx - 31 + (x - (cx - 31) & m), wy = cy - 31 + (y - (cy - 31) & m); ref Baked b = ref baked[i]; bool moved = b.X != wx || b.Y != wy; if (!moved && b.Kind.Equals(kind[i]) && b.Tone.Equals(mean[i]) && b.Trim.Equals(trim[i]) && b.Swell == swell[i]) continue;
                    b = new Baked { X = wx, Y = wy, Kind = kind[i], Tone = mean[i], Trim = trim[i], Swell = swell[i] }; for (int j = -2; j <= 2; j++) for (int k = -2; k <= 2; k++) { int o = (y + j & m) * Map + (x + k & m); if (!due[o]) { due[o] = true; dues++; } }
                }
            kinds.Apply(false); plain.Apply(false); means.Apply(false); trims.Apply(false);
        }
        private struct Baked { public int X, Y; public Color32 Kind, Tone, Trim; public float Swell; }
        private readonly Baked[] baked = new Baked[Map * Map]; private readonly bool[] due = new bool[Map * Map]; private int dues; private RenderTexture stuff, form; private GraphicsBuffer dueTiles; private readonly Vector2[] dueNow = new Vector2[Map * Map]; private CommandBuffer bake; private readonly RenderTargetIdentifier[] both = new RenderTargetIdentifier[2]; private int[] outward; private static readonly int dueId = Shader.PropertyToID("_Due");

        /// <summary>Works out the land tile by tile, once: the nearest first, a few a frame, so that nobody feels it.</summary>
        private void Bake()
        {
            int px = Detail == 0 ? 64 : 32; if (stuff == null || stuff.width != Map * px)
            {
                stuff?.Release(); form?.Release(); RenderTexture One() { var t = new RenderTexture(Map * px, Map * px, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, useMipMap = true, autoGenerateMips = false, anisoLevel = 12, hideFlags = HideFlags.HideAndDontSave }; t.Create(); return t; }
                stuff = One(); form = One(); Shader.SetGlobalTexture("_Cooked1", stuff); Shader.SetGlobalTexture("_Cooked2", form); for (int i = 0; i < due.Length; i++) due[i] = true; dues = due.Length; both[0] = stuff; both[1] = form;
                if (dueTiles == null) { dueTiles = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Map * Map, 8); bake = new CommandBuffer { name = "Bake" }; outward = new int[Map * Map]; for (int i = 0; i < outward.Length; i++) outward[i] = i; int Far(int i) { int x = (i & 63) - 31, y = (i >> 6) - 31; return x * x + y * y; } Array.Sort(outward, (a, b) => Far(a) != Far(b) ? Far(a).CompareTo(Far(b)) : a.CompareTo(b)); }
            }
            Shader.SetGlobalFloat("_Cook", 1); if (dues == 0) return; int most = freshly ? due.Length : 220, n = 0; const int m = Map - 1; freshly = false;
            for (int k = 0; k < outward.Length && n < most; k++) { int x = learntX + (outward[k] & 63) - 31, y = learntY + (outward[k] >> 6) - 31, i = (y & m) * Map + (x & m); if (!due[i]) continue; due[i] = false; dueNow[n++] = new Vector2(x, y); }
            if (n == 0) { dues = 0; return; } dues -= n; dueTiles.SetData(dueNow, 0, 0, n); ground.SetBuffer(dueId, dueTiles); ground.SetFloat("_CookPx", px); bake.Clear(); bake.SetRenderTarget(both, both[0]); bake.DrawProcedural(Matrix4x4.identity, ground, ground.passCount - 1, MeshTopology.Triangles, 6, n); bake.GenerateMips(stuff); bake.GenerateMips(form); Graphics.ExecuteCommandBuffer(bake);
        }
        private bool freshly = true;
        private Texture2D means, trims; private readonly Color32[] real = new Color32[Map * Map], tones = new Color32[Map * Map], land = new Color32[Map * Map], tone = new Color32[Map * Map]; private readonly byte[] steps0 = new byte[Map * Map]; private readonly List<int> wave = new List<int>(Map * Map); private int learntX, learntY; private readonly float[] shares = new float[14];

        /// <summary>How high the land has swollen at a place: the same sum as hill() in Soil3D.cginc.</summary>
        public static float Hill(double x, double y)
        {
            if (!Hills) return 0; float fx = (float)x - 0.5f, fy = (float)y - 0.5f; int ix = Mathf.FloorToInt(fx), iy = Mathf.FloorToInt(fy); fx -= ix; fy -= iy; const int m = Map - 1; float a = Mathf.Lerp(swell[(iy & m) * Map + (ix & m)], swell[(iy & m) * Map + (ix + 1 & m)], fx), b = Mathf.Lerp(swell[(iy + 1 & m) * Map + (ix & m)], swell[(iy + 1 & m) * Map + (ix + 1 & m)], fx), s = Mathf.Lerp(a, b, fy); if (s <= 0) return 0;
            float u = (float)x, w = (float)y; return (Mathf.Sin(u * 0.41f + Mathf.Sin(w * 0.23f) * 1.7f) + Mathf.Sin(w * 0.47f + Mathf.Sin(u * 0.31f) * 1.4f) + 0.5f * Mathf.Sin(u * 0.93f - w * 0.71f)) * 0.055f * Steep * s;
        }
        private static readonly float[] swell = new float[Map * Map]; private bool powder, sands0; public static bool Hills; /// <summary>Seen from the ground the land may swell more than from above, where things must stand where they are.</summary>
        public static float Steep = 1;
        /// <summary>What lies at a square: its land, whether somebody has seen it, whether it is wild land with wild land round it.</summary>
        public Soil LandAt(int x, int y, out bool seen, out bool wild) { int i = (y & Map - 1) * Map + (x & Map - 1); bool near = Math.Abs(x - learntX) < 31 && Math.Abs(y - learntY) < 31; seen = near && steps0[i] == 0; wild = near && swell[i] > 0; return near ? (Soil)land[i].r : (Soil)most; }
        public int LandVersion => mapVersion; private byte most; private Vector3 mostTone = new Vector3(0.3f, 0.3f, 0.3f);
        /// <summary>Beyond everything the server shows the land rises to hills. far: tiles from us.</summary>
        public static float Beyond(float x, float y, float far)
        {
            float t = Mathf.Clamp01((far - 23) / 30); if (t <= 0) return 0; t = t * t * (3 - 2 * t); return t * (1.5f + 1.3f * Mathf.Sin(x * 0.083f + Mathf.Sin(y * 0.061f) * 1.9f) + 1.1f * Mathf.Sin(y * 0.097f + Mathf.Sin(x * 0.071f) * 1.6f) + 0.5f * Mathf.Sin(x * 0.21f - y * 0.17f));
        }
        public bool Outside => On && !Indoors;

        // ---- places

        /// <summary>A place of the map in the 3D world, standing on the land there.</summary>
        public static Vector3 At(double x, double y, double z = 0) => new Vector3((float)x, (float)z + Hill(x, y), (float)-y);
        public static Vector3 Flat(double x, double y, double z = 0) => new Vector3((float)x, (float)z, (float)-y);
        /// <summary>Turned toward the viewer and leaning back a little, so that a body seen from above keeps its height.</summary>
        public Quaternion Facing(float turn = 0) => Quaternion.Euler(0, cam.Angle * Mathf.Rad2Deg, 0) * Quaternion.Euler(Lean, 0, 0) * Quaternion.Euler(0, turn, 0);
        private float Lean => cam.First ? 0 : 24;
        /// <summary>A dungeon: no sky, no clouds.</summary>
        public bool Indoors;
        /// <summary>Things stand higher when seen from the ground.</summary>
        public float Tall => cam.First ? 1.8f : 1; public bool First => cam.First;

        // ---- ground

        /// <summary>What a kind of tile is: its land, its colour, the colour of its border if it is cloth, its byte in the map.</summary>
        private sealed class Stuff { public Soil Soil; public Color32 Mean, Trim; public byte Laid; }
        public Soil SoilOf(Square s) => StuffOf(s).Soil;
        private Stuff StuffOf(Square s)
        {
            if (soils.TryGetValue(s.Type, out var k)) return k;
            long r = 0, g = 0, b = 0; int n = 0; float light = 0, light2 = 0; var c = s.Own; for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) { var p = c.At(x, y); if (p.a < 100) continue; r += p.r; g += p.g; b += p.b; n++; float l = Light(p); light += l; light2 += l * l; }
            float dx = 0, dy = 0; for (int y = 0; y + 1 < c.H; y++) for (int x = 0; x + 1 < c.W; x++) { int l = c.At(x, y).r; dx += Mathf.Abs(c.At(x + 1, y).r - l); dy += Mathf.Abs(c.At(x, y + 1).r - l); } // boards run along the lines of their picture
            n = Math.Max(1, n); k = new Stuff { Soil = GroundStyle.Of(s.Def.Id, s.Def.Animate != null, s.Def.Sink, (int)(r / n) << 16 | (int)(g / n) << 8 | (int)(b / n)), Mean = new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), 255) };
            float spread = Mathf.Sqrt(Mathf.Max(0, light2 / n - light / n * (light / n))); bool rich = spread > 0.11f || k.Soil == Soil.Strange || s.Def.Animate != null; k.Laid = (byte)(!GroundStyle.Built(k.Soil) ? 0 : (dx > dy ? 200 : 255) - (rich ? 1 : 0));
            if (k.Soil == Soil.Cloth && n > 1)
            {
                Color32 main = c.At(0, 0); int most = 0; for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) { var p = c.At(x, y); int same = 0; for (int i = 0; i < c.W * c.H; i++) if (Apart(p, c.At(i % c.W, i / c.W)) < 0.12f) same++; if (same > most) { most = same; main = p; } }
                k.Mean = main; k.Trim = Border(c, main);
            }
            return soils[s.Type] = k;
        }
        /// <summary>The colour in a piece of cloth farthest from its main one that is more than a speck.</summary>
        private static Color32 Border(Cell c, Color32 main)
        {
            Color32 best = default; float farthest = 0.25f; for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) { var p = c.At(x, y); if (p.a < 100) continue; float d = Apart(p, main); if (d <= farthest) continue; int same = 0; for (int i = 0; i < c.W * c.H; i++) if (Apart(p, c.At(i % c.W, i / c.W)) < 0.2f) same++; if (same >= 3 && same < c.W * c.H * 0.45f) { farthest = d; best = new Color32(p.r, p.g, p.b, 255); } }
            return best;
        }
        private static float Light(Color32 p) => (p.r * 0.3f + p.g * 0.59f + p.b * 0.11f) / 255; private static float Apart(Color32 a, Color32 b) { float r = (a.r - b.r) / 255f, g = (a.g - b.g) / 255f, c = (a.b - b.b) / 255f; return Mathf.Sqrt(r * r + g * g + c * c); }

        /// <summary>A square in view: its place in the two maps, if it changed.</summary>
        public void Tile(Square s)
        {
            int mx = s.X & Map - 1, my = s.Y & Map - 1; ref Slot slot = ref slots[my * Map + mx]; var stuff = StuffOf(s); var soil = stuff.Soil; if (soil == Soil.Grass || soil >= Soil.Sand && soil <= Soil.Rock) { Vector2 q = cam.Project(s.X + 0.5, s.Y + 0.5); float gx = s.X - (float)cam.X, gy = s.Y - (float)cam.Y; if (cam.First && gx * gx + gy * gy < 9 || q.x > cam.Left - 60 && q.x < cam.Right + 60 && q.y > cam.Top - 60 && q.y < cam.Bottom + 90) { meadows.Add(new Vector2(s.X, s.Y)); if (soil != Soil.Grass) barren.Add(new Vector2(s.X, s.Y)); } } bool built = GroundStyle.Built(soil); var face = built ? s.Face : s.Own; if (slot.Set && slot.X == s.X && slot.Y == s.Y && slot.Face.Equals(face)) return;
            int at = my * Map + mx; slot = new Slot { X = s.X, Y = s.Y, Face = face, Set = true, Stuff = stuff }; kindsChanged = true; if (built) baked[at].X = int.MinValue; fine.Lay(at, face, s.Own, Mathf.RoundToInt(s.XOffset * face.W), Mathf.RoundToInt(s.YOffset * face.H)); // wild land is drawn from what it is, not from its picture
            if (soil == Soil.Cloth && stuff.Trim.a == 0 && s.Face.Valid && !s.Face.Equals(s.Own)) stuff.Trim = Border(s.Face, stuff.Mean); // the picture its edges are drawn with
            bool flows = built && s.Def.Animate != null; tones[at] = stuff.Mean; real[at] = new Color32((byte)soil, stuff.Laid, (byte)(128 + (flows ? Mathf.Clamp(s.Def.AnimateDx * 32, -127, 127) : 0)), (byte)(128 + (flows ? Mathf.Clamp(s.Def.AnimateDy * 32, -127, 127) : 0)));
        }
        /// <summary>A square we do not know, or no longer: clear it if its place holds another.</summary>
        public void NoTile(int x, int y)
        {
            int i = (y & Map - 1) * Map + (x & Map - 1); ref Slot s = ref slots[i]; if (!s.Set || s.X == x && s.Y == y) return; /* one we knew stays as we remember it */ s = default; kindsChanged = true;
        }

        // ---- things

        public struct Skin { public Vector4 Surface, Sway, Tint, Flash; public float Stuff; }
        public static readonly Skin Figure = new Skin { Surface = new Vector4(0.7f, -1, 0.55f, 0), Sway = new Vector4(0, 0, 0, 0), Tint = Vector4.one }, Stone = new Skin { Surface = new Vector4(0.85f, 0, 0.9f, 0), Sway = new Vector4(0, 0, 1, 0.05f), Tint = Vector4.one };

        public void Draw(Mesh mesh, Matrix4x4 at, Picture p, in Skin k)
        {
            if (mesh == null) return; if (p != null) atlas.Use(p);
            block.SetVector(rectId, p == null ? Vector4.zero : new Vector4(p.X, p.Y, p.W, p.H)); block.SetVector(tintId, k.Tint); block.SetVector(flashId, k.Flash); block.SetVector(surfaceId, k.Surface); block.SetVector(swayId, k.Sway); block.SetVector(stuffId, new Vector4(k.Stuff, 0, 0, 0)); Drawn++;
            Graphics.DrawMesh(mesh, at, lit, Layer, eye, 0, block, ShadowCastingMode.On, true);
        }

        /// <summary>A mesh of flat faces, kept by what it was made for. Corners in tiles: x, map y, height.</summary>
        public bool Known(object key, out Mesh m) => shapes.TryGetValue(key, out m);
        public Mesh Shape(object key, WorldShape shape, bool tops)
        {
            if (shapes.TryGetValue(key, out var m)) return m; var v = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var c = new List<Color>(); var t = new List<int>();
            foreach (var f in shape.Faces)
            {
                if (f.Texture.Valid != tops) continue; int at = v.Count, k = f.V.Length; Vector3 P(Vector3 q) => new Vector3(q.x, q.z, -q.y); Vector3 look = Vector3.Cross(P(f.V[1]) - P(f.V[0]), P(f.V[k - 1]) - P(f.V[0])).normalized;
                for (int i = 0; i < k; i++) { v.Add(P(f.V[i])); n.Add(look); u.Add(f.Uv[i]); c.Add(new Color(1, 1, 1, Mathf.Lerp(0.5f, 1, f.V[i].z))); }
                if (f.Star) { v.Add(new Vector3(0, f.V[0].z, 0)); n.Add(look); u.Add(f.MiddleUv); c.Add(Color.white); for (int i = 0; i < k; i++) { t.Add(at + k); t.Add(at + i); t.Add(at + (i + 1) % k); } } else for (int i = 1; i + 1 < k; i++) { t.Add(at); t.Add(at + i); t.Add(at + i + 1); }
            }
            if (v.Count > 0) { m = new Mesh { hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.SetColors(c); m.SetTriangles(t, 0); }
            if (shapes.Count > 3000) { foreach (var o in shapes.Values) if (o != null) UnityEngine.Object.Destroy(o); shapes.Clear(); }
            shapes[key] = m; return m;
        }

        /// <summary>A body stands here: the land under it is dark. size in tiles from its middle.</summary>
        public void Under(double x, double y, float size, float dark) { if (underCount < under.Length && dark > 0.02f) under[underCount++] = new Vector4((float)x, (float)y, size, dark); }
        private readonly Vector4[] under = new Vector4[512]; private int underCount; private GraphicsBuffer underBuffer; private Material underMaterial;
        private void DrawUnder(Vector3 focus)
        {
            if (underCount == 0) return; if (underBuffer == null) { underBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, under.Length, 16); underMaterial = new Material(Resources.Load<Shader>("World3D/Under3D")) { hideFlags = HideFlags.HideAndDontSave }; underMaterial.SetBuffer("_Under", underBuffer); }
            underBuffer.SetData(under, 0, 0, underCount); Graphics.DrawProcedural(underMaterial, new Bounds(focus, Vector3.one * 60), MeshTopology.Triangles, 6, underCount, eye, null, ShadowCastingMode.Off, false, Layer); underCount = 0;
        }

        // ---- the frame

        /// <summary>After everything was drawn: camera, sun, lights and maps for this frame.</summary>
        public void End(Vector4 grey)
        {
            if (!On) return; float part = Detail < 2 ? 1 : LowPart; int w = Mathf.RoundToInt(UnityEngine.Screen.width * part), h = Mathf.RoundToInt(UnityEngine.Screen.height * part), lamps = Detail == 0 ? MaxLights : Detail == 1 ? 32 : 16; // Low: a smaller 3D picture, enlarged under shots, names and bars that stay sharp
            if (detailMade != Detail) { detailMade = Detail; QualitySettings.shadowResolution = Detail == 0 ? ShadowResolution.VeryHigh : Detail == 1 ? ShadowResolution.High : ShadowResolution.Medium; post.Dark = Detail < 2; if (picture != null) { picture.Release(); UnityEngine.Object.Destroy(picture); picture = null; } }
            if (picture == null || picture.width != w || picture.height != h) { if (picture != null) { picture.Release(); UnityEngine.Object.Destroy(picture); } picture = new RenderTexture(w, h, 32, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { antiAliasing = Detail == 0 ? 4 : 2, hideFlags = HideFlags.HideAndDontSave, name = "World 3D" }; eye.targetTexture = picture; behindMaterial.SetTexture("_Scene", picture); }
            fine.Flush(); foreach (int i in fine.Renewed) for (int j = -1; j <= 1; j++) for (int k = -1; k <= 1; k++) { int o = ((i >> 6) + j & Map - 1) * Map + ((i & Map - 1) + k & Map - 1); if (!due[o]) { due[o] = true; dues++; } } fine.Renewed.Clear(); if (kindsChanged || Math.Abs(cam.X - learntX) > 3 || Math.Abs(cam.Y - learntY) > 3) { kindsChanged = false; Learn(); } Weather();
            eye.nearClipPlane = cam.First ? 0.06f : 1; eye.backgroundColor = !cam.First ? Color.black : Indoors ? new Color(0.012f, 0.014f, 0.022f) : new Color(mood[9], mood[10], mood[11]); float pitch = cam.Pitch * Mathf.Rad2Deg; var turn = Quaternion.Euler(pitch, cam.Angle * Mathf.Rad2Deg, 0); var focus = Flat(cam.X, cam.Y); eye.transform.SetPositionAndRotation(focus + Vector3.up * cam.EyeHeight - turn * Vector3.forward * cam.Distance, turn);
            float per = eye.nearClipPlane / cam.Focal, l = cam.Left * per, r = cam.Right * per, b = -cam.Bottom * per, t = -cam.Top * per; eye.projectionMatrix = Matrix4x4.Frustum(l, r, b, t, eye.nearClipPlane, eye.farClipPlane);
            sun.transform.rotation = Quaternion.Euler(Indoors ? 62 : cam.First ? mood[28] : 36 + (mood[28] - 26) * 0.3f, 75, 0); float day = Indoors ? 0.42f : 1; // under ground little of it is left, and lamps and magic do the rest
            var s = -(sun.transform.rotation * Vector3.forward);
            Shader.SetGlobalVector("_SunDir", s); Shader.SetGlobalVector("_SunCol", Indoors ? new Vector3(0.95f, 1.0f, 1.15f) * day : Of(0) * (cam.First ? 1.42f : 1.05f)); Shader.SetGlobalVector("_SkyCol", Indoors ? new Vector3(0.20f, 0.26f, 0.39f) : Of(3) * (cam.First ? 0.70f : 0.92f)); Shader.SetGlobalFloat("_Clouds", Indoors ? 0 : 1); Shader.SetGlobalVector("_SoilCol", Indoors ? new Vector3(0.10f, 0.085f, 0.075f) : Of(6)); Shader.SetGlobalVector("_Focus", focus); Shader.SetGlobalFloat("_TilePx", WorldCamera.Tile * cam.PixelsPerUnit * part); Shader.SetGlobalFloat("_Sight", 15.5f); Shader.SetGlobalVector("_Grey", grey); Vector3 haze = Of(9), fog = Indoors ? new Vector3(0.020f, 0.022f, 0.032f) : Of(15), far = Of(23); Shader.SetGlobalVector("_Haze", !cam.First ? Vector4.zero : Indoors ? new Vector4(0.012f, 0.014f, 0.022f, 2) : new Vector4(haze.x, haze.y, haze.z, 1)); Shader.SetGlobalVector("_Zenith", Indoors ? new Vector3(0.03f, 0.035f, 0.05f) : Of(12)); Shader.SetGlobalVector("_Air", Indoors ? new Vector3(0.20f, 0.18f, 0.17f) : haze); Shader.SetGlobalVector("_Fog", new Vector4(fog.x, fog.y, fog.z, Indoors ? 0.22f : 0.74f)); Shader.SetGlobalVector("_Sky1", new Vector4(mood[18], mood[26], mood[27], mood[21])); Shader.SetGlobalVector("_Sky2", new Vector4(far.x, far.y, far.z, mood[22])); post.Sky = cam.First; post.Turn = Matrix4x4.Rotate(turn); { var q = Quaternion.Inverse(turn) * s; post.SunOn = cam.First && !Indoors && q.z > 0.05f ? new Vector3(((q.x / q.z - (r + l) / 2 / eye.nearClipPlane) / ((r - l) / 2 / eye.nearClipPlane) + 1) / 2, ((q.y / q.z - (t + b) / 2 / eye.nearClipPlane) / ((t - b) / 2 / eye.nearClipPlane) + 1) / 2, Mathf.SmoothStep(0, 1, (q.z - 0.05f) * 3)) : Vector3.zero; }
            if (Lights.Count > lamps) Nearest(focus, lamps); int n = Math.Min(lamps, Lights.Count); for (int i = 0; i < n; i++) { var x = Lights[i]; lightAt[i] = new Vector4(x.At.x, x.At.y, x.At.z, x.Reach); lightColor[i] = x.Color; }
            Shader.SetGlobalVectorArray("_L3Pos", lightAt); Shader.SetGlobalVectorArray("_L3Col", lightColor); Shader.SetGlobalFloat("_L3Count", n); Reach(focus, n);
            post.Frustum = new Vector4((r - l) / 2 / eye.nearClipPlane, (t - b) / 2 / eye.nearClipPlane, (r + l) / 2 / eye.nearClipPlane, (t + b) / 2 / eye.nearClipPlane); post.Reach = 0.55f / ((t - b) / eye.nearClipPlane);
            if (Slow.On) eye.enabled = !Slow.Off("eye"); Bake(); Shader.SetGlobalFloat("_Ab", Slow.Off("ground") ? 1 : Slow.Off("lights") ? 2 : Slow.Off("slopes") ? 3 : Slow.Off("unseen") ? 4 : Slow.Off("land") ? 5 : Slow.Off("light") ? 6 : Slow.Off("wild") ? 7 : Slow.Off("store") ? 8 : 0); post.Dark = Detail < 2 && !Slow.Off("dark"); post.NoShine = Slow.Off("shine"); QualitySettings.shadows = Slow.Off("shadows") ? ShadowQuality.Disable : ShadowQuality.All;
            if (!Slow.Off("sheet")) Graphics.DrawMesh(sheet, Matrix4x4.Translate(Flat(Math.Round(cam.X), Math.Round(cam.Y))), ground, Layer, eye, 0, null, ShadowCastingMode.Off, true);
            Shader.SetGlobalFloat("_Steep", Steep); if (cam.First && !Indoors) { beyond.SetVector("_Tone", new Vector4(mostTone.x, mostTone.y, mostTone.z, most)); Graphics.DrawMesh(ring, Matrix4x4.Translate(focus), beyond, Layer, eye, 0, null, ShadowCastingMode.Off, false); }
            DrawUnder(focus); if (!Slow.Off("grass")) Grow(focus);
            if (steps.Count > 0)
            {
                var active = RenderTexture.active; RenderTexture.active = tracks; track.SetPass(0); GL.PushMatrix(); GL.LoadIdentity(); GL.Begin(GL.QUADS); float when = now % 3600000 / 1000f;
                foreach (var p in steps)
                {
                    float px = Mathf.Repeat(p.x, Map) / Map, py = Mathf.Repeat(p.y, Map) / Map; Vector2 ahead = new Vector2(Mathf.Cos(p.z), Mathf.Sin(p.z)) * p.w / Map, side = new Vector2(-ahead.y, ahead.x) * 0.5f;
                    GL.TexCoord3(-1, -1, when); GL.Vertex3(px - side.x - ahead.x, py - side.y - ahead.y, 0); GL.TexCoord3(1, -1, when); GL.Vertex3(px + side.x - ahead.x, py + side.y - ahead.y, 0); GL.TexCoord3(1, 1, when); GL.Vertex3(px + side.x + ahead.x, py + side.y + ahead.y, 0); GL.TexCoord3(-1, 1, when); GL.Vertex3(px - side.x + ahead.x, py - side.y + ahead.y, 0);
                }
                GL.End(); GL.PopMatrix(); RenderTexture.active = active; steps.Clear();
            }
            if (!Slow.Off("air")) Graphics.DrawProcedural(air, new Bounds(focus, Vector3.one * 60), MeshTopology.Triangles, 6, 900, eye, null, ShadowCastingMode.Off, false, Layer);
            int marks = 0; for (int i = Marks.Count - 1; i >= 0; i--) { var m = Marks[i]; float age = (now - m.Born) / (float)m.Life; if (age >= 1 || age < 0) { Marks.RemoveAt(i); continue; } if (marks == markAt.Length) continue; markAt[marks] = new Vector4(m.X, m.Y, m.Size, age); markLook[marks++] = new Vector4(m.Color.r, m.Color.g, m.Color.b, m.Element); }
            Shader.SetGlobalVectorArray("_Mark", markAt); Shader.SetGlobalVectorArray("_MarkLook", markLook); Shader.SetGlobalFloat("_MarkCount", marks);
        }
        private const int Cells = 16; private const float CellSide = 2.5f; private readonly Vector4[] lightCell = new Vector4[Cells * Cells / 2]; private readonly int[] lightBits = new int[Cells * Cells * 2];
        /// <summary>Which lights reach into which square of the land round us, for reaching() in Light3D.cginc: 24 bits fit into a float as they are.</summary>
        private void Reach(Vector3 focus, int n)
        {
            float x0 = focus.x - Cells * CellSide / 2, z0 = focus.z - Cells * CellSide / 2; Array.Clear(lightBits, 0, lightBits.Length);
            for (int i = 0; i < n; i++)
            {
                var l = lightAt[i]; float r = l.w; int a0 = Mathf.Max(0, Mathf.FloorToInt((l.x - r - x0) / CellSide)), a1 = Mathf.Min(Cells - 1, Mathf.FloorToInt((l.x + r - x0) / CellSide)), b0 = Mathf.Max(0, Mathf.FloorToInt((l.z - r - z0) / CellSide)), b1 = Mathf.Min(Cells - 1, Mathf.FloorToInt((l.z + r - z0) / CellSide));
                for (int b = b0; b <= b1; b++) for (int a = a0; a <= a1; a++) { float cx = x0 + a * CellSide, cz = z0 + b * CellSide, dx = l.x - Mathf.Clamp(l.x, cx, cx + CellSide), dz = l.z - Mathf.Clamp(l.z, cz, cz + CellSide); if (dx * dx + dz * dz <= r * r) lightBits[(b * Cells + a) * 2 + (i >= 24 ? 1 : 0)] |= 1 << i % 24; }
            }
            for (int k = 0; k < lightCell.Length; k++) lightCell[k] = new Vector4(lightBits[k * 4], lightBits[k * 4 + 1], lightBits[k * 4 + 2], lightBits[k * 4 + 3]); Shader.SetGlobalVectorArray("_L3Cell", lightCell); Shader.SetGlobalVector("_L3Grid", new Vector4(x0, z0, 1 / CellSide, 1));
        }
        private float[] lightFar = new float[256]; private int[] lightNo = new int[256]; private readonly Light3[] lightPick = new Light3[MaxLights];
        /// <summary>Brings the lights that reach nearest to a place to the front. In a fight there are a thousand: they are parted, not sorted.</summary>
        private void Nearest(Vector3 from, int many)
        {
            int n = Lights.Count; if (lightFar.Length < n) { lightFar = new float[Mathf.NextPowerOfTwo(n)]; lightNo = new int[lightFar.Length]; } for (int i = 0; i < n; i++) { var l = Lights[i]; float x = l.At.x - from.x, y = l.At.y - from.y, z = l.At.z - from.z; lightFar[i] = x * x + y * y + z * z - l.Reach * l.Reach; lightNo[i] = i; }
            for (int lo = 0, hi = n - 1; lo < hi;)
            {
                float mid = lightFar[lo + hi >> 1]; int a = lo, b = hi; while (a <= b) { while (lightFar[a] < mid) a++; while (lightFar[b] > mid) b--; if (a > b) break; float f = lightFar[a]; lightFar[a] = lightFar[b]; lightFar[b] = f; int k = lightNo[a]; lightNo[a++] = lightNo[b]; lightNo[b--] = k; }
                if (many - 1 <= b) hi = b; else if (many - 1 >= a) lo = a; else break;
            }
            for (int i = 0; i < many; i++) lightPick[i] = Lights[lightNo[i]]; for (int i = 0; i < many; i++) Lights[i] = lightPick[i];
        }
        // Every land has its weather: 0 sun, 3 light of the sky, 6 light from the ground, 9 haze, 12 sky overhead, 15 fog over the unknown, 18 clouds, then the mountains on the horizon: 19 height, 20 sharpness, 21 snow, 22 trees, 23 colour; 26 how much of the horizon is mesas, 27 how much green hills, the rest snowy alps, 28 height of the sun.
        private static readonly float[] green = { 1.95f, 1.45f, 0.92f, 0.25f, 0.35f, 0.52f, 0.10f, 0.12f, 0.06f, 0.50f, 0.54f, 0.54f, 0.07f, 0.17f, 0.40f, 0.105f, 0.13f, 0.135f, 0.50f, 0.15f, 0.30f, 0, 1, 0.07f, 0.12f, 0.08f, 0, 1, 27 },
            sandy = { 2.25f, 1.60f, 0.92f, 0.28f, 0.34f, 0.46f, 0.22f, 0.16f, 0.09f, 0.74f, 0.55f, 0.36f, 0.09f, 0.22f, 0.46f, 0.27f, 0.205f, 0.135f, 0.30f, 0.13f, 0.12f, 0, 0, 0.40f, 0.23f, 0.13f, 1, 0, 31 },
            snowy = { 1.90f, 1.30f, 0.82f, 0.26f, 0.38f, 0.60f, 0.24f, 0.28f, 0.34f, 0.60f, 0.62f, 0.68f, 0.07f, 0.16f, 0.38f, 0.17f, 0.20f, 0.25f, 0.55f, 0.30f, 1, 1, 0.8f, 0.15f, 0.145f, 0.165f, 0, 0, 21 },
            rocky = { 2.20f, 1.22f, 0.64f, 0.22f, 0.27f, 0.40f, 0.08f, 0.07f, 0.07f, 0.50f, 0.37f, 0.31f, 0.045f, 0.07f, 0.15f, 0.10f, 0.095f, 0.115f, 0.80f, 0.36f, 1, 0.45f, 0, 0.10f, 0.082f, 0.08f, 0, 0, 17 },
            watery = { 2.00f, 1.50f, 1.00f, 0.26f, 0.38f, 0.54f, 0.08f, 0.12f, 0.14f, 0.58f, 0.64f, 0.68f, 0.06f, 0.20f, 0.46f, 0.10f, 0.15f, 0.18f, 0.42f, 0.05f, 0.30f, 0, 0.4f, 0.09f, 0.13f, 0.10f, 0, 1, 27 },
            settled = { 1.95f, 1.36f, 0.84f, 0.26f, 0.35f, 0.52f, 0.14f, 0.13f, 0.12f, 0.62f, 0.54f, 0.50f, 0.075f, 0.16f, 0.37f, 0.12f, 0.13f, 0.155f, 0.50f, 0.24f, 0.8f, 0.8f, 0.9f, 0.15f, 0.145f, 0.16f, 0, 0, 23 };
        private readonly float[] mood = (float[])settled.Clone(), goal = new float[29]; private int weathered; private bool fresh = true;
        private Vector3 Of(int i) => new Vector3(mood[i], mood[i + 1], mood[i + 2]);
        /// <summary>The weather follows the land round us, over a few seconds.</summary>
        private void Weather()
        {
            float all = 0; Array.Clear(goal, 0, goal.Length); for (int k = 1; k < shares.Length; k++) { float s = shares[k]; if (s <= 0) continue; if (k == 9) s *= 0.5f; var m = k == 1 ? green : k == 2 ? sandy : k == 3 || k == 6 ? snowy : k == 4 ? green : k == 5 || k == 8 ? rocky : k == 7 || k == 12 ? watery : settled; all += s; for (int i = 0; i < goal.Length; i++) goal[i] += m[i] * s; }
            float dt = Mathf.Clamp(now - weathered, 0, 100) / 1000f, t = fresh ? 1 : 1 - Mathf.Exp(-dt * 0.7f); weathered = now; if (all <= 0) return; fresh = false; for (int i = 0; i < goal.Length; i++) mood[i] = Mathf.Lerp(mood[i], goal[i] / all, t);
        }
    }

    /// <summary>What happens to the 3D picture before the shots go on top.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class Post3D : MonoBehaviour
    {
        public bool NoShine; public Vector4 Frustum; public Vector3 SunOn; /* where the sun is on the picture, and how much of it to show */ public bool Sky, Dark = true; public Matrix4x4 Turn; public RenderTexture Far; public float Reach = 0.05f, Exposure = 0.82f; private Material material; private readonly RenderTexture[] shine = new RenderTexture[6];
        private void OnRenderImage(RenderTexture from, RenderTexture to)
        {
            if (material == null) material = new Material(Resources.Load<Shader>("World3D/Post3D")) { hideFlags = HideFlags.HideAndDontSave };
            material.SetVector("_Proj", Frustum); material.SetFloat("_Reach", Reach); material.SetFloat("_Exposure", Exposure); material.SetFloat("_SkyOn", Sky ? 1 : 0);
            var a = RenderTexture.GetTemporary(from.width / 2, from.height / 2, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear); var b = RenderTexture.GetTemporary(from.width / 2, from.height / 2, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
            if (Dark) { Graphics.Blit(from, a, material, 0); Graphics.Blit(a, b, material, 1); } material.SetTexture("_Dark", Dark ? b : (Texture)Texture2D.whiteTexture);
            int w = from.width / 2, h = from.height / 2, n = 0; Texture last = from;
            for (; n < (NoShine ? 1 : shine.Length) && h >= 8; n++, w /= 2, h /= 2) { shine[n] = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.RGB111110Float, RenderTextureReadWrite.Linear); shine[n].filterMode = FilterMode.Bilinear; Graphics.Blit(last, shine[n], material, n == 0 ? 3 : 4); last = shine[n]; }
            for (int i = n - 1; i > 0; i--) Graphics.Blit(shine[i], shine[i - 1], material, 5);
            material.SetFloat("_SkyOn", Sky ? 1 : 0); material.SetMatrix("_Turn", Turn);
            if (Sky) { if (Far == null || Far.width != from.width || Far.height != from.height) { if (Far != null) Far.Release(); Far = new RenderTexture(from.width, from.height, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave }; } Graphics.Blit(from, Far, material, 6); Shader.SetGlobalTexture("_SceneFar", Far); }
            RenderTexture ray = null; if (SunOn.z > 0)
            {
                // three passes, each reaching further than the last
                int rw = from.width / 4, rh = from.height / 4; ray = RenderTexture.GetTemporary(rw, rh, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear); material.SetVector("_SunAt", new Vector4(SunOn.x, SunOn.y, SunOn.z, 0)); Graphics.Blit(from, ray, material, 7);
                for (int i = 0; i < 3; i++) { var next = RenderTexture.GetTemporary(rw, rh, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear); material.SetVector("_SunAt", new Vector4(SunOn.x, SunOn.y, SunOn.z, i == 0 ? 0.08f : i == 1 ? 0.28f : 0.7f)); Graphics.Blit(ray, next, material, 8); RenderTexture.ReleaseTemporary(ray); ray = next; }
            }
            material.SetTexture("_Rays", ray != null ? ray : (Texture)Texture2D.blackTexture);
            material.SetTexture("_Shine", shine[0]); Graphics.Blit(from, to, material, 2); if (ray != null) RenderTexture.ReleaseTemporary(ray); for (int i = 0; i < n; i++) RenderTexture.ReleaseTemporary(shine[i]); RenderTexture.ReleaseTemporary(a); RenderTexture.ReleaseTemporary(b);
        }
    }
}
