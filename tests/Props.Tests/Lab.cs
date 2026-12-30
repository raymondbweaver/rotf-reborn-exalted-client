using System; using System.Collections.Generic; using System.IO; using System.IO.Compression; using System.Reflection; using System.Threading.Tasks; using RotfReborn.World3D; using UnityEngine;

/// <summary>A quick picture of a prop without Unity: its shape, colours and shadow under the game's camera and sun. Materials are only hinted at.</summary>
static class Lab
{
    public sealed class Page
    {
        public readonly int W, H; public readonly byte[] Px; public Page(int w, int h) { W = w; H = h; Px = new byte[w * h * 3]; for (int i = 0; i < Px.Length; i++) Px[i] = 60; }
        public void Save(string f)
        {
            using var s = File.Create(f); s.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); void Chunk(string t, byte[] d) { var h = new byte[8]; System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(h, d.Length); for (int i = 0; i < 4; i++) h[4 + i] = (byte)t[i]; s.Write(h); s.Write(d); uint c = 0xFFFFFFFF; void Crc(byte b) { c ^= b; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? c >> 1 ^ 0xEDB88320 : c >> 1; } for (int i = 4; i < 8; i++) Crc(h[i]); foreach (byte b in d) Crc(b); var e = new byte[4]; System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(e, ~c); s.Write(e); }
            var head = new byte[13]; System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(head, W); System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(head.AsSpan(4), H); head[8] = 8; head[9] = 2; Chunk("IHDR", head);
            var raw = new MemoryStream(); using (var z = new ZLibStream(raw, System.IO.Compression.CompressionLevel.Fastest, true)) for (int y = 0; y < H; y++) { z.WriteByte(0); z.Write(Px, y * W * 3, W * 3); } Chunk("IDAT", raw.ToArray()); Chunk("IEND", new byte[0]);
        }
    }
    static readonly Lazy<Color32[]> leaves = new Lazy<Color32[]>(() => ((Color32[][])typeof(PropLeaves).GetMethod("Draw", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null))[1]); // 512 x 512
    static float Lin(float c) => c * (c * (c * .305306f + .682171f) + .012523f); static Vector3 Lin(Vector3 c) => new Vector3(Lin(c.x), Lin(c.y), Lin(c.z));
    static float Hash(int x, int y, int z) { uint h = (uint)(x * 374761393 + y * 668265263 + z * 2147483647); h = (h ^ h >> 13) * 1274126177; return (h ^ h >> 16) / 4294967296f; }
    static float Noise(Vector3 p) { int x = (int)MathF.Floor(p.x), y = (int)MathF.Floor(p.y), z = (int)MathF.Floor(p.z); float a = p.x - x, b = p.y - y, c = p.z - z; a = a * a * (3 - 2 * a); b = b * b * (3 - 2 * b); c = c * c * (3 - 2 * c); float L(float s, float t, float u) => s + (t - s) * u; return L(L(L(Hash(x, y, z), Hash(x + 1, y, z), a), L(Hash(x, y + 1, z), Hash(x + 1, y + 1, z), a), b), L(L(Hash(x, y, z + 1), Hash(x + 1, y, z + 1), a), L(Hash(x, y + 1, z + 1), Hash(x + 1, y + 1, z + 1), a), b), c); }

    /// <summary>Draws a mesh into a square of the page. pitch: 58 from above, 5 from the ground. eye: metres of height the picture shows.</summary>
    public static void Draw(Page to, int px, int py, int w, int h, List<PropVertex> v, List<int> index, float yaw, float pitch, float tall, float mid, Vector3 soil, float back = 0)
    {
        const int SS = 2; int W = w * SS, H = h * SS; float cy = MathF.Cos(yaw), sy = MathF.Sin(yaw), a = pitch * MathF.PI / 180, sp = MathF.Sin(a), cp = MathF.Cos(a), k = H / tall; var sun = new Vector3(-0.55f, 0.62f, -0.42f).normalized; var view = new Vector3(0, sp, -cp);
        Vector3 Turned(Vector3 p) => new Vector3(p.x * cy + p.z * sy, p.y, -p.x * sy + p.z * cy); Vector3 Screen(Vector3 p) => new Vector3(W / 2f + p.x * k, H / 2f - ((p.y - mid) * cp + (p.z - back) * sp) * k, p.z * cp - p.y * sp);
        int n = v.Count; var P = new Vector3[n + 4]; var N = new Vector3[n + 4]; var S = new Vector3[n + 4]; var all = new List<int>(index); for (int i = 0; i < n; i++) { P[i] = Turned(v[i].P); var c = v[i].N; N[i] = Turned(new Vector3((sbyte)c.r, (sbyte)c.g, (sbyte)c.b) / 127f); }
        const float g = 30; for (int i = 0; i < 4; i++) { P[n + i] = new Vector3((i & 1) == 0 ? -g : g, 0, i < 2 ? -g : g); N[n + i] = Vector3.up; } all.AddRange(new[] { n, n + 2, n + 3, n, n + 3, n + 1 });
        // the sun's view
        const int M = 1100; float reach = 0.1f; for (int i = 0; i < n; i++) reach = MathF.Max(reach, P[i].magnitude); Vector3 su = Vector3.Cross(Vector3.up, sun).normalized, sv = Vector3.Cross(sun, su); var near = new float[M * M]; Array.Fill(near, -1e9f); Vector3 Sun(Vector3 p) => new Vector3((Vector3.Dot(p, su) / reach * 0.5f + 0.5f) * M, (Vector3.Dot(p, sv) / reach * 0.5f + 0.5f) * M, Vector3.Dot(p, sun)); var leaf = leaves.Value;
        bool Clear(int t, float w0, float w1, float w2) { int i0 = all[t]; if (i0 >= n || v[i0].M.r != 1) return false; Vector2 uv = v[i0].Uv * w0 + v[all[t + 1]].Uv * w1 + v[all[t + 2]].Uv * w2; int x = Math.Clamp((int)(uv.x * 512), 0, 511), y = Math.Clamp((int)(uv.y * 512), 0, 511); return leaf[y * 512 + x].a < 107; }
        for (int t = 0; t + 2 < index.Count; t += 3) { if (v[index[t]].M.r == 10) continue; Raster(Sun(P[index[t]]), Sun(P[index[t + 1]]), Sun(P[index[t + 2]]), M, M, (o, w0, w1, w2, z) => { if (z > near[o] && !Clear(t, w0, w1, w2)) near[o] = z; }); }
        var deep = new float[W * H]; Array.Fill(deep, 1e9f); var who = new int[W * H]; var b0 = new float[W * H]; var b1 = new float[W * H]; Array.Fill(who, -1); for (int i = 0; i < n + 4; i++) S[i] = Screen(P[i]);
        for (int t = 0; t + 2 < all.Count; t += 3) { int tt = t; Raster(S[all[t]], S[all[t + 1]], S[all[t + 2]], W, H, (o, w0, w1, w2, z) => { if (z < deep[o] && !(all[tt] < n && v[all[tt]].M.r == 10 && (o / W + o % W) % 4 != 0) && !Clear(tt, w0, w1, w2)) { deep[o] = z; who[o] = tt; b0[o] = w0; b1[o] = w1; } }); }
        var sum = new Vector3[w * h]; var sunc = new Vector3(1.75f, 1.38f, .98f); Vector3 skyc = new Vector3(.27f, .36f, .54f), soilc = new Vector3(.12f, .10f, .085f); Vector3 Sky(Vector3 d) => Vector3.Lerp(soilc, skyc, Mathf.Clamp01(d.y * .5f + .5f)); Vector3 Mirror(Vector3 d) { float q = Noise(d * 3) * .5f; return d.y < 0 ? soilc * (1 + q) : Vector3.Lerp(new Vector3(.62f, .66f, .7f), skyc * .8f, MathF.Pow(d.y, .5f)) * (.7f + q); }
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int o = y * W + x, t = who[o]; if (t < 0) { sum[y / SS * w + x / SS] += skyc * .8f; continue; } float w0 = b0[o], w1 = b1[o], w2 = 1 - w0 - w1; int i0 = all[t], i1 = all[t + 1], i2 = all[t + 2]; Vector3 p = P[i0] * w0 + P[i1] * w1 + P[i2] * w2, nn = (N[i0] * w0 + N[i1] * w1 + N[i2] * w2).normalized, c; int mat = 4; float rough = .9f, glow = 0, ao = 1, snow = 0, moss = 0; if (Vector3.Dot(nn, view) < -.12f) nn = -nn;
                Vector3 q = Vector3.zero; if (i0 >= n) c = Lin(soil) * (.85f + .3f * Noise(p * 5)); else { var A = v[i0]; var B = v[i1]; var C = v[i2]; c = Lin((new Vector3(A.C.r, A.C.g, A.C.b) * w0 + new Vector3(B.C.r, B.C.g, B.C.b) * w1 + new Vector3(C.C.r, C.C.g, C.C.b) * w2) / 255f); mat = A.M.r; rough = A.M.g / 255f; glow = A.M.b / 255f * 4; ao = (A.C.a * w0 + B.C.a * w1 + C.C.a * w2) / 255f; q = A.P * w0 + B.P * w1 + C.P * w2; if (A.M.a < 128) snow = A.M.a / 127f; else moss = (A.M.a - 128) / 127f; Vector2 uv = A.Uv * w0 + B.Uv * w1 + C.Uv * w2; if (mat == 1) { var l = leaf[Math.Clamp((int)(uv.y * 512), 0, 511) * 512 + Math.Clamp((int)(uv.x * 512), 0, 511)]; c *= l.r / 127f; } if (mat == 3) c *= .72f + .5f * Noise(new Vector3(uv.x * 7, uv.y * 60, 0)); if (mat == 4 || mat == 19) c *= .75f + .4f * Noise(q * 14); if (mat == 22) c = Vector3.Scale(new Vector3(A.C.r, A.C.g, A.C.b) * w0 + new Vector3(B.C.r, B.C.g, B.C.b) * w1 + new Vector3(C.C.r, C.C.g, C.C.b) * w2, Lin(soil)) * (2 / 255f) * (.85f + .3f * Noise(p * 5)); }
                bool metal = mat == 5; float blot = Noise(q * 6) * .6f + Noise(q * 15) * .4f; float up = nn.y; if (snow > 0) { float s = mat == 8 ? 1 : Mathf.Clamp01((up * .72f + blot * .42f - (1.02f - snow * .8f)) * 10); c = Vector3.Lerp(c, new Vector3(.8f, .86f, .95f), s); if (s > .5f) metal = false; } if (mat == 8) c = new Vector3(.8f, .86f, .95f); if (moss > 0) { float s = Mathf.Clamp01((up * .42f + blot * 1.05f + (1 - Mathf.Clamp01(q.y * 1.5f)) * .2f - (1.3f - moss * .75f)) * 8); c = Vector3.Lerp(c, Lin(new Vector3(.27f, .32f, .13f)), s * .9f); }
                var sh = Sun(p + nn * .012f); int sx = (int)sh.x, syy = (int)sh.y; float lit = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int ox = sx + i, oy = syy + j; lit += ox < 0 || oy < 0 || ox >= M || oy >= M || near[oy * M + ox] < sh.z + .02f ? 1 : 0; } lit /= 9;
                Vector3 hv = (sun + view).normalized; float nl = Vector3.Dot(nn, sun), nh = MathF.Max(0, Vector3.Dot(nn, hv)), a2 = MathF.Pow(MathF.Max(rough, .1f), 4), d = nh * nh * (a2 - 1) + 1, spec = MathF.Min(24, a2 / (d * d) * .25f / (.1f + MathF.Max(0, nl))); Vector3 f0 = metal ? c : Vector3.one * .04f, df = metal ? c * .1f : c; float fr = MathF.Pow(1 - Mathf.Clamp01(Vector3.Dot(nn, view)), 5); Vector3 refl = 2 * Vector3.Dot(nn, view) * nn - view;
                Vector3 l1 = Vector3.Scale(sunc, df + f0 * spec) * (MathF.Max(0, nl) * lit) + Vector3.Scale(Sky(nn), df) * ao + Vector3.Scale(metal ? Mirror(refl) : Sky(refl), f0 + Vector3.one * (1 - rough) * fr) * (ao * (1 - rough * .7f)); if (mat == 1 || mat == 14) l1 += Vector3.Scale(sunc, c) * (.7f * lit * Mathf.Clamp01(-nl * .6f + .3f)); if (mat == 12 || mat == 16 || mat == 11) l1 += c * MathF.Max(glow, .6f); else l1 += c * glow; if (mat == 10) l1 = Mirror(refl) * (.15f + MathF.Pow(1 - Mathf.Clamp01(Vector3.Dot(nn, view)), 2)) + c * .25f; lock (sum) { }
                sum[y / SS * w + x / SS] += l1;
            }
        });
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int ox = px + x, oy = py + y; if (ox < 0 || oy < 0 || ox >= to.W || oy >= to.H) continue; Vector3 c = sum[y * w + x] / (SS * SS) * 1.0f; byte B(float f) { f = f * .82f; f = f * (2.51f * f + .03f) / (f * (2.43f * f + .59f) + .14f); return (byte)(MathF.Pow(Mathf.Clamp01(f), 1 / 2.2f) * 255); } int o = (oy * to.W + ox) * 3; to.Px[o] = B(c.x); to.Px[o + 1] = B(c.y); to.Px[o + 2] = B(c.z); }
    }
    delegate void Hit(int at, float w0, float w1, float w2, float z);
    static void Raster(Vector3 A, Vector3 B, Vector3 C, int W, int H, Hit hit)
    {
        float area = (B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x); if (MathF.Abs(area) < 1e-7f) return; int x0 = Math.Max(0, (int)MathF.Min(A.x, MathF.Min(B.x, C.x))), x1 = Math.Min(W - 1, (int)MathF.Max(A.x, MathF.Max(B.x, C.x)) + 1), y0 = Math.Max(0, (int)MathF.Min(A.y, MathF.Min(B.y, C.y))), y1 = Math.Min(H - 1, (int)MathF.Max(A.y, MathF.Max(B.y, C.y)) + 1);
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float fx = x + .5f, fy = y + .5f, w0 = ((B.x - fx) * (C.y - fy) - (B.y - fy) * (C.x - fx)) / area, w1 = ((C.x - fx) * (A.y - fy) - (C.y - fy) * (A.x - fx)) / area, w2 = 1 - w0 - w1; if (w0 < 0 || w1 < 0 || w2 < 0) continue; hit(y * W + x, w0, w1, w2, w0 * A.z + w1 * B.z + w2 * C.z); }
    }
}
