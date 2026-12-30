using System;
using System.Collections.Generic;

namespace RotfReborn.Magic
{
    /// <summary>What a shot is made of. The numbers go to Magic.shader.</summary>
    public enum Element { Arcane = 0, Fire = 1, Ice = 2, Lightning = 3, Nature = 4, Water = 5, Holy = 6, Dark = 7, Blood = 8, Energy = 9, Steel = 10 }
    /// <summary>Its outline. Thing: an object (a rock, a card, a turkey) that keeps its picture and only gets a streak.</summary>
    public enum Form { Orb = 0, Bolt = 1, Shard = 2, Arrow = 3, Star = 4, Wave = 5, Slash = 6, Beam = 7, Thing = 8 }

    /// <summary>A picture's measures: the opaque part along and across the way it flies, in its pixels, and its colours.</summary>
    public struct SpriteStats
    {
        public float Length, Width, Fill; // Fill: how much of that box is opaque
        public int Rgb;                   // the strongest colour
        public float Saturation, Value;   // the picture's average
    }

    /// <summary>How one kind of projectile looks: worked out once from its name, its picture and who fires it. No Unity types, so tests can run over all of them.</summary>
    public sealed class ShotStyle
    {
        public Element Element; public Form Form; public int Rgb; public bool Prism; public float Length, Width; // the picture's, in its pixels

        // The first group with a word in the projectile's name wins; the order settles names such as "Dark Fire Slash".
        private static readonly (Element element, string words)[] elements =
        {
            (Element.Fire, "fire flame fireball flaming molten lava magma burn burning inferno ember meteor phoenix scorch hellfire blaze blazing pyre volcan volcano firebolt solar sunfire infernal dragonfire eruption torch candle brimstone pumpkin"),
            (Element.Ice, "ice icy icicle frost frosty frozen snow snowball snowflake freeze freezing blizzard glacier glacial cold winter yeti permafrost cryo chill"),
            (Element.Lightning, "lightning thunder electric electro shocking storm tesla zap spark volt static thunderbolt sonic lgod"),
            (Element.Nature, "poison acid toxic venom spore slime goo mossy moss leaf vine vines nature swamp stinger forest thorn root sting petal flower plague sludge sewer gas"),
            (Element.Water, "water bubble tidal aqua sea ocean ink coral kraken splash tentacle pearl seafoam"),
            (Element.Blood, "blood bloody vampire heart crimson gore sanguine"),
            (Element.Holy, "holy angel angelic divine heaven heavenly sacred saint blessed light archbishop celestial radiant halo sun luminous"),
            (Element.Dark, "dark darkness void shadow black corruption corrupted corrupt cultist ghost ghostly spectral death demon demonic nether malus abyss abyssal evil curse cursed soul doom nightmare wraith undead"),
            (Element.Energy, "laser alien plasma energy neo beam photon robot machine mecha commander malogia untaris forax katalund cyber gamma"),
        };
        private static readonly HashSet<string> slashes = Set("slash swipe sword blade dagger katana wakizashi stab scythe claw claws cut strike cleave glaive halberd axe sabre rapier cutlass slice edge knife");
        private static readonly HashSet<string> waves = Set("shockwave wave sonicwave crescent arc ripple boomerangwave");
        private static readonly HashSet<string> arrows = Set("arrow bow quiver dart");
        private static readonly HashSet<string> stars = Set("star spinner disk disc wheel spiral pinwheel ring");
        private static readonly HashSet<string> shards = Set("shard crystal spike icicle prism gem diamond splinter needle");
        private static readonly HashSet<string> things = Set("rock stone boulder bone spear stake hammer anchor turkey card book coin cannonball shield mushroom skull key egg cake candy pie drumstick present gift bomb " +
            "error text totem fist trident lance javelin wrench gear shuriken ninja brick barrel chair box chest hat fish shark duck pig cow cat dog bunny carrot apple cookie cupcake corn lollipop jelly toast pizza paper letter " +
            "note music guitar drum bell horn feather wing tooth teeth nail boot shoe glove sock plate dish spoon fork pan pot jar bottle flask block cube pillar log stick branch statue beer alphabet teeth stool");
        private static readonly HashSet<string> spells = Set("magic blast blaster missile spell beam burst wave spore"); // "Mushroom Magic" is magic
        // Words that lie about the picture: an "Error Orb" is no letter, a "Silver Shield" is a crescent of light, a "Fairy Spear" too. These are magic whatever else the name says...
        private static readonly HashSet<string> lies = Set("error shield fairy hunter storm breath tongue blot dust cloud sparkle cloak beam blaster lumiaire scepter bubble bubbles shockwave sonic malogia alien rainbow undefined big missiles impact");
        private static readonly HashSet<string> crescents = Set("shield fairy hunter storm breath tongue sonic malogia bomb big shockwave");
        // ...and these are things for certain, even among magic words
        private static readonly HashSet<string> solid = Set("alphabet turkey wine cards card literature carols notes junk toast runes gems egg fruitpocalypse cat gift hat kunai feather carrot coin cannonball unicorn");
        private static HashSet<string> Set(string words) => new HashSet<string>(words.Split(' '));
        private static readonly Dictionary<string, Element> elementOf = new Dictionary<string, Element>();
        static ShotStyle() { foreach (var (element, words) in elements) foreach (string w in words.Split(' ')) if (!elementOf.ContainsKey(w)) elementOf[w] = element; }

        // Items' SlotType: sword, dagger, katana, bow, wand and staff
        private const int Sword = 1, Dagger = 2, Bow = 3, Wand = 8, Staff = 17, Katana = 24;

        /// <summary>slot: of the weapons that fire it, 0 when only enemies or abilities do. manyPictures: it picks one of several at random (letters, fruit).</summary>
        public static ShotStyle Of(string id, SpriteStats s, int slot, bool manyPictures = false)
        {
            var words = Words(id); var style = new ShotStyle { Rgb = s.Rgb, Length = s.Length, Width = s.Width }; bool Any(HashSet<string> set) { foreach (string w in words) if (set.Contains(w)) return true; return false; }
            Element? named = null; int rank = int.MaxValue;
            foreach (string w in words) if (ElementOf(w, out var e)) { int r = Array.FindIndex(elements, x => x.element == e); if (r < rank) { rank = r; named = e; } }
            style.Prism = words.Contains("rainbow") || words.Contains("prism") || words.Contains("prismatic");

            bool melee = slot == Sword || slot == Dagger || slot == Katana; float aspect = s.Width > 0 ? s.Length / s.Width : 1;
            if (Any(slashes) || melee && !Any(things) && !Any(stars)) style.Form = Form.Slash;
            else if (Any(arrows) || slot == Bow && !Any(things)) style.Form = Form.Arrow;
            else if (Any(solid) || (id ?? "").StartsWith("K.I.D.D.", StringComparison.Ordinal) || (id ?? "").StartsWith("Alien Cannon", StringComparison.Ordinal) || Any(things) && !Any(spells) && !Any(lies) && named != Element.Fire && named != Element.Ice) style.Form = Form.Thing;
            else if (Any(crescents) && !Any(stars)) style.Form = Form.Wave;
            else if (Any(waves) && (s.Width > s.Length || words.Contains("shockwave"))) style.Form = Form.Wave;
            else if (Any(shards)) style.Form = Form.Shard;
            else if (Any(stars)) style.Form = Form.Star;
            else if (aspect >= 3.2f || words.Contains("laser") || words.Contains("beam")) style.Form = aspect >= 1.4f ? Form.Beam : Form.Orb;
            else if (aspect >= 1.45f) style.Form = Form.Bolt;
            else if (aspect <= 0.5f) style.Form = Form.Wave;
            else style.Form = Form.Orb;

            if (named != null) style.Element = named.Value;
            else if (style.Form == Form.Slash || style.Form == Form.Thing) style.Element = Element.Steel;
            else style.Element = Element.Arcane;
            if (style.Prism && (named == null || named == Element.Holy)) style.Element = Element.Holy;
            // A grey or nearly black picture has no colour to glow in: give it its element's own.
            if (s.Saturation < 0.12f || Max(s.Rgb) < 60) style.Rgb = Own(style.Element, s);
            return style;
        }

        // "Iceblast", "Wildfire": an element's name grown together with another word
        private static readonly (string word, Element element)[] grown = { ("fire", Element.Fire), ("flame", Element.Fire), ("ice", Element.Ice), ("frost", Element.Ice), ("lightning", Element.Lightning), ("thunder", Element.Lightning), ("poison", Element.Nature), ("shadow", Element.Dark), ("void", Element.Dark), ("light", Element.Holy) };
        private static bool ElementOf(string w, out Element e)
        {
            if (elementOf.TryGetValue(w, out e)) return true;
            foreach (var (word, element) in grown) if (w.Length > word.Length && (w.StartsWith(word, StringComparison.Ordinal) || word.Length > 3 && w.EndsWith(word, StringComparison.Ordinal))) { e = element; return true; }
            return false;
        }

        private static int Max(int rgb) => Math.Max(rgb >> 16 & 255, Math.Max(rgb >> 8 & 255, rgb & 255));
        private static int Own(Element e, SpriteStats s)
        {
            switch (e)
            {
                case Element.Fire: return 0xFF6A1A; case Element.Ice: return 0x8FDCFF; case Element.Lightning: return 0x9FC4FF; case Element.Nature: return 0x7CE03A; case Element.Water: return 0x3FA0FF;
                case Element.Holy: return 0xFFF0B0; case Element.Dark: return 0x8A3BFF; case Element.Blood: return 0xE01830; case Element.Energy: return 0x50F0FF; case Element.Steel: return 0xDDE6F2;
                default: return s.Value < 0.35f ? 0x9A5BFF : 0x9DB8FF;
            }
        }

        /// <summary>"RedFireball 2Shot" gives red, fireball, shot. Capitals and digits part words.</summary>
        public static List<string> Words(string id)
        {
            var list = new List<string>(); int from = -1; id = id ?? "";
            for (int i = 0; i <= id.Length; i++)
            {
                bool letter = i < id.Length && char.IsLetter(id[i]), starts = letter && i > 0 && char.IsUpper(id[i]) && char.IsLower(id[i - 1]);
                if (from >= 0 && (!letter || starts)) { Add(list, id.Substring(from, i - from)); from = -1; }
                if (letter && from < 0) from = i;
            }
            return list;
        }
        private static void Add(List<string> list, string w) { w = w.ToLowerInvariant(); list.Add(w); if (w.Length > 3 && w[w.Length - 1] == 's' && w[w.Length - 2] != 's') list.Add(w.Substring(0, w.Length - 1)); }

        /// <summary>
        /// Measures a w x h picture (rows from the top, 0xAARRGGBB). forward: the way it flies in the picture, in radians clockwise from right.
        /// The colour is the average of the pixels, each weighted by how strong its colour is, so outlines and white cores count little.
        /// </summary>
        public static SpriteStats Measure(uint[] argb, int w, int h, double forward)
        {
            double fx = Math.Cos(forward), fy = Math.Sin(forward), a0 = 1e9, a1 = -1e9, b0 = 1e9, b1 = -1e9, r = 0, g = 0, b = 0, total = 0, sat = 0, val = 0; int n = 0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    uint c = argb[y * w + x]; if (c >> 24 < 60) continue; n++;
                    double cr = (c >> 16 & 255) / 255.0, cg = (c >> 8 & 255) / 255.0, cb = (c & 255) / 255.0, hi = Math.Max(cr, Math.Max(cg, cb)), lo = Math.Min(cr, Math.Min(cg, cb)), s = hi > 0 ? (hi - lo) / hi : 0;
                    double px = x + .5 - w / 2.0, py = y + .5 - h / 2.0, along = px * fx + py * fy, across = py * fx - px * fy;
                    a0 = Math.Min(a0, along); a1 = Math.Max(a1, along); b0 = Math.Min(b0, across); b1 = Math.Max(b1, across);
                    double weight = 0.02 + s * s * hi; r += cr * weight; g += cg * weight; b += cb * weight; total += weight; sat += s; val += hi;
                }
            if (n == 0) return new SpriteStats { Length = 4, Width = 4, Fill = 0, Rgb = 0xFFFFFF };
            double corner = 1 + 0.41 * Math.Abs(Math.Sin(2 * forward)); // a pixel seen at an angle is wider than one
            r /= total; g /= total; b /= total; double top = Math.Max(r, Math.Max(g, b)), lift = top > 0.001 ? Math.Min(1 / top, 4) : 1; // at full brightness; the shader does the shading
            var o = new SpriteStats { Length = (float)(a1 - a0 + corner), Width = (float)(b1 - b0 + corner), Saturation = (float)(sat / n), Value = (float)(val / n), Rgb = (int)(Math.Min(1, r * lift) * 255) << 16 | (int)(Math.Min(1, g * lift) * 255) << 8 | (int)(Math.Min(1, b * lift) * 255) };
            o.Fill = n / Math.Max(1, o.Length * o.Width); return o;
        }
    }
}
