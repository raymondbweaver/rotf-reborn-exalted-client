using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;


namespace RotfReborn
{
    /// <summary>
    /// A method is compiled when it is first called, a large one in 5 to 20 ms: the first shot, the first tree, the first wound each stopped the game for that long. While somebody still signs in or chooses who to play,
    /// what draws and moves the world is compiled ahead, a little in every frame, on the game's own thread, as the classes' first values may ask Unity for things.
    /// </summary>
    public static class Compile
    {
        private static readonly string[] places = { "RotfReborn.WorldView", "RotfReborn.Magic", "RotfReborn.Combat", "RotfReborn.World3D", "RotfReborn.Input", "RotfReborn.Controls", "RotfReborn.Protocol", "RotfReborn.Session", "RotfReborn.Hud", "RotfReborn" };
        /// <summary>Not these: what models things runs on other threads and stops nobody, and it is most of the code.</summary>
        private static readonly HashSet<string> never = new HashSet<string> { "Sculptor", "PropForms", "PropWalls", "PropMaker", "Forge", "Statue", "Theatre", "ReplayGhost", "FiguresGallery", "UiDemo", "VendorDemo", "SocialDemo", "HandsLab", "AutoPlay", "ClipRecorder" };
        private static List<MethodBase> list; private static int at, done; private static readonly Stopwatch watch = new Stopwatch(); private static double spent;
        public static bool Done => list != null && at >= list.Count;

        /// <summary>Goes on for about so many milliseconds; the last method may take longer.</summary>
        public static void Step(double ms)
        {
            if (Done) return; watch.Restart(); if (list == null) list = List();
            while (at < list.Count && watch.Elapsed.TotalMilliseconds < ms) { var m = list[at++]; try { m.MethodHandle.GetFunctionPointer(); done++; } catch (Exception) { } } // what cannot be compiled ahead is compiled when it is called, as ever
            spent += watch.Elapsed.TotalMilliseconds; if (Done && Slow.On) UnityEngine.Debug.Log($"compiled ahead: {done} of {list.Count} methods in {spent:F0} ms"); if (Done) list = new List<MethodBase>();
        }

        private static List<MethodBase> List()
        {
            const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly; var found = new List<(int order, MethodBase m)>();
            foreach (var t in typeof(Compile).Assembly.GetTypes())
            {
                if (t.ContainsGenericParameters || t.IsInterface || t.IsEnum || typeof(Delegate).IsAssignableFrom(t)) continue; int order = Array.IndexOf(places, t.Namespace); if (order < 0) continue; var outer = t; while (outer.DeclaringType != null) outer = outer.DeclaringType; if (never.Contains(outer.Name)) continue;
                foreach (var m in t.GetMethods(all)) if (!m.IsAbstract && !m.ContainsGenericParameters && (m.GetMethodImplementationFlags() & MethodImplAttributes.InternalCall) == 0 && m.GetMethodBody() != null) found.Add((order, m));
            }
            found.Sort((a, b) => a.order.CompareTo(b.order)); var l = new List<MethodBase>(found.Count); foreach (var f in found) l.Add(f.m); return l;
        }
    }
}
