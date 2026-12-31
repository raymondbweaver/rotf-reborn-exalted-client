using System;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Movements of real bodies, boiled down by tools/people/moves.py from Microsoft Rocketbox (MIT) and Quaternius' libraries (CC0). A row of a clip: the hips' place (3), how hips, spine, chest, neck, head,
    /// right and left foot are turned (4 each), then for the right and the left arm and the right and the left leg where the end is and which way the joint points (6 each), and which way a blade in the right hand points (3).
    /// </summary>
    public sealed class MoveBook
    {
        public enum Clip { Stand, Stand2, Breathe, About, Walk, Run, Sprint, Spell, Hit, Knock, Death, CutA, CutB, Throw, Bash }
        public const int Wide = 58, Turns = 3, Limbs = 31; public static MoveBook Book; private float[][] rows; private int[] many; private float[] speed;
        public int Length(Clip c) => many[(int)c]; public float Speed(Clip c) => speed[(int)c];

        public static void Load(byte[] raw)
        {
            if (raw.Length < 12 || BitConverter.ToInt32(raw, 0) != 0x45564F4D || BitConverter.ToInt32(raw, 8) != Wide) return; int n = BitConverter.ToInt32(raw, 4), p = 12; if (n != Enum.GetValues(typeof(Clip)).Length) return; var b = new MoveBook { rows = new float[n][], many = new int[n], speed = new float[n] };
            for (int i = 0; i < n; i++) { p += 12; b.many[i] = BitConverter.ToInt32(raw, p); b.speed[i] = BitConverter.ToSingle(raw, p + 4); p += 8; var o = b.rows[i] = new float[b.many[i] * Wide]; if (p + o.Length * 2 > raw.Length) return; for (int k = 0; k < o.Length; k++, p += 2) o[k] = BitConverter.ToInt16(raw, p) / 8192f; } Book = b;
        }

        /// <summary>Mixes a moment of a clip into what is there. how much 1: only this. circle: after the last frame comes the first. lower: how much of that hips and legs take part.</summary>
        public void Mix(float[] to, Clip c, float frame, bool circle, float much, float lower = 1)
        {
            if (much <= 0) return; var r = rows[(int)c]; int n = many[(int)c]; if (circle) { frame %= n; if (frame < 0) frame += n; } else frame = Mathf.Clamp(frame, 0, n - 1.001f); int i = Math.Min(n - 1, (int)frame), j = circle ? (i + 1) % n : Math.Min(n - 1, i + 1); float t = frame - i; i *= Wide; j *= Wide; much = Math.Min(1, much); float upper = much, legs = much * Mathf.Clamp01(lower);
            for (int k = 0; k < Wide; k++) if (k < Turns || k >= Limbs) { float m = k < Turns || k >= 43 && k < 55 ? legs : upper; to[k] = to[k] * (1 - m) + (r[i + k] * (1 - t) + r[j + k] * t) * m; }
            for (int q = Turns; q < Limbs; q += 4)
            {
                much = q < 7 || q >= 23 ? legs : upper; if (much <= 0) continue; float keep = 1 - much;
                float s = r[i + q] * r[j + q] + r[i + q + 1] * r[j + q + 1] + r[i + q + 2] * r[j + q + 2] + r[i + q + 3] * r[j + q + 3] < 0 ? -t : t, x = r[i + q] * (1 - t) + r[j + q] * s, y = r[i + q + 1] * (1 - t) + r[j + q + 1] * s, z = r[i + q + 2] * (1 - t) + r[j + q + 2] * s, w = r[i + q + 3] * (1 - t) + r[j + q + 3] * s; float g = much; if (to[q] * x + to[q + 1] * y + to[q + 2] * z + to[q + 3] * w < 0) g = -much;
                x = to[q] * keep + x * g; y = to[q + 1] * keep + y * g; z = to[q + 2] * keep + z * g; w = to[q + 3] * keep + w * g; float l = (float)Sure.Sqrt(x * x + y * y + z * z + w * w); if (l < 1e-5f) continue; to[q] = x / l; to[q + 1] = y / l; to[q + 2] = z / l; to[q + 3] = w / l;
            }
        }
        /// <summary>How many whole steps (right and left) a second, for a speed in leg lengths a second.</summary>
        public float Beat(float v) { float walk = speed[(int)Clip.Walk], run = speed[(int)Clip.Run], a = 30f / many[(int)Clip.Walk], b = 30f / many[(int)Clip.Run]; return v < walk ? a * Math.Max(0.55f, v / walk) : v < run ? Mathf.Lerp(a, b, (v - walk) / (run - walk)) : Math.Min(2.5f, b + (v - run) * 0.16f); }
    }

    public static partial class Motion
    {
        [ThreadStatic] private static float[] now, cut;
        /// <summary>Whether the left hand is at the weapon too in this way of standing.</summary>
        private static bool Both(Hold h, int kind, bool shield) => h == Hold.Katana ? kind != 1 && kind != 2 : !shield && (h == Hold.Staff || h == Hold.Spear) && kind == 1;
        /// <summary>The frame of a cut at a moment of a blow: wound up at 0, through the middle where the game counts the hit, over at a half.</summary>
        private static float Cut(float t, float from, float hit, float end) => t < 0.30f ? Mathf.Lerp(from, hit, t / 0.30f * (0.55f + 0.45f * t / 0.30f)) : Mathf.Lerp(hit, end, 1 - (1 - Mathf.Clamp01((t - 0.30f) / 0.26f)) * (1 - Mathf.Clamp01((t - 0.30f) / 0.26f)));
        private static Turn Quat(float[] a, int q) { float x = a[q], y = a[q + 1], z = a[q + 2], w = a[q + 3]; return new Turn(V(1 - 2 * (y * y + z * z), 2 * (x * y + z * w), 2 * (x * z - y * w)), V(2 * (x * y - z * w), 1 - 2 * (x * x + z * z), 2 * (y * z + x * w)), V(2 * (x * z + y * w), 2 * (y * z - x * w), 1 - 2 * (x * x + y * y))); }
        private static Vector3 Row(float[] a, int i) => V(a[i], a[i + 1], a[i + 2]);
        public static bool Acts(Rig r) => r.Acts && MoveBook.Book != null && r.Gait == Gait.Human && r.Hover <= 0;
        private static float LegOf(Rig r) => (r.Joint[RShin] - r.Joint[RThigh]).magnitude + (r.Joint[RFoot] - r.Joint[RShin]).magnitude;

        /// <summary>A person who moves like one: stands, walks, runs, is hit and falls as somebody once did; aiming, blows, turns and what the hands hold are laid over it.</summary>
        private static void Acted(Rig r, Life l)
        {
            var b = MoveBook.Book; var c = now ?? (now = new float[MoveBook.Wide]); float leg = LegOf(r), armLong = (r.Joint[RFore] - r.Joint[RArm]).magnitude + (r.Joint[RHand] - r.Joint[RFore]).magnitude, w = l.Walk, v = l.Speed / leg, f = Ease(l.Fight), sw = l.Swing, side = Mathf.Clamp(l.Way.x, -1, 1), ahead = Mathf.Clamp(l.Way.z, -1, 1), breath = Sin(l.Time * 1.9 + l.Seed), down = Ease(l.Fall * 9), hurt = Mathf.Clamp01(l.Hurt * 1.8f) * (1 - down);
            // standing, one way or another; then walking, running and sprinting in one step
            float at = l.Time / 13 + l.Seed * 3.7f; int turnTo = (int)Math.Floor(at); float over = Mathf.Clamp01((at - turnTo - 0.93f) * 14), t30 = l.Time * 30 + l.Seed * 700; void Stood(int k, float much) { var q = (MoveBook.Clip)Kind(k, l.Seed); b.Mix(c, q, t30, true, much); } for (int i = 0; i < c.Length; i++) c[i] = 0; Stood(turnTo, 1); if (over > 0) Stood(turnTo + 1, Ease(over));
            float run = Mathf.Clamp01((v - 2.0f) / 2.4f), sprint = Mathf.Clamp01((v - 5.5f) / 5.5f) * 0.85f, ph = l.Phase - (float)Math.Floor(l.Phase); if (ahead < -0.35f) ph = 1 - ph; if (w > 0.003f)
            {
                float left = w; float share = (1 - run) * w; b.Mix(c, MoveBook.Clip.Walk, ph * b.Length(MoveBook.Clip.Walk), true, w); b.Mix(c, MoveBook.Clip.Run, ph * b.Length(MoveBook.Clip.Run), true, run * w); b.Mix(c, MoveBook.Clip.Sprint, ph * b.Length(MoveBook.Clip.Sprint), true, sprint * w);
            }
            if (hurt > 0) b.Mix(c, MoveBook.Clip.Hit, (1 - l.Hurt) * 11, false, hurt * (1 - 0.55f * w)); bool thrown = l.Tool == 18 || l.Tool == 20 || l.Tool == 25, bash = l.Tool == 5, spell = l.Use > 0 && (l.Tool == 11 || thrown || bash); /* what somebody has done before us */ if (spell) { float u = l.UseAt; b.Mix(c, thrown ? MoveBook.Clip.Throw : bash ? MoveBook.Clip.Bash : MoveBook.Clip.Spell, thrown ? u < 0.5f ? u * 36 : 18 + (u - 0.5f) * 44 : bash ? u * 25 : u * 46, false, Ease(l.Use), (1 - w) * (thrown ? 0.6f : 0.9f)); }
            // cuts: up to the left, and back again
            bool cuts = r.Hold == Hold.Sword || r.Hold == Hold.Axe || r.Hold == Hold.Katana || r.Hold == Hold.Dagger; var k0 = cut ?? (cut = new float[MoveBook.Wide]); if (cuts && f > 0)
            {
                void Blade(float[] to, float much, float lower) { if (l.Left) { b.Mix(to, MoveBook.Clip.CutB, Cut(sw, 2, 9, 16), false, much, lower); b.Mix(to, MoveBook.Clip.CutA, 1, false, much * 0.8f * Ease((sw - 0.60f) / 0.38f), lower); } else { b.Mix(to, MoveBook.Clip.CutA, Cut(sw, 1, 6, 12), false, much, lower); b.Mix(to, MoveBook.Clip.CutB, 2, false, much * 0.8f * Ease((sw - 0.60f) / 0.38f), lower); } }
                Array.Copy(c, k0, c.Length); Blade(k0, 1, 0); Blade(c, f, (1 - w) * (r.Hold == Hold.Dagger ? 0.45f : 0.72f));
            } if (down > 0) b.Mix(c, MoveBook.Clip.Death, l.Fall * 60, false, down);

            // the blow: hips first, then chest and arm; a shot's force comes back through the shoulder
            float awake = 1 - down, step = sw < 0.16f ? Ease(sw / 0.16f) : sw < 0.42f ? 1 : 1 - Ease((sw - 0.42f) / 0.45f), bent = Pull(sw); bool bow = r.Hold == Hold.Bow, rod = r.Hold == Hold.Staff || r.Hold == Hold.Wand || r.Hold == Hold.Cast; float into = (bow ? sw < 0.07f ? 0.9f - 6 * sw : 0.48f - 0.85f * bent : step) * f * (1 - w) * awake, kick = (bow ? Bump(sw, 0.09f, 0.075f) : rod ? Bump(sw, 0.235f, 0.075f) : 0) * f * awake, settle = sw > 0.5f && sw < 1 ? Sin((sw - 0.5f) * 21) * (float)Math.Exp(-(sw - 0.5f) * 7) * f : 0;
            float strike = 0, wind = 0, thrust = rod || r.Hold == Hold.Spear || r.Hold == Hold.None ? Jab(sw) * f : 0; if (cuts) into = 0; else if (r.Hold == Hold.Claws) wind = Swing(sw, out strike) * (l.Left ? -1 : 1) * f; else if (bow) wind = -0.85f * f; else if (r.Hold == Hold.Spear) wind = (0.25f - 1.05f * Jab(sw)) * f; else if (rod) wind = (r.Hold == Hold.Cast ? 0 : -0.10f - 0.50f * Jab(sw)) * f;
            float duck = 0; Arms act = default; if (l.Use > 0) { act = Ability(l.Tool, l.UseAt, l.Time, out float turned, out duck); float u = Ease(l.Use); wind = Mathf.Lerp(wind, spell ? 0 : turned, u); duck *= spell ? 0 : u; } wind *= awake;
            float legsYaw = (Mathf.Clamp(l.Way.x * 0.95f, -1.0f, 1.0f) * w * (ahead < -0.35f ? -1 : 1) + (bow ? 0.55f : 0.30f) * f * (1 - w)) * awake, tilt = -l.Turned * (0.17f + 0.16f * run) * w, hipWind = wind * 0.40f * (1 - 0.6f * w), lean = l.Push * 0.16f + (r.Hunched ? 0.16f : 0) + r.Stoop * 0.6f;

            Turn hips = Quat(c, 3), spine = Quat(c, 7), chest = Quat(c, 11), neck = Quat(c, 15), head = Quat(c, 19); turn[Hips] = Turn.Euler(lean * 0.4f, legsYaw + hipWind, tilt * 0.5f) * hips; place[Hips] = r.Joint[Hips] + Row(c, 0) * leg + V(0, (cuts ? 0 : -0.022f * f) * awake - 0.016f * into - r.Low * 0.8f * (1 - 0.6f * w) * awake, 0.070f * into - 0.030f * kick + 0.010f * settle);
            Set(r, Spine, Turn.Euler(duck * 0.5f + lean * 0.4f + strike * 0.28f * f + thrust * 0.16f - kick * 0.15f + settle * 0.05f, -legsYaw * 0.5f + wind * 0.28f, tilt * 0.3f) * (hips.Back() * spine)); Set(r, Chest, Turn.Euler(duck * 0.5f + lean * 0.2f + strike * 0.22f * f + thrust * 0.12f - kick * 0.12f + settle * 0.04f, -legsYaw * 0.5f + wind * 0.52f, tilt * 0.2f) * (spine.Back() * chest));
            float nod = -lean * 0.8f - duck * 0.6f - strike * 0.28f * f - thrust * 0.18f + kick * 0.20f, back = -(wind * 1.02f) + l.Turned * 0.22f * w; Set(r, Neck, Turn.Euler(nod * 0.45f, back * 0.45f, -tilt * 0.4f) * (chest.Back() * neck)); Set(r, Head, Turn.Euler(nod * 0.55f, back * 0.55f, -tilt * 0.4f) * (neck.Back() * head)); if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(0.12f * Math.Max(0, strike) * f + 0.10f * hurt + 0.10f * down + (spell ? 0.10f * Ease(l.Use) : 0), 0, 0));
            // feet where the walker's were, on this body's ground
            var facing = Turn.Yaw(legsYaw); float longer = 1 + 0.25f * Mathf.Clamp01((v - 6) / 6) * w; for (int k = 0; k < 2; k++)
            {
                int hip = k == 0 ? RThigh : LThigh, o = 43 + k * 6; float m = k == 0 ? 1 : -1; var g = Row(c, o); var foot = facing * V(g.x * leg, 0, g.z * leg * longer); foot.y = r.Joint[hip + 2].y + g.y * leg; if (down < 1) foot.x += m * (0.010f + 0.05f * r.Wide * (1 - w)) * awake; if (into > 0 && m < 0) foot += V(0, sw < 0.16f ? 0.045f * Sin(Math.PI * sw / 0.16f) : 0, 0.110f * into); if (f > 0 && !cuts) foot += V(0, 0, (m > 0 ? -1 : 1) * 0.045f * f * (1 - w) * awake);
                Reach(r, hip, hip + 1, hip + 2, foot, facing * Row(c, o + 3)); turn[hip + 2] = Turn.Yaw(m * 0.16f * (1 - 0.8f * w) * awake) * facing * Quat(c, 23 + k * 4);
            }
            // hands: the free one as the walker's, the other as what it holds wants it
            var free = new Arms { Right = r.Joint[RArm] + Row(c, 31) * armLong, RPole = Row(c, 34), Left = r.Joint[LArm] + Row(c, 37) * armLong, LPole = Row(c, 40), Blade = V(0.1f, 0.35f, 1) }; float twoIdle = 0; bool both = r.Hold == Hold.Katana, armed = r.Hold != Hold.None && r.Hold != Hold.Cast && r.Hold != Hold.Claws, shield = r.Shield || l.Shield; var arms = free; if (armed || shield)
            {
                var hold = Rest(r, l, l.Phase * 2 * Mathf.PI, w, run, breath); float two = 0; if (w < 1) { float when = l.Time / 11 + l.Seed * 3.7f; int k = (int)Math.Floor(when); float t = Ease((when - k - 0.90f) * 10); int one = Kind(k, l.Seed), next = Kind(k + 1, l.Seed); hold = Mix(Mix(Idle(r, l, one, breath), Idle(r, l, next, breath), t), hold, w); two = Mathf.Lerp(Both(r.Hold, one, shield) ? 1 : 0, Both(r.Hold, next, shield) ? 1 : 0, t) * (1 - w); } if (armed && !bow) { arms.Right = hold.Right; arms.RPole = Vector3.Lerp(hold.RPole, V(0.40f, -0.75f, -0.55f), rod ? 0.8f : 0.3f); } arms.Blade = hold.Blade; if (both) two = Mathf.Max(two, w); twoIdle = shield ? 0 : two; if (bow || shield) two = 1; if (two > 0) { arms.Left = Vector3.Lerp(arms.Left, hold.Left, two); arms.LPole = Vector3.Lerp(arms.LPole, hold.LPole, two); }
            }
            { float broad = Mathf.Clamp(0.026f + 0.24f * (r.Joint[RArm].x / 0.118f - 1), 0.012f, 0.075f) * (1 - down); if (!armed || bow) { arms.Right.x += broad; arms.RPole.x += 0.35f; } if (!bow && !both && !shield) { arms.Left.x -= broad; arms.LPole.x -= 0.35f; } } // broad shoulders and plate keep the arms off the body
            if (cuts && f > 0) { var o = new Arms { Right = r.Joint[RArm] + Row(k0, 31) * armLong, RPole = Row(k0, 34), Left = r.Joint[LArm] + Row(k0, 37) * armLong, LPole = Row(k0, 40), Blade = Row(k0, 55) }; if (both) { o.Left = o.Right - o.Blade.normalized * 0.068f + V(-0.012f, 0, 0); o.LPole = V(-0.7f, -0.5f, -0.4f); } else if (shield) { o.Left = arms.Left; o.LPole = arms.LPole; } arms = Mix(arms, o, f); }
            else if (f > 0) arms = Mix(arms, Blow(r, l, sw), f * (bow ? 1 : 1 - 0.38f * Ease((sw - 0.46f) / 0.20f) * (1 - Ease((sw - 0.80f) / 0.20f)))); if (kick > 0.01f) { var push = V(0, 0.018f, -0.045f) * kick; arms.Right += bow ? V(0.02f, 0.01f, -0.05f) * kick : push; arms.Left += bow ? V(-0.012f, -0.012f, 0.012f) * kick : r.Hold == Hold.Wand ? V(0, 0, 0) : push; }
            if (l.Use > 0) { if (spell) { var keep = arms; arms = Mix(arms, free, Ease(l.Use)); arms.Right = keep.Right; arms.RPole = keep.RPole; arms.Blade = keep.Blade; } else arms = Mix(arms, act, Ease(l.Use)); } if (down > 0) { var blade = Vector3.Lerp(arms.Blade, V(1, 0.1f, 0.2f), down); arms = Mix(arms, free, down); arms.Blade = blade; }
            bool long_ = r.Hold == Hold.Staff || r.Hold == Hold.Spear || both; Hands(r, l, arms, f, long_ ? Mathf.Lerp(twoIdle, 1, f) * (1 - Ease(l.Use)) * awake : 0); Loose(r, l, w, run); Look(r, l);
        }
    }
}
