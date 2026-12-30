using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What a shooter is about: its shots are made of that.</summary>
    public enum Theme : byte { Arcane, Fire, Lava, Ice, Lightning, Poison, Plant, Flower, Water, Blood, Flesh, Holy, Dark, Ghost, Cosmic, Crystal, Steel, Bone, Stone, Sand, Energy, Machine, Music, Candy, Festive, Web, Insect, Wind, Gold, Beast, Dragon, Rune, Eye }
    /// <summary>Small things a shot sheds, that circle it or that fly from where it hits. Up to Mist they are light and vapour, from Petal on small solid bodies.</summary>
    public enum Bit : byte { None, Spark, Ember, Smoke, Flake, Drop, Splinter, Glow, Mist, Petal, Leaf, Feather, Note, Bubble, Bone, Coin, Star, Rune, Bat, Skull, Heart, Card, Gear, Scale, Rock, Candy, Web, Eye, Moth, Crystal, Thorn, Tooth, Ring, Snowball, Scrap, Egg, Key, Page, Droplet, Flame, Claw }

    /// <summary>Things thrown off: how many a second behind a shot, or how many at once where it hits; size in tiles, life in seconds, force, rise and pull (falling) in tiles and seconds.</summary>
    public struct Shed { public Bit What; public int Rgb; public float Many, Size, Life, Force, Rise, Pull; }
    /// <summary>Things that circle a shot. Away: how far, in lengths of the shot; Speed: turns a second; Flat: level, as moons do, else round its way.</summary>
    public struct Swarm { public Bit What; public int Rgb, Many; public float Away, Speed, Size; public bool Flat; }

    /// <summary>
    /// How one shooter's shot looks in the 3D world: a solid body, how it flies, how much energy glows round it, what it sheds, what circles it, what its end looks like. The rules make one for every weapon, ability and enemy from what it is;
    /// a method marked with Shot changes it for one that deserves its own. Looks only: size of the hit, speed and way stay the game's.
    /// </summary>
    public sealed class ShotDesign
    {
        // what is known
        public string From = "", Shot = "", Told = ""; /* the shooter, the projectile, the shooter's description */ public bool Enemy; public int Slot, Seed, Pick; public ShotStyle Style; public Flat Picture; public float Forward; /* the way it flies in its picture */
        /// <summary>The picture's strong colour, its second and its darkest.</summary>
        public int Rgb, Rgb2, Deep;
        // the body
        /// <summary>Builds the body: about 1 long, round 0, flying toward +y (Straight), lying in x and y (Disc), or upright and looking toward -z (Tumble, Stand). Null: the theme's own.</summary>
        internal Sculptor.Making Body; public Theme Theme; public Form Form; public Flight How; /// <summary>Of its picture's size.</summary>
        public float Size = 1; /// <summary>Turns a second, 0: as it is usual for how it flies.</summary>
        public float Spin; /// <summary>How much of the old energy shape burns round the body, 0 to 1, and how bright its light is.</summary>
        public float Head = 0.30f, Light = 1; /// <summary>The ribbon of light behind it, 0 to 1.</summary>
        public float Ribbon = 0.7f;
        public readonly List<Shed> Trail = new List<Shed>(), Hit = new List<Shed>(); public readonly List<Swarm> Round = new List<Swarm>(); /// <summary>A ring that runs over the ground where it hits, in tiles; how bright the burst is.</summary>
        public float Wave, Burst = 0.7f;
        public ShotDesign Trails(Bit what, int rgb, float many = 14, float size = 0.10f, float life = 0.6f, float force = 0.4f, float rise = 0.3f, float pull = 0) { Trail.Add(new Shed { What = what, Rgb = rgb, Many = many, Size = size, Life = life, Force = force, Rise = rise, Pull = pull }); return this; }
        public ShotDesign Hits(Bit what, int rgb, float many = 8, float size = 0.12f, float life = 0.7f, float force = 2.4f, float rise = 1.6f, float pull = 5) { Hit.Add(new Shed { What = what, Rgb = rgb, Many = many, Size = size, Life = life, Force = force, Rise = rise, Pull = pull }); return this; }
        public ShotDesign Circles(Bit what, int rgb, int many = 3, float away = 0.6f, float speed = 1.2f, float size = 0.10f, bool flat = false) { Round.Add(new Swarm { What = what, Rgb = rgb, Many = many, Away = away, Speed = speed, Size = size, Flat = flat }); return this; }
        /// <summary>Starts anew: no trail, nothing circling, no pieces at its end.</summary>
        public ShotDesign Bare() { Trail.Clear(); Hit.Clear(); Round.Clear(); return this; }
        /// <summary>Whether the shooter or the shot has one of these words in its name.</summary>
        public bool Is(params string[] any) { words = words ?? new HashSet<string>(ShotStyle.Words(From + " " + Shot)); foreach (string w in any) if (words.Contains(w)) return true; return false; } private HashSet<string> words;
    }

    /// <summary>A shot of its own: static void X(ShotDesign d), called after the rules have filled d in. shooter: the exact id of the weapon, ability or enemy; shots: only for these of its projectiles (their ids), none: for all.</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] internal sealed class ShotAttribute : Attribute { public readonly string Shooter; public readonly string[] Shots; public ShotAttribute(string shooter, params string[] shots) { Shooter = shooter; Shots = shots; } }

    /// <summary>The rules: what a shooter is about, and what follows from it for its shots.</summary>
    public static class ShotRules
    {
        private static readonly (Theme theme, string words)[] themes =
        {
            (Theme.Lava, "lava magma molten volcano volcanic eruption caldera scorchium forge basalt obsidian"), (Theme.Fire, "fire flame flames flaming fiery burning blaze blazing inferno infernal ember phoenix hellfire pyre scorch scorching solar sun sunlight incinerator ash fireball torch burn burns heat"),
            (Theme.Ice, "ice icy frost frozen snow snowy freeze freezing glacial glacier winter cold blizzard yeti arctic frostbite permafrost chill icicle"), (Theme.Lightning, "lightning thunder thunderous storm electric electricity tesla volt spark sparks shock static xolotl stormy"),
            (Theme.Poison, "poison poisonous acid acidic toxic toxin venom venomous virulent plague sludge sewer slime goo swamp corrosive forax disease vile chemical"), (Theme.Flower, "flower flowers bloom blossom petal petals rose lotus garden bergenia hollyhock sakura cherry botany spring tulip orchid horticultural honey bee"),
            (Theme.Plant, "plant forest vine vines thorn thorns leaf leaves root roots nature natural wood wooden tree trees woodland thicket grove fungus mushroom mushrooms spore spores druid ent moss jungle verdant nymph"), (Theme.Water, "water sea ocean oceanic tidal tide aqua aquatic coral reef wave waves kraken deep fish fishman mermaid pearl slurp slurpian cnidarian bubble rain river harbor"),
            (Theme.Blood, "blood bloody vampire vampiric crimson gore heart hemorrhage sanguine ruthven leech bloodthirsty bleeding"), (Theme.Flesh, "flesh rotting rotten zombie tentacle tongue parasite brain meat horror horrific creation mutant aberrant"),
            (Theme.Holy, "holy divine angel angelic heaven heavenly sacred saint blessed blessing celestial archbishop radiant light halo priest prayer gods paladin virtue luminous illumination"), (Theme.Ghost, "ghost ghostly spirit spectral spectre phantom haunted soul souls banshee wraith poltergeist apparition skuld ethereal lost"),
            (Theme.Cosmic, "star stars starlight cosmic galaxy void comet meteor moon lunar astral space nebula eclipse constellation planar dimension planewalker starbuster"), (Theme.Dark, "dark darkness shadow shadows black night nightmare doom demon demonic abyss abyssal evil curse cursed corruption corrupted malus death unholy sin wicked necromancer cult cultist hell"),
            (Theme.Crystal, "crystal crystalline quartz prism prismatic gem gems diamond amethyst ruby sapphire emerald topaz glass shard kunoichi luminous jewel"), (Theme.Bone, "bone bones skeleton skeletal skull skulls undead lich crypt grave gravedigger ribs fossil ossuary"),
            (Theme.Stone, "stone rock rocks boulder granite golem marble colossus statue mountain earth earthen petrified gargoyle quake"), (Theme.Sand, "sand desert dune sandstone pharaoh egypt egyptian mummy tomb sphinx geb bes nut pyramid scarab scorpion sarcophagus"),
            (Theme.Machine, "machine mechanical robot gear gears clockwork engine steam bot cannon rocket drone automaton construct tinkerer factory cyborg"), (Theme.Energy, "energy alien plasma laser photon neon cyber beam malogia katalund untaris commander ufo neutron radiation reactor electro"),
            (Theme.Music, "music musical song harp lute guitar drum bard note notes melody sonic sound bell carol carols symphony"), (Theme.Candy, "candy sweet sweets cake chocolate gumball lollipop sugar gingerbread cookie cupcake dessert peppermint"), (Theme.Festive, "oryxmas christmas santa reindeer gift gifts present easter bunny egg eggs party confetti valentine halloween pumpkin turkey thanksgiving patrick festive jester clown"),
            (Theme.Web, "spider spiders web webs arachnid arachna silk tarantula cocoon"), (Theme.Insect, "insect beetle ant ants swarm hornet wasp moth butterfly fly flies locust larva hive mantis stinger bug"), (Theme.Wind, "wind feather feathers wing wings bird eagle roc griffon harpy sky air hawk raven owl gust tornado breeze djinn genie"),
            (Theme.Gold, "gold golden treasure coin coins rich greed pirate loot king crown royal treasurer gemsbok midas booty plunder"), (Theme.Dragon, "dragon dragons drake wyvern draconic wyrm wyrmling serpent hydra dragonscale basilisk leviathan lizard snake snakes medusa gorgon cobra python viper stheno naga"), (Theme.Beast, "beast wolf bear tiger lion claw claws fang fangs hunter wild savage minotaur ogre werewolf boar rat bat shark predator"),
            (Theme.Rune, "rune runes runic ancient book tome scroll glyph inscription ritual scholar library archmage script lore"), (Theme.Eye, "eye eyes beholder gaze watcher sight vision seer glare"), (Theme.Steel, "sword steel iron blade metal knight warrior soldier silver weapon forged armor shield edge"),
        };
        private static readonly Dictionary<string, Theme> themeOf = Table(); private static Dictionary<string, Theme> Table() { var d = new Dictionary<string, Theme>(); foreach (var (t, words) in themes) foreach (string w in words.Split(' ')) if (!d.ContainsKey(w)) d[w] = t; return d; }

        /// <summary>The theme most is said about: the shooter's name counts most, then the shot's, then what is told of the shooter; where nothing is said, its element.</summary>
        public static Theme ThemeOf(string from, string shot, string told, ShotStyle style)
        {
            var sum = new float[Enum.GetValues(typeof(Theme)).Length]; void Count(string s, float w) { foreach (string x in ShotStyle.Words(s)) if (themeOf.TryGetValue(x, out var t)) sum[(int)t] += t == Theme.Steel ? w * 0.35f : w; } Count(from, 3.2f); Count(shot, 2.6f); Count(told, 0.8f); int best = 0; for (int i = 1; i < sum.Length; i++) if (sum[i] > sum[best]) best = i; if (sum[best] > 0.7f) return (Theme)best;
            switch (style.Element) { case Element.Fire: return Theme.Fire; case Element.Ice: return Theme.Ice; case Element.Lightning: return Theme.Lightning; case Element.Nature: return Theme.Poison; case Element.Water: return Theme.Water; case Element.Holy: return Theme.Holy; case Element.Dark: return Theme.Dark; case Element.Blood: return Theme.Blood; case Element.Energy: return Theme.Energy; case Element.Steel: return Theme.Steel; default: return Theme.Arcane; }
        }

        public static ShotDesign Of(string from, string shot, string told, bool enemy, int slot, int seed, int pick, ShotStyle style, Flat picture, float forward)
        {
            var d = new ShotDesign { From = from ?? "", Shot = shot ?? "", Told = told ?? "", Enemy = enemy, Slot = slot, Seed = seed, Pick = pick, Style = style, Picture = picture, Forward = forward, Form = style.Form, Rgb = style.Rgb }; Colours(d); d.Theme = ThemeOf(d.From, d.Shot, d.Told, style);
            d.How = style.Form == Form.Star || style.Form == Form.Slash || style.Form == Form.Wave ? Flight.Disc : style.Form == Form.Orb ? Flight.Tumble : Flight.Straight; if (style.Form == Form.Slash || style.Form == Form.Wave) d.Spin = -1; /* stays with its way */ Habits(d); Sculptor.Designed(d); Plain(d); return d;
        }
        /// <summary>Whatever its design, a shot must be seen, and seen to fly: some of its colour always burns round it and trails behind it, an enemy's more, and it is about as large as what it hits.</summary>
        private static void Plain(ShotDesign d) { d.Head = Math.Max(d.Head, d.Enemy ? 0.28f : 0.14f); d.Ribbon = Math.Max(d.Ribbon, d.Enemy ? 0.55f : 0.42f); d.Light = Math.Max(d.Light, 0.45f); d.Size = Mathf.Clamp(d.Size, 0.75f, 1.35f); }
        private static void Colours(ShotDesign d)
        {
            var g = d.Picture.Px.Where(c => c.a > 90).GroupBy(c => c.r << 16 | c.g << 8 | c.b).OrderByDescending(q => q.Count()).ThenBy(q => q.Key).Select(q => q.Key).ToList(); if (g.Count == 0) { d.Rgb2 = d.Rgb; d.Deep = 0x202028; return; } float L(int c) => ((c >> 16 & 255) * 0.3f + (c >> 8 & 255) * 0.59f + (c & 255) * 0.11f) / 255; int Off(int a, int b) => Math.Abs((a >> 16 & 255) - (b >> 16 & 255)) + Math.Abs((a >> 8 & 255) - (b >> 8 & 255)) + Math.Abs((a & 255) - (b & 255));
            d.Rgb2 = g.OrderByDescending(c => Math.Min(260, Off(c, d.Rgb)) + 120 * L(c)).First(); d.Deep = g.OrderBy(L).First();
        }
        /// <summary>What each theme sheds, keeps round itself and leaves behind.</summary>
        private static void Habits(ShotDesign d)
        {
            int c = d.Rgb, e = d.Rgb2; var r = new System.Random(d.Seed * 31 + d.Shot.Length * 7 + d.Pick); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); bool some = r.Next(3) == 0, orb = d.Form == Form.Orb || d.Form == Form.Star;
            switch (d.Theme)
            {
                case Theme.Fire: d.Trails(Bit.Ember, c, 22, 0.06f, 0.6f, 0.5f, 1.1f).Trails(Bit.Smoke, 0x2A2420, 5, 0.22f, 0.8f, 0.2f, 0.9f).Hits(Bit.Ember, c, 14, 0.07f, 0.8f, 3, 2.4f, 5).Hits(Bit.Flame, c, 4, 0.22f, 0.4f, 1.4f, 1.2f, 0); d.Light = 1.3f; break;
                case Theme.Lava: d.Trails(Bit.Droplet, 0xFF7A18, 9, 0.07f, 0.7f, 0.4f, 0.4f, 6).Trails(Bit.Smoke, 0x2A2220, 5, 0.2f, 0.9f, 0.2f, 0.8f).Hits(Bit.Rock, 0x3A2A28, 6, 0.12f, 0.9f, 2.8f, 3, 9).Hits(Bit.Droplet, 0xFF7A18, 9, 0.09f, 0.8f, 2.4f, 2.6f, 8); d.Wave = 0.8f; break;
                case Theme.Ice: d.Trails(Bit.Flake, 0xE8F6FF, 12, 0.09f, 0.8f, 0.4f, 0, 0.8f).Trails(Bit.Mist, 0xC8E8FF, 5, 0.2f, 0.7f, 0.2f, 0.1f).Hits(Bit.Crystal, c, 8, 0.13f, 0.9f, 2.6f, 2.2f, 7).Hits(Bit.Flake, 0xFFFFFF, 8, 0.10f, 0.9f, 1.6f, 1, 1.5f); break;
                case Theme.Lightning: d.Trails(Bit.Spark, 0xF0F8FF, 26, 0.05f, 0.16f, 3.4f, 0.5f).Hits(Bit.Spark, c, 20, 0.07f, 0.3f, 6, 2, 3); d.Light = 1.5f; d.Head = 0.55f; break;
                case Theme.Poison: d.Trails(Bit.Bubble, c, 9, 0.08f, 0.7f, 0.3f, 0.7f).Trails(Bit.Droplet, c, 6, 0.06f, 0.6f, 0.3f, 0, 5).Hits(Bit.Droplet, c, 10, 0.09f, 0.7f, 2.4f, 2.2f, 7).Hits(Bit.Bubble, e, 5, 0.12f, 1, 0.9f, 1, 0); break;
                case Theme.Plant: d.Trails(Bit.Leaf, 0x5AA838, 9, 0.12f, 0.9f, 0.5f, 0.2f, 1.2f).Hits(Bit.Leaf, 0x4C9A30, 9, 0.14f, 1.1f, 2, 1.8f, 2.4f).Hits(Bit.Thorn, 0x6A4A28, 5, 0.11f, 0.7f, 3, 1.6f, 6); break;
                case Theme.Flower: d.Trails(Bit.Petal, c, 12, 0.10f, 1.0f, 0.5f, 0.2f, 0.9f).Hits(Bit.Petal, c, 14, 0.12f, 1.3f, 1.9f, 1.8f, 1.8f).Hits(Bit.Petal, e, 6, 0.10f, 1.2f, 1.4f, 2, 1.6f); break;
                case Theme.Water: d.Trails(Bit.Droplet, c, 12, 0.06f, 0.6f, 0.5f, 0.6f, 5).Trails(Bit.Bubble, 0xD8F4FF, 4, 0.07f, 0.8f, 0.3f, 0.5f).Hits(Bit.Droplet, c, 14, 0.09f, 0.7f, 2.4f, 2.8f, 8); d.Wave = 0.7f; break;
                case Theme.Blood: d.Trails(Bit.Droplet, 0xB01020, 10, 0.06f, 0.6f, 0.3f, 0.2f, 6).Hits(Bit.Droplet, 0xB01020, 14, 0.09f, 0.7f, 2.6f, 2.2f, 8); if (some) d.Circles(Bit.Heart, 0xD01828, 2, 0.7f, 1.4f, 0.10f); break;
                case Theme.Flesh: d.Trails(Bit.Droplet, c, 8, 0.07f, 0.6f, 0.3f, 0.2f, 6).Hits(Bit.Droplet, c, 9, 0.10f, 0.7f, 2, 2, 8).Hits(Bit.Tooth, 0xE8E0C8, 4, 0.10f, 0.8f, 2.2f, 2.4f, 8); break;
                case Theme.Holy: d.Trails(Bit.Star, 0xFFF0B0, 8, 0.07f, 0.7f, 0.3f, 0.5f).Trails(Bit.Glow, c, 6, 0.08f, 0.5f, 0.2f, 0.4f).Hits(Bit.Feather, 0xFFFFFF, 5, 0.16f, 1.3f, 1.2f, 1.6f, 1.2f).Hits(Bit.Star, 0xFFF0B0, 8, 0.09f, 0.7f, 2.4f, 1.6f, 2); if (orb) d.Circles(Bit.Ring, 0xFFE8A0, 1, 0.0f, 0.6f, 0.62f, true); d.Light = 1.3f; break;
                case Theme.Dark: d.Trails(Bit.Smoke, 0x1A1022, 9, 0.18f, 0.7f, 0.3f, 0.4f).Trails(Bit.Glow, c, 5, 0.07f, 0.5f, 0.3f, 0.2f).Hits(Bit.Smoke, 0x140C1C, 6, 0.35f, 0.9f, 1.2f, 0.8f, 0).Hits(Bit.Bat, 0x1A1022, some ? 5 : 2, 0.20f, 1.1f, 2, 2.2f, -0.5f); break;
                case Theme.Ghost: d.Trails(Bit.Mist, c, 10, 0.18f, 0.8f, 0.2f, 0.3f).Hits(Bit.Mist, c, 7, 0.32f, 1, 1, 0.9f, 0).Hits(Bit.Skull, c, some ? 2 : 1, 0.20f, 0.9f, 0.8f, 1.8f, -0.6f); d.Head = 0.45f; break;
                case Theme.Cosmic: d.Trails(Bit.Star, 0xFFFFFF, 10, 0.06f, 0.8f, 0.3f, 0).Trails(Bit.Mist, 0x5A30C0, 4, 0.2f, 0.7f, 0.2f, 0).Hits(Bit.Star, c, 12, 0.09f, 0.9f, 2.6f, 1, 0); if (orb) d.Circles(Bit.Rock, 0xA8A8C0, 2, 0.75f, 0.9f, 0.09f, true); break;
                case Theme.Crystal: d.Trails(Bit.Crystal, c, 7, 0.07f, 0.6f, 0.4f, 0.1f, 2).Trails(Bit.Spark, 0xFFFFFF, 8, 0.04f, 0.4f, 0.3f, 0.2f).Hits(Bit.Crystal, c, 11, 0.12f, 0.9f, 3, 2, 7).Hits(Bit.Crystal, e, 5, 0.09f, 0.9f, 2.4f, 2.4f, 7); if (some) d.Circles(Bit.Crystal, e, 3, 0.65f, 1.1f, 0.10f); break;
                case Theme.Bone: d.Trails(Bit.Mist, 0xC8C0A8, 5, 0.14f, 0.6f, 0.2f, 0.1f).Hits(Bit.Bone, 0xE8DCC0, 7, 0.15f, 0.9f, 2.6f, 2.4f, 8).Hits(Bit.Tooth, 0xF0E8D0, 4, 0.09f, 0.8f, 2.8f, 2, 8); break;
                case Theme.Stone: d.Trails(Bit.Mist, 0x8A8278, 6, 0.16f, 0.6f, 0.2f, 0.1f).Hits(Bit.Rock, d.Deep, 9, 0.13f, 0.9f, 2.6f, 2.8f, 9).Hits(Bit.Mist, 0x8A8278, 5, 0.3f, 0.8f, 1, 0.5f, 0); d.Wave = 0.7f; break;
                case Theme.Sand: d.Trails(Bit.Mist, 0xD8B878, 9, 0.16f, 0.6f, 0.4f, 0.1f).Hits(Bit.Mist, 0xD8B878, 7, 0.3f, 0.8f, 1.6f, 0.7f, 0).Hits(Bit.Rock, 0xC8A060, 5, 0.09f, 0.8f, 2.4f, 2, 8); if (some) d.Circles(Bit.Scale, 0x38B0A8, 2, 0.6f, 1.2f, 0.10f); break;
                case Theme.Energy: d.Trails(Bit.Glow, c, 12, 0.07f, 0.35f, 0.2f, 0).Hits(Bit.Spark, c, 14, 0.06f, 0.35f, 4.6f, 1.2f, 2); d.Circles(Bit.Ring, c, 1, 0, 1.6f, 0.55f); d.Head = 0.5f; break;
                case Theme.Machine: d.Trails(Bit.Smoke, 0x3A3A3E, 8, 0.15f, 0.7f, 0.2f, 0.5f).Trails(Bit.Ember, 0xFFB040, 9, 0.05f, 0.3f, 0.6f, 0.2f).Hits(Bit.Gear, 0xB08848, 4, 0.14f, 0.9f, 2.6f, 2.6f, 8).Hits(Bit.Scrap, 0x80848C, 7, 0.10f, 0.8f, 3, 2.2f, 8); break;
                case Theme.Music: d.Trails(Bit.Note, c, 6, 0.16f, 0.9f, 0.4f, 0.7f).Hits(Bit.Note, c, 6, 0.20f, 1.1f, 1.6f, 1.8f, 0.6f); d.Wave = 0.9f; if (some) d.Circles(Bit.Note, e, 2, 0.8f, 0.8f, 0.16f); break;
                case Theme.Candy: d.Trails(Bit.Candy, c, 6, 0.09f, 0.8f, 0.4f, 0.4f, 3).Hits(Bit.Candy, c, 7, 0.12f, 1, 2.2f, 2.6f, 7).Hits(Bit.Candy, e, 5, 0.10f, 1, 2, 2.8f, 7); break;
                case Theme.Festive: d.Trails(Bit.Page, c, 7, 0.06f, 0.8f, 0.6f, 0.5f, 1.4f).Trails(Bit.Page, e, 7, 0.06f, 0.8f, 0.6f, 0.5f, 1.4f).Hits(Bit.Page, c, 10, 0.07f, 1.2f, 2.2f, 2.6f, 3).Hits(Bit.Star, 0xFFE060, 5, 0.10f, 0.8f, 2, 2, 3); break;
                case Theme.Web: d.Trails(Bit.Web, 0xE8E8EE, 4, 0.16f, 0.7f, 0.2f, 0, 0.4f).Hits(Bit.Web, 0xF0F0F4, 4, 0.34f, 1.2f, 0.9f, 0.7f, 1).Hits(Bit.Droplet, c, 5, 0.07f, 0.6f, 2, 1.8f, 7); break;
                case Theme.Insect: d.Trails(Bit.Moth, d.Deep, 6, 0.10f, 0.7f, 0.8f, 0.4f).Hits(Bit.Moth, d.Deep, 7, 0.13f, 1.2f, 1.8f, 1.6f, -0.4f); d.Circles(Bit.Moth, d.Deep, 3, 0.6f, 1.7f, 0.11f); break;
                case Theme.Wind: d.Trails(Bit.Feather, e, 6, 0.15f, 1, 0.5f, 0.2f, 0.7f).Trails(Bit.Mist, 0xF0F4F8, 4, 0.15f, 0.5f, 0.3f, 0.1f).Hits(Bit.Feather, e, 9, 0.18f, 1.3f, 2, 1.6f, 1.6f); break;
                case Theme.Gold: d.Trails(Bit.Spark, 0xFFE060, 12, 0.05f, 0.5f, 0.3f, 0.4f).Trails(Bit.Coin, 0xFFC838, 3, 0.10f, 0.8f, 0.4f, 0.6f, 5).Hits(Bit.Coin, 0xFFC838, 9, 0.12f, 1, 2.2f, 3, 9); break;
                case Theme.Dragon: d.Trails(Bit.Ember, c, 12, 0.05f, 0.5f, 0.4f, 0.8f).Trails(Bit.Scale, e, 4, 0.09f, 0.7f, 0.4f, 0.1f, 3).Hits(Bit.Scale, e, 7, 0.12f, 0.9f, 2.6f, 2.2f, 7).Hits(Bit.Flame, c, 3, 0.24f, 0.4f, 1.2f, 1, 0); break;
                case Theme.Beast: d.Trails(Bit.Mist, d.Deep, 5, 0.12f, 0.5f, 0.2f, 0.1f).Hits(Bit.Claw, 0xF0E8D8, 3, 0.26f, 0.35f, 0.8f, 0.4f, 0).Hits(Bit.Droplet, 0xA01018, 7, 0.07f, 0.6f, 2.4f, 1.8f, 8); break;
                case Theme.Rune: d.Trails(Bit.Rune, c, 5, 0.13f, 0.8f, 0.2f, 0.3f).Hits(Bit.Rune, c, 6, 0.18f, 1, 1.4f, 1.2f, 0); d.Circles(Bit.Rune, c, 3, 0.7f, 0.7f, 0.13f); break;
                case Theme.Eye: d.Trails(Bit.Droplet, c, 7, 0.06f, 0.6f, 0.3f, 0.1f, 4).Hits(Bit.Eye, c, 3, 0.15f, 0.9f, 1.8f, 2.4f, 7).Hits(Bit.Droplet, c, 7, 0.08f, 0.6f, 2, 1.8f, 7); if (some) d.Circles(Bit.Eye, c, 2, 0.7f, 0.8f, 0.13f); break;
                case Theme.Steel: d.Trails(Bit.Spark, 0xFFE8C0, 7, 0.04f, 0.25f, 0.6f, 0.3f, 3).Hits(Bit.Spark, 0xFFD9A0, 12, 0.05f, 0.35f, 4, 2, 6).Hits(Bit.Scrap, 0xC0C8D4, some ? 5 : 2, 0.09f, 0.7f, 2.8f, 2, 8); d.Light = 0.5f; d.Head = 0.20f; break;
                default: d.Trails(Bit.Spark, c, 14, 0.05f, 0.5f, 0.3f, 0.2f).Hits(Bit.Spark, c, 12, 0.07f, 0.5f, 3, 1.4f, 2); if (some) d.Circles(Bit.Glow, e, 3, 0.6f, 1.3f, 0.09f); else if (r.Next(2) == 0) d.Circles(Bit.Rune, c, 2, 0.65f, 0.9f, 0.11f); break;
            }
            for (int i = 0; i < d.Trail.Count; i++) { var s = d.Trail[i]; s.Many *= R(0.7f, 1.3f); s.Size *= R(0.85f, 1.2f); s.Life *= R(0.85f, 1.2f); d.Trail[i] = s; } for (int i = 0; i < d.Round.Count; i++) { var s = d.Round[i]; s.Speed *= R(0.7f, 1.3f) * (r.Next(2) == 0 ? 1 : -1); d.Round[i] = s; }
        }
    }

    public static partial class Sculptor
    {
        private static readonly Lazy<Dictionary<string, Action<ShotDesign>>> shots = new Lazy<Dictionary<string, Action<ShotDesign>>>(() => { var b = new Dictionary<string, Action<ShotDesign>>(); foreach (var m in typeof(Sculptor).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)) foreach (ShotAttribute a in m.GetCustomAttributes(typeof(ShotAttribute), false)) { var f = (Action<ShotDesign>)Delegate.CreateDelegate(typeof(Action<ShotDesign>), m); if (a.Shots.Length == 0) b[a.Shooter] = f; else foreach (string s in a.Shots) b[a.Shooter + "|" + s] = f; } return b; });
        /// <summary>At the start, on another thread: the list of designs and the words of the rules, which would else be put together when the first shot of a fight flies (25 ms).</summary>
        internal static void ReadyShots() => System.Threading.Tasks.Task.Run(() => { try { _ = shots.Value.Count; Own(""); /* and that of the models made by hand */ ShotRules.ThemeOf("", "", "", new ShotStyle()); } catch (Exception x) { Debug.LogException(x); } });
        /// <summary>Who has shots of his own.</summary>
        public static IEnumerable<string> OwnShots => shots.Value.Keys.Select(k => k.Split('|')[0]).Distinct();
        internal static void Designed(ShotDesign d) { if (shots.Value.TryGetValue(d.From + "|" + d.Shot, out var f) || shots.Value.TryGetValue(d.From, out f)) f(d); }
    }
}
