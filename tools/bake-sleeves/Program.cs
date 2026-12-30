using System; using System.Collections.Generic; using System.IO; using System.Threading.Tasks; using RotfReborn.World3D; using UnityEngine;

static class Program
{
    static void Main(string[] a)
    {
        string root = AppContext.BaseDirectory; while (!Directory.Exists(Path.Combine(root, "client"))) root = Path.GetDirectoryName(root); string to = Path.Combine(root, "client", "Assets", "StreamingAssets", "Hands"); var wears = new[] { SleeveForge.Wear.Robe, SleeveForge.Wear.Leather, SleeveForge.Wear.Plate }; var made = new (SleeveForge.Point[], int[])[3];
        Parallel.For(0, 3, i => { var c = System.Diagnostics.Stopwatch.StartNew(); made[i] = SleeveForge.Make(wears[i]); Console.WriteLine($"{wears[i]}: {c.ElapsedMilliseconds} ms, {made[i].Item1.Length} corners, {made[i].Item2.Length / 3} triangles"); });
        if (a.Length > 1 && a[0] == "look") { Look(a[1], made); return; } Directory.CreateDirectory(to); for (int i = 0; i < 3; i++) { SleeveForge.Save(Path.Combine(to, wears[i] + ".sleeve"), made[i].Item1, made[i].Item2); Console.WriteLine(new FileInfo(Path.Combine(to, wears[i] + ".sleeve")).Length / 1024 + " KB"); }
    }

    // every kind at every bend, seen from the eyes' side and lit from above
    static void Look(string file, (SleeveForge.Point[], int[])[] made)
    {
        const int S = 640; int cols = 4, W = S * cols, H = S * 3; var px = new byte[W * H * 3]; Parallel.For(0, 12, k => { int row = k / 4, state = k % 4; Draw(px, W, state * S, row * S, S, made[row].Item1, made[row].Item2, state); }); using (var f = File.Create(file)) { var h = System.Text.Encoding.ASCII.GetBytes($"P6\n{W} {H}\n255\n"); f.Write(h, 0, h.Length); f.Write(px, 0, px.Length); }
    }
    static void Draw(byte[] px, int W, int ox, int oy, int S, SleeveForge.Point[] pts, int[] index, int state)
    {
        float a = SleeveForge.Bends[state] * Mathf.Deg2Rad; Vector3 elbow = Vector3.zero, wrist = new Vector3(0, 0, HandRig.ForeArm), shoulder = new Vector3(0, Mathf.Sin(a), -Mathf.Cos(a)) * HandRig.UpperArm, side = Vector3.right; const int Q = 2; int n = S * Q; var z = new float[n * n]; var col = new Vector3[n * n]; for (int i = 0; i < z.Length; i++) { z[i] = 1e9f; col[i] = new Vector3(0.55f, 0.58f, 0.62f); }
        // looked at from above and behind, a little from the left, as our own arm is
        Vector3 look = new Vector3(0.45f, -0.75f, 0.48f).normalized, right = Vector3.Cross(new Vector3(0, 1, 0), look).normalized, up = Vector3.Cross(look, right), sun = new Vector3(-0.5f, 0.75f, 0.2f).normalized; var P = new Vector3[pts.Length]; var N = new Vector3[pts.Length]; var ridge = new float[pts.Length]; float scale = n / 0.42f;
        for (int i = 0; i < pts.Length; i++) { var p = pts[i]; var o = state == 0 ? p.Off0 : state == 1 ? p.Off1 : state == 2 ? p.Off2 : p.Off3; uint q = state == 0 ? p.N0 : state == 1 ? p.N1 : state == 2 ? p.N2 : p.N3; Vector3 m = new Vector3((sbyte)(q & 255), (sbyte)(q >> 8 & 255), (sbyte)(q >> 16 & 255)) / 127f; SleeveForge.Spine(p.Along.x, wrist, elbow, shoulder, side, out var c, out var way, out var outw); var w = c + outw * o.x + side * o.y + way * o.z - new Vector3(0, 0, 0.12f); N[i] = (outw * m.x + side * m.y + way * m.z).normalized; ridge[i] = o.w; P[i] = new Vector3(n / 2 + Vector3.Dot(w, right) * scale, n / 2 - Vector3.Dot(w, up) * scale, Vector3.Dot(w, look)); }
        for (int t = 0; t + 2 < index.Length; t += 3)
        {
            int i0 = index[t], i1 = index[t + 1], i2 = index[t + 2]; Vector3 A = P[i0], B = P[i1], C = P[i2]; float area = (B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x); if (Math.Abs(area) < 1e-6f || float.IsNaN(area)) continue; int x0 = Math.Max(0, (int)Math.Min(A.x, Math.Min(B.x, C.x))), x1 = Math.Min(n - 1, (int)Math.Max(A.x, Math.Max(B.x, C.x)) + 1), y0 = Math.Max(0, (int)Math.Min(A.y, Math.Min(B.y, C.y))), y1 = Math.Min(n - 1, (int)Math.Max(A.y, Math.Max(B.y, C.y)) + 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    float fx = x + .5f, fy = y + .5f, w0 = ((B.x - fx) * (C.y - fy) - (B.y - fy) * (C.x - fx)) / area, w1 = ((C.x - fx) * (A.y - fy) - (C.y - fy) * (A.x - fx)) / area, w2 = 1 - w0 - w1; if (w0 < 0 || w1 < 0 || w2 < 0) continue; float d = w0 * A.z + w1 * B.z + w2 * C.z; int o = y * n + x; if (d >= z[o]) continue; z[o] = d; var nn = (N[i0] * w0 + N[i1] * w1 + N[i2] * w2).normalized; float face = Vector3.Dot(nn, look); if (face > 0) nn = -nn; float r = ridge[i0] * w0 + ridge[i1] * w1 + ridge[i2] * w2, l = Math.Max(0, Vector3.Dot(nn, sun)) * 0.75f + 0.25f + 0.08f * nn.y; l *= 1 - 0.5f * Mathf.Clamp01(-r); byte kind = pts[i0].Kind.r; var c = kind == HandForge.Cloth ? new Vector3(0.62f, 0.22f, 0.24f) : kind == HandForge.Trim ? new Vector3(0.55f, 0.42f, 0.2f) : kind == HandForge.Leather ? new Vector3(0.42f, 0.28f, 0.18f) : kind == HandForge.Steel ? new Vector3(0.62f, 0.65f, 0.7f) : kind == HandForge.Gold ? new Vector3(0.8f, 0.65f, 0.3f) : new Vector3(0.12f, 0.1f, 0.1f); if (face > 0 && kind == HandForge.Cloth) c = new Vector3(0.1f, 0.3f, 0.9f); col[o] = c * l; }
        }
        for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { Vector3 s = Vector3.zero; for (int j = 0; j < Q; j++) for (int i = 0; i < Q; i++) s += col[(y * Q + j) * n + x * Q + i]; s /= Q * Q; int o = ((oy + y) * W + ox + x) * 3; for (int k = 0; k < 3; k++) px[o + k] = (byte)(255 * Math.Pow(Mathf.Clamp01(s[k]), 0.8)); }
    }
}
