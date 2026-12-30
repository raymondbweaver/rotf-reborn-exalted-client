using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using RotfReborn.WorldView;
using UnityEngine;
using Motion = RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>Where shots hit somebody a moment ago and which way they flew, so that he who was hit gives way in that direction; and the air that chips, drops and dust fly through.</summary>
    public static class Blows
    {
        private struct Blow { public float X, Y, Angle, At; } private static readonly Blow[] last = new Blow[48]; private static int next; public static MagicView Magic; private static readonly Dictionary<int, int> hues = new Dictionary<int, int>(); /* what colour somebody's shots are */ public static void Hue(int owner, int rgb) { if (hues.TryGetValue(owner, out int was) && was == rgb) return; if (hues.Count > 900) hues.Clear(); hues[owner] = rgb; } public static bool HueOf(int owner, out int rgb) => hues.TryGetValue(owner, out rgb);
        public static void Note(double x, double y, double angle) { last[next] = new Blow { X = (float)x, Y = (float)y, Angle = (float)angle, At = Time.realtimeSinceStartup }; next = (next + 1) % last.Length; }
        public static bool Near(float x, float y, float reach, out float angle, out Vector2 at)
        {
            float best = reach * reach, t = Time.realtimeSinceStartup; angle = 0; at = new Vector2(x, y); bool any = false; for (int i = 0; i < last.Length; i++) { ref var b = ref last[i]; if (t - b.At > 0.35f || b.At <= 0) continue; float dx = b.X - x, dy = b.Y - y, d = dx * dx + dy * dy; if (d < best) { best = d; angle = b.Angle; at = new Vector2(b.X, b.Y); any = true; } } return any;
        }
    }

    public partial class Life { internal int Gap1, Gap2, Gap3, Gap4, FlashAt, BlowAt = -100000, ChipAt, Ready; internal int StainAt; internal float StepPhase, Trod, WindTo; internal int Wounds; /* how torn it is, 0 to 7, and eight times what shows there */ internal bool Told, Hued, Flip; /* left and right changed places */ internal float Grown = 1; internal float Bed; internal byte Matter = 255; internal Color Bloody, Hide, Shine; }
}

namespace RotfReborn.WorldView
{
    /// <summary>What goes on in a monster: whom it watches, when it will strike, what a hit does to it, where its feet fall, and how it ends.</summary>
    public sealed partial class WorldObjects
    {
        private readonly Dictionary<int, int> rhythm = new Dictionary<int, int>(); // milliseconds between the shots of a kind, where they are regular
        private const byte Flesh = 0, Hard = 1, Misty = 2, Goo = 3, Bony = 4, Burning = 5, Horny = 6;

        /// <summary>Once a frame for everybody who is no player, before it is turned.</summary>
        private void Mind(ObjectView v, Shown l, float dt, bool walking, bool ready, ref float want)
        {
            var e = v.E; var rig = l.Body.Rig; if (l.Matter == 255 && l.Body == l.Want) { Matter(l, v); uint h = (uint)e.Id * 2654435761u; l.Flip = (h >> 9 & 1) == 1 && rig.Gait != Gait.Human && rig.Gait != Gait.Still; l.Grown = 0.93f + 0.14f * (h >> 16 & 255) / 255f; }
            // it strikes in its own measure: when that is known, it draws back before the shot comes
            long since = (long)now - e.AttackStart; if (e.AttackStart != int.MinValue && since >= 0 && e.AttackStart != l.BlowAt)
            {
                int gap = l.BlowAt > 0 ? e.AttackStart - l.BlowAt : 0; if (gap > 130) { l.Gap4 = l.Gap3; l.Gap3 = l.Gap2; l.Gap2 = l.Gap1; l.Gap1 = gap; if (l.Gap2 > 0 && Math.Abs(l.Gap1 - l.Gap2) < l.Gap1 * 0.16f && l.Gap1 < 6000) rhythm[e.Type] = (l.Gap1 + l.Gap2) / 2; l.Style++; } l.BlowAt = e.AttackStart; l.Hued = false;
            }
            if (!l.Hued && l.Matter != 255 && since > 40 && since < 400 && Blows.HueOf(e.Id, out int hue)) { l.Hued = true; Color g = new Color32((byte)(hue >> 16), (byte)(hue >> 8), (byte)hue, 255); g /= Mathf.Max(0.05f, g.maxColorComponent); l.Shine = new Color(g.r * g.r, g.g * g.g, g.b * g.b, 1); }
            float coil = 0, snap = 0; if (l.BlowAt > 0)
            {
                int beat = l.Gap1 > 0 && l.Gap2 > 0 && Math.Abs(l.Gap1 - l.Gap2) < l.Gap1 * 0.22f ? l.Gap1 : l.Gap3 > 0 && Math.Abs(l.Gap1 - l.Gap3) < l.Gap1 * 0.18f ? l.Gap2 : l.Gap3 <= 0 && rhythm.TryGetValue(e.Type, out int known) ? known : 0; float t = (now - l.BlowAt) / 1000f, all = beat > 0 ? Mathf.Clamp(beat / 1000f, 0.22f, 3) : 1.4f, back = Mathf.Min(0.75f, all * (beat > 0 ? 0.40f : 0.45f));
                snap = t < 0.06f ? 1 - (1 - t / 0.06f) * (1 - t / 0.06f) : t < 0.17f ? 1 : t < 0.17f + back ? 1 - Smooth((t - 0.17f) / back) : 0; if (snap > 0 && t > 0.17f + back * 0.7f) snap -= 0.10f * Mathf.Sin((t - 0.17f - back * 0.7f) / (back * 0.3f) * Mathf.PI);
                if (beat > 0) { float lead = Mathf.Min(0.85f, all * 0.56f), left = all - t; if (left < lead && left > -0.45f) coil = Smooth((1 - left / lead) * 2.1f); }
                else if (l.Gap2 > 0) // no fixed measure: it begins to gather when the shortest pause it made is nearly over, and holds until it strikes
                { int a = Math.Min(l.Gap1, l.Gap2), b = Math.Max(l.Gap1, l.Gap2); if (l.Gap3 > 0) { a = Math.Min(a, l.Gap3); b = Math.Max(b, l.Gap3); } if (l.Gap4 > 0) { a = Math.Min(a, l.Gap4); b = Math.Max(b, l.Gap4); } float lo = Mathf.Max(0.55f, a / 1000f), hi = Mathf.Min(b / 1000f, lo + 1.8f); if (t > lo * 0.48f && t < hi + 0.45f) coil = Smooth((t - lo * 0.48f) / (lo * 0.30f)); }
            }
            l.WindTo += (coil - l.WindTo) * (1 - Mathf.Exp(-(coil > l.WindTo ? 26 : 9) * dt)); l.Coil = Mathf.Max(0, l.WindTo * (1 - Mathf.Clamp01(snap * 4))); if (v.MaxHp > 0) { float hole = Mathf.Clamp01((0.92f - v.Hp / (float)v.MaxHp) / 0.80f); int kind = l.Matter == 255 || l.Matter == Misty || l.Matter == Burning ? -1 : l.Matter == Horny ? 1 : l.Matter == Hard || l.Matter == Bony ? 2 : l.Matter == Goo ? 3 : 0; l.Wounds = kind < 0 || !v.Def.IsEnemy ? 0 : kind * 8 + Mathf.RoundToInt(hole * 7); } l.Snap = snap;

            // whom it watches: the nearest of us
            if (!v.Def.IsEnemy) return; ObjectView prey = null; float far = 13 * 13; if (Player != null && !Player.E.Dead) { float x = Player.E.X - e.X, y = Player.E.Y - e.Y, d = x * x + y * y; if (d < far) { prey = Player; far = d * 0.6f; } }
            if ((e.Id + Time.frameCount & 7) == 0 || l.Ready == 0) { l.Ready = 0; for (int i = 0; i < List.Count; i++) { var o = List[i]; if (o.Kind != ObjectView.Kinds.Player || o.E.Dead) continue; float x = o.E.X - e.X, y = o.E.Y - e.Y, d = x * x + y * y; if (d < far) { far = d; l.Ready = o.E.Id; } } }
            if (l.Ready != 0 && ById.TryGetValue(l.Ready, out var other)) prey = other; float look = 0, up = 0; bool feet = rig.Legs.Length > 0; if (prey != null && !paused(v))
            {
                float dx = prey.E.X - e.X, dy = prey.E.Y - e.Y, d = Mathf.Sqrt(dx * dx + dy * dy), to = Mathf.Atan2(dx, -dy); bool sideways = rig.Gait == Gait.Fiend || rig.Legs.Length > 4 || rig.Gait == Gait.Soft; if (!ready && d > 0.3f && (!walking || sideways) && !v.Def.DontFaceAttacks && rig.Gait != Gait.Still && !v.Def.Static) want = Bent(to, want, walking ? 0.25f : 0.10f);
                look = Mathf.Clamp(Mathf.DeltaAngle(l.Yaw * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1.25f, 1.25f); float tall = l.Body.High * l.Scale; up = Mathf.Clamp(Mathf.Atan2(tall * 0.85f - 0.8f, Mathf.Max(1.2f, d)), -0.35f, 0.45f); if (Mathf.Abs(Mathf.DeltaAngle(l.Yaw * Mathf.Rad2Deg, to * Mathf.Rad2Deg)) > 150) look *= 0.3f;
            }
            if (l.Flip) look = -look; l.Aim += (look - l.Aim) * (1 - Mathf.Exp(-7 * dt)); l.AimUp += (up - l.AimUp) * (1 - Mathf.Exp(-5 * dt)); float hiss = prey == null || walking ? 0 : Mathf.Clamp01((Mathf.Sin(now * 0.00062f + l.Seed * 7) - 0.86f) * 11) * (1 - Mathf.Clamp01(l.Coil * 2 + l.Snap * 2)); l.Threat += (hiss - l.Threat) * (1 - Mathf.Exp(-9 * dt));
            float loose = walking ? Mathf.Clamp01((l.Going.magnitude / Mathf.Max(0.1f, l.Scale) - 0.25f) / 1.3f) * 0.80f : 0; l.Uncoil += (loose - l.Uncoil) * (1 - Mathf.Exp(-(loose > l.Uncoil ? 1.3f : 1.1f) * dt)); if (l.Stagger > 0) l.Stagger = Mathf.Max(0, l.Stagger - dt * 1.9f);

            // what a hit does
            int hp = v.Hp; if (hp < l.LastHp && l.LastHp > 0) { float part = (l.LastHp - hp) / (float)Math.Max(1, v.MaxHp); Hit(v, l, part); }
            Tread(v, l, rig, walking); if (l.Coil > 0.04f || l.Snap > 0.04f) l.Told = true; else l.Told = false; bool paused(ObjectView o) => o.Paused || o.Stasis || o.Petrified;
        }
        private static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        // toward to, but never quite square on: each stands a little askew
        private static float Bent(float to, float want, float by) => to + by * Mathf.Sin(want * 0.01f + by * 9);

        private void Hit(ObjectView v, Shown l, float part)
        {
            float high = l.Body.High * l.Scale, a; if (!Blows.Near(v.E.X, v.E.Y, 1.6f + l.Body.Wide * l.Scale, out a, out var spot)) { if (Player != null) a = Mathf.Atan2(v.E.Y - Player.E.Y, v.E.X - Player.E.X); else a = l.Yaw; }
            float x = Mathf.Cos(a), z = -Mathf.Sin(a), c = Mathf.Cos(l.Yaw), s = Mathf.Sin(l.Yaw); l.HurtWay = new Vector3((x * c - z * s) * (l.Flip ? -1 : 1), 0, x * s + z * c); bool heavy = part > 0.09f; if (heavy || part > 0.03f && v.Hp < v.MaxHp * 0.25f) l.Stagger = Mathf.Min(1, l.Stagger + 0.35f + part * 3);
            if (now - l.ChipAt < 110) return; l.ChipAt = now;
            // on its skin, on the side the shot came from
            float across = Mathf.Clamp((spot.x - v.E.X) * -z - (spot.y - v.E.Y) * x, -0.5f, 0.5f) * 0.6f * l.Body.Wide * l.Scale, skin = Mathf.Min(0.30f * high, 0.34f * l.Body.Wide * l.Scale); var at = new Vector3(v.E.X - x * skin - z * across, v.E.Y + z * skin - x * across, v.Z + high * (0.48f + 0.20f * (float)random.NextDouble())); Spray(l, at, new Vector3(x, -z, 0), heavy ? 34 : 20, high);
            if (l.Matter != Misty && l.Matter != Burning && now - l.StainAt > 260 && Scene.Marks.Count < 26) { l.StainAt = now; Stain(l, v.E.X + x * high * (0.20f + 0.35f * (float)random.NextDouble()), v.E.Y - z * high * (0.20f + 0.35f * (float)random.NextDouble()), Mathf.Clamp(high * (heavy ? 0.30f : 0.18f), 0.14f, 0.6f)); }
        }

        /// <summary>Drops, splinters or wisps of what it is made of: most fly on the way the blow went, some spurt back.</summary>
        private void Spray(Shown l, Vector3 at, Vector3 way, int n, float high)
        {
            var m = Blows.Magic; if (m == null || !m.On || l.Matter == 255) return; float big = Mathf.Clamp(high / 1.6f, 0.55f, 1.7f); bool wet = l.Matter == Flesh || l.Matter == Horny || l.Matter == Goo;
            m.Fly(MagicBatch.Glow, at, Vector3.zero, 0, 9 * big, new Vector4(1, 0.86f, 0.66f, 1), 70, 0.75f); m.Fly(MagicBatch.Spark, at, Vector3.zero, 0, 5 * big, new Vector4(1, 0.93f, 0.80f, 1), 60, 1); /* the contact */
            if (wet) for (int i = 0; i < 3; i++) { float U() => (float)random.NextDouble() - 0.5f; m.Fly(MagicBatch.Smoke, at, way * (i == 0 ? -0.5f : 1.1f) + new Vector3(U(), U(), 0.3f + 0.4f * U()), 0.8f, (6 + 2.5f * i) * big, Lit(l.Bloody, 0.62f), 200 + 45 * i, 0.52f); } /* a breath of it that is gone at once */
            for (int i = 0; i < n; i++)
            {
                float A() => (float)random.NextDouble() * 2 - 1; float U() => (float)random.NextDouble(); bool on = i % 10 < 7; var go = way * (on ? 1.4f + 4.2f * U() : -0.6f - 1.4f * U()) + new Vector3(A(), A(), 0) * (on ? 0.9f : 1.2f); float up = 0.6f + 2.4f * U(); var from = at + new Vector3(A(), A(), A()) * 0.05f * high;
                switch (l.Matter)
                {
                    case Hard: if (i % 5 == 4) m.Fly(MagicBatch.Smoke, from, go * 0.22f + Vector3.forward * 0.5f, 0, 12 * big, new Vector4(0.22f, 0.20f, 0.18f, 1), 620, 0.40f); else if (i % 5 == 3) m.Fly(MagicBatch.Spark, from, go * 1.3f + Vector3.forward * up, 7, 1.5f * big, new Vector4(1.6f, 0.9f, 0.35f, 1), 380, 1); else m.Fly(MagicBatch.Shard, from, go * 0.9f + Vector3.forward * (up + 0.6f), 11, (1.6f + 2.2f * U()) * big, Lit(l.Hide, 0.8f + 0.7f * U()), 720, 1); break;
                    case Bony: if (i % 6 == 5) m.Fly(MagicBatch.Smoke, from, go * 0.2f + Vector3.forward * 0.3f, 0, 9 * big, new Vector4(0.34f, 0.31f, 0.25f, 1), 520, 0.35f); else m.Fly(MagicBatch.Shard, from, go * 0.9f + Vector3.forward * (up + 0.6f), 11, (1.2f + 1.8f * U()) * big, Lit(l.Bloody, 0.7f + 0.7f * U()), 700, 1); break;
                    case Misty: if (i < n / 2) m.Fly(MagicBatch.Smoke, from, go * 0.35f + Vector3.forward * (0.3f + U()), 0, 6.5f * big, (Vector4)(l.Hide * 0.8f), 700, 0.32f); break;
                    case Burning: m.Fly(MagicBatch.Spark, from, go + Vector3.forward * up, 2, 2.4f * big, (Vector4)(l.Shine * 1.5f), 520, 1); break;
                    default: { float far = U(), size = (0.30f + 0.75f * far * far) * big * (l.Matter == Goo ? 1.5f : 1); var fly = way * (i % 5 < 3 ? 0.6f + 2.8f * U() : -0.5f - 1.9f * U()) + new Vector3(A(), A(), 0) * 1.25f + Vector3.forward * (0.5f + 2.3f * U()); m.Fly(MagicBatch.Drop, from, i % 6 == 0 ? fly * 1.5f : fly, 13, size, Lit(l.Bloody, 0.75f + 0.65f * U()), 260 + random.Next(150), i % 6 == 0 ? 2 : 1); } /* many small ones, now and then one that is drawn out */ break;
                }
            }
        }
        private static Vector4 Lit(Color c, float by) => new Vector4(c.r * by, c.g * by, c.b * by, 1);
        /// <summary>A wet place on the ground that dries after some seconds; where stone was hit, dust.</summary>
        private void Stain(Shown l, float x, float y, float size)
        {
            if (l.Matter == Hard || l.Matter == Bony) return; var c = l.Bloody * 3; Scene.Marks.Add(new Scene3D.Mark { X = x, Y = y, Size = size, Element = (int)Element.Blood, Born = now, Life = 5200 + random.Next(2600), Color = new Color(Mathf.Min(1, c.r * 0.22f), Mathf.Min(1, c.g * 0.22f), Mathf.Min(1, c.b * 0.22f)) });
        }

        /// <summary>What it is made of, and the colours of its hide and blood in linear light.</summary>
        private void Matter(Shown l, ObjectView v)
        {
            var slots = l.Body.Slots; var colors = l.Colors?.Colors; if (slots.Length == 0 || colors == null || colors.Length != slots.Length) return; var first = slots[0].Stuff; Color c = colors[0]; l.Hide = new Color(c.r * c.r, c.g * c.g, c.b * c.b, 1);
            l.Matter = first == Stuff.Stone || first == Stuff.Rock || first == Stuff.Steel || first == Stuff.Crystal || first == Stuff.Gold || first == Stuff.Wood || first == Stuff.Relic ? Hard : first == Stuff.Ghost ? Misty : first == Stuff.Slime ? Goo : first == Stuff.Bone ? Bony : first == Stuff.Flame ? Burning : first == Stuff.Chitin || first == Stuff.Shell ? Horny : Flesh;
            l.Bloody = l.Matter == Goo ? l.Hide * 1.2f : l.Matter == Horny ? new Color(0.30f, 0.25f, 0.07f, 1) : l.Matter == Bony ? new Color(0.45f, 0.40f, 0.28f, 1) : new Color(0.34f, 0.013f, 0.013f, 1); l.End = l.Matter == Hard || l.Matter == Bony ? (byte)1 : l.Matter == Misty || l.Matter == Burning ? (byte)2 : l.Matter == Goo ? (byte)3 : (byte)0; if (l.Body.Plan == Plan.Tree) l.End = 0;
            var glow = Note.Of(v.Def.Id)?.Glow ?? default; Color g = glow.Any ? (Color)glow.Color : default; if (!glow.Any) for (int i = 0; i < slots.Length; i++) if (slots[i].Glow > 0.6f) { g = colors[i]; break; } if (g.maxColorComponent < 0.2f) g = Color.Lerp(c, Color.white, 0.3f); g /= Mathf.Max(0.01f, g.maxColorComponent); l.Shine = new Color(g.r * g.r, g.g * g.g, g.b * g.b, 1);
        }

        // ---- feet

        private readonly Dictionary<int, byte> floors = new Dictionary<int, byte>(); private static readonly string[] snowy = { "snow", "ice", "frost" }, sandy = { "sand", "desert", "beach", "dune" }, earthy = { "dirt", "rock", "mountain", "cave", "lava", "ash", "stone", "brown", "gravel", "mud" }, wetly = { "water", "shallow", "sea", "ocean" };
        /// <summary>What flies up when something steps on a tile: 1 snow, 2 sand, 3 earth, 4 water, 0 nothing.</summary>
        private byte Floor(float x, float y)
        {
            if (world == null) return 0; int t = world.TileAt((int)x, (int)y); if (floors.TryGetValue(t, out byte f)) return f; string n = data.Ground(t)?.Id?.ToLowerInvariant() ?? ""; bool Has(string[] w) { foreach (string q in w) if (n.Contains(q)) return true; return false; } return floors[t] = Has(snowy) ? (byte)1 : Has(wetly) ? (byte)4 : Has(sandy) ? (byte)2 : Has(earthy) ? (byte)3 : (byte)0;
        }
        private bool Treads(ObjectView v) => v.Kind != ObjectView.Kinds.Player && v.Figure?.Body?.Rig is Rig r && (r.Legs.Length > 0 || r.Gait == Gait.Fiend);
        private void Tread(ObjectView v, Shown l, Rig rig, bool walking)
        {
            float was = l.StepPhase; l.StepPhase = l.Phase; if (!walking || l.Fresh || rig.Hover > 0 || v.Flying || rig.Floats) return; float a = Mathf.Atan2(v.E.MoveY, v.E.MoveX), c = Mathf.Cos(l.Yaw) * l.Scale, s = Mathf.Sin(l.Yaw) * l.Scale;
            if (rig.Legs.Length == 0) { float d = Mathf.Abs(l.Run - l.Trod) * l.Scale; if (d < 0.17f && d >= 0) return; l.Trod = l.Run; float side = Mathf.Sin(l.Run * 4.2f) * 0.10f * l.Scale; float px = v.E.X - Mathf.Cos(a) * 0.35f * l.Scale - Mathf.Sin(a) * side, py = v.E.Y - Mathf.Sin(a) * 0.35f * l.Scale + Mathf.Cos(a) * side; Scene.Step(px, py, a + 0.5f * Mathf.Cos(l.Run * 4.2f), 0.15f * l.Scale); Puff(px, py, a, 0.7f * l.Scale, 1); return; }
            if (l.Phase - was > 1 || l.Phase < was) return; foreach (var g in rig.Legs)
            {
                if (Mathf.Floor(was + g.Phase) == Mathf.Floor(l.Phase + g.Phase)) continue; Motion.Pace(rig, l.Speed, out _, out float reach, out _); var p = g.Home + l.Way * (reach * g.Reach); if (l.Flip) p.x = -p.x; float x = v.E.X + p.x * c + p.z * s, y = v.E.Y - (-p.x * s + p.z * c), big = l.Scale * (rig.Legs.Length > 4 ? 0.045f : rig.Heavy ? 0.13f : 0.075f); Scene.Step(x, y, rig.Legs.Length > 4 ? Mathf.Atan2(-(-g.Home.x * s + g.Home.z * c), g.Home.x * c + g.Home.z * s) : a, big); Puff(x, y, a, l.Scale * (rig.Legs.Length > 4 ? 0.35f : rig.Heavy ? 1.1f : 0.6f), rig.Heavy ? 3 : 1);
            }
        }
        private void Puff(float x, float y, float a, float big, int n)
        {
            var m = Blows.Magic; if (m == null || !m.On || big < 0.25f) return; int f = Floor(x, y); if (f == 0) return; Vector4 c = f == 1 ? new Vector4(0.62f, 0.68f, 0.78f, 1) : f == 2 ? new Vector4(0.46f, 0.35f, 0.21f, 1) : f == 4 ? new Vector4(0.35f, 0.45f, 0.52f, 1) : new Vector4(0.17f, 0.13f, 0.10f, 1);
            for (int i = 0; i < n + 1; i++) { float A() => (float)random.NextDouble() * 2 - 1; m.Fly(MagicBatch.Smoke, new Vector3(x + A() * 0.05f, y + A() * 0.05f, 0.05f), new Vector3(-Mathf.Cos(a) * 0.35f + A() * 0.35f, -Mathf.Sin(a) * 0.35f + A() * 0.35f, 0.30f + 0.25f * (A() + 1)) * big, 0.6f, (6 + 6 * (A() + 1)) * big, c, 520 + random.Next(380), 0.55f); if (f != 3 || i == 0) m.Fly(MagicBatch.Chip, new Vector3(x, y, 0.03f), new Vector3(A() * 0.8f, A() * 0.8f, 1.1f + A() * 0.4f) * big, 9, 1.3f * big, c * 0.8f, 360, 0.9f); }
        }

        // ---- a blow gathers

        private int lampsAt, lamps; /* every light is paid for by every pixel of the ground, so a horde shares eight */

        /// <summary>Light and sparks run together in its hands or its mouth before it strikes, and burst out with the shot.</summary>
        private void Charge(Shown l, FigureStock.Entry b, in Matrix4x4 at, int bones)
        {
            var m = Blows.Magic; if (m == null || !m.On || l.Matter == 255 || l.Falling) return; var rig = b.Rig; var at0 = at; float power = Mathf.Min(1, l.Coil * 0.95f + l.Snap * l.Snap * 0.7f); if (power < 0.03f) return; int style = l.Style % 3; float since = (now - l.BlowAt) / 1000f, flash = since >= 0 && since < 0.16f ? 1 - since / 0.16f : 0; bool begun = l.FlashAt != l.BlowAt && flash > 0; if (begun) l.FlashAt = l.BlowAt;
            if (rig.Hands.Length > 7) { if (style != 2) Spot(rig.Hands[2], rig.Joint[rig.Hands[3]] - rig.Joint[rig.Hands[2]]); if (style != 1) Spot(rig.Hands[7], rig.Joint[rig.Hands[8]] - rig.Joint[rig.Hands[7]]); } else if (rig.Jaw >= 0) Spot(rig.Jaw, new Vector3(0, 0.01f, 0.10f)); else Spot(Math.Max(0, rig.Head), new Vector3(0, 0.05f, 0.22f));
            void Spot(int bone, Vector3 off)
            {
                Vector3 p = Bone(b, bones, bone, off).MultiplyPoint3x4(Vector3.zero); p = at0.MultiplyPoint3x4(p); var c = l.Shine; float big = Mathf.Clamp(l.Scale * 0.6f, 0.6f, 1.5f); m.Mote(p.x, -p.z, p.y, (3 + 7 * power + 3 * flash) * big, new Color(c.r * 1.2f + 0.15f, c.g * 1.2f + 0.15f, c.b * 1.2f + 0.15f, Mathf.Clamp01(power * 1.2f))); if ((Time.frameCount & 1) == 0) m.Fly(MagicBatch.Glow, new Vector3(p.x, -p.z, p.y), Vector3.zero, 0, (6 + 7 * power + 2 * flash) * big, new Vector4(c.r, c.g, c.b, 1), 45, 0.24f * power + 0.12f * flash); if (begun) for (int i = 0; i < 10; i++) { float a = l.Yaw + ((float)random.NextDouble() - 0.5f) * 1.8f, f = 2 + 3.5f * (float)random.NextDouble(); m.Fly(MagicBatch.Spark, new Vector3(p.x, -p.z, p.y), new Vector3(Mathf.Sin(a) * f, -Mathf.Cos(a) * f, (float)random.NextDouble() * 1.4f), 2, 1.4f * big, new Vector4(c.r * 1.1f, c.g * 1.1f, c.b * 1.1f, 1), 300, 1); } if (lampsAt != now) { lampsAt = now; lamps = 0; } if (power + flash > 0.12f && lamps < 8) { lamps++; Scene.Lights.Add(new Light3 { At = p, Reach = 1.8f + 0.9f * l.Scale, Color = c * Mathf.Min(1.5f, 1.1f * power + 1.0f * flash) }); }
                if (l.Coil > 0.12f && random.Next(2) == 0) { float a = (float)random.NextDouble() * 6.283f, u = (float)random.NextDouble() - 0.3f, r = 0.30f * l.Scale; var o = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, u * r); m.Fly(MagicBatch.Spark, new Vector3(p.x, -p.z, p.y) + o, -o * 4.6f, 0, 2.0f, new Vector4(c.r, c.g, c.b, 1), 240, 1); }
            }
        }

        // ---- the end

        /// <summary>A dead monster for this frame; false when nothing of it is left.</summary>
        private bool Dying(Shown l, float t)
        {
            float dt = Mathf.Clamp((now - l.SeenAt) / 1000f, 0, 0.1f), all = l.End == 2 ? 1.5f : l.End == 3 ? 2.6f : 3.3f; if (t > all) return false; if (l.Gone == 0) { Burst(l); l.Bed = l.At.y; } l.SeenAt = now; l.Owed += dt; l.Gone = Mathf.Max(0.001f, t); l.GoSpeed = 0; l.Walks = false; l.Coil = l.Snap = l.Threat = 0; l.Uncoil *= 0.97f; float drop, left = 1, under = 0, high = l.Body.High * l.Scale;
            if (l.End == 2) { drop = Mathf.Clamp01(t / 1.2f); left = 1 - Smooth(t / 1.4f); under = -0.25f * high * drop; } else if (l.End == 3) { drop = Mathf.Clamp01(t / 0.55f); left = Mathf.Clamp01((all - t) / 0.8f); }
            else { float q = Mathf.Clamp01(t / 0.62f); drop = q * q * (1.10f - 0.10f * q) + (t > 0.62f && t < 0.84f ? -0.05f * Mathf.Sin((t - 0.62f) / 0.22f * Mathf.PI) : 0); under = Smooth((t - 2.2f) / 1.1f) * high * 0.34f; left = Mathf.Clamp01((all - t) / 0.35f); if (l.Trod >= 0 && q >= 1) { l.Trod = -1; for (int i = 0; i < 7; i++) { float a = i * 0.9f; Puff(l.At.x + Mathf.Cos(a) * high * 0.3f, -l.At.z + Mathf.Sin(a) * high * 0.3f, a + 3.14f, 1.1f * Mathf.Clamp(high, 0.6f, 2), 1); } } }
            l.Fall = drop; l.At = new Vector3(l.At.x, l.Bed - under, l.At.z); Put(l, new Vector4(1, 1, 1, l.Solid * left), new Vector4(0.10f, 0.08f, 0.07f, Mathf.Clamp01((t - 1.0f) * 0.4f) * 0.55f)); return true;
        }
        private void Burst(Shown l) { if (l.Matter == 255) return; float high = l.Body.High * l.Scale; var p = new Vector3(l.At.x, -l.At.z, l.At.y + high * 0.5f); for (int i = 0; i < 3; i++) { float a = i * 2.1f + l.Seed; Spray(l, p, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0), 12, high); } if (l.Matter != Misty && l.Matter != Burning && Scene.Marks.Count < 34) Stain(l, l.At.x, -l.At.z, Mathf.Clamp(high * 0.55f, 0.3f, 1.3f)); }
    }
}
