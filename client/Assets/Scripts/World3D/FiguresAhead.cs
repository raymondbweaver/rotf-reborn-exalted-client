using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using RotfReborn.Magic;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>A few threads that do one frame's small jobs while the main one goes on. Nothing is allocated and nobody waits.</summary>
    internal sealed class Crew
    {
        private const int Lump = 6; private readonly Thread[] hands = new Thread[Mathf.Clamp(Environment.ProcessorCount / 4, 1, 3)]; private readonly SemaphoreSlim bell = new SemaphoreSlim(0); private Action<int> job; private int count, next, busy;

        /// <summary>The last work is done: its numbers may be touched and new work begun.</summary>
        public bool Free => Volatile.Read(ref busy) == 0;
        /// <summary>Only when Free.</summary>
        public void Start(int n, Action<int> what)
        {
            if (n == 0) return; if (hands[0] == null) for (int i = 0; i < hands.Length; i++) { hands[i] = new Thread(Wait) { IsBackground = true, Name = "Figures" }; hands[i].Start(); }
            job = what; count = n; next = 0; int all = n < Lump * 3 ? 1 : hands.Length; Volatile.Write(ref busy, all); bell.Release(all);
        }
        private void Wait()
        {
            while (true) { bell.Wait(); while (true) { int at = Interlocked.Add(ref next, Lump) - Lump; if (at >= count) break; int to = Math.Min(count, at + Lump); for (int i = at; i < to; i++) try { job(i); } catch (Exception x) when (!(x is ThreadAbortException)) { Debug.LogException(x); } } Interlocked.Decrement(ref busy); }
        }
    }
}

namespace RotfReborn.WorldView
{
    /// <summary>Models are made before they are needed: when we enter a world, those who were met in it before, then those who belong to it by name or fame.</summary>
    public sealed partial class WorldObjects
    {
        // worlds whose people carry a mark in their names that is not the world's own
        private static readonly (string world, string marks)[] marks = { ("Shatters", "shtrs"), ("Lost Halls", "LH"), ("Lair of Draconis", "lod NM"), ("Fungal", "FC"), ("Crystal Cavern", "CC GC mc"), ("Nest", "EH"), ("Hive", "TH"), ("Machine", "TM"), ("Magic Woods", "MW"), ("Parasite", "pD"), ("Mad God", ""), ("Sanctuary", "O3 O3C"), ("Library", "Library"), ("Tomb", "Tomb Nile Sphinx Pyramid"), ("Shaitan", "md1 md2"), ("Davy", "Ghost Lost"), ("Ice Cave", "ic Yeti"), ("Mountain Temple", "MT"), ("Terrible", "Dr Horrific Mini"), ("Undead", "Lich Vampire Skeleton"), ("Abyss", "Demon Imp Malphas") };
        private readonly Dictionary<string, List<int>> met = new Dictionary<string, List<int>>(); private readonly Queue<(int type, bool known)> ahead = new Queue<(int, bool)>(); private object aheadOf; private List<int> here; private bool learned; private int savedAt; private string MetFile => Path.Combine(FigureStore.Folder, "worlds.txt");

        private void Learn(ObjectView v, int type) { if (here == null || !v.Def.IsEnemy || type != v.Def.Type || here.Count >= 90 || here.Contains(type)) return; here.Add(type); learned = true; }

        /// <summary>Once a frame.</summary>
        private void Ahead()
        {
            if (!ReferenceEquals(aheadOf, world)) Prepare(); if (learned && now - savedAt > 20000) { learned = false; savedAt = now; SaveMet(); }
            if (ahead.Count == 0 || stock.Waiting > 3) return; int type; bool known; lock (ahead) { if (ahead.Count == 0) return; (type, known) = ahead.Dequeue(); } var d = data.Object(type); var t = d?.Texture?.Pick(0); if (t == null) return; var front = t.Animated ? CellOf(sprites.Character(t.Sheet, t.Index, Mathf.PI / 2, CharAction.Stand, 0, out _), out _) : CellOf(sprites.Of(t, 0), out _); if (!front.Valid || Blank(front)) return;
            var key = new FigureStock.Key(front, type, 0); if (stock.Has(key)) return; var info = stock.About(key, front, d.Id, null, false); if (info.Kind.Plan == Plan.Thing) return; var s = new Subject { Name = d.Id, Front = FigureInk.FlatOf(front), Flying = d.Flying, Seed = type * 7919 & 0xFFFF, Size = d.MinSize }; if (known) stock.Of(key, () => s, 1e4f); else stock.Prepare(s);
        }
        private void Prepare()
        {
            if (aheadOf == null) LoadMet(); lock (ahead) { aheadOf = world; ahead.Clear(); } string name = world?.Info.Name ?? ""; here = null; if (name.Length == 0) return; if (!met.TryGetValue(name, out here)) met[name] = here = new List<int>(); lock (ahead) foreach (int t in here) ahead.Enqueue((t, true));
            var known = new HashSet<int>(here); var objects = data.Objects; var of = aheadOf; if (Shipped.Count == 0 || Helpers.Cores >= 9) Helpers.Run(() => { var rest = Rest(name, objects, known); lock (ahead) if (ReferenceEquals(aheadOf, of)) foreach (int t in rest) ahead.Enqueue((t, false)); }); // with the game's own stock only what they look like close by is left to make: for PCs with cores to spare
        }
        /// <summary>Who else belongs to a world, by name or fame. Goes through everything there is, so not on the game's own thread.</summary>
        private static List<int> Rest(string name, IEnumerable<ObjectDef> objects, HashSet<int> known)
        {
            bool realm = name.Contains("Realm") || name.Contains("Mad God"); var words = new HashSet<string>(ShotStyle.Words(name).Where(w => w.Length > 3)); var own = new List<string>(); foreach (var (w, m) in marks) if (name.Contains(w)) own.AddRange(m.Split(' ').Where(x => x.Length > 0));
            var rest = new List<(int rank, int type)>(); foreach (var d in objects) { if (!d.IsEnemy || d.Texture == null || known.Contains(d.Type)) continue; int rank = Note.Of(d.Id)?.Rank ?? 5000; if (realm ? rank < 200 : own.Any(m => d.Id.StartsWith(m + " ", StringComparison.OrdinalIgnoreCase)) || words.Count > 0 && ShotStyle.Words(d.Id).Any(w => words.Contains(w) || words.Contains(w + "s"))) rest.Add((rank, d.Type)); }
            rest.Sort(); return rest.Take(realm ? 200 : 60).Select(r => r.type).ToList();
        }
        private void LoadMet() { try { if (File.Exists(MetFile)) foreach (string line in File.ReadAllLines(MetFile)) { int k = line.IndexOf('\t'); if (k > 0) met[line.Substring(0, k)] = line.Substring(k + 1).Split(',').Select(x => int.TryParse(x, out int t) ? t : 0).Where(t => t > 0).ToList(); } } catch (IOException) { } }
        private void SaveMet() { string text = string.Join("\n", met.Where(m => m.Value.Count > 0).Select(m => m.Key + "\t" + string.Join(",", m.Value))), file = MetFile; System.Threading.Tasks.Task.Run(() => { try { Directory.CreateDirectory(Path.GetDirectoryName(file)); File.WriteAllText(file, text); } catch (IOException) { } catch (UnauthorizedAccessException) { } }); }
    }
}
