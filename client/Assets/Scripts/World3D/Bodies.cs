using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>The meshes made from pictures: poured on other threads, handed to Unity a few a frame, dropped when long unused.</summary>
    public sealed class Bodies
    {
        private sealed class Entry { public Mesh Mesh; public int Used; }
        private readonly Dictionary<Cell, Entry> entries = new Dictionary<Cell, Entry>(); private readonly ConcurrentQueue<(Cell, Cast)> ready = new ConcurrentQueue<(Cell, Cast)>(); private readonly List<Cell> old = new List<Cell>(); private int now;
        public const int Margin = 2;
        public int Count => entries.Count;

        /// <summary>One pixel is one unit, the foot at (0, 0, 0), looking toward -z. Null while it is being made.</summary>
        public Mesh Of(Cell cell)
        {
            if (entries.TryGetValue(cell, out var e)) { e.Used = now; return e.Mesh; }
            entries[cell] = new Entry { Used = now }; int w = cell.W, h = cell.H; var solid = new bool[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) solid[y * w + x] = cell.At(x, y).a > 90;
            Task.Run(() => { try { ready.Enqueue((cell, Mould.Pour(solid, w, h, Margin))); } catch (Exception x) { Debug.LogException(x); } }); return null;
        }

        public void Tick(int now)
        {
            this.now = now; for (int i = 0; i < 24 && ready.TryDequeue(out var r); i++) if (entries.TryGetValue(r.Item1, out var e)) e.Mesh = ToMesh(r.Item2);
            if (entries.Count < 900) return; old.Clear(); foreach (var p in entries) if (now - p.Value.Used > 20000) old.Add(p.Key);
            foreach (var c in old) { if (entries[c].Mesh != null) UnityEngine.Object.Destroy(entries[c].Mesh); entries.Remove(c); }
        }

        public static Mesh ToMesh(Cast c)
        {
            int n = c.Position.Length / 3; var v = new Vector3[n]; var m = new Vector3[n]; var u = new Vector2[n]; var s = new Color[n];
            for (int i = 0; i < n; i++) { v[i] = new Vector3(c.Position[i * 3], c.Position[i * 3 + 1], -c.Position[i * 3 + 2]); m[i] = new Vector3(c.Normal[i * 3], c.Normal[i * 3 + 1], -c.Normal[i * 3 + 2]); /* Unity is left-handed: who looks along +z sees the front */ u[i] = new Vector2(c.Uv[i * 2], c.Uv[i * 2 + 1]); s[i] = new Color(1, 1, 1, c.Shade[i]); }
            var mesh = new Mesh { hideFlags = HideFlags.HideAndDontSave }; if (n > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; mesh.vertices = v; mesh.normals = m; mesh.uv = u; mesh.colors = s; mesh.triangles = c.Index; mesh.UploadMeshData(true); return mesh;
        }
    }
}
