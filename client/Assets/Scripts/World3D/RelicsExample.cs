using System;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Examples of how a thing gets a model of its own: one for the hand, read docs/SIDE.md first.
    public static partial class Sculptor
    {
        /// <summary>A sword that has split skulls and kept them: a notched cleaver's edge, a horned skull for a guard, its victims' faces sunk in the steel, burning blue until it lets them fly.</summary>
        [Relic("Skull-splitter Sword", 0.68f)]
        private static void SkullSplitter(Forge g)
        {
            int steel = SwSteel(g, 0x8E929A, 1), edge = SwGround(g, 0xD0D4DA, 1), blood = g.Mat(Stuff.Slime, 0x8A0A0C, 0.8f, 0.05f), bone = g.Mat(Stuff.Bone, 0xECE6D8), old = g.Mat(Stuff.Bone, 0xB4A88C, 0.9f), eyes = g.Mat(Stuff.Glow, 0xF01810, 1, 1.0f), soul = g.Mat(Stuff.Glow, 0x2C88FF, 0.9f, 0.7f), hide = g.Mat(Stuff.Leather, 0x0C3470, 1.1f), cord = g.Mat(Stuff.Leather, 0x2070D8), iron = g.Mat(Stuff.Steel, 0x24446C, 0.9f);
            // the blade: straight back, a belly toward the tip, notches where it met bone
            float Notch(float t) { float n = 0; foreach (float at in new[] { 0.22f, 0.41f, 0.57f, 0.74f }) { float d = (t - at) / 0.012f; n += 0.0060f * (float)Math.Exp(-d * d); } return n; }
            g.Blade(steel, edge, 0.058f, 0.590f, t => (0.023f + 0.017f * Sn(Math.Min(1, t * 1.12f) * 2.6f) * t) * Forge.Point(t, 0.12f) - Notch(t), t => 0.0185f * Forge.Point(t, 0.20f), t => 0.0070f * (1.1f - 0.55f * t), null, blood, false, 64);
            g.Spikes(iron, new[] { V(0, 0.12f, -0.018f), V(0, 0.38f, -0.018f) }, V(0, 0.45f, -1).normalized, g.Fine ? 6 : 3, 0.024f, 0.0056f);
            // those it took, smaller the longer ago
            if (g.Fine) for (int i = 0; i < 3; i++) foreach (float x in new[] { -1f, 1 }) { float y = 0.165f + i * 0.098f; SwFace(g, bone, soul, V(x * (0.0010f), y, 0.004f), V(x, 0.10f, 0), 0.0255f - 0.0035f * i, false); for (int k = 0; k < 4; k++) { float a = 0.5f + k * 0.72f; g.Tube(soul, SwWay(g, 6, V(x * 0.0078f, y + 0.014f * Sn(a), 0.004f + 0.013f * Cs(a)), V(x * 0.0088f, y + 0.021f * Sn(a) + 0.006f, 0.004f + 0.016f * Cs(a)), V(x * 0.0078f, y + 0.032f, 0.004f + 0.011f * Cs(a))), t => 0.0012f * (1.1f - t), 5); } }
            // the skull bites the blade; horns are the guard
            foreach (float m in new[] { -1f, 1 }) { g.Horn(old, V(0, 0.046f, m * 0.020f), V(0, 0.10f, m), V(0, 0.55f, 0), 0.074f, 0.0120f, 46); g.Horn(iron, V(0, 0.038f, m * 0.018f), V(0, -0.45f, m).normalized, V(0, -0.2f, 0), 0.034f, 0.0066f, 0, 7); }
            g.Skull(bone, eyes, V(0.004f, 0.050f, 0), 0.037f, true); if (g.Fine) g.Skull(bone, eyes, V(-0.004f, 0.050f, 0), 0.037f, false);
            // a grip bound in blue on an iron tang, vertebrae below it, and the light that all of them become
            g.Handle(hide, cord, -0.046f, 0.020f, 0.0106f, 0.86f); for (int i = 0; i < 3; i++) { float y = -0.052f - 0.0125f * i; SwDot(g, old, V(0, y, 0), 0.0118f - 0.0012f * i, 0.62f); foreach (float m in new[] { -1f, 1 }) g.Horn(old, V(0, y, m * 0.007f), V(0, -0.25f, m).normalized, Vector3.zero, 0.0130f, 0.0038f, 0, 6); }
            g.Ring(iron, V(0, 0.020f, 0), Vector3.up, 0.0122f, 0.0030f); g.Ring(iron, V(0, -0.046f, 0), Vector3.up, 0.0116f, 0.0026f); g.Gem(soul, V(0, -0.094f, 0), 0.0072f, 0.019f);
            if (g.Fine) { g.Drips(blood, new[] { V(0.004f, 0.37f, 0.034f), V(0.004f, 0.45f, 0.037f) }, 3, 0.030f, 0.0032f); g.Chain(iron, V(0.010f, 0.030f, 0.010f), V(0.008f, -0.044f, 0.008f), 0.012f, 0.0052f); }
            SwFit(g, -0.047f, 0.01f);
        }
        /// <summary>What the Skull-splitter throws: not a slash of light but the cut itself, a cleaver's edge of bone, and behind it one of the souls it kept, burning blue and glad to be let go.</summary>
        [Shot("Skull-splitter Sword")]
        private static void SkullSplitterShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; /* the edge stays forward */ d.Size = 1.15f; d.Head = 0.14f; d.Ribbon = 0.5f; d.Light = 0.9f; d.Wave = 0.6f;
            d.Trails(Bit.Mist, 0x3C90FF, 8, 0.18f, 0.7f, 0.2f, 0.2f).Trails(Bit.Droplet, 0x9A0E14, 6, 0.06f, 0.6f, 0.3f, 0.2f, 6);
            d.Hits(Bit.Skull, 0x58A8FF, 2, 0.22f, 1.1f, 1.0f, 2.2f, -0.5f).Hits(Bit.Tooth, 0xF0E8D0, 6, 0.10f, 0.9f, 2.8f, 2.6f, 8).Hits(Bit.Bone, 0xE0D4B8, 4, 0.16f, 1.0f, 2.2f, 2.8f, 8).Hits(Bit.Droplet, 0x9A0E14, 8, 0.08f, 0.7f, 2.6f, 2, 8);
            d.Body = g =>
            {
                int bone = g.Mat(Stuff.Bone, 0xE0D4B4, 1), old = g.Mat(Stuff.Horn, 0x6E5A3C), steel = g.Mat(Stuff.Steel, 0x3C5070, 0.9f), eyes = g.Mat(Stuff.Glow, 0xF01810, 1, 1.3f), soul = g.Mat(Stuff.Glow, 0x1C68F0, 0.9f, 0.6f), pale = g.Mat(Stuff.Glow, 0x70B8FF, 0.95f, 0.7f); Vector3 Arc(float t) { float a = (t - 0.5f) * 2.3f; return V(Sn(a) * 0.52f, Cs(a) * 0.52f - 0.24f, 0); }
                g.Loft(steel, g.Way(18, Arc), t => new Vector2(0.13f * Sn(0.05f + t * 3.04f), 0.032f * Sn(0.06f + t * 3)), Statue.Edge4, V(0, 1, 0), true, 180); g.Tube(bone, g.Way(16, t => Arc(0.06f + 0.88f * t) - V(0, 0.085f, 0)), t => 0.042f * Sn(0.15f + t * 2.85f), 6); for (int i = 0; i < 9; i++) { float t = (i + 0.7f) / 9.4f; SwSpike(g, i % 2 == 0 ? bone : old, Arc(t) + V(0, 0.05f, 0), V(Sn((t - 0.5f) * 2.3f), Cs((t - 0.5f) * 2.3f), 0), Vector3.zero, 0.13f * Sn(0.3f + t * 2.5f), 0.022f); }
                // the skull looks up at whoever stands over it; what is left of its owner streams away behind
                SwFace(g, bone, eyes, V(0, 0.09f, -0.03f), V(0, 0, -1), 0.27f); for (int i = 0; i < 8; i++) { float a = (i - 3.5f) * 0.24f; SwLick(g, i % 3 == 1 ? pale : soul, V(Sn(a) * 0.12f, -0.02f - 0.03f * (i % 2), 0.03f), V(Sn(a), -Cs(a), 0.05f * (i % 3 - 1)).normalized, V(-Sn(a) * 0.5f, 0, 0.12f), 0.52f - 0.05f * Math.Abs(i - 3.5f), 0.050f); }
            };
        }
    }
}
