using System;
using System.Diagnostics;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>With -stats: what the whole interface costs on this side, in the log every 4 s. Nothing without the switch.</summary>
    internal static class UiStats
    {
        private static readonly bool on = Array.IndexOf(Environment.GetCommandLineArgs(), "-stats") >= 0; private static readonly Stopwatch watch = new Stopwatch(); private static double worst, before; private static int frames, painted; private static float since;
        public static void Begin() { if (!on) return; before = watch.Elapsed.TotalMilliseconds; watch.Start(); }
        public static void End()
        {
            if (!on) return; watch.Stop(); worst = Math.Max(worst, watch.Elapsed.TotalMilliseconds - before); if (Time.frameCount != painted) { painted = Time.frameCount; frames++; }
            if (Time.unscaledTime - since < 4) return;
            if (since > 0) UnityEngine.Debug.Log($"interface frames: {watch.Elapsed.TotalMilliseconds / Math.Max(1, frames):0.000} ms each, worst event {worst:0.0} ms, " + (Ui.Modern ? $"Modern, {UiBatch.Quads} quads in {UiBatch.Draws} draws" : "Classic")); since = Time.unscaledTime; watch.Reset(); worst = 0; frames = 0;
        }
    }
}
