using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The forty-nine tiered rings: one workshop, eight stones. Every stone has its own cut and its own sign (blades, shields, arrows, hearts, stars, wings, flames, eyes), and every tier adds to the last:
    // silver wire and a chip; gold; stones at the shoulders; a split band with the sign on it; a gallery and a halo; and at last a ring whose stone no longer needs holding.
    public static partial class Sculptor
    {
        private enum RaPower { None, Attack, Defense, Dexterity, Health, Magic, Speed, Vitality, Wisdom }
        private static (RaPower power, int tier) RaRank(string name) { int tier = name.Contains("Minor") ? 0 : name.Contains("Greater") ? 2 : name.Contains("Superior") ? 3 : name.Contains("Paramount") ? 4 : name.Contains("Exalted") ? 5 : name.Contains("Unbound") ? 6 : 1; if (tier == 0) return (RaPower.None, 0); foreach (RaPower p in Enum.GetValues(typeof(RaPower))) if (p != RaPower.None && name.EndsWith(p.ToString())) return (p, tier); return (RaPower.None, tier); }
        private static int RaHueOf(RaPower p) => p switch { RaPower.Attack => 0xA008B0, RaPower.Defense => 0x3C3E44, RaPower.Dexterity => 0xF07000, RaPower.Health => 0xE83C3C, RaPower.Magic => 0x6430DC, RaPower.Speed => 0x08B83C, RaPower.Vitality => 0xBC0010, RaPower.Wisdom => 0x1860F0, _ => 0xD8E070 };

        /// <summary>The stone in the cut of its kind, standing on at, r wide.</summary>
        private static float RaCut(RaBench b, RaPower p, int stone, int pale, Vector3 at, float r)
        {
            var g = b.G; switch (p)
            {
                case RaPower.Attack: b.Step(stone, at, Vector3.up, Vector3.forward, Statue.Circle6, r * 0.92f, -0.55f, 0.25f, -0.05f, 1, 0.35f, 0.92f, 1.05f, 0.50f, 1.75f, 0.03f); return r * 1.6f; // a spear's head
                case RaPower.Defense: b.Step(stone, at, Vector3.up, Vector3.forward, RaBench.Emerald, r * 1.16f, -0.50f, 0.35f, -0.05f, 1, 0.12f, 1, 0.34f, 0.80f, 0.50f, 0.56f); b.Step(pale, at + V(-r * 0.30f, r * 0.575f, -r * 0.12f), Vector3.up, Vector3.forward, RaBench.Emerald, r * 0.24f, 0, 1, 0.08f, 0.9f); return r * 0.58f; // broad and flat as a wall
                case RaPower.Dexterity: b.Brilliant(stone, at, Vector3.up, Vector3.forward, r, 10, 0.55f, 0.75f); return r * 0.55f; // the finest cut there is
                case RaPower.Health: { Vector2 H(float a) { float x = Cs(a * Tau), y = Sn(a * Tau); return new Vector2(x * (0.98f + 0.08f * y), y * 0.92f + 0.42f * (float)Sure.Sqrt(Math.Abs(x)) - 0.28f) * 1.02f; } var up = V(0, 0.60f, -0.80f); b.Brilliant(stone, at + V(0, r * 0.45f, 0), up, V(0, 0.80f, 0.60f), r * 1.06f, 10, 0.50f, 0.55f, H, 0.60f); return r * 1.3f; } // a heart
                case RaPower.Magic: b.Step(stone, at, Vector3.up, V(0.4f, 0, 1), Statue.Circle8, r * 0.78f, -0.60f, 0.35f, 0, 1, 1.15f, 0.92f, 1.55f, 0.66f, 1.58f, 0.60f); if (g.Fine) g.Crystals(pale, at + V(r * 0.62f, r * 0.1f, -r * 0.25f), V(0.35f, 1, -0.1f).normalized, r * 1.25f, 1); return r * 1.35f; // a tower of six storeys
                case RaPower.Speed: { var up = V(0.42f, 1, 0).normalized; b.Brilliant(stone, at + V(-r * 0.1f, r * 0.12f, 0), up, V(1, -0.42f, 0), r * 1.04f, 10, 0.48f, 0.70f, a => { var q = RaBench.Pear(a); return new Vector2(q.x, q.y); }, 0.55f); return r * 0.9f; } // a drop blown to one side
                case RaPower.Vitality: g.Loft(stone, g.Way(g.Fine ? 9 : 5, t => at + V(0, r * (-0.55f + 2.05f * t), 0)), t => Vector2.one * r * (t < 0.27f ? 0.35f + 0.65f * (float)Sure.Sqrt(t / 0.27f) : 1.0f * (float)Sure.Pow(Math.Max(0, 1 - (t - 0.27f) / 0.73f), 0.72)), Statue.Circle(g.Fine ? 11 : 7), Vector3.right, true, 160, 0.9f); return r * 1.2f; // a rose cut, pointed like a flame
                case RaPower.Wisdom: { b.Cabochon(stone, at, Vector3.up, Vector3.forward, r, 0.98f); var o = V(0, 0.55f, -0.83f).normalized; g.Loft(pale, new[] { at + o * r * 0.95f, at + o * r * 1.02f }, t => new Vector2(r * 0.12f, r * 0.62f), Statue.Edge4, Vector3.right, true); return r * 0.95f; } // a cat's eye
                default: return 0;
            }
        }

        /// <summary>The sign of a power, small, lying on a shoulder of the ring: out of the metal, up along the band toward the stone.</summary>
        private static void RaSign(RaBench b, RaPower p, int metal, int stone, Vector3 at, Vector3 n, Vector3 up, float s)
        {
            var g = b.G; var x = Vector3.Cross(up, n).normalized; Vector3 Q(float u, float v, float w = 0) => at + x * (u * s) + up * (v * s) + n * (w * s); switch (p)
            {
                case RaPower.Attack: foreach (float m in new[] { -1f, 1 }) { g.Loft(metal, new[] { Q(-m * 0.55f, -0.75f, 0.08f), Q(m * 0.25f, 0.45f, 0.14f), Q(m * 0.72f, 1.15f, 0.08f) }, t => new Vector2(t < 0.9f ? 0.15f : 0.01f, 0.07f) * s, Statue.Edge4, x, true, 185); g.Tube(metal, Q(-m * 0.62f, -0.28f, 0.10f), Q(-m * 0.02f, -0.68f, 0.10f), s * 0.07f, s * 0.07f, 6); b.Dot(stone, Q(-m * 0.60f, -0.86f, 0.10f), s * 0.14f); } break;
                case RaPower.Defense: g.Plate(metal, at + n * (s * 0.10f), n, up, new[] { new Vector2(0, -1.05f), new Vector2(0.62f, -0.40f), new Vector2(0.74f, 0.62f), new Vector2(0, 0.86f), new Vector2(-0.74f, 0.62f), new Vector2(-0.62f, -0.40f) }.RaTimes(s), s * 0.13f, 0.80f); b.Brilliant(stone, Q(0, 0, 0.24f), n, up, s * 0.30f, 6, 0.5f, 0.2f); break;
                case RaPower.Dexterity: g.Tube(metal, Q(0, -0.95f, 0.10f), Q(0, 0.70f, 0.12f), s * 0.07f, s * 0.06f, 6); g.Loft(metal, new[] { Q(0, 0.55f, 0.12f), Q(0, 0.72f, 0.14f), Q(0, 1.25f, 0.10f) }, t => new Vector2(t < 0.2f ? 0.06f : t < 0.7f ? 0.30f : 0.01f, 0.07f) * s, Statue.Edge4, x, true, 185); foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 2; i++) b.Petal(i == 0 ? metal : stone, Q(0, -0.45f - 0.28f * i, 0.10f), x * m * 0.8f - up * 0.6f, n, s * 0.52f, s * 0.24f, 0.05f, 0.4f); break;
                case RaPower.Health: foreach (float m in new[] { -1f, 1 }) g.Tube(metal, g.Way(12, t => { float a = t * 3.1416f; return Q(m * 0.62f * (float)Sure.Pow(Math.Max(0, Sn(a)), 0.8), -0.80f + 1.35f * t + 0.30f * Sn(a) - 0.22f * Mathf.Clamp01((t - 0.8f) / 0.2f), 0.12f); }), t => s * 0.10f, 7); g.Ball(stone, Q(0, 0.05f, 0.12f), s * 0.26f); break;
                case RaPower.Magic: { var o = new Vector2[10]; for (int i = 0; i < 10; i++) { float a = i * Tau / 10 + Tau / 4, r = (i % 2 == 0 ? 0.92f : 0.40f) * s; o[i] = new Vector2(Cs(a), Sn(a)) * r; } g.Plate(metal, at + n * (s * 0.10f), n, up, o, s * 0.10f, 0.82f); b.Dot(stone, Q(0, 0, 0.24f), s * 0.24f); g.Tube(metal, g.Way(12, t => { float a = 3.6f + 3.4f * t; return Q(Cs(a) * 1.05f, Sn(a) * 1.05f, 0.08f); }), t => s * 0.10f * Sn(0.1f + t * 2.95f), 6); break; }
                case RaPower.Speed: for (int i = 0; i < 4; i++) foreach (float m in new[] { -1f, 1 }) b.Petal(i == 3 ? stone : metal, Q(m * 0.10f, -0.55f + 0.16f * i, 0.10f), x * m * (1.0f - 0.16f * i) + up * (0.42f + 0.28f * i), n, s * (0.95f + 0.13f * i), s * 0.32f, 0.10f, 0.4f); break;
                case RaPower.Vitality: foreach (var (u, l) in new[] { (-0.42f, 1.15f), (0, 1.75f), (0.42f, 1.15f) }) b.Tongue(u == 0 ? stone : metal, Q(u, -0.70f, 0.10f), (up + x * (u * 0.35f)).normalized, x, s * l, s * 0.26f); break;
                case RaPower.Wisdom: foreach (float m in new[] { -1f, 1 }) g.Tube(metal, g.Way(12, t => Q(-0.95f + 1.9f * t, m * 0.52f * Sn(t * 3.1416f), 0.10f)), t => s * 0.09f, 7); g.Ball(stone, Q(0, 0, 0.10f), s * 0.32f); foreach (float u in new[] { -0.5f, 0, 0.5f }) g.Tube(metal, Q(u, 0.56f - 0.24f * u * u, 0.10f), Q(u * 1.35f, 0.98f - 0.4f * u * u, 0.08f), s * 0.06f, s * 0.03f, 5); break;
            }
        }

        [Relic("Ring of Minor Defense", 0.15f)] [Relic("Ring of Attack", 0.15f)] [Relic("Ring of Defense", 0.15f)] [Relic("Ring of Dexterity", 0.15f)]
        [Relic("Ring of Health", 0.15f)] [Relic("Ring of Magic", 0.15f)] [Relic("Ring of Speed", 0.15f)] [Relic("Ring of Vitality", 0.15f)]
        [Relic("Ring of Wisdom", 0.15f)] [Relic("Ring of Greater Attack", 0.15f)] [Relic("Ring of Greater Defense", 0.15f)] [Relic("Ring of Greater Dexterity", 0.15f)]
        [Relic("Ring of Greater Health", 0.15f)] [Relic("Ring of Greater Magic", 0.15f)] [Relic("Ring of Greater Speed", 0.15f)] [Relic("Ring of Greater Vitality", 0.15f)]
        [Relic("Ring of Greater Wisdom", 0.15f)] [Relic("Ring of Superior Attack", 0.15f)] [Relic("Ring of Superior Defense", 0.15f)] [Relic("Ring of Superior Dexterity", 0.15f)]
        [Relic("Ring of Superior Health", 0.15f)] [Relic("Ring of Superior Magic", 0.15f)] [Relic("Ring of Superior Speed", 0.15f)] [Relic("Ring of Superior Vitality", 0.15f)]
        [Relic("Ring of Superior Wisdom", 0.15f)] [Relic("Ring of Paramount Attack", 0.15f)] [Relic("Ring of Paramount Defense", 0.15f)] [Relic("Ring of Paramount Dexterity", 0.15f)]
        [Relic("Ring of Paramount Health", 0.15f)] [Relic("Ring of Paramount Magic", 0.15f)] [Relic("Ring of Paramount Speed", 0.15f)] [Relic("Ring of Paramount Vitality", 0.15f)]
        [Relic("Ring of Paramount Wisdom", 0.15f)] [Relic("Ring of Exalted Attack", 0.15f)] [Relic("Ring of Exalted Defense", 0.15f)] [Relic("Ring of Exalted Dexterity", 0.15f)]
        [Relic("Ring of Exalted Health", 0.15f)] [Relic("Ring of Exalted Magic", 0.15f)] [Relic("Ring of Exalted Speed", 0.15f)] [Relic("Ring of Exalted Vitality", 0.15f)]
        [Relic("Ring of Exalted Wisdom", 0.15f)] [Relic("Ring of Unbound Attack", 0.15f)] [Relic("Ring of Unbound Defense", 0.15f)] [Relic("Ring of Unbound Dexterity", 0.15f)]
        [Relic("Ring of Unbound Health", 0.15f)] [Relic("Ring of Unbound Magic", 0.15f)] [Relic("Ring of Unbound Speed", 0.15f)] [Relic("Ring of Unbound Vitality", 0.15f)]
        [Relic("Ring of Unbound Wisdom", 0.15f)]
        private static void RaTiered(Forge g) { RaTierOf(g, RaRank(g.Name)); RaTrim(g); }
        private static void RaTierOf(Forge g, (RaPower power, int tier) what)
        {
            var (p, tier) = what; var b = new RaBench(g) { R = tier == 0 ? 0.043f : 0.039f }; bool gold = tier != 1; int hue = RaHueOf(p), metal = gold ? g.Mat(Stuff.Gold, tier == 0 ? 0xDCE078 : 0xF4DC58, 0.85f + 0.05f * tier) : g.Mat(Stuff.Steel, 0xA0A4AA, 0.85f), deep = gold ? g.Mat(Stuff.Gold, 0xB08020, 0.7f) : g.Mat(Stuff.Steel, 0x5C6068, 0.65f), bright = gold ? g.Mat(Stuff.Gold, 0xFFF0A0, 1.15f) : g.Mat(Stuff.Steel, 0xE8ECF2, 1.15f), stone = g.Mat(Stuff.Chitin, hue, 1.12f, 0.03f + 0.022f * tier), pale = g.Mat(Stuff.Chitin, 0xFFFFFF, 1.1f, 0.25f);
            if (tier == 0)
            {
                // a wire somebody bent round a candle; it hums, and one can see it hum
                b.Mid = V(0, -0.004f, 0); int hum = g.Mat(Stuff.Glow, 0xF0F8B0, 0.8f, 0), silver = g.Mat(Stuff.Steel, 0xA8ACB0, 0.85f); b.Hoop(metal, a => b.R + 0.0005f * Sn(a * 24), a => new Vector2(0.0042f, 0.0034f), RaBench.Court); b.Hoop(silver, a => b.R - 0.0010f, a => new Vector2(0.0036f, 0.0032f), RaBench.Court); for (int i = 0; i < 5; i++) b.Hoop(silver, a => b.R, a => new Vector2(0.0048f, 0.0041f), RaBench.Court, false, 0.735f + 0.0085f * i - 0.0030f, 0.735f + 0.0085f * i + 0.0030f, 3); g.Tube(pale, b.P(0.225f, b.R + 0.0034f, -0.0024f), b.P(0.265f, b.R + 0.0034f, -0.0024f), 0.0010f, 0.0006f, 6); if (g.Fine) foreach (float m in new[] { 0f, 0.5f }) for (int k = 0; k < 3; k++) { float r = b.R + 0.0100f + 0.0060f * k, w = 0.040f + 0.012f * k; b.Wire(hum, a => new Vector2(r + 0.0008f * Sn(a * 260), 0), 0.0007f, m - w, m + w, 26, 5, t => Sn(0.15f + t * 2.85f)); } return;
            }
            float R = new[] { 0, 0.0112f, 0.0136f, 0.0162f, 0.0188f, 0.0214f, 0.0225f }[tier], lift = new[] { 0, 0.0100f, 0.0120f, 0.0145f, 0.0170f, 0.0200f, 0.0245f }[tier]; b.Mid = V(0, -0.012f - 0.0032f * tier, 0); var top = b.P(0.25f, b.R + lift);
            // the band: wire, then a round band, a fluted one, and from Paramount on it parts before the stone
            if (tier <= 2) { b.Hoop(metal, a => b.R, a => new Vector2(0.0046f + 0.0010f * tier + 0.0014f * tier * RaBench.Top(a), 0.0034f + 0.0006f * tier + 0.0009f * tier * RaBench.Top(a)), RaBench.Court); if (tier == 2) { foreach (float z in new[] { -1f, 1 }) b.Wire(bright, a => new Vector2(b.R + 0.0034f, z * (0.0052f + 0.0022f * RaBench.Top(a))), 0.0011f); if (g.Fine) for (int i = 0; i < 26; i++) { float a = 0.36f + 0.78f * (i + 0.5f) / 26; g.Tube(deep, b.P(a, b.R + 0.0045f, -0.0032f), b.P(a + 0.008f, b.R + 0.0045f, 0.0032f), 0.0006f, 0.0006f, 4); } } }
            else if (tier == 3) { b.Hoop(metal, a => b.R, a => new Vector2(0.0076f + 0.0030f * RaBench.Top(a), 0.0048f + 0.0018f * RaBench.Top(a)), RaBench.Groove); b.Twine(bright, t => { float a = -0.25f + t * 1.004f; return b.P(a, b.R + 0.0032f + 0.0010f * RaBench.Top(a), 0); }, 0.0010f, 0.0012f, 2, 46, 220, deep); }
            else
            {
                float gap = tier == 4 ? 0.0060f : tier == 5 ? 0.0074f : 0.0084f; foreach (float z in new[] { -1f, 1 }) { b.Hoop(metal, a => b.R + 0.0016f * RaBench.Top(a, 0.18f), a => new Vector2(0.0042f, 0.0052f), RaBench.Court, false, -0.255f, 0.755f, 80, a => z * (0.0036f + gap * RaBench.Top(a, 0.26f))); b.Wire(bright, a => new Vector2(b.R + 0.0050f + 0.0016f * RaBench.Top(a, 0.18f), z * (0.0036f + gap * RaBench.Top(a, 0.26f))), 0.0012f); } b.Hoop(deep, a => b.R - 0.0010f, a => new Vector2(0.0040f, 0.0036f), RaBench.Flat, false, 0.44f, 1.06f, 50);
                if (tier >= 5) b.Twine(deep, t => b.P(Mathf.Lerp(0.05f, 0.45f, t), b.R + 0.0012f, 0), 0.0014f, 0.0013f, 2, 9, 70, bright); if (g.Fine) b.Runes(tier == 6 ? stone : bright, b.R + 0.0032f, 0, 0.0056f, 0.53f, 0.97f, 4 + tier * 2, (int)p * 3);
            }
            // the setting
            if (tier == 1) { b.Cup(metal, top, Vector3.up, R * 0.86f, lift - 0.0015f, 0.55f); b.Claws(metal, top, Vector3.up, R, 4, 0.004f, R * 0.30f, 0.0013f, 0.5f); }
            else if (tier == 2) { b.Cup(metal, top, Vector3.up, R * 0.90f, lift - 0.0015f, 0.55f); b.Claws(bright, top, Vector3.up, R, 6, 0.005f, R * 0.32f, 0.0015f, 0.5f); foreach (float m in new[] { -1f, 1 }) g.Horn(metal, b.P(0.25f - m * 0.050f, b.R + 0.004f), V(m * -0.55f, 1, 0).normalized, V(m * 0.7f, 0, 0), 0.0110f, 0.0030f, 0, 7); }
            else { b.Cup(deep, top, Vector3.up, R * 0.88f, lift - 0.002f, 0.50f); g.Ring(bright, top - V(0, R * 0.10f, 0), Vector3.up, R * 1.02f, 0.0016f); if (tier < 6) b.Claws(bright, top, Vector3.up, R * 1.02f, tier == 3 ? 6 : 8, lift * 0.55f, R * 0.32f, 0.0015f + 0.0002f * tier, 0.5f); }
            // stones and signs at the shoulders
            if (tier >= 3) foreach (float m in new[] { -1f, 1 })
            {
                if (tier == 3) { var q = b.P(0.25f - m * 0.075f, b.R + 0.0070f); var o = RaBench.Out(0.25f - m * 0.075f); b.Brilliant(stone, q, o, Vector3.forward, 0.0056f, 7, 0.55f, 0.6f); g.Ring(bright, q - o * 0.0004f, o, 0.0062f, 0.0013f); }
                else { int n = tier - 3; for (int i = 0; i < n; i++) { float a = 0.25f - m * (0.100f + 0.066f * i + 0.004f * tier), s = 0.0094f - 0.0014f * i + 0.0006f * tier; RaSign(b, p, bright, stone, b.P(a, b.R + 0.0060f), RaBench.Out(a), RaBench.On(a) * m, s); } }
                if (g.Fine && tier >= 4) for (int i = 0; i < 4; i++) { float a = 0.25f - m * (0.175f + 0.022f * i + 0.050f * (tier - 4)); b.Dot(i % 2 == 0 ? stone : bright, b.P(a, b.R + 0.0058f), 0.0021f - 0.0001f * i); }
            }
            // a gallery of small arches, and a halo of chips round the stone
            if (tier >= 5) { int n = g.Fine ? 12 : 6; for (int i = 0; i < n; i++) { float a0 = i * Tau / n, a1 = (i + 1) * Tau / n; g.Tube(bright, g.Way(7, t => { float a = Mathf.Lerp(a0, a1, t); return top + V(Cs(a) * R * (0.78f + 0.26f * Sn(t * 3.14f)), -lift * 0.62f + lift * 0.48f * Sn(t * 3.14f), Sn(a) * R * (0.78f + 0.26f * Sn(t * 3.14f))); }), t => 0.0010f, 5); } int k = g.Fine ? 20 : 8; for (int i = 0; i < k; i++) { float a = (i + 0.5f) * Tau / k; var o = V(Cs(a), 0.35f, Sn(a)).normalized; var q = top + V(Cs(a) * R * 1.20f, -R * 0.12f, Sn(a) * R * 1.20f); if (g.Fine) b.Brilliant(i % 2 == 0 ? stone : pale, q, o, Vector3.up, 0.0023f, 5, 0.7f, 0.3f); else b.Dot(stone, q, 0.0026f); } g.Ring(bright, top - V(0, R * 0.22f, 0), Vector3.up, R * 1.20f, 0.0013f); }
            if (tier < 6) { RaCut(b, p, stone, pale, top, R); return; }
            // unbound: nothing holds it. It hangs in its own light over an open crown, and pieces of it stand round it
            int light = g.Mat(Stuff.Glow, p == RaPower.Defense ? 0xB8BCC4 : hue, 1, 0), hot = g.Mat(Stuff.Glow, 0xFFF8E8, 1, 0.1f); var c = top + V(0, R * 0.62f, 0); RaCut(b, p, stone, pale, c, R); g.Loft(light, new[] { top - V(0, 0.0010f, 0), top }, t => Vector2.one * R * 0.80f, Statue.Circle(g.Fine ? 26 : 10), Vector3.right); for (int i = 0; i < 8; i++) { float a = (i + 0.5f) * Tau / 8; var o = V(Cs(a), 0, Sn(a)); g.Tube(bright, g.Way(10, t => top + o * R * (1.06f + 0.42f * Sn(t * 2.4f)) + V(0, -R * 0.15f + R * (i % 2 == 0 ? 1.35f : 0.90f) * t, 0)), t => 0.0024f * (1.08f - 0.88f * t), 7); if (i % 2 == 0) b.Dot(stone, top + o * R * 1.36f + V(0, R * 1.24f, 0), 0.0024f); }
            foreach (float m in new[] { -1f, 1 }) { float a = 0.25f - m * 0.150f; g.Tube(bright, g.Way(16, t => b.P(a + m * 0.03f, b.R + 0.006f) + V(m * (0.0060f + 0.0210f * Sn(t * 2.3f)), 0.0400f * t, 0)), t => 0.0032f * (1.06f - 0.95f * t), 8); g.Tube(metal, g.Way(12, t => b.P(a, b.R + 0.005f) + V(m * (0.0050f + 0.0170f * Sn(t * 2.6f)), 0.0220f * t - 0.004f, 0)), t => 0.0028f * (1.06f - 0.95f * t), 7); b.Brilliant(stone, b.P(0.25f - m * 0.330f, b.R + 0.0074f), RaBench.Out(0.25f - m * 0.330f), Vector3.forward, 0.0068f, 8, 0.55f, 0.5f); g.Ring(bright, b.P(0.25f - m * 0.330f, b.R + 0.0070f), RaBench.Out(0.25f - m * 0.330f), 0.0074f, 0.0015f); }
            for (int i = 0; i < (g.Fine ? 9 : 4); i++) { float a = i * 2.4f; g.Crystals(i % 3 == 0 ? pale : stone, c + V(Cs(a) * R * 1.55f, R * (0.35f + 0.9f * Sn(i * 1.7f) * Sn(i * 1.7f)), Sn(a) * R * 1.55f), V(Cs(a) * 0.4f, 1, Sn(a) * 0.4f).normalized, 0.0062f, 1); } g.Tube(light, g.Way(40, t => { float a = t * Tau * 1.6f; return c + V(Cs(a), 0, Sn(a)) * (R * (1.25f + 0.12f * t)) + V(0, R * (-0.5f + 1.5f * t), 0); }), t => 0.0011f * Sn(0.1f + t * 2.95f), 5);
        }
        [Worn("Ring of Minor Defense")] [Worn("Ring of Attack")] [Worn("Ring of Defense")] [Worn("Ring of Dexterity")]
        [Worn("Ring of Health")] [Worn("Ring of Magic")] [Worn("Ring of Speed")] [Worn("Ring of Vitality")]
        [Worn("Ring of Wisdom")] [Worn("Ring of Greater Attack")] [Worn("Ring of Greater Defense")] [Worn("Ring of Greater Dexterity")]
        [Worn("Ring of Greater Health")] [Worn("Ring of Greater Magic")] [Worn("Ring of Greater Speed")] [Worn("Ring of Greater Vitality")]
        [Worn("Ring of Greater Wisdom")] [Worn("Ring of Superior Attack")] [Worn("Ring of Superior Defense")] [Worn("Ring of Superior Dexterity")]
        [Worn("Ring of Superior Health")] [Worn("Ring of Superior Magic")] [Worn("Ring of Superior Speed")] [Worn("Ring of Superior Vitality")]
        [Worn("Ring of Superior Wisdom")] [Worn("Ring of Paramount Attack")] [Worn("Ring of Paramount Defense")] [Worn("Ring of Paramount Dexterity")]
        [Worn("Ring of Paramount Health")] [Worn("Ring of Paramount Magic")] [Worn("Ring of Paramount Speed")] [Worn("Ring of Paramount Vitality")]
        [Worn("Ring of Paramount Wisdom")] [Worn("Ring of Exalted Attack")] [Worn("Ring of Exalted Defense")] [Worn("Ring of Exalted Dexterity")]
        [Worn("Ring of Exalted Health")] [Worn("Ring of Exalted Magic")] [Worn("Ring of Exalted Speed")] [Worn("Ring of Exalted Vitality")]
        [Worn("Ring of Exalted Wisdom")] [Worn("Ring of Unbound Attack")] [Worn("Ring of Unbound Defense")] [Worn("Ring of Unbound Dexterity")]
        [Worn("Ring of Unbound Health")] [Worn("Ring of Unbound Magic")] [Worn("Ring of Unbound Speed")] [Worn("Ring of Unbound Vitality")]
        [Worn("Ring of Unbound Wisdom")]
        private static void RaTieredWorn(Forge g)
        {
            var what = RaRank(g.Name); Action<Forge> make = f => RaTierOf(f, what); RaFinger(g, make, 0.24f + 0.008f * what.tier); if (what.tier == 0) { RaArm(g, make, 0.80f, 0.90f); return; } RaArm(g, make, 0.80f + 0.022f * what.tier, 0.84f); if (what.tier < 5) return;
            int light = g.Mat(Stuff.Glow, what.power == RaPower.Defense ? 0xB8BCC4 : RaHueOf(what.power), 1, 0); g.C = 1.7f; g.Bone = Motion.LFore; var c = Vector3.Lerp(raElbow, raWrist, 0.84f); var d = (raWrist - raElbow).normalized; var x = Vector3.Cross(d, Vector3.forward).normalized; var y = Vector3.Cross(d, x); for (int i = 0; i < (what.tier == 6 ? 7 : 3); i++) { float a = i * 2.4f; g.Crystals(light, c + (x * Cs(a) + y * Sn(a)) * 0.058f + d * (0.010f * (i % 4) - 0.015f), V(Cs(a), 1, Sn(a)).normalized, 0.0125f, 1); }
        }
    }
}
