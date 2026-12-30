using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.Magic
{
    /// <summary>A stream of quads for Magic.shader and MagicLight.shader, in the world's map units, drawn in the order they come.</summary>
    public sealed class MagicBatch
    {
        /// <summary>What a quad shows, by the shader's numbers.</summary>
        public const float Head = 0, Trail = 1, Glow = 2, Spark = 3, Flake = 4, Smoke = 5, Burst = 6, Plain = 7, Chip = 8, Shade = 9, Billow = 10, Drop = 11, Shard = 12, Rim = 13;

        [StructLayout(LayoutKind.Sequential)]
        private struct Vertex { public Vector3 Pos; public Vector4 Uv, Color, Data; }
        private static readonly VertexAttributeDescriptor[] layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4),
        };
        private const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers;
        private Vertex[] vertices = new Vertex[1024 * 4];
        private int count, indexed; public Mesh Mesh { get; } public int Quads => count / 4;

        public MagicBatch(string name) { Mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }; Mesh.MarkDynamic(); }
        /// <summary>How many tiles away what comes next is, to hide it behind things that are nearer; 0: always seen.</summary>
        public float Far;
        public void Begin() { count = 0; Far = 0; }

        /// <summary>Corners a, b, c, d with their places in the shape.</summary>
        public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, float kind, float seed, in Vector4 color, in Vector4 data)
        {
            if (count + 4 > vertices.Length) Array.Resize(ref vertices, vertices.Length * 2); float far = Far; // written where they lie: thousands a frame
            Put(ref vertices[count], a.x, a.y, far, ua.x, ua.y, kind, seed, color, data); Put(ref vertices[count + 1], b.x, b.y, far, ub.x, ub.y, kind, seed, color, data); Put(ref vertices[count + 2], c.x, c.y, far, uc.x, uc.y, kind, seed, color, data); Put(ref vertices[count + 3], d.x, d.y, far, ud.x, ud.y, kind, seed, color, data); count += 4;
        }
        private static void Put(ref Vertex v, float x, float y, float far, float u, float w, float kind, float seed, in Vector4 color, in Vector4 data) { v.Pos.x = x; v.Pos.y = y; v.Pos.z = far; v.Uv.x = u; v.Uv.y = w; v.Uv.z = kind; v.Uv.w = seed; v.Color = color; v.Data = data; }

        /// <summary>A shape round a point: unit map units to one of the shape's own, reach of those to each side, ahead being its x.</summary>
        public void Shape(Vector2 at, Vector2 ahead, float unit, float reachX, float reachY, float kind, float seed, in Vector4 color, in Vector4 data)
        {
            Vector2 r = ahead * (unit * reachX), d = new Vector2(-ahead.y, ahead.x) * (unit * reachY);
            Quad(at - r - d, at + r - d, at + r + d, at - r + d, new Vector2(-reachX, -reachY), new Vector2(reachX, -reachY), new Vector2(reachX, reachY), new Vector2(-reachX, reachY), kind, seed, color, data);
        }

        public void End()
        {
            int quads = vertices.Length / 4;
            if (indexed != quads)
            {
                Mesh.SetVertexBufferParams(vertices.Length, layout); Mesh.SetIndexBufferParams(quads * 6, IndexFormat.UInt32);
                var index = new NativeArray<int>(quads * 6, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
                for (int i = 0, k = 0, v = 0; i < quads; i++, v += 4) { index[k++] = v; index[k++] = v + 1; index[k++] = v + 2; index[k++] = v; index[k++] = v + 2; index[k++] = v + 3; }
                Mesh.SetIndexBufferData(index, 0, 0, index.Length, quick); index.Dispose(); indexed = quads; Mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f);
            }
            if (count > 0) Mesh.SetVertexBufferData(vertices, 0, 0, count, 0, quick);
            Mesh.SetSubMesh(0, new SubMeshDescriptor(0, count / 4 * 6) { bounds = Mesh.bounds, vertexCount = count }, quick);
        }

        public void Dispose() { UnityEngine.Object.Destroy(Mesh); }
    }
}
