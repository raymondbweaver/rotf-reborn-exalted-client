using System;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Hands of people: the sculpture of HandForge at a third of its fineness, closed round what they hold. The poses are HandRig's, worked out once and written down here, so that no Unity is needed.
    /// A hand's own space is HandRig's: wrist at 0, fingers along +z, back toward +y, the thumb on the side of -x; a left hand is the right one's mirror.
    /// </summary>
    public static partial class Sculptor
    {
        private enum Fist { Grip, Thick, Slack, Open, Hook }
        private sealed class Grasp { public float[] Bend, Spread; public Vector3 Thumb, ThumbUp, Hold, Along, Ahead; public float Thumb2, Thumb3; }
        private static readonly Grasp[] grasps =
        {
            new Grasp { Bend = new float[] { 67, 83, 56, 68, 85, 58, 67, 84, 57, 60, 75, 51 }, Spread = new[] { -1f, 0, 1, 3 }, Thumb = new Vector3(-0.2271f, -0.7708f, 0.5952f), ThumbUp = new Vector3(-0.3135f, -0.8115f, 0.4785f), Thumb2 = 25, Thumb3 = 16, Hold = new Vector3(0.0030f, -0.0265f, 0.0695f), Along = new Vector3(-0.9744f, 0, 0.2250f), Ahead = new Vector3(0.2250f, 0, 0.9744f) },
            new Grasp { Bend = new float[] { 59, 73, 50, 62, 77, 52, 60, 75, 51, 52, 66, 45 }, Spread = new[] { -1f, 0, 1, 3 }, Thumb = new Vector3(-0.1435f, -0.5025f, 0.8526f), ThumbUp = new Vector3(-0.8800f, 0.3400f, -0.2000f), Thumb2 = -8, Thumb3 = 16, Hold = new Vector3(0.0030f, -0.0315f, 0.0695f), Along = new Vector3(-0.9744f, 0, 0.2250f), Ahead = new Vector3(0.2250f, 0, 0.9744f) },
            new Grasp { Bend = new float[] { 22, 30, 16, 26, 34, 18, 31, 37, 20, 35, 40, 20 }, Spread = new[] { -5f, -0.5f, 4, 10 }, Thumb = new Vector3(-0.6097f, -0.3049f, 0.7317f), ThumbUp = new Vector3(-0.66f, 0.62f, -0.30f), Thumb2 = 14, Thumb3 = 18, Hold = new Vector3(0.0030f, -0.0300f, 0.0695f), Along = new Vector3(-1, 0, 0), Ahead = new Vector3(0, 0, 1) },
            new Grasp { Bend = new float[] { 6, 12, 8, 10, 18, 10, 14, 22, 12, 20, 26, 14 }, Spread = new[] { -8f, -0.8f, 6.4f, 16 }, Thumb = new Vector3(-0.7131f, -0.1876f, 0.6755f), ThumbUp = new Vector3(-0.66f, 0.62f, -0.30f), Thumb2 = 6, Thumb3 = 6, Hold = new Vector3(0.0030f, -0.0300f, 0.0695f), Along = new Vector3(-1, 0, 0), Ahead = new Vector3(0, 0, 1) },
            new Grasp { Bend = new float[] { 14, 74, 34, 18, 78, 36, 22, 78, 36, 48, 74, 34 }, Spread = new[] { -2f, 0, 1, 3 }, Thumb = new Vector3(-0.4212f, -0.5215f, 0.7421f), ThumbUp = new Vector3(-0.84f, 0.44f, -0.20f), Thumb2 = 26, Thumb3 = 30, Hold = new Vector3(-0.0150f, -0.0310f, 0.1205f), Along = new Vector3(-1, 0, 0), Ahead = new Vector3(0, 0.0995f, 0.9950f) },
        };
        private static readonly Vector3[] knuckle = { new Vector3(-0.0262f, 0.0000f, 0.0905f), new Vector3(-0.0046f, 0.0025f, 0.0940f), new Vector3(0.0152f, 0.0010f, 0.0880f), new Vector3(0.0322f, -0.0034f, 0.0785f) };
        private static readonly float[,] phalanx = { { 0.0425f, 0.0255f, 0.0178f }, { 0.0470f, 0.0298f, 0.0188f }, { 0.0438f, 0.0280f, 0.0186f }, { 0.0340f, 0.0205f, 0.0160f } }; private static readonly float[] thickness = { 0.0091f, 0.0093f, 0.0087f, 0.0076f }, knuckleRoll = { 7, 0, -5, -12 };
        private const float HandScale = 0.66f; // metres of a real hand to the figure's units, a little large as heroes' hands are

        /// <summary>A joint's place and turn in the hand's space.</summary>
        private struct Knee { public Vector3 P; public Turn R; public Knee(Vector3 p, Turn r) { P = p; R = r; } public Vector3 At(float x, float y, float z) => P + R * new Vector3(x, y, z); public Knee Then(float along, float bend) => new Knee(P + R.Z * along, R * Turn.Nod(bend * Mathf.Deg2Rad)); }

        /// <summary>The bind space of a right hand whose fingers point along down: palm to the body, thumb ahead.</summary>
        private static Turn HandSpace(Vector3 down) { var z = down.normalized; var x = -(Vector3.forward - z * Vector3.Dot(Vector3.forward, z)).normalized; return new Turn(x, Vector3.Cross(z, x), z); }
        /// <summary>Where in the model a grasp holds its shaft, the way that runs toward the thumb, and the knuckles' way.</summary>
        private static void Held(int fist, Vector3 wrist, Vector3 down, float big, float m, out Vector3 at, out Vector3 along, out Vector3 ahead) { var g = grasps[fist]; var t = HandSpace(M(down, m)); at = M(M(wrist, m) + t * (g.Hold * HandScale * big), m); along = M(t * g.Along, m); ahead = M(t * g.Ahead, m); }

        /// <summary>glove: a little thicker, no nails. claws: a slot for talons, or -1.</summary>
        private static void HandOf(Statue s, int slot, float m, Vector3 wrist, Vector3 down, int bone, int fore, float big, int claws, Fist fist = Fist.Slack, int nail = -1, bool glove = false)
        {
            var g = grasps[(int)fist]; var t = HandSpace(M(down, m)); var o = M(wrist, m); float k = HandScale * big, more = glove ? 1.10f : 1; var part = s.Add(slot, 0.0031f * (0.5f + 0.5f * big)); part.Dear = true; part.Salt = glove ? 3 : 4; var L = part.Lumps; Vector3 At(Vector3 p) => M(o + t * (p * k), m); Vector3 Dir(Vector3 d) => M(t * d, m); void Add(Vector3 a, Vector3 b, float ra, float rb, float melt) => L.Add(Cone(At(a), At(b), ra * k * more, rb * k * more, bone, melt * k));
            // palm: the ways to the knuckles, their heads and tendons, the balls of thumb and little finger, the wrist
            float[] back = { 0.0124f, 0.0126f, 0.0120f, 0.0112f }, front = { 0.0106f, 0.0106f, 0.0102f, 0.0094f }; for (int i = 0; i < 4; i++) { var q = knuckle[i]; Add(V(q.x * 0.46f, -0.0012f, 0.008f), q + V(0, -0.0012f, 0), back[i], front[i], 0.0100f); Add(V(q.x * 0.55f, -0.0080f, 0.022f), q + V(0, -0.0062f, -0.0100f), 0.0100f, 0.0088f, 0.0120f); Add(q + V(0, 0.0042f, 0.0005f), q + V(0, 0.0040f, 0.0006f), 0.0084f - 0.0005f * i, 0.0084f - 0.0005f * i, 0.0050f); Add(V(q.x * 0.36f, 0.0112f, 0.014f), q + V(0, 0.0092f, -0.005f), 0.0016f, 0.0024f, 0.0045f); }
            Add(V(0.0205f, -0.0085f, 0.014f), V(0.0290f, -0.0088f, 0.062f), 0.0126f, 0.0104f, 0.0120f); Add(V(-0.024f, -0.0035f, 0.070f), V(-0.040f, -0.0110f, 0.050f), 0.0056f, 0.0068f, 0.0140f); Add(V(-0.0090f, -0.0020f, 0.012f), V(0.0105f, -0.0020f, 0.012f), 0.0158f, 0.0155f, 0.0120f); foreach (float x in new[] { -1f, 1 }) L.Add(Cone(At(V(x * 0.0100f, -0.0010f, 0.006f)), At(V(x * 0.0120f, -0.0010f, -0.040f)), 0.0166f * k * more, 0.0176f * k * more, bone, 0.012f * k, fore));
            // fingers
            for (int i = 0; i < 4; i++)
            {
                float r = thickness[i], l0 = phalanx[i, 0], l1 = phalanx[i, 1], l2 = phalanx[i, 2]; var a = new Knee(knuckle[i], Turn.Roll(knuckleRoll[i] * Mathf.Deg2Rad) * Turn.Yaw(g.Spread[i] * Mathf.Deg2Rad) * Turn.Nod(g.Bend[i * 3] * Mathf.Deg2Rad)); var b = a.Then(l0, g.Bend[i * 3 + 1]); var c = b.Then(l1, g.Bend[i * 3 + 2]); const float w = 0.0036f;
                Add(a.At(0, 0.0004f, 0), a.At(0, 0, l0), r * 1.04f, r * 0.90f, w); Add(a.At(0, -0.0024f, 0.012f), a.At(0, -0.0017f, l0 - 0.009f), r * 0.93f, r * 0.84f, w); Add(b.At(0, 0.0012f, 0), b.At(0, 0.0010f, 0.001f), r * 0.93f, r * 0.93f, w); Add(b.P, b.At(0, 0, l1), r * 0.88f, r * 0.77f, w); Add(c.P, c.At(0, 0, l2), r * 0.79f, r * 0.62f, w); Add(c.At(0, -0.0013f, l2 * 0.4f), c.At(0, -0.0010f, l2 * 0.92f), r * 0.74f, r * 0.62f, w);
                Tip(c, r * 0.62f, l2);
            }
            // the thumb
            { float[] r = { 0.0118f, 0.0104f, 0.0098f, 0.0078f }; var zt = g.Thumb.normalized; var yt = (g.ThumbUp - zt * Vector3.Dot(g.ThumbUp, zt)).normalized; var a = new Knee(V(-0.0185f, -0.0095f, 0.0195f), new Turn(Vector3.Cross(yt, zt), yt, zt)); var b = a.Then(0.0445f, g.Thumb2); var c = b.Then(0.0310f, g.Thumb3); Add(a.P, a.At(0, 0.0004f, 0.0445f), 0.0125f, r[1] * 1.03f, 0.0130f); Add(a.At(0.004f, -0.0075f, 0), a.At(0.003f, -0.0050f, 0.032f), 0.0148f, 0.0112f, 0.0120f); Add(b.At(0, 0.0008f, 0), b.At(0, 0, 0.0310f), r[1], r[2] * 0.95f, 0.0045f); Add(b.At(0, -0.0018f, 0.006f), b.At(0, -0.0014f, 0.023f), r[1] * 0.90f, r[2] * 0.88f, 0.0045f); Add(c.P, c.At(0, 0, 0.0210f), r[2] * 0.95f, r[3] * 0.92f, 0.0045f); Tip(c, r[3] * 0.95f, 0.0210f); }
            if (s != null && !glove) part.Blush = p => { float red = 0; for (int i = 0; i < 4; i++) red = Math.Max(red, 0.30f * Bump(p, At(knuckle[i] + V(0, 0.010f, 0)), Vector3.one * 0.0085f * k)); return red; };

            void Tip(Knee c, float r, float l)
            {
                var up = Dir(c.R.Y); var on = Dir(c.R.Z); var side = Vector3.Cross(up, on); if (claws >= 0) { s.Loft(claws, Curve(4, q => At(c.At(0, 0, l * 0.75f)) + on * (0.022f * q * k / HandScale) - up * (0.010f * q * q * k / HandScale)), q => Vector2.one * r * k * 0.85f * (1.03f - q), Statue.Circle6, side, One(bone), false); return; } if (nail < 0 || glove) return;
                s.Loft(nail, Curve(4, q => At(c.At(0, r * 0.80f - 0.0006f * q * q, l * 0.52f + r * 1.25f * q))), q => new Vector2(r * 0.76f * (0.80f + 0.35f * (float)Math.Sin(q * 2.4f)), r * 0.20f) * k, Statue.Circle8, side, One(bone), false, 150);
            }
        }
    }
}
