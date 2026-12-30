using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>Development, with "-stats": names the parts of any frame that took longer than 25 ms, to find what makes the game stutter.</summary>
    public static class Slow
    {
        public static readonly bool On = Array.IndexOf(Environment.GetCommandLineArgs(), "-stats") >= 0; private static readonly List<(string what, double ms)> parts = new List<(string, double)>(); private static long mark, frame; private static int collected;
        public static void Start() { if (On) mark = Stopwatch.GetTimestamp(); }
        /// <summary>Since Start or the last Part.</summary>
        public static void Part(string what) { if (!On) return; long t = Stopwatch.GetTimestamp(); double ms = (t - mark) * 1000.0 / Stopwatch.Frequency; mark = t; if (ms > 3) parts.Add((what, ms)); if (!shares.TryGetValue(what, out var sum)) shares[what] = sum = new double[1]; sum[0] += ms; }
        private static readonly Dictionary<string, double[]> shares = new Dictionary<string, double[]>(); private static readonly FrameTiming[] timing = new FrameTiming[1]; private static double main, draw, card, whole, heaped; private static int timed, framed; private static long heap; private static double said;
        /// <summary>Every four seconds: what a frame costs on our thread, on the one that talks to the card, and on the card; and which parts of ours take how long.</summary>
        private static void Tell(double ms)
        {
            FrameTimingManager.CaptureFrameTimings(); if (FrameTimingManager.GetLatestTimings(1, timing) > 0) { main += timing[0].cpuMainThreadFrameTime; draw += timing[0].cpuRenderThreadFrameTime; if (timing[0].gpuFrameTime < 1000) { card += timing[0].gpuFrameTime; timed++; } }
            long now = GC.GetTotalMemory(false); if (now > heap && heap > 0) heaped += now - heap; heap = now; whole += ms; framed++; said += ms; if (said < 4000) return;
            Note("MB of memory", now >> 20); Note("sweeps", GC.CollectionCount(0)); var s = new System.Text.StringBuilder(); var by = new List<KeyValuePair<string, double[]>>(shares); by.Sort((a, b) => b.Value[0].CompareTo(a.Value[0])); foreach (var p in by) if (p.Value[0] / framed > 0.03) s.Append($" {p.Key} {p.Value[0] / framed:F2}"); double n = Math.Max(1, timed);
            UnityEngine.Debug.Log($"times: frame {whole / framed:F2} ms, ours {main / n:F2}, drawing thread {draw / n:F2}, card {card / n:F2}, garbage {heaped / framed / 1024:F1} KB;{s};{string.Concat(System.Linq.Enumerable.Select(notes, k => $" {k.Value:F0} {k.Key}"))}"); main = draw = card = whole = heaped = said = 0; timed = framed = 0; foreach (var p in shares) p.Value[0] = 0;
        }
        /// <summary>"-ab feature,feature": each is left out every other 40 frames in turn, and the log says what it costs, whatever else the computer does meanwhile.</summary>
        public static readonly string[] Ab = Tested(); private static int count; private static readonly double[] with = new double[24], without = new double[24]; private static readonly double[,] split = new double[24, 4]; private static readonly int[] n1 = new int[24], n2 = new int[24];
        private static string[] Tested() { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-ab"); return i < 0 || i + 1 >= a.Length ? new string[0] : a[i + 1].Split(','); }
        /// <summary>Frames with and without in turn: 40 each, or as many as "-half" says (a slow card has too few in a scene).</summary>
        private static readonly int Half = Halves(); private static int Halves() { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-half"); return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out int n) ? Math.Max(8, n) : 40; }
        public static bool Off(string feature) => Ab.Length > 0 && count / Half % 2 == 1 && Ab[count / (2 * Half) % Ab.Length] == feature;
        private static void Compare(double ms)
        {
            if (Ab.Length == 0) return; int at = count / (2 * Half) % Ab.Length, step = count % Half; if (step > 5 && ms < 90 && timing[0].gpuFrameTime < 200) { if (count / Half % 2 == 1) { without[at] += ms; n2[at]++; split[at, 2] += timing[0].cpuMainThreadFrameTime; split[at, 3] += timing[0].gpuFrameTime; } else { with[at] += ms; n1[at]++; split[at, 0] += timing[0].cpuMainThreadFrameTime; split[at, 1] += timing[0].gpuFrameTime; } } count++;
            if (count % (2 * Half * Ab.Length * (Half < 40 ? 1 : 3)) == 0) { string s = "costs:"; for (int i = 0; i < Ab.Length; i++) s += $" {Ab[i]} {with[i] / Math.Max(1, n1[i]) - without[i] / Math.Max(1, n2[i]):F2} (ours {split[i, 0] / Math.Max(1, n1[i]) - split[i, 2] / Math.Max(1, n2[i]):F2}, card {split[i, 1] / Math.Max(1, n1[i]) - split[i, 3] / Math.Max(1, n2[i]):F2})"; UnityEngine.Debug.Log(s + $" of {with[0] / Math.Max(1, n1[0]):F2} ms"); }
        }
        private static readonly Dictionary<string, double> notes = new Dictionary<string, double>();
        /// <summary>How many of something there are just now, said with the times.</summary>
        public static void Note(string what, double many) { if (On) notes[what] = many; }
        /// <summary>For parts inside a loop: adds up from a moment to now, and says when now is.</summary>
        public static long Add(string what, long from) { if (!On) return 0; long t = Stopwatch.GetTimestamp(); if (from != 0) { if (!shares.TryGetValue(what, out var sum)) shares[what] = sum = new double[1]; double ms = (t - from) * 1000.0 / Stopwatch.Frequency; sum[0] += ms; if (ms > 3) parts.Add((what, ms)); } return t; }
        /// <summary>Once a frame.</summary>
        public static void Frame()
        {
            if (!On) return; long t = Stopwatch.GetTimestamp(); double ms = frame == 0 ? 0 : (t - frame) * 1000.0 / Stopwatch.Frequency; frame = t; Tell(ms); Compare(ms);
            if (ms > 25)
            {
                string s = ""; foreach (var p in parts) s += $" {p.what} {p.ms:F0}"; UnityEngine.Debug.Log($"slow: {ms:F0} ms:{s}{(GC.CollectionCount(0) != collected ? " (memory swept)" : "")}"); }
            collected = GC.CollectionCount(0); parts.Clear();
        }
    }
}
