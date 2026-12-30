using System;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    public static partial class Sculptor
    {
        /// <summary>The figure of a subject, or null where nothing but its picture blown up will do.</summary>
        public static Statue Make(Subject s, out Plan plan)
        {
            var o = Shape(s, out plan); if (o == null) return null; Color32? belly = null; if (s.Job == null) { var c = CoatOf(new Read(s.Front), 0); var note = Note.Of(s.Name); var second = note != null && note.Colors.Count > 1 ? note.Colors[1] : c.Second; if (second.Any) belly = second.Color; } Planner.Tones(o.Slots, plan == Plan.Human || plan == Plan.Naga || plan == Plan.Snake || plan == Plan.Ghost, belly); return o;
        }
        private static Statue Shape(Subject s, out Plan plan)
        {
            var r = new Read(s.Front); var kind = Planner.KindOf(s, r); plan = kind.Plan; if (s.Job == null && (relics.Value.Creatures.TryGetValue((s.Name ?? "") + "#" + s.Form, out var grow) || relics.Value.Creatures.TryGetValue(s.Name ?? "", out grow))) { var own = grow(s, r); if (own != null) return own; } if (plan == Plan.Thing) return null; if (kind.Of != 0) { var o = Body(s, r, plan); var c = CoatOf(r, 0); return o == null ? null : Monument(o, kind.Of == '~', kind.Of == '~' ? c.Light : c.Main); } return Body(s, r, plan);
        }
        private static Statue Body(Subject s, Read r, Plan plan)
        {
            if (plan == Plan.Naga && s.Job == null) return GorgonOf(s, r); if (plan == Plan.Human || plan == Plan.Naga) { var p = Planner.PersonOf(s, r); if (plan == Plan.Naga) Serpentine(p, s, r); if (s.Job == null && !s.Keeper && ShotStyle.Words(s.Name).Exists(w => w == "reaper" || w == "shadowmans" || w == "wraith")) return WraithOf(CoatOf(r, 0x1A1210), s.Seed, false, true); if (Monstrous(p, s)) { var q = HulkOf(p, s, CoatOf(r, 0x1A1210)); q.High /= p.High; return q; } var o = Human(p); o.High /= p.High; return o; }
            var words = ShotStyle.Words(s.Name); bool Is(params string[] any) { foreach (string w in any) if (words.Contains(w)) return true; return false; } var c = CoatOf(r, 0x1A1210); var note = Note.Of(s.Name); if (note != null) { if (note.Colors.Count > 0) c.Main = note.Colors[0]; if (note.Colors.Count > 1) c.Second = note.Colors[1]; if (note.Colors.Count > 2) c.Third = note.Colors[2]; if (note.Glow.Any && Strong(note.Glow.Color)) { c.Eye = note.Glow; c.Lit = true; } } int seed = s.Seed; if (Read.Light(c.Main.Color) < 0.14f && (plan == Plan.Horse || plan == Plan.Beast || plan == Plan.Dragon || plan == Plan.Bat)) { c.Main = Read.Plain(0); c.Main.Color = Color32.Lerp(note != null && note.Colors.Count > 0 ? note.Colors[0].Color : c.Main.Color, Read.Light(c.Second.Color) > 0.3f ? c.Second.Color : Color32.Lerp(c.Second.Color, new Color32(124, 114, 110, 255), 0.65f), 0.55f); }
            switch (plan)
            {
                case Plan.Beast: case Plan.Dragon: case Plan.Horse: case Plan.Turtle: return FourLegs(QuadOf(plan, Is), c, seed);
                case Plan.Bird: return BirdOf(c, s.Flying || Is("phoenix", "parrot", "macaw", "vulture", "fiarrot", "raven", "owl"), Is("turkey"), Is("phoenix"), Is("phoenix", "vulture") ? 1.6f : 3); case Plan.Bat: return BatOf(c, Is("razorwing", "rock")); case Plan.Insect: return InsectOf(c, Is("butterfly", "moth", "megamoth"), Is("queen", "king", "fat"));
                case Plan.Crab: return Is("hermit", "elf", "shellkin") ? HermitOf(c, seed, Is("god")) : CrabOf(c, seed, Is("giant", "god", "king")); case Plan.Scorpion: return ScorpionOf(c, seed, Is("queen", "king")); case Plan.Spider: return SpiderOf(c, seed, Is("queen", "arachna"), Is("scarab", "beetle")); case Plan.Snake: return SnakeOf(c, Is("cobra", "viper", "king") || (seed & 7) == 1, Is("stheno") && r.W > 12, false); case Plan.Worm: return SnakeOf(c, false, false, true);
                case Plan.Slime: { var o = SlimeOf(c, seed, Is("god", "gulpord") || r.H > 12 && !Is("pet"), false); if (Is("pet")) { o.High *= 1.7f; o.Wide *= 1.7f; } return o; } case Plan.Cube: return Is("gelatinous") ? SlimeOf(c, seed, false, true) : LacquerCube(c, seed, Is("god", "overseer")); case Plan.Eye: return Is("beholder", "watcher", "observer", "spectator", "dimitus") || s.Front.W > 12 && !Is("pentaract", "decaract") ? BeholderOf(c, seed) : EyeOf(c, seed, !Is("pentaract", "decaract", "observer")); case Plan.Brain: return BrainOf(c, seed); case Plan.Skull: return SkullOf(c, r, seed, Is("flaming", "flame", "shrine", "fire"), Is("shrine"));
                case Plan.Ghost: return WraithOf(c, seed, Is("god", "septavius"), Read.Light(c.Main.Color) < 0.22f || Is("wraith", "shade")); case Plan.Flame: return FlameOf(c, seed, Is("fire", "firewall", "homingfire")); case Plan.Spirit: return SpiritOf(c, seed, Is("earth", "nature") ? Stuff.Slime : Is("ice", "water") ? Stuff.Crystal : Is("darkness") ? Stuff.Ghost : Stuff.Flame, Is("god")); case Plan.Tree: return TreeOf(c, r, seed, Is("ancient") || !r.All(0, x => Read.Hue(x) > 62 && Read.Hue(x) < 170 && Read.Vivid(x) > 0.3f).Any && !Is("lucky", "god"));
                case Plan.Flower: case Plan.Mushroom: case Plan.Pumpkin: return PlantOf(plan, c, seed, Is("trickster", "huntress")); case Plan.Squid: return SquidOf(c, seed, false, Is("monstrosity", "aberrant", "hunger") || (seed & 3) == 0); case Plan.Jelly: return SquidOf(c, seed, true, false); case Plan.Crystal: return StoneOf(c, seed, false); case Plan.Orb: return StoneOf(c, seed, true); default: return ThingOf(plan, s, c, r, Is);
            }
        }

        private static Quad QuadOf(Plan plan, Func<string[], bool> any)
        {
            bool Is(params string[] w) => any(w); if (plan == Plan.Horse) return new Quad { Kind = "horse", Long = 1.05f, Leg = 0.58f, Deep = 0.19f, Wide = 0.14f, Neck = 0.40f, NeckUp = 0.62f, NeckThick = 0.085f, Head = 1.15f, LegThick = 0.056f, Paw = 0.052f, Tail = 0.50f, TailThick = 0.045f, Mane = true, Hoof = true, Horn = Is("unicorn", "gigacorn"), Horns = Is("gemsbok"), Rider = Is("horseman", "centaur") };
            if (plan == Plan.Dragon) { bool lion = Is("manticore"); return new Quad { Kind = lion ? "cat" : "dragon", Long = 1.15f, Leg = 0.40f, Deep = 0.20f, Wide = 0.17f, Neck = lion ? 0.24f : 0.44f, NeckUp = 0.68f, NeckThick = 0.080f, Head = Is("whelp", "baby") ? 1.5f : 1.25f, LegThick = 0.075f, Paw = 0.066f, Tail = 0.85f, TailThick = 0.075f, Hide = lion ? Stuff.Fur : Stuff.Scale, Wings = !Is("basilisk"), Spikes = !lion, Mane = lion }; }
            if (plan == Plan.Turtle) return new Quad { Kind = "turtle", Long = 0.75f, Leg = 0.16f, Deep = 0.13f, Wide = 0.17f, Neck = 0.18f, NeckUp = 0.35f, NeckThick = 0.055f, Head = 1.15f, LegThick = 0.055f, Paw = 0.055f, Tail = 0.12f, TailThick = 0.03f, Hide = Stuff.Scale, Shell = true, Low = true }; if (Is("lizard", "lizicle", "alligator", "crocodile")) return new Quad { Kind = "lizard", Long = 1.25f, Leg = 0.20f, Deep = 0.115f, Wide = 0.14f, Neck = 0.16f, NeckUp = 0.15f, NeckThick = 0.085f, Head = 1.25f, LegThick = 0.050f, Paw = 0.050f, Tail = 0.85f, TailThick = 0.085f, Hide = Stuff.Scale, Low = true, Spikes = true };
            if (Is("rat", "mouse", "squirrel")) return new Quad { Kind = "rat", Long = 0.72f, Leg = 0.17f, Deep = 0.145f, Wide = 0.12f, Neck = 0.12f, NeckUp = 0.20f, NeckThick = 0.085f, Head = 1.25f, LegThick = 0.042f, Paw = 0.036f, Tail = Is("squirrel") ? 0.55f : 0.75f, TailThick = Is("squirrel") ? 0.10f : 0.022f, Rump = 1.25f, Bushy = Is("squirrel") }; if (Is("bunny", "rabbit")) return new Quad { Kind = "rabbit", Long = 0.62f, Leg = 0.17f, Deep = 0.165f, Wide = 0.14f, Neck = 0.13f, NeckUp = 0.6f, NeckThick = 0.085f, Head = 1.45f, LegThick = 0.050f, Paw = 0.048f, Tail = 0.10f, TailThick = 0.06f, Rump = 1.35f };
            if (Is("sphinx")) return new Quad { Kind = "sphinx", Long = 1.10f, Leg = 0.42f, Deep = 0.19f, Wide = 0.15f, Neck = 0.34f, NeckUp = 0.75f, NeckThick = 0.095f, Head = 1.45f, LegThick = 0.068f, Paw = 0.066f, Tail = 0.60f, TailThick = 0.026f, Wings = true }; if (Is("cat", "lion", "panther", "tiger", "kitty", "kitten")) return new Quad { Kind = "cat", Neck = 0.20f, Leg = 0.38f, Tail = 0.60f, TailThick = 0.026f, Mane = Is("lion") };
            return new Quad { Kind = "dog", Long = 1.0f, Leg = 0.42f, Deep = 0.18f, Wide = 0.13f, Neck = 0.26f, NeckUp = 0.42f, NeckThick = 0.095f, Head = 1.22f, Belly = 0.74f, LegThick = 0.055f, Paw = 0.052f, Tail = 0.48f, TailThick = 0.055f, Bushy = true, Spikes = Is("hellhound"), Horns = Is("boar") };
        }

        /// <summary>Medusas, djinns and mermaids: a person down to the hips.</summary>
        private static void Serpentine(Person p, Subject s, Read r)
        {
            var words = ShotStyle.Words(s.Name); bool Is(string w) => words.Contains(w); bool djinn = Is("djinn") || Is("genie"), woman = Is("medusa") || Is("stheno") || Is("thessal") || Is("mermaid") || Is("bel"); p.Snake = true; p.Dress = Dress.Bare; p.Woman = woman; p.LongHair = woman; p.Hat = Hat.None; p.Bald = !woman; p.Beard = p.Cape = p.Shield = p.Mantle = p.Tail = false; p.Face = Face.Man; var strong = r.All(0, c => Read.Vivid(c) > 0.3f && Read.Light(c) > 0.15f); p.Legs = strong.Any ? strong : r.All(); bool dim = !p.Eye.Any || Read.Light(p.Eye.Color) < 0.2f;
            if (djinn) { p.Hide = Stuff.Ghost; p.Ghost = true; p.Skin = p.Legs = r.All(); p.Bulk = 1.6f; p.Hat = Hat.Turban; p.Cap = r.All(1); if (dim) p.Eye = Read.Plain(0xFFF6C0); }
            else if (woman) { var skin = r.Main(0.1f, 0.05f, 0.9f, 0.75f, 0, Read.Skinlike); p.Skin = skin.Any ? skin : Read.Plain(0xC8B088); p.Hair = strong.Any ? strong : p.Hair; p.Top = p.Trim = p.Legs; p.Locks = Is("medusa") || Is("stheno"); if (dim) p.Eye = Read.Plain(0xE8FF40); }
            else { p.Hide = Stuff.Scale; p.Skin = strong.Any ? strong : r.All(); p.Face = Face.Lizard; p.Bulk = 1.6f; p.Horns = Is("leviathan"); p.Heavy = true; } p.Arms.Hold = Is("mermaid") || Is("thusala") ? Hold.Spear : woman || djinn ? Hold.Cast : Hold.Claws; if (Is("mermaid")) p.Hat = Hat.Crown;
        }
    }
}
