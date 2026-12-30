using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// The frame's drawing in the painter's order of Map.graphicsData_: one stream of quads in map units, drawn back to front without depth. Every
    /// quad names its rectangle of the atlas and its place in it in pixels, so a picture can repeat (moving water) without a texture of its own.
    /// </summary>
    public sealed class WorldBatch
    {
        /// <summary>How the shader fills a quad.</summary>
        public const byte Clamp = 0, Repeat = 1, Shadow = 2, Hurt = 3, Solid = 4, Round = 5;

        [StructLayout(LayoutKind.Sequential)]
        private struct Vertex { public float X, Y; public Color32 Tint; public float U, V; public ushort RX, RY, RW, RH; public Color32 Add; } // in Unity's order of attributes

        private static readonly VertexAttributeDescriptor[] layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 2),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UInt16, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4),
        };
        private NativeArray<Vertex> vertices = new NativeArray<Vertex>(4096 * 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        private int count, indexed; private readonly WorldAtlas atlas;
        public Mesh Mesh { get; }
        public int Quads => count / 4;
        public static readonly Color32 White = new Color32(255, 255, 255, 255), None = new Color32(0, 0, 0, 0);

        public WorldBatch(WorldAtlas atlas)
        {
            this.atlas = atlas; Mesh = new Mesh { name = "World", hideFlags = HideFlags.HideAndDontSave }; Mesh.MarkDynamic();
        }

        public void Begin() { count = 0; split = -1; }
        /// <summary>What comes after goes to the second submesh: other layers are drawn between the two.</summary>
        public void Split() => split = count;
        private int split;

        private int Room()
        {
            if (count + 4 > vertices.Length)
            {
                var more = new NativeArray<Vertex>(vertices.Length * 2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                NativeArray<Vertex>.Copy(vertices, more, count); vertices.Dispose(); vertices = more;
            }
            count += 4; return count - 4;
        }

        private static Color32 Mode(Color32 add, byte mode) { add.a = mode; return add; }

        /// <summary>Any quad: four corners, each with its place in the picture in its pixels.</summary>
        public void Quad(Picture p, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, Color32 tint, Color32 add, byte mode)
        {
            var v = new Vertex { Tint = tint, Add = Mode(add, mode) }; int i = Room();
            if (p != null) { atlas.Use(p); v.RX = p.X; v.RY = p.Y; v.RW = p.W; v.RH = p.H; }
            v.X = a.x; v.Y = a.y; v.U = ua.x; v.V = ua.y; vertices[i] = v;
            v.X = b.x; v.Y = b.y; v.U = ub.x; v.V = ub.y; vertices[i + 1] = v;
            v.X = c.x; v.Y = c.y; v.U = uc.x; v.V = uc.y; vertices[i + 2] = v;
            v.X = d.x; v.Y = d.y; v.U = ud.x; v.V = ud.y; vertices[i + 3] = v;
        }

        /// <summary>
        /// A face of the ground or a wall, a hair larger than it is so that it laps over the ones beside it: with anti-aliasing an edge that two
        /// faces share otherwise lets what is behind them shine through.
        /// </summary>
        public void Face(Picture p, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, Color32 tint, byte mode)
        {
            Vector2 r = Out(b - a), o = Out(d - a);
            Quad(p, a - r - o, b + r - o, c + r + o, d - r + o, ua, ub, uc, ud, tint, None, mode);
        }
        private Vector2 Out(Vector2 side) { float n = side.magnitude; return n > 0 ? side * (Lap / n) : Vector2.zero; }
        /// <summary>A third of a screen pixel, in map units; 0.15 of one was seen to be too little with 4 samples.</summary>
        public float Lap;

        /// <summary>A picture upright at (x, y), one of its pixels to a map unit, cut off below after height units.</summary>
        public void Upright(Picture p, float x, float y, float height, Color32 tint, Color32 add, float scale = 1)
        {
            float w = p.UnitsWide * scale, high = p.UnitsHigh * scale, h = Math.Min(height, high), v = h / high * p.H; if (h <= 0) return;
            Quad(p, new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h), Vector2.zero, new Vector2(p.W, 0), new Vector2(p.W, v), new Vector2(0, v), tint, add, Clamp);
        }

        /// <summary>A picture turned round its middle at (x, y), scale map units to a pixel.</summary>
        public void Turned(Picture p, float x, float y, float scale, float radians, bool flip, Color32 tint)
        {
            float w = p.W * scale / 2, h = p.H * scale / 2, c = Mathf.Cos(radians), s = Mathf.Sin(radians); var o = new Vector2(x, y);
            Vector2 r = new Vector2(c * w, s * w), d = new Vector2(-s * h, c * h); float l = flip ? p.W : 0, e = p.W - l;
            Quad(p, o - r - d, o + r - d, o + r + d, o - r + d, new Vector2(l, 0), new Vector2(e, 0), new Vector2(e, p.H), new Vector2(l, p.H), tint, None, Clamp);
        }

        public void Rect(float x, float y, float w, float h, Color32 color)
        {
            Quad(null, new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, color, None, Solid);
        }

        /// <summary>A bar with round ends.</summary>
        public void Pill(float x, float y, float w, float h, Color32 color)
        {
            if (w < h) w = h; float u = w * 16, v = h * 16; Quad(null, new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h), Vector2.zero, new Vector2(u, 0), new Vector2(u, v), new Vector2(0, v), color, None, Round);
            for (int i = count - 4; i < count; i++) { var q = vertices[i]; q.RW = (ushort)u; q.RH = (ushort)v; vertices[i] = q; }
        }

        /// <summary>A soft ellipse, strongest in the middle: GraphicsGradientFill('radial', [color, color], [0.5, 0]).</summary>
        public void Ellipse(float x, float y, float rx, float ry, Color32 color, byte mode = Shadow)
        {
            Quad(null, new Vector2(x - rx, y - ry), new Vector2(x + rx, y - ry), new Vector2(x + rx, y + ry), new Vector2(x - rx, y + ry), new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1), color, None, mode);
        }

        public static Color32 Rgb(int rgb, float alpha = 1) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, (byte)(Mathf.Clamp01(alpha) * 255 + 0.5f));

        private const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers;

        private readonly SubMeshDescriptor[] parts = new SubMeshDescriptor[2];

        /// <summary>Hands the frame to the mesh.</summary>
        public void End()
        {
            int quads = vertices.Length / 4;
            if (indexed != quads)
            {
                Mesh.SetVertexBufferParams(vertices.Length, layout); Mesh.SetIndexBufferParams(quads * 6, IndexFormat.UInt32);
                var index = new NativeArray<int>(quads * 6, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
                for (int i = 0, k = 0, v = 0; i < quads; i++, v += 4) { index[k++] = v; index[k++] = v + 1; index[k++] = v + 2; index[k++] = v; index[k++] = v + 2; index[k++] = v + 3; }
                Mesh.SetIndexBufferData(index, 0, 0, index.Length, quick); index.Dispose(); indexed = quads;
                Mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f);
            }
            if (count > 0) Mesh.SetVertexBufferData(vertices, 0, 0, count, 0, quick);
            int first = split < 0 ? count : split;
            parts[0] = new SubMeshDescriptor(0, first / 4 * 6) { bounds = Mesh.bounds, vertexCount = first };
            parts[1] = new SubMeshDescriptor(first / 4 * 6, (count - first) / 4 * 6) { bounds = Mesh.bounds, firstVertex = first, vertexCount = count - first };
            Mesh.SetSubMeshes(parts, quick); // both at once: one after the other, a grown first part overlaps the old second one and Unity logs a warning
        }

        public void Dispose() { if (vertices.IsCreated) vertices.Dispose(); UnityEngine.Object.Destroy(Mesh); }
    }
}
