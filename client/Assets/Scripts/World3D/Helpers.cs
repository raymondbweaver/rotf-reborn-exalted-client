using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace RotfReborn.World3D
{
    /// <summary>Threads that make things beside the game, never so many that it has no core left for itself.</summary>
    internal static class Helpers
    {
        /// <summary>How many cores the game may use.</summary>
        public static readonly int Cores = Count(); private static int Count() { int n = Environment.ProcessorCount; try { if (!GetProcessAffinityMask(GetCurrentProcess(), out var own, out _)) return n; ulong mask = own.ToUInt64(); int m = 0; for (; mask != 0; mask &= mask - 1) m++; if (m > 0) n = Math.Min(n, m); } catch (Exception) { } return n; }
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern IntPtr GetCurrentProcess(); [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern bool GetProcessAffinityMask(IntPtr process, out UIntPtr own, out UIntPtr system); // this Mono does not know it
        private static readonly Queue<Action> wanted = new Queue<Action>(); private static readonly int hands = Math.Max(1, Math.Min(10, Cores - 1)); private static int working;
        public static void Run(Action what) { lock (wanted) { wanted.Enqueue(what); if (working >= hands) return; working++; } new Thread(Work) { IsBackground = true, Name = "Helper" }.Start(); }
        private static void Work() { Modest(); while (true) { Action next; lock (wanted) { if (wanted.Count == 0) { working--; return; } next = wanted.Dequeue(); } try { next(); } catch (Exception x) { UnityEngine.Debug.LogException(x); } } }
        /// <summary>Below the game itself, so that it always goes first; the few hands see to it that they still get a core: when memory is swept every thread must first come to a halt, and one that waits for a core holds up everything.</summary>
        internal static void Modest() => Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

        // What runs for the first time is compiled then, method by method, and the first picture of a world runs through half the game: that was a third of a second and more. So it is compiled ahead, while the menus are up.
        private static readonly string[] first = { "WorldView", "World3D", "Magic", "Combat", "Hud", "Session", "Controls", "Data", "Audio", "Screens", "Social", "Vendors", "" }; private static bool warmed;
        internal static void Warm()
        {
            if (warmed) return; warmed = true; new Thread(() =>
            {
                Modest(); var clock = Stopwatch.StartNew(); int n = 0; try
                {
                    var all = new List<(int rank, Type type)>(); foreach (var t in typeof(Helpers).Assembly.GetTypes()) { if (t.ContainsGenericParameters || t.IsInterface || t.FullName.Contains("Gallery") || t.FullName.Contains("Theatre") || t.FullName.Contains("Lab")) continue; int rank = Array.FindIndex(first, f => (t.Namespace ?? "").EndsWith(f, StringComparison.Ordinal)); if (t.FullName.Contains("Sculptor") || t.FullName.Contains("Forms") || t.FullName.Contains("Prop")) rank += 100; /* the modellers run on helpers anyway */ all.Add((rank, t)); }
                    all.Sort((a, b) => a.rank.CompareTo(b.rank)); foreach (var (rank, t) in all) { if (rank >= 100) break; foreach (var m in t.GetMethods(System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)) { if (m.IsAbstract || m.ContainsGenericParameters || (m.Attributes & System.Reflection.MethodAttributes.PinvokeImpl) != 0) continue; try { m.MethodHandle.GetFunctionPointer(); n++; } catch (Exception) { } } }
                }
                catch (Exception x) { UnityEngine.Debug.LogException(x); }
                UnityEngine.Debug.Log($"compiled ahead: {n} methods in {clock.ElapsedMilliseconds} ms");
            }) { IsBackground = true, Name = "Warm" }.Start();
        }
    }
}
