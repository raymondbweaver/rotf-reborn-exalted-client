using System;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What monsters keep in mind besides: worked out in FiguresMonsterMind.cs from what the game says.</summary>
    public partial class Life
    {
        public float Coil, Snap; // drawn back for a blow, 0 to 1; flung forward in it, 0 to 1
        public float Aim, AimUp, Threat, Stagger, Uncoil, Run; public int Style; /* which blow it is; Aim: where it looks, against its body; Threat: it shows its teeth; Run: how far it has gone, in its own lengths */ public Vector3 HurtWay = new Vector3(0, 0, -1); // the way the last blow went, in its own space
        public byte End; /* how it dies: 0 falls, 1 crumbles, 2 becomes mist, 3 becomes a puddle */ public float Gone; // seconds since
    }

    public static partial class Motion
    {
        private static Turn Round(Vector3 axis, float a) { float c = Cos(a), s = Sin(a), t = 1 - c; axis = Statue.Unit(axis, Vector3.right); float x = axis.x, y = axis.y, z = axis.z; return new Turn(new Vector3(t * x * x + c, t * x * y + s * z, t * x * z - s * y), new Vector3(t * x * y - s * z, t * y * y + c, t * y * z + s * x), new Vector3(t * x * z + s * y, t * y * z - s * x, t * z * z + c)); }
        /// <summary>Comes and goes: short outbursts between long calm, each creature and each snake at its own time.</summary>
        private static float Burst(double t, float rare = 0.9f) => Mathf.Clamp01((Sin(t) - rare) / (1 - rare));

        /// <summary>Hunched things with arms and claws, on two legs or on a snake's coil. They were modelled lying in wait; everything here is what they do besides.</summary>
        private static void Fiend(Rig r, Life l)
        {
            float w = l.Walk, c = Ease(l.Coil), s = l.Snap, h = l.Hurt * l.Hurt, st = l.Stagger, down = Ease(l.Fall * 1.05f), breath = Sin(l.Time * 1.55 + l.Seed), sway = Sin(l.Time * 0.62 + l.Seed * 1.7), rear = l.Threat; bool coil = r.Legs.Length == 0; Vector3 hw = l.HurtWay; float still = 1 - Mathf.Clamp01(c + s); if (down > 0) { c *= 1 - down; s *= 1 - down; rear *= 1 - down; }
            int style = l.Style % 3; if (r.Hold != Hold.Claws && r.Hold != Hold.Cast) style = 1; float side = style == 1 ? 1 : style == 2 ? -1 : 0, twist = side * (0.55f * c - 0.70f * s), aim = Mathf.Clamp(l.Aim, -1.1f, 1.1f) * (1 - down), hit = Mathf.Min(1.5f, l.Hurt * (0.35f + 0.75f * l.Hurt) + 0.85f * st);
            // the root: sinks and draws back, then is thrown forward
            var root = r.Joint[0] + V(0.012f * sway * still, 0.006f * breath + (coil ? 0.075f : -0.030f) * c + 0.030f * s + 0.025f * rear, -0.090f * c + 0.235f * s) + hw * (0.125f * hit) - V(0, 0.045f * hit, 0); float lean = 0;
            if (r.Hover > 0) root.y += r.Hover * Sin(l.Time * 1.5 + l.Seed) * (1 - down); if (!coil) Stand(r, l, w, c, s, hit, down, ref root, out lean);
            else { root.y -= down * (r.Joint[0].y - 0.10f); root.z += down * 0.05f; place[0] = root; turn[0] = Turn.Euler(-0.10f * c + 0.12f * s + 0.06f * w + down * 0.55f, aim * 0.12f + 0.16f * w * Sin(l.Run * 4.2), 0.05f * sway * still + down * 0.45f); }
            float nod = hw.z * 0.50f * hit, roll = -hw.x * 0.50f * hit;
            Set(r, r.Spine[0], Turn.Euler(0.030f * breath - 0.44f * c + 0.24f * s - 0.16f * rear + nod * 0.7f + down * (coil ? 0.62f : 0.30f) + lean * 0.5f, aim * 0.16f + twist * 0.4f, 0.05f * sway * still + roll * 0.7f + 0.10f * h * Sin(l.Time * 31) + down * 0.25f));
            Set(r, r.Spine[1], Turn.Euler(0.022f * breath - 0.36f * c + 0.20f * s - 0.18f * rear + nod + down * (coil ? 0.36f : 0.25f) + lean * 0.5f, aim * 0.20f + twist * 0.6f, 0.04f * Sin(l.Time * 0.62 + l.Seed * 1.7 - 0.7) * still + roll + side * 0.10f * (s - c)));
            float shake = l.Threat * Sin(l.Time * 23) * 0.05f; Set(r, r.Neck, Turn.Euler(0.42f * c - 0.26f * s + 0.16f * rear - nod * 0.4f - 0.02f * breath + down * 0.2f, aim * 0.28f - twist * 0.5f, -roll * 0.4f - 0.05f * sway * still));
            Set(r, r.Head, Turn.Euler(0.36f * c - 0.32f * s + 0.12f * rear + l.AimUp - nod * 0.7f - lean * 0.7f + 0.03f * Sin(l.Time * 0.9 + l.Seed) + down * 0.15f, aim * 0.36f - twist * 0.5f + shake, roll * 0.9f + (0.10f + 0.06f * Sin(l.Time * 0.41 + l.Seed)) * still * (l.Seed % 1.3f > 0.65f ? 1 : -1) * (1 - down) + down * 0.5f));
            if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(-0.10f + 0.05f * breath + 0.14f * c + 0.42f * s + 0.38f * rear + 0.40f * h + 0.15f * down, 0, 0));
            Claw(r, l, 0, 1, c, s, w, breath, rear, down, style); Claw(r, l, 5, -1, c, s, w, breath, rear, down, style);
            for (int i = 0; i < r.Hang.Length; i++) { float t = l.Time * 2.6f + i * 1.9f + l.Seed; Set(r, r.Hang[i], turn[r.Parent[r.Hang[i]]].Back() * Turn.Euler(l.Loose.x * 0.5f + 0.06f * Sin(t) - 0.5f * s + 0.35f * c + 0.3f * h * Sin(t * 5), 0, l.Loose.y * 0.6f + 0.08f * Sin(t * 0.8) + 0.4f * h * Sin(t * 4.3))); } // plumb, and swinging
            Vipers(r, l, c, s, h, down); if (coil && r.Hover <= 0) Coils(r, l, c, s, down); else Tails(r, l, w); Wings(r, l, w); if (r.Extra >= 0) { int e = r.Extra; Set(r, e, Turn.Euler(0.10f + l.Loose.x * 0.50f + 0.03f * capes - 0.25f * s + 0.2f * c, 0, l.Loose.y * 0.4f - twist * 0.2f)); Set(r, e + 1, Turn.Euler(l.Loose.x * 0.35f + 0.05f * capes - 0.2f * s, 0, l.Loose.y * 0.3f)); Set(r, e + 2, Turn.Euler(l.Soft.x * 0.45f - 0.07f * capes, 0, l.Soft.y * 0.5f)); }
        }

        /// <summary>An arm: at is where its five bones begin in Hands, m its side.</summary>
        private static void Claw(Rig r, Life l, int at, float m, float c, float s, float w, float breath, float rear, float down, int style)
        {
            int U = r.Hands[at], F = r.Hands[at + 1], H = r.Hands[at + 2], G = r.Hands[at + 3], T = r.Hands[at + 4], chest = r.Parent[U]; Vector3 a = r.Joint[U], e = r.Joint[F], h = r.Joint[H]; float reach = (e - a).magnitude + (h - e).magnitude; double t = l.Time * 1.1 + l.Seed + m * 1.3; bool mine = style == 0 || (style == 1) == (m > 0);
            var o = h + V(0.010f * Sin(t * 0.9), 0.013f * Sin(t) + 0.004f * breath, 0.012f * Sin(t * 0.7 + 1)) + V(m * 0.05f, 0.09f, 0.03f) * rear; float p = l.Phase * 2 * Mathf.PI; o += V(0, 0.02f * Sin(p * 2), -m * 0.075f * Sin(p)) * w * (r.Legs.Length > 0 ? 1 : 0.3f);
            // drawn in beside the head, then out: a thrust with both, or a wide rake with one
            if (style == 0) { o = Vector3.Lerp(o, a + V(m * 0.030f, 0.020f, 0.175f) * (reach / 0.33f), c); o = Vector3.Lerp(o, a + V(m * 0.050f, 0.030f + 0.02f * m, 0.325f) * (reach / 0.33f), s); }
            else if (mine) { o = Vector3.Lerp(o, a + V(m * 0.150f, 0.215f, -0.110f) * (reach / 0.33f), c); float q = Mathf.Clamp01(s); o = Vector3.Lerp(o, a + V(-m * 0.150f, -0.120f, 0.265f) * (reach / 0.33f), q); if (q > 0 && q < 1 && c < 0.05f) o += V(m * 0.10f, 0.06f, 0.06f) * (4 * q * (1 - q)) * (reach / 0.33f); }
            else { o = Vector3.Lerp(o, a + V(m * 0.10f, -0.05f, 0.20f) * (reach / 0.33f), c); o = Vector3.Lerp(o, a + V(m * 0.17f, -0.10f, -0.13f) * (reach / 0.33f), s); }
            if (down > 0) o = Vector3.Lerp(o, a + V(m * 0.12f, -0.06f - 0.05f * m, 0.24f) * (reach / 0.33f), down); float hit = l.Hurt * l.Hurt; o += V(-m * 0.02f, 0.05f, 0.03f) * hit;
            var goal = place[chest] + turn[chest] * (o - r.Joint[chest]); if (goal.y < 0.03f) goal.y = 0.03f; var bent = Pole(a, e, h, V(m, 0, -1)); Reach(r, U, F, H, goal, turn[chest] * Vector3.Lerp(bent, V(m * 0.9f, 0.25f, -0.35f), 0.5f * (c + s) * (style == 0 ? 0.5f : 1)));
            var fo = r.Joint[G] - h; var pn = r.Joint[T] - h; pn -= fo * (Vector3.Dot(pn, fo) / fo.sqrMagnitude); var axis = Vector3.Cross(fo, pn); float grip = 0.12f * Sin(t * 1.7) + 0.16f, cock = 0.35f * rear + 0.3f * l.Hurt - 0.18f * c * (mine ? 1 : 0.4f) + 0.35f * s * (style == 0 ? -1.4f : 1); turn[H] = turn[F] * Round(axis, cock + 0.08f * Sin(t * 1.3) + 0.5f * down); // back of the hand first, then the flick
            Set(r, G, Round(axis, grip + 0.42f * rear + 0.35f * l.Hurt * l.Hurt + 0.75f * c * (style == 0 ? 1 : 0.4f) + (mine ? style == 0 ? -0.65f : 0.35f : 0.2f) * s + 0.55f * down)); Set(r, T, Round(axis, 0.5f * grip - 0.2f * rear + 0.3f * c - 0.25f * s + 0.3f * down));
        }

        /// <summary>Four legs, and birds on two or on their wings.</summary>
        private static void Beast(Rig r, Life l)
        {
            if (r.Legs.Length > 4 && r.Hover <= 0) { Crawl(r, l); return; }
            Pace(r, l.Speed, out _, out float reach, out float stand); float w = l.Walk, a = l.Phase * 2 * Mathf.PI, breath = Sin(l.Time * 2.1 + l.Seed), c = Ease(l.Coil), s = l.Snap, down = Ease(l.Fall * 1.05f), hit = l.Hurt * l.Hurt + 0.6f * l.Stagger, rear = l.Threat, run = Mathf.Clamp01((l.Speed / Math.Max(0.05f, r.Stride) - 3) / 5) * w, u = r.Stride; Vector3 hw = l.HurtWay; bool flies = r.Hover > 0, four = r.Legs.Length == 4; if (down > 0) { c *= 1 - down; s *= 1 - down; rear *= 1 - down; } float still = (1 - w) * (1 - Mathf.Clamp01(c + s)), side = l.Seed % 1.1f > 0.55f ? 1 : -1;
            var body = r.Joint[0] + V(0.02f * Sin(l.Time * 0.6 + l.Seed) * still * u, (Cos(a * 2) * 0.05f * w + breath * 0.010f * still) * u * r.Bob - (0.17f * c + 0.05f * rear) * u + 0.13f * s * u - 0.07f * hit * u, (-0.28f * c + 0.72f * s) * u) + hw * (0.16f * hit * u); if (flies) body.y += r.Hover * Sin(l.Time * (r.Flap > 0 ? r.Flap * 6.28 : 1.8) + l.Seed + 2.4) * (1 - down); body.y -= down * (r.Joint[0].y - u * (flies ? 0.18f : 0.24f));
            place[0] = body; turn[0] = Turn.Euler(Sin(a * 2 + 1) * 0.05f * w * r.Bob * (1 + run) + (0.12f * c - 0.24f * s) * (four ? 1 : -1) + (flies ? 0.25f * w : 0) + hw.z * 0.14f * hit, Sin(a) * 0.04f * w + 0.10f * Mathf.Clamp(l.Aim, -1, 1) * still, Sin(a) * 0.05f * w * r.Bob - l.Way.x * 0.15f * w * (flies ? 1 : 0.2f) - hw.x * 0.22f * hit + side * down * 1.38f);
            for (int i = 0; i < r.Spine.Length; i++) Set(r, r.Spine[i], Turn.Euler(Sin(a * 2 + 2 - i) * 0.06f * (0.4f * w + run) + breath * 0.010f - 0.05f * c - 0.10f * s, -l.Turned * 0.15f + l.Aim * 0.12f * (1 - down), 0));
            float look = Mathf.Clamp(l.Aim, -1.1f, 1.1f) * (1 - down), scan = 0.12f * Sin(l.Time * 0.4 + l.Seed * 3) * still; if (r.Neck >= 0) Set(r, r.Neck, Turn.Euler(0.06f * Sin(a * 2) * w + 0.03f * breath - 0.42f * c + 0.38f * s + 0.30f * rear + hw.z * 0.25f * hit + down * 0.25f, look * 0.40f + scan + l.Turned * 0.15f, 0));
            if (r.Head >= 0) Set(r, r.Head, Turn.Euler(-0.06f * Sin(a * 2) * w + 0.30f * c - 0.40f * s - 0.26f * rear + l.AimUp * 0.7f + 0.05f * Sin(l.Time * 0.7 + l.Seed) * still, look * 0.42f + scan * 0.6f + 0.05f * rear * Sin(l.Time * 27), (0.12f * Sin(l.Time * 0.33 + l.Seed) * still) - side * down * 0.35f)); if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(-0.10f + 0.04f * breath + 0.25f * c + 0.50f * s * (1 - 0.6f * Mathf.Clamp01(s * 6 - 5)) + 0.22f * rear + 0.4f * l.Hurt * l.Hurt + 0.12f * w * run + 0.15f * down, 0, 0));
            for (int i = 0; i < r.Legs.Length; i++)
            {
                var g = r.Legs[i]; bool front = four && i < 2; var q = Step(l.Phase + g.Phase, stand); float fid = Burst(l.Time * 0.6 + i * 2.4 + l.Seed * 5, 0.975f) * still; var foot = g.Home + l.Way * (reach * q.x * w * g.Reach) + V(0, (q.y * 0.26f * (1 + 0.5f * run) * w + fid * 0.12f) * u * g.Lift, 0); if (front) foot += V(0, 0.55f * s * (1 - 0.6f * s), 0.62f * s) * u + V(0, 0, 0.14f * c) * u; else if (four) foot += V(0, 0, -0.10f * c + 0.06f * s) * u;
                if (flies) foot = body + turn[0] * (g.Home - r.Joint[0] + V(0, -0.02f * down, (-0.2f * w + 0.35f * s) * u)); if (down > 0 && !flies) foot = Vector3.Lerp(foot, body + turn[0] * (V(g.Home.x, g.Home.y - r.Joint[0].y, g.Home.z) * 0.72f + V(0, 0, (front ? 0.22f : -0.12f) * u)), down);
                if (foot.y < g.Home.y && !flies) foot.y = g.Home.y; Reach(r, g.Hip, g.Knee, g.Foot, foot, turn[0] * g.Pole); turn[g.Foot] = Turn.Nod(q.z * w * 0.6f - (front ? 0.5f * s : 0)); if (down > 0) turn[g.Foot] = turn[g.Knee];
            }
            Tails(r, l, w); Wings(r, l, w); if (r.Weapon >= 0) Set(r, r.Weapon, Turn.Euler(0.8f * s - 0.6f * c, 0, 0)); if (r.Off >= 0) Set(r, r.Off, Turn.Euler(0.5f * s, 0, 0)); if (r.Hang.Length > 0) foreach (int h in r.Hang) Set(r, h, turn[r.Parent[h]].Back() * Turn.Euler(l.Loose.x * 0.6f + 0.05f * Sin(l.Time * 2 + h), 0, l.Loose.y * 0.6f));
        }

        // ---- snakes and worms: the lifted part from the ground forward to the head, the rest a wave that runs back
        private static void Serpent(Rig r, Life l)
        {
            float w = l.Walk, c = Ease(l.Coil), s = l.Snap, down = Ease(l.Fall * 1.1f), hit = l.Hurt * l.Hurt + 0.6f * l.Stagger, rear = l.Threat, breath = Sin(l.Time * 1.7 + l.Seed); Vector3 hw = l.HurtWay; double t = l.Time * (1.2 - 0.9 * w) + l.Run * 9; if (down > 0) { c *= 1 - down; s *= 1 - down; rear *= 1 - down; } float look = Mathf.Clamp(l.Aim, -1.1f, 1.1f) * (1 - down);
            place[0] = r.Joint[0] + V(0, 0, -0.07f * c + 0.22f * s) + hw * (0.05f * hit); turn[0] = Turn.Yaw(0.10f * Sin(t) * (0.5f + w)); if (r.Hover > 0) place[0].y += r.Hover * Sin(l.Time * 1.5 + l.Seed) * (1 - down); int n = r.Spine.Length;
            for (int i = 0; i < n; i++) { bool low = i < (n + 1) / 2; Set(r, r.Spine[i], Turn.Euler(-0.03f * breath + (low ? -0.42f : 0.36f) * c + (low ? 0.52f : -0.18f) * s + (low ? -0.16f : 0.10f) * rear + hw.z * 0.22f * hit + down * (low ? 0.75f : 0.18f), look / n * 0.55f + 0.14f * r.Wave * Sin(t - i * 0.9) * (0.6f + 0.4f * w) * (1 - s), 0.05f * Sin(t * 0.8 - i) - hw.x * 0.22f * hit + down * 0.30f)); }
            if (r.Head >= 0) Set(r, r.Head, Turn.Euler(0.12f * c - 0.62f * s + breath * 0.04f + l.AimUp - 0.35f * down, look * 0.45f - 0.14f * r.Wave * Sin(t - n * 0.9) * (1 - s) + 0.05f * rear * Sin(l.Time * 25), 0)); if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(-0.18f + 0.35f * c + 0.75f * s + 0.40f * rear + 0.4f * l.Hurt + 0.2f * down, 0, 0));
            for (int i = 0; i < r.Tail.Length; i++) Set(r, r.Tail[i], Turn.Yaw(0.20f * r.Wave * Sin(t * (1 + 0.3 * (1 - w)) - i * 0.95 + 1) * (0.45f + 0.8f * w) * (1 - down * 0.6f) + (i > r.Tail.Length - 3 ? 0.18f * Math.Max(c, rear) * Sin(l.Time * 38 + i) : 0))); Wings(r, l, w); if (r.Weapon >= 0) Set(r, r.Weapon, Turn.None);
        }

        // ---- slimes, eyes, spirits, flames, trees: squeezed and stretched, or floating
        private static void Soft(Rig r, Life l)
        {
            float w = l.Walk, c = Ease(l.Coil), s = l.Snap, down = Ease(l.Fall), hit = l.Hurt * l.Hurt + 0.6f * l.Stagger, h = l.Hurt * l.Hurt, a = l.Phase * 2 * Mathf.PI, rear = l.Threat; Vector3 hw = l.HurtWay; bool puddle = l.End == 3, firm = r.Bob < 0.5f && !r.Floats; if (down > 0) { c *= 1 - down; s *= 1 - down; } float soft = firm ? 0.3f : 1;
            float sq = r.Floats ? 0.02f * Sin(l.Time * 2 + l.Seed) : (0.045f * Sin(l.Time * 2.3 + l.Seed) * (1 - w) + 0.15f * Sin(a) * w * r.Bob) * soft; sq += (-0.24f * c + 0.20f * s * (1 - 0.4f * s) - 0.20f * hit + 0.08f * h * Sin(l.Time * 34)) * soft - (puddle ? 0.93f : r.Floats ? 0.35f : firm ? 0 : 0.6f) * down; float y = Math.Max(0.065f, 1 + sq), x = puddle ? Mathf.Lerp(1 / (float)Math.Sqrt(Math.Max(0.3f, y)), 1.75f, down) : 1 / (float)Math.Sqrt(Math.Max(0.25f, y));
            float hop = r.Floats ? r.Hover * Sin(l.Time * 1.6 + l.Seed) * (1 - down) - (l.End == 2 ? 0 : down * r.Joint[0].y * 0.62f) : Math.Max(0, Sin(a)) * 0.10f * w * r.Bob, back = firm ? 0.5f : 1; float side = l.Seed % 1.1f > 0.55f ? 1 : -1; var q = Turn.Euler(l.Way.z * 0.16f * w * back + (-0.24f * c + 0.34f * s) * back + hw.z * 0.26f * hit + (firm ? 0.25f * down : 0), r.Floats && r.Head < 0 ? l.Aim * 0.7f * (1 - down) : 0.25f * Mathf.Clamp(l.Aim, -1, 1) * (1 - down), -l.Way.x * 0.16f * w * back - hw.x * 0.26f * hit + 0.035f * Sin(l.Time * 1.1 + l.Seed) * (1 - down) + (firm ? side * 1.42f * down : r.Floats && !puddle ? side * 0.5f * down : 0) + (firm ? 0.05f * Sin(a) * w : 0));
            turn[0] = new Turn(q.X * x, q.Y * y, q.Z * x); place[0] = r.Joint[0] + V(0, hop, (-0.12f * c + 0.27f * s) * back) + hw * (0.07f * hit); if (!r.Floats) place[0].y = r.Joint[0].y * y + hop + (firm ? 0.10f * down : 0);
            for (int i = 0; i < r.Spine.Length; i++) { float t = l.Time * 1.9f * r.Wave - i * 0.7f + l.Seed; Set(r, r.Spine[i], Turn.Euler(0.08f * Sin(t) + l.Loose.x * 0.10f + (firm ? -0.22f * c + 0.28f * s : 0.12f * c - 0.16f * s), 0.05f * Sin(t * 0.7) + (firm ? 0.3f * l.Aim * (1 - down) : 0), 0.08f * Sin(t * 0.9 + 1) + l.Loose.y * 0.10f)); }
            if (r.Head >= 0) Set(r, r.Head, Turn.Euler(0.04f * Sin(l.Time * 1.3 + l.Seed) + l.AimUp * (1 - down) - 0.22f * c + 0.16f * s, Mathf.Clamp(l.Aim, -1.0f, 1.0f) * 0.75f * (1 - down) + 0.05f * Sin(l.Time * 0.5 + l.Seed * 2), 0.06f * Sin(l.Time * 0.37 + l.Seed))); if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(0.02f + 0.05f * Sin(l.Time * 2.2) + 0.25f * c + 0.65f * s + 0.35f * rear + 0.3f * h, 0, 0));
            // arms of a kraken, roots, tentacles: chains of three, each on its own beat; they gather and are flung out
            for (int i = 0; i < r.Tail.Length; i++) { int k = i % 3; var root = r.Joint[r.Tail[i - k]] - r.Joint[0]; float out_ = Mathf.Clamp(root.x * 7, -1, 1), t = l.Time * 1.7f * r.Wave + i / 3 * 1.9f - k * 0.8f + l.Seed, limp = 1 - 0.8f * down; Set(r, r.Tail[i], Turn.Euler(0.17f * Sin(t) * (1 + 0.4f * k) * limp + l.Loose.x * 0.15f + 0.30f * c * (k == 0 ? -0.6f : 1) - 0.62f * s * (k == 0 ? 1.1f : 0.35f) + 0.22f * down, 0, 0.17f * Sin(t * 0.83 + 1.3) * (1 + 0.4f * k) * limp + l.Loose.y * 0.15f + out_ * (0.35f * c - 0.15f * s) + 0.3f * h * Sin(t * 9))); }
            Wings(r, l, w); if (r.Extra == 1) // lids: a blink now and then, narrowed when it gathers, torn open when it strikes
            { float shut = Math.Max(Burst(l.Time * 0.55 + l.Seed * 3, 0.985f), Math.Max(0.62f * c, Math.Max(0.9f * h, down))) - 0.30f * s, ay = Mathf.Clamp(l.Aim, -1, 1) * 0.30f * (1 - down); Set(r, r.Weapon, Turn.Euler(0.52f * shut + l.AimUp * 0.5f, ay, 0)); Set(r, r.Off, Turn.Euler(-0.46f * shut + l.AimUp * 0.5f, ay, 0)); return; }
            if (r.Weapon >= 0) Follow(r, r.Weapon); if (r.Off >= 0) Follow(r, r.Off); if (r.Extra == 2) // blocks that part and slam together
            { for (int i = 0; i < r.Hang.Length; i++) { int b = r.Hang[i]; var o = r.Joint[b] - r.Joint[0]; float t = l.Time * 1.1f + i * 0.9f + l.Seed, apart = 0.025f + 0.020f * Sin(t) + 0.34f * c - 0.03f * s + 0.16f * hit; Set(r, b, Turn.Euler(0.22f * c * Sin(i * 2.1) + 0.12f * h * Sin(t * 20), 0.30f * c * Cos(i * 1.7), 0.22f * c * Sin(i * 3.3))); place[b] += turn[0] * (o * apart); } return; }
            for (int i = 0; i < r.Hang.Length; i++) Set(r, r.Hang[i], Turn.Euler(0.08f * Sin(l.Time * 2 + i), 0, 0.08f * Sin(l.Time * 1.6 + i * 2)));
        }

        /// <summary>Crabs, spiders, scorpions: feet stay where they were set down while the body sways, rears and lunges over them.</summary>
        private static void Crawl(Rig r, Life l)
        {
            Pace(r, l.Speed, out _, out float reach, out float stand); float w = l.Walk, a = l.Phase * 2 * Mathf.PI, c = Ease(l.Coil), s = l.Snap, down = Ease(l.Fall), breath = Sin(l.Time * 1.9 + l.Seed), hit = l.Hurt * l.Hurt + 0.6f * l.Stagger, u = r.Stride / 0.24f, rear = l.Threat; Vector3 hw = l.HurtWay; if (down > 0) { c *= 1 - down; s *= 1 - down; rear *= 1 - down; } bool claws = r.Hands.Length > 0, tail = r.Tail.Length > 3; float still = (1 - w) * (1 - Mathf.Clamp01(c + s));
            var body = r.Joint[0] + V(0.010f * Sin(l.Time * 0.7 + l.Seed) * still + 0.006f * Sin(a) * w, (0.006f * breath * still + 0.008f * Sin(a * 2 + 0.8) * w - 0.050f * c + 0.030f * s + 0.045f * rear - 0.035f * hit), -0.095f * c + 0.230f * s) * u + hw * (0.055f * hit * u); body.y -= down * (r.Joint[0].y - 0.085f);
            place[0] = body; turn[0] = Turn.Euler(-0.24f * c + 0.16f * s - 0.22f * rear + 0.025f * Sin(a * 2) * w + hw.z * 0.24f * hit, 0.10f * Sin(l.Time * 0.5 + l.Seed * 2) * still + 0.04f * Sin(a) * w, 0.035f * Sin(a + 0.5) * w - hw.x * 0.26f * hit + 0.02f * breath * still + down * (l.Seed > 3 ? 0.34f : -0.34f)); float look = Mathf.Clamp(l.Aim, -0.5f, 0.5f) * (1 - down);
            if (r.Head >= 0) Set(r, r.Head, Turn.Euler(0.10f * c - 0.05f * s, look * 0.5f, 0)); if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(0.06f * Sin(l.Time * 5.3 + l.Seed) - 0.50f * c + 0.35f * s - 0.40f * rear, 0, 0));
            if (tail) for (int i = 0; i < r.Tail.Length; i++) { float t = l.Time * 1.4f - i * 0.6f + l.Seed; Set(r, r.Tail[i], Turn.Euler(0.03f * Sin(t) - 0.13f * c + (i < 2 ? 0.30f : 0.26f) * s - 0.05f * rear - 0.10f * down * (i + 1) * 0.5f, (0.05f * Sin(t * 0.8) + look * 0.06f) * (1 - s), 0.05f * Sin(t * 0.6 + 1) + down * 0.10f)); }
            else for (int i = 0; i < r.Tail.Length; i++) Set(r, r.Tail[i], Turn.Euler(0.05f * breath * still + 0.30f * c - 0.22f * s + 0.25f * rear + 0.05f * Sin(a * 2 + 1.2) * w, 0.06f * Sin(a - 0.8) * w, 0));
            for (int i = 0; i < r.Legs.Length; i++)
            {
                var g = r.Legs[i]; var q = Step(l.Phase + g.Phase, stand); float fid = Burst(l.Time * 0.7 + i * 2.39 + l.Seed * 4, 0.96f) * still; var way = g.Home + l.Way * (reach * q.x * w * g.Reach); var foot = way + V(0, (q.y * 0.070f * w + fid * 0.045f) * u * g.Lift, 0); bool front = i < 2; if (front && !claws) { float m = g.Home.x > 0 ? 1 : -1; foot = Vector3.Lerp(foot, r.Joint[0] + V(m * 0.20f, 0.30f, 0.28f) * u, Mathf.Clamp01(c * 0.95f + rear)); foot = Vector3.Lerp(foot, V(m * 0.11f, 0.05f, 0.62f) * u, s); }
                if (down > 0) { float m = g.Home.x > 0 ? 1 : -1, wait = Mathf.Clamp01(down * 1.5f - 0.10f * (i % 4)); foot = Vector3.Lerp(foot, body + V(g.Home.x * 0.38f, 0.10f + 0.03f * (i % 3), g.Home.z * 0.38f), wait); } // the legs curl in
                Reach(r, g.Hip, g.Knee, g.Foot, foot, Vector3.Lerp(g.Pole, turn[0] * g.Pole, 0.5f)); turn[g.Foot] = turn[g.Knee];
            }
            if (claws) for (int k = 0; k < 2; k++)
            {
                int U = r.Hands[k * 5], F = r.Hands[k * 5 + 1], H = r.Hands[k * 5 + 2], D = r.Hands[k * 5 + 3]; float m = k == 0 ? 1 : -1; int style = l.Style % 3; bool mine = style == 0 || (style == 1) == (m > 0); double t = l.Time * 0.9 + l.Seed + k * 2.1; Vector3 a0 = r.Joint[U], h = r.Joint[H]; float span = ((r.Joint[F] - a0).magnitude + (h - r.Joint[F]).magnitude) / 0.33f; float open = 0.16f + 0.14f * Sin(t * 1.7) + 0.35f * Burst(t * 0.9, 0.8f);
                var o = h + V(0.012f * Sin(t), 0.016f * Sin(t * 1.3), 0.010f * Sin(t * 0.8)) + V(m * 0.02f, 0.10f, -0.03f) * rear + V(0, 0.012f * Sin(a * 2 + k * 3), 0) * w; if (mine) { o = Vector3.Lerp(o, a0 + V(m * 0.170f, 0.185f, 0.030f) * span, c); o = Vector3.Lerp(o, a0 + V(-m * 0.030f, -0.010f, 0.310f) * span, s); open = Mathf.Lerp(open, 0.75f, c); open = Mathf.Lerp(open, -0.10f, Mathf.Clamp01(s * 1.4f)); } else o = Vector3.Lerp(o, a0 + V(m * 0.20f, 0.05f, 0.05f) * span, 0.6f * (c + s)); o += V(m * 0.04f, 0.06f, -0.05f) * (hit * (1 - down)); if (down > 0) o = Vector3.Lerp(o, a0 + V(m * 0.10f, -0.13f, 0.18f) * span, down);
                var goal = place[0] + turn[0] * (o - r.Joint[0]); if (goal.y < 0.045f) goal.y = 0.045f; Reach(r, U, F, H, goal, turn[0] * Pole(a0, r.Joint[F], h, V(m, 0.3f, 0))); turn[H] = turn[0] * Turn.Euler(-0.55f * c * (mine ? 1 : 0.3f) + 0.10f * s - 0.4f * rear + 0.05f * Sin(t * 1.1), m * (0.30f * c - 0.10f * s) + 0.06f * Sin(t * 0.7), m * -0.25f * c); Set(r, D, Turn.Yaw(m * open));
            }
            for (int i = 0; i < r.Hang.Length; i++) { float t = l.Time * 2.2f + i * 1.7f; Set(r, r.Hang[i], turn[0].Back() * Turn.Euler(l.Loose.x * 0.5f + 0.05f * Sin(t), 0, l.Loose.y * 0.6f + 0.06f * Sin(t * 0.8))); } if (r.Weapon >= 0) Set(r, r.Weapon, Turn.Euler(0.5f * s, 0, 0)); if (r.Off >= 0) Set(r, r.Off, Turn.Euler(0.5f * s, 0, 0));
        }

        /// <summary>Snakes on a head, two bones each: they weave, rear up when their mistress draws back, and strike with her or on their own.</summary>
        private static void Vipers(Rig r, Life l, float c, float s, float h, float down)
        {
            for (int i = 0; i + 1 < r.Locks.Length; i += 2)
            {
                int A = r.Locks[i], Z = r.Locks[i + 1]; float k = i * 1.05f + l.Seed, t = l.Time * (1.25f + 0.45f * Sin(k * 3)) + k * 2; float own = Burst(l.Time * 0.83 + k * 2.7, 0.93f) * (1 - c) * (1 - down), late = Mathf.Clamp01(s * 1.5f - 0.5f * (0.5f + 0.5f * Sin(k * 5))), rise = c + 0.4f * l.Threat; // its own lunge
                var way = r.Joint[Z] - r.Joint[A]; float out_ = Mathf.Clamp(way.x * 9, -1, 1); turn[A] = turn[r.Parent[A]] * Turn.Euler(0.16f * Sin(t) - 0.45f * rise + 0.70f * late + 0.55f * own + 0.25f * h * Sin(t * 9) + 0.5f * down, 0.20f * Sin(t * 0.77 + 1) - out_ * 0.45f * late, 0.18f * Sin(t * 0.9 + 2) + out_ * 0.25f * rise - out_ * 0.4f * down); place[A] = place[r.Parent[A]] + turn[r.Parent[A]] * (r.Joint[A] - r.Joint[r.Parent[A]]);
                Set(r, Z, Turn.Euler(0.42f * Sin(t * 1.3 + 0.9) + 0.75f * rise - 0.95f * late - 0.70f * own + 0.3f * down, 0.48f * Sin(t * 1.05 + 2.2) - out_ * 0.35f * late, 0.35f * Sin(t * 1.17 + 3.1)));
            }
        }

        /// <summary>A snake's body: at rest it lies coiled; on its way it runs out behind and every part follows the same winding track, so that nothing slides.</summary>
        private static void Coils(Rig r, Life l, float c, float s, float down)
        {
            int n = r.Tail.Length; if (n == 0) return; float u = Ease(l.Uncoil) * 0.92f, loose = Math.Max(u, down * 0.22f); var q = place[0]; Vector3 J(int i) => r.Joint[r.Tail[i]]; float was = 0, own = 0, from = 0;
            for (int i = 0; i < n; i++)
            {
                var d = i + 1 < n ? J(i + 1) - J(i) : J(i) - J(i - 1); float len = d.magnitude, flat = (float)Math.Sqrt(d.x * d.x + d.z * d.z), a = (float)Math.Atan2(d.x, d.z); if (i == 0) { own = a; from = a > 0 ? Mathf.PI : -Mathf.PI; if (Math.Abs(a) < 0.3f) from = Mathf.PI; } else { float x = a - was; while (x > Mathf.PI) x -= 2 * Mathf.PI; while (x < -Mathf.PI) x += 2 * Mathf.PI; own += x; } was = a;
                float back = (i + 0.5f) * len, track = from + 1.05f * Sin((l.Run - back) * 4.2) * Smooth(0, 2, i), wave = 0.045f * Sin(l.Time * 1.15 * r.Wave - i * 0.8 + l.Seed) * (1 - u) * (0.4f + i * 0.16f) + (i > n - 4 ? 0.16f * Sin(l.Time * 1.9 - i * 0.9 + l.Seed) : 0), an = Mathf.LerpAngle(own * Mathf.Rad2Deg, track * Mathf.Rad2Deg, 0) * Mathf.Deg2Rad; an = own + (track - own) * loose + wave;
                float fall = Mathf.Lerp(d.y, Mathf.Clamp(0.095f * (1 - 0.8f * i / n) + 0.012f - q.y, -len * 0.75f, len * 0.4f), u), run = (float)Math.Sqrt(Math.Max(1e-5f, len * len - fall * fall)); var now = V(Sin(an) * run, fall, Cos(an) * run); int b = r.Tail[i]; turn[b] = Turn.Along(now, Vector3.up) * Turn.Along(d, Vector3.up).Back(); place[b] = i == 0 ? q : Vector3.Lerp(J(i) + V(0, 0, 0), q, Mathf.Clamp01(loose * 3)); if (i > 0 && loose < 0.34f) place[b] += V(0.006f * Sin(l.Time * 1.15 - i * 0.8 + l.Seed), 0, 0.006f * Cos(l.Time * 1.15 - i * 0.8 + l.Seed)); q += now;
            }
        }
        /// <summary>After a creature's own last pose: rock falls apart, mist goes up and thins.</summary>
        private static void Ended(Rig r, Life l)
        {
            float t = l.Gone; if (l.End == 1) for (int i = 0; i < r.Count; i++)
            {
                float a = i * 2.4f + l.Seed, wait = 0.10f + 0.05f * (i * 7 % 5) + 0.10f * Mathf.Clamp01(r.Joint[i].y), u = Math.Max(0, t - wait), fly = Math.Min(u, 0.55f); if (u <= 0) continue; var p = place[i]; float low = 0.035f + 0.03f * (i * 3 % 4), y = p.y - 2.6f * u * u; if (y < low) { float hop = (float)Math.Sqrt(Math.Max(0, (p.y - low) / 2.6f)), k = Mathf.Clamp01((u - hop) / 0.16f); y = low + 0.03f * Sin(k * Math.PI); fly = Math.Min(fly, hop + 0.06f); } if (p.y < low) y = p.y;
                place[i] = V(p.x + Sin(a) * 0.42f * fly, y, p.z + Cos(a) * 0.42f * fly); turn[i] = Round(V(Cos(a), 0.3f * Sin(a * 3), -Sin(a)), fly * (2.2f + i * 5 % 4)) * turn[i];
            }
            else if (l.End == 2) { float k = Mathf.Clamp01(t / 1.4f), high = 1 + 0.7f * k, wide = 1 - 0.35f * k; for (int i = 0; i < r.Count; i++) { var o = turn[i]; float a = l.Time * 3 + place[i].y * 7; place[i] = V(place[i].x * wide + 0.10f * k * Sin(a), place[i].y * high, place[i].z * wide + 0.10f * k * Cos(a * 0.8)); turn[i] = new Turn(V(o.X.x * wide, o.X.y * high, o.X.z * wide), V(o.Y.x * wide, o.Y.y * high, o.Y.z * wide), V(o.Z.x * wide, o.Z.y * high, o.Z.z * wide)); } }
        }
        private static float Smooth(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        /// <summary>Two legs under a hunched body: the weight goes over the standing foot, every step lands, a blow has a stride in it.</summary>
        private static void Stand(Rig r, Life l, float w, float c, float s, float hit, float down, ref Vector3 root, out float lean)
        {
            Pace(r, l.Speed, out _, out float reach, out float stand); float a = l.Phase * 2 * Mathf.PI, run = Mathf.Clamp01((l.Speed / Math.Max(0.05f, r.Stride) - 3) / 5) * w, ahead = Mathf.Clamp(l.Way.z, -1, 1), still = (1 - w) * (1 - Mathf.Clamp01(c + s)), heavy = r.Heavy ? 1.35f : 1; lean = (0.10f + 0.22f * run) * w * ahead; float turned = Mathf.Clamp(l.Way.x * 0.7f, -0.7f, 0.7f) * w * (ahead < -0.2f ? -1 : 1), shift = 0.020f * Sin(l.Time * 0.62 + l.Seed * 1.7) * still;
            root += V(Sin(a) * 0.026f * w * heavy + shift, (-0.016f * Cos(a * 2 + 0.5) * heavy - 0.018f) * w - 0.02f * c, 0); root.y -= down * (r.Joint[0].y - 0.150f); root.z += 0.10f * down; place[0] = root; turn[0] = Turn.Euler(0.04f * w - 0.06f * c + 0.10f * s + lean * 0.3f + 0.75f * down, turned - Sin(a) * 0.13f * w * ahead + 0.10f * Mathf.Clamp(l.Aim, -1, 1) * still, Sin(a) * 0.05f * w * heavy + shift * 1.5f + 0.25f * down * (l.Seed > 3 ? 1 : -1));
            for (int i = 0; i < 2; i++)
            {
                var g = r.Legs[i]; float m = i == 0 ? 1 : -1; var q = Step(l.Phase + g.Phase, stand); var foot = g.Home + V(m * 0.012f, 0, 0) * (1 - w) + l.Way * (reach * q.x * w) + V(0, q.y * (0.075f + 0.05f * run) * w * (r.Heavy ? 1.1f : 1), 0) + V(m * 0.02f, 0, m < 0 ? 0.095f : -0.055f) * (s * (1 - w)) + V(0, 0.16f * s * (1 - s), 0) * (m < 0 ? 1 - w : 0) + V(m * 0.015f, 0, m < 0 ? 0.01f : -0.05f) * (c * (1 - w)); if (down > 0) foot = Vector3.Lerp(foot, g.Home + V(m * 0.05f, 0.015f - g.Home.y * 0.35f, -0.17f - 0.05f * m), down);
                Reach(r, g.Hip, g.Knee, g.Foot, foot, Turn.Yaw(turned) * g.Pole); turn[g.Foot] = Turn.Yaw(turned * 0.8f + m * 0.16f * (1 - 0.5f * w)) * Turn.Nod(q.z * w * 0.7f + 1.1f * down);
            }
            if (r.Extra >= 0) { float wind = Sin(l.Time * 1.3 + l.Seed) * 0.5f + Sin(l.Time * 2.9 + l.Seed * 2) * 0.25f; capes = wind; }
        }
        [ThreadStatic] private static float capes;
    }
}
