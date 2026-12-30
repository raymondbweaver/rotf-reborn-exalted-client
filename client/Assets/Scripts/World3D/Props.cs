using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using RotfReborn.WorldView;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>
    /// The real bodies of trees, stones and things. PropStyle names a form, PropForms builds its mesh on another thread, a few variants for every picture; equal ones in view are drawn in one call.
    /// </summary>
    public sealed class Props
    {
        public const int Variants = 5; private const int Batch = 64, Limit = 700;
        public struct Key : IEquatable<Key> { public int Type, More; public Cell Cell; public byte Variant; public bool Equals(Key o) => Type == o.Type && Variant == o.Variant && More == o.More && Cell.Equals(o.Cell); public override bool Equals(object o) => o is Key k && Equals(k); public override int GetHashCode() => ((Cell.GetHashCode() * 397 ^ Type) * 397 ^ More) * 7 + Variant; }

        /// <summary>One mesh and everybody who shows it this frame.</summary>
        public sealed class Model
        {
            public PropForm Form; public Mesh Mesh, Coarse, Clear; public bool Ready, Poured, Faces, Tall, Built, Lies, Fades; public float High, Wide; public PropFlame[] Flames = Array.Empty<PropFlame>(); internal int Used, Count, Far; internal Key Key;
            internal readonly Matrix4x4[] At = new Matrix4x4[Batch]; internal readonly Vector4[] Tint = new Vector4[Batch], Flash = new Vector4[Batch]; internal readonly bool[] Away = new bool[Batch];
        }
        private sealed class Made { public PropVertex[] V, V2, V3; public int[] I, I2, I3; public PropFlame[] Flames; public Bounds Bounds; public bool Built, Leafy; }

        private readonly Dictionary<Key, Model> models = new Dictionary<Key, Model>(); private readonly List<Model> shown = new List<Model>(); private readonly List<Key> old = new List<Key>(); private readonly ConcurrentQueue<(Model, Made)> ready = new ConcurrentQueue<(Model, Made)>();
        private readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch(); private readonly Queue<(Model, Made)> waiting = new Queue<(Model, Made)>(); private Material material, glass; public Props() { PropLeaves.Picture(); /* begins it */ } private readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); private int now; private static readonly int tintId = Shader.PropertyToID("_PTint"), flashId = Shader.PropertyToID("_PFlash"), tallId = Shader.PropertyToID("_Tall"), leavesId = Shader.PropertyToID("_Leaves");
        public int Drawn { get; private set; } public int Triangles { get; private set; } public int Count => models.Count; private int drawn, triangles;

        /// <summary>The model of a kind; its mesh is null until Ready, and stays so when Poured says that the kind has none and the cushion should stand there. px: tiles a pixel.</summary>
        public Model Of(ObjectDef def, Cell cell, int which, int variant, float px, bool snowy = false, PropForm free = PropForm.None)
        {
            bool blocks = def.OccupySquare || def.FullOccupy || def.EnemyOccupySquare; var key = new Key { Type = def.Type, Cell = cell, Variant = (byte)variant, More = snowy ? 1 : 0 }; if (models.TryGetValue(key, out var m)) { m.Used = now; return m; }
            var form = free != PropForm.None ? free : PropStyle.Of(def.Id, def.Class, which, out _); models[key] = m = new Model { Form = form, Used = now, Key = key, Faces = PropStyle.Faces(form), Tall = PropStyle.Tall(form) }; if (form == PropForm.None) { m.Poured = m.Ready = true; return m; }
            var to = m; string id = def.Id; Helpers.Run(() => { try { ready.Enqueue((to, Make(form, id, cell, variant, px, blocks, snowy, free != PropForm.None))); } catch (Exception x) { Debug.LogError($"prop \"{id}\": {x}"); ready.Enqueue((to, new Made())); } }); return m;
        }
        // ---- what lies about in the wild (PropForms.Strewn.cs)

        /// <summary>The kinds for near by, none higher than 0.2 tiles but for grass and herbs, and those for beyond the player's reach.</summary>
        public static string[] ScatterNear => PropForms.Near; public static string[] ScatterWide => PropForms.Wide; public static (string Kind, Soil[] On)[] ScatterScenes => PropForms.Scenes; public static string[] ScatterFar => PropForms.Far; public const int ScatterVariants = 6;
        /// <summary>The material of all props, instanced; it wants _PTint (rgb times, a 1) and _PFlash (0) as arrays in the block, and _Tall 0. Null in the first frame.</summary>
        public Material Material => material;
        private Model Strewn(string kind, int variant, bool snowy)
        {
            variant = (variant & int.MaxValue) % ScatterVariants; int k = Array.IndexOf(PropForms.Near, kind); if (k < 0) { k = Array.IndexOf(PropForms.Far, kind); k += 500; if (k < 500) { k = Array.IndexOf(PropForms.Wide, kind) + 300; if (k < 300) { k = Array.FindIndex(PropForms.Scenes, q => q.Kind == kind) + 400; if (k < 400) return null; } } } var key = new Key { Type = -10000 - k, Variant = (byte)variant, More = snowy ? 1 : 0 }; if (models.TryGetValue(key, out var m)) { m.Used = now; return m; } return MakeStrewn(kind, variant, snowy, key);
        }
        private Model MakeStrewn(string kind, int variant, bool snowy, Key key) // on its own: what the other thread takes along is only packed when there is something to make
        {
            bool far = Array.IndexOf(PropForms.Far, kind) >= 0; var to = models[key] = new Model { Used = now, Key = key, Lies = !far };
            Helpers.Run(() => { try { var b = new PropMaker(); var made = new Made { Built = PropForms.Strew(b, kind, variant, snowy) }; PropMaker lean = null; if (far && kind != "farfir" && kind != "fardeadtree") PropForms.Strew(lean = new PropMaker(), kind, variant, snowy, true); Measure(b, made, lean); ready.Enqueue((to, made)); } catch (Exception x) { Debug.LogError($"scatter {kind}: {x}"); ready.Enqueue((to, new Made())); } }); return to;
        }
        /// <summary>The mesh of a kind, its foot at 0, or null until it is made on another thread. coarse: the light one for shadows and for afar. Ask every frame while it is drawn, or it is thrown away after a while.</summary>
        public Mesh Scatter(string kind, int variant, bool snowy = false, bool coarse = false) { var m = Strewn(kind, variant, snowy); return m == null ? null : coarse && m.Coarse != null ? m.Coarse : m.Mesh; }
        /// <summary>Or let this draw it with everything else, 64 to a call, with its shadow.</summary>
        public void Strew(string kind, int variant, in Matrix4x4 at, Vector4 tint, bool snowy = false, bool far = false) { var m = Strewn(kind, variant, snowy); if (m != null && m.Mesh != null) Draw(m, at, tint, default, far); }

        /// <summary>The edge of a deck beside water, by the sides that are water.</summary>
        public Model Quay(int mask, int variant, bool snowy, bool stone)
        {
            var key = new Key { Type = -20000, Variant = (byte)variant, More = mask | (snowy ? 16 : 0) | (stone ? 32 : 0) }; if (models.TryGetValue(key, out var m)) { m.Used = now; return m; } return MakeQuay(mask, variant, snowy, stone, key);
        }
        private Model MakeQuay(int mask, int variant, bool snowy, bool stone, Key key)
        {
            var to = models[key] = new Model { Used = now, Key = key, Built = true };
            Helpers.Run(() => { try { var b = new PropMaker(); PropWalls.Quay(b, mask, variant, snowy, stone); var made = new Made { Built = true }; Measure(b, made); ready.Enqueue((to, made)); } catch (Exception x) { Debug.LogError($"quay: {x}"); ready.Enqueue((to, new Made())); } }); return to;
        }
        /// <summary>A thing that is no object of the map: what a ware lies on, or the ware itself in the colours of its picture.</summary>
        public Model Thing(PropForm form, string id, Cell cell, int variant)
        {
            var key = new Key { Type = -1 - (int)form, Cell = cell, Variant = (byte)variant }; if (models.TryGetValue(key, out var m)) { m.Used = now; return m; } models[key] = m = new Model { Form = form, Used = now, Key = key, Faces = PropStyle.Faces(form) }; var to = m;
            Helpers.Run(() => { try { ready.Enqueue((to, Make(form, id, cell, variant, 0.1f))); } catch (Exception x) { Debug.LogError($"thing \"{id}\": {x}"); ready.Enqueue((to, new Made())); } }); return m;
        }
        private static Made Make(PropForm form, string id, Cell cell, int variant, float px, bool blocks = false, bool snowy = false, bool free = false)
        {
            int seed = variant * 7919; foreach (char c in id) seed = seed * 31 + c; var m = new PropMaker(); var made = new Made { Built = PropForms.Build(m, new PropSpec { Form = form, Id = id, Ink = new PropInk(cell), R = new Rng(seed), Variant = variant, Px = px, Blocks = blocks, Snowy = snowy, Free = free }) }; if (made.Built) Measure(m, made); return made;
        }
        private static bool Clear(in PropVertex v) => v.M.r == (byte)Mat.Glass || v.M.r == (byte)Mat.Smoke;
        /// <summary>Takes the glass out into a mesh of its own: it is drawn last, blended over the rest.</summary>
        private static void Part(PropMaker m, Made made)
        {
            int clear = 0; foreach (var q in m.V) if (Clear(q)) clear++; if (clear == 0) return; var map = new int[m.V.Count]; var v = new List<PropVertex>(clear); var t = new List<int>(); for (int i = 0; i < map.Length; i++) if (Clear(m.V[i])) { map[i] = v.Count; v.Add(m.V[i]); }
            for (int i = 0; i + 2 < m.I.Count; i += 3) if (Clear(m.V[m.I[i]])) { t.Add(map[m.I[i]]); t.Add(map[m.I[i + 1]]); t.Add(map[m.I[i + 2]]); } made.V3 = v.ToArray(); made.I3 = t.ToArray();
        }
        private static void Measure(PropMaker m, Made made, PropMaker plain = null)
        {
            Part(m, made); foreach (var q in m.V) if (q.M.r == (byte)Mat.Leaf) { made.Leafy = true; break; } Vector3 lo = Vector3.one * 1e9f, hi = -lo; foreach (var v in m.V) { lo = Vector3.Min(lo, v.P); hi = Vector3.Max(hi, v.P); } if (m.V.Count == 0) lo = hi = Vector3.zero; made.Bounds.SetMinMax(lo, hi); made.V = m.V.ToArray(); made.I = m.I.ToArray(); made.Flames = m.Flames.ToArray(); if (plain != null) { made.V2 = plain.V.ToArray(); made.I2 = plain.I.ToArray(); } else if (m.V.Count > 600) { var v2 = new List<PropVertex>(m.V.Count / 2); var i2 = new List<int>(m.I.Count / 2); m.Coarse(v2, i2); if (i2.Count > 0 && i2.Count < m.I.Count * 3 / 4) { made.V2 = v2.ToArray(); made.I2 = i2.ToArray(); } }
        }

        /// <summary>One tile of a wall: more holds its neighbours (WallSpec.Mask) and, above them, 256 seen from the ground, 512 snowy, 1024 with a lamp, 2048 a post, 4096 two levels high, from 16384 on what hangs there, from 1 &lt;&lt; 17 on which house it is the front of and which part of that, 1 &lt;&lt; 25 a tall one seen from above.</summary>
        public Model Wall(ObjectDef def, Cell side, Cell top, WallKind kind, WallPart part, int more, int variant)
        {
            var key = new Key { Type = def.Type, Cell = side, Variant = (byte)variant, More = more }; if (models.TryGetValue(key, out var m)) { m.Used = now; return m; } models[key] = m = new Model { Used = now, Key = key, Built = true, Fades = (more & 1 << 25) != 0 }; var to = m; string id = def.Id;
            Helpers.Run(() =>
            {
                try
                {
                    var w = new WallSpec { Id = id, Kind = kind, Part = part, Side = new PropInk(side), Top = top.Valid ? new PropInk(top) : null, Mask = more & 255, Tall = (more & 256) != 0, Snowy = (more & 512) != 0, Lamp = (more & 1024) != 0, Post = (more & 2048) != 0, Levels = (more & 4096) != 0 ? 2 : 1, Extra = (WallExtra)(more >> 14 & 7), House = more >> 17 & 7, Role = (HousePart)(more >> 20 & 7), Start = (more & 1 << 23) != 0, End = (more & 1 << 24) != 0, Above = (more & 1 << 25) != 0, Variant = variant };
                    var fine = new PropMaker(); PropWalls.Build(fine, w); w.Plain = true; var plain = new PropMaker(); PropWalls.Build(plain, w); var made = new Made { Built = true }; Measure(fine, made, plain); ready.Enqueue((to, made));
                }
                catch (Exception x) { Debug.LogError($"wall \"{id}\": {x}"); ready.Enqueue((to, new Made())); }
            }); return m;
        }

        private static readonly VertexAttributeDescriptor[] layout = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2) };
        private static void Finish(Model m, Made d)
        {
            m.Ready = true; if (!d.Built) { m.Poured = true; return; } m.Flames = d.Flames; m.High = d.Bounds.max.y; m.Wide = Mathf.Max(d.Bounds.size.x, d.Bounds.size.z); if (d.V.Length == 0) return; m.Mesh = Mesh(d.V, d.I, d.Bounds); if (d.V2 != null) m.Coarse = Mesh(d.V2, d.I2, d.Bounds); if (d.V3 != null) m.Clear = Mesh(d.V3, d.I3, d.Bounds);
        }
        private static Mesh Mesh(PropVertex[] v, int[] t, Bounds b)
        {
            const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices; var mesh = new Mesh { name = "Prop", hideFlags = HideFlags.HideAndDontSave, indexFormat = v.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; mesh.SetVertexBufferParams(v.Length, layout); mesh.SetVertexBufferData(v, 0, 0, v.Length, 0, quiet); mesh.SetIndices(t, MeshTopology.Triangles, 0, false); b.Expand(0.4f); mesh.bounds = b; mesh.UploadMeshData(true); return mesh;
        }

        /// <summary>Shows a model this frame. far: its coarse twin will do.</summary>
        public void Draw(Model m, in Matrix4x4 at, Vector4 tint, Vector4 flash, bool far)
        {
            m.Used = now; if (m.Mesh == null) return; if (m.Count == Batch) Send(m); if (m.Count == 0) shown.Add(m); m.At[m.Count] = at; m.Tint[m.Count] = tint; m.Flash[m.Count] = flash; m.Away[m.Count] = far; if (far) m.Far++; m.Count++; drawn++; triangles += (int)(far && m.Coarse != null ? m.Coarse : m.Mesh).GetIndexCount(0) / 3;
        }
        private static readonly Matrix4x4[] some = new Matrix4x4[Batch]; private static readonly Vector4[] someTint = new Vector4[Batch], someFlash = new Vector4[Batch];
        private void Send(Model m)
        {
            if (m.Count == 0) return; block.SetFloat(tallId, m.Lies ? 3 : m.Fades ? 2.25f : m.Built ? 2 : m.Tall ? 1 : 0); if (m.Clear != null && glass != null) { block.SetVectorArray(tintId, m.Tint); block.SetVectorArray(flashId, m.Flash); Graphics.DrawMeshInstanced(m.Clear, 0, glass, m.At, m.Count, block, ShadowCastingMode.Off, false, Scene3D.Layer); } bool twin = m.Coarse != null;
            if (!twin) Send(m.Mesh, m.At, m.Tint, m.Flash, m.Count, ShadowCastingMode.On);
            else
            {
                Send(m.Coarse, m.At, m.Tint, m.Flash, m.Count, ShadowCastingMode.ShadowsOnly); // the shadow never needs the fine one
                if (m.Far == 0 || m.Far == m.Count) Send(m.Far == 0 ? m.Mesh : m.Coarse, m.At, m.Tint, m.Flash, m.Count, ShadowCastingMode.Off);
                else for (int side = 0; side < 2; side++) { int n = 0; for (int i = 0; i < m.Count; i++) if (m.Away[i] == (side == 1)) { some[n] = m.At[i]; someTint[n] = m.Tint[i]; someFlash[n++] = m.Flash[i]; } Send(side == 0 ? m.Mesh : m.Coarse, some, someTint, someFlash, n, ShadowCastingMode.Off); }
            }
            m.Count = m.Far = 0;
        }
        private void Send(Mesh mesh, Matrix4x4[] at, Vector4[] tint, Vector4[] flash, int n, ShadowCastingMode shadow) { if (Slow.Off("props")) return; block.SetVectorArray(tintId, tint); block.SetVectorArray(flashId, flash); Graphics.DrawMeshInstanced(mesh, 0, material, at, n, block, shadow, true, Scene3D.Layer); }

        /// <summary>Once a frame, after all were shown.</summary>
        public void Flush(int now)
        {
            this.now = now; var leaves = PropLeaves.Picture(); if (material == null) { material = new Material(Resources.Load<Material>("World3D/PropInstanced")) { enableInstancing = true, hideFlags = HideFlags.HideAndDontSave }; glass = new Material(Resources.Load<Material>("World3D/PropGlass")) { enableInstancing = true, hideFlags = HideFlags.HideAndDontSave }; Warm(); } if (leaves != null) material.SetTexture(leavesId, leaves);
            foreach (var m in shown) Send(m); shown.Clear(); Drawn = drawn; Triangles = triangles; drawn = triangles = 0;
            clock.Restart(); for (int room = 120000; room > 0 && clock.Elapsed.TotalMilliseconds < 1.6;) { (Model, Made) r; if (leaves != null && waiting.Count > 0) r = waiting.Dequeue(); else if (!ready.TryDequeue(out r)) break; if (leaves == null && r.Item2.Leafy) { waiting.Enqueue(r); continue; } /* what has leaves waits for their picture, nothing else does */ if (models.TryGetValue(r.Item1.Key, out var still) && still == r.Item1) { room -= 1500 + (r.Item2.V?.Length ?? 0) + (r.Item2.V2?.Length ?? 0); Finish(r.Item1, r.Item2); } } // a few a frame, so that a new wood does not stop the game
            if (models.Count < Limit) return; old.Clear(); foreach (var p in models) if (now - p.Value.Used > 15000) old.Add(p.Key); foreach (var k in old) { var m = models[k]; if (m.Mesh != null) UnityEngine.Object.Destroy(m.Mesh); if (m.Coarse != null) UnityEngine.Object.Destroy(m.Coarse); if (m.Clear != null) UnityEngine.Object.Destroy(m.Clear); m.Mesh = m.Coarse = m.Clear = null; m.Ready = false; models.Remove(k); }
        }
        /// <summary>One triangle below the ground, so that the card's driver has the shader ready before the first tree comes into view.</summary>
        private void Warm()
        {
            var v = new PropVertex[3]; for (int i = 0; i < 3; i++) v[i] = new PropVertex { P = new Vector3(i * 0.01f, -50, 0), N = new Color32(0, 127, 0, 0) }; var mesh = Mesh(v, new[] { 0, 1, 2 }, new Bounds(Vector3.zero, Vector3.one * 200)); some[0] = Matrix4x4.identity; someTint[0] = Vector4.one; Send(mesh, some, someTint, someFlash, 1, ShadowCastingMode.On);
        }
        /// <summary>A model that was thrown away meanwhile has to be asked for anew.</summary>
        public bool Alive(Model m) => m != null && models.TryGetValue(m.Key, out var k) && k == m;

        // ---- fire

        private static readonly Dictionary<Cell, PropFlame[]> flames = new Dictionary<Cell, PropFlame[]>();
        /// <summary>Where an object kind burns: places in tiles from its foot (x to its right, y above the ground, z away from the viewer; it stands upright and faces the viewer), how big each fire is, and its colour. Size 0 is a light without a flame, like a lamp or a portal. Empty: nothing burns. cell: its picture, size: its size in percent.</summary>
        public static PropFlame[] FlamesOf(ObjectDef def, Cell cell, int size = 100)
        {
            if (def == null || !cell.Valid) return Array.Empty<PropFlame>(); if (flames.TryGetValue(cell, out var f)) return f; var form = PropStyle.Of(def.Id, def.Class, 0, out _); f = Array.Empty<PropFlame>(); if (form >= PropForm.Candle && form <= PropForm.Star || form >= PropForm.Bag) f = Make(form, def.Id, cell, 0, 0.001f * size).Flames ?? f; return flames[cell] = f;
        }
        /// <summary>The first and largest of them: false when the kind has no open fire.</summary>
        public static bool FlameOf(ObjectDef def, Cell cell, int size, out float height, out float big) { height = big = 0; foreach (var f in FlamesOf(def, cell, size)) if (f.Size > big) { big = f.Size; height = f.At.y; } return big > 0; }
    }
}
