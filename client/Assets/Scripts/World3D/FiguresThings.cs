using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// What the game calls an enemy although it is none: chests, towers, eggs, bombs, statues, and creatures whose names say nothing. A table by name (* is anything), then words.
    /// A PropForm sends it to the props' models, a Plan to the modeller here; "!" before a plan makes the creature a statue of stone, "~" one of ice. No Unity here, the tests run over all of them.
    /// </summary>
    public static class Things
    {
        public struct Kind { public Plan Plan; public PropForm Form; public char Of; public bool Any; }

        private const string table = @"
Human=Testing Gift Archer|Testing Gift Assassin|Testing Gift Huntress|Testing Gift Knight|Testing Gift Mystic|Testing Gift Necromancer|Testing Gift Paladin|Testing Gift Priest|Testing Gift Rogue|Testing Gift Sorcerer|Testing Gift Trickster|Testing Gift Warrior|Testing Gift Wizard|Testing Gift ST *|Fire Blight|Shaitan Blight|Bomb Father|LH Balaam|Halloween Zombie Spawner|O3 Protector *|TN Mysterious Figure*|Totalia the Malevolent|Yeti Totem|Beach Bum|GC Encounter Gauntlet Controller|Snowmonster|US*|EU*|Asia*|Australia Leap|pD Wands*|pD Bows*|pD Daggers*|pD Staves*|pD Katanas*|AI Alien Elite|SP The Incinerator|IP Molten Totem|Lil' Card|Lil' Dice|Hoarfrosty|MT Outro
!Human=Tomb Defender Statue|Arena Statue*|TN Switch*|Megamad Oryx Statue
~Human=Ice Tomb * Statue
!Dragon=LOD * Statue
Ghost=TN Voidling|Daichi Outro|LH Void Fragment
Skull=ic CreepyTime
Beast=Alien Biff
Horse=Event Pinata
Spider=Infested pD Boss|MotMG pD Boss|pD Boss|Infested pD Swarm Colony|pD Swarm Colony|pD Scout Colony|AI Ptorgian|AI Neo Ptorgian*
Worm=Infested pD Boss Support|pD Boss Support|MotMG pD Boss Support|EH Maggot Egg*|TH Maggot Egg*
Snake=AI *Znorgian*|Snakepit Guard Spawner
Eye=AI *Phorgian*|LOD Rock Dragon Body Eye|LOD Rock Dragon Bomb Eye|Thessal Dropper
Crab=AI *Waltan Body
Slime=s|HN Shr|pD Obstacle*|pD Pterasite Bomb
Scorpion=Explosion Scorpion
Insect=EH QLB *|GC Boss Child *
Bird=ST B*|XP Gift*|O3B Bird Bomb|shtrs Inferno|shtrs Blizzard|Wandering Turkey Event Chest
Fairy=MW *
Hand=Xil Hand|Library Hand of the Helpless|md* Hand*|SN Map Changer C
Ufo=AI Alien UFO|AI Alien UFO Event|AI Alien Invasion Controller|Alien Event Chest|Spaceship
Tank=AI Alien Tank|AI Alien Mini Tank|GC Encounter Drill|SP Generator
Swarm=Swarm
Tower=Pentaract Tower*|Oryx Tower*
Goblet=* Tower|shtrs Bridge Obelisk *|shtrs Paladin Obelisk|shtrs MagiGenerators|Prismimic Summoner
Hive=*Hive|*Hive Corpse|EH Q?H Corpse|EH QBH Corpse|EH QRH Corpse|EH QYH Corpse
Egg=*Egg|*Eggs|*Egg Sac|Egg Gift*|BB * Egg|Mark Dropper*|Consumables Gift 1|Crawling Depths Egg Sac
Coffin=TN Coffin|Coffin|Coffin Creature
Sarcophagus=Inactive Sarcophagus|Arena Tomb Bosses
Jar=Canopic Jar*
Mine=Water Mine*|Specter Mine|EH Hive Bomb
Bomb=Fire Bomb|shtrs Firebomb|L. Bandito's Explosive|Left Horizontal Trap|Top Vertical Trap|*Diagonal Trap|O3 Bomb Artifact*|AI Alien UFO Bomb|Library Book Bomb
Turret=*Turret|*Turret2|* Tutorial Gun|Turret Attack|Red Gas Spawner*
Plate=* Button|Lair * Trap|LH Grenade Trap*|Tomb Bomb Trap*|Oryx * Trap|shtrs Abandoned Switch*|IP Switch*|Snakepit Button
Tornado=LOD Shade Tornado|ic Whirlwind|LOD Feargus Wind*|Crystal Storm Helper
Pool=Whirlpool
Web=Arachna Web Spoke*|Epic Arachna Web Spoke*|Spider Web Wall
Bottle=*Potion|Testing Gift Poison|Potion Gift
Key=Key Dropper*|md *Key
Link=Hook Link*
Hook=Hook Head
Hat=RSM Locker Mark|RSM Ocean Mark|RSM Pirate Mark|RSM Snake Mark|RSM Abyss Mark|Testing Gift Helm
Coin=Treasure Shuffle*|Treasure Artifact*|Testing Gift Seal
Shield=LOD Abundant Shield*|Testing Gift Shield
Item=Testing Gift *|O3C Final Perimeter*|LH Wall Trap*|New Ability Dropper|LOD Feargus Spike
Ring=Target Scorpion|Glitch Corpse|Disconnector|Ring Bullet|Aqua Artifact*|Leucoryx * helper|O3 Holy Beam|Firewall * Spawner|Malphas Missile
Screen=TM *|Library Table * Object|ic boss purifier
Totem=Boss Totem|Lightning Totem|Arch* Totem|Lantern Opener|Lantern Revealer
Lodestone=Activator|Megamad Activator|NM Altar of Draconis|Ice Tomb Support*|Sanctuary * Lock
Flame=Firewall|Jungle Fire|Fire Power|HomingFire|meteor explosion|Lightning Strike|TN BarrierSHOOT*|O3 Holy Beam Strike|*Beam Strike
Orb=vlntns *|RSM * Mark|*Split*|*Bullet*|* Wormhole Generator|O3C Portal*|O3 Oryx Portal|shtrs Fire Portal*|shtrs Ice Portal*|Huntress Trap|Pumpkin Huntress Trap|Puppet Bomb*|Coral Bomb*|Quiet Bomb|Body Segment Bomb|Snowball Thrower|Shard Artifact*|GC Boss Body*|GC Boss Tail|LOD Rock Dragon Bomb|Aether Trap|Ruins Boss Sand Bomb|Dragon Head Spawner
@Tank=Dr Terrible Bubble|Cloning Vat
@Machine=Gumball Machine
@Cans=Pet Soda
@Bag=LH Debug Drops*|TG TP|Stat Baloon
@Heart=*Heart*
@Ice=Frozen Chest|Ice Spike|shtrs Spike|Crystal Wall|mcv2
@Pot=Halloween Haunted Event Chest|Halloween Chest Helper|MotMG St Patricks Event Chest|Treasure Pot|LH Pot*|XN Coal Bucket
@Sleigh=Xmas Event Chest
@Gift=Guild Present Chest|*Gift*|XN Test Chest|Realm Closed Easter Event Chest|Easter Event Chest|Candyland*Spawner|Spawner
@Basket=*Basket*
@Chest=*Chest*|*Loot Balloon*|Sunken Treasure
@Crystal=Crystallised Follower|RockBomb
@Rock=*Boulder|LH Colossus Rock*|Pyramid Artifact*
@Pillar=*Pillar*|TN Statue*|shtrs Unborken Column
@Candelabra=Archbishop CandleHandle*|High Candle*|Library Avalon Candle Helper
@HandLamp=Archbishop Lantern*|Ghost Lanturn*|Consumables Gift 2|Ruins Lamp
@Boat=Ghost Ship*|Hook Tester
@Cactus=Ruins Cactus*
@Snowflake=*Snowflakes Orbit
@Barrel=*Barrel
@Dummy=Dummy Strong|DS Sewer Dummy
@Target=Target Strong
@Fern=Woodland Paralyze Turret|Woodland Silence Turret
@Twigs=Woodland Weakness Turret|pD Blockade
@Sticks=XN Brushwood
@Log=Log Trap*
@Wardrobe=*Bookshelf*
@Door=*Gate Spawn*";

        private static readonly Dictionary<string, Kind> exact = new Dictionary<string, Kind>(); private static readonly List<(string pattern, Kind kind)> open = new List<(string, Kind)>();
        static Things()
        {
            foreach (string raw in table.Split('\n'))
            {
                string line = raw.Trim(); int k = line.IndexOf('='); if (k < 0) continue; string name = line.Substring(0, k); var kind = new Kind { Any = true, Plan = Plan.Thing }; if (name[0] == '@') kind.Form = (PropForm)Enum.Parse(typeof(PropForm), name.Substring(1)); else { if (name[0] == '!' || name[0] == '~') { kind.Of = name[0]; name = name.Substring(1); } kind.Plan = (Plan)Enum.Parse(typeof(Plan), name); }
                foreach (string p in line.Substring(k + 1).Split('|')) if (p.IndexOf('*') >= 0) open.Add((p, kind)); else if (!exact.ContainsKey(p)) exact[p] = kind;
            }
        }
        /// <summary>Any false: the table does not know it.</summary>
        public static Kind Of(string id) { if (id == null) return default; if (exact.TryGetValue(id, out var k)) return k; foreach (var o in open) if (Like(id, 0, o.pattern, 0)) return o.kind; return default; }
        /// <summary>For what no rule knows: the props' own words, else a stone with its sign on it.</summary>
        public static Kind Else(string id) { var f = PropStyle.Of(id, null, 0, out _); return f != PropForm.None && f != PropForm.Relief ? new Kind { Any = true, Plan = Plan.Thing, Form = f } : new Kind { Any = true, Plan = Plan.Lodestone }; }
        private static bool Like(string s, int i, string p, int j) { for (; j < p.Length; i++, j++) { if (p[j] == '*') { for (int k = s.Length; k >= i; k--) if (Like(s, k, p, j + 1)) return true; return false; } if (i >= s.Length || s[i] != p[j]) return false; } return i == s.Length; }
    }

    public static partial class Sculptor
    {
        /// <summary>A body turned on a lathe: heights and radii.</summary>
        private static void Lathe(Statue s, int slot, Vector3 at, int bone, int sides, bool sharp, params (float y, float r)[] p) { var line = new List<Vector3>(); foreach (var q in p) line.Add(at + V(0, q.y, 0)); int n = p.Length - 1; s.Loft(slot, line, t => Vector2.one * Math.Max(0.0005f, p[(int)Math.Round(t * n)].r), sides == 4 ? Statue.Square : Statue.Circle(sides), Vector3.right, One(bone), sharp); }
        private static void Ringed(Statue s, int slot, Vector3 at, Turn q, float r, float thick, int bone, float wide = 1) => s.Loft(slot, Curve(28, t => at + q * V(Cs(t * Tau) * r, Sn(t * Tau) * r * wide, 0)), t => Vector2.one * thick, Statue.Circle8, q * Vector3.forward, One(bone), false);
        private static void Bead(Statue s, int slot, Vector3 at, float r, int bone, float high = 1) => s.Loft(slot, Curve(10, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle(14), Vector3.right, One(bone), false);

        /// <summary>Things that stand or hover; Wave above 0 turns them round.</summary>
        private static Statue ThingOf(Plan plan, Subject sub, Coat c, Read rd, Func<string[], bool> any)
        {
            bool Is(params string[] w) => any(w); int seed = sub.Seed; var s = new Statue { Goal = 5000 }; var r = s.Rig = new Rig { Gait = Gait.Still, Stride = 0.4f }; var k = new Kit(); var rnd = new System.Random(seed); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); r.Bone(V(0, 0.02f, 0), 0); s.High = 1; s.Wide = 0.7f;
            var glow = c.Lit ? c.Eye : Strong(c.Vivid.Color) ? c.Vivid : c.Light; int iron = 0, lit = 0; void Metals() { iron = k.Of(Stuff.Steel, c.Main); lit = k.Of(Stuff.Glow, glow, 1, 1.8f); } void Float(float hover, float spin = 0) { r.Floats = true; r.Hover = hover; r.Wave = spin; }
            var anew = SgThing(plan, sub, c, glow, any); if (anew != null) return anew;
            switch (plan)
            {
                case Plan.Ufo:
                {
                    Metals(); int glass = k.Of(Stuff.Crystal, glow, 1, 0.7f), rim = k.Of(Stuff.Steel, c.Dark, 1.3f); Float(0.05f, 0.9f); r.Joint[0] = V(0, 0.45f, 0); int spin = r.Bone(V(0, 0.45f, 0), 0); r.Spine = new[] { spin }; Lathe(s, iron, V(0, 0.45f, 0), spin, 32, false, (-0.11f, 0.02f), (-0.10f, 0.16f), (-0.055f, 0.34f), (-0.010f, 0.475f), (0.012f, 0.485f), (0.045f, 0.44f), (0.095f, 0.27f), (0.125f, 0.21f)); Lathe(s, rim, V(0, 0.45f, 0), spin, 32, false, (-0.030f, 0.478f), (-0.018f, 0.505f), (0.016f, 0.505f), (0.026f, 0.470f)); Lathe(s, glass, V(0, 0.45f, 0), 0, 24, false, (0.11f, 0.205f), (0.17f, 0.197f), (0.23f, 0.160f), (0.275f, 0.100f), (0.295f, 0.02f)); for (int i = 0; i < 10; i++) { float a = i * Tau / 10; Bead(s, lit, V(Sn(a) * 0.385f, 0.527f, Cs(a) * 0.385f), 0.028f, spin, 0.6f); } Lathe(s, lit, V(0, 0.45f, 0), 0, 16, false, (-0.135f, 0.06f), (-0.120f, 0.10f), (-0.095f, 0.11f)); s.High = 0.78f; s.Wide = 1.02f; break;
                }
                case Plan.Tank:
                {
                    Metals(); bool drill = Is("drill"); int dark = k.Of(Stuff.Steel, c.Dark, 1.2f), glass = k.Of(Stuff.Crystal, glow, 1, 0.9f); r.Gait = Gait.Still; var b = s.Add(iron, 0.018f); b.Lumps.Add(Box(V(0, 0.27f, 0), V(0.24f, 0.085f, 0.37f), 0.03f, 0, 0.01f, null, 0.15f)); b.Lumps.Add(Box(V(0, 0.38f, -0.05f), V(0.17f, 0.055f, 0.20f), 0.03f, 0, 0.02f)); var tr = s.Add(dark, 0.017f); foreach (float m in new[] { -1f, 1 }) { tr.Lumps.Add(Box(V(m * 0.27f, 0.145f, 0), V(0.065f, 0.105f, 0.41f), 0.09f, 0)); for (int i = 0; i < 9; i++) tr.Lumps.Add(Box(V(m * 0.27f, 0.250f, -0.32f + i * 0.08f), V(0.072f, 0.012f, 0.018f), 0.004f, 0, 0.004f)); for (int i = 0; i < 4; i++) s.Loft(iron, new[] { V(m * 0.325f, 0.12f, -0.27f + i * 0.18f), V(m * 0.350f, 0.12f, -0.27f + i * 0.18f) }, t => Vector2.one * 0.062f, Statue.Circle10, Vector3.up, One(0), true); }
                    if (drill) s.Loft(dark, Curve(14, t => V(0, 0.27f, 0.34f + 0.34f * t)), t => Vector2.one * 0.17f * (1.02f - t) * (1 + 0.13f * Sn(t * 40)), Statue.Circle(16), Vector3.right, One(0), false); else foreach (float m in new[] { -0.045f, 0.045f }) { s.Loft(dark, new[] { V(m, 0.42f, 0.06f), V(m, 0.43f, 0.36f), V(m, 0.43f, 0.37f), V(m, 0.435f, 0.45f) }, t => Vector2.one * (t > 0.6f ? 0.034f : 0.022f), Statue.Circle10, Vector3.right, One(0), true); Bead(s, lit, V(m, 0.435f, 0.452f), 0.016f, 0); }
                    Lathe(s, glass, V(0, 0.40f, -0.06f), 0, 20, false, (0.02f, 0.135f), (0.08f, 0.128f), (0.14f, 0.095f), (0.18f, 0.02f)); s.High = 0.62f; s.Wide = 0.80f; break;
                }
                case Plan.Swarm:
                {
                    r.Gait = Gait.Soft; Float(0.05f, 2.2f); r.Joint[0] = V(0, 0.5f, 0); int body = k.Of(Stuff.Chitin, c.Dark.Any ? c.Dark : c.Main), red = k.Of(Stuff.Chitin, c.Vivid.Any ? c.Vivid : c.Main), wing = k.Of(Stuff.Crystal, Read.Plain(0xC8D4DC), 0.7f, 0.05f); var tails = new List<int>(); for (int i = 0; i < 15; i++) { float a = i * 2.4f, y = 0.18f + 0.68f * ((i * 7 + 2) % 15) / 15f, q = 0.16f + 0.22f * ((i * 4 + 1) % 15) / 15f; var p = V(Sn(a) * q, y, Cs(a) * q); int bone = r.Bone(V(0, 0.5f, 0), 0); tails.Add(bone); s.Loft(i % 3 == 0 ? red : body, Curve(6, t => p + V(0, 0, 0.10f * (t - 0.5f))), t => Vector2.one * 0.026f * Bead(0.06f + 0.9f * t), Statue.Circle8, Vector3.right, One(bone), false); foreach (float m in new[] { -1f, 1 }) s.Sheet(wing, 2, 4, (u, v) => p + V(m * (0.012f + 0.082f * v), 0.016f + 0.05f * v, (u - 0.5f) * 0.05f * Sn(0.4f + v * 2.5f) - 0.03f * v), (u, v) => (bone, bone, 0)); } r.Tail = tails.ToArray(); s.High = 0.95f; s.Wide = 0.85f; break;
                }
                case Plan.Jar:
                {
                    int clay = k.Of(Stuff.Stone, Read.Plain(0xC8B48C)), head = k.Of(Stuff.Stone, c.Second.Any ? c.Second : c.Dark), band = k.Of(Stuff.Gold, Read.Plain(0xC09030)), eye = k.Of(Stuff.Eye, Read.Plain(0x0A0808)); Lathe(s, clay, V(0, 0, 0), 0, 24, false, (0, 0.05f), (0.005f, 0.15f), (0.05f, 0.165f), (0.25f, 0.225f), (0.42f, 0.240f), (0.52f, 0.205f), (0.56f, 0.160f), (0.58f, 0.155f)); foreach (float y in new[] { 0.16f, 0.44f }) Lathe(s, band, V(0, y, 0), 0, 24, false, (-0.012f, y < 0.3f ? 0.195f : 0.236f), (0, y < 0.3f ? 0.206f : 0.248f), (0.012f, y < 0.3f ? 0.203f : 0.240f)); var b = s.Add(head, 0.0155f); int w = seed % 4; b.Lumps.Add(Ball(V(0, 0.71f, 0), V(0.135f, 0.145f, 0.13f), 0)); b.Lumps.Add(Cone(V(0, 0.68f, 0.09f), V(0, 0.66f, 0.13f + 0.05f * w), 0.055f, 0.022f + 0.01f * (w & 1), 0, 0.03f)); foreach (float m in new[] { -1f, 1 }) { b.Lumps.Add(Cone(V(m * 0.07f, 0.80f, -0.01f), V(m * 0.09f, 0.84f + 0.045f * (w ^ 1), -0.02f), 0.032f, 0.010f, 0, 0.015f)); Bead(s, eye, V(m * 0.052f, 0.735f, 0.108f), 0.018f, 0); } s.High = 0.95f; s.Wide = 0.52f; break;
                }
                case Plan.Web:
                {
                    int silk = k.Of(Stuff.Cloth, Read.Plain(0xECEEF0), 1.1f, 0.10f), prey = k.Of(Stuff.Cloth, Read.Plain(0xD4D2CC)); float H(float q) => 0.07f + 0.10f * q * q; for (int i = 0; i < 10; i++) { float a = i * Tau / 10 + R(-0.08f, 0.08f); s.Loft(silk, Curve(6, t => V(Sn(a) * 0.5f * t, H(t), Cs(a) * 0.5f * t)), t => Vector2.one * 0.0075f, Statue.Circle6, Vector3.up, One(0), false); } for (int j = 1; j <= 5; j++) { float q = j / 5.3f; s.Loft(silk, Curve(40, t => { float a = t * Tau, sag = 0.07f * Math.Abs(Sn(a * 5)); return V(Sn(a), 0, Cs(a)) * (0.5f * q * (1 - sag)) + V(0, H(q) - 0.02f * sag * 8, 0); }), t => Vector2.one * 0.0055f, Statue.Circle6, Vector3.up, One(0), false); } var b = s.Add(prey, 0.016f); b.Lumps.Add(Ball(V(0.05f, 0.13f, 0.02f), V(0.075f, 0.065f, 0.13f), 0)); b.Lumps.Add(Ball(V(0.05f, 0.14f, 0.13f), V(0.045f, 0.045f, 0.055f), 0, 0.03f)); b.Rough = 0.006f; b.RoughSize = 60; s.High = 0.85f; s.Wide = 1; break;
                }
                case Plan.Bottle:
                {
                    Float(0.03f, 0.4f); int glass = k.Of(Stuff.Crystal, Read.Plain(0xC4DCE0), 1, 0.1f), brew = k.Of(Stuff.Slime, Strong(c.Vivid.Color) ? c.Vivid : c.Main, 1, 0.7f), cork = k.Of(Stuff.Wood, Read.Plain(0x7A5030)); Lathe(s, brew, V(0, 0, 0), 0, 22, false, (0.08f, 0.05f), (0.09f, 0.17f), (0.18f, 0.265f), (0.32f, 0.285f), (0.45f, 0.225f), (0.52f, 0.13f), (0.53f, 0.02f)); Lathe(s, glass, V(0, 0, 0), 0, 22, false, (0.52f, 0.145f), (0.60f, 0.092f), (0.74f, 0.085f), (0.75f, 0.115f), (0.79f, 0.115f), (0.80f, 0.08f)); Lathe(s, cork, V(0, 0, 0), 0, 14, false, (0.77f, 0.078f), (0.88f, 0.088f), (0.90f, 0.075f), (0.905f, 0.01f)); s.High = 0.92f; s.Wide = 0.62f; break;
                }
                case Plan.Key:
                {
                    Float(0.05f, 0.8f); r.Joint[0] = V(0, 0.5f, 0); int gold = k.Of(Read.Vivid(c.Main.Color) > 0.3f ? Stuff.Gold : Stuff.Steel, c.Main), gem = k.Of(Stuff.Crystal, glow, 1, 1); var o = V(0, 0.80f, 0); Ringed(s, gold, o, Turn.None, 0.115f, 0.030f, 0); foreach (float m in new[] { -1f, 1 }) Ringed(s, gold, V(m * 0.105f, 0.70f, 0), Turn.None, 0.055f, 0.020f, 0); Bead(s, gem, o, 0.055f, 0); Lathe(s, gold, V(0, 0, 0), 0, 12, false, (0.10f, 0.012f), (0.12f, 0.036f), (0.60f, 0.036f), (0.62f, 0.062f), (0.65f, 0.062f), (0.67f, 0.034f), (0.70f, 0.034f)); var b = s.Add(gold, 0.012f); foreach (var (y, l) in new[] { (0.17f, 0.115f), (0.245f, 0.075f), (0.32f, 0.10f) }) b.Lumps.Add(Box(V(l * 0.6f, y, 0), V(l * 0.6f, 0.022f, 0.020f), 0.004f, 0, 0.002f)); s.High = 1; s.Wide = 0.42f; break;
                }
                case Plan.Link: { Float(0.02f); r.Joint[0] = V(0, 0.45f, 0); int steel = k.Of(Stuff.Steel, Read.Plain(0x6E7076)); foreach (float m in new[] { -1f, 0, 1 }) Ringed(s, steel, V(0, 0.45f + m * 0.19f, 0), Turn.Yaw(m == 0 ? Tau / 4 : 0), 0.10f, 0.036f, 0, 1.45f); s.High = 0.9f; s.Wide = 0.45f; break; }
                case Plan.Hook: { Float(0.03f); r.Joint[0] = V(0, 0.45f, 0); int steel = k.Of(Stuff.Steel, Read.Plain(0x9A9EA6)); s.Loft(steel, Curve(22, t => t < 0.35f ? V(0, 0.95f - t * 1.2f, 0) : V(0.17f - 0.17f * Cs((t - 0.35f) * 5.6f), 0.53f - 0.22f * Sn((t - 0.35f) * 5.6f), 0) + V(0, -0.05f, 0)), t => Vector2.one * 0.050f * (t < 0.7f ? 1 : (1.02f - t) / 0.32f), Statue.Circle10, Vector3.forward, One(0), false); Ringed(s, steel, V(0, 0.98f, 0), Turn.Yaw(0.6f), 0.075f, 0.024f, 0); s.High = 1.05f; s.Wide = 0.5f; break; }
                case Plan.Hat: { Float(0.04f, 0.5f); r.Joint[0] = V(0, 0.4f, 0); int felt = k.Of(Stuff.Cloth, c.Main), band = k.Of(Stuff.Cloth, c.Second); Lathe(s, felt, V(0, 0.15f, 0), 0, 28, false, (0.02f, 0.21f), (0.0f, 0.36f), (0.035f, 0.43f), (0.055f, 0.42f), (0.030f, 0.34f), (0.045f, 0.225f), (0.22f, 0.205f), (0.44f, 0.230f), (0.465f, 0.215f), (0.45f, 0.02f)); Lathe(s, band, V(0, 0.15f, 0), 0, 28, false, (0.06f, 0.224f), (0.07f, 0.236f), (0.145f, 0.226f), (0.155f, 0.208f)); s.High = 0.64f; s.Wide = 0.88f; break; }
                case Plan.Coin: { Float(0.05f, 1.1f); r.Joint[0] = V(0, 0.45f, 0); int gold = k.Of(Stuff.Gold, c.Main), rim = k.Of(Stuff.Gold, c.Dark, 1.4f); s.Loft(gold, new[] { V(0, 0.45f, -0.045f), V(0, 0.45f, -0.04f), V(0, 0.45f, 0.04f), V(0, 0.45f, 0.045f) }, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.35f : 0.36f), Statue.Circle(32), Vector3.right, One(0), true); foreach (float z in new[] { -0.042f, 0.042f }) { Ringed(s, rim, V(0, 0.45f, z), Turn.None, 0.325f, 0.024f, 0); s.Loft(rim, Curve(26, t => V(Sn(t * 9), Cs(t * 9), 0) * (0.03f + 0.20f * t) + V(0, 0.45f, z)), t => Vector2.one * 0.020f, Statue.Circle6, Vector3.forward, One(0), false); } s.High = 0.85f; s.Wide = 0.75f; break; }
                case Plan.Shield: { Float(0.03f); r.Joint[0] = V(0, 0.45f, 0); int face = k.Of(Stuff.Wood, c.Main), rim = k.Of(Stuff.Steel, Read.Plain(0x8A8478)), boss = k.Of(Stuff.Gold, Read.Plain(0xB08A3A)); float W(float y) => y > 0.45f ? 0.34f : 0.34f * (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow((0.45f - y) / 0.45f, 2.2))); Vector3 P(float u, float v, float o) { float y = 0.01f + 0.86f * v, x = (2 * u - 1) * W(y); return V(x, y, 0.10f - 0.55f * x * x + o); } s.Sheet(face, 14, 16, (u, v) => P(u, v, 0), (u, v) => (0, 0, 0), (u, v) => 0.8f + 0.2f * Cs(u * 40)); s.Loft(rim, Curve(44, t => t < 0.4f ? P(0, 1 - t / 0.4f, 0.006f) : t < 0.8f ? P(1, (t - 0.4f) / 0.4f, 0.006f) : P(1 - (t - 0.8f) / 0.2f, 1, 0.006f)), t => Vector2.one * 0.024f, Statue.Circle8, Vector3.forward, One(0), false); Bead(s, boss, V(0, 0.52f, 0.115f), 0.075f, 0); s.High = 0.9f; s.Wide = 0.72f; break; }
                case Plan.Ring: { Float(0.015f, 0.8f); int spin = r.Bone(V(0, 0.05f, 0), 0); r.Spine = new[] { spin }; int fire = k.Of(Stuff.Glow, glow, 1, 1.5f); var flat = Turn.Nod(Tau / 4); Ringed(s, fire, V(0, 0.06f, 0), flat, 0.46f, 0.013f, 0); Ringed(s, fire, V(0, 0.06f, 0), flat, 0.38f, 0.007f, 0); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var d = V(Sn(a), 0, Cs(a)); s.Loft(fire, new[] { d * 0.27f + V(0, 0.06f, 0), d * 0.42f + V(0, 0.06f, 0) }, t => new Vector2(0.026f * (1 - t) + 0.002f, 0.006f), Statue.Square, Vector3.Cross(d, Vector3.up), One(spin), true); } Bead(s, fire, V(0, 0.09f, 0), 0.045f, 0); s.High = 0.85f; s.Wide = 0.98f; break; }
                case Plan.Screen: case Plan.Lodestone:
                {
                    bool screen = plan == Plan.Screen; int slab = k.Of(screen ? Stuff.Steel : Stuff.Stone, screen ? Read.Plain(0x2A3034) : Strong(c.Main.Color) ? Read.Plain(0x5E5A56) : c.Main), dark = k.Of(Stuff.Leather, Read.Plain(0x07090A)), sign = k.Of(Stuff.Glow, glow, 1, 1.6f); var b = s.Add(slab, 0.018f); if (screen) { b.Lumps.Add(Box(V(0, 0.46f, 0), V(0.42f, 0.42f, 0.055f), 0.03f, 0)); b.Lumps.Add(Box(V(0, 0.03f, 0), V(0.22f, 0.03f, 0.14f), 0.02f, 0)); b.Lumps.Add(Cut(Box(V(0, 0.46f, 0.07f), V(0.36f, 0.36f, 0.035f), 0.012f, 0), 0.006f)); var g = s.Add(dark, 0.03f); g.Lumps.Add(Box(V(0, 0.46f, 0.015f), V(0.365f, 0.365f, 0.022f), 0.003f, 0)); g.Shy = true; } else { b.Rough = 0.012f; b.RoughSize = 9; b.Lumps.Add(Box(V(0, 0.44f, 0), V(0.265f, 0.44f, 0.105f), 0.06f, 0, 0.02f, Turn.Roll(R(-0.05f, 0.05f)), 0.22f)); for (int i = 0; i < 7; i++) { float a = i * 0.9f; b.Lumps.Add(Ball(V(Sn(a) * 0.29f, 0.03f, Cs(a) * 0.20f), V(0.09f, 0.07f, 0.08f), 0, 0.02f)); } }
                    // the brightest quarter of its picture, as a sign of light
                    float bright = 0, most = 0; int n = 0; foreach (var q in rd.F.Px) if (q.a > 90) { float l = Read.Light(q) + 0.4f * Read.Vivid(q); bright += l; most = Math.Max(most, l); n++; } bright = Mathf.Lerp(bright / Math.Max(1, n), most, 0.42f); int step = Math.Max(1, Math.Max(rd.W, rd.H) / 9); float cell = (screen ? 0.66f : 0.34f) / (Math.Max(rd.W, rd.H) / (float)step), mid = screen ? 0.46f : 0.52f, front = screen ? 0.040f : 0.110f; for (int y = rd.Y0; y <= rd.Y1; y += step) for (int x = rd.X0; x <= rd.X1; x += step) { var q = rd.F.Px[y * rd.F.W + x]; if (q.a <= 90 || Read.Light(q) + 0.4f * Read.Vivid(q) < bright) continue; var at = V(((x - rd.X0) / step - (rd.W / step - 1) / 2f) * -cell, mid - ((y - rd.Y0) / step - (rd.H / step - 1) / 2f) * cell, front); s.Loft(sign, new[] { at - V(0, 0, 0.02f), at + V(0, 0, 0.006f) }, t => Vector2.one * cell * 0.40f, Statue.Square, Vector3.right, One(0), true); } s.High = 0.92f; s.Wide = screen ? 0.88f : 0.66f; break;
                }
                case Plan.Item:
                {
                    int kind = Is("sword", "perimeter") ? 1 : Is("dagger") ? 2 : Is("bow") ? 3 : Is("tome") ? 4 : Is("spell") ? 11 : Is("wand") ? 8 : Is("staff") ? 17 : Is("katana") ? 24 : Is("shuriken") ? 25 : Is("wakizashi") ? 27 : Is("scepter") ? 23 : Is("prism") ? 22 : Is("orb") ? 21 : Is("trap") && !Is("wall") ? 20 : Is("skull") ? 19 : Is("cloak") ? 13 : Is("quiver") ? 15 : 17; var o = Item(sub.Name, kind, sub.Front, seed, false, out _); if (o == null) return StoneOf(c, seed, true); Vector3 lo = Vector3.one * 9, hi = -lo; foreach (var q in o.Corners) { lo = Vector3.Min(lo, q.At); hi = Vector3.Max(hi, q.At); } var up = V(0, 0.06f - lo.y, 0); for (int i = 0; i < o.Corners.Count; i++) { var q = o.Corners[i]; q.At += up; o.Corners[i] = q; } var g = new Rig { Gait = Gait.Still, Floats = true, Hover = 0.05f, Wave = 0.7f, Stride = 0.4f }; for (int i = 0; i < Math.Max(1, o.Rig.Count); i++) g.Bone(V(0, (hi.y - lo.y) / 2, 0), 0); o.Rig = g; o.High = hi.y - lo.y + 0.1f; o.Wide = Math.Max(0.3f, Math.Max(hi.x - lo.x, hi.z - lo.z)); return o;
                }
                default: return null;
            }
            s.Slots = k.Slots.ToArray(); s.Fire(); return s;
        }

        /// <summary>A creature as a monument: every colour the stone's, no life in it.</summary>
        private static Statue Monument(Statue s, bool ice, Swatch c)
        {
            for (int i = 0; i < s.Slots.Length; i++) { ref Slot q = ref s.Slots[i]; float l = q.Stuff == Stuff.Eye || q.Stuff == Stuff.Glow ? 0.55f : 0.9f + 0.2f * (i * 7 % 5) / 4f; q = new Slot { Stuff = ice ? Stuff.Crystal : Stuff.Stone, Pixels = c.At, Fixed = c.Color, Light = l, Size = 1, Glow = ice ? 0.15f : 0 }; } var r = s.Rig; r.Tail = r.Wings = r.Locks = r.Spine = new int[0]; r.Gait = Gait.Still; r.Floats = false; r.Hover = 0; r.Wave = 0; return s;
        }
    }
}
