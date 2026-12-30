using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The rings of RelicsRingsB.cs on a hand: the ring itself on the left ring finger, and on the forearm what it has made of its wearer, so that it is seen from above too.
    public static partial class Sculptor
    {
        [Worn("Enchanted Ice Shard")]
        private static void RbIceShardWorn(Forge g)
        {
            int silver = g.Mat(Stuff.Steel, 0xC4D8F0), frost = g.Mat(Stuff.Crystal, 0xE4F4FF, 1.1f, 0.4f); var ice = g.RbStone(0x9CD0FA, 0.5f); g.Bone = Motion.Chest; g.RbLinks(silver, t => Forge.RbCollar(t, 0.765f), 0.0052f); g.RbPendant(V(0, 0.735f, 0.112f), 0.52f, () => RbIceShard(g));
            for (int i = 0; i < 14; i++) { float t = 0.10f + 0.8f * i / 13f; var p = Forge.RbCollar(t, 0.765f); var o = V(p.x * 3, 0.10f + 0.3f * (i % 2), 0.55f).normalized; g.RbSpar(ice, p, o, 0.012f + 0.012f * (i % 3 == 1 ? 1 : 0.2f), 0.0036f, 5, 0.5f, 0.8f); }
        }

        [Worn("Fairy Ring")]
        private static void RbFairyWorn(Forge g)
        {
            g.RbFinger(() => RbFairy(g), 0.30f); int bark = g.Mat(Stuff.Wood, 0x7A5A30), leaf = g.Mat(Stuff.Leaf, 0x7ACB3C, 1.1f), young = g.Mat(Stuff.Leaf, 0xB8F048, 1.1f), light = g.Mat(Stuff.Glow, 0xD8FF80, 1, 0.9f), pink = g.Mat(Stuff.Leaf, 0xF49AC8, 1.2f); g.Bone = Motion.LFore;
            for (int k = 0; k < 2; k++) g.RbHose(bark, t => g.RbArm(1.02f - 0.66f * t, t * 11 + k * 3.1f, 0.004f), t => 0.0040f * (1.1f - 0.6f * t), 40, 6); for (int i = 0; i < 16; i++) { float t = (i + 0.5f) / 16; var p = g.RbArm(1.0f - 0.62f * t, t * 11 + (i % 2) * 3.1f, 0.006f, out var away, out var along); g.Leaf(i % 3 == 0 ? young : leaf, p, away + along * 0.6f, 0.030f); }
            foreach (float t in new[] { 0.2f, 0.55f, 0.85f }) { var p = g.RbArm(1.0f - 0.62f * t, t * 11, 0.008f, out var away, out _); var t0 = Forge.RbUp(away); for (int i = 0; i < 5; i++) g.Leaf(pink, p, t0 * V(Cs(i * Tau / 5), 0.5f, Sn(i * Tau / 5)), 0.015f); g.RbDot(light, p + away * 0.004f, 0.0034f, 7); }
        }

        [Worn("KnightST3")]
        private static void RbBloodstoneWorn(Forge g)
        {
            g.RbFinger(() => RbBloodstone(g), 0.30f); int steel = g.Mat(Stuff.Steel, 0x9AAAC0, 0.95f), white = g.Mat(Stuff.Steel, 0xE6ECF6, 1.15f), blood = g.Mat(Stuff.Slime, 0x8A0420, 1, 0.2f); var stone = g.RbStone(0xA80022, 0.85f, 0.7f);
            for (int k = 0; k < 4; k++) { float t = 0.42f + 0.135f * k; g.RbCuff(k % 2 == 0 ? steel : white, t, t + 0.155f, 0.0075f - 0.0008f * k, 0.004f, (u, v) => 0.004f * (1 - v), false, 18, 2); } g.Bone = Motion.LFore; { var p = g.RbArm(0.70f, 0.1f, 0.012f, out var away, out var along); g.RbCut(stone, p, away, 0.020f, 0.022f, 8); foreach (float m in new[] { -1f, 1 }) foreach (float q in new[] { -1f, 1 }) { var s = Vector3.Cross(along, away) * m; g.RbClaw(white, p + s * 0.022f + along * (q * 0.012f), p + s * 0.009f + along * (q * 0.009f) + away * 0.010f, p + s * 0.027f + along * (q * 0.012f) + away * 0.014f, 0.0042f, 0.3f); } g.RbLine(blood, t => 0.0030f * (1.1f - 0.4f * t), 6, p + along * 0.014f, p + along * 0.030f - away * 0.002f, p + along * 0.046f - away * 0.004f); }
        }
    }
}
