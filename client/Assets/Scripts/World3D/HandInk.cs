using System;
using System.Collections.Generic;
using RotfReborn.WorldView;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>Brings our own arms and what they hold to the screen: bones, folds and colours for Hand3D, Sleeve3D and Held3D, and the rods that stand for fingers and hilts when these darken each other.</summary>
    public static class HandInk
    {
        private static Material hand, sleeve, held, trail; private static readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); private static readonly Vector4[] bones = new Vector4[51], ink = new Vector4[108], line = new Vector4[24], outer = new Vector4[24], capA = new Vector4[48], capB = new Vector4[48]; private static int caps;
        private static int Id(string s) => Shader.PropertyToID(s); private static readonly int boneId = Id("_Bone"), dyeId = Id("_Dye"), skinId = Id("_Skin"), tintId = Id("_Tint"), flashId = Id("_Flash"), capAId = Id("_CapA"), capBId = Id("_CapB"), spanId = Id("_Span"), lineId = Id("_Line"), outId = Id("_Out"), sideId = Id("_Side"), mixId = Id("_Mix"), armId = Id("_Arm"), inkId = Id("_Ink"), bowId = Id("_Bow"), lifeId = Id("_Life"), lensId = Id("_Lens"), gleamId = Id("_Gleam"), gleamHueId = Id("_GleamHue");
        private static Material Of(string name) => new Material(Resources.Load<Shader>("World3D/" + name)) { hideFlags = HideFlags.HideAndDontSave };
        private static void Ready() { if (hand != null) return; hand = Of("Hand3D"); sleeve = Of("Sleeve3D"); held = Of("Held3D"); trail = Of("Trail3D"); trail.renderQueue = 2990; }

        /// <summary>Whose hands: what they wear and its colours, by HandForge's materials.</summary>
        public sealed class Dress { public HandForge.Wear Hand; public SleeveForge.Wear Sleeve; public readonly Vector4[] Dye = new Vector4[10]; public Vector4 Skin; public int Trim; }

        // ---- rods that throw soft shadows

        public static void Begin() { Ready(); caps = 0; }
        public static void Rod(Vector3 a, Vector3 b, float ra, float rb) { if (caps == capA.Length) return; capA[caps] = new Vector4(a.x, a.y, a.z, ra); capB[caps++] = new Vector4(b.x, b.y, b.z, rb); }
        /// <summary>The fingers, the palm and the forearm of an arm.</summary>
        public static void Rods(HandRig.Arm arm, bool mirror, in Matrix4x4 eye)
        {
            Vector3 W(Vector3 p, in Matrix4x4 e) { if (mirror) p.x = -p.x; return e.MultiplyPoint3x4(p); } for (int i = 0; i < 5; i++) for (int j = 0; j < 3; j++) { HandRig.Capsule(arm.F, i, j, out var a, out var b, out float ra, out float rb); Rod(W(a, eye), W(b, eye), ra, rb); }
            var h = arm.Hand; Rod(W(h * new Vector3(-0.014f, -0.002f, 0.018f), eye), W(h * new Vector3(-0.016f, -0.002f, 0.082f), eye), 0.0135f, 0.0115f); Rod(W(h * new Vector3(0.012f, -0.002f, 0.018f), eye), W(h * new Vector3(0.021f, -0.002f, 0.074f), eye), 0.0135f, 0.0110f);
        }
        private static readonly Vector4[] gleam = new Vector4[2], gleamHue = new Vector4[2]; private static readonly Material[] lit = new Material[3];
        /// <summary>Light that something in our hands throws on them: 0 the weapon, 1 the ability's thing. reach: where half of it is left.</summary>
        public static void Gleam(int which, Vector3 at, float reach, Color color, float power) { gleam[which] = new Vector4(at.x, at.y, at.z, power > 0.01f ? reach : 0); gleamHue[which] = color * (power * 0.55f); }
        private static int leftFrom, rightTo; private static bool near;
        /// <summary>After the right hand's rods and those of what is held, before the left hand's: the right one needs none beyond. together: the hands are close, and shade each other.</summary>
        public static void Between(int held, bool together) { rightTo = caps; leftFrom = caps - held; near = together; }
        private static Vector4 Span(bool left) => near ? new Vector4(0, caps, 0, 0) : left ? new Vector4(leftFrom, caps, 0, 0) : new Vector4(0, rightTo, 0, 0);
        /// <summary>All rods and lights are known now.</summary>
        public static void Shade() { lit[0] = hand; lit[1] = sleeve; lit[2] = held; foreach (var m in lit) { m.SetVectorArray(gleamId, gleam); m.SetVectorArray(gleamHueId, gleamHue); m.SetVectorArray(capAId, capA); m.SetVectorArray(capBId, capB); } }

        // ---- arms

        /// <summary>Something we wear is still being made.</summary>
        public static bool Waiting { get; private set; } = true;
        private static readonly Vector4[] dye = new Vector4[10];
        /// <summary>mirror: a left arm, solved as a right one. sway: how the loose cloth swings, out and across.</summary>
        public static void Draw(HandRig.Arm arm, bool mirror, in Matrix4x4 eye, Dress d, Vector4 tint, Vector4 flash, Vector2 sway)
        {
            var skin = HandForge.Of(d.Hand); var cloth = SleeveForge.Of(d.Sleeve); Waiting = skin == null || cloth == null; var m = mirror ? eye * Matrix4x4.Scale(new Vector3(-1, 1, 1)) : eye; Array.Copy(d.Dye, dye, 10); block.Clear(); block.SetVectorArray(dyeId, dye); block.SetVector(spanId, Span(mirror)); block.SetVector(tintId, tint); block.SetVector(flashId, flash);
            if (skin != null) { for (int i = 0; i < HandRig.Bones; i++) { var q = m * HandForge.Skinned(i, arm.F[i]).Matrix; bones[i * 3] = q.GetRow(0); bones[i * 3 + 1] = q.GetRow(1); bones[i * 3 + 2] = q.GetRow(2); } block.SetVectorArray(boneId, bones); block.SetVector(skinId, d.Skin); Graphics.DrawMesh(skin, home, hand, Scene3D.Layer, null, 0, block, ShadowCastingMode.Off, true); }
            if (cloth == null) return; Vector3 way = (arm.Wrist - arm.Elbow).normalized, side = Vector3.Cross(way, arm.Out); for (int i = 0; i < SleeveForge.Rows; i++) { SleeveForge.Spine(-SleeveForge.Before + SleeveForge.Whole * i / (SleeveForge.Rows - 1), arm.Wrist, arm.Elbow, arm.Shoulder, side, out var p, out _, out var o); line[i] = m.MultiplyPoint3x4(p); outer[i] = m.MultiplyVector(o); }
            float bend = Mathf.Clamp(arm.Bend, SleeveForge.Bends[0], SleeveForge.Bends[SleeveForge.States - 1]); var mix = Vector4.zero; for (int i = 0; i + 1 < SleeveForge.States; i++) if (bend <= SleeveForge.Bends[i + 1]) { float t = (bend - SleeveForge.Bends[i]) / (SleeveForge.Bends[i + 1] - SleeveForge.Bends[i]); t = t * t * (3 - 2 * t); mix[i] = 1 - t; mix[i + 1] = t; break; }
            Vector4 s = m.MultiplyVector(side); s.w = mirror ? -1 : 1; float twist = Mathf.DeltaAngle(90, arm.Twist * Mathf.Rad2Deg) * Mathf.Deg2Rad; block.SetVectorArray(lineId, line); block.SetVectorArray(outId, outer); block.SetVector(sideId, s); block.SetVector(mixId, mix); block.SetVector(armId, new Vector4(twist, sway.x, sway.y, d.Trim)); Graphics.DrawMesh(cloth, home, sleeve, Scene3D.Layer, null, 0, block, ShadowCastingMode.Off, true);
        }

        // ---- things

        /// <summary>How a held thing stands: up to four parts that move on their own, a bow's bend, its stones' fire, the waves in its cloth.</summary>
        public struct Way { public Matrix4x4 Part1, Part2, Part3; public bool Parts; public float Bend, Half, Fire, Wave; }
        public static void Thing(Mesh mesh, Slot[] slots, Color32[] colors, float seed, in Matrix4x4 at, in Way way, Vector4 tint, Vector4 flash, bool left = false)
        {
            Ready(); for (int i = 0; i < 4; i++) { var q = i == 0 || !way.Parts ? at : i == 1 ? at * way.Part1 : i == 2 ? at * way.Part2 : at * way.Part3; ink[i * 3] = q.GetRow(0); ink[i * 3 + 1] = q.GetRow(1); ink[i * 3 + 2] = q.GetRow(2); } if (slots.Length <= 32) FigureInk.Colors(ink, 12, slots, colors);
            block.Clear(); block.SetVectorArray(inkId, ink); block.SetVector(spanId, Span(left)); block.SetVector(bowId, new Vector4(way.Bend, way.Half, 0, 0)); block.SetVector(lifeId, new Vector4(seed, way.Fire, way.Wave, 0)); block.SetVector(tintId, tint); block.SetVector(flashId, flash); Graphics.DrawMesh(mesh, home, held, Scene3D.Layer, null, 0, block, ShadowCastingMode.Off, true);
        }

        // ---- the smear behind a blade, and sparks

        /// <summary>Where our shots leave from (the crystal, the arrow's head), on the map and in tiles above it; NaN: from where the game has them.</summary>
        public static Vector3 Muzzle = new Vector3(float.NaN, 0, 0);
        /// <summary>Looks only: a shot of ours starts at the crystal and is on its true way a moment later. up in map units.</summary>
        public static void Leave(Combat.Shot s, int age, ref double x, ref double y, ref float up, ref float size)
        {
            if (float.IsNaN(Muzzle.x) || age >= 190) return; float t = Mathf.Clamp01(age / 190f), w = 1 - t * t * (3 - 2 * t); x += (Muzzle.x - s.StartX) * w; y += (Muzzle.y - s.StartY) * w; up += (Muzzle.z * WorldCamera.Tile - up) * w; size *= 0.22f + 0.78f * t;
        }
        private struct Puff { public Vector3 At, Go; public float Born, Life, Size; public Color Color; } private static readonly List<Puff> puffs = new List<Puff>();
        /// <summary>Snow or dust kicked up where a shot comes down.</summary>
        public static void Dust(Vector3 at, Color color, float time, float big) { if (puffs.Count > 90) return; for (int i = 0; i < 13; i++) { float a = (float)random.NextDouble() * 6.28f, r = (float)random.NextDouble(); puffs.Add(new Puff { At = at, Go = new Vector3(Mathf.Cos(a) * (0.35f + 0.5f * r), 0.5f + 1.1f * (float)random.NextDouble(), Mathf.Sin(a) * (0.35f + 0.5f * r)) * big, Born = time, Life = 0.38f + 0.35f * r, Size = (0.07f + 0.10f * r) * big, Color = color }); } }
        private struct Glow { public Vector3 At; public float Size, Power; public Color Color; public bool Mark; public Vector2 Way; } private static readonly List<Glow> glows = new List<Glow>();
        /// <summary>A flare for this frame, in the space of the eyes.</summary>
        public static void Flare(Vector3 at, float size, Color color, float power) { if (power > 0.01f) glows.Add(new Glow { At = at, Size = size, Color = color, Power = power }); }
        /// <summary>The four strokes round the cross that say a shot of ours has landed. open: how far they have sprung apart.</summary>
        public static void Landed(float open, float power) { for (int i = 0; i < 4; i++) glows.Add(new Glow { Mark = true, Way = new Vector2(i % 2 == 0 ? 1 : -1, i < 2 ? 1 : -1) * 0.7071f, Size = open, Power = power, Color = Color.white }); }
        /// <summary>Light drawn into a stone before it fires.</summary>
        public static void Gather(Vector3 at, Color color, float time, float how) { for (int i = 0; i < 11; i++) { float t = Mathf.Repeat(time * 2.6f + i * 0.618f, 1), a = i * 2.4f + t * 3.5f, r = 0.105f * (1 - t) * (0.7f + 0.3f * Mathf.Sin(i * 1.7f)); Flare(at + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, -0.02f * Mathf.Sin(i)), 0.011f + 0.006f * t, color, how * t * 1.5f); } }
        private struct Edge { public Vector3 A, B; public float At, Force; } private struct Spark { public Vector3 At, Go; public float Born, Life; public Color Color; }
        private static readonly List<Edge>[] swept = { new List<Edge>(), new List<Edge>() }; private static readonly List<Spark> sparks = new List<Spark>(); private static Mesh ribbon; private static readonly List<Vector3> v = new List<Vector3>(); private static readonly List<Color> c = new List<Color>(); private static readonly List<Vector2> u = new List<Vector2>(); private static readonly List<int> t = new List<int>(); private static readonly System.Random random = new System.Random(5);
        /// <summary>Where the blade is now, in the space of the eyes: hilt side and point. force 0 to 1: how much it cuts the air.</summary>
        public static void Sweep(int hand, Vector3 a, Vector3 b, float time, float force) { var edges = swept[hand]; if (edges.Count > 0 && (edges[edges.Count - 1].At >= time || time - edges[edges.Count - 1].At > 0.12f)) { if (edges[edges.Count - 1].At > time || time - edges[edges.Count - 1].At > 0.12f) edges.Clear(); else return; } edges.Add(new Edge { A = a, B = b, At = time, Force = force }); if (edges.Count > 160) edges.RemoveAt(0); }
        public static void Strike(Vector3 at, Color color, float time) { for (int i = 0; i < 26; i++) { var d = new Vector3((float)random.NextDouble() - 0.5f, (float)random.NextDouble() * 0.8f, (float)random.NextDouble() - 0.5f).normalized; sparks.Add(new Spark { At = at, Go = d * (1.2f + 3.2f * (float)random.NextDouble()), Born = time, Life = 0.16f + 0.24f * (float)random.NextDouble(), Color = Color.Lerp(new Color(1, 0.72f, 0.36f), color, 0.35f) }); } }
        private static readonly List<Edge> smooth = new List<Edge>(), other = new List<Edge>();
        /// <summary>The wrist corrects itself from picture to picture; the arc must not show that. Both ends stay where they are, so it stays on the blade.</summary>
        private static void Smooth(List<Edge> from)
        {
            smooth.Clear(); smooth.AddRange(from); int n = smooth.Count; if (n < 4) return; for (int pass = 0; pass < 44; pass++) { other.Clear(); other.Add(smooth[0]); for (int i = 1; i + 1 < n; i++) { var e = smooth[i]; e.A = (smooth[i - 1].A + e.A * 2 + smooth[i + 1].A) * 0.25f; e.B = (smooth[i - 1].B + e.B * 2 + smooth[i + 1].B) * 0.25f; other.Add(e); } other.Add(smooth[n - 1]); for (int i = 0; i < n; i++) smooth[i] = other[i]; }
        }
        public static void Smear(WorldCamera cam, float time, Color colorRight, Color colorLeft, float lasts)
        {
            v.Clear(); c.Clear(); u.Clear(); t.Clear(); for (int hand = 0; hand < 2; hand++) { var edges = swept[hand]; var color = hand == 0 ? colorRight : colorLeft; int from = v.Count; while (edges.Count > 0 && time - edges[0].At > lasts + 0.05f) edges.RemoveAt(0); Smooth(edges); int n = smooth.Count;
            if (n > 2)
            {
                // through the places of the last frames along a curve
                int cuts = Mathf.Clamp(120 / n, 1, 10); for (int i = 0; i + 1 < n; i++) for (int k = 0; k < cuts; k++) Put(i, k / (float)cuts); Put(n - 2, 1); int rows = (v.Count - from) / 2; for (int i = 0; i + 1 < rows; i++) { int a = from + i * 2; t.Add(a); t.Add(a + 1); t.Add(a + 2); t.Add(a + 1); t.Add(a + 3); t.Add(a + 2); }
            }
            void Put(int i, float f) { Edge a = smooth[Mathf.Max(0, i - 1)], b = smooth[i], d = smooth[i + 1], e = smooth[Mathf.Min(n - 1, i + 2)]; float age = Mathf.Clamp01((time - Mathf.Lerp(b.At, d.At, f)) / lasts); var q = color; q.a = Mathf.Lerp(b.Force, d.Force, f); v.Add(Curve(a.A, b.A, d.A, e.A, f)); v.Add(Curve(a.B, b.B, d.B, e.B, f)); c.Add(q); c.Add(q); u.Add(new Vector2(age, 0)); u.Add(new Vector2(age, 1)); } }
            Vector3 look = home.GetColumn(3); var turned = eyeOf.inverse; for (int i = sparks.Count - 1; i >= 0; i--)
            {
                var s = sparks[i]; float age = time - s.Born; if (age > s.Life || age < 0) { sparks.RemoveAt(i); continue; } Vector3 at = s.At - look + s.Go * (age * (1 - age * 0.9f)) + Vector3.down * (3.6f * age * age), go = s.Go + Vector3.down * (7.2f * age), back = go * (0.030f * Mathf.Clamp(at.magnitude * 0.5f, 0.35f, 1)), wide = Vector3.Cross(go, at).normalized * (0.0085f * Mathf.Clamp(at.magnitude * 0.45f, 0.18f, 1.6f)); int f = v.Count; float left = 1 - age / s.Life; for (int k = 0; k < 4; k++) { { var q3 = turned.MultiplyVector(at - (k < 2 ? back : Vector3.zero) + (k % 2 == 0 ? -wide : wide)); q3.z = Mathf.Max(q3.z, 0.05f); v.Add(q3); } u.Add(new Vector2(k < 2 ? 0 : 1, k % 2 == 0 ? 2 : 4)); var q = s.Color; q.a = left; c.Add(q); } t.Add(f); t.Add(f + 1); t.Add(f + 2); t.Add(f + 1); t.Add(f + 3); t.Add(f + 2);
            }
            for (int i = puffs.Count - 1; i >= 0; i--)
            {
                var g = puffs[i]; float age = (time - g.Born) / g.Life; if (age >= 1 || age < 0) { puffs.RemoveAt(i); continue; } float x0 = time - g.Born; var at = turned.MultiplyVector(g.At - look + g.Go * (x0 * (1 - 0.5f * age)) + Vector3.down * (2.4f * x0 * x0)); if (at.z < 0.3f) continue; int f = v.Count; var q = g.Color; q.a = (1 - age) * Mathf.Min(1, age * 10) * 0.85f; float big = g.Size * (0.7f + 1.5f * age);
                for (int k = 0; k < 4; k++) { float x = k % 2 == 0 ? -1 : 1, y = k < 2 ? -1 : 1; v.Add(at + new Vector3(x, y, 0) * big); u.Add(new Vector2(x + i * 7 % 5 * 10, 32 + y)); c.Add(q); } t.Add(f); t.Add(f + 1); t.Add(f + 2); t.Add(f + 1); t.Add(f + 3); t.Add(f + 2);
            }
            foreach (var g in glows)
            {
                int f = v.Count; var q = g.Color; q.a = g.Power; if (g.Mark) { Vector3 o = g.Way, w = new Vector3(-o.y, o.x, 0) * 0.0024f, a = o * g.Size, b = o * (g.Size + 0.021f); a.z = b.z = 1; v.Add(a - w); v.Add(a + w); v.Add(b - w * 0.6f); v.Add(b + w * 0.6f); for (int k = 0; k < 4; k++) { u.Add(new Vector2(0, 20)); c.Add(q); } } else for (int k = 0; k < 4; k++) { float x = k % 2 == 0 ? -1 : 1, y = k < 2 ? -1 : 1; v.Add(g.At + new Vector3(x, y, 0) * g.Size - new Vector3(0, 0, Mathf.Min(0.03f, g.Size))); u.Add(new Vector2(x, 12 + y)); c.Add(q); }
                t.Add(f); t.Add(f + 1); t.Add(f + 2); t.Add(f + 1); t.Add(f + 3); t.Add(f + 2);
            } glows.Clear();
            if (t.Count == 0) return; if (ribbon == null) { ribbon = new Mesh { hideFlags = HideFlags.HideAndDontSave }; ribbon.MarkDynamic(); } ribbon.Clear(); ribbon.SetVertices(v); ribbon.SetColors(c); ribbon.SetUVs(0, u); ribbon.SetTriangles(t, 0, false); ribbon.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f); trail.SetVector(lensId, new Vector4(cam.Focal * 2 / cam.Width, cam.Focal * 2 / cam.Height, -cam.Left * 2 / cam.Width - 1, 1 + cam.Top * 2 / cam.Height)); Graphics.DrawMesh(ribbon, Matrix4x4.identity, trail, 31, null, 0, null, ShadowCastingMode.Off, false); // the layer of the flat camera, which lays the 3D picture down first
        }
        private static Matrix4x4 eyeOf, home;
        /// <summary>Where our eyes are and how they look. Everything drawn here is given from there, turned as the world is; what comes back is that turning.</summary>
        public static Matrix4x4 Eye(Vector3 at, Quaternion look) { home = Matrix4x4.Translate(at); return eyeOf = Matrix4x4.Rotate(look); }
        private static Vector3 Curve(Vector3 a, Vector3 b, Vector3 d, Vector3 e, float t) => 0.5f * (2 * b + (d - a) * t + (2 * a - 5 * b + 4 * d - e) * (t * t) + (3 * b - a - 3 * d + e) * (t * t * t));
    }
}
