using System;
using System.Collections.Generic;
using RotfReborn.Magic;

namespace RotfReborn.World3D
{
    /// <summary>What a tile is made of, by Ground3D.shader's numbers; 0 is no tile.</summary>
    public enum Soil : byte { None = 0, Grass = 1, Sand = 2, Snow = 3, Earth = 4, Rock = 5, Ice = 6, Water = 7, Lava = 8, Tile = 9, Wood = 10, Cloth = 11, Goo = 12, Strange = 13 }

    /// <summary>Sorts the game's 2,300 tiles by name and, where that says nothing, by colour. No Unity in it, so tests can run over all of them.</summary>
    public static class GroundStyle
    {
        // The first group with a word in the name wins.
        private static readonly (Soil soil, string words)[] groups =
        {
            (Soil.Lava, "lava magma molten"), (Soil.Goo, "venom goop sludge honey miasma evil poison acid slime mud quicksand tar blood liquid goo"),
            (Soil.Water, "water waters ocean oceanfloor whirlpool river pool surf sea lake ghostwater wt onsen"),
            (Soil.Cloth, "rug carpet tatami cloth"), (Soil.Wood, "wood wooden plank planks engawa deck log"),
            (Soil.Tile, "tile tiles floor stair stairs pattern emblem brick bricks slab slabs sanctuary library castle temple machine lab factory square squares border corner edge arena circle checker checkered board quad marble gothic mid track road walk " +
                "walkway bridge metal steel treadmill panel gate door ruins tomb oryx landmark katalund untaris forax tarul zen inner top bottom left right center"),
            (Soil.Ice, "ice frozen icy glacier"), (Soil.Snow, "snow snowy snowplains frost frostwood winter"), (Soil.Sand, "sand sandy beach dune desert shore"), (Soil.Grass, "grass grassy forest forrest jungle moss mossy leaf leaves meadow woods garden hanami"),
            (Soil.Rock, "cemetery rock rocky stone mountain cliff cave gravel crystal cobble"), (Soil.Earth, "dirt earth soil ground dry path trail mush autumn"), (Soil.Strange, "void cosmic star space shadow ghost spectral alpha rainbow portal"),
        };
        private static readonly Dictionary<string, int> groupOf = new Dictionary<string, int>();
        static GroundStyle() { for (int i = 0; i < groups.Length; i++) foreach (string w in groups[i].words.Split(' ')) if (!groupOf.ContainsKey(w)) groupOf[w] = i; }

        /// <summary>moves: it has an Animate. rgb: the picture's average colour. speckled: how much neighbouring pixels differ, 0 to 1.</summary>
        public static Soil Of(string id, bool moves, bool sinks, int rgb)
        {
            int best = int.MaxValue; foreach (string w in ShotStyle.Words(id)) if (groupOf.TryGetValue(w, out int g) && g < best) best = g;
            if (best < int.MaxValue)
            {
                var s = groups[best].soil; if ((s == Soil.Water || s == Soil.Goo || s == Soil.Lava) && !moves && !sinks && (id.IndexOf("floor", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("tile", StringComparison.OrdinalIgnoreCase) >= 0)) return Soil.Tile;
                return s;
            }
            int r = rgb >> 16 & 255, gr = rgb >> 8 & 255, b = rgb & 255, hi = Math.Max(r, Math.Max(gr, b)), lo = Math.Min(r, Math.Min(gr, b));
            if (moves && b >= r && b > 60) return Soil.Water; if (gr > r * 1.1 && gr > b * 1.25) return Soil.Grass; if (lo > 190 && hi - lo < 30) return Soil.Snow; return Soil.Tile;
        }
        /// <summary>Laid by hands: its lines stay straight.</summary>
        public static bool Built(Soil s) => s == Soil.Tile || s == Soil.Wood || s == Soil.Cloth || s == Soil.Strange;
        public static bool Liquid(Soil s) => s == Soil.Water || s == Soil.Lava || s == Soil.Goo;
    }
}
