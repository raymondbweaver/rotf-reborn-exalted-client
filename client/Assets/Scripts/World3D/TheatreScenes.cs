using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The scenes. Everybody and everything is called by its name in the game's data, so a new model shows here by itself. Places are tiles east and south of the middle of the stage; north is ahead.
    public sealed partial class Theatre
    {
        private IEnumerable<(string name, Action play)> Scenes() => new (string, Action)[]
        {
            ("gods", Gods), ("snow", SnowField), ("beach", Beach), ("crypt", Crypt), ("throne", Throne), ("town", Town), ("abilities", Abilities), ("row", Row), ("death", Death), ("forms", Changes), ("illusion", Illusion),
        };

        // ---- the land

        private static float Rough(float x, float y, float wide, int seed) => Mathf.PerlinNoise(x / wide + seed * 17.3f + 100, y / wide + seed * 9.1f + 100);
        private void Land(float radius, Func<int, int, string> tile) { var known = new Dictionary<string, int>(); for (int x = -30; x <= 30; x++) for (int y = -30; y <= 30; y++) { if (x * x + y * y > radius * radius) continue; string n = tile(x, y); if (n == null) continue; if (!known.TryGetValue(n, out int t)) known[n] = t = Tile(n); Lay((int)CX + x, (int)CY + y, t); } }
        /// <summary>Things that grow or lie there, at odds of so many in a hundred tiles, never where the fight is.</summary>
        private void Scatter(float radius, float odds, Func<int, int, bool> free, params string[] names) { var r = new System.Random(names[0].GetHashCode() ^ 77); for (int x = -28; x <= 28; x++) for (int y = -28; y <= 28; y++) { int roll = r.Next(10000), which = r.Next(names.Length); if (x * x + y * y > radius * radius || roll > odds * 100 || !free(x, y) || solid.Contains(((int)CY + y) * 400 + (int)CX + x)) continue; Put(names[which], x, y); } }
        private int Put(string name, float x, float y, params StatValue[] stats) => Thing(name, CX + x, CY + y, stats);
        private string Cast(int i, string none) { string c = Arg("-cast"); if (c == null) return none; var n = c.Split(','); return n[i % n.Length].Trim(); }

        // ---- our people, in what a good player wears

        private const string WizardGear = "Staff of the Vital Unity;Burning Retribution Spell;Robe of the Grand Sorcerer;Ring of Unbound Attack", KnightGear = "Sword of the Colossus;Shield of Ogmur;Acropolis Armor;Ring of Unbound Defense", PriestGear = "Wand of Evocation;Tome of Hallowed Language;Chasuble of Holy Light;Ring of Unbound Wisdom",
            ArcherGear = "Bow of Mystical Energy;Quiver of the Autumn King;Hydra Skin Armor;Ring of Unbound Dexterity", HuntressGear = "Leaf Bow;Depthchaser Trap;Leaf Dragon Hide Armor;Ring of Unbound Speed", RogueGear = "Dagger of Sinister Deeds;Cloak of Nightmares;Spectral Cloth Armor;Ring of Unbound Speed", WarriorGear = "Sword of Splendor;Helm of the Tribune;Fire Dragon Battle Armor;Ring of Unbound Attack",
            PaladinGear = "Demon Blade;Seal of Invocation;Titan's Breastplate;Ring of Unbound Health", NecroGear = "Staff of Horrific Knowledge;Mindwaster Skull;Bone Splinter Robe;Ring of Unbound Wisdom", SorcererGear = "Crystal Wand;Scepter of the Firmament;Water Dragon Silk Robe;Ring of Unbound Magic", AssassinGear = "Spirit Dagger;Necrofish Poison;Snake Skin Armor;Ring of Unbound Attack",
            MysticGear = "Staff of the Crystal Serpent;Dimensiongate Orb;Robe of the Tlatoani;Ring of Unbound Magic", TricksterGear = "Dagger of the Amethyst Prism;Prism of Reveries;Coral Silk Armor;Ring of Unbound Dexterity", NinjaGear = "Sadamune;Dynastic Star;Hydra Skin Armor;Ring of Unbound Speed";

        // ---- a: the gods of the mountains

        private void Gods()
        {
            length = 13.2f; Land(24, (x, y) => { float h = Rough(x, y, 7, 1) + y * 0.004f; return h > 0.66f ? "Snowy Rock" : h > 0.36f ? "Rock" : h > 0.26f ? "Grey Dirt" : "Dark Grass"; });
            Scatter(23, 2.6f, (x, y) => Mathf.Abs(x) > 7 || y > 6 || y < -13, "Dead Fir Tree 1", "Rock Grey", "Dead Fir Tree 3", "Rock Grey", "Dead Fir Tree 2", "Fir Tree 2"); Put("Rock Grey", -5, -7); Put("Broken Grey Pillar", 6, -9); Put("Dead Fir Tree 1", -7, 1); Put("Rock Grey", 7, 0);
            var me = Hero("Wizard", "Corvane", 0, 6, WizardGear); me.Leash = 3.2f; me.Home = new Vector2(CX, CY + 1);
            var knight = Person("Knight", "Brannoc", -3.4f, 3.4f, KnightGear); var priest = Person("Priest", "Ysolde", 2.6f, 6.6f, PriestGear); var archer = Person("Archer", "Tamsin", 4.4f, 4.2f, ArcherGear); var necro = Person("Necromancer", "Morwick", -5.0f, 5.6f, NecroGear);
            Uses(knight, 3200, 6000); Uses(priest, 6200, 5200); Uses(archer, 2300, 3600); Uses(necro, 4300, 5200); knight.Home += new Vector2(0, -4); archer.Home += new Vector2(0, -3); necro.Home += new Vector2(0, -3); priest.Home += new Vector2(0, -3.4f);
            var a = Tall(Enemy(Cast(0, "Medusa"), 0.6f, -4.6f, 0, S(0, 5, 10, 1000, 900)), 1.7f); var b = Tall(Enemy(Cast(1, "Djinn"), -5, -4.4f, 0, S(0, 4, 90, 200, 1500, 11)), 1.5f); var c = Tall(Enemy(Cast(2, "Beholder"), 5.4f, -4.2f, 0, S(0, 5, 72, 800, 1200), S(1, 1, 0, 1600, 2000)), 1.4f); var d = Tall(Later(Enemy(Cast(3, "Ghost God"), 1.5f, 9.6f, 0, S(0, 7, 14, 900, 4000))), 1.5f);
            var e = Tall(Later(Enemy(Cast(4, "Leviathan"), -2.6f, -8, 0, S(0, 3, 120, 400, 3900), S(1, 2, 10, 600, 4300))), 1.7f); var f = Tall(Later(Enemy(Cast(5, "White Demon"), 4.4f, -8, 0, S(0, 3, 20, 600, 5800))), 1.6f); var g = Tall(Later(Enemy(Cast(6, "Sprite God"), -6, -7, 0, S(0, 4, 10, 1000, 8200), S(1, 1, 0, 1000, 8700))), 1.5f); var h = Tall(Later(Enemy(Cast(7, "Slime God"), 5.6f, -6.4f, 0, S(0, 5, 10, 1000, 9600), S(1, 1, 0, 800, 10000))), 1.3f); var k = Tall(Later(Enemy(Cast(8, "Flying Brain"), -3.6f, -6.4f, 0, S(0, 5, 72, 600, 10600))), 1.3f); var m = Tall(Later(Enemy(Cast(0, "Medusa"), 1, -7.4f, 0, S(0, 5, 10, 1000, 11400))), 1.7f); a.Loot = new[] { "Potion of Defense" }; At(8.6f, () => Enter(h)); At(9.6f, () => Enter(k)); At(10.4f, () => Enter(m));
            Watch(a); Go(0.4f, 3.2f, 0, 1.6f); At(0.9f, () => Attack(a)); At(1.4f, () => dodging = true); At(2.6f, () => Bomb(a, me.E.X, me.E.Y, 2.6f, 120, 0xFF0000)); At(3.1f, () => Use(c)); At(3.4f, () => Hunt(true)); At(2.7f, () => Enter(e)); At(3.2f, () => Enter(d)); At(4.6f, () => Enter(f)); At(5.6f, () => { hunting = false; Attack(d); }); At(7.4f, () => Enter(g)); At(6.9f, () => Use(Dead(d) ? Nearest(me) : d)); At(7.6f, () => Hunt(true)); At(10.4f, () => { var n = Nearest(me); if (n != null) Use(n); });
            Stills(1.8f, 3.35f, 5.0f, 6.3f, 7.1f, 9.4f, 10.7f, 12.2f);
        }
        private static void Uses(Actor a, int first, int every) { a.NextUse = first; a.UseEvery = every; }
        private static Actor Tall(Actor a, float high) { if (a != null) a.Tall = high; return a; }

        // ---- b: a fight in the snow

        private void SnowField()
        {
            length = 15; Land(24, (x, y) => { float p = Mathf.Sqrt((x + 7) * (x + 7) + (y + 3) * (y + 3) * 1.6f) + 2.2f * Rough(x, y, 3, 4); if (p < 5.4f) return "Ice"; float h = Rough(x, y, 8, 2); return h > 0.62f ? "Snow White" : h > 0.30f ? "Snow" : "Snow Dark"; });
            Func<int, int, bool> free = (x, y) => (Mathf.Abs(x) > 8 || y > 7 || y < -12) && Mathf.Sqrt((x + 7) * (x + 7) + (y + 3) * (y + 3) * 1.6f) > 8.5f; Scatter(23, 3.4f, free, "Winter Tree Big", "Winter Tree Small", "Winter Rock", "Winter Drift", "Winter Tree Big", "Fir Tree 1"); Put("Winter Tree Big", 6, -8); Put("Winter Rock", 5, 1); Put("Winter Drift", 3, -10);
            var me = Hero("Huntress", "Eirwen", 1, 6, HuntressGear); me.Leash = 3; me.Home = new Vector2(CX + 0.6f, CY + 2);
            var warrior = Person("Warrior", "Hald", -2.6f, 3.6f, WarriorGear); var mystic = Person("Mystic", "Sunniva", 4, 5.4f, MysticGear); var sorc = Person("Sorcerer", "Idris", -4.6f, 6.4f, SorcererGear); warrior.Home += new Vector2(0, -4.4f); mystic.Home += new Vector2(0, -3); sorc.Home += new Vector2(0, -3); Uses(warrior, 1500, 6500); Uses(sorc, 3000, 3300); Uses(mystic, 2100, 7600);
            var big = Tall(Enemy(Cast(0, "Big Yeti"), 0.4f, -5.6f, 0, S(0, 1, 0, 1500, 1500)), 2.2f); var one = Tall(Enemy(Cast(1, "Mini Yeti"), -3.6f, -3.4f, 0, S(0, 1, 0, 1000, 1100)), 1.3f); var two = Tall(Enemy(Cast(1, "Mini Yeti"), 4, -3.2f, 0, S(0, 1, 0, 1000, 1500)), 1.3f); var hop = Tall(Later(Enemy(Cast(2, "Frostwood Hopper"), 7, -1.5f, 0, S(0, 3, 24, 1100, 4500))), 1.2f); var bat = Tall(Later(Enemy(Cast(3, "Snow Bat Mama"), 2.5f, 10, 0, S(3, 3, 22, 1200, 6200), S(1, 8, 45, 1800, 6600, 9))), 1.3f); var third = Tall(Later(Enemy(Cast(1, "Mini Yeti"), -7, -4.5f, 0, S(0, 1, 0, 900, 8000))), 1.3f);
            var last = Tall(Later(Enemy(Cast(0, "Big Yeti"), 3.4f, -6.5f, 0, S(0, 1, 0, 1500, 9600))), 2.2f); var pack = Tall(Later(Enemy(Cast(1, "Mini Yeti"), 6, -4, 0, S(0, 1, 0, 1000, 9900))), 1.3f); last.Speed = 2.2f; big.Speed = 1.9f; if (hop != null) hop.Speed = 4.2f; big.Loot = new[] { "Potion of Vitality", "Arctic Bow" }; big.Bag = "Loot Bag 6"; Watch(one); Go(0.8f, 3); At(0.7f, () => Attack(one)); At(1.3f, () => dodging = true); At(2.4f, () => Use(big.E.X, big.E.Y + 0.6f)); At(2.9f, () => Hunt(true)); At(4, () => Enter(hop)); At(5.7f, () => Enter(bat)); At(7, () => { hunting = false; Attack(bat); }); At(8.6f, () => Hunt(true)); At(7.4f, () => Enter(third)); At(8.6f, () => { Enter(last); Enter(pack); }); At(10.6f, () => { var n = Nearest(me); if (n != null) Use(n); });
            Stills(1.6f, 3.7f, 5.2f, 7.4f, 9.4f, 11.8f, 13.8f);
        }

        // ---- c: the beach, a quiet start of an adventure

        private void Beach()
        {
            length = 14.5f; zoom = 1.5f; Land(25, (x, y) => { float s = x + 9 + 3.4f * (Rough(0, y, 6, 3) - 0.5f) * 2; if (s < -3) return "Tropical Water Mid"; if (s < 0) return "Shallow Water"; if (s < 2.2f) return "Dark Sand"; float h = Rough(x, y, 7, 5) + x * 0.02f; return h > 0.86f ? "Light Grass" : h > 0.30f ? "Light Sand" : "Dark Sand"; });
            Scatter(24, 1.8f, (x, y) => x > 4 || x > -6 && y > 7 || x > -6 && y < -12, "Palm Tree", "Palm Tree", "Rock Brown", "Prickly Pear Cactus 1", "Succulent Plant 1", "Saguaro Cactus 1"); Put("Palm Tree", -4, -9); Put("Palm Tree", 4, -4); Put("Rock Brown", -5, 1); Put("Palm Tree", 3, 5);
            var me = Hero("Archer", "Wren", 0, 7, "Ironwood Bow;Iron Quiver;Bearskin Armor;Ring of Paramount Speed"); me.Leash = 2.4f; me.Home = new Vector2(CX, CY - 1); var friend = Person("Rogue", "Pike", 2.2f, 6.6f, "Silver Dagger;Cloak of Speed;Minotaur Hide Armor;Ring of Paramount Dexterity"); friend.Home += new Vector2(0.4f, -8); friend.Leash = 5; Uses(friend, 9300, 9000);
            var p1 = Enemy(Cast(0, "Pirate"), -1.4f, -2.6f, 0, S(0, 1, 0, 1000, 2500)); var p2 = Enemy(Cast(1, "Piratess"), 1.6f, -3.4f, 0, S(0, 1, 0, 1000, 2900)); var snake = Tall(Enemy(Cast(2, "Snake"), -3.4f, -1.4f, 0, S(0, 1, 0, 1200, 2700)), 0.5f); var crab = Tall(Later(Enemy(Cast(3, "Giant Crab"), -5.5f, -4.5f, 0, S(3, 1, 0, 800, 4600), S(4, 3, 18, 1600, 5300))), 1.1f); var s1 = Tall(Later(Enemy(Cast(4, "Poison Scorpion"), 3, -5, 0, S(0, 1, 0, 1100, 4200))), 0.5f); var s2 = Tall(Later(Enemy(Cast(4, "Poison Scorpion"), 4.6f, -4, 0, S(0, 1, 0, 1100, 4700))), 0.5f); var chief = Tall(Later(Enemy(Cast(5, "Bandit Leader"), 0.5f, -6.5f, 0, S(0, 1, 0, 700, 8300))), 1.4f); var b1 = Later(Enemy(Cast(6, "Bandit Enemy"), -1.6f, -6.9f, 0, S(0, 1, 0, 900, 8500))); var b2 = Later(Enemy(Cast(6, "Bandit Enemy"), 2.6f, -6.7f, 0, S(1, 1, 0, 900, 8800)));
            foreach (var x in cast) if (x.Foe) x.Speed = 1.7f; chief.Loot = new[] { "Golden Dagger", "Health Potion" }; chief.Bag = "Loot Bag 1"; Watch(-6, -6, 0.3f); Go(-0.4f, 3.6f, 0, 1); At(1.5f, () => Watch(p1)); At(2.3f, () => Attack(p1)); At(3.2f, () => Hunt(true)); At(3, () => { Enter(crab); Enter(s1); Enter(s2); }); At(4, () => Go(-0.6f, -0.2f)); At(4.8f, () => { hunting = false; Attack(crab); dodging = true; }); At(5.9f, () => Use(crab)); At(7, () => { Enter(chief); Enter(b1); Enter(b2); Hunt(true); }); At(9.2f, () => { if (!Dead(chief)) Use(chief); });
            fell = a => { if (a == chief) { After(900, () => { dodging = hunting = firing = false; Go(a.X - CX, a.Y - CY + 0.4f); }); After(2700, () => { Watch(-14, -3, 0.4f); Go(-6.4f, -2.2f); friend.Home = new Vector2(CX - 5, CY - 0.6f); }); } }; Stills(1.2f, 2.8f, 4.6f, 6.1f, 8.4f, 9.4f, 11.6f, 13.8f);
        }

        // ---- d: a dark room under the earth and who lives there

        private void Crypt()
        {
            length = 16; mapName = "Undead Lair"; mapTitle = "The Drowned Vault"; zoom = 1.3f; Func<int, int, bool> room = (x, y) => Mathf.Abs(x) <= 9 && y <= 8 && y >= -11 && !(Mathf.Abs(x) == 9 && (y == -11 || y == 8)) || Mathf.Abs(x) <= 1 && y <= 16 && y > 8;
            Land(26, (x, y) => { if (room(x, y)) return Mathf.Abs(x) <= 1 ? "Gothic Floor Slabs 2" : Rough(x, y, 3, 6) > 0.62f ? "Dark Cobblestone" : "Gothic Floor Slabs"; for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) if (room(x + i, y + j)) return "Dark Cobblestone"; return null; });
            for (int x = -11; x <= 11; x++) for (int y = -13; y <= 17; y++) { if (room(x, y)) continue; bool edge = false; for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) edge |= room(x + i, y + j); if (edge) Put((x + y * 3 & 7) == 0 && (Mathf.Abs(x) == 10 || y == -12) || y == 9 && Mathf.Abs(x) == 2 ? "Grey Torch Wall" : (x * 7 + y * 5 & 7) == 3 ? "Grey Wall Crack" : "Grey Wall", x, y); }
            foreach (int s in new[] { -1, 1 }) { Put("Grey Pillar", s * 5, 4); Put(s < 0 ? "Broken Grey Pillar" : "Grey Pillar", s * 5, -1); Put("Grey Pillar", s * 5, -6); Put("Big Candle", s * 3, -10); Put("Small Candle", s * 4, -10); Put("Big Candle", s * 8, 6); Put("Small Candle", s * 8, 0); } Put("Abyss Bones", -7, 2); Put("Abyss Bones", 4, -4); Put("Abyss Bones", 7, -8); Put("Rags", -3, 5);
            var me = Hero("Knight", "Brannoc", 0, 12, KnightGear); me.Leash = 3.4f; me.Home = new Vector2(CX, CY - 2); var priest = Person("Priest", "Ysolde", 0.6f, 13.6f, PriestGear); var wiz = Person("Wizard", "Corvane", -0.6f, 13.2f, WizardGear); var ass = Person("Assassin", "Sable", 0.1f, 14.8f, AssassinGear); priest.Home = new Vector2(CX + 2.6f, CY + 4); wiz.Home = new Vector2(CX - 3, CY + 3.4f); ass.Home = new Vector2(CX + 3.8f, CY + 1); foreach (var o in new[] { priest, wiz, ass }) { float side = o == priest ? 0.5f : o == wiz ? -0.5f : 0; o.Speed = 5; o.Way.Add(new Vector2(CX + side, CY + 10)); o.Way.Add(new Vector2(CX + side, CY + 7)); o.Way.Add(o.Home); } Uses(priest, 7000, 5000); Uses(wiz, 5200, 5200); Uses(ass, 4200, 6000);
            var boss = Tall(Enemy(Arg("-boss", Cast(0, "Lord Ruthven")), 0, -8.6f, 0, S(0, 5, 14, 900, 3200), S(1, 10, 36, 1600, 4000, 13), S(2, 4, 90, 2600, 6500, 22)), 1.8f); boss.Speed = 1.6f; boss.Loot = new[] { "Potion of Attack", "St. Abraham's Wand", "Chasuble of Holy Light" }; boss.Bag = "Loot Bag 6"; Ctx.World.QuestId = boss.Id;
            var l = new List<Actor>(); for (int i = 0; i < 4; i++) l.Add(Enemy(Cast(1, i % 2 == 0 ? "Lesser Bald Vampire" : "Vampire Bat"), i % 2 == 0 ? -6 + i * 4 : -4 + (i - 1) * 4, i % 2 == 0 ? -4.5f : -7, 0, i % 2 == 0 ? new[] { S(0, 3, 16, 1100, 3000 + i * 170) } : new[] { S(0, 1, 0, 700, 3000 + i * 120) })); foreach (var o in l) o.WaitUntil = 0;
            Watch(boss); haste = 0.15f; Go(0, 6.5f, 0, 1.4f, 0.4f, -1.6f); At(1.6f, () => Speak(boss, "Who carries a light into my house?")); At(2.4f, () => Attack(l[0])); At(3.4f, () => Hunt(true)); At(5.2f, () => { hunting = false; Attack(boss); dodging = true; me.Leash = 5.5f; me.Home = new Vector2(CX, CY - 4.4f); }); At(6.4f, () => Use(boss)); At(9.4f, () => { if (!Dead(boss)) Use(boss); });
            fell = a => { if (a == boss) { Close(3.8f); After(1100, () => { dodging = false; Go(a.X - CX, a.Y - CY + 0.6f); }); } }; Stills(1.5f, 3.6f, 5.8f, 6.6f, 8.8f, 10.6f, 12.8f);
        }

        // ---- e: the last moments of a long fight against one of the great ones

        private void Throne()
        {
            length = 17; mapName = "Oryx's Castle"; mapTitle = "The Red Hall"; zoom = 1.2f; Func<int, int, bool> room = (x, y) => x * x + (y + 2) * (y + 2) <= 12.4f * 12.4f || Mathf.Abs(x) <= 2 && y > 0 && y < 17;
            Land(27, (x, y) => { if (room(x, y)) { float r = Mathf.Sqrt(x * x + (y + 2) * (y + 2)); if (Mathf.Abs(x) <= 1 && y > 2 || r < 4.4f) return "Roman Rug"; return r < 5.4f || Mathf.Abs(x) == 2 && y > 2 ? "Castle Stone Floor Tile Dark" : "Castle Stone Floor Tile"; } for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) if (room(x + i, y + j)) return "Castle Stone Floor Tile Dark"; return null; });
            for (int x = -15; x <= 15; x++) for (int y = -17; y <= 18; y++) { if (room(x, y)) continue; bool edge = false; for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) edge |= room(x + i, y + j); if (edge) Put((x + y * 2 + 60) % 6 == 0 ? "CastleArch Wall Flame" : "Castle Brick Wall2", x, y); }
            for (int i = 0; i < 8; i++) { float a = (i + 0.5f) * Mathf.PI / 4; int x = Mathf.RoundToInt(Mathf.Cos(a) * 9), y = Mathf.RoundToInt(Mathf.Sin(a) * 9 - 2); if (y < 6 || Mathf.Abs(x) > 3) Put(i % 3 == 1 ? "Broken Red Pillar" : "Red Pillar", x, y); }
            var me = Hero("Paladin", "Aldous", 0, 6.4f, PaladinGear); me.Leash = 4; me.Home = new Vector2(CX, CY + 1.6f); var pr = Person("Priest", "Ysolde", 2.4f, 7, PriestGear); var ar = Person("Archer", "Tamsin", -3, 6, ArcherGear); var wa = Person("Warrior", "Hald", 3.6f, 3.4f, WarriorGear); var so = Person("Sorcerer", "Idris", -4.6f, 4, SorcererGear); var ni = Person("Ninja", "Kestrel", 5.4f, 0.6f, NinjaGear); wa.Home = new Vector2(CX + 2.4f, CY - 0.4f); ni.Home = new Vector2(CX + 4, CY - 3); pr.Home += new Vector2(0, -2.6f); Uses(pr, 3600, 4000); Uses(ar, 2100, 3000); Uses(wa, 1200, 6500); Uses(so, 3000, 3400); Uses(ni, 4200, 3500);
            var boss = Tall(Enemy(Arg("-boss", Cast(0, "Oryx the Mad God 2")), 0, -4.4f, 0), 2.2f); boss.Speed = 2; boss.Range = 6; boss.Near = 3.4f; boss.Home = new Vector2(CX, CY - 3); Health(boss, 20000);
            boss.Strikes = boss.Name == "Oryx the Mad God 2" ? new[] { S(0, 8, 45, 1500, 1500, 17), S(2, 3, 16, 1200, 2200), S(3, 3, 24, 2600, 3100), S(6, 5, 14, 3600, 5200) } : new[] { S(0, 8, 45, 1300, 1500, 17), S(1, 3, 20, 1700, 2600) }; boss.Loot = new[] { "Potion of Life", "Demon Blade", "Potion of Mana" }; boss.Bag = "Loot Bag 6";
            var m1 = Tall(Enemy(Cast(1, "Minion of Oryx"), -5, -5.6f, 0, S(0, 3, 12, 900, 2400)), 1.4f); var m2 = Tall(Enemy(Cast(1, "Minion of Oryx"), 5.4f, -6, 0, S(0, 3, 12, 900, 2800)), 1.4f); var m3 = Tall(Later(Enemy(Cast(1, "Minion of Oryx"), -2, 9.5f, 0, S(0, 3, 12, 800, 8800), S(1, 1, 0, 1700, 9400))), 1.4f);
            Watch(boss); Go(0, 3); At(0.5f, () => Speak(boss, "Is that all you brought?")); At(1.1f, () => Attack(boss)); At(1.5f, () => dodging = true); At(3.3f, () => Use(boss)); At(4.2f, () => Bomb(boss, me.E.X, me.E.Y, 3, 160, 0xFF3010)); At(6.2f, () => { foreach (var o in Friends(me, 20)) { } Bomb(boss, ar.E.X, ar.E.Y, 3, 140, 0xFF3010); }); At(8, () => Enter(m3)); At(9.4f, () => { if (m3 != null) Attack(m3); }); At(11, () => Attack(Dead(boss) ? Nearest(me) : boss)); At(12.3f, () => { if (!Dead(boss)) Use(boss); });
            fell = a => { if (a == boss) { Close(4.4f); After(1200, () => { dodging = false; Go(a.X - CX, a.Y - CY + 0.8f); }); } }; Stills(1.3f, 2.9f, 4.7f, 6.8f, 9.0f, 11.6f, 13.6f, 16f);
        }
        /// <summary>The fight is not young: so much is left of it.</summary>
        private static void Health(Actor a, int left) { int i = a.News.FindIndex(s => s.Type == StatType.Hp); if (i >= 0 && left < a.News[i].Int) { a.News[i] = Stat(StatType.Hp, left); a.ShownHp = left; } }

        // ---- f: the town

        private void Town()
        {
            length = 18; mapName = "Nexus"; mapTitle = "Lanternmere"; zoom = 1.5f; // a square of planks round a carpet, a canal on both sides, gardens beyond it, a street of stalls to the north
            Func<int, int, bool> canal = (x, y) => Mathf.Abs(x) >= 8 && Mathf.Abs(x) <= 10 && Mathf.Abs(y) > 1; Land(26, (x, y) => { if (canal(x, y)) return "Shallow Water"; if (Mathf.Abs(x) > 10 && Mathf.Abs(y) > 1) return Rough(x, y, 4, 8) > 0.5f ? "Bright Grass" : "Light Grass"; if (Mathf.Abs(y) <= 1 && Mathf.Abs(x) > 7) return "Wood Plank Floor"; if (x * x + (y - 1) * (y - 1) < 13) return "Roman Rug"; return Mathf.Abs(x) <= 1 ? "Wood Panel Floor" : "Wood Plank Floor"; });
            Scatter(25, 7, (x, y) => Mathf.Abs(x) > 11 && Mathf.Abs(y) > 2, "Cherry Tree", "Landscaped Tree", "Pink Flowers", "White Flowers", "Cherry Tree", "Green Bush 2", "Pink Flowers"); foreach (int s in new[] { -1, 1 }) foreach (int y in new[] { -9, -4, 6 }) Put("AN StrLi On", s * 7, y); foreach (int s in new[] { -1, 1 }) { Put("Wooden Bench", s * 5, 5); Put("Landscaped Tree", s * 5, 7); Put("Landscaped Tree", s * 6, -6); Put("Landscaped Tree", s * 3, 10); Put("Wooden Bench", s * 3, 9); Put("Castle Pot", s * 6, 4); Put("Castle Pot", s * 5, -12); Put("Pink Flowers", s * 6, 8); Put("White Flowers", s * 5, 8); } Put("Weapon Rack", 7, 1); Put("Ghost Ship Crate", -7, 1); Put("Table", 4, 7);
            Put("Market Object", -4, -4); Put("Tailor", 4, -4); Put("Money Changer", -5, -8); Put("SkillTree Object", 5, -8); Put("Vault Portal", -3, -13); Put("Glowing Realm Portal", 0, -14, Words(StatType.Name, "Hollowmoor (42/85)")); Put("Guild Hall Portal", 3, -13);
            StatValue[] Sells(string item, int price, int left) => new[] { Stat(StatType.MerchandiseType, ItemType(item)), Stat(StatType.MerchandisePrice, price), Stat(StatType.MerchandiseCurrency, 1), Stat(StatType.MerchandiseCount, left), Stat(StatType.MerchandiseMinsLeft, 40), Stat(StatType.MerchandiseDiscount, 0), Stat(StatType.MerchandiseRankReq, 0) }; Put("Merchant", -6, -1, Sells("Bow of Covert Havens", 320, 3)); Put("Merchant", -6, 2, Sells("Robe of the Elder Warlock", 280, 5)); Put("Merchant", 6, -1, Sells("Sword of Acclaim", 340, 2)); Put("Merchant", 6, 2, Sells("Tome of Holy Guidance", 260, 4));
            var me = Hero("Priest", "Ysolde", 0, 6.6f, PriestGear); var trader = Person("Trickster", "Fenn", 1.5f, -0.6f, TricksterGear); trader.Peace = true;
            var walk = new[] { Person("Knight", "Brannoc", -4, -10, KnightGear), Person("Huntress", "Eirwen", 3, -11, HuntressGear), Person("Rogue", "Pike", 12, 0, RogueGear), Person("Sorcerer", "Idris", -12, 0.6f, SorcererGear) }; float[][] ways = { new[] { -4.7f, -2, -4.6f, 4, -1.6f, 7.2f, -4.6f, 4, -4.7f, -2, -2.6f, -9 }, new[] { 2.6f, -5, 4.8f, -1.5f, 5, 3.6f, 1.6f, 7, 5, 3.6f, 4.8f, -1.5f, 2.6f, -10 }, new[] { 7, 0.2f, 5, -2.4f, -4.9f, -2.6f, -11, 0.2f, -4.9f, -2.6f, 5, -2.4f, 12, 0 }, new[] { -5, 0.4f, -4.9f, -2.8f, -1.4f, -7, 4, -6.6f, -1.4f, -7, -4.9f, -2.8f, -12, 0.6f } };
            for (int i = 0; i < walk.Length; i++) { walk[i].Peace = true; walk[i].Loop = true; walk[i].Speed = 2.6f + i * 0.35f; for (int k = 0; k < ways[i].Length; k += 2) walk[i].Way.Add(new Vector2(CX + ways[i][k], CY + ways[i][k + 1])); }
            var talk1 = Person("Paladin", "Aldous", -2.4f, 1.2f, PaladinGear); var talk2 = Person("Necromancer", "Morwick", -3.5f, 0.2f, NecroGear); var show = Person("Wizard", "Corvane", 2.6f, 3.4f, WizardGear); var watch = Person("Archer", "Tamsin", 4, 2.6f, ArcherGear); var ninja = Person("Ninja", "Kestrel", 0.8f, -5.4f, NinjaGear); foreach (var o in new[] { talk1, talk2, show, watch, ninja }) o.Peace = true;
            At(0, () => { Turn(talk1, -2.4f); Turn(talk2, 0.7f); Turn(watch, 2.6f); Turn(ninja, 1.6f); Turn(show, 1.9f); Turn(trader, 1.9f); }); Watch(-3, 0.6f, 0.75f); haste = 0.3f; Go(-0.4f, 4.4f); At(0.8f, () => Speak(talk1, "The road north is clear again.")); At(3.2f, () => Speak(talk2, "Clear of what?")); At(2.4f, () => { Watch(show); Ability(show, show.E.X + 1.6f, show.E.Y + 1.4f); }); At(5, () => { Watch(trader); Go(0.7f, 1.3f, 0.5f, 0.3f); });
            At(5.6f, () => Speak(trader, "Dagger for a dagger. Fair?")); At(7.2f, () => { TradeItem I(string n, bool give) { int t = ItemType(n); return new TradeItem { Item = t, SlotType = t < 0 ? 0 : data.Object(t).SlotType, Tradeable = t >= 0, Included = give, ItemData = "" }; } TradeItem[] Bag(params string[] n) => Enumerable.Range(0, 12).Select(i => I(i >= 4 && i - 4 < n.Length ? n[i - 4] : null, false)).ToArray(); Ctx.Packets.Raise(new TradeStart { MyItems = Bag("Spirit Dagger", "Potion of Defense", "Potion of Attack"), YourName = trader.Name, YourItems = Bag("Dagger of Foul Malevolence", "Prism of Phantoms", "Coral Silk Armor") }); });
            At(9, () => Ctx.Packets.Raise(new TradeChanged { Offer = Enumerable.Range(0, 12).Select(i => i == 4).ToArray() })); At(11.6f, () => { Ctx.Packets.Raise(new TradeDone { Code = 0, Description = "" }); Speak(trader, "Pleasure doing business."); }); At(12.2f, () => { Watch(ninja); Go(0.2f, -2.8f); Ability(show, show.E.X + 1.6f, show.E.Y + 1.2f); }); At(14, () => Use(me.E.X, me.E.Y - 0.6f)); At(15, () => { Watch(0, -14, 0.9f); Go(0.5f, -8, 0, -12.6f); });
            Stills(1.6f, 3.0f, 6.4f, 9.6f, 12.4f, 14.3f, 15.9f, 17.4f);
        }

        /// <summary>He turns the way people do: with half a step.</summary>
        private static void Turn(Actor a, float way) { a.Way.Clear(); a.Way.Add(new Vector2(a.X + Mathf.Cos(way) * 0.3f, a.Y + Mathf.Sin(way) * 0.3f)); }

        // ---- g: every class and what it can do

        private void Abilities()
        {
            var acts = new (string job, string gear)[] { ("Wizard", WizardGear), ("Priest", PriestGear), ("Archer", ArcherGear), ("Rogue", RogueGear), ("Warrior", WarriorGear), ("Knight", KnightGear), ("Paladin", PaladinGear), ("Assassin", AssassinGear), ("Necromancer", NecroGear), ("Huntress", HuntressGear), ("Mystic", MysticGear), ("Trickster", TricksterGear), ("Sorcerer", SorcererGear), ("Ninja", NinjaGear) };
            const float each = 3; length = acts.Length * each + 0.5f; zoom = 1.75f; Land(22, (x, y) => { float r = Mathf.Sqrt(x * x + y * y) + 1.6f * Rough(x, y, 3, 9); return r < 6.4f ? "Light Cobblestone" : r < 8.6f ? "Grey Dirt" : r < 9.6f ? "Dark Grass" : Rough(x, y, 6, 3) > 0.45f ? "Light Grass" : "Grass"; }); Scatter(21, 5, (x, y) => x * x + y * y > 110, "Fir Tree 1", "Tree A", "Rock Grey", "Green Bush 3", "White Flowers", "Tree B", "Fir Tree 3"); Put("Dummy", -5, -3); Put("Target", 5, -3); Put("Weapon Rack", -3, -5); Put("Weapon Rack", 3, -5);
            var me = Hero(acts[0].job, "Wayfarer", 0, 1.7f, acts[0].gear); var others = acts.Skip(1).Select(a => Person(a.job, "Wayfarer", 0, 1.7f, a.gear)).ToArray(); var gear = new List<StatValue[]> { me.News.ToArray() }; bool Worn(StatValue s) => s.Type >= StatType.Inventory0 && s.Type < StatType.Inventory4; var shared = me.News.Where(s => !Worn(s)).ToArray(); foreach (var o in others) { gear.Add(shared.Concat(o.News.Where(Worn)).ToArray()); o.X = CX + 0.4f * (Array.IndexOf(others, o) % 7 - 3); Later(o); }
            string[] marks = { "Ogre Warrior", "Orc King", "Cyclops King" }; var foes = new List<Actor>(); for (int i = 0; i < 3; i++) { var f = Tall(Enemy(Cast(i, marks[i]), -2.1f + i * 2.1f, -1.5f - (i == 1 ? 0.4f : 0), 60000), 1.4f); f.Peace = true; f.Speed = 0; f.Still = true; foes.Add(f); } Watch(foes[1]);
            var t = new List<float>(); for (int i = 0; i < acts.Length; i++)
            {
                int k = i; float at = i * each; if (i > 0) At(at, () => { float x = CX, y = CY + 1.7f; going.Add(me.Id); Say(); me.Def = data.Object(acts[k].job); me.Ills.Clear(); coming.Add(new NewObject { ObjectType = me.Def.Type, Status = new ObjectStatus { ObjectId = me.Id, Pos = new WorldPos(x, y), Stats = gear[k] } }); Say(); me.ShownHp = 820; me.Def = me.E.Def; Ready(); quarry = null; });
                At(at + 0.35f, () => Attack(foes[1])); At(at + 1.15f, () => { quarry = null; firing = false; if (k == 1) { Hurt(me, 240, null); } }); At(at + 1.45f, () => { Tell(me, acts[k].job, 0xFFE9B0); Use(foes[1].E.X, foes[1].E.Y + 0.2f); }); t.Add(at + 0.8f); t.Add(at + 1.75f); t.Add(at + 2.2f);
            }
            Stills(t.ToArray());
        }

        // ---- h: eye to eye with them

        /// <summary>A test more than a show (docs/BUGS.md, 3): the four of the dungeon Illusion and six images of theirs, breathing: another size at every tick, and shots that stay ten seconds.</summary>
        private void Illusion()
        {
            length = float.TryParse(Arg("-long"), out float far) ? far : 16; Land(22, (x, y) => (x + y & 3) == 0 ? "Dark Cobblestone" : "Grey Dirt"); var me = Hero("Knight", "Brannoc", 0, 7, KnightGear); me.Home = new Vector2(CX, CY + 7); me.Leash = 2;
            string[] who = { "Breathing Encounter", "Smashing Encounter", "Flying Encounter", "Shadow Encounter" }; var all = new List<Actor>(); int dense = int.TryParse(Arg("-dense"), out int d) ? d : 1;
            for (int i = 0; i < 10; i++) { float turn = i * 0.628f; var a = Enemy(who[i % 4], 6.5f * Mathf.Cos(turn), -1 + 4.6f * Mathf.Sin(turn), 0, S(1, 8 * dense, 45f / dense, 800, 700 + i * 90, 11), S(3, 4 * dense, 90f / dense, 600, 900 + i * 70, -17)); if (a == null) continue; a.Still = true; all.Add(a); }
            for (int t = 5; t < length * 5; t++) { int k = t; At(t * 0.2f, () => { for (int i = 0; i < all.Count; i++) all[i].News.Add(Stat(StatType.Size, 150 + (int)(75 * Mathf.Sin(k * 0.37f + i * 1.3f)))); }); }
            Watch(0, 1, 0.4f); Stills(3, 6, 9, 12, 15);
        }

        private void Row()
        {
            string list = Arg("-cast", "Medusa,Minotaur,Skeleton King,Ogre Warrior,Hellhound,Lich,Orc King,Demon Warrior,Night Elf King,Werewolf,Black Den Spider,White Demon"); var names = list.Split(',').Select(s => s.Trim()).ToArray(); const float each = 1.7f, apart = 2.1f; int pairs = names.Length; // all on the side the sun shines on
             length = 1.6f + names.Length * each + 1.2f; zoom = 1.9f;
            float top = 6 - pairs * apart; for (int y = 6; y > top; y -= 7) Put("Broken Grey Pillar", -3, y); Land(27, (x, y) => Mathf.Abs(x) <= 1 ? "Dark Cobblestone" : Rough(x, y, 5, 4) > 0.58f ? "Grey Dirt" : "Dark Grass"); Scatter(26, 5, (x, y) => Mathf.Abs(x) > 5, "Tree Leafless", "Rock Grey", "Tree Dead", "Dead Bush 2", "Cross", "Broken Grey Pillar"); for (int y = 5; y > top - 3; y -= 5) { Put("Grey Pillar", -4, y); Put("Grey Pillar", 4, y); }
            var me = Hero("Knight", "Brannoc", 0, 8.4f, KnightGear); me.News.Add(Stat(StatType.Speed, 5)); var all = new List<Actor>(); for (int i = 0; i < names.Length; i++) { var a = Enemy(names[i], 2.1f, 5.2f - i * apart, 0); if (a == null) continue; a.Peace = a.Still = true; a.Tall = 1.4f; all.Add(a); } haste = 0.26f; Watch(0, top, 0.7f);
            var t = new List<float>(); for (int i = 0; i < all.Count; i++) { var a = all[i]; float at = 1 + i * each; bool left = a.X < CX; At(at, () => { Watch(a.X - CX, a.Y - CY, 0.72f); Go(left ? 0.15f : -0.1f, a.Y - CY + 0.45f); }); At(at + 0.55f, () => { a.E.Facing = Mathf.Atan2(me.E.Y - a.E.Y, me.E.X - a.E.X); a.E.AttackAngle = a.E.Facing; if (all.IndexOf(a) % 3 == 1) { a.E.AttackStart = Ctx.Now; a.E.AttackPeriod = 400; } }); t.Add(at + 1.25f); } At(1 + all.Count * each, () => { Watch(0, -20, 0.8f); Go(0, Mathf.Max(top - 1, -23)); }); t.Add(length - 0.6f); Stills(t.ToArray());
        }

        // ---- i: how it ends

        private void Death()
        {
            length = 14.2f; Land(24, (x, y) => { float h = Rough(x, y, 6, 7); return h > 0.62f ? "Rock" : h > 0.34f ? "Dark Grass" : "Grey Dirt"; }); Scatter(23, 3.4f, (x, y) => Mathf.Abs(x) > 7 || y > 7 || y < -11, "Dead Fir Tree 2", "Fir Tree 2", "Rock Grey", "Tree Leafless", "Fir Tree 1"); Put("Rock Grey", 5, -6); Put("Dead Fir Tree 4", -6, -5);
            var me = Hero("Sorcerer", "Idris", 0, 4.6f, SorcererGear); me.Leash = 2.4f; me.Home = new Vector2(CX, CY + 2.4f); me.Potions = 1; var friend = Person("Warrior", "Hald", -1.8f, 0.8f, WarriorGear); friend.Leash = 2; friend.Home = new Vector2(CX - 1.6f, CY - 1.2f); friend.Potions = 0; var far = Person("Priest", "Ysolde", 3.8f, 5, PriestGear); far.Leash = 2.4f; Uses(far, 3000, 60000); Uses(friend, 1400, 9000);
            var a = Tall(Enemy(Cast(0, "Minotaur"), -1.4f, -5.4f, 5200, S(0, 3, 14, 900, 1200)), 1.9f); var b = Tall(Enemy(Cast(1, "White Demon"), 3, -7, 6000, S(0, 3, 20, 700, 1500)), 1.6f); var c = Tall(Enemy(Cast(2, "Medusa"), -5, -7.4f, 7000, S(0, 5, 10, 1000, 1900)), 1.7f); a.Target = friend; b.Target = me;
            Watch(a); At(0.8f, () => Attack(a)); At(1.2f, () => dodging = true); At(2.6f, () => Use(a)); At(4.2f, () => { friend.Mortal = true; hunting = false; Watch(friend); firing = false; }); At(5, () => { if (!Dead(friend)) Hurt(friend, combat.HpLeft(friend.E), a); }); At(5.2f, () => Speak(far, "Hald is down!")); At(6.4f, () => Hunt(true)); At(7.4f, () => { far.Peace = true; far.Way.Add(new Vector2(CX + 7, CY + 12)); far.Speed = 5; a.Target = c.Target = me; }); At(8.2f, () => { if (!Dead(quarry)) Use(quarry); });
            At(10.2f, () => { me.Mortal = true; }); At(11, () => { if (!Dead(me)) Hurt(me, Math.Max(1, combat.HpLeft(me.E)), Nearest(me)); });
            fell = who => { if (who != me) return; string by = (Nearest(me) ?? b).Def.Name; Ctx.Packets.Raise(new Text { Name = "", ObjectId = -1, NumStars = -1, BubbleTime = 0, Recipient = "", Message = "Idris died at level 20, killed by " + by, CleanText = "", NameColor = 0, TextColor = 0 }); After(1600, () => Thing("Gravestone 5", me.E.X, me.E.Y, Words(StatType.Name, me.Name))); };
            Stills(1.8f, 3.2f, 4.7f, 5.3f, 6.1f, 9.2f, 11.1f, 11.6f, 13.6f);
        }

        // ---- j: great ones who become something else in the middle of the fight

        /// <summary>The server changes somebody's picture (AltTexture); with strikes, he also fights another way from now on.</summary>
        private void Look(Actor a, int picture, params Strike[] strikes) { if (Dead(a)) return; a.News.Add(Stat(StatType.AltTexture, picture)); Debug.Log($"theatre: {T:F2} s, {a.Def.Id} shows picture {picture}"); if (strikes == null || strikes.Length == 0) return; foreach (var k in strikes) k.Next += Ctx.Now; a.Strikes = strikes; }
        private void Changes()
        {
            length = 31; zoom = 1.05f; Land(24, (x, y) => { float q = Mathf.Sqrt(x * x + (y + 1) * (y + 1)); return q < 9.6f ? q > 7.6f ? "Castle Stone Floor Tile" : "Light Cobblestone" : Rough(x, y, 6, 5) > 0.5f ? "Light Grass" : "Grass"; }); Scatter(23, 4, (x, y) => x * x + (y + 1) * (y + 1) > 130, "Cherry Tree", "Tree A", "Rock Grey", "White Flowers", "Fir Tree 1", "Green Bush 2");
            for (int i = 0; i < 10; i++) { float w = (i + 0.5f) * Mathf.PI / 5; Put(i % 4 == 1 ? "Broken Grey Pillar" : "Grey Pillar", Mathf.RoundToInt(Mathf.Cos(w) * 8.6f), Mathf.RoundToInt(Mathf.Sin(w) * 8.6f - 1)); }
            var me = Hero("Wizard", "Corvane", 0, 4.6f, WizardGear); me.Leash = 2.6f; me.Potions = 9; me.Home = new Vector2(CX, CY + 2.2f); var pal = Person("Paladin", "Aldous", -3.2f, 1.6f, PaladinGear); var pr = Person("Priest", "Ysolde", 2.8f, 5.2f, PriestGear); var hu = Person("Huntress", "Eirwen", 4.4f, 2.4f, HuntressGear); pal.Leash = 3; pr.Leash = hu.Leash = 2.4f; Uses(pr, 6000, 4500); Uses(pal, 3000, 6500);
            Actor Great(string name, float y) { var a = Tall(Enemy(name, 0.4f, y, 0), 2.2f); a.Speed = 1.5f; a.Range = 5.4f; a.Near = 3.6f; a.Home = new Vector2(CX, CY - 3); return a; }
            var one = Great(Cast(0, "Oryx the Mad God 3"), -3.4f); var two = Later(Great(Cast(1, "Archbishop Leucoryx"), -3.6f)); var three = Later(Great(Cast(2, "LH Malus 2"), -3.6f)); Health(one, 200000); Health(two, 90000); Health(three, 90000);
            void End(Actor a) { if (!Dead(a)) Hurt(a, combat.HpLeft(a.E), me); } void Steps(float at, Actor a, params int[] pictures) { for (int i = 0; i < pictures.Length; i++) { int p = pictures[i]; At(at + i * 0.25f, () => Look(a, p)); } }
            Watch(one); At(0.8f, () => { Attack(one); dodging = true; }); At(1, () => Look(one, 0, S(4, 3, 18, 1300, 200), S(8, 6, 60, 2400, 900, 19)));
            Steps(2, one, 2, 4, 6, 8, 6, 4, 2, 0); At(4.6f, () => Look(one, 1, S(34, 3, 18, 1200, 700), S(39, 6, 60, 2400, 1300, 19))); Steps(5.8f, one, 3, 5, 7, 9, 5, 1);
            At(7.8f, () => { Look(one, 11); one.Strikes = new Strike[0]; }); At(9.4f, () => Look(one, 19, S(5, 4, 90, 420, 200, 21))); Steps(10, one, 20, 21, 22, 19, 20, 21, 22, 19); At(12.6f, () => Look(one, 73, S(45, 3, 26, 1300, 700), S(38, 6, 60, 2100, 1200, 11))); Steps(13.8f, one, 74, 75, 73); At(16, () => End(one));
            At(16.8f, () => Enter(two)); At(17.1f, () => { hunting = false; Attack(two); Look(two, 0, S(4, 3, 20, 1300, 700), S(5, 8, 45, 2100, 1100, 13)); }); At(18.6f, () => Look(two, 2)); At(18.9f, () => Look(two, 0)); At(20, () => Look(two, 1, S(18, 3, 20, 1300, 700), S(6, 8, 45, 1900, 1000, 17))); At(23, () => End(two));
            At(23.8f, () => Enter(three)); At(24.1f, () => { hunting = false; Attack(three); Look(three, 0, S(5, 3, 24, 1300, 700), S(0, 3, 20, 1900, 1200)); }); Steps(25.2f, three, 2, 3, 4, 5, 3, 0); At(27, () => Look(three, 1, S(6, 3, 24, 1400, 700), S(3, 6, 60, 2000, 1100, 21))); At(30, () => End(three));
            Stills(1.8f, 2.6f, 3.1f, 4.5f, 4.75f, 5.1f, 6.6f, 7.95f, 8.7f, 9.55f, 10.6f, 12.5f, 12.75f, 13.5f, 16.3f, 18, 19.9f, 20.15f, 21.6f, 25.7f, 26.9f, 27.15f, 28.6f, 30.4f);
        }
    }
}
