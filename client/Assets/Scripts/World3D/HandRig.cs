using System;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>A place and the way it is turned.</summary>
    public struct Frame
    {
        public Vector3 P; public Quaternion R; public Frame(Vector3 p, Quaternion r) { P = p; R = r; }
        public static readonly Frame None = new Frame(Vector3.zero, Quaternion.identity);
        public static Frame operator *(in Frame a, in Frame b) => new Frame(a.P + a.R * b.P, a.R * b.R);
        public static Vector3 operator *(in Frame a, Vector3 p) => a.P + a.R * p;
        public Frame Back { get { var q = Quaternion.Inverse(R); return new Frame(q * -P, q); } }
        public Matrix4x4 Matrix => Matrix4x4.TRS(P, R, Vector3.one);
        /// <summary>Its picture in a mirror that stands on x 0: what a left hand does is worked out as a right one's.</summary>
        public Frame Mirrored => new Frame(new Vector3(-P.x, P.y, P.z), new Quaternion(R.x, -R.y, -R.z, R.w));
        public static Frame Mix(in Frame a, in Frame b, float t) => new Frame(Vector3.LerpUnclamped(a.P, b.P, t), Quaternion.SlerpUnclamped(a.R, b.R, t));
    }

    /// <summary>
    /// How a hand is held: bends of the fingers in degrees, the way the thumb points, and where in it the held thing sits. Always a right hand; the wrist at 0, fingers along +z,
    /// the back of the hand toward +y, the thumb on the side of -x. What is held has its own space: its shaft along +y toward the thumb, the knuckles toward +z.
    /// </summary>
    public sealed class HandShape
    {
        public readonly float[] Bend = new float[12], Spread = new float[4]; public Vector3 Thumb, ThumbUp; public float Thumb2, Thumb3; public Frame Hold = Frame.None;
        public HandShape Copy() { var h = new HandShape(); h.Become(this, this, 0); return h; }
        public void Become(HandShape a, HandShape b, float t)
        {
            for (int i = 0; i < 12; i++) Bend[i] = Mathf.Lerp(a.Bend[i], b.Bend[i], t); for (int i = 0; i < 4; i++) Spread[i] = Mathf.Lerp(a.Spread[i], b.Spread[i], t); Thumb = Vector3.Lerp(a.Thumb, b.Thumb, t).normalized; ThumbUp = Vector3.Lerp(a.ThumbUp, b.ThumbUp, t).normalized; Thumb2 = Mathf.Lerp(a.Thumb2, b.Thumb2, t); Thumb3 = Mathf.Lerp(a.Thumb3, b.Thumb3, t); Hold = Frame.Mix(a.Hold, b.Hold, t);
        }
    }

    /// <summary>The bones of a hand, how fingers close round a thing until they touch it, and the arm behind: shoulder, elbow, and a wrist that turns no farther than a wrist can.</summary>
    public static class HandRig
    {
        public const int Fore = 0, Hand = 1, Thumb = 2, Index = 5, Bones = 17; public const float UpperArm = 0.285f, ForeArm = 0.262f;
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        public static readonly Vector3[] Knuckle = { V(-0.0262f, 0.0000f, 0.0905f), V(-0.0046f, 0.0025f, 0.0940f), V(0.0152f, 0.0010f, 0.0880f), V(0.0322f, -0.0034f, 0.0785f) };
        public static readonly float[,] Long = { { 0.0425f, 0.0255f, 0.0178f }, { 0.0470f, 0.0298f, 0.0188f }, { 0.0438f, 0.0280f, 0.0186f }, { 0.0340f, 0.0205f, 0.0160f } }; public static readonly float[] Thick = { 0.0091f, 0.0093f, 0.0087f, 0.0076f }, Roll = { 7, 0, -5, -12 }, ThumbLong = { 0.0445f, 0.0310f, 0.0210f }, ThumbThick = { 0.0118f, 0.0104f, 0.0098f, 0.0078f };
        public static readonly Vector3 ThumbRoot = V(-0.0185f, -0.0095f, 0.0195f);

        /// <summary>Of length one, however small it is.</summary>
        public static Vector3 Unit(Vector3 v, Vector3 none) { float l = (float)Math.Sqrt((double)v.x * v.x + (double)v.y * v.y + (double)v.z * v.z); return l < 1e-15f ? none : new Vector3(v.x / l, v.y / l, v.z / l); }
        public static Quaternion Flex(float degrees) => Quaternion.AngleAxis(degrees, Vector3.right);
        public static Quaternion Look(Vector3 ahead, Vector3 up) => Quaternion.LookRotation(ahead, up);

        /// <summary>The frames of all bones in the hand's own space; the forearm's is the hand's with a straight wrist.</summary>
        public static void Pose(HandShape h, Frame[] f)
        {
            f[Fore] = f[Hand] = Frame.None; var t = new Frame(ThumbRoot, Look(h.Thumb, h.ThumbUp)); f[Thumb] = t; t = t * new Frame(V(0, 0, ThumbLong[0]), Flex(h.Thumb2)); f[Thumb + 1] = t; f[Thumb + 2] = t * new Frame(V(0, 0, ThumbLong[1]), Flex(h.Thumb3));
            for (int i = 0; i < 4; i++) Finger(h, f, i);
        }
        private static void Finger(HandShape h, Frame[] f, int i)
        {
            int b = Index + i * 3; f[b] = new Frame(Knuckle[i], Quaternion.AngleAxis(Roll[i], Vector3.forward) * Quaternion.AngleAxis(h.Spread[i], Vector3.up) * Flex(h.Bend[i * 3])); f[b + 1] = f[b] * new Frame(V(0, 0, Long[i, 0]), Flex(h.Bend[i * 3 + 1])); f[b + 2] = f[b + 1] * new Frame(V(0, 0, Long[i, 1]), Flex(h.Bend[i * 3 + 2]));
        }
        /// <summary>One bone of a finger (0 to 3, the thumb 4) as a capsule.</summary>
        public static void Capsule(Frame[] f, int finger, int j, out Vector3 a, out Vector3 b, out float ra, out float rb)
        {
            int at = finger == 4 ? Thumb + j : Index + finger * 3 + j; float l = finger == 4 ? ThumbLong[j] : Long[finger, j], r = finger == 4 ? ThumbThick[j] : Thick[finger] * (1 - 0.13f * j); a = f[at].P; b = f[at] * V(0, 0, l); ra = r; rb = finger == 4 ? ThumbThick[j + 1] : Thick[finger] * (0.89f - 0.13f * j);
        }

        // ---- hands that hold

        /// <summary>The fingers' usual slack bend; how open: 0 slack, 1 stretched out flat.</summary>
        public static HandShape Slack(float open = 0)
        {
            var h = new HandShape(); float[] b = { 22, 30, 16, 26, 34, 18, 31, 37, 20, 35, 40, 20 }; for (int i = 0; i < 12; i++) h.Bend[i] = b[i] * (1 - 0.86f * open); float[] s = { -5, -0.5f, 4, 10 }; for (int i = 0; i < 4; i++) h.Spread[i] = s[i] * (1 + 0.6f * open);
            h.Thumb = V(-0.60f - 0.16f * open, -0.30f + 0.10f * open, 0.72f).normalized; h.ThumbUp = V(-0.66f, 0.62f, -0.30f); h.Thumb2 = 14 - 8 * open; h.Thumb3 = 18 - 12 * open; return h;
        }
        private static readonly Vector3 GripThumb = V(-0.52f, -0.68f, 0.52f), GripThumbUp = V(-0.88f, 0.34f, -0.20f);

        /// <summary>A fist round a shaft of that radius, which lies a little aslant in the palm.</summary>
        public static HandShape Grip(float radius, float slant = 13, float firm = 1)
        {
            var h = Slack(); h.Hold = Shaft(-0.0125f - radius, 0.0695f, slant); Vector3 c = h.Hold.P, a = h.Hold.R * Vector3.up; float[] s = { -1, 0, 1, 3 }; for (int i = 0; i < 4; i++) h.Spread[i] = s[i]; float Far(Vector3 p) { Vector3 q = p - c; return (q - a * Vector3.Dot(q, a)).magnitude - radius; }
            Close(h, Far, 0.0008f * firm); var f = new Frame[Bones]; Pose(h, f); /* the thumb closes in front, over the ends of the first two fingers */ var on = f[Index + 2]; var next = f[Index + 5]; Vector3 back = (on.R * Vector3.up + next.R * Vector3.up).normalized, rest = Vector3.Lerp(on * V(0, Thick[0] * 0.76f + 0.0072f, Long[0, 2] * 0.20f), next * V(0, Thick[1] * 0.76f + 0.0072f, Long[1, 2] * 0.10f), 0.55f); h.Thumb = GripThumb.normalized; h.ThumbUp = GripThumbUp; ThumbTo(h, rest, -back); return h;
        }
        /// <summary>The held thing's space in the hand: shaft toward the thumb, knuckles ahead.</summary>
        public static Frame Shaft(float y, float z, float slant) { float s = Mathf.Sin(slant * Mathf.Deg2Rad), c = Mathf.Cos(slant * Mathf.Deg2Rad); return new Frame(V(0.003f, y, z), Quaternion.LookRotation(V(s, 0, c), V(-c, 0, s))); }

        /// <summary>Fingertips and palm round a ball: flasks, skulls, orbs. The held space stands upright on the open palm: +y out of it.</summary>
        public static HandShape Cup(float radius, float deep = 0.004f, float open = 0)
        {
            var h = Slack(0.4f); Vector3 c = V(0.002f, -0.0125f - radius + deep, 0.076f); h.Hold = new Frame(c, Quaternion.LookRotation(Vector3.forward, Vector3.down)); float[] s = { -13, -3, 7, 17 }; for (int i = 0; i < 4; i++) h.Spread[i] = s[i]; float Far(Vector3 p) => (p - c).magnitude - radius;
            Close(h, Far, 0.0005f); for (int i = 0; i < 12; i++) h.Bend[i] *= 1 - 0.35f * open; h.Thumb = V(-0.72f, -0.52f, 0.46f).normalized; h.ThumbUp = V(-0.62f, 0.55f, 0.1f); CloseThumb(h, Far, 0.0004f); return h;
        }
        /// <summary>A flat thing between the thumb on one side and the fingers on the other: books, seals, stars. The held space: its face (-z) toward the thumb's side, +y away from the wrist.</summary>
        public static HandShape Pinch(float thick, float reach = 0.104f, float curl = 1)
        {
            var h = Slack(); float[] b = { 50, 32, 12, 54, 34, 14, 60, 40, 18, 66, 46, 22 }; for (int i = 0; i < 12; i++) h.Bend[i] = b[i] * curl; float[] s = { -2, 0, 1, 3 }; for (int i = 0; i < 4; i++) h.Spread[i] = s[i]; var f = new Frame[Bones]; Pose(h, f);
            Vector3 tip = (f[Index + 2] * V(0, 0, 0.010f) + f[Index + 5] * V(0, 0, 0.010f)) / 2, along = (f[Index + 4].R * Vector3.forward + f[Index + 5].R * Vector3.forward).normalized, pad = f[Index + 5].R * Vector3.down; pad = (pad - along * Vector3.Dot(pad, along)).normalized;
            Vector3 c = tip + pad * (0.0072f + thick / 2) + along * (reach - 0.104f); h.Hold = new Frame(c, Quaternion.LookRotation(-pad, along)); float Far(Vector3 p) { float d = Mathf.Abs(Vector3.Dot(p - c, pad)) - thick / 2; return d; } h.Thumb = V(-0.30f, -0.80f, 0.52f).normalized; h.ThumbUp = V(-0.86f, 0.10f, -0.42f); h.Thumb2 = -8; h.Thumb3 = -6; ThumbTo(h, c + pad * (thick / 2 + 0.0070f) - along * 0.004f, -pad); return h;
        }
        /// <summary>Three fingers hooked round a bow's string, the arrow's end between the first two. The held space is the string: +y along it toward the thumb.</summary>
        public static HandShape Hook(float open)
        {
            var h = Slack(); float[] shut = { 14, 74, 34, 18, 78, 36, 22, 78, 36, 48, 74, 34 }, let = { 12, 24, 13, 16, 27, 14, 21, 30, 16, 27, 34, 18 }; for (int i = 0; i < 12; i++) h.Bend[i] = Mathf.Lerp(shut[i], let[i], open); float[] s = { -2, 0, 1, 3 }; for (int i = 0; i < 4; i++) h.Spread[i] = s[i] * (1 + open); h.Thumb = Vector3.Slerp(V(-0.42f, -0.52f, 0.74f).normalized, V(-0.66f, -0.24f, 0.71f).normalized, open); h.ThumbUp = V(-0.84f + 0.2f * open, 0.44f + 0.2f * open, -0.2f); h.Thumb2 = 26 - 16 * open; h.Thumb3 = 30 - 16 * open;
            h.Hold = new Frame(V(-0.0150f, -0.0310f, 0.1205f), Quaternion.LookRotation(V(0, 0.10f, 1), V(-1, 0, 0))); return h;
        }

        private static void Close(HandShape h, Func<Vector3, float> far, float press)
        {
            var f = new Frame[Bones]; float[] full = { 86, 106, 72 }, from = { 4, 6, 4 }; for (int i = 0; i < 4; i++)
            {
                var stop = new bool[3]; for (int j = 0; j < 3; j++) h.Bend[i * 3 + j] = from[j]; for (int step = 0; step < 220; step++)
                {
                    bool any = false; for (int j = 0; j < 3; j++) if (!stop[j]) { float was = h.Bend[i * 3 + j], now = Mathf.Min(full[j], was + full[j] / 110f); h.Bend[i * 3 + j] = now; if (now >= full[j]) stop[j] = true; else any = true; } Finger(h, f, i);
                    for (int j = 2; j >= 0; j--) { Capsule(f, i, j, out var a, out var b, out float ra, out float rb); float d = 1; for (int k = j == 0 ? 2 : 0; k <= 6; k++) { float t = k / 6f; d = Mathf.Min(d, far(Vector3.Lerp(a, b, t)) - Mathf.Lerp(ra, rb, t) * 0.97f); } if (d < -press) { for (int m = 0; m <= j; m++) stop[m] = true; break; } } if (!any) break;
                }
            }
        }
        private static void CloseThumb(HandShape h, Func<Vector3, float> far, float press)
        {
            // swings in from the side until it lies on the thing or on the fingers that hold it, then its two outer joints bend
            var f = new Frame[Bones]; Pose(h, f); float Near(int j) { Capsule(f, 4, j, out var a, out var b, out float ra, out float rb); float d = 1; for (int k = j == 0 ? 4 : 1; k <= 6; k++) { float t = k / 6f, r = Mathf.Lerp(ra, rb, t) * 0.96f; var p = Vector3.Lerp(a, b, t); d = Mathf.Min(d, far(p) - r); for (int i = 0; i < 2; i++) for (int m = 1; m < 3; m++) { Capsule(f, i, m, out var c, out var e, out float rc, out float re); Vector3 ce = e - c; float u = Mathf.Clamp01(Vector3.Dot(p - c, ce) / ce.sqrMagnitude); d = Mathf.Min(d, (p - c - ce * u).magnitude - Mathf.Lerp(rc, re, u) - r); } } return d; }
            Vector3 goal = h.Thumb, up = h.ThumbUp, open = V(-0.80f, -0.34f, 0.50f).normalized; h.Thumb2 = h.Thumb3 = 4; for (int i = 0; i <= 40; i++) { h.Thumb = Vector3.Slerp(open, goal, i / 40f); Pose(h, f); if (Near(0) < -press || Near(1) < -press || Near(2) < -press) { h.Thumb = Vector3.Slerp(open, goal, Mathf.Max(0, i - 1) / 40f); break; } } h.ThumbUp = up;
            for (int i = 0; i < 60; i++) { h.Thumb2 += 1; Pose(h, f); if (Near(1) < -press || Near(2) < -press) { h.Thumb2 -= 1; break; } } for (int i = 0; i < 64; i++) { h.Thumb3 += 1; Pose(h, f); if (Near(2) < -press) break; }
        }
        /// <summary>The thumb's pad brought to a place, looking a way.</summary>
        private static void ThumbTo(HandShape h, Vector3 at, Vector3 pad)
        {
            var f = new Frame[Bones]; float best = 1e9f; Vector3 d0 = h.Thumb, u0 = h.ThumbUp, d = d0, u = u0; float b2 = 0, b3 = 0; Pose(h, f); for (int i = -7; i <= 7; i++) for (int j = -7; j <= 7; j++)
                {
                    Vector3 way = Quaternion.AngleAxis(i * 6, Vector3.up) * Quaternion.AngleAxis(j * 6, Vector3.right) * d0; for (int r = 0; r < 4; r++) for (int k = 0; k < 6; k++) for (int m = 0; m < 6; m++)
                            {
                                var up = Vector3.Slerp(u0, -pad, r * 0.33f); f[Thumb] = new Frame(ThumbRoot, Look(way, up)); f[Thumb + 1] = f[Thumb] * new Frame(V(0, 0, ThumbLong[0]), Flex(k * 12 - 8)); f[Thumb + 2] = f[Thumb + 1] * new Frame(V(0, 0, ThumbLong[1]), Flex(m * 15 - 8));
                                float c = (f[Thumb + 2] * V(0, -0.002f, 0.013f) - at).magnitude * 130 + (1 - Vector3.Dot(f[Thumb + 2].R * Vector3.down, pad)) * 0.5f + (Mathf.Abs(i) + Mathf.Abs(j)) * 0.022f + r * 0.05f; if (c >= best) continue;
                                for (int n = 0; n < 3 && c < best; n++) { Capsule(f, 4, n, out var ta, out var tb, out float ra, out float rb); for (int x = 0; x < 2; x++) for (int y = 0; y < 3; y++) { if (n == 0 && y == 0) continue; Capsule(f, x, y, out var fa, out var fb, out float qa, out float qb); for (int z = 1; z <= 4; z++) { var p = Vector3.Lerp(ta, tb, z / 4f); Vector3 e = fb - fa; float t = Mathf.Clamp01(Vector3.Dot(p - fa, e) / e.sqrMagnitude), into = Mathf.Lerp(ra, rb, z / 4f) + Mathf.Lerp(qa, qb, t) - (p - fa - e * t).magnitude - 0.0014f; if (into > 0) c += into * 400; } } } // not into the fingers
                                if (c < best) { best = c; d = way; u = up; b2 = k * 12 - 8; b3 = m * 15 - 8; }
                            }
                } h.Thumb = d; h.ThumbUp = u; h.Thumb2 = b2; h.Thumb3 = b3;
        }

        // ---- the arm

        /// <summary>An arm as solved: all in the space of the eyes, for a left arm in its mirror picture.</summary>
        public sealed class Arm { public Frame Hand, Fore; public Vector3 Shoulder, Elbow, Wrist, Out; public float Twist, Swivel = float.NaN, Bend, Forced, Rolled; public readonly Frame[] F = new Frame[Bones]; }

        /// <summary>
        /// Shoulder to wrist with the elbow where the wrist bends least and it hangs low. A wrist that would have to bend too far gives way: then the hand with what it holds turns.
        /// Forced says by how many degrees that was. loose: by how many degrees a thing may be turned round its own shaft to spare the wrist.
        /// </summary>
        public static void Reach(Arm arm, HandShape shape, Frame item, Vector3 shoulder, float dt, float loose = 0)
        {
            if (loose > 0)
            {
                float best = 1e9f, roll = 0, was = float.IsNaN(arm.Swivel) ? 0 : arm.Swivel; bool first = float.IsNaN(arm.Swivel); for (int i = -5; i <= 5; i++) { float a = i * loose / 5; var h = new Frame(item.P, item.R * Quaternion.AngleAxis(a, Vector3.up)) * shape.Hold.Back; float c = Best(h, shoulder, was, first) + a * a * 0.04f + (first ? 0 : (a - arm.Rolled) * (a - arm.Rolled) * 0.06f); if (c < best) { best = c; roll = a; } }
                arm.Rolled = first ? roll : Mathf.Lerp(arm.Rolled, roll, 1 - Mathf.Exp(-dt * 26)); item.R = item.R * Quaternion.AngleAxis(arm.Rolled, Vector3.up);
            }
            var hand = item * shape.Hold.Back; Solve(arm, hand, shoulder, dt, false); var held = Limit(arm, hand, out arm.Forced);
            if (arm.Forced > 0.05f) { hand = new Frame(item.P - held * shape.Hold.P, held); Solve(arm, hand, shoulder, dt, true); hand.R = Limit(arm, hand, out _); hand.P = item.P - hand.R * shape.Hold.P; Solve(arm, hand, shoulder, dt, true); }
            arm.Hand = hand; Vector3 way = (arm.Wrist - arm.Elbow).normalized, back = hand.R * Vector3.up; arm.Fore = new Frame(arm.Wrist, Look(way, back)); Vector3 side = Vector3.Cross(way, arm.Out); arm.Twist = Mathf.Atan2(Vector3.Dot(arm.Fore.R * Vector3.up, side), Vector3.Dot(arm.Fore.R * Vector3.up, arm.Out));
            Pose(shape, arm.F); for (int i = 1; i < Bones; i++) arm.F[i] = hand * arm.F[i]; arm.F[Fore] = arm.Fore;
        }
        private static float Best(in Frame hand, Vector3 shoulder, float was, bool first)
        {
            Place(hand.P, ref shoulder, out var d, out float along, out float off, out var low, out var side); float best = 1e9f; for (int i = -11; i <= 11; i++) { float a = i * 8f * Mathf.Deg2Rad, c = Strain(hand, shoulder + d * along + (low * Mathf.Cos(a) + side * Mathf.Sin(a)) * off, low * Mathf.Cos(a) + side * Mathf.Sin(a)) + a * a * 420 + (first ? 0 : (a - was) * (a - was) * 60); if (c < best) best = c; } return best;
        }
        private static void Place(Vector3 w, ref Vector3 shoulder, out Vector3 d, out float along, out float off, out Vector3 low, out Vector3 side)
        {
            d = w - shoulder; float far = d.magnitude, most = (UpperArm + ForeArm) * 0.985f, least = 0.20f; if (far > most) { shoulder = w - d / far * most; far = most; } else if (far < least) { shoulder = w - d.normalized * least; far = least; } d = (w - shoulder) / far;
            along = (UpperArm * UpperArm - ForeArm * ForeArm + far * far) / (2 * far); off = Mathf.Sqrt(Mathf.Max(1e-6f, UpperArm * UpperArm - along * along)); low = Vector3.down + V(0.26f, 0, -0.10f); low = (low - d * Vector3.Dot(low, d)).normalized; side = Vector3.Cross(d, low);
        }
        private static void Solve(Arm arm, in Frame hand, Vector3 shoulder, float dt, bool keep)
        {
            Vector3 w = hand.P; Place(w, ref shoulder, out var d, out float along, out float off, out var low, out var side);
            float best = 1e9f, angle = 0; if (keep && !float.IsNaN(arm.Swivel)) angle = arm.Swivel; else
            {
                for (int i = -22; i <= 22; i++) { float a = i * 4f * Mathf.Deg2Rad; Vector3 q = low * Mathf.Cos(a) + side * Mathf.Sin(a), e = shoulder + d * along + q * off; float c = Strain(hand, e, q) + a * a * 420; if (!float.IsNaN(arm.Swivel)) c += (a - arm.Swivel) * (a - arm.Swivel) * 260; if (c < best) { best = c; angle = a; } }
                if (!float.IsNaN(arm.Swivel) && dt > 0) angle = Mathf.Lerp(arm.Swivel, angle, 1 - Mathf.Exp(-dt * 22)); arm.Swivel = angle;
            }
            Vector3 o = low * Mathf.Cos(angle) + side * Mathf.Sin(angle); arm.Shoulder = shoulder; arm.Elbow = shoulder + d * along + o * off; arm.Wrist = w; Vector3 fore = (w - arm.Elbow).normalized; arm.Out = (o - fore * Vector3.Dot(o, fore)).normalized; arm.Bend = 180 - Vector3.Angle(shoulder - arm.Elbow, w - arm.Elbow);
        }
        // how far a wrist goes: over, back, to the thumb's side, to the little finger's side; a little more than a doctor would say
        private const float Over = 70, Back = 66, ToThumb = 30, ToLittle = 50;
        private static void Wrist(in Quaternion hand, Vector3 fore, out float over, out float little) { Vector3 q = Quaternion.Inverse(hand) * fore; over = Mathf.Atan2(q.y, q.z) * Mathf.Rad2Deg; little = -Mathf.Asin(Mathf.Clamp(q.x, -1, 1)) * Mathf.Rad2Deg; if (q.z < 0 && Mathf.Abs(over) < 90) over = 90; }
        private const float Turn = 82; // and how far a forearm turns to either side
        private static float Strain(in Frame hand, Vector3 elbow, Vector3 outward)
        {
            Vector3 fore = (hand.P - elbow).normalized; Wrist(hand.R, fore, out float over, out float little); float a = Mathf.Max(0, over - Over, -over - Back), b = Mathf.Max(0, little - ToLittle, -little - ToThumb); outward -= fore * Vector3.Dot(outward, fore); Vector3 across = Vector3.Cross(fore, outward), back = hand.R * Vector3.up; float turn = Mathf.DeltaAngle(90, Mathf.Atan2(Vector3.Dot(back, across), Vector3.Dot(back, outward)) * Mathf.Rad2Deg), c = Mathf.Max(0, Mathf.Abs(turn) - Turn); return (a * a + b * b) * 6 + c * c * 4 + (over * over + little * little) * 0.10f + turn * turn * 0.03f;
        }
        private static Quaternion Limit(Arm arm, in Frame hand, out float forced)
        {
            Vector3 fore = (arm.Wrist - arm.Elbow).normalized; Wrist(hand.R, fore, out float over, out float little); float a = Mathf.Clamp(over, -Back, Over), b = Mathf.Clamp(little, -ToThumb, ToLittle); forced = Mathf.Max(Mathf.Abs(a - over), Mathf.Abs(b - little)); if (forced <= 0) return hand.R;
            Vector3 q = V(-Mathf.Sin(b * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad) * Mathf.Cos(b * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad) * Mathf.Cos(b * Mathf.Deg2Rad)); return Quaternion.FromToRotation(hand.R * q, fore) * hand.R;
        }
    }
}
