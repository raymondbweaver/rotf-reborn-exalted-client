using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RotfReborn.WorldView;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>
    /// How figures and the items' models reach the screen: every frame the places, bones and colours of all of them go into one buffer, and each mesh is drawn once for everybody who shows it.
    /// So nothing is skinned on the processor, no picture is baked and a new dye needs no new mesh.
    /// </summary>
    public static class FigureInk
    {
        private sealed class Crowd { public Mesh Mesh; public int Triangles; public readonly int[][] Cards = { new int[8], new int[8], new int[8] }; public readonly int[] Count = new int[3], First = new int[3]; } // seen and shadow, only seen, only shadow
        private sealed class ByReference : IEqualityComparer<Mesh> { public bool Equals(Mesh a, Mesh b) => ReferenceEquals(a, b); public int GetHashCode(Mesh m) => RuntimeHelpers.GetHashCode(m); }
        private static readonly ShadowCastingMode[] casts = { ShadowCastingMode.On, ShadowCastingMode.Off, ShadowCastingMode.ShadowsOnly };
        /// <summary>Everything that is drawn together: the world's frame, or somebody on a stage.</summary>
        private sealed class Page { public Vector4[] Ink = new Vector4[1 << 14]; public int Used, Epoch; public ComputeBuffer Buffer; public readonly Dictionary<Mesh, Crowd> Crowds = new Dictionary<Mesh, Crowd>(new ByReference()); public readonly List<Crowd> Shown = new List<Crowd>(); public Vector3 Lo, Hi; public void Clear() { Used = 0; Epoch = ++epochs; foreach (var c in Shown) c.Count[0] = c.Count[1] = c.Count[2] = 0; Shown.Clear(); Lo = Vector3.one * 1e9f; Hi = -Lo; } }
        private static readonly Page world = new Page(), studio = new Page(); private static Page page = world; private static int epochs, frame = -1; private static Material material; private static readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        /// <summary>One number for as long as rows in the buffer stay good.</summary>
        public static int Epoch { get { Room(0); return page.Epoch; } }
        /// <summary>From here to Take, what is drawn goes to a picture of its own.</summary>
        public static bool Studio { get => page == studio; set { page = value ? studio : world; if (value) studio.Clear(); } }
        public static void Take(CommandBuffer cmd, Material with, MaterialPropertyBlock light, int pass = 0) { if (pass == 0) Pack(with); foreach (var c in page.Shown) for (int h = 0; h < 2; h++) if (c.Count[h] > 0) { light.SetFloat(firstId, c.First[h]); light.SetBuffer(inkId, page.Buffer); cmd.DrawMeshInstancedProcedural(c.Mesh, 0, with, pass, c.Count[h], light); } }
        private static readonly int inkId = Shader.PropertyToID("_Ink"), firstId = Shader.PropertyToID("_First");
        public const int PerColor = 3, PerCard = 6; public static int Drawn { get; private set; } public static int Triangles { get; private set; } public static int Calls { get; private set; }

        /// <summary>Room for so many rows in this frame's buffer; write them into Rows from there.</summary>
        public static int Room(int rows)
        {
if (page == world && frame != Time.frameCount) { frame = Time.frameCount; Drawn = Triangles = Calls = 0; page.Clear(); } if (page.Used + rows > page.Ink.Length) Array.Resize(ref page.Ink, Mathf.NextPowerOfTwo(page.Used + rows)); int at = page.Used; page.Used += rows; return at;
        }
        public static Vector4[] Rows => page.Ink;

        /// <summary>A figure's colours as the shader wants them, written from at. grey: petrified, paused.</summary>
        public static void Colors(Vector4[] to, int at, Slot[] slots, Color32[] colors, float grey = 0) { for (int i = 0; i < slots.Length; i++) { Color32 c = colors[i]; var t = slots[i].Tone; to[at + i * 3 + 2] = new Vector4(t.r / 255f, t.g / 255f, t.b / 255f, slots[i].Lie); to[at + i * 3] = new Vector4(c.r / 255f, c.g / 255f, c.b / 255f, (float)slots[i].Stuff); to[at + i * 3 + 1] = new Vector4(slots[i].Glow, slots[i].Size <= 0 ? 1 : slots[i].Size, grey, 0); } }
        /// <summary>A figure's place and states as the shader wants them. scale: tiles to one of the model's units. seed: 0 to 1.</summary>
        public static void Card(Vector4[] to, int k, in Matrix4x4 at, int bones, int colors, float scale, float seed, Vector4 tint, Vector4 flash)
        {
            to[k] = new Vector4(at.m00, at.m01, at.m02, at.m03); to[k + 1] = new Vector4(at.m10, at.m11, at.m12, at.m13); to[k + 2] = new Vector4(at.m20, at.m21, at.m22, at.m23); to[k + 3] = new Vector4(bones, colors, scale, seed); to[k + 4] = tint; to[k + 5] = flash;
        }

        /// <summary>Shows a mesh this frame.</summary>
        public static void Draw(Mesh mesh, in Matrix4x4 at, int bones, int colors, float scale, float seed, Vector4 tint, Vector4 flash, bool shadow = true) { int k = Room(PerCard); Card(page.Ink, k, at, bones, colors, scale, seed, tint, flash); Show(mesh, k, shadow ? 0 : 1); }
        /// <summary>A stiff thing by its axes in the world, each as long as it is large: no matrix is built. shown: how solid, 0 to 1.</summary>
        public static void Draw(Mesh mesh, Vector3 x, Vector3 y, Vector3 z, Vector3 at, int bones, int colors, float seed, float shown, bool shadow)
        {
            int k = Room(PerCard); var to = page.Ink; to[k] = new Vector4(x.x, y.x, z.x, at.x); to[k + 1] = new Vector4(x.y, y.y, z.y, at.y); to[k + 2] = new Vector4(x.z, y.z, z.z, at.z); to[k + 3] = new Vector4(bones, colors, 1, seed); to[k + 4] = new Vector4(1, 1, 1, shown); to[k + 5] = Vector4.zero; Show(mesh, k, shadow ? 0 : 1);
        }
        /// <summary>The same with a lighter mesh for the shadow.</summary>
        public static void Draw(Mesh mesh, Mesh shadow, in Matrix4x4 at, int bones, int colors, float scale, float seed, Vector4 tint, Vector4 flash) { int k = Room(PerCard); Card(page.Ink, k, at, bones, colors, scale, seed, tint, flash); if (ReferenceEquals(mesh, shadow)) { Show(mesh, k, 0); return; } Show(mesh, k, 1); Show(shadow, k, 2); }
        private static void Show(Mesh mesh, int card, int how)
        {
            if (!page.Crowds.TryGetValue(mesh, out var c)) page.Crowds[mesh] = c = new Crowd { Mesh = mesh, Triangles = (int)mesh.GetIndexCount(0) / 3 }; if (c.Count[0] + c.Count[1] + c.Count[2] == 0) page.Shown.Add(c); ref int n = ref c.Count[how]; if (n == c.Cards[how].Length) Array.Resize(ref c.Cards[how], n * 2); c.Cards[how][n++] = card; if (how == 2 || page != world) return; Drawn++; Triangles += c.Triangles; var ink = page.Ink;
            var p = new Vector3(ink[card].w, ink[card + 1].w, ink[card + 2].w); page.Lo = Vector3.Min(page.Lo, p); page.Hi = Vector3.Max(page.Hi, p);
        }
        /// <summary>A mesh is about to be destroyed.</summary>
        public static void Forget(Mesh mesh) { if (mesh == null) return; foreach (var q in new[] { world, studio }) if (q.Crowds.TryGetValue(mesh, out var c)) { q.Crowds.Remove(mesh); q.Shown.Remove(c); } UnityEngine.Object.Destroy(mesh); }

        /// <summary>Once a frame, after everybody was shown: hands it all to the card.</summary>
        public static void Flush()
        {
            if (page != world || frame != Time.frameCount || world.Shown.Count == 0) return; if (material == null) material = new Material(Resources.Load<Shader>("World3D/Figure3D")) { hideFlags = HideFlags.HideAndDontSave }; Pack(material);
            var room = new Bounds(); room.SetMinMax(world.Lo - new Vector3(4, 1, 4), world.Hi + new Vector3(4, 7, 4)); foreach (var c in world.Shown) for (int h = 0; h < 3; h++) if (c.Count[h] > 0 && !Slow.Off("figures")) { block.SetFloat(firstId, c.First[h]); Graphics.DrawMeshInstancedProcedural(c.Mesh, 0, material, room, c.Count[h], block, casts[h], h != 2, Scene3D.Layer); Calls++; }
        }
        internal static void Pack(Material with)
        {
            foreach (var c in page.Shown) for (int h = 0; h < 3; h++) { int n = c.Count[h]; if (n == 0) continue; int at = c.First[h] = Room(n + 3 >> 2); var cards = c.Cards[h]; for (int i = 0; i < n; i++) page.Ink[at + (i >> 2)][i & 3] = cards[i]; }
            if (page.Buffer == null || page.Buffer.count < page.Ink.Length) { page.Buffer?.Release(); page.Buffer = new ComputeBuffer(page.Ink.Length, 16, ComputeBufferType.Structured, ComputeBufferMode.Dynamic); } with.SetBuffer(inkId, page.Buffer); page.Buffer.SetData(page.Ink, 0, 0, page.Used);
        }

        private static readonly VertexAttributeDescriptor[] layout = { new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UInt8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm16, 2) };
        /// <summary>room: how far a pose may carry it from where it was modelled.</summary>
        public static Mesh ToMesh(Corner[] corners, int[] index, Bounds room) => ToMesh(corners, corners.Length, index, index.Length, room);
        public static Mesh ToMesh(Corner[] corners, int many, int[] index, int manyIndex, Bounds room) => ToMesh(corners, many, index, null, manyIndex, room);
        /// <summary>narrow: the same indices as shorts, half as much for the card to read, or null.</summary>
        public static Mesh ToMesh(Corner[] corners, int many, int[] index, ushort[] narrow, int manyIndex, Bounds room)
        {
            var m = new Mesh { hideFlags = HideFlags.HideAndDontSave }; const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices; m.SetVertexBufferParams(many, layout); m.SetVertexBufferData(corners, 0, 0, many, 0, quiet); m.SetIndexBufferParams(manyIndex, narrow != null ? IndexFormat.UInt16 : IndexFormat.UInt32); if (narrow != null) m.SetIndexBufferData(narrow, 0, 0, manyIndex, quiet); else m.SetIndexBufferData(index, 0, 0, manyIndex, quiet); m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, manyIndex), quiet); m.bounds = room; m.UploadMeshData(true); return m;
        }

        public static Flat FlatOf(Cell c) { var f = new Flat { W = c.W, H = c.H, Px = new Color32[c.W * c.H] }; for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) f.Px[y * c.W + x] = c.At(x, y); return f; }
    }
}
