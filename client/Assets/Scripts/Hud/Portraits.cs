using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>Pictures of the 3D figures (World3D.Figures) for the interface: who somebody is by type, a class, a skin, an enemy or a pet. Until one is taken the callers show the carved relief of the old picture.</summary>
    internal static class Portraits
    {
        private static readonly Dictionary<int, float> asked = new Dictionary<int, float>(); private static Dictionary<(string, int), int> looks; private static Dictionary<int, SkinDef> skins; private static readonly Dictionary<ObjectDef, int> within = new Dictionary<ObjectDef, int>();
        private static bool Know()
        {
            if (looks != null) return true; var d = GameApp.Context.Get<IGameData>(); if (d == null || !d.Ready) return false; looks = new Dictionary<(string, int), int>(); skins = new Dictionary<int, SkinDef>();
            foreach (var c in d.Classes) { var t = c.Texture?.Pick(0); if (t?.Sheet != null) looks[(t.Sheet, t.Index)] = c.Type; } foreach (var s in d.Skins) { skins[s.Type] = s; if (s.Sheet != null && !looks.ContainsKey((s.Sheet, s.SheetIndex))) looks[(s.Sheet, s.SheetIndex)] = s.Type; } return true;
        }
        /// <summary>The type whose figure shows an entity: a player's skin where it may be worn.</summary>
        public static int TypeOf(Entity e) { if (e.IsPlayer && Know()) { int skin = e.Int(StatType.Texture); if (skin != 0 && skins.TryGetValue(skin, out var s) && s.Sheet != null && (s.MultiClass || s.ClassType == e.Type)) return skin; } return e.Type; }

        /// <summary>size: units. Large ones show more than head and shoulders.</summary>
        public static bool Draw(int type, float cx, float cy, float size, Color? tint = null, Look look = Look.Normal, bool sinks = true)
        {
            if (!Ui.Modern || !Ui.Repaint || type <= 0) return false; bool bust = size < 56; float px = size * Ui.Scale; var t = World3D.Figures.Portrait(type, !bust ? px > 230 ? 512 : 384 : px > 90 ? 192 : 96, bust);
            if (t == null)
            {
                // not taken yet: a neutral shape. Whoever has no figure at all shows the old picture's relief after a while
                if (!asked.TryGetValue(type, out float since)) asked[type] = since = Time.realtimeSinceStartup; if (Time.realtimeSinceStartup - since > 12) return false; Ui.Glyph("person", cx, cy + size * .04f, size * .82f, 0x5C6779, .75f, false); return true;
            } if (look == Look.Dim) tint = (tint ?? Color.white) * new Color(.4f, .4f, .4f); Ui.Tex(new Rect(cx - size / 2, cy - size / 2, size, size), t, bust ? new Rect(0, 0, 1, 1) : new Rect(.19f, .36f, .62f, .62f), tint, sinks); return true; // the large ones from the knees up
        }
        /// <summary>A whole figure, large, for the menus' stage while the living one is made.</summary>
        public static Texture Whole(int type) => World3D.Figures.Portrait(type, 1024, false);

        private static int ahead, aheadAt; private static readonly int[] aheadSizes = { 192, 384, 96 };
        /// <summary>At the title: every class's pictures, so that they are there when the pages open.</summary>
        public static void Ahead()
        {
            if (!Know() || Time.frameCount < aheadAt) return; aheadAt = Time.frameCount + 3; var all = GameApp.Context.Get<IGameData>().Classes; if (ahead >= all.Count * aheadSizes.Length) return; int at = ahead++; int size = aheadSizes[at / all.Count]; World3D.Figures.Portrait(all[at % all.Count].Type, size, size != 384);
        }
        /// <summary>By the sheet and cell of a character, as the menus know them.</summary>
        public static bool Draw(string sheet, int index, float cx, float cy, float size, Color? tint = null) => sheet != null && Know() && looks.TryGetValue((sheet, index), out int type) && Draw(type, cx, cy, size, tint);

        /// <summary>An item that unlocks a skin shows who wears it.</summary>
        public static bool Item(ObjectDef d, float cx, float cy, float size, Color? tint, Look look)
        {
            if (d.SlotType != 10) return false; if (!within.TryGetValue(d, out int type)) { type = 0; if (d.Xml != null && Know()) foreach (var a in d.Xml.Elements("Activate")) if (a.Value == "UnlockSkin") { type = Data.Xml.ToInt(a.Attribute("skinType")?.Value); if (!skins.ContainsKey(type)) type = 0; } if (looks == null) return false; within[d] = type; }
            return type != 0 && Draw(type, cx, cy, size, tint, look);
        }
    }
}
