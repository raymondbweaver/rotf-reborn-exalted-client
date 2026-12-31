using System;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>A turn of space as its three axes. Plain C#, so that figures can be posed without Unity running.</summary>
    public struct Turn
    {
        public Vector3 X, Y, Z;
        public Turn(Vector3 x, Vector3 y, Vector3 z) { X = x; Y = y; Z = z; }
        public static readonly Turn None = new Turn(Vector3.right, Vector3.up, Vector3.forward);
        public static Vector3 operator *(in Turn t, Vector3 v) => new Vector3(t.X.x * v.x + t.Y.x * v.y + t.Z.x * v.z, t.X.y * v.x + t.Y.y * v.y + t.Z.y * v.z, t.X.z * v.x + t.Y.z * v.y + t.Z.z * v.z);
        public static Turn operator *(in Turn a, in Turn b) => new Turn(a * b.X, a * b.Y, a * b.Z);
        /// <summary>Radians: nod (x, down is positive), then roll (z, to the own left), then yaw (y, to the own right).</summary>
        public static Turn Euler(float nod, float yaw, float roll) => Yaw(yaw) * Nod(nod) * Roll(roll);
        public static Turn Yaw(float a) { float c = (float)Math.Cos(a), s = (float)Math.Sin(a); return new Turn(new Vector3(c, 0, -s), Vector3.up, new Vector3(s, 0, c)); }
        public static Turn Nod(float a) { float c = (float)Math.Cos(a), s = (float)Math.Sin(a); return new Turn(Vector3.right, new Vector3(0, c, s), new Vector3(0, -s, c)); }
        public static Turn Roll(float a) { float c = (float)Math.Cos(a), s = (float)Math.Sin(a); return new Turn(new Vector3(c, s, 0), new Vector3(-s, c, 0), Vector3.forward); }
        /// <summary>y along dir, z as near to toward as it can be.</summary>
        public static Turn Along(Vector3 dir, Vector3 toward) { dir = Statue.Unit(dir, Vector3.up); var z = toward - dir * Vector3.Dot(toward, dir); if (z.sqrMagnitude < 1e-10f) { z = Vector3.Cross(dir, Vector3.right); if (z.sqrMagnitude < 1e-6f) z = Vector3.forward; } z = Statue.Unit(z, Vector3.forward); return new Turn(Vector3.Cross(dir, z), dir, z); }
        public Turn Back() => new Turn(new Vector3(X.x, Y.x, Z.x), new Vector3(X.y, Y.y, Z.y), new Vector3(X.z, Y.z, Z.z));
    }

    public enum Hold : byte { None, Sword, Dagger, Katana, Bow, Wand, Staff, Cast, Claws, Axe, Spear }
    public enum Gait : byte { Human, Beast, Serpent, Soft, Naga, Still, Fiend }

    public sealed class Leg { public int Hip, Knee, Foot; public Vector3 Home, Pole; public float Phase, Lift = 1, Reach = 1; }

    /// <summary>The bones of a figure where they were when it was modelled, and how it moves. The first bone is the root.</summary>
    public sealed class Rig
    {
        public const int Most = 76;
        public readonly Vector3[] Joint = new Vector3[Most]; public readonly int[] Parent = new int[Most]; public int Count;
        public Gait Gait; public Hold Hold; public bool Shield, Robe, Hunched, Heavy, Floats, Undead; public Leg[] Legs = new Leg[0]; public int[] Tail = new int[0], Spine = new int[0], Locks = new int[0]; /* Locks: snakes on a head, each its own bone */ public int[] Wings = new int[0]; // wings: right inner, right outer, left inner, left outer
        public int Head = -1, Neck = -1, Jaw = -1, Weapon = -1, Off = -1; public float Stride = 0.5f, Bob = 1, Wave = 1, Flap = 0, Hover = 0; public int Extra = -1; // Extra: the first of a cape's three
        public int[] Hands = new int[0], Hang = new int[0]; /* a monster's: shoulder, elbow, hand, fingers, thumb of the right, then of the left; what dangles */ public float Grip = 0.5f, LongArm = 1; public float Wide, Low, Stoop, Side, Shift; /* the stance: feet apart, knees bent, bent forward, one shoulder ahead (radians), weight on one leg */ public Vector3 WeaponBind = Vector3.up, GripAlong = new Vector3(0, 0, 1), GripAhead = Vector3.down, HandDown = Vector3.down; /* the right fist as it is modelled: its shaft toward the thumb, its knuckles, its fingers */
        public int Eyes = -1; public bool Acts; public float Shut; // the first of two eyes and their lids, right then left; how far a lid turns to close
        public int Bone(Vector3 at, int parent) { Joint[Count] = at; Parent[Count] = parent; return Count++; }
    }

    /// <summary>What a figure is doing, kept from frame to frame.</summary>
    public partial class Life
    {
        public float Push; /* setting off (above 0) or stopping */ public float Low; /* how far it kneels or sinks just now */ public float[] Cape; public float CapeAt; /* how far each link of a cape's three chains is pushed back and out, and when that was */ public float SkirtF, SkirtB, SkirtS, GoalF, GoalB, GoalS; /* how far a skirt's front, back and sides are swung, and where the legs want them */ public volatile bool Struck; // hit since the last pose; Hurt is the pose's own
        public float Yaw, Phase, Walk, Fight, Hurt, Fall, Speed, Time, Swing = 1, Seed; public Vector3 Way; /* the way it goes, in its own space */ public float Use, UseAt; public int Tool; /* the ability's item: how much of its motion there is, how far it has come (0 to 1), its SlotType */ public bool Fresh = true, Left, Shield; public Vector2 Loose, LooseSpeed, Soft, SoftSpeed; public int LastAttack = int.MinValue, LastHp, SeenAt, HitAt = -100000, AttackAt = -100000; public float LastX, LastY, Turned; public Vector2 Going;
    }

    /// <summary>Puts the bones where they belong at this moment.</summary>
    public static partial class Motion
    {
        // of the human skeleton
        public const int Hips = 0, Spine = 1, Chest = 2, Neck = 3, Head = 4, RArm = 5, RFore = 6, RHand = 7, LArm = 8, LFore = 9, LHand = 10, RThigh = 11, RShin = 12, RFoot = 13, LThigh = 14, LShin = 15, LFoot = 16, Weapon = 17, Off = 18, Cape = 19, Hem = 22, Hood = 23, Jaw = 24, Nock = 25, Front = 26, Front2 = 27, Back = 28, Back2 = 29, SideR = 30, SideL = 31, CapeR = 32, CapeL = 35, Free = 38;
        [ThreadStatic] private static Turn[] turn; [ThreadStatic] private static Vector3[] place;

        private static float Sin(double a) => (float)Math.Sin(a); private static float Cos(double a) => (float)Math.Cos(a);
        private static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Writes three rows a bone, from where in to.</summary>
        public static void Pose(Rig r, Life l, Vector4[] to, int from)
        {
            if (turn == null) { turn = new Turn[Rig.Most]; place = new Vector3[Rig.Most]; } for (int i = 0; i < r.Count; i++) { turn[i] = Turn.None; place[i] = r.Joint[i]; }
            switch (r.Gait) { case Gait.Human: case Gait.Naga: Human(r, l); break; case Gait.Beast: Beast(r, l); break; case Gait.Serpent: Serpent(r, l); break; case Gait.Still: Still(r, l); break; case Gait.Fiend: Fiend(r, l); break; default: Soft(r, l); break; } if (l.Gone > 0) Ended(r, l);
            for (int i = 0; i < r.Count; i++) { var t = turn[i]; var j = r.Joint[i]; var p = place[i] - (t.X * j.x + t.Y * j.y + t.Z * j.z); int k = from + i * 3; to[k] = new Vector4(t.X.x, t.Y.x, t.Z.x, p.x); to[k + 1] = new Vector4(t.X.y, t.Y.y, t.Z.y, p.y); to[k + 2] = new Vector4(t.X.z, t.Y.z, t.Z.z, p.z); }
        }

        /// <summary>A bone turned against its parent, which must be done already.</summary>
        private static void Set(Rig r, int i, in Turn local) { int p = r.Parent[i]; turn[i] = turn[p] * local; place[i] = place[p] + turn[p] * (r.Joint[i] - r.Joint[p]); }
        private static void Follow(Rig r, int i) => Set(r, i, Turn.None);

        /// <summary>Two bones that must end at a place, bending toward pole.</summary>
        private static Vector3 Reach(Rig r, int a, int b, int end, Vector3 goal, Vector3 pole, float stretch = 1)
        {
            int p = r.Parent[a]; var from = place[p] + turn[p] * (r.Joint[a] - r.Joint[p]); float l1 = (r.Joint[b] - r.Joint[a]).magnitude, l2 = (r.Joint[end] - r.Joint[b]).magnitude; var d = goal - from; float far = d.magnitude, max = (l1 + l2) * 0.998f; if (far > max) { d *= max / far; far = max; goal = from + d; } far = Math.Max(far, Math.Abs(l1 - l2) + 1e-4f);
            d = d.normalized; pole = (pole - d * Vector3.Dot(pole, d)).normalized; float c = Mathf.Clamp((l1 * l1 + far * far - l2 * l2) / (2 * l1 * far), -1, 1), s = Sure.Sqrtf(1 - c * c); var mid = from + d * (l1 * c) + pole * (l1 * s);
            var bindPole = Pole(r.Joint[a], r.Joint[b], r.Joint[end], pole); turn[a] = Turn.Along(mid - from, pole) * Turn.Along(r.Joint[b] - r.Joint[a], bindPole).Back(); place[a] = from; turn[b] = Turn.Along(goal - mid, pole) * Turn.Along(r.Joint[end] - r.Joint[b], bindPole).Back(); place[b] = mid; place[end] = goal; return goal;
        }
        // the way a limb was bent when it was modelled
        private static Vector3 Pole(Vector3 a, Vector3 b, Vector3 c, Vector3 other) { var d = (c - a).normalized; var p = b - a; p -= d * Vector3.Dot(p, d); return p.sqrMagnitude > 1e-7f ? p.normalized : other; }

        /// <summary>Where a foot is in its step: s 0 to 1, the first part on the ground. x: how far forward (-1 to 1), y: how high, z: how the foot tips.</summary>
        private static Vector3 Step(float s, float stand)
        {
            s -= (float)Math.Floor(s); if (s < stand) { float t = s / stand; return new Vector3(1 - 2 * t, 0, t > 0.6f ? (t - 0.6f) * 1.6f : t < 0.18f ? (t - 0.18f) * 2 : 0); }
            float u = (s - stand) / (1 - stand), e = u * u * (3 - 2 * u); return new Vector3(-1 + 2 * e, Sin(Math.PI * Sure.Pow(u, 0.8)), Mathf.Lerp(0.95f, -0.36f, Ease(u * 1.15f)));
        }

        /// <summary>Steps a second and how far a foot reaches, for a speed in the figure's own lengths a second.</summary>
        public static void Pace(Rig r, float speed, out float steps, out float reach, out float stand) { float v = speed / Math.Max(0.05f, r.Stride); bool many = r.Legs.Length > 4; stand = many ? 0.58f : Mathf.Lerp(0.62f, 0.34f, Mathf.Clamp01((v - 2.5f) / 6)); steps = Mathf.Clamp(Math.Max(0.75f + v * 0.25f, v * stand / (2 * 0.70f)), 0.6f, many ? 18 : r.Gait == Gait.Beast ? 9 : r.Heavy ? 3.6f : 5); reach = Math.Min(v * stand / steps / 2, 0.72f) * r.Stride; }

        // ---- people

        private struct Arms { public Vector3 Right, Left, Blade, RPole, LPole; public float Open; /* the fingers' and wrist's */ }
        private static Arms Mix(in Arms a, in Arms b, float t) => new Arms { Right = Vector3.Lerp(a.Right, b.Right, t), Left = Vector3.Lerp(a.Left, b.Left, t), Blade = Vector3.Lerp(a.Blade, b.Blade, t), RPole = Vector3.Lerp(a.RPole, b.RPole, t), LPole = Vector3.Lerp(a.LPole, b.LPole, t) };

        private static void Human(Rig r, Life l)
        {
            if (Acts(r)) { Acted(r, l); return; }
            Pace(r, l.Speed, out _, out float reach, out float stand); float w = l.Walk, run = Mathf.Clamp01((l.Speed / Math.Max(0.05f, r.Stride) - 3) / 5) * w, ph = l.Phase, a = ph * 2 * Mathf.PI, breath = Sin(l.Time * 1.9 + l.Seed), f = Ease(l.Fight), sw = l.Swing; bool naga = r.Gait == Gait.Naga;
            float side = Mathf.Clamp(l.Way.x, -1, 1), ahead = Mathf.Clamp(l.Way.z, -1, 1); float fall = l.Fall, down = Ease(fall * 1.3f), hurt = l.Hurt * l.Hurt;
            float still = (1 - w) * (1 - down), rest = still * (1 - f), leg = Mathf.Clamp(Sin(l.Time * 0.23 + l.Seed * 2) * 3, -1, 1) * r.Shift * rest; // which leg bears the weight, changed now and then
            // the blow: a step in with the foremost foot, the hips first, then chest and arm
            float step = sw < 0.16f ? Ease(sw / 0.16f) : sw < 0.42f ? 1 : 1 - Ease((sw - 0.42f) / 0.45f), bent = Pull(sw), into = (r.Hold == Hold.Bow ? sw < 0.07f ? 0.9f - 6 * sw : 0.48f - 0.85f * bent : step) * f * (1 - w), kick = r.Hold == Hold.Bow ? Bump(sw, 0.09f, 0.075f) * f : r.Hold == Hold.Staff || r.Hold == Hold.Wand || r.Hold == Hold.Cast ? Bump(sw, 0.235f, 0.075f) * f : 0, settle = sw > 0.5f && sw < 1 ? Sin((sw - 0.5f) * 21) * (float)Math.Exp(-(sw - 0.5f) * 7) * f : 0; /* the weight goes into every shot, its force comes back into the shoulder, then all of it comes to rest */ float side0 = Mathf.Lerp(r.Side * still, r.Hold == Hold.Bow ? 0.55f : 0.22f + r.Side * 0.4f, f * (1 - w));
            // hips: up and down twice a step, over the standing leg, leaning into the run, into a start and against a stop
            float bounce = (r.Heavy ? 0.018f : 0.012f + 0.022f * run) * w * -Cos(a * 2 + 0.6), low = 0.012f + 0.025f * run + (r.Hunched ? 0.03f : 0) + 0.022f * f + (r.Low + l.Low) * (1 - 0.5f * run) + 0.018f * into + 0.004f * Math.Abs(leg), sway = r.Heavy ? 0.03f : r.Robe ? 0.022f : 0.016f;
            var hips = r.Joint[Hips] + V(Sin(a) * sway * w + leg * 0.038f, bounce - low + breath * 0.0015f * (1 - w) - 0.03f * hurt, -0.055f * hurt + 0.075f * into - 0.030f * kick + 0.010f * settle); float twist = Sin(a) * ((r.Robe ? 0.20f : 0.15f) + 0.10f * run) * w * ahead, stoop = r.Stoop * (1 - 0.35f * run), lean = (0.05f + 0.20f * run) * w * ahead + l.Push * 0.20f + (r.Hunched ? 0.22f : 0.02f);
            float legsYaw = Mathf.Clamp(l.Way.x * 0.75f, -0.8f, 0.8f) * w * (ahead < -0.2f ? -1 : 1) + side0; // the hips turn toward where it goes, the chest to where it looks
            if (r.Hover > 0) hips.y += r.Hover * (0.5f + 0.5f * Sin(l.Time * 1.7 + l.Seed)); if (naga) { twist = 0; legsYaw = 0; leg = 0; into = 0; }
            float strike = 0, wind = 0, thrust = r.Hold == Hold.Staff || r.Hold == Hold.Wand || r.Hold == Hold.Cast || r.Hold == Hold.Dagger || r.Hold == Hold.Spear || r.Hold == Hold.None ? Jab(sw) * f : 0; if (r.Hold == Hold.Sword || r.Hold == Hold.Axe || r.Hold == Hold.Katana || r.Hold == Hold.Claws) { wind = Swing(sw, out strike) * (l.Left ? -1 : 1) * f; } else if (r.Hold == Hold.Bow) wind = -0.85f * f; else if (r.Hold == Hold.Dagger || r.Hold == Hold.Spear) wind = (0.25f - 1.05f * Jab(sw)) * f; else if (r.Hold == Hold.Staff || r.Hold == Hold.Wand || r.Hold == Hold.Cast) wind = (r.Hold == Hold.Cast ? 0 : -0.10f - 0.50f * Jab(sw)) * f;
            // an ability has the whole body in it
            float duck = 0; Arms act = default; if (l.Use > 0) { act = Ability(l.Tool, l.UseAt, l.Time, out float turned, out duck); float u = Ease(l.Use); wind = Mathf.Lerp(wind, turned, u); duck *= u; }
            float tilt = -l.Turned * (0.17f + 0.16f * run) * w; float hipWind = naga ? 0 : wind * 0.40f * (1 - 0.6f * w); // into a bend like a rider
            turn[Hips] = Turn.Euler(lean * 0.4f - down * 0.35f + (r.Low + l.Low) * 1.2f, legsYaw - twist + hipWind, -side * 0.10f * w + tilt * 0.5f + leg * 0.120f); place[Hips] = hips - V(0, down * r.Joint[Hips].y * 0.80f, down * 0.16f);
            float bodyYaw = r.Hold == Hold.Bow ? 0 : side0 * 0.45f * (1 - f); // the chest comes back halfway toward the front
            Set(r, Spine, Turn.Euler(duck * 0.5f + stoop * 0.55f + lean * 0.6f + 0.02f * breath * (1 - w) - 0.52f * hurt - down * 0.3f + strike * 0.28f * f + thrust * 0.22f - kick * 0.15f + settle * 0.05f + (r.Hold == Hold.Bow ? -0.05f * bent * f : 0) - r.Low - l.Low, (-legsYaw + bodyYaw) * 0.5f + twist * 1.2f + wind * 0.28f, side * 0.05f * w - leg * 0.105f + tilt * 0.3f));
            Set(r, Chest, Turn.Euler(duck * 0.5f + stoop * 0.45f + lean * 0.35f + breath * 0.018f - 0.26f * hurt - down * 0.25f + strike * 0.22f * f + thrust * 0.18f - kick * 0.12f + settle * 0.04f, (-legsYaw + bodyYaw) * 0.5f + twist * 0.9f + wind * 0.52f, side * 0.04f * w - Sin(a) * (r.Robe ? 0.075f : 0.045f) * w - leg * 0.085f + tilt * 0.2f));
            // the head keeps level and looks ahead, at the target in a fight, about when idle
            float look = rest * 0.80f * Sin(l.Time * 0.35 + l.Seed * 3) * Ease(Mathf.Abs(Sin(l.Time * 0.21 + l.Seed)) * 2 - 0.6f), nod = -lean * 0.9f - duck * 0.6f - stoop * 0.72f - strike * 0.28f * f - thrust * 0.24f + kick * 0.20f, back = -(wind * 1.02f) - twist * 1.1f - bodyYaw - l.Turned * -0.22f * w;
            Set(r, Neck, Turn.Euler(nod * 0.45f - hurt * 0.30f - down * 0.2f, look * 0.4f + back * 0.45f, leg * 0.02f - tilt * 0.4f)); Set(r, Head, Turn.Euler(nod * 0.55f + 0.03f * Sin(l.Time * 0.9 + l.Seed) * (1 - w) + (r.Hunched ? -0.15f : 0) + 0.02f * w * Sin(a * 2), look * 0.6f + back * 0.55f, down * 0.4f - tilt * 0.4f + leg * 0.03f)); if (r.Jaw >= 0 && r.Undead) Set(r, r.Jaw, Turn.Euler(0.12f + 0.08f * breath + 0.45f * Jab(sw) * f + hurt * 0.4f, 0, 0)); else if (r.Jaw >= 0) Set(r, r.Jaw, Turn.Euler(0.16f * Math.Max(0, strike) * f + hurt * 0.14f, 0, 0));
            // legs
            if (!naga) for (int k = 0; k < 2; k++)
            {
                int hip = k == 0 ? RThigh : LThigh; var s = Step(ph + (k == 0 ? 0 : 0.5f), stand); float m = k == 0 ? 1 : -1; var home = r.Joint[hip + 2]; float lift = Mathf.Lerp(0.075f, 0.17f, run) + (r.Heavy ? 0.02f : 0);
                float freed = Math.Max(0, -m * leg); var idle = home + V(m * (0.010f + 0.065f * r.Wide + 0.025f * f + 0.022f * freed), 0.012f * freed, (m > 0 ? -1 : 1) * (0.020f + 0.055f * Math.Abs(side0) + 0.030f * f) + 0.030f * freed); if (into > 0 && m < 0) idle += V(0, sw < 0.16f ? 0.045f * Sin(Math.PI * sw / 0.16f) : 0, 0.120f * Math.Max(0, into)); var go = home + l.Way * (reach * s.x) + V(-m * 0.02f * run, lift * s.y, -0.02f * run); go.x -= m * 0.01f * w; var foot = Vector3.Lerp(idle, go, w); foot.y += 0; if (down > 0) foot = Vector3.Lerp(foot, home + V(m * 0.10f, 0.02f, 0.30f), down); if (r.Hover > 0) foot = home + V(0, r.Hover, -0.10f * w) + (hips - r.Joint[Hips]);
                Reach(r, hip, hip + 1, hip + 2, foot, turn[Hips] * V(m * 0.22f, 0, 1)); var yaw = Turn.Yaw(legsYaw * (m > 0 ? 1.25f : 0.6f) + m * (0.18f + 0.16f * r.Wide * still) * (1 - 0.6f * w)); turn[hip + 2] = yaw * Turn.Nod(s.z * w * (0.5f + 0.5f * run) - down * 0.9f + (r.Hover > 0 ? 0.6f : 0));
            }
            else Coil(r, l);
            // arms: in the chest's space
            var arms = Rest(r, l, a, w, run, breath);  if (still > 0 && f < 1 && r.Hold != Hold.Claws && r.Hold != Hold.Cast && !r.Hunched && !r.Undead && !naga) arms = Mix(arms, Idle(r, l, breath), 1 - w); if (f > 0) arms = Mix(arms, Blow(r, l, sw), f * (r.Hold == Hold.Bow ? 1 : 1 - 0.38f * Ease((sw - 0.46f) / 0.20f) * (1 - Ease((sw - 0.80f) / 0.20f)))); /* between blows the weapon sinks */ if (kick > 0.01f) { var push = V(0, 0.018f, -0.045f) * kick; arms.Right += r.Hold == Hold.Bow ? V(0.02f, 0.01f, -0.05f) * kick : push; arms.Left += r.Hold == Hold.Bow ? V(-0.012f, -0.012f, 0.012f) * kick : r.Hold == Hold.Wand ? V(0, 0, 0) : push; } if (l.Use > 0) arms = Mix(arms, act, Ease(l.Use)); if (down > 0) arms = Mix(arms, new Arms { Right = V(0.34f, 0.66f, 0.10f), Left = V(-0.36f, 0.70f, 0.02f), Blade = V(1, 0.1f, 0.2f), RPole = V(0.4f, -0.2f, -1), LPole = V(-0.4f, -0.2f, -1) }, down);
            Hands(r, l, arms, f); Loose(r, l, w, run); Look(r, l);
        }
        /// <summary>Puts the hands where they are to be, and into them what they hold.</summary>
        private static void Hands(Rig r, Life l, Arms arms, float f, float two = -1)
        { float sw = l.Swing;
            Vector3 In(Vector3 p) => place[Chest] + turn[Chest] * (p - r.Joint[Chest]); float big = r.LongArm; if (big != 1) { arms.Right = Stretch(r, RArm, arms.Right, big); arms.Left = Stretch(r, LArm, arms.Left, big); }
            Reach(r, RArm, RFore, RHand, In(arms.Right), turn[Chest] * arms.RPole); Reach(r, LArm, LFore, LHand, In(arms.Left), turn[Chest] * arms.LPole);
            turn[LHand] = turn[LFore]; turn[RHand] = turn[RFore]; var blade = turn[Chest] * arms.Blade;
            if (r.Hold == Hold.Bow) { Close(r, LHand, LFore, blade, 1, true); Grip(r, Off, LHand, blade, turn[LFore] * (r.Joint[LHand] - r.Joint[LFore])); Close(r, RHand, RFore, blade, f, false); Set(r, Weapon, Turn.None); place[Nock] = Vector3.Lerp(place[Off] + turn[Off] * (r.Joint[Nock] - r.Joint[Off]), place[RHand], f * Pull(sw)); turn[Nock] = turn[Off]; }
            else { if (r.Hold != Hold.None && r.Hold != Hold.Cast && r.Hold != Hold.Claws) { Close(r, RHand, RFore, blade, 1, false); Grip(r, Weapon, RHand, blade, turn[RHand] * r.GripAhead); if (two < 0) two = r.Hold == Hold.Katana ? 1 : r.Hold == Hold.Staff || r.Hold == Hold.Spear ? f : 0; if (two > 0.01f && r.Count > Weapon) Second(r, In(arms.Left), turn[Chest] * arms.LPole, blade, two); } else if (r.Count > Weapon) Follow(r, Weapon); if (r.Count > Off) { if (r.Shield || l.Shield) { turn[Off] = turn[Chest] * Turn.Euler(0.05f, -0.25f + 0.35f * f, 0.05f); place[Off] = place[LHand] + turn[LFore] * (r.Joint[Off] - r.Joint[LHand]); } else Set(r, Off, Turn.None); } if (r.Count > Nock) Follow(r, Nock); }
        }
        private static Turn Palm(Rig r, Vector3 blade) { var was = turn[LHand]; Close(r, LHand, LFore, blade, 1, true); var t = turn[LHand]; turn[LHand] = was; return t; }
        /// <summary>The left hand takes hold of what the right one holds: its palm, not its wrist, comes to lie on the shaft, a hand's breadth from the other at least.</summary>
        private static void Second(Rig r, Vector3 near, Vector3 pole, Vector3 blade, float how)
        {
            var axis = Statue.Unit(blade, Vector3.up); var palm = r.Joint[Weapon] - r.Joint[RHand]; palm.x = -palm.x; float at = Vector3.Dot(near - place[Weapon], axis), least = 0.082f; at = at > 0.02f ? Math.Max(at, least) : Math.Min(at, -least);
            for (int i = 0; i < 4; i++) { Close(r, LHand, LFore, blade, 1, true); var goal = place[Weapon] + axis * at - turn[LHand] * palm; Reach(r, LArm, LFore, LHand, Vector3.Lerp(near, goal, how), pole); turn[LHand] = turn[LFore]; }
            float miss = (place[LHand] - (place[Weapon] + axis * at - Palm(r, blade) * palm)).magnitude; float hold = 1 - Ease((miss - 0.012f) / 0.030f); if (hold < 1) { Reach(r, LArm, LFore, LHand, Vector3.Lerp(near, place[LHand], hold), pole); turn[LHand] = turn[LFore]; } /* too far for this arm: for that moment one hand must do */ Close(r, LHand, LFore, blade, how * hold, true);
        }
        private static Vector3 Stretch(Rig r, int arm, Vector3 p, float by) => r.Joint[arm] + (p - r.Joint[arm]) * by;
        /// <summary>Turns a wrist until the fist's shaft lies along the thing it holds, the fingers as near to the forearm's way as that allows.</summary>
        private static void Close(Rig r, int hand, int fore, Vector3 along, float how, bool left)
        {
            if (how <= 0) return; Vector3 a = r.GripAlong, d = r.HandDown; if (left) { a.x = -a.x; d.x = -d.x; } var way = turn[fore] * d; var goal = Turn.Along(along, way) * Turn.Along(a, d).Back(); if (how >= 1) { turn[hand] = goal; return; } var from = turn[hand]; var y = Statue.Unit(Vector3.Lerp(from.Y, goal.Y, how), goal.Y); turn[hand] = Turn.Along(y, Vector3.Lerp(from.Z, goal.Z, how));
        }
        private static void Grip(Rig r, int weapon, int hand, Vector3 along, Vector3 toward) { turn[weapon] = Turn.Along(along, toward) * Turn.Along(r.WeaponBind, Vector3.forward).Back(); place[weapon] = place[hand] + turn[hand] * (r.Joint[weapon] - r.Joint[hand]); }

        /// <summary>A thrust: snaps out (1), stays a moment, comes back past where it began (-0.45) and is coiled for the next.</summary>
        private static float Jab(float t) => t < 0.17f ? Mathf.Lerp(-0.45f, 1, 1 - (1 - t / 0.17f) * (1 - t / 0.17f)) : t < 0.36f ? 1 - 0.12f * (t - 0.17f) / 0.19f : Mathf.Lerp(0.88f, -0.45f, Ease((t - 0.36f) / 0.52f));
        private static float Bump(float t, float at, float wide) { float n = (t - at) / wide; return n * n > 9 ? 0 : (float)Math.Exp(-n * n); }
        /// <summary>How far the string is pulled back at this moment.</summary>
        public static float Drawn(Life l) => Ease(l.Fight) * Pull(l.Swing);
        private static float Pull(float t) => t < 0.07f ? 1 - t / 0.07f : t < 0.24f ? 0 : Ease((t - 0.24f) / 0.58f);
        /// <summary>A cut: from fully wound up (1) through to the other side (-1), where the next one begins; strike: how much force is in it.</summary>
        private static float Swing(float t, out float strike) => Swing(t, out strike, out _);
        /// <summary>up: how high the arm is, from raised (1) down through the cut (-1) and up again on the far side, so that the next cut goes on from there.</summary>
        private static float Swing(float t, out float strike, out float up) { const float hit = 0.30f; strike = t < hit ? Sin(Math.PI * t / hit) : 0; if (t < hit) { float u = t / hit, k = u * u * (2.2f - 1.2f * u); up = 1 - 2 * k; return Mathf.Lerp(1.12f, -0.95f, k); } up = Mathf.Lerp(-1, 1, Ease((t - 0.44f) / 0.50f)); return Mathf.Lerp(-0.95f, -1.12f, Ease((t - hit) / 0.6f)); }

        private static Arms Rest(Rig r, Life l, float a, float w, float run, float breath)
        {
            float s = Sin(a), up = breath * 0.004f; var o = new Arms { RPole = V(0.55f, -0.25f, -1), LPole = V(-0.55f, -0.25f, -1), Blade = V(0.1f, 0.35f, 1) }; float ahead = l.Way.z >= 0 ? 1 : -1;
            // empty hands swing against the legs; in a run they are bent
            Vector3 Free(float m, float t) => Vector3.Lerp(V(m * 0.180f, 0.495f + up, 0.035f), Vector3.Lerp(V(m * 0.185f, 0.505f + 0.02f * Math.Abs(t), 0.02f + 0.16f * t), V(m * (0.17f - 0.05f * Math.Max(0, t)), 0.60f + 0.09f * t, 0.06f + 0.17f * t), run), w);
            o.Right = Free(1, -s * ahead); o.Left = Free(-1, s * ahead);
            switch (r.Hold)
            {
                case Hold.Staff: o.Right = V(0.205f, 0.60f + up, 0.14f) + V(0.008f * s, 0.030f * -s * ahead, 0.085f * -s * ahead) * w; o.Blade = Vector3.Lerp(V(0.03f, 1, 0.04f), V(0.06f, 1, 0.30f + 0.26f * s * ahead), w); break;
                case Hold.Spear: o.Right = V(0.215f, 0.58f + up, 0.12f) + V(0, 0.02f * s, 0.05f * -s) * w; o.Blade = Vector3.Lerp(V(0.03f, 1, 0.04f), V(0.05f, 0.75f, 0.55f + 0.2f * s * ahead), w); break;
                case Hold.Wand: o.Right = V(0.19f, 0.55f + up, 0.15f) + V(0, 0.035f * -s * ahead, 0.095f * -s * ahead) * w; o.Blade = V(-0.10f, 0.75f, 0.65f + 0.25f * s); break;
                case Hold.Sword: case Hold.Axe: o.Right = Vector3.Lerp(V(0.235f, 0.475f + up, 0.09f), V(0.23f, 0.52f - 0.03f * s, 0.07f - 0.09f * s), w); o.Blade = Vector3.Lerp(V(0.16f, -0.42f, 1), V(0.22f, 0.55f, 0.9f), w); break;
                case Hold.Dagger: o.Right = Vector3.Lerp(V(0.215f, 0.53f + up, 0.13f), o.Right, w * 0.6f); o.Blade = V(-0.25f, 0.45f, 1); break;
                case Hold.Katana: o.Right = Vector3.Lerp(V(0.09f, 0.565f + up, 0.19f), V(0.14f, 0.56f + 0.02f * s, 0.14f - 0.04f * s), w); o.Blade = Vector3.Lerp(V(-0.12f, 0.75f, 0.75f), V(0.55f, 0.35f, -0.85f), w * run); o.Left = o.Right - o.Blade.normalized * 0.07f + V(-0.015f, 0, 0); break;
                case Hold.Bow: o.Left = Vector3.Lerp(V(-0.225f, 0.52f + up, 0.13f), V(-0.21f, 0.56f + 0.02f * s, 0.13f + 0.05f * s), w); o.Blade = Vector3.Lerp(V(0.16f, 1, 0.30f), V(0.2f, 0.7f, 0.75f), w); break;
                case Hold.Cast: o.Right = V(0.20f, 0.60f + up * 2, 0.17f + 0.02f * s * w); o.Left = V(-0.20f, 0.60f + up * 2, 0.17f - 0.02f * s * w); break;
                case Hold.Claws: o.Right = V(0.255f, 0.50f + up, 0.12f) + V(0, 0, -0.09f * s) * w; o.Left = V(-0.255f, 0.50f + up, 0.12f) + V(0, 0, 0.09f * s) * w; o.RPole = V(1, 0, -0.6f); o.LPole = V(-1, 0, -0.6f); break;
            }
            if (r.Shield || l.Shield) { o.Left = V(-0.20f, 0.60f + up, 0.13f + 0.03f * s * w); o.LPole = V(-1, -0.4f, -0.4f); }
            if (r.Hunched && r.Hold == Hold.None) { o.Right.z += 0.09f; o.Left.z += 0.09f; }
            if (r.Undead && r.Hold == Hold.None) { o.Right = Vector3.Lerp(o.Right, V(0.14f, 0.74f + 0.02f * s, 0.27f), 0.8f); o.Left = Vector3.Lerp(o.Left, V(-0.15f, 0.69f - 0.02f * s, 0.25f), 0.8f); }
            return o;
        }

        /// <summary>Standing about, four ways for every kind of weapon. Each person changes from one to the next now and then.</summary>
        private static Arms Idle(Rig r, Life l, float breath)
        {
            float at = l.Time / 11 + l.Seed * 3.7f; int k = (int)Math.Floor(at); float t = Mathf.Clamp01((at - k - 0.90f) * 10); var o = Idle(r, l, Kind(k, l.Seed), breath); return t > 0 ? Mix(o, Idle(r, l, Kind(k + 1, l.Seed), breath), Ease(t)) : o;
        }
        private static int Kind(int k, float seed) { uint h = (uint)(k * 7919 + (int)(seed * 1000) * 104729); h ^= h >> 13; h *= 0x5BD1E995; h ^= h >> 15; return (int)(h & 3); }
        private static Arms Idle(Rig r, Life l, int kind, float breath)
        {
            float up = breath * 0.003f, drift = 0.006f * Sin(l.Time * 0.7 + l.Seed); Vector3 back = V(0.45f, -0.1f, -1), wide = V(1, -0.1f, -0.45f), low = V(0.8f, -0.8f, -0.4f); Vector3 Left(Vector3 v) => V(-v.x, v.y, v.z);
            Vector3 hang = V(0.168f, 0.500f + up, 0.040f + drift), belt = V(0.108f, 0.598f + up, 0.092f), hip = V(0.112f, 0.612f + up, 0.030f), behind = V(0.045f, 0.580f + up, -0.115f); var o = new Arms { Right = hang, Left = Left(hang), RPole = back, LPole = Left(back), Blade = V(0.06f, -0.60f, 0.80f) }; bool shield = r.Shield || l.Shield;
            switch (r.Hold)
            {
                case Hold.Staff: case Hold.Spear:
                    if (kind == 0) { o.Right = V(0.200f, 0.620f + up, 0.130f); o.Blade = V(-0.04f, 1, 0.06f); }
                    else if (kind == 1) { o.Right = V(0.065f, 0.655f + up, 0.185f); o.Left = V(0.020f, 0.590f + up, 0.190f); o.Blade = V(0.10f, 1, 0.02f); o.RPole = wide; o.LPole = V(-1, -0.5f, -0.3f); }
                    else if (kind == 2) { o.Right = V(0.190f, 0.700f + up, 0.150f); o.Blade = V(-0.16f, 1, -0.07f); o.Left = Left(hip); o.LPole = Left(wide); o.RPole = low; }
                    else { o.Right = V(0.185f, 0.585f + up, 0.135f); o.Blade = V(0.14f, 1, 0.16f); o.Left = Left(belt); o.LPole = Left(wide); }
                    break;
                case Hold.Wand:
                    if (kind == 1) { o.Right = V(0.140f, 0.610f + up, 0.150f); o.Blade = V(-0.25f, 0.9f, 0.45f); o.RPole = low; o.Left = Left(belt); o.LPole = Left(wide); }
                    else if (kind == 2) { o.Right = V(0.060f, 0.610f + up, 0.165f); o.Blade = V(-0.80f, 0.35f, 0.35f + 0.25f * Sin(l.Time * 2.2)); o.Left = V(-0.050f, 0.600f + up, 0.175f); o.RPole = wide; o.LPole = Left(wide); }
                    else if (kind == 3) { o.Left = Left(hip); o.LPole = Left(wide); o.Blade = V(0.10f, -0.35f, 0.95f); }
                    break;
                case Hold.Sword: case Hold.Axe:
                    if (kind == 0) { o.Left = Left(belt); o.LPole = Left(wide); o.Blade = V(0.20f, -0.46f, 0.84f); }
                    else if (kind == 1) { o.Right = V(0.178f, 0.650f + up, 0.125f); o.Blade = V(0.10f, 0.72f, -0.68f); o.RPole = low; } // on the shoulder
                    else if (kind == 2 && !shield && r.Hold == Hold.Sword) { o.Right = V(0.115f, 0.560f + up, 0.160f); o.Left = V(-0.085f, 0.525f + up, 0.170f); o.Blade = V(-0.80f, -0.42f, 0.30f); o.RPole = wide; o.LPole = Left(wide); } // the blade flat across his thighs
                    else if (kind == 2) { o.Right = V(0.185f, 0.515f + up, 0.070f); o.Blade = V(0.34f, -0.44f, 0.82f); }
                    else { o.Right = V(0.165f, 0.525f + up, 0.115f); o.Blade = V(-0.42f, -0.42f, 0.80f); o.RPole = low; }
                    break;
                case Hold.Dagger:
                    if (kind == 1) { o.Right = V(0.075f, 0.640f + up, 0.150f); o.Left = V(-0.035f, 0.625f + up, 0.150f); o.Blade = V(-0.75f, 0.50f, 0.30f); o.RPole = wide; o.LPole = Left(wide); } // trying the edge
                    else if (kind == 2) { o.Left = Left(belt); o.LPole = Left(wide); o.Right = V(0.170f, 0.535f + up, 0.100f); o.Blade = V(-0.20f, 0.10f, 1); }
                    else if (kind == 3) { o.Left = Left(behind); o.LPole = Left(wide); o.Blade = V(0.10f, -0.85f, 0.45f); }
                    break;
                case Hold.Katana:
                    if (kind == 1) { o.Right = V(0.165f, 0.655f + up, 0.120f); o.Blade = V(0.12f, 0.70f, -0.70f); o.RPole = low; o.Left = Left(hang); }
                    else if (kind == 2) { o.Right = V(0.185f, 0.515f + up, 0.060f); o.Blade = V(0.25f, -0.65f, 0.70f); o.Left = Left(belt); o.LPole = Left(wide); }
                    else { o.Right = kind == 0 ? V(0.090f, 0.545f + up, 0.180f) : V(0.080f, 0.565f + up, 0.185f); o.Blade = kind == 0 ? V(-0.10f, -0.42f, 0.90f) : V(-0.12f, 0.75f, 0.75f); o.Left = o.Right - o.Blade.normalized * 0.07f + V(-0.015f, 0, 0); o.RPole = wide; o.LPole = Left(wide); }
                    break;
                case Hold.Bow:
                    if (kind == 0) { o.Left = V(-0.178f, 0.505f + up, 0.060f); o.Blade = V(0.10f, 0.45f, 0.90f); }
                    else if (kind == 1) { o.Left = V(-0.170f, 0.600f + up, 0.145f); o.Blade = V(0.10f, 1, 0.10f); o.Right = belt; o.RPole = wide; }
                    else if (kind == 2) { o.Left = V(-0.130f, 0.560f + up, 0.150f); o.Blade = V(0.72f, 0.72f, 0.15f); o.Right = hip; o.RPole = wide; o.LPole = Left(wide); }
                    else { o.Left = V(-0.175f, 0.520f + up, 0.090f); o.Blade = V(-0.10f, 0.85f, 0.55f); o.Right = V(0.030f, 0.665f + up, 0.125f); o.RPole = wide; } // a hand at the strap
                    break;
                default:
                    if (kind == 1) { o.Right = V(-0.045f, 0.675f + up, 0.130f); o.Left = V(0.045f, 0.655f + up, 0.145f); o.RPole = V(1, -0.6f, 0); o.LPole = V(-1, -0.6f, 0); } // arms crossed
                    else if (kind == 2) { o.Right = hip; o.RPole = wide; if (((int)(l.Seed * 10) & 1) == 0) { o.Left = Left(hip); o.LPole = Left(wide); } }
                    else if (kind == 3) { o.Right = behind; o.Left = Left(behind) + V(0.03f, -0.02f, 0); o.RPole = wide; o.LPole = Left(wide); }
                    break;
            }
            if (shield) { o.Left = V(-0.185f, 0.585f + up, 0.115f); o.LPole = V(-1, -0.4f, -0.4f); } return o;
        }

        private static Arms Blow(Rig r, Life l, float t)
        {
            var o = new Arms { RPole = V(0.7f, -0.3f, -0.8f), LPole = V(-0.7f, -0.3f, -0.8f), Left = V(-0.17f, 0.62f, 0.16f), Right = V(0.17f, 0.62f, 0.2f), Blade = V(0, 0.3f, 1) }; float j = Jab(t);
            switch (r.Hold)
            {
                case Hold.Staff: o.Right = Vector3.LerpUnclamped(V(0.17f, 0.74f, 0.13f), V(0.04f, 0.78f, 0.385f), j); o.Blade = Vector3.LerpUnclamped(V(0.10f, 1, 0.05f), V(-0.06f, 0.42f, 1.1f), j); o.Left = o.Right - o.Blade.normalized * 0.17f + V(-0.03f, 0, 0.01f); break;
                case Hold.Spear: o.Right = Vector3.LerpUnclamped(V(0.20f, 0.68f, 0.00f), V(0.08f, 0.73f, 0.36f), j); o.Blade = V(-0.08f, 0.02f, 1); o.Left = o.Right + V(-0.07f, -0.01f, 0.10f); break;
                case Hold.Wand: o.Right = Vector3.LerpUnclamped(V(0.21f, 0.92f, 0.08f), V(0.03f, 0.78f, 0.40f), j); o.Blade = Vector3.LerpUnclamped(V(0.1f, 1, -0.05f), V(-0.05f, 0.12f, 1), j); o.Left = V(-0.20f, 0.60f, 0.12f - 0.05f * j); break;
                case Hold.Cast: o.Right = Vector3.LerpUnclamped(V(0.27f, 0.90f, 0.05f), V(0.075f, 0.80f, 0.40f), j); o.Left = Vector3.LerpUnclamped(V(-0.27f, 0.90f, 0.05f), V(-0.075f, 0.80f, 0.40f), j); break;
                case Hold.Dagger: o.Right = Vector3.LerpUnclamped(V(0.20f, 0.72f, 0.05f), V(0.00f, 0.76f, 0.40f), j); o.Blade = Vector3.Lerp(V(-0.1f, 0.35f, 1), V(-0.08f, 0, 1), j); o.Left = V(-0.18f, 0.66f, 0.13f - 0.05f * j); break;
                case Hold.Bow: { float p = Pull(t); o.Left = V(-0.20f, 0.785f, 0.255f); o.Blade = V(0.10f, 1, 0.12f); o.Right = Vector3.Lerp(V(-0.165f, 0.785f, 0.185f), V(-0.02f, 0.805f, -0.015f), p); o.RPole = V(1, 0.15f, -0.5f); o.LPole = V(-0.2f, -1, -0.2f); break; }
                case Hold.Katana:
                {
                    float s = Swing(t, out _, out float h), m = l.Left ? -1 : 1; o.Right = V(m * 0.18f * s, 0.73f + 0.20f * h, 0.31f - 0.11f * Math.Abs(s)); float an = m * s * 1.75f; o.Blade = V(Sin(an), 0.25f + 0.75f * h, Cos(an)); o.Left = o.Right - o.Blade.normalized * 0.065f; break;
                }
                case Hold.Claws: { float s = Swing(t, out _, out float h); var hit = V(0.33f * s + 0.05f, 0.74f + 0.24f * h, 0.34f - 0.14f * Math.Abs(s)); var rest = V(0.24f, 0.58f, 0.10f); if (l.Left) { o.Left = V(-hit.x, hit.y, hit.z); o.Right = rest; } else { o.Right = hit; o.Left = V(-rest.x, rest.y, rest.z); } o.RPole = V(1, 0.2f, -0.6f); o.LPole = V(-1, 0.2f, -0.6f); break; }
                case Hold.Sword: case Hold.Axe:
                {
                    float s = Swing(t, out _, out float h), m = l.Left ? -1 : 1, an = m * s * 1.95f + 0.1f; o.Right = V(0.05f + 0.29f * m * s, 0.72f + 0.21f * h, 0.32f - 0.17f * Math.Abs(s)); o.Blade = V(Sin(an), 0.10f + 0.95f * Math.Max(0, h), Cos(an)); o.Left = V(-0.20f, 0.60f, 0.10f - 0.10f * s); break;
                }
            }
            if (r.Shield || l.Shield) { o.Left = V(-0.17f, 0.66f, 0.20f); o.LPole = V(-1, -0.5f, -0.3f); }
            return o;
        }

        // ---- abilities: wind up, strike, follow through, recover

        private static Vector3 Key(float q, Vector3 a, float ta, Vector3 b, float tb, Vector3 c, float tc, Vector3 d) => q < ta ? Vector3.Lerp(a, b, Ease(q / ta)) : q < tb ? Vector3.Lerp(b, c, Sure.Powf(Mathf.Clamp01((q - ta) / (tb - ta)), 1.7f)) : Vector3.Lerp(c, d, Ease((q - tb) / Math.Max(0.01f, tc - tb)));
        private static float Key(float q, float a, float ta, float b, float tb, float c, float tc, float d) => Key(q, V(a, 0, 0), ta, V(b, 0, 0), tb, V(c, 0, 0), tc, V(d, 0, 0)).x;

        /// <summary>By the item's SlotType, the same motions our own hands make in first person. twist: the chest to the own right; duck: forward.</summary>
        private static Arms Ability(int kind, float q, float time, out float twist, out float duck)
        {
            var o = new Arms { Right = V(0.20f, 0.56f, 0.12f), Left = V(-0.18f, 0.62f, 0.18f), RPole = V(0.7f, -0.4f, -0.7f), LPole = V(-0.7f, -0.4f, -0.7f), Blade = V(0.1f, 0.5f, 1) }; twist = 0; duck = 0; float t = (float)Math.Sin(Math.PI * q);
            switch (kind)
            {
                case 4: o.Left = V(-0.055f, 0.735f + 0.10f * Ease(q * 1.6f), 0.255f); o.Right = Key(q, V(0.10f, 0.74f, 0.24f), 0.3f, V(-0.02f, 0.83f, 0.25f), 0.6f, V(0.22f, 1.02f, 0.14f), 1, V(0.20f, 0.70f, 0.12f)); duck = 0.10f - 0.22f * Ease(q * 1.5f); break; // the page is turned, the blessing thrown up
                case 11: o.Left = V(-0.115f, 0.765f, 0.245f); o.Right = Key(q, V(0.20f, 0.70f, 0.10f), 0.35f, V(0.25f, 0.90f, -0.05f), 0.55f, V(0.04f, 0.79f, 0.37f), 1, V(0.17f, 0.62f, 0.16f)); twist = Key(q, 0, 0.35f, 0.55f, 0.55f, -0.40f, 1, 0); duck = Key(q, 0, 0.35f, -0.10f, 0.55f, 0.16f, 1, 0); break;
                case 5: o.Left = Key(q, V(-0.18f, 0.66f, 0.16f), 0.28f, V(-0.20f, 0.72f, 0.06f), 0.5f, V(-0.03f, 0.77f, 0.375f), 1, V(-0.18f, 0.64f, 0.16f)); o.LPole = V(-1, -0.4f, -0.3f); o.Right = V(0.24f, 0.58f, -0.02f); twist = Key(q, 0, 0.28f, -0.55f, 0.5f, 0.70f, 1, 0); duck = Key(q, 0, 0.28f, -0.06f, 0.5f, 0.24f, 1, 0); break; // the shoulder goes behind the shield
                case 16: o.Right = Key(q, V(0.18f, 0.60f, 0.15f), 0.3f, V(0.12f, 0.66f, 0.20f), 0.55f, V(0.34f, 0.93f, 0.02f), 1, V(0.22f, 0.55f, 0.08f)); o.Left = V(-o.Right.x, o.Right.y, o.Right.z); duck = Key(q, 0, 0.3f, 0.28f, 0.55f, -0.30f, 1, 0); break; // gathers itself, then shouts with open arms
                case 13: o.Left = Key(q, V(-0.24f, 0.68f, 0.06f), 0.25f, V(-0.33f, 0.80f, -0.06f), 0.65f, V(0.14f, 0.84f, 0.25f), 1, V(-0.16f, 0.62f, 0.16f)); o.Right = V(0.18f, 0.60f, 0.14f - 0.10f * t); twist = Key(q, 0, 0.25f, -0.7f, 0.65f, 0.85f, 1, 0); duck = 0.24f * t; break;
                case 15: o.Left = V(-0.20f, 0.785f, 0.265f); o.LPole = V(-0.2f, -1, -0.2f); o.RPole = V(1, 0.2f, -0.5f); o.Blade = V(0.10f, 1, 0.12f); o.Right = q < 0.35f ? Vector3.Lerp(V(0.12f, 0.80f, 0.04f), V(0.11f, 1.02f, -0.10f), Ease(q / 0.35f)) : q < 0.62f ? Vector3.Lerp(V(0.11f, 1.02f, -0.10f), V(-0.06f, 0.80f, 0.21f), Ease((q - 0.35f) / 0.27f)) : Vector3.Lerp(V(-0.06f, 0.80f, 0.21f), V(0.12f, 0.82f, 0.0f), Ease((q - 0.62f) / 0.22f)); twist = -0.85f; break; // back over the shoulder, onto the string
                case 12: o.Left = Key(q, V(-0.14f, 0.70f, 0.20f), 0.25f, V(-0.10f, 0.64f, 0.22f), 0.5f, V(-0.09f, 1.13f, 0.12f), 1, V(-0.12f, 1.02f, 0.14f)); o.Right = V(0.23f, 0.60f + 0.05f * t, 0.10f); duck = Key(q, 0, 0.25f, 0.14f, 0.5f, -0.16f, 1, -0.05f); break;
                case 19: o.Left = Key(q, V(-0.14f, 0.70f, 0.20f), 0.3f, V(-0.10f, 0.76f, 0.16f), 0.55f, V(-0.05f, 0.90f, 0.34f), 1, V(-0.08f, 0.80f, 0.26f)); o.Right = V(0.21f, 0.74f + 0.10f * t, 0.12f + 0.05f * Sin(time * 22) * t); duck = 0.14f * t; twist = 0.25f * t; break;
                case 21: case 22: { float a = q * 9; o.Left = V(-0.07f, 0.80f + 0.09f * t, 0.27f); o.Right = V(0.07f + 0.06f * Cos(a), 0.86f + 0.09f * t + 0.05f * Sin(a), 0.25f + 0.03f * Sin(a)); duck = -0.10f * t; break; }
                case 18: case 20: o.Left = Key(q, V(-0.18f, 0.60f, 0.14f), 0.35f, V(-0.24f, 1.03f, -0.13f), 0.55f, V(-0.05f, 0.80f, 0.38f), 1, V(-0.16f, 0.58f, 0.18f)); o.Right = Key(q, V(0.18f, 0.60f, 0.14f), 0.35f, V(0.14f, 0.82f, 0.29f), 0.55f, V(0.26f, 0.58f, -0.05f), 1, V(0.20f, 0.52f, 0.08f)); twist = Key(q, 0, 0.35f, -0.75f, 0.55f, 0.65f, 1, 0); duck = Key(q, 0, 0.35f, -0.24f, 0.55f, 0.32f, 1, 0); break;
                case 25: o.Left = Key(q, V(-0.10f, 0.66f, 0.18f), 0.28f, V(0.13f, 0.76f, 0.15f), 0.46f, V(-0.31f, 0.80f, 0.27f), 1, V(-0.20f, 0.56f, 0.12f)); twist = Key(q, 0, 0.28f, 0.65f, 0.46f, -0.50f, 1, 0); duck = 0.12f * t; break;
                case 23: o.Left = Key(q, V(-0.16f, 0.66f, 0.18f), 0.32f, V(-0.21f, 1.02f, 0.02f), 0.52f, V(-0.05f, 0.80f, 0.38f), 1, V(-0.12f, 0.70f, 0.24f)); o.Right = V(0.23f, 0.62f, 0.0f); twist = Key(q, 0, 0.32f, -0.45f, 0.52f, 0.55f, 1, 0); duck = Key(q, 0, 0.32f, -0.12f, 0.52f, 0.20f, 1, 0); break;
                case 27: o.Left = Key(q, V(-0.14f, 0.62f, 0.16f), 0.28f, V(0.15f, 0.88f, 0.15f), 0.52f, V(-0.31f, 0.60f, 0.16f), 1, V(-0.20f, 0.52f, 0.12f)); o.Right = V(0.24f, 0.62f, 0.02f); twist = Key(q, 0, 0.28f, 0.8f, 0.52f, -0.75f, 1, 0); duck = 0.20f * t; break;
                case 28: o.Left = V(-0.235f, 0.735f + 0.015f * Sin(time * 5), 0.155f); o.Right = V(0.035f, 0.635f + 0.030f * Sin(time * 19), 0.215f); o.RPole = V(1, -0.2f, -0.4f); twist = 0.10f * Sin(time * 4.7f); duck = 0.10f + 0.05f * Sin(time * 9.4f); break;
                default: o.Left = V(-0.13f, 0.80f, 0.27f); break;
            }
            return o;
        }

        /// <summary>What hangs: cape, hem, hood, tails, and what flaps.</summary>
        private static void Loose(Rig r, Life l, float w, float run)
        {
            float wind = Sin(l.Time * 1.3 + l.Seed) * 0.5f + Sin(l.Time * 2.9 + l.Seed * 2) * 0.25f, flutter = Sin(l.Time * 9 + l.Seed) * 0.05f * run;
            float bowed = 0; if (Acts(r)) { var up = turn[Chest].Y; var fore = turn[Chest].Z; fore.y = 0; fore = Statue.Unit(fore, Vector3.forward); bowed = Mathf.Clamp(Mathf.Atan2(up.x * fore.x + up.z * fore.z, Math.Max(0.05f, up.y)), -0.25f, 1.35f) * (1 - Mathf.Clamp01(l.Fall * 6)); } // how far the chest is bent forward: a cape lies on the back, then hangs from it
            if (r.Count > Cape + 2)
            {
                float nod = Mathf.Clamp(l.Loose.x, -0.3f, 0.55f), roll = l.Loose.y; var upright = turn[Chest].Back() * Turn.Yaw(0); // hangs down whatever the chest does
                Set(r, Cape, Turn.Euler(0.06f - bowed * 0.12f + nod * 0.55f + 0.02f * wind, 0, roll * 0.4f)); Set(r, Cape + 1, Turn.Euler(-bowed * 0.55f + nod * 0.35f + 0.03f * wind + flutter, 0, roll * 0.3f)); Set(r, Cape + 2, Turn.Euler(-bowed * 0.33f + Mathf.Clamp(l.Soft.x, -0.3f, 0.6f) * 0.45f - 0.04f * wind + flutter * 2, 0, l.Soft.y * 0.5f));
            }
            if (r.Count > CapeL + 2 && r.Gait == Gait.Human) for (int side = 0; side < 2; side++)
            {
                // the outer chains lag behind the middle one, each in its own beat, so that a wave runs through the cloth
                int at = side == 0 ? CapeR : CapeL; float m = side == 0 ? 1 : -1, nod = Mathf.Clamp(l.Loose.x, -0.3f, 0.55f), roll = l.Loose.y, t = l.Time * (2.1f + 3.2f * run) + l.Seed + side * 1.9f, wave = 0.035f + 0.075f * w; Set(r, at, Turn.Euler(0.05f - bowed * 0.12f + nod * 0.48f + wave * 0.5f * Sin(t), 0, roll * 0.45f + m * 0.03f)); Set(r, at + 1, Turn.Euler(-bowed * 0.55f + nod * 0.30f + l.Soft.x * 0.10f + wave * Sin(t - 0.9f), 0, roll * 0.25f + m * wave * 0.6f * Sin(t * 0.8f))); Set(r, at + 2, Turn.Euler(-bowed * 0.33f + Mathf.Clamp(l.Soft.x, -0.3f, 0.6f) * 0.42f + wave * 1.5f * Sin(t - 1.9f), 0, l.Soft.y * 0.45f + m * wave * Sin(t * 0.8f - 1)));
            }
            if (r.Count > SideL && r.Gait == Gait.Human)
            {
                // knees push the front of a skirt, heels the back; what they leave alone follows a moment later
                var h = turn[Hips].Back(); Vector3 o = place[Hips]; Vector3 kr = h * (place[RShin] - o), kl = h * (place[LShin] - o), fr = h * (place[RFoot] - o), fl = h * (place[LFoot] - o); float ahead = Math.Max(Math.Max(kr.z, kl.z), 0), behind = Math.Min(Math.Min(fr.z, fl.z) * (r.Robe ? 0.90f : 0.62f), 0); l.GoalF = -Mathf.Atan2(ahead, 0.27f) * 1.08f; l.GoalB = Mathf.Atan2(-behind, 0.30f) * 1.08f; if (r.Acts && r.Robe) { float Lift(Vector3 q) => q.z > -0.05f ? 0 : Mathf.Atan2(-q.z + 0.020f, Math.Max(0.10f, -q.y - 0.02f)); l.GoalB = Mathf.Clamp(Math.Max(l.GoalB, Math.Max(Lift(fr), Lift(fl)) * 1.05f), 0, 1.25f); } /* a heel thrown up behind takes the cloth with it */ l.GoalS = Mathf.Clamp((fr.x + fl.x) * 0.9f, -0.35f, 0.35f);
                float drag = l.Soft.x * 0.34f, calm = 0.012f * wind, beat = l.Phase * 2 * Mathf.PI, kick = 0.24f * w * Math.Max(0, Sin(beat * 2 - 0.5f)), swish = 0.17f * w * Sin(beat - 0.7f); float fF = Math.Min(l.SkirtF + drag * 0.55f, 0.10f + drag * 0.4f), fB = Math.Max(l.SkirtB, drag) + drag * 0.25f; Set(r, Front, Turn.Euler(fF + calm, 0, l.SkirtS * 0.7f + l.Soft.y * 0.25f)); Set(r, Front2, Turn.Euler(Math.Max(0, -fF) * 0.80f + drag * 0.30f + calm * 2 - kick, 0, l.Soft.y * 0.30f + swish)); /* below the knee it falls straight again */ Set(r, Back, Turn.Euler(fB + calm, 0, l.SkirtS * 0.7f + l.Soft.y * 0.25f)); Set(r, Back2, Turn.Euler(drag * 0.45f - fB * 0.25f - calm * 2 + flutter + kick * 0.8f, 0, l.Soft.y * 0.35f - swish)); foreach (int side in sides) { bool right = side == SideR; float m = right ? 1 : -1; var knee = right ? kr : kl; Set(r, side, Turn.Euler(-Mathf.Atan2(knee.z, 0.25f) * 0.85f + drag * 0.5f + calm, 0, m * Math.Max(0, Mathf.Atan2(m * knee.x - 0.070f, 0.25f)) * 0.7f + l.Soft.y * 0.30f)); } // each side goes with its own leg
            }
            if (r.Count > CapeL + 2 && r.Gait == Gait.Human) Clear(r, l);
            if (r.Count > Hem) Set(r, Hem, Turn.Euler(l.Soft.x * 0.30f + 0.015f * wind, 0, l.Soft.y * 0.30f)); if (r.Count > Hood) Set(r, Hood, Turn.Euler(l.Loose.x * 0.35f + 0.03f * wind, 0, l.Loose.y * 0.4f));
            for (int i = 0; i < r.Locks.Length; i++) { float t = l.Time * 1.7f + i * 2.1f + l.Seed; Set(r, r.Locks[i], Turn.Euler(0.24f * Sin(t) + 0.10f * Sin(t * 2.3f) - 0.35f * l.Fight, 0.22f * Sin(t * 0.8f + 1), 0.24f * Sin(t * 1.1f + 2))); }
            Tails(r, l, w); Wings(r, l, w);
        }
        [ThreadStatic] private static Vector4[] solid;
        /// <summary>A cape lies outside whatever is under it: knees, shins, heels, toes and the back of a skirt swing its three chains back as far as they need, and below them it falls straight again.</summary>
        private static void Clear(Rig r, Life l)
        {
            var q = solid ??= new Vector4[20]; int n = 0; void Add(Vector3 at, float round) => q[n++] = new Vector4(at.x, at.y, at.z, round); float wide = r.Heavy ? 1.2f : 1;
            for (int side = 0; side < 2; side++)
            {
                int thigh = side == 0 ? RThigh : LThigh, shin = thigh + 1, foot = thigh + 2; Vector3 k = place[shin], f = place[foot]; Add(Vector3.Lerp(place[thigh], k, 0.55f), 0.062f * wide); Add(k, 0.052f * wide); Add(Vector3.Lerp(k, f, 0.33f), 0.052f * wide); Add(Vector3.Lerp(k, f, 0.68f), 0.046f * wide); Add(f, 0.044f * wide); Add(f + turn[foot] * new Vector3(0, -0.022f, -0.026f), 0.038f * wide); Add(f + turn[foot] * new Vector3(0, -0.026f, 0.050f), 0.034f); Add(f + turn[foot] * new Vector3(0, -0.028f, 0.100f), 0.026f);
            }
            if (r.Robe) { var b = place[Back2]; Add(b, 0.022f); Add(b + turn[Back2] * new Vector3(0, -0.12f, -0.012f), 0.024f); Add(b + turn[Back2] * new Vector3(0, -0.24f, -0.024f), 0.026f); }
            float dt = l.Cape == null ? 0 : l.Time - l.CapeAt; if (dt < 0 || dt > 0.25f) dt = 0; l.CapeAt = l.Time; var keep = l.Cape ??= new float[18]; /* cloth gives way at once and falls back slowly */ float give = dt <= 0 ? 1 : 1 - (float)Math.Exp(-dt * 30f), fall = dt <= 0 ? 1 : 1 - (float)Math.Exp(-dt * 3f); Chain(r, Cape, 0, q, n, keep, 0, give, fall); Chain(r, CapeR, 1, q, n, keep, 6, give, fall); Chain(r, CapeL, -1, q, n, keep, 12, give, fall);
        }
        private static void Chain(Rig r, int a, int side, Vector4[] q, int n, float[] keep, int at, float give, float fall)
        {
            Turn l0 = turn[Chest].Back() * turn[a], l1 = turn[a].Back() * turn[a + 1], l2 = turn[a + 1].Back() * turn[a + 2]; float carry = 0, swung = 0;
            for (int i = 0; i < 3; i++)
            {
                var own = i == 0 ? l0 : i == 1 ? l1 : l2; float far = i < 2 ? (r.Joint[a + i + 1] - r.Joint[a + i]).magnitude : 0.34f, most = 0, out_ = 0; Set(r, a + i, Turn.Nod(-carry * 0.85f) * Turn.Roll(-side * swung * 0.85f) * own); var back = turn[a + i].Back(); var from = place[a + i];
                for (int j = 0; j < n; j++)
                {
                    var d = back * (new Vector3(q[j].x, q[j].y, q[j].z) - from); float down = -d.y, x = side == 0 ? Math.Abs(d.x) : -side * d.x, near = 1 - Ease((x - (side == 0 ? 0.14f : 0.12f)) / 0.12f); if (down <= 0 || near <= 0) continue; /* x: how far inside the chain; below 0: outside */
                    if (side != 0) near *= 1 - Ease((-x - 0.18f) / 0.08f); float deep = Ease(down / 0.05f) * (1 - Ease((down - far - 0.06f) / 0.06f)); if (side != 0) { float ahead = Ease((d.z + 0.05f) / 0.06f) * (1 - Ease((d.z - 0.20f) / 0.08f)) * Ease((0.10f - x) / 0.08f) * deep; if (ahead > 0) out_ = Math.Max(out_, ahead * (float)(Math.Atan2(-x, down) + Sure.Asin(Mathf.Clamp((q[j].w + 0.0f) / Math.Max((float)Sure.Sqrt(x * x + down * down), 0.05f), -1, 1)))); } near *= deep; if (near <= 0) continue; float h = (float)Sure.Sqrt(d.y * d.y + d.z * d.z), angle = (float)(Math.Atan2(-d.z, down) + Sure.Asin(Mathf.Clamp((q[j].w + 0.012f + (side == 0 ? 0 : Mathf.Clamp(0.03f - x, 0, 0.16f) * 0.9f)) / Math.Max(h, 0.05f), -1, 1))); most = Math.Max(most, angle * near);
                }
                most = Math.Min(most, 1.5f); out_ = Math.Min(out_, 1.1f); float Soft(int k, float goal) => keep[k] += (goal - keep[k]) * (goal > keep[k] ? give : fall); most = Soft(at + i * 2, most); out_ = Soft(at + i * 2 + 1, out_); if (most > 0 || out_ > 0) Set(r, a + i, Turn.Nod(most - carry * 0.85f) * Turn.Roll(side * (out_ - swung * 0.85f)) * own); carry = carry * 0.15f + most; swung = swung * 0.15f + out_;
            }
        }
        private static readonly int[] sides = { SideR, SideL };
        private static void Tails(Rig r, Life l, float w)
        {
            for (int i = 0; i < r.Tail.Length; i++) { float t = l.Time * (1.6f + 2.5f * w) * r.Wave - i * 0.75f + l.Seed; Set(r, r.Tail[i], Turn.Euler(l.Loose.x * 0.12f + 0.05f * Sin(t * 0.7f + 1), (0.10f + 0.05f * i) * Sin(t) + l.Turned * 0.25f, 0)); }
        }
        private static void Wings(Rig r, Life l, float w)
        {
            if (r.Wings.Length < 4) return; float rate = r.Flap > 0 ? r.Flap : 0; double t = l.Time * rate * 2 * Math.PI + l.Seed; float beat = r.Flap > 0 ? Sin(t) : 0, late = r.Flap > 0 ? Sin(t - 0.9) : 0, idle = Sin(l.Time * 1.1 + l.Seed) * 0.06f; float open = r.Flap > 0 ? 0 : -0.15f + 0.55f * l.Coil + 0.25f * l.Threat - 0.30f * l.Snap + 0.12f * w;
            for (int k = 0; k < 2; k++) { float m = k == 0 ? 1 : -1; Set(r, r.Wings[k * 2], Turn.Euler(0, m * (idle - 0.10f * l.Fall), m * (beat * 0.75f + open + idle + 0.10f - l.Fall * 0.8f))); Set(r, r.Wings[k * 2 + 1], Turn.Euler(0, m * idle, m * (late * 0.55f + open * 0.5f - l.Fall * 0.6f))); }
        }

        // a person's upper half on a snake's tail
        private static void Coil(Rig r, Life l)
        {
            double t = l.Time * 1.2 + l.Phase * 6.28; float w = l.Walk; for (int i = 0; i < r.Tail.Length; i++) Set(r, r.Tail[i], Turn.Yaw(0.16f * r.Wave * Sin(t - i * 0.95 + 1) * (0.5f + 0.7f * w)));
        }

        // ---- slimes, eyes, spirits, flames: squeezed and stretched, or floating

        /// <summary>Things: they stand or hover, shake when hit, and fall to the side. Spine: parts that turn round; without them all of it does.</summary>
        private static void Still(Rig r, Life l)
        {
            float down = Ease(l.Fall * 1.2f), hurt = l.Hurt * l.Hurt, jab = l.Snap - 0.5f * l.Coil, spin = l.Time * r.Wave + l.Seed; turn[0] = Turn.Euler(0.07f * hurt * Sin(l.Time * 47) - jab * 0.05f, r.Floats && r.Spine.Length == 0 && r.Wave > 0 ? spin : 0, 0.07f * hurt * Sin(l.Time * 41 + 1) + down * 1.2f); place[0] = r.Joint[0] + V(0, r.Hover * (1 + Sin(l.Time * 1.6 + l.Seed)) * (1 - down) - down * (r.Floats ? r.Joint[0].y * 0.8f : 0.02f), 0);
            for (int i = 1; i < r.Count; i++) Follow(r, i); foreach (int i in r.Spine) Set(r, i, Turn.Yaw(spin)); if (r.Spine.Length > 0) for (int i = 1; i < r.Count; i++) if (r.Parent[i] != 0) Follow(r, i);
        }

        // ---- from the game's state to what the poses want

        /// <summary>One frame on. speed: tiles a second in the figure's own size; way: that speed's direction in its own space.</summary>
        public static void Advance(Rig r, Life l, float dt, float speed, Vector3 way, bool walking)
        {
            dt = Math.Min(dt, 0.1f); l.Time += dt; float Toward(float from, float to, float rate) => from + (to - from) * (1 - (float)Math.Exp(-rate * dt)); l.Walk = Toward(l.Walk, walking ? 1 : 0, 11); if (walking) { l.Speed = Toward(l.Speed, speed, 10); l.Way = Vector3.Lerp(l.Way, way, 1 - (float)Math.Exp(-14 * dt)); }
            l.Push = Toward(l.Push, Mathf.Clamp(((walking ? speed : 0) - l.Speed * l.Walk) / Math.Max(0.05f, r.Stride) * 0.16f, -1, 1), 11);
            Pace(r, l.Speed, out float steps, out _, out _); if (Acts(r)) steps = MoveBook.Book.Beat(l.Speed / LegOf(r)); if (l.Walk > 0.02f) l.Phase += steps * dt; if (l.Phase > 1000) l.Phase -= 1000; if (walking) l.Run += speed * dt; if (l.Run > 748) l.Run -= 747.9983f; /* a thousand windings of a snake's track */ if (l.Struck) { l.Struck = false; l.Hurt = 1; } else l.Hurt = Math.Max(0, l.Hurt - dt * 3.2f);
            l.SkirtF = Toward(l.SkirtF, l.GoalF, l.GoalF < l.SkirtF ? 34 : 9); l.SkirtB = Toward(l.SkirtB, l.GoalB, l.GoalB > l.SkirtB ? 30 : 8); l.SkirtS = Toward(l.SkirtS, l.GoalS, 10); // pushed at once, falling back slowly
            // what hangs is dragged behind and swings past
            var drag = new Vector2(Mathf.Clamp(l.Way.z * l.Speed / Math.Max(0.05f, r.Stride) * 0.115f, -0.5f, 1.15f), Mathf.Clamp(-l.Way.x * l.Speed / Math.Max(0.05f, r.Stride) * 0.09f - l.Turned * 0.35f, -0.8f, 0.8f)) * l.Walk; Spring(ref l.Loose, ref l.LooseSpeed, drag, 70, 9, dt); Spring(ref l.Soft, ref l.SoftSpeed, l.Loose, 55, 6, dt);
        }
        private static void Spring(ref Vector2 at, ref Vector2 speed, Vector2 goal, float stiff, float damp, float dt) { while (dt > 0) { float h = Math.Min(dt, 0.02f); speed += ((goal - at) * stiff - speed * damp) * h; at += speed * h; dt -= h; } }
    }
}
