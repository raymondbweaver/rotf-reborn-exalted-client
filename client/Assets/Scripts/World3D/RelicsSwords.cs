using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The swordsmith's own tools: outlines written as text, blades with real sections, turned pieces, jewels in settings, runes. The swords themselves: RelicsSwords*.cs. Everything here starts with Sw.
    // An outline is a row of places "z,y" in thousandths of a tile (z toward the edge, y toward the tip); a place with ~ before it is passed in a curve, the others are corners.
    public static partial class Sculptor
    {
        private static List<(Vector2 at, bool soft)> SwPlaces(string s) { var l = new List<(Vector2, bool)>(); foreach (string w in s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { bool soft = w[0] == '~'; var p = (soft ? w.Substring(1) : w).Split(','); l.Add((new Vector2(float.Parse(p[0], CultureInfo.InvariantCulture), float.Parse(p[1], CultureInfo.InvariantCulture)) * 0.001f, soft)); } return l; }
        /// <summary>The points along an outline; soft: which of them have no edge.</summary>
        private static Vector2[] SwPath(string s, int fine, bool closed, out bool[] soft)
        {
            var p = SwPlaces(s); int n = p.Count; var o = new List<Vector2>(); var q = new List<bool>(); for (int i = 0; i < (closed ? n : n - 1); i++)
            {
                var a = p[i]; var b = p[(i + 1) % n]; o.Add(a.at); q.Add(a.soft); if (!a.soft && !b.soft) continue; var before = p[(i + n - 1) % n].at; var after = p[(i + 2) % n].at; if (!closed && i == 0) before = a.at; if (!closed && i == n - 2) after = b.at;
                Vector2 way = b.at - a.at, ma = (b.at - before) * 0.5f, mb = (after - a.at) * 0.5f; if (!a.soft && !b.soft) { ma = way; mb = way; } else if (!a.soft) ma = way * 1.5f - mb * 0.5f; else if (!b.soft) mb = way * 1.5f - ma * 0.5f;
                for (int k = 1; k < fine; k++) { float t = k / (float)fine, t2 = t * t, t3 = t2 * t; o.Add(a.at * (2 * t3 - 3 * t2 + 1) + ma * (t3 - 2 * t2 + t) + b.at * (-2 * t3 + 3 * t2) + mb * (t3 - t2)); q.Add(true); }
            }
            if (!closed) { o.Add(p[n - 1].at); q.Add(p[n - 1].soft); } soft = q.ToArray(); return o.ToArray();
        }
        /// <summary>A measure along a way: "t,size ..." in thousandths, 0 to 1000.</summary>
        private static Func<float, float> SwAlong(string s) { var p = SwPath(s, 8, false, out _); return t => { if (t <= p[0].x) return p[0].y; for (int i = 1; i < p.Length; i++) if (t <= p[i].x) { float d = p[i].x - p[i - 1].x; return d < 1e-6f ? p[i].y : Mathf.Lerp(p[i - 1].y, p[i].y, (t - p[i - 1].x) / d); } return p[p.Length - 1].y; }; }
        /// <summary>One half of an outline, and its mirror image: what stands at the front stands at the back too.</summary>
        private static string SwBoth(string half) { var w = half.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); var o = new List<string>(w); for (int i = w.Length - 1; i >= 0; i--) { bool soft = w[i][0] == '~'; var p = (soft ? w[i].Substring(1) : w[i]).Split(','); if (p[0] == "0") continue; o.Add((soft ? "~" : "") + (p[0][0] == '-' ? p[0].Substring(1) : "-" + p[0]) + "," + p[1]); } return string.Join(" ", o); }
        /// <summary>A soft way through some places.</summary>
        private static List<Vector3> SwWay(Forge g, int n, params Vector3[] p) => Curve(g.N(n), t => { float x = t * (p.Length - 1); int i = Math.Min(p.Length - 2, (int)x); x -= i; Vector3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)]; return (b * 2 + (c - a) * x + (a * 2 - b * 5 + c * 4 - d) * (x * x) + (b * 3 - a - c * 3 + d) * (x * x * x)) * 0.5f; });

        /// <summary>A blade's flats, watered; and its ground edge, polished. A shade darker than named, so that light has something to play on.</summary>
        private static int SwSteel(Forge g, int rgb, float light = 1, float glow = 0) => g.Mat(Stuff.Steel, rgb, light * 0.66f, glow, 3); private static int SwGround(Forge g, int rgb, float light = 1, float glow = 0) => g.Mat(Stuff.Steel, rgb, light * 0.80f, glow, 4);

        // ---- corners straight into the model; a triangle turns itself the way its normals look
        private static int SwCorner(Forge g, int slot, Vector3 at, Vector3 normal, byte edge, byte shade = 255) { g.S.Corners.Add(new Corner { At = at, Normal = Statue.Unit(normal, Vector3.up), Slot = (byte)slot, Open = 255, Edge = edge, Shade = shade, B0 = (byte)g.Bone, W0 = 255 }); return g.S.Corners.Count - 1; }
        private static void SwTri(Forge g, int a, int b, int c) { var l = g.S.Corners; var n = Vector3.Cross(l[b].At - l[a].At, l[c].At - l[a].At); if (n.sqrMagnitude < 1e-22f) return; bool right = Vector3.Dot(n, l[a].Normal + l[b].Normal + l[c].Normal) >= 0; g.S.Index.Add(a); g.S.Index.Add(right ? b : c); g.S.Index.Add(right ? c : b); }
        private static void SwQuad(Forge g, int a, int b, int c, int d) { SwTri(g, a, b, c); SwTri(g, a, c, d); }
        /// <summary>One flat facet through its corners in order, looking away from inside.</summary>
        private static void SwFacet(Forge g, int slot, Vector3 inside, byte edge, params Vector3[] p) { var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]); if (n.sqrMagnitude < 1e-22f && p.Length > 3) n = Vector3.Cross(p[2] - p[0], p[3] - p[0]); if (Vector3.Dot(n, (p[0] + p[1] + p[2]) / 3 - inside) < 0) n = -n; int f = 0; for (int i = 0; i < p.Length; i++) { int k = SwCorner(g, slot, p[i], n, edge); if (i == 0) f = k; } for (int i = 2; i < p.Length; i++) SwTri(g, f, f + i - 1, f + i); }

        // ---- a piece cut out of plate, of any outline, with a ground edge all round
        private static List<int> SwEars(Vector2[] p)
        {
            var o = new List<int>(); var l = new List<int>(); for (int i = 0; i < p.Length; i++) l.Add(i); float X(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); int guard = p.Length * p.Length;
            while (l.Count > 3 && guard-- > 0) { bool cut = false; int best = -1; float most = -1; for (int i = 0; i < l.Count; i++) { int a = l[(i + l.Count - 1) % l.Count], b = l[i], c = l[(i + 1) % l.Count]; if (X(p[a], p[b], p[c]) <= 1e-12f) continue; bool free = true; foreach (int k in l) if (k != a && k != b && k != c && X(p[a], p[b], p[k]) >= 0 && X(p[b], p[c], p[k]) >= 0 && X(p[c], p[a], p[k]) >= 0) { free = false; break; } if (!free) continue; float area = X(p[a], p[b], p[c]), round = area / ((p[a] - p[b]).sqrMagnitude + (p[b] - p[c]).sqrMagnitude + (p[c] - p[a]).sqrMagnitude + 1e-12f); if (round > most) { most = round; best = i; } cut = true; } if (!cut) { best = 0; float flat = 1e9f; for (int i = 0; i < l.Count; i++) { float x = Math.Abs(X(p[l[(i + l.Count - 1) % l.Count]], p[l[i]], p[l[(i + 1) % l.Count]])); if (x < flat) { flat = x; best = i; } } l.RemoveAt(best); continue; } o.Add(l[(best + l.Count - 1) % l.Count]); o.Add(l[best]); o.Add(l[(best + 1) % l.Count]); l.RemoveAt(best); }
            if (l.Count == 3) o.AddRange(l); return o;
        }
        /// <summary>A plate of any outline standing in the blade's plane. thick: half of it; bevel: how far the ground edge reaches in; rim: half of what is left at the very edge; at: puts its places elsewhere (x: its thickness); full: how thick at each place, as a part.</summary>
        private static void SwPlate(Forge g, int flat, int edge, string outline, float thick, float bevel, float rim = 0.0005f, Func<Vector3, Vector3> at = null, Func<Vector2, float> full = null, int fine = 7, byte lit = 176)
        {
            var p = SwPath(outline, Math.Max(2, g.C > 1.5f ? fine / 2 : fine), true, out var soft); int n = p.Length; float area = 0; for (int i = 0; i < n; i++) { var a = p[i]; var b = p[(i + 1) % n]; area += a.x * b.y - a.y * b.x; } if (area < 0) { Array.Reverse(p); Array.Reverse(soft); }
            var q = new Vector2[n]; var side = new Vector2[n]; for (int i = 0; i < n; i++) { var w = p[(i + 1) % n] - p[i]; side[i] = new Vector2(w.y, -w.x).normalized; } for (int i = 0; i < n; i++) { Vector2 a = side[(i + n - 1) % n], b = side[i], m = a + b; float l = m.magnitude; m = l < 1e-4f ? b : m / l; float c = Math.Max(0.42f, Vector2.Dot(m, b)), room = Math.Min((p[i] - p[(i + n - 1) % n]).magnitude, (p[(i + 1) % n] - p[i]).magnitude); bool inner = a.x * b.y - a.y * b.x < -0.05f; float across = 1; for (int k = 0; k < n; k++) { if (k == i || k == (i + n - 1) % n) continue; Vector2 u = p[k] - p[i], w = p[(k + 1) % n] - p[k]; float d = m.x * -w.y + m.y * w.x; if (Math.Abs(d) < 1e-9f) continue; float far = -(u.x * -w.y + u.y * w.x) / d, on = -(m.x * u.y - m.y * u.x) / (m.x * w.y - m.y * w.x); if (far > 1e-5f && on >= -0.01f && on <= 1.01f) across = Math.Min(across, far); } q[i] = p[i] - m * Math.Min(across * 0.47f, Math.Min(bevel / c, inner ? bevel : soft[i] ? bevel * 1.05f : Math.Max(bevel, room * 0.8f))); }
            Vector3 P(Vector2 v, float x) { var o = V(x, v.y, v.x); return at == null ? o : at(o); } float T(Vector2 v) => thick * (full == null ? 1 : full(v)); var ears = SwEars(p); foreach (float m in new[] { -1f, 1 })
            {
                // the face
                int f = g.S.Corners.Count; var look = at == null ? V(m, 0, 0) : Vector3.zero; for (int i = 0; i < n; i++) SwCorner(g, flat, P(q[i], m * T(q[i])), at == null ? look : P(q[i], m * 0.01f) - P(q[i], 0), 130); for (int i = 0; i + 2 < ears.Count; i += 3) SwTri(g, f + ears[i], f + ears[i + 1], f + ears[i + 2]);
                // the ground edge
                for (int i = 0; i < n; i++) { int j = (i + 1) % n; Vector2 Way(int k, int s0) => soft[k] ? (side[(k + n - 1) % n] + side[k]).normalized : side[s0]; float deep = Math.Max(1e-4f, bevel), up = Math.Max(1e-5f, T(q[i]) - rim); Vector3 N(Vector2 w, Vector2 v) { var o = V(m * deep, w.y * up, w.x * up); return at == null ? o : at(V(0, v.y, v.x) + o * 0.1f) - at(V(0, v.y, v.x)); } Vector2 wa = Way(i, i), wb = Way(j, i); int a = SwCorner(g, edge, P(p[i], m * rim), N(wa, p[i]), lit), b = SwCorner(g, edge, P(p[j], m * rim), N(wb, p[j]), lit), c = SwCorner(g, edge, P(q[j], m * T(q[j])), N(wb, q[j]), 150), d = SwCorner(g, edge, P(q[i], m * T(q[i])), N(wa, q[i]), 150); SwQuad(g, a, b, c, d); }
            }
            if (rim > 0.0003f) for (int i = 0; i < n; i++) { int j = (i + 1) % n; Vector3 N(Vector2 v) => P(v + side[i] * 0.01f, 0) - P(v, 0); int a = SwCorner(g, edge, P(p[i], -rim), N(p[i]), lit), b = SwCorner(g, edge, P(p[j], -rim), N(p[j]), lit), c = SwCorner(g, edge, P(p[j], rim), N(p[j]), lit), d = SwCorner(g, edge, P(p[i], rim), N(p[i]), lit); SwQuad(g, a, b, c, d); }
        }

        // ---- blades with sections. A section is half a cut through the blade, from the edge (1) to the back (-1), and what its faces are: e edge, f flat, g groove, b back
        private static readonly Dictionary<string, (Vector2[] at, string faces)> swCuts = new Dictionary<string, (Vector2[], string)>
        {
            ["ridge"] = (SwCut("1,0 .80,.30 0,1 -.80,.30 -1,0"), "effe"), ["fuller"] = (SwCut("1,0 .66,.72 .30,1 .19,.42 -.19,.42 -.30,1 -.66,.72 -1,0"), "efgggfe"), ["wide"] = (SwCut("1,0 .72,.80 .54,1 .46,.40 -.46,.40 -.54,1 -.72,.80 -1,0"), "efgggfe"), ["twin"] = (SwCut("1,0 .70,.74 .52,.95 .43,.45 .20,.45 .11,1 -.11,1 -.20,.45 -.43,.45 -.52,.95 -.70,.74 -1,0"), "efgggfgggfe"), ["hollow"] = (SwCut("1,0 .84,.13 .60,.30 .32,.58 .10,1 -.10,1 -.32,.58 -.60,.30 -.84,.13 -1,0"), "efffffffe"),
            ["single"] = (SwCut("1,0 .60,.62 .20,.92 -.82,1 -1,.70"), "effb"), ["back"] = (SwCut("1,0 .58,.66 .05,1 -.36,1 -.44,.45 -.70,.45 -.78,1 -1,.82"), "effgggb"), ["slab"] = (SwCut("1,0 .88,.72 .78,1 -.78,1 -.88,.72 -1,0"), "eefee"), ["lens"] = (SwCut("1,0 .86,.42 .55,.80 0,1 -.55,.80 -.86,.42 -1,0"), "effffe"), ["glass"] = (SwCut("1,0 .52,.86 -.18,1 -.72,.60 -1,0"), "efge"), ["step"] = (SwCut("1,0 .74,.34 .70,.66 .34,.74 .28,1 -.28,1 -.34,.74 -.70,.66 -.74,.34 -1,0"), "effgfgffe"),
        };
        private static Vector2[] SwCut(string s) { var w = s.Split(' '); var o = new Vector2[w.Length]; for (int i = 0; i < o.Length; i++) { var p = w[i].Split(','); o[i] = new Vector2(float.Parse(p[0], CultureInfo.InvariantCulture), float.Parse(p[1], CultureInfo.InvariantCulture)); } return o; }
        internal struct SwMetal { public int Edge, Flat, Groove, Back; public SwMetal(int edge, int flat, int groove = -1, int back = -1) { Edge = edge; Flat = flat; Groove = groove < 0 ? flat : groove; Back = back < 0 ? flat : back; } }
        /// <summary>A blade along any way, with a section from swCuts; front, back, thick: how far it reaches at each part of the way; turn: twisted round itself, in radians.</summary>
        private static void SwBlade(Forge g, SwMetal m, string cut, Func<float, Vector3> way, Func<float, float> front, Func<float, float> back, Func<float, float> thick, int n = 40, Func<float, float> turn = null, byte lit = 172)
        {
            var (half, faces) = swCuts[cut]; int h = half.Length; bool spine = half[h - 1].y > 0.01f; n = g.N(n); var o = new List<Vector2>(half); for (int i = spine ? h - 1 : h - 2; i > 0; i--) o.Add(new Vector2(half[i].x, -half[i].y)); int k = o.Count; var kind = new char[k]; for (int i = 0; i < k; i++) kind[i] = i < h - 1 ? faces[i] : spine && i == h - 1 ? 'b' : faces[k - 1 - i];
            var at = new Vector3[n + 1, k]; for (int i = 0; i <= n; i++) { float t = i / (float)n; Vector3 c = way(t), d = Statue.Unit(way(Math.Min(1, t + 0.012f)) - way(Math.Max(0, t - 0.012f)), Vector3.up), across = Statue.Unit(Vector3.Cross(Vector3.right, d), Vector3.forward), x = Vector3.right; if (turn != null) { float a = turn(t), ca = Cs(a), sa = Sn(a); var u = across * ca + x * sa; x = x * ca - across * sa; across = u; } float f = Math.Max(0.0004f, front(t)), b = Math.Max(0.0004f, back(t)), th = Math.Max(0.0003f, thick(t)); for (int j = 0; j < k; j++) at[i, j] = c + across * (o[j].x > 0 ? o[j].x * f : o[j].x * b) + x * (o[j].y * th); }
            for (int j = 0; j < k; j++)
            {
                int l = (j + 1) % k, slot = kind[j] == 'e' ? m.Edge : kind[j] == 'g' ? m.Groove : kind[j] == 'b' ? m.Back : m.Flat; byte e = kind[j] == 'e' ? lit : kind[j] == 'g' ? (byte)96 : (byte)140; int f = g.S.Corners.Count; for (int i = 0; i <= n; i++) { Vector3 along = at[Math.Min(n, i + 1), j] - at[Math.Max(0, i - 1), j] + at[Math.Min(n, i + 1), l] - at[Math.Max(0, i - 1), l], over = at[i, l] - at[i, j]; if (over.sqrMagnitude < 1e-12f) over = at[Math.Max(0, i - 1), l] - at[Math.Max(0, i - 1), j]; var normal = Vector3.Cross(over, along); SwCorner(g, slot, at[i, j], normal, e); SwCorner(g, slot, at[i, l], normal, e); }
                for (int i = 0; i < n; i++) SwQuad(g, f + i * 2, f + i * 2 + 1, f + i * 2 + 3, f + i * 2 + 2);
            }
            foreach (int i in new[] { 0, n }) { var d = i == 0 ? way(0) - way(0.02f) : way(1) - way(0.98f); if ((at[i, 0] - at[i, k / 2]).magnitude < 0.0025f) continue; int f = SwCorner(g, m.Flat, way(i / (float)n), d, 128); for (int j = 0; j < k; j++) SwCorner(g, m.Flat, at[i, j], d, 128); for (int j = 0; j < k; j++) SwTri(g, f, f + 1 + j, f + 1 + (j + 1) % k); }
        }
        private static Func<float, Vector3> SwUp(float y0, float y1, float lean = 0, float bow = 0) => t => V(0, Mathf.Lerp(y0, y1, t), lean * t * t + bow * Sn(t * 3.1416f)); private static Func<float, float> SwAll(float x) => t => x;

        // ---- turned on the lathe: "radius,height ..." round an axis
        private static void SwTurned(Forge g, int slot, string profile, Vector3 at = default, Vector3? axis = null, int sides = 20, float flat = 1, Func<float, float> lobes = null, bool cut = false, int fine = 5)
        {
            var p = SwPath(profile, Math.Max(2, g.C > 1.5f ? fine / 2 : fine), false, out var soft); int n = p.Length, m = Math.Max(cut ? 4 : 6, cut ? sides : (int)(sides / g.C)); var t0 = axis == null ? Turn.None : Turn.Along(axis.Value.normalized, Math.Abs(axis.Value.normalized.z) < 0.9f ? Vector3.forward : Vector3.right); var dir = new Vector2[m + 1]; var nor = new Vector2[m + 1]; Vector2 Ring(float a) => new Vector2(Cs(a) * flat, Sn(a)) * (lobes == null ? 1 : lobes(a)); for (int i = 0; i <= m; i++) { float a = i * Tau / m; dir[i] = Ring(a); var w = Ring(a + 0.03f) - Ring(a - 0.03f); nor[i] = new Vector2(w.y, -w.x).normalized; }
            var way = new Vector2[Math.Max(1, n - 1)]; for (int i = 0; i + 1 < n; i++) { var w = p[i + 1] - p[i]; way[i] = new Vector2(w.y, -w.x).normalized; } for (int i = 0; i + 1 < n; i++)
            {
                Vector2 na = soft[i] && i > 0 ? (way[i - 1] + way[i]).normalized : way[i], nb = soft[i + 1] && i + 2 < n ? (way[i + 1] + way[i]).normalized : way[i]; byte ea = soft[i] ? (byte)140 : (byte)168, eb = soft[i + 1] ? (byte)140 : (byte)168; int f = g.S.Corners.Count;
                for (int k = 0; k < m; k++) foreach (int j in new[] { k, k + 1 }) { var r = cut ? (nor[k] + nor[k + 1]).normalized : nor[j]; if (cut) { float a = (k + 0.5f) * Tau / m; r = new Vector2(Cs(a), Sn(a) * flat).normalized; } SwCorner(g, slot, at + t0 * V(dir[j].x * p[i].x, p[i].y, dir[j].y * p[i].x), t0 * V(r.x * na.x, na.y, r.y * na.x), ea); SwCorner(g, slot, at + t0 * V(dir[j].x * p[i + 1].x, p[i + 1].y, dir[j].y * p[i + 1].x), t0 * V(r.x * nb.x, nb.y, r.y * nb.x), eb); }
                for (int k = 0; k < m; k++) SwQuad(g, f + k * 4, f + k * 4 + 1, f + k * 4 + 3, f + k * 4 + 2);
            }
            foreach (int i in new[] { 0, n - 1 }) if (p[i].x > 0.0004f) { var d = t0 * V(0, i == 0 ? -1 : 1, 0); int f = SwCorner(g, slot, at + t0 * V(0, p[i].y, 0), d, 128); for (int k = 0; k < m; k++) SwCorner(g, slot, at + t0 * V(dir[k].x * p[i].x, p[i].y, dir[k].y * p[i].x), d, 128); for (int k = 0; k < m; k++) SwTri(g, f, f + 1 + k, f + 1 + (k + 1) % m); }
        }
        /// <summary>A stone in its setting, looking along look: a rim, claws that hold it, facets.</summary>
        private static void SwJewel(Forge g, int gem, int rim, Vector3 at, Vector3 look, float r, float high = 0.62f, int sides = 8, bool round = false)
        {
            float k = r * 1000; string F(float x) => (x * k).ToString("0.###", CultureInfo.InvariantCulture); if (rim >= 0) { SwTurned(g, rim, $"{F(1.02f)},{F(-0.5f)} {F(1.32f)},{F(-0.35f)} ~{F(1.36f)},{F(0.02f)} {F(1.16f)},{F(0.20f)} {F(0.98f)},{F(0.08f)}", at, look, r < 0.007f ? 12 : 18, 1, null, false, r < 0.007f ? 2 : 3); if (g.Fine) { var t0 = Turn.Along(look.normalized, Math.Abs(look.normalized.z) < 0.9f ? Vector3.forward : Vector3.right); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; var d = t0 * V(Cs(a), 0, Sn(a)); g.Tube(rim, new[] { at + d * r * 1.18f, at + d * r * 1.08f + look.normalized * r * high * 0.42f, at + d * r * 0.72f + look.normalized * r * high * 0.82f }, t => r * 0.17f * (1.05f - 0.5f * t), 4); } } }
            if (round) SwTurned(g, gem, $"{F(1)},{F(-0.3f)} ~{F(1)},{F(0.02f)} ~{F(0.86f)},{F(high * 0.55f)} ~{F(0.5f)},{F(high * 0.90f)} 0.1,{F(high)}", at, look, r < 0.007f ? 10 : 16, 1, null, false, r < 0.007f ? 2 : 4); else SwTurned(g, gem, $"{F(1)},{F(-0.3f)} {F(1)},{F(0.05f)} {F(0.80f)},{F(high * 0.62f)} {F(0.46f)},{F(high)} 0.1,{F(high)}", at, look, sides, 1, null, true);
        }
        /// <summary>The same on both sides of a blade or guard, standing off by x.</summary>
        private static void SwJewels(Forge g, int gem, int rim, float x, float y, float z, float r, float high = 0.62f, int sides = 8, bool round = false) { foreach (float m in new[] { -1f, 1 }) SwJewel(g, gem, rim, V(m * x, y, z), V(m, 0, 0), r, high, sides, round); }

        /// <summary>A bead: a ball too small for anybody to count its facets.</summary>
        private static void SwDot(Forge g, int slot, Vector3 at, float r, float high = 1) => g.Tube(slot, Curve(g.Fine ? 5 : 3, t => at + V(0, r * high * (2 * t - 1), 0)), t => r * Bead(t), 9);

        /// <summary>A small ring, with no more corners than it needs.</summary>
        private static void SwHoop(Forge g, int slot, Vector3 at, Vector3 axis, float radius, float thick) { var t0 = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right); g.Loft(slot, Curve(g.Fine ? 14 : 8, t => at + t0 * V(Cs(t * Tau) * radius, 0, Sn(t * Tau) * radius)), t => Vector2.one * thick, g.Fine ? Statue.Circle6 : Statue.Edge4, axis, false, 165); }

        // ---- lines and signs on a blade's faces, on both sides
        private static void SwLine(Forge g, int slot, string line, float wide, Func<float, float> x, float high = 0.0007f, bool sharp = false, byte edge = 150) { var p = SwPath(line, g.C > 1.5f ? 2 : 5, false, out _); foreach (float m in new[] { -1f, 1 }) { var at = new Vector3[p.Length]; for (int i = 0; i < at.Length; i++) at[i] = V(m * x(p[i].y), p[i].y, p[i].x); int n = at.Length - 1; g.Loft(slot, at, t => new Vector2(wide * (t < 0.02f || t > 0.98f ? 0.35f : 1), high), sharp || wide < 0.0016f ? Statue.Edge4 : Statue.Edge6, Vector3.Cross(Statue.Unit(at[1] - at[0], Vector3.up), Vector3.right), false, edge); } }
        private static readonly string[] swRunes = { "0,-1 0,1|0,1 .7,.4", "0,-1 0,1|0,.7 .7,.1|0,.1 .7,-.5", "-.5,-1 -.5,1|.5,-1 .5,1|-.5,.3 .5,-.3", "0,-1 0,1|-.6,.4 0,1|.6,.4 0,1", "0,-1 0,1|-.6,-.4 .6,.4", "-.5,-1 -.5,1 .5,.4 -.5,0 .5,-1", "0,1 .6,0 0,-1 -.6,0 0,1", ".4,1 -.4,.3 .4,-.3 -.4,-1", "0,-1 0,1|-.6,1 .6,.2|-.6,.2 .6,1", "-.5,-1 -.5,.6 .5,1 .5,-1", "0,-1 0,.2|0,.2 -.6,1|0,.2 .6,1", "-.6,-1 .6,1|-.6,1 .6,-1" };
        /// <summary>A row of runes up the blade, from y0 to y1.</summary>
        private static void SwRunes(Forge g, int slot, float y0, float y1, int n, float size, Func<float, float> x, Func<float, float> z = null, float wide = 0.0011f, int from = 0) { if (!g.Fine) { SwLine(g, slot, FormattableString.Invariant($"{(z == null ? 0 : z(y0)) * 1000},{y0 * 1000} {(z == null ? 0 : z(y1)) * 1000},{y1 * 1000}"), wide * 1.5f, x); return; } for (int i = 0; i < n; i++) { float y = Mathf.Lerp(y0, y1, n < 2 ? 0.5f : i / (n - 1f)), c = z == null ? 0 : z(y); foreach (string stroke in swRunes[(from + i * 5) % swRunes.Length].Split('|')) { var p = SwCut(stroke); foreach (float m in new[] { -1f, 1 }) for (int k = 0; k + 1 < p.Length; k++) { Vector3 A(Vector2 v) { float yy = y + v.y * size; return V(m * x(yy), yy, c + v.x * size * m); } Vector3 a = A(p[k]), b = A(p[k + 1]), d = (b - a).normalized * wide * 0.6f; g.Loft(slot, new[] { a - d, b + d }, t => new Vector2(wide, 0.0008f), Statue.Edge4, Vector3.Cross((b - a).normalized, Vector3.right), true, 160); } } } }

        // ---- grips
        /// <summary>A flat strip wound round a grip, lying on it all the way: its lower edge a little proud of the turn before.</summary>
        private static void SwWind(Forge g, int slot, float y0, float y1, float r, float turns, float wide, float thick = 0.0012f, float flat = 1, float bulge = 0)
        {
            int n = Math.Max(6, g.N((int)(Math.Abs(turns) * 14))), f = g.S.Corners.Count; for (int i = 0; i <= n; i++) { float t = i / (float)n, a = t * turns * Tau, ca = Cs(a), sa = Sn(a), y = Mathf.Lerp(y0, y1, t), w = r * (1 - bulge + 2 * bulge * Sn(t * 3.1416f)); foreach (var (h, up, nr, ny, e) in new[] { (0f, -wide, 0.4f, -1f, (byte)120), (thick, -wide * 0.86f, 0.8f, -0.6f, (byte)172), (thick * 0.7f, wide * 0.70f, 1f, 0.15f, (byte)140), (0f, wide, 0.6f, 0.8f, (byte)110) }) { float q = w + h; SwCorner(g, slot, V(ca * q * flat, y + up, sa * q), V(ca * nr / flat, ny, sa * nr), e); } }
            for (int i = 0; i < n; i++) for (int k = 0; k < 3; k++) { int a = f + i * 4 + k; SwQuad(g, a, a + 1, a + 5, a + 4); }
        }
        /// <summary>A grip bound with leather that lies over itself.</summary>
        private static void SwStrap(Forge g, int core, int strap, float from, float to, float r, int turns, float flat = 0.82f) { g.Loft(core, Rise(g.N(6), from, to), t => new Vector2(r * flat, r) * (0.95f + 0.09f * Sn(t * 3.1416f)), Statue.Circle(g.N(12)), Vector3.right); if (!g.Fine) return; float step = (to - from) / turns; SwWind(g, strap, from + step * 0.5f, to - step * 0.5f, r * 0.995f, turns - 1, step * 0.52f, 0.0011f, flat, 0.045f); }
        /// <summary>A grip bound crosswise with two cords.</summary>
        private static void SwCross(Forge g, int core, int cord, float from, float to, float r, int turns, float flat = 0.8f, float thick = 0.0017f) { g.Loft(core, Rise(g.N(6), from, to), t => new Vector2(r * flat, r) * (0.96f + 0.07f * Sn(t * 3.1416f)), Statue.Circle(g.N(12)), Vector3.right); if (!g.Fine) return; foreach (float m in new[] { -1f, 1 }) foreach (float p in new[] { 0f, 3.1416f }) g.Tube(cord, Curve(turns * 12, t => { float a = m * t * turns * Tau * 0.5f + p, w = 1.0f + 0.07f * Sn(t * 3.1416f); return V(Cs(a) * r * flat * w, Mathf.Lerp(from + 0.002f, to - 0.002f, t), Sn(a) * r * w); }), t => thick, 6); }
        /// <summary>A grip of twisted wire between two rings.</summary>
        private static void SwWire(Forge g, int core, int wire, float from, float to, float r, float turns = 9, float flat = 0.85f) { g.Loft(core, Rise(g.N(6), from, to), t => new Vector2(r * flat, r) * (0.95f + 0.08f * Sn(t * 3.1416f)), Statue.Circle(g.N(12)), Vector3.right); if (!g.Fine) return; for (int k = 0; k < 2; k++) g.Tube(wire, Curve((int)(turns * 11), t => { float a = t * turns * Tau + k * 1.1f, w = 0.97f + 0.08f * Sn(t * 3.1416f); return V(Cs(a) * r * flat * w, Mathf.Lerp(from, to, t), Sn(a) * r * w); }), t => k == 0 ? 0.0014f : 0.0010f, 4); }

        /// <summary>
        /// Fits a finished weapon to the hand, last of all. What lies between bottom and top was modelled as the grip: it is drawn out to a fist's width, all above and below moves on with it, and the grip fills the
        /// fist's hole (0.0125 in radius). What hangs beside it goes round the fingers instead of through them.
        /// </summary>
        private static void SwFit(Forge g, float bottom, float top)
        {
            const float Half = 0.047f, Hole = 0.0125f, Inner = 0.022f, Fist = 0.0375f, Free = 0.062f; float lo = Math.Min(bottom, -Half), hi = Math.Max(top, Half), k = (hi - lo) / (top - bottom); Vector3 Y(Vector3 p) { p.y = p.y >= top ? p.y + hi - top : p.y <= bottom ? p.y + lo - bottom : lo + (p.y - bottom) * k; return p; }
            var l = g.S.Corners; float most = 0; for (int i = 0; i < l.Count; i++) { var c = l[i]; c.At = Y(c.At); l[i] = c; float r = (float)Math.Sqrt(c.At.x * c.At.x + c.At.z * c.At.z); if (Math.Abs(c.At.y) < 0.040f && r < 0.0168f) most = Math.Max(most, r); } float fill = most < 0.004f ? 1 : Mathf.Clamp(Hole / most, 0.72f, 1.25f);
            for (int i = 0; i < l.Count; i++) { var c = l[i]; float y = Math.Abs(c.At.y); if (y >= Half) continue; float r = (float)Math.Sqrt(c.At.x * c.At.x + c.At.z * c.At.z), q = r < 0.0168f ? Math.Min(Hole, r * fill) : r < Inner ? Hole : r < Free ? Mathf.Lerp(Fist, Free, (r - Inner) / (Free - Inner)) : r; if (r > 1e-6f) { c.At.x *= q / r; c.At.z *= q / r; l[i] = c; } }
            foreach (var p in g.S.Parts) for (int i = 0; i < p.Lumps.Count; i++) { var u = p.Lumps[i]; u.A = Y(u.A); if (u.Kind == Lump.Kinds.Cone) u.B = Y(u.B); p.Lumps[i] = u; }
        }

        // ---- what is broken, hewn or grown: facets that no two are alike
        private static void SwHewn(Forge g, int slot, Func<float, Vector3> way, Func<float, Vector2> size, int rings, int sides, float rough, int seed, byte edge = 165, float point = 0.02f, Vector2[] cut = null)
        {
            var rnd = new System.Random(seed); float R() => (float)rnd.NextDouble() * 2 - 1; int n = rings; var o = cut ?? Statue.Circle(sides); int m = o.Length; var at = new Vector3[n + 1, m]; for (int i = 0; i <= n; i++) { float t = i / (float)n; Vector3 d = Statue.Unit(way(Math.Min(1, t + 0.02f)) - way(Math.Max(0, t - 0.02f)), Vector3.up), z = Statue.Unit(Vector3.Cross(Vector3.right, d), Vector3.forward), x = Vector3.Cross(d, z); var s = size(t); for (int k = 0; k < m; k++) at[i, k] = way(t) + z * (o[k].x * s.x * (1 + rough * R())) + x * (o[k].y * s.y * (1 + rough * R())) + d * (rough * 0.6f * R() * Math.Min(s.x, 0.02f) * (i > 0 && i < n ? 1 : 0)); }
            for (int i = 0; i < n; i++) for (int k = 0; k < m; k++) { int l = (k + 1) % m; var mid = way((i + 0.5f) / n); if ((i + k & 1) == 0) { SwFacet(g, slot, mid, edge, at[i, k], at[i, l], at[i + 1, l]); SwFacet(g, slot, mid, edge, at[i, k], at[i + 1, l], at[i + 1, k]); } else { SwFacet(g, slot, mid, edge, at[i, k], at[i, l], at[i + 1, k]); SwFacet(g, slot, mid, edge, at[i, l], at[i + 1, l], at[i + 1, k]); } }
            Vector3 a0 = way(0), a1 = way(1); var end = a1 + (a1 - way(1 - 1f / n)).normalized * size(1).x * point * 10; for (int k = 0; k < m; k++) { int l = (k + 1) % m; SwFacet(g, slot, way(0.1f), edge, a0, at[0, k], at[0, l]); SwFacet(g, slot, way(0.9f), edge, end, at[n, k], at[n, l]); }
        }
        /// <summary>A splinter: long, thin, faceted, pointed at both ends.</summary>
        private static void SwShard(Forge g, int slot, Vector3 at, Vector3 way, float len, float wide, float thick, float spin = 0.6f, float waist = 0.35f) { way = way.normalized; var x = Statue.Unit(Vector3.Cross(way, Math.Abs(way.x) < 0.9f ? Vector3.right : Vector3.up), Vector3.forward); var y = Vector3.Cross(way, x); var a = x * Cs(spin) + y * Sn(spin); var b = Vector3.Cross(way, a); var m = at + way * (len * waist); Vector3 e = at + way * len; var r = new[] { m + a * wide, m + b * thick + way * len * 0.05f, m - a * wide * 0.85f + way * len * 0.08f, m - b * thick }; for (int i = 0; i < 4; i++) { SwFacet(g, slot, m, 175, at, r[i], r[(i + 1) % 4]); SwFacet(g, slot, m, 175, e, r[i], r[(i + 1) % 4]); } }
        /// <summary>Rivets in a row of places "z,y ...", on both faces.</summary>
        private static void SwRivets(Forge g, int slot, string places, float x, float r) { if (!g.Fine) return; foreach (var p in SwPlaces(places)) foreach (float m in new[] { -1f, 1 }) { string k = (r * 1000).ToString("0.##", CultureInfo.InvariantCulture), h = (r * 560).ToString("0.##", CultureInfo.InvariantCulture), q = (r * 640).ToString("0.##", CultureInfo.InvariantCulture); SwTurned(g, slot, $"{k},-0.6 ~{k},0.1 ~{q},{h} 0.1,{(r * 700).ToString("0.##", CultureInfo.InvariantCulture)}", V(m * x, p.at.y, p.at.x), V(m, 0, 0), 9, 1, null, false, 3); } }
        /// <summary>A ribbon or rag hanging from a place, blown aside.</summary>
        private static void SwRag(Forge g, int slot, Vector3 at, Vector3 fall, Vector3 wide, float wave, float seed = 0, bool torn = true, int nv = 14) { var n = Vector3.Cross(fall, wide).normalized; g.Sheet(slot, torn ? 5 : 3, nv, (u, v) => { float e = torn ? 1 - 0.16f * v * (0.5f + 0.5f * Sn(u * 17 + seed * 3)) : 1; return at + fall * (v * e) + wide * ((u - 0.5f) * (1 - 0.25f * v)) + n * (wave * v * Sn(v * 7 + u * 1.6f + seed)) + wide.normalized * (wave * 0.6f * v * Cs(v * 5 + seed)); }, (u, v) => 0.82f + 0.18f * Sn(v * 13 + u * 3 + seed)); }
        /// <summary>A wavy disc of petals or leaves round a middle.</summary>
        private static void SwBloom(Forge g, int petal, int heart, Vector3 at, Vector3 look, float r, int n, float cup = 0.35f, int rows = 2) { look = look.normalized; var x = Statue.Unit(Vector3.Cross(look, Math.Abs(look.y) < 0.9f ? Vector3.up : Vector3.right), Vector3.right); var y = Vector3.Cross(look, x); for (int q = 0; q < (g.Fine ? rows : 1); q++) for (int i = 0; i < n; i++) { float a = (i + 0.5f * q) * Tau / n, s = r * (1 - 0.32f * q); var d = x * Cs(a) + y * Sn(a); var e = x * -Sn(a) + y * Cs(a); g.Sheet(petal, r < 0.014f ? 2 : 4, r < 0.014f ? 3 : 5, (u, v) => at + d * (s * v) + e * ((u - 0.5f) * s * 1.05f * Sn(0.25f + Math.Min(1, v) * 2.55f)) + look * (s * (cup * v * (1.25f - 0.75f * v) + 0.14f * q + 0.18f * Math.Abs(u - 0.5f) * v)), (u, v) => 0.70f + 0.30f * v); } SwTurned(g, heart, FormattableString.Invariant($"{r * 240},0 ~{r * 250},{r * 120} ~{r * 150},{r * 260} 0.1,{r * 290}"), at, look, 10); }
    }
}
