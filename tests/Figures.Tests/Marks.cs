using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using RotfReborn; using RotfReborn.Data; using RotfReborn.World3D;

/// <summary>Everybody who models marks his work with a name. Two marks for one name: chance decides which is seen. A name nobody bears: it is never seen.</summary>
static class Marks
{
    public static int Run(Library lib)
    {
        var at = new Dictionary<string, List<string>>(); var strange = new List<string>(); int all = 0;
        foreach (var m in typeof(Sculptor).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)) foreach (var a in m.GetCustomAttributes(false))
        {
            string kind = a.GetType().Name; if (!new[] { "RelicAttribute", "WornAttribute", "ArmourAttribute", "PlatesAttribute", "CreatureAttribute", "ShotAttribute" }.Contains(kind)) continue; kind = kind.Replace("Attribute", "");
            object Of(params string[] names) { foreach (string n in names) { var f = a.GetType().GetField(n); if (f != null) return f.GetValue(a); } return null; }
            string name = (string)Of("Name", "Shooter", "By"); if (name == null) { Console.WriteLine($"FAIL {kind}: its name cannot be read"); return 1; } var parts = ((Of("Forms", "Shots") as System.Collections.IEnumerable) ?? new object[0]).Cast<object>().Select(o => "#" + o).DefaultIfEmpty("").ToList();
            foreach (string part in parts) { string key = kind + " " + name + part; all++; if (!at.TryGetValue(key, out var l)) at[key] = l = new List<string>(); l.Add(m.Name); }
            if (!lib.ObjectsById.ContainsKey(name)) strange.Add($"{kind} {name} ({m.Name})");
        }
        var twice = at.Where(p => p.Value.Count > 1).OrderBy(p => p.Key).ToList(); foreach (var (key, l) in twice.Take(60)) Console.WriteLine($"FAIL {key} is made {l.Count} times: {string.Join(", ", l)}"); foreach (string t in strange.Distinct().OrderBy(t => t).Take(40)) Console.WriteLine("NOBODY'S " + t);
        Console.WriteLine($"{(twice.Count == 0 ? "PASS" : "FAIL")}  {all} marks, {twice.Count} made twice, {strange.Distinct().Count()} with a name nobody bears"); return twice.Count == 0 ? 0 : 1;
    }
}
