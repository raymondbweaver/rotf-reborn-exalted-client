using System;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Paints a model as a small picture without the graphics card: a studio with one large warm lamp from the upper left, a cool one from the right, true shadows,
    /// dark corners and something for metal to mirror. Runs on any thread; one icon takes some tens of milliseconds. Rows from the top.
    /// </summary>
    public sealed class IconPainter
    {
        private const int Fine = 3, Map = 256; // points to a pixel's side; the shadow's own picture
        private int n; private float[] z, open, edge, shade; private Vector3[] at, normal; private short[] slot; private Vector3[] light, glow; private readonly float[] map = new float[Map * Map];
        private static readonly Vector3 key = new Vector3(-0.52f, 0.66f, -0.54f).normalized, side = new Vector3(0.86f, 0.10f, -0.20f).normalized, view = new Vector3(0, 0, -1);
        private static readonly Vector3 keyColor = new Vector3(1.62f, 1.45f, 1.22f), sideColor = new Vector3(0.24f, 0.38f, 0.64f);

        private void Room(int size)
        {
            if (n == size * Fine) return; n = size * Fine; int m = n * n; z = new float[m]; open = new float[m]; edge = new float[m]; shade = new float[m]; at = new Vector3[m]; normal = new Vector3[m]; slot = new short[m]; light = new Vector3[m]; glow = new Vector3[m];
        }

        /// <summary>The model turned by yaw (round y), then pitch (round x, its top toward us), then roll (clockwise), all in degrees, fitted into size x size pixels. fill: how much of them it takes.</summary>
        public Color32[] Paint(Statue s, Color32[] colors, float yaw, float pitch, float roll, int size, float fill = 0.92f, float stout = 1)
        {
            Room(size); int m = s.Corners.Count; var p = new Vector3[m]; var q = new Vector3[m]; float cy = Mathf.Cos(yaw * Mathf.Deg2Rad), sy = Mathf.Sin(yaw * Mathf.Deg2Rad), cp = Mathf.Cos(pitch * Mathf.Deg2Rad), sp = Mathf.Sin(pitch * Mathf.Deg2Rad), cr = Mathf.Cos(roll * Mathf.Deg2Rad), sr = Mathf.Sin(roll * Mathf.Deg2Rad);
            Vector3 Turn(Vector3 v) { float x = v.x * cy + v.z * sy, w = -v.x * sy + v.z * cy, y = v.y * cp + w * sp; w = -v.y * sp + w * cp; return new Vector3(x * cr + y * sr, -x * sr + y * cr, w); }
            Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < m; i++) { { var v = s.Corners[i].At; v.x *= stout; v.z *= stout; p[i] = Turn(v); } q[i] = Turn(s.Corners[i].Normal); lo = Vector3.Min(lo, p[i]); hi = Vector3.Max(hi, p[i]); }
            // a little perspective: what is nearer is larger
            var mid = (lo + hi) / 2; float half = Math.Max(hi.x - lo.x, hi.y - lo.y) / 2; if (half <= 0) half = 1; float far = half * 7; lo = Vector3.one * 1e9f; hi = -lo; for (int i = 0; i < m; i++) { var v = p[i] - mid; float k = far / (far + v.z); p[i] = new Vector3(v.x * k, v.y * k, v.z) / half; lo = Vector3.Min(lo, p[i]); hi = Vector3.Max(hi, p[i]); }
            mid = (lo + hi) / 2; mid.z = 0; float grow = 2 / Math.Max(hi.x - lo.x, hi.y - lo.y) * fill; for (int i = 0; i < m; i++) p[i] = (p[i] - mid) * grow;
            for (int i = 0; i < z.Length; i++) { z[i] = 1e9f; slot[i] = -1; } for (int i = 0; i < map.Length; i++) map[i] = 1e9f;
            Vector3 across = Vector3.Cross(Vector3.up, key).normalized, up = Vector3.Cross(key, across); Shadow(s, p, across, up);
            for (int t = 0; t + 2 < s.Index.Count; t += 3) Triangle(s, p, q, s.Index[t], s.Index[t + 1], s.Index[t + 2]);
            return Finish(s.Slots, colors, across, up, size, grow / half);
        }

        /// <summary>A picture as a relief: heights (0 to about 1 of the half size), what it is made of and its colour for every point of the fine grid, n x n with n = 3 * size. h below 0 is empty.</summary>
        public Color32[] Paint(float[] h, short[] part, Vector3[] colorsAt, Slot[] slots, Color32[] colors, int size)
        {
            Room(size); own = colorsAt; for (int i = 0; i < map.Length; i++) map[i] = 1e9f; Vector3 across = Vector3.Cross(Vector3.up, key).normalized, up = Vector3.Cross(key, across); float step = 2f / n;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                int i = y * n + x; if (h[i] < 0) { slot[i] = -1; z[i] = 1e9f; continue; } float H(int a, int b) { int j = Mathf.Clamp(b, 0, n - 1) * n + Mathf.Clamp(a, 0, n - 1); return Math.Max(0, h[j]); }
                float gx = (H(x + 1, y) - H(x - 1, y) + 0.5f * (H(x + 2, y) - H(x - 2, y))) / (4 * step), gy = (H(x, y - 1) - H(x, y + 1) + 0.5f * (H(x, y - 2) - H(x, y + 2))) / (4 * step); normal[i] = new Vector3(-gx, -gy, -1).normalized; at[i] = new Vector3((x + 0.5f) * step - 1, 1 - (y + 0.5f) * step, -h[i]); z[i] = -h[i]; slot[i] = part[i]; open[i] = 1; edge[i] = 0; shade[i] = 1;
                int mx = (int)((Vector3.Dot(at[i], across) / 1.5f * 0.5f + 0.5f) * Map), my = (int)((Vector3.Dot(at[i], up) / 1.5f * 0.5f + 0.5f) * Map); if (mx >= 0 && my >= 0 && mx < Map && my < Map) { float d = -Vector3.Dot(at[i], key); int j = my * Map + mx; if (d < map[j]) map[j] = d; }
            }
            var r = Finish(slots, colors, across, up, size, 1); own = null; return r;
        }
        private Vector3[] own;

        // ---- triangles

        private void Shadow(Statue s, Vector3[] p, Vector3 across, Vector3 up)
        {
            for (int t = 0; t + 2 < s.Index.Count; t += 3)
            {
                Vector3 M(Vector3 v) => new Vector3((Vector3.Dot(v, across) / 1.5f * 0.5f + 0.5f) * Map, (Vector3.Dot(v, up) / 1.5f * 0.5f + 0.5f) * Map, -Vector3.Dot(v, key)); if (s.Slots[s.Corners[s.Index[t]].Slot].Stuff == Stuff.Glow) continue;
                Vector3 a = M(p[s.Index[t]]), b = M(p[s.Index[t + 1]]), c = M(p[s.Index[t + 2]]); float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); if (Math.Abs(area) < 1e-7f) continue;
                int x0 = Math.Max(0, (int)(Math.Min(a.x, Math.Min(b.x, c.x)) - 0.5f)), x1 = Math.Min(Map - 1, (int)(Math.Max(a.x, Math.Max(b.x, c.x)) + 0.5f)), y0 = Math.Max(0, (int)(Math.Min(a.y, Math.Min(b.y, c.y)) - 0.5f)), y1 = Math.Min(Map - 1, (int)(Math.Max(a.y, Math.Max(b.y, c.y)) + 0.5f)); area = 1 / area;
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float fx = x + 0.5f, fy = y + 0.5f, u = ((b.x - fx) * (c.y - fy) - (b.y - fy) * (c.x - fx)) * area, v = ((c.x - fx) * (a.y - fy) - (c.y - fy) * (a.x - fx)) * area, w = 1 - u - v; if (u < 0 || v < 0 || w < 0) continue; float d = u * a.z + v * b.z + w * c.z; int i = y * Map + x; if (d < map[i]) map[i] = d; }
            }
        }

        private void Triangle(Statue s, Vector3[] p, Vector3[] q, int i0, int i1, int i2)
        {
            float h = n / 2f; Vector3 a = p[i0], b = p[i1], c = p[i2]; float ax = h + a.x * h, ay = h - a.y * h, bx = h + b.x * h, by = h - b.y * h, cx = h + c.x * h, cy = h - c.y * h, area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax); if (Math.Abs(area) < 1e-7f) return; area = 1 / area;
            int x0 = Math.Max(0, (int)(Math.Min(ax, Math.Min(bx, cx)) - 0.5f)), x1 = Math.Min(n - 1, (int)(Math.Max(ax, Math.Max(bx, cx)) + 0.5f)), y0 = Math.Max(0, (int)(Math.Min(ay, Math.Min(by, cy)) - 0.5f)), y1 = Math.Min(n - 1, (int)(Math.Max(ay, Math.Max(by, cy)) + 0.5f)); var c0 = s.Corners[i0]; var c1 = s.Corners[i1]; var c2 = s.Corners[i2];
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                float fx = x + 0.5f, fy = y + 0.5f, u = ((bx - fx) * (cy - fy) - (by - fy) * (cx - fx)) * area, v = ((cx - fx) * (ay - fy) - (cy - fy) * (ax - fx)) * area, w = 1 - u - v; if (u < -1e-4f || v < -1e-4f || w < -1e-4f) continue; float d = u * a.z + v * b.z + w * c.z; int i = y * n + x; if (d >= z[i]) continue;
                z[i] = d; at[i] = a * u + b * v + c * w; var o = q[i0] * u + q[i1] * v + q[i2] * w; if (o.z > 0.02f) o = -o; normal[i] = Statue.Unit(o, view); slot[i] = c0.Slot; open[i] = (c0.Open * u + c1.Open * v + c2.Open * w) / 255f; edge[i] = (c0.Edge * u + c1.Edge * v + c2.Edge * w) / 255f - 0.5f; shade[i] = (c0.Shade * u + c1.Shade * v + c2.Shade * w) / 255f;
            }
        }

        // ---- light

        private static float Lin(float c) => c * (c * (c * 0.305306f + 0.682171f) + 0.012523f);
        private static float Film(float q) { q *= 0.95f; q = q * (2.51f * q + 0.03f) / (q * (2.43f * q + 0.59f) + 0.14f); return (float)Math.Pow(q < 0 ? 0 : q > 1 ? 1 : q, 1 / 2.2); }
        private static float Hash(int x, int y, int w) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + w * 2147483647 + 1274126177); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 0xFFFF) / 65535f; } }
        private static float Noise(float x, float y, float w)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(y), k = (int)Math.Floor(w); x -= i; y -= j; w -= k; x = x * x * (3 - 2 * x); y = y * y * (3 - 2 * y); w = w * w * (3 - 2 * w); float L(float a, float b, float t) => a + (b - a) * t;
            return L(L(L(Hash(i, j, k), Hash(i + 1, j, k), x), L(Hash(i, j + 1, k), Hash(i + 1, j + 1, k), x), y), L(L(Hash(i, j, k + 1), Hash(i + 1, j, k + 1), x), L(Hash(i, j + 1, k + 1), Hash(i + 1, j + 1, k + 1), x), y), w);
        }

        /// <summary>What stands round the thing for metal and glass to mirror: a large lamp's screen at the upper left, a tall narrow one at the right, a dark horizon between a cool ceiling and a warm floor.</summary>
        private static Vector3 Around(Vector3 d, float rough)
        {
            float t = Mathf.Clamp01(d.y * 0.5f + 0.5f), band = d.y + 0.10f; var c = Vector3.Lerp(new Vector3(0.16f, 0.120f, 0.090f), new Vector3(0.34f, 0.43f, 0.60f), t * t * (3 - 2 * t)); c *= 1 - 0.72f * (1 - rough) * (float)Math.Exp(-band * band * 14);
            float soft = 0.035f + rough * 0.45f, k = Vector3.Dot(d, key), lamp = Mathf.Clamp01((k - (0.80f - soft)) / (2 * soft)); lamp = lamp * lamp * (3 - 2 * lamp); c += new Vector3(2.4f, 2.2f, 1.85f) * (lamp * Mathf.Lerp(1, 0.26f, rough));
            float s = Mathf.Clamp01((0.20f + soft - Math.Abs(d.x - 0.80f)) / (2 * soft)) * Mathf.Clamp01((0.62f + soft - Math.Abs(d.y)) / (2 * soft)) * (d.z < 0.55f ? 1 : 0); return c + new Vector3(0.75f, 1.05f, 1.5f) * (s * Mathf.Lerp(1, 0.4f, rough));
        }

        private float Lit(Vector3 p, Vector3 o, Vector3 across, Vector3 up)
        {
            p += o * 0.022f; float x = (Vector3.Dot(p, across) / 1.5f * 0.5f + 0.5f) * Map, y = (Vector3.Dot(p, up) / 1.5f * 0.5f + 0.5f) * Map, d = -Vector3.Dot(p, key) - 0.012f, sum = 0; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { int a = (int)(x + i * 1.3f), b = (int)(y + j * 1.3f); if (a < 0 || b < 0 || a >= Map || b >= Map || map[b * Map + a] >= d) sum++; } return sum / 25;
        }

        // how much is hidden from the sky by what stands near on the picture
        private float Corner(int x, int y)
        {
            int i = y * n + x; float me = z[i], hid = 0; var o = normal[i]; for (int r = 0; r < 2; r++) { float reach = n * (r == 0 ? 0.022f : 0.055f), deep = reach * 2 / n; for (int k = 0; k < 8; k++) { float a = (k + 0.5f * r) * 0.7853982f, dx = (float)Math.Cos(a) * reach, dy = (float)Math.Sin(a) * reach; int u = (int)(x + dx), v = (int)(y + dy); if (u < 0 || v < 0 || u >= n || v >= n) continue; int j = v * n + u; if (slot[j] < 0) continue; var to = at[j] - at[i]; float l = to.magnitude; if (l < 1e-5f || l > deep * 2.6f) continue; float up = Vector3.Dot(to, o) / l; if (up > 0.12f) hid += (up - 0.12f) * (1 - l / (deep * 2.6f)) * (r == 0 ? 1.1f : 1.3f); } } return Mathf.Clamp01(1 - hid * 0.17f);
        }

        private Color32[] Finish(Slot[] slots, Color32[] colors, Vector3 across, Vector3 up, int size, float grain)
        {
            var lin = new Vector3[colors.Length]; for (int i = 0; i < lin.Length; i++) lin[i] = new Vector3(Lin(colors[i].r / 255f), Lin(colors[i].g / 255f), Lin(colors[i].b / 255f)); bool shines = false;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                int i = y * n + x; glow[i] = light[i] = Vector3.zero; if (slot[i] < 0) continue; var s = slots[slot[i]]; var c = own != null ? own[i] : lin[slot[i]]; var o = normal[i]; var p = at[i]; float ao = Corner(x, y) * (0.35f + 0.65f * open[i]), e = edge[i], worn = Math.Max(0, e) * 2, hollow = Math.Max(0, -e) * 2, sun = Lit(p, o, across, up); c *= shade[i];
                Paint(s, ref c, ref o, p, ao, worn, hollow, out float rough, out float metal, out float sheen, out float through, out Vector3 emit); float nl = Vector3.Dot(o, key), wrap = 0.12f + 0.5f * through, day = Math.Max(0, (nl + wrap) / (1 + wrap)) * Mathf.Lerp(sun, 1, through * 0.4f), ns = Math.Max(0, Vector3.Dot(o, side)), nv = Math.Max(0.02f, -o.z);
                var sky = Vector3.Lerp(new Vector3(0.10f, 0.080f, 0.066f), new Vector3(0.25f, 0.31f, 0.42f), o.y * 0.5f + 0.5f); var f0 = Vector3.Lerp(Vector3.one * 0.045f, c, metal); var body = c * (1 - metal);
                var h = (key - Vector3.forward).normalized; float nh = Math.Max(0, Vector3.Dot(o, h)), a2 = rough * rough; a2 *= a2; float dd = nh * nh * (a2 - 1) + 1, spec = Math.Min(9, a2 / (dd * dd) * 0.22f) * Math.Max(0, nl) * sun; float rim = (float)Math.Pow(1 - nv, 5);
                var sum = Vector3.Scale(body, keyColor * day + sideColor * ns + sky * ao); sum += Vector3.Scale(f0, keyColor) * spec; var r = view + o * (2 * nv); var mirror = Around(r, rough); float gloss = metal > 0.3f ? 1 : (1 - rough) * 0.9f; var fr = f0 + (Vector3.one * Math.Max(1 - rough, 0.05f) - f0) * rim * (metal > 0.3f ? 1 : 0.8f); sum += Vector3.Scale(mirror, fr) * (gloss * ao * Mathf.Lerp(0.55f, 1, sun)); sum += Vector3.Scale(c + Vector3.one * 0.05f, sideColor) * (sheen * (float)Math.Pow(1 - nv, 2.5) * ao * 1.4f);
                if (s.Stuff == Stuff.Crystal) sum = Crystal(c, o, r, nv, rim, spec, day, ao, s.Glow, p, ref emit); sum += emit; if (emit.x + emit.y + emit.z > 0.3f) { glow[i] = emit; shines = true; }
                // the light on the rim that lifts a thing off its ground
                float back = Mathf.Clamp01(1 - nv * 1.7f); sum += Vector3.Scale(c * 0.6f + Vector3.one * 0.10f, sideColor) * (back * back * Mathf.Clamp01(o.x * 0.9f + 0.35f) * 1.1f * ao); light[i] = sum;
            }
            return Down(size, shines);
        }

        private static Vector3 Crystal(Vector3 c, Vector3 o, Vector3 r, float nv, float rim, float spec, float day, float ao, float lit, Vector3 p, ref Vector3 emit)
        {
            // light goes in, is bent and comes out again coloured on the other side
            var bent = Statue.Unit(new Vector3(-o.x * 0.55f, -o.y * 0.55f, 1), Vector3.forward); float inside = 0.30f + 1.25f * (float)Math.Pow(Mathf.Clamp01(-Vector3.Dot(bent, key) * 0.9f + 0.22f - o.y * 0.35f), 1.6), vein = Noise(p.x * 7 + o.x * 2, p.y * 7 + o.y * 2, p.z * 7); var deep = new Vector3(c.x * (0.35f + c.x), c.y * (0.35f + c.y), c.z * (0.35f + c.z));
            var sum = Vector3.Lerp(deep, c, 0.55f) * ((0.40f + inside * 1.25f) * (0.75f + 0.5f * vein) * (0.45f + 0.55f * ao)) + c * (day * 0.55f); sum += Around(r, 0.04f) * (0.06f + 0.75f * rim) + Vector3.one * (spec * 0.07f); if (lit > 0) emit += Vector3.Lerp(c, Vector3.one * Math.Max(c.x, Math.Max(c.y, c.z)), 0.12f * nv) * (Math.Min(lit, 1.6f) * 0.55f * (0.4f + 0.6f * nv)); return sum;
        }

        private static void Paint(in Slot s, ref Vector3 c, ref Vector3 o, Vector3 p, float ao, float worn, float hollow, out float rough, out float metal, out float sheen, out float through, out Vector3 emit)
        {
            rough = 0.8f; metal = sheen = through = 0; emit = Vector3.zero; float size = s.Size <= 0 ? 1 : s.Size;
            Vector3 q = p; Vector3 Rough(Vector3 at0, float k, float much, Vector3 way) { float x = at0.x * k * way.x, y = at0.y * k * way.y, w = at0.z * k * way.z, a = Noise(x, y, w); return new Vector3(Noise(x + 0.4f, y, w) - a, Noise(x, y + 0.4f, w) - a, 0) * much; }
            float broad = Noise(p.x * 3 + 7, p.y * 3, p.z * 3), fine = Noise(p.x * 14, p.y * 14 + 3, p.z * 14);
            switch (s.Stuff)
            {
                case Stuff.Cloth: o += Rough(q, 9, 0.22f, Vector3.one); c *= (0.80f + 0.22f * broad + 0.14f * fine) * (1 - 0.35f * hollow); c += c * (worn * 0.35f); rough = 0.86f; sheen = 0.30f; through = 0.18f; break;
                case Stuff.Leather: o += Rough(q, 22, 0.30f, Vector3.one); c *= (0.72f + 0.30f * broad + 0.24f * fine) * (1 - 0.5f * hollow); c = Vector3.Lerp(c, c * 1.9f + Vector3.one * 0.012f, worn * 0.7f); rough = 0.44f; break;
                case Stuff.Steel: { float top = Math.Max(c.x, Math.Max(c.y, c.z)), low = Math.Min(c.x, Math.Min(c.y, c.z)), grey = top > 0 ? low / top : 1; c = c * (1.05f + 1.5f * (1 - grey) * (1 - 0.6f * top)) + Vector3.one * ((0.030f + 0.07f * (0.3f + top)) * grey * grey); o += Rough(q, 40, 0.05f, new Vector3(0.2f, 1, 1)); c *= (0.80f + 0.25f * broad) * (1 - 0.6f * hollow); c = Vector3.Lerp(c, c * 1.5f + Vector3.one * 0.05f, worn); rough = 0.24f + 0.10f * fine; metal = Mathf.Lerp(0.42f, 0.90f, grey * grey); break; }
                case Stuff.Gold: { float top = Math.Max(c.x, Math.Max(c.y, c.z)); c = Vector3.Lerp(c, new Vector3(1.0f, 0.56f, 0.13f) * (0.30f + 0.60f * top), 0.58f); c *= (0.82f + 0.22f * broad) * (1 - 0.55f * hollow); c = Vector3.Lerp(c, c * 1.4f, worn); rough = 0.20f + 0.10f * fine; metal = 0.97f; break; }
                case Stuff.Crystal: rough = 0.05f; break;
                case Stuff.Glow: emit = c * (1.1f + s.Glow); c *= 0.2f; break;
                case Stuff.Flame: emit = Vector3.Lerp(c, new Vector3(1, 0.8f, 0.4f), 0.4f) * 2.2f; c *= 0.1f; break;
                case Stuff.Wood: { float ring = Noise(p.x * 26 + broad * 5, p.y * 3.4f, p.z * 26); o += Rough(q, 20, 0.30f, new Vector3(1, 0.15f, 1)); c *= (0.55f + 0.75f * ring) * (1 - 0.5f * hollow); c += c * worn * 0.7f; rough = 0.52f; break; }
                case Stuff.Bone: o += Rough(q, 13, 0.18f, Vector3.one); c *= 0.80f + 0.28f * broad; c = Vector3.Lerp(c, new Vector3(c.x * 0.42f, c.y * 0.30f, c.z * 0.18f), Mathf.Clamp01(hollow * 1.3f + (1 - ao) * 0.8f)); rough = 0.42f; through = 0.2f; break;
                case Stuff.Stone: o += Rough(q, 11, 0.55f, Vector3.one) + Rough(q, 27, 0.25f, Vector3.one); c *= (0.60f + 0.5f * broad + 0.25f * fine) * (1 - 0.5f * hollow); c += c * worn * 0.6f; rough = 0.72f; break;
                case Stuff.Fur: case Stuff.Hair: o += Rough(q, 24, 0.9f, new Vector3(1, 0.3f, 1)); c *= 0.55f + 0.75f * Noise(p.x * 24, p.y * 7, p.z * 24); rough = 0.75f; sheen = 0.5f; through = 0.15f; break;
                case Stuff.Scale: { float u = p.x * 9 / size, v = p.y * 9 / size, row = (float)Math.Floor(v); u += ((int)row & 1) * 0.5f; float a = u - (float)Math.Floor(u) - 0.5f, b = v - row, d = (float)Math.Sqrt(a * a * 1.6f + (1 - b) * (1 - b) * 0.7f); o += new Vector3(a * 0.9f, (b - 0.6f) * 0.7f, 0); c *= (0.55f + 0.65f * Mathf.Clamp01(1.25f - d * 1.2f)) * (0.85f + 0.25f * broad); rough = 0.30f; break; }
                case Stuff.Feather: { float r = Noise(p.x * 30 + p.y * 14, p.y * 5, p.z * 9); c *= 0.7f + 0.5f * r; rough = 0.6f; sheen = 0.4f; through = 0.3f; break; }
                case Stuff.Slime: case Stuff.Eye: rough = 0.10f; through = 0.55f; break;
                case Stuff.Skin: case Stuff.Flesh: rough = 0.5f; through = 0.45f; c *= 0.9f + 0.15f * broad; break;
                case Stuff.Leaf: rough = 0.5f; through = 0.5f; c *= 0.7f + 0.5f * fine; break;
                case Stuff.Chitin: rough = 0.22f; metal = 0.1f; c *= 0.7f + 0.5f * broad; break;
            }
            if (s.Glow > 0 && s.Stuff != Stuff.Crystal && s.Stuff != Stuff.Glow) emit += c * s.Glow; o = Statue.Unit(o, view); if (o.z > -0.01f) { o.z = -0.01f; o = Statue.Unit(o, view); }
        }

        // ---- to pixels: film, a thin dark line round it, a glow round what shines

        private Color32[] Down(int size, bool shines)
        {
            var o = new Color32[size * size]; var a = new float[size * size]; var c = new Vector3[size * size]; var halo = shines ? new Vector3[size * size] : null;
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                Vector3 sum = Vector3.zero, g = Vector3.zero; int hit = 0; for (int j = 0; j < Fine; j++) for (int i = 0; i < Fine; i++) { int k = (y * Fine + j) * n + x * Fine + i; if (slot[k] < 0) continue; hit++; var l = light[k]; sum += new Vector3(Film(l.x), Film(l.y), Film(l.z)); g += glow[k]; } int q = y * size + x; a[q] = hit / (float)(Fine * Fine); if (hit > 0) c[q] = sum / hit; if (shines) halo[q] = g / (Fine * Fine);
            }
            // a touch of sharpness inside, as the eye wants it at this size
            var sharp = new Vector3[c.Length]; for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { int q = y * size + x; if (a[q] < 0.99f || x == 0 || y == 0 || x == size - 1 || y == size - 1) { sharp[q] = c[q]; continue; } Vector3 near = Vector3.zero; float w = 0; foreach (int d in new[] { -1, 1, -size, size }) { near += c[q + d] * a[q + d]; w += a[q + d]; } sharp[q] = w > 0 ? c[q] + (c[q] - near / w) * 0.45f : c[q]; }
            float line = size / 128f * 1.7f, reach = size / 128f * 6; var rim = Blur(a, size, line * 0.62f); var soft = Blur(a, size, reach * 0.5f); Vector3[] near2 = null; if (shines) { near2 = Blur(halo, size, size * 0.030f); var wide = Blur(halo, size, size * 0.075f); for (int i = 0; i < near2.Length; i++) near2[i] = near2[i] * 0.55f + wide[i] * 0.75f; }
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                int q = y * size + x; int above = Math.Max(0, y - (int)(size / 128f * 3)) * size + x; float cover = a[q], dark2 = Math.Max(Mathf.Clamp01(rim[q] * 2.6f) * 0.80f, soft[above] * 0.50f) * (1 - cover), all = cover + dark2; var ink = sharp[q] * cover; if (shines) { var g = near2[q]; g = new Vector3(Film(g.x * 0.9f), Film(g.y * 0.9f), Film(g.z * 0.9f)); float much = Mathf.Clamp01(Math.Max(g.x, Math.Max(g.y, g.z)) * 0.8f); ink = Vector3.one - Vector3.Scale(Vector3.one - ink, Vector3.one - g * (cover > 0 ? 0.30f * cover + 0.8f * (1 - cover) : 0.8f)); all = Math.Max(all, all + much * 0.75f * (1 - all)); }
                if (all <= 0.004f) continue; ink /= all; o[q] = new Color32((byte)(Mathf.Clamp01(ink.x) * 255 + 0.5f), (byte)(Mathf.Clamp01(ink.y) * 255 + 0.5f), (byte)(Mathf.Clamp01(ink.z) * 255 + 0.5f), (byte)(Mathf.Clamp01(all) * 255 + 0.5f));
            }
            // colours run on under the clear edge, so that smaller versions of the picture get no dark fringe of their own
            return o;
        }
        private static float[] Bell(float s) { int r = Math.Max(1, (int)Math.Ceiling(s * 2.6f)); var k = new float[2 * r + 1]; float all = 0; for (int i = -r; i <= r; i++) all += k[i + r] = (float)Math.Exp(-i * i / (2 * s * s)); for (int i = 0; i < k.Length; i++) k[i] /= all; return k; }
        internal static float[] Blur(float[] a, int w, float s) { var k = Bell(s); int r = k.Length / 2, h = a.Length / w; var t = new float[a.Length]; var o = new float[a.Length]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { float v = 0; for (int i = Math.Max(-r, -x); i <= r && x + i < w; i++) v += a[y * w + x + i] * k[i + r]; t[y * w + x] = v; } for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { float v = 0; for (int i = Math.Max(-r, -y); i <= r && y + i < h; i++) v += t[(y + i) * w + x] * k[i + r]; o[y * w + x] = v; } return o; }
        private static Vector3[] Blur(Vector3[] a, int w, float s) { var x = new float[a.Length]; var y = new float[a.Length]; var z = new float[a.Length]; for (int i = 0; i < a.Length; i++) { x[i] = a[i].x; y[i] = a[i].y; z[i] = a[i].z; } x = Blur(x, w, s); y = Blur(y, w, s); z = Blur(z, w, s); var o = new Vector3[a.Length]; for (int i = 0; i < a.Length; i++) o[i] = new Vector3(x[i], y[i], z[i]); return o; }
    }
}
