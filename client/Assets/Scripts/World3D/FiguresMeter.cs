using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Development, with "-stats": how long whoever comes into sight is a puffed-up sprite, a grey body or a stand-in before he is himself, and how long the worst frames were. One line a second and world.</summary>
    internal static class Meter
    {
        internal enum As { Nothing, Puffed, Grey, Stand, Bare, Real }
        private sealed class One { public string Who; public As Now; public float Since, Born, Seen; public readonly float[] Spent = new float[6]; }
        internal static readonly bool On = Array.IndexOf(Environment.GetCommandLineArgs(), "-stats") >= 0; private static readonly Dictionary<object, One> all = new Dictionary<object, One>(); private static object world; private static float entered, told, before; private static readonly List<float> frames = new List<float>(4096); private static float longest; private static int second;

        internal static void Saw(object who, string name, As how)
        {
            float t = Time.realtimeSinceStartup * 1000; if (!all.TryGetValue(who, out var o)) { all[who] = o = new One { Who = name, Now = how, Since = t, Born = t, Seen = t }; return; } o.Seen = t; if (o.Now == how) return;
            o.Spent[(int)o.Now] += t - o.Since; o.Now = how; o.Since = t; if (how == As.Real) Debug.Log($"met {o.Who}: himself after {t - o.Born:F0} ms (nothing {o.Spent[0]:F0}, puffed {o.Spent[1]:F0}, grey {o.Spent[2]:F0}, stand-in {o.Spent[3]:F0}, bare {o.Spent[4]:F0}), {(o.Born - entered) / 1000:F1} s after entering");
        }
        /// <summary>Once a frame. waiting: how many models are asked for and not made.</summary>
        internal static void Frame(object where, string name, Func<string> stock)
        {
            float t = Time.realtimeSinceStartup * 1000; if (!ReferenceEquals(world, where)) { Sum(); world = where; entered = told = before = t; all.Clear(); frames.Clear(); longest = 0; second = 0; Debug.Log($"meter: entered {name}"); return; }
            float ms = t - before; before = t; frames.Add(ms); longest = Mathf.Max(longest, ms); if (t - told < 1000) return; told = t; second++; var n = new int[6]; foreach (var o in all.Values) n[(int)o.Now]++; Debug.Log($"meter {second} s: longest frame {longest:F0} ms; {n[0]} nothing, {n[1]} puffed, {n[2]} grey, {n[3]} stand-ins, {n[4]} bare, {n[5]} real; {stock()}; heap {GC.GetTotalMemory(false) >> 20} MB"); longest = 0; if (second == 5) foreach (var o in all.Values) if (o.Now != As.Real) Debug.Log($"meter: {o.Who} is still {o.Now} after {t - o.Born:F0} ms, last seen {t - o.Seen:F0} ms ago"); if (second % 10 == 0) Sum();
        }
        private static void Sum()
        {
            if (frames.Count < 20) return; var f = frames.OrderByDescending(x => x).ToArray(); float t = Time.realtimeSinceStartup * 1000; float Spent(One o, int k) => o.Spent[k] + ((int)o.Now == k ? o.Seen - o.Since : 0); var ones = all.Values.ToArray(); float Mean(int k) => ones.Length == 0 ? 0 : ones.Average(o => Spent(o, k)); var late = ones.Select(o => Enumerable.Range(0, 5).Sum(k => Spent(o, k))).OrderBy(x => x).ToArray(); float At(float q) => late.Length == 0 ? 0 : late[(int)((late.Length - 1) * q)];
            Debug.Log($"meter sum after {second} s: {frames.Count} frames, longest {f[0]:F0} {f[1]:F0} {f[2]:F0} {f[3]:F0} {f[4]:F0} ms, over 25 ms {f.Count(x => x > 25)}, over 100 ms {f.Count(x => x > 100)}, one in a hundred {f[f.Length / 100]:F1}; {ones.Length} met: mean ms nothing {Mean(0):F0}, puffed {Mean(1):F0}, grey {Mean(2):F0}, stand-in {Mean(3):F0}, bare {Mean(4):F0}; himself after: half {At(0.5f):F0}, nine tenths {At(0.9f):F0}, last {At(1):F0} ms");
        }
    }
}
