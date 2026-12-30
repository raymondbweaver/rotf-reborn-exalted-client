using System;
using System.Collections.Generic;
using System.Xml.Linq;
using RotfReborn.Data;

namespace RotfReborn.Combat
{
    /// <summary>SavedCharactersList.newUnlocks: does reaching this level open a class that was closed?</summary>
    public static class ClassUnlocks
    {
        public static bool Any(IEnumerable<ObjectDef> classes, Func<string, int> typeOf, XElement charList, int type, int level)
        {
            if (classes == null || charList == null) return false;
            var best = new Dictionary<int, int>();
            foreach (var c in charList.Descendants("ClassStats")) best[c.IntAttr("objectType")] = c.Int("BestLevel");
            int Best(int t) => best.TryGetValue(t, out int b) ? b : 0;
            foreach (var c in classes)
            {
                bool closed = false, others = true, byThis = false;
                foreach (var u in c.Xml.Elements("UnlockLevel"))
                {
                    int needs = typeOf(u.Value), at = u.IntAttr("level");
                    if (Best(needs) >= at) continue;
                    closed = true;
                    if (needs == type && at == level) byThis = true; else others = false;
                }
                if (closed && others && byThis) return true;
            }
            return false;
        }
    }
}
