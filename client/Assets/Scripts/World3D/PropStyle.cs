using System;
using System.Collections.Generic;
using RotfReborn.Magic;

namespace RotfReborn.World3D
{
    /// <summary>The shapes that PropForms knows how to build. None: the poured cushion.</summary>
    public enum PropForm : byte
    {
        None, Broad, Pads, Blossom, Fir, DeadFir, XmasTree, Palm, Bare, Trunk, Bush, Twigs, Tuft, Weed, Flower, Fern, Pine, Cactus, Pear, Mushroom, Coral, Corn, Stump, Log, Pumpkin, Lotus, Vine, Sticks, Thorn, Branch,
        Rock, Menhir, Crystal, Ice, Drift, Heap, Grave, Statue, Pillar, Toro, Bones, Treasure, Spikes, Ember, Shell,
        Candle, Candelabra, Stand, Brazier, Campfire, StreetLamp, PostLamp, HandLamp, Barrel, Pot, Cans, Table, Stool, Chair, Book, Books, Lectern, Chest, Sign, Fence, Door, Rack, Target, Dummy, Gift, Snowman, Cane, Lolly, Bauble, Star, House, Tent, Umbrella, Lounger, Hay, Bale, Basket, Egg, Blade, Tool, Cage, Tank, Globe, Wardrobe, Relief,
        Deer, Sleigh, Clock, Angel, Sweet, Carousel, Machine, Snowflake, Heart, Bells, Boat, Armor, Spire, Fountain, Meadow, Lilypad, Fallen, Bag, Gate, Oval, Vortex, Doors, Crate, Stall, Alchemy, Relic, SnowGlobe, Saucer, VinePumpkin, Display, Ware, Column, Bars, Banner, Notice, Anvil, Cart, Toy,
    }

    /// <summary>Sorts the game's standing objects into forms by name. No Unity in it, so tests can run over all of them.</summary>
    public static class PropStyle
    {
        // Names whose words say little, or whose random pictures are different things: a form for each picture, in their order. * is anything; "SN" stands for the summer Nexus's four times of day.
        private const string table = @"
Broad,Broad,Fir=lod Big Trees|Big Trees
Broad,Palm,Bush,Palm=Jungle Tree Big|Thicket Tree Big|SN J T B
Bush,Fern,Palm=Jungle Plant Unbreakable|Thicket Plant Unbreakable|SN J Pl Ub
Fern,Flower,Flower=Jungle Plant|SN J Pl
Fir,Broad,Broad,Bare=Winter Tree Big
Fir,Twigs,Twigs,Broad=Winter Tree Small
Bush,Bush,Bush,Flower=Magic Woods Decor
Grave=TN Gravestone|HN Stn Mmts*|Holloween Gravestone|Cross|Japanese Stone Monument|Temple Stone Monument|Japanese Mossy Gravestones|Gravestone
Broad=Bella Tree A|Bella Tree C|Tree A|Tree B|Tree Jungle|Landscaped Tree|Apple Tree|Magic Woods Tree|GOR Tree|ASG Object*|AN BTr*|AN Tr|Japanese Prayer Tree|SC Purple Obj|TM Grass Obj|Arena Dead Tree|ASG Tree Obj|Candy Small Tree
Pads=Japanese Trees*|Japanese Tree Mini*|AI Malogia*
Blossom=Sakura Tree Mid|Sakura Tree Small|Sakura Tree Big|Cherry Tree
Branch=Sakura Tree Floating Branch*
Trunk=Sakura Tree Huge Trunk|Sakura Tree Big Trunk
Fir=Bella Tree B|Fir Tree|Small Fir Tree|SN Cu T|XN WF Fir Tree|Xmas Ent Tree|XN FurTree*
DeadFir=Dead Fir Tree
XmasTree=SW Xmas Tree*|XN Evergreen*
Palm=Palm Tree*|SN P T|SN P T C|SP Tree|GL OLFlamefeather Trees
Bare=Tree Leafless|Tree Dead|Death Tree|HN Dd Tr|XN GB Tree*|XN Tree Lights*|XN WF Tree Wide|XN WF Tree Narrow|XN WF Tree Ugly|XN Ice Tree|Ice Crystal Tree|FB Grass Obj|FB Water Obj|CM Choco Obj|Sakura Tree Sapling
Thorn=GL OLFrostwood|GL OLSplinterspire Rock|GL OSSplinterspire Rock|RB Water Obj|RB Grass Obj|GL OLFlamefeather Bush|SC White Obj|Infested pD Blockade|ASG Tp Obj|GL OSFlamefeather Grass
Sticks=Japanese Sticks|O3 Arrow|XN WF Herb Small
Bush=Bush|Shrub|Large Green Bush|Large Light Green Bush|Large Yellow Bush|Green Bush|Light Green Bush|Yellow Bush|Bella Bush*|Hanami Grass|Japanese Temple Grass|Magic Woods Bush*|XN Mistletoe|AN Br*|Earthy Bush*|XN WF Bush Tall|XN WF Bush Berries*
Twigs=Dead Bush|Large Dead Bush|XN GB Bush*|XN Bush Lights*|XN WF Bush|XN Dry Bush*|XN WF Herb Big|AN Dd Gr|HN Dd Gr|HN Dd Gr dk|ASG Rock Obj
Tuft=Jungle Grass*|Thicket Grass*|Pond Grass|Hanami Big Sharp Plant|Hanami Plant|* Dd Gr Sm*|SN J Gs|SN F Pt|SN Fr Pt|BB Egg Grass|Death Grass|XN Dry Grass*|GL OSFrostwood
Weed=Seaweed|CR Reef Weed*
Flower=Hanami Flower|Magic Woods Flower*|Candy Happy Flower|SN Fl|SN Sf|Jungle Flower*|SN J Fl Br|GOR Flower|GOR Bush|Bella Plant*|ASG Flower Obj|Death Flower|Perennial*
Fern=Succulent Plant
Pine=SN Cc
Cactus=Saguaro Cactus|Small Saguaro Cactus|Egypt Plant
Pear=Prickly Pear*
Mushroom=*Mushroom|AN Shrm|SN Fr Sr
Coral=Coral|CR * Coral|XN Ice Coral*
Corn=Corn|SN Gr C
Stump=*Tree Stump|SN Fr Sp|XN WF Tree Base|XN WF Tree Axe
Log=XN WF Tree Log|XN WF Tree Branch
Pumpkin=Pumpkin|HN Ppk
Lotus=Pond Lotus Flower
Rock=Rock Grey|Rock Brown|OceanRock|Jungle Rock|SN J Rk|Winter Rock|Japanese Rocks|Japanese Rock Big|Zen rock|Pond Rocks*|Patty Rocks|LOD * Rock*|Earthy Red Rock*|GL OLSplinterspire Water|SP Rock|SP Little Water Rock|CR Reef Rock*|Magic Woods Stone*|AN Rc*|HN Rc*|Treasure Rocks|Ancient Ruins Decor|EH Chunk|SG Dark Small Obj|SG Dark Big Obj|SG White*|SN FC|Candy Marshmallo|Lightning Totem Rubble|Spider Junk|ASG Rock*|Candy Jelly Bean|GL OSFlamefeather Dirt
Menhir=Road Marker
Crystal=CC * Crystal|Crystal *|Candy RockCandy|GL OSSplinterspire Grass|GL OLSplinterspire Grass|GL OSSplinterspire Water
Ice=XN Ice Crystal*|XN Ice Rocks|XN Ice Spiral|Ice Crystal Rock|XN Ice Tower*
Drift=Winter Drift|XN Snow Pile|GL OSSnowplains|GL OLSnowplains|XN Snowman
Heap=DS Dirt Pile|SN F Ia
Pillar=Grey Pillar*|Purple Pillar|Blue Pillar|Red Pillar|DS Pillar|Infested Parasite Pillar|Broken * Pillar|Ancient Ruins Pillars|LH Broken Pillar|GOR Pole|SW Pillar*|XN Mistletoe Column
Toro=Japanese Shrine Lantern*|Temple Lantern|Japanese Shrine|Arena Grave Stones
Bones=*Bones|HN Bns*|LH Remains|O3 Laying Skeleton|Ancient Ruins Deadcor
Treasure=Treasure Pile|Treasure Chests|O3 Treasure Pile
Spikes=Iron Deathspike|Jungle Spear
Shell=SN Bh Sh
Candle=Big Candle|Small Candle|Ghost Small Candle|LH Big Candle|LH Small Candle|Library Candle Small
Candelabra=*Candelabra|Library Candle Medium|Library Candle Big
Stand=Temple*Candle Stand*|HN Cdl|XN Bengal*
Brazier=*Brazier|Magic Blue Flame
Campfire=SNN Fa|EH Big S*
StreetLamp=AN StrLi*|SW Lantern Outdoor|XN Lantern Outdoor*|Hanami Lantern
PostLamp=GC Wooden*|CC Wooden*|XN Ice Lantern*
HandLamp=SW Lantern Black|SW Lantern Red|SW Lantern White|XN Lantern*|SN L|HN Lp
Barrel=XN Barrel*|GC Container|CC Container
Pot=Castle Pot|Arena Cauldron|HN WH Pt*|SN F Bk
Cans=SN Mk Tk
Table=XN Table*|Arena Spell Table
Stool=GhostShip Stool|SN F Ch|XN Bar Stool|HN WH Chr|XN Chair
Crate=Ghost Ship Crate|SN Cr
Chair=XN Chair Tall|SW Rocking Chair|LH Cult Prop2
Book=Library Small Book|Library Big Book|Library Open Book
Books=Library Book Stack
Lectern=Guild Register|Guild Chronicle|pD Book
Chest=*Chest*|Mystery Box
Sign=SP Sign 2|SP Sign 3|XN GB Sign|XN GB CCane Sign|High Sign
Fence=SP Sign 1|SP Sign 4|SP Wooden thing 1
Door=SP Wooden thing
Rack=*Weapon Rack|GhostShip Weapons|Katana Stand
Target=Target|O3 Target
Dummy=Dummy|O3 Dummy
Gift=XN Gift*|SW Toy Present
Snowman=Winter Snowman*
Cane=SW Candy Canes|XN GB CCane*|XN GB Red|CM Candy Obj
Lolly=Candy Peppermint Tree*|XN GB Lolipop|CM Choco Water Obj|XN Ice Lolipops
Bauble=XN Decor Ball*|SW Toy Ball|XN Ice Sphere
Star=SW Star Lightsource*|XN Star Large|XN Stars
House=XN GB House*|XN GBhouse S|Xmas Ent House|XN WF Shack
Tent=SN B T|XN Tent
Umbrella=Beach Umbrella|SN Bh Ub
Lounger=SN Bh Ch*
Hay=Arena Hay Stack
Bale=SN RP
Basket=BB Egg Basket*|XN Orange Basket
Egg=BB Colored Eggs*|SN CC Eg|Spider Egg Prop|XN Ice Egg
Blade=Arena Discarded*
Tool=*Pickaxe|HN WH Brm|SN F Fk
Cage=SW Golden Cage|LH Cult Prop5|LH Cult Prop6
Tank=EH * Tank
Globe=SW Snowglobe|SW Toy Snow Globe
Wardrobe=Armoire|Tailor|Guild Hall Upgrade|LH Cult Prop1|LH Cult Prop3|LH Cult Prop4|LH Cult Prop7|LH Cult Prop8|LH Cult Prop9
Deer=SW Lantern Reindeer*|XN GB Deer*
Sleigh=XN Sleigh*
Clock=XN Floor Clock
Angel=XN Angel*
Sweet=XN GB IC*|XN GB Cookie|XN GB Smore|XN GB Biscuit
Carousel=XN Carousel
Spire=Stalagmite|lod Stalagmite
Fountain=White Fountain|Winter Fountain Frozen|Winter Fountain Snowy|Halloween Fountain
Meadow=White Flowers*|Pink Flowers|Jungle Flowers Solid|Jungle Ground Flowers|Candy Ground Flowers|Earth Blue Flowers|Thicket Flowers Solid|Ice Flower
Lilypad=Large Lilypads|Small Lilypads|AI Forax Lily Pad|Magic Woods Lily Pad|Pond Lotus Leaf
Fallen=Holloween Leaves*|Sakura Petals Fallen*|Japanese Tree Fallen Leaves*
Snowflake=XN Snowflake*
Heart=XN Ccane Heart
Bells=XN Bells|XN Bow Small|XN Bow Ccane
Boat=XN Boat
Armor=Armor Stand|O3 Armor Stand
Machine=O3 Iron Maiden|O3 Torture Device|O3 Guillotine
Column=Arena Column*|Arena Stone Column|Candy * Column *|Library * Pillar|Dragon Totem|XMAS Dragon Totem|SW Peppermint Column|SW Fancy Column|SW * Col L|SW * Col R|* Gt Plr*|HN WH WdPl|O3 Wall Column *|O3 Dark Wall Column *|O3 Light Wall Column *|Fortune Pillar
Bars=Gate|Gate 2|AN Gt *|HN Gt L|HN Gt M|HN Gt R|HN Gt Rt *|HN GtD *|* CC G|* CC G Rt|* Cw H G|* Cw H G Rt
Banner=O3 B Banner|O3 D Banner|O3 G Banner|O3 L Banner|O3 O Banner|AoOLute Banner
Notice=BulletinBoard|Guild Board|HN WH RtnSign|Onsen Sign
Anvil=Anvil
Cart=* Minecart
Toy=SW Toy *
Candle=Candlelight *|High Candlelight *
Treasure=lod Golden Loot|lod Large Golden Loot
Egg=LOD * Egg *
Statue=Bella * Statue|Arena Statue|destnex * Grave|Statue of Oryx|Statue Oryx Intro|HN Stt*|*Jizo Statue|Komainu*|XN Ice *|ASG Grey Obj|Tomb Statue*";

        // For everything else: the first group with a word in the name wins.
        private static readonly (PropForm form, string words)[] groups =
        {
            (PropForm.None, "invisible controller umbrella"), (PropForm.Stump, "stump"), (PropForm.Blossom, "sakura cherry blossom"), (PropForm.XmasTree, "xmas evergreen"), (PropForm.Fir, "fir pine conifer spruce"), (PropForm.Palm, "palm"), (PropForm.Bare, "leafless"), (PropForm.Broad, "tree oak"),
            (PropForm.Mushroom, "mushroom shroom fungus"), (PropForm.Coral, "coral"), (PropForm.Weed, "seaweed weed kelp"), (PropForm.Cactus, "cactus"), (PropForm.Bush, "bush shrub hedge"), (PropForm.Flower, "flower rose tulip lily"), (PropForm.Fern, "fern plant succulent"), (PropForm.Tuft, "grass reed"),
            (PropForm.Grave, "gravestone grave tombstone tomb"), (PropForm.Statue, "statue idol gargoyle bust"), (PropForm.Pillar, "pillar column"), (PropForm.Crystal, "crystal gem"), (PropForm.Rock, "rock stone boulder rubble"), (PropForm.Bones, "bone skeleton skull remains"), (PropForm.Treasure, "treasure"), (PropForm.Drift, "snowdrift drift"),
            (PropForm.Candelabra, "candelabra chandelier"), (PropForm.Candle, "candle"), (PropForm.Stand, "torch"), (PropForm.Brazier, "brazier"), (PropForm.Campfire, "campfire bonfire"), (PropForm.StreetLamp, "lamp streetlight"), (PropForm.HandLamp, "lantern"),
            (PropForm.Barrel, "barrel keg"), (PropForm.Pot, "pot cauldron urn vase"), (PropForm.Crate, "crate box"), (PropForm.Chest, "chest"), (PropForm.Table, "table desk"), (PropForm.Chair, "chair throne"), (PropForm.Stool, "stool bench"), (PropForm.Books, "book books"), (PropForm.Wardrobe, "shelf bookshelf wardrobe"),
            (PropForm.Sign, "sign"), (PropForm.Fence, "fence"), (PropForm.Rack, "rack"), (PropForm.Gift, "present gift"), (PropForm.Snowman, "snowman"), (PropForm.Pumpkin, "pumpkin"), (PropForm.Dummy, "dummy"), (PropForm.Target, "target"), (PropForm.Cage, "cage"), (PropForm.Tent, "tent"), (PropForm.Bag, "bag"),
        };
        private static readonly Dictionary<string, PropForm> wordForm = new Dictionary<string, PropForm>(); private static readonly Dictionary<string, PropForm[]> exact = new Dictionary<string, PropForm[]>(); private static readonly List<(string pattern, PropForm[] forms)> open = new List<(string, PropForm[])>();
        static PropStyle()
        {
            foreach (var g in groups) foreach (string w in g.words.Split(' ')) if (!wordForm.ContainsKey(w)) wordForm[w] = g.form;
            foreach (string line in table.Split('\n'))
            {
                int k = line.IndexOf('='); if (k < 0) continue; var forms = Array.ConvertAll(line.Substring(0, k).Split(','), s => (PropForm)Enum.Parse(typeof(PropForm), s.Trim()));
                foreach (string p in line.Substring(k + 1).Trim().Split('|')) if (p.IndexOf('*') >= 0) open.Add((p, forms)); else exact[p] = forms;
            }
        }

        /// <summary>id, class of the XML; which: the number of its random picture. sure: this very name is in the table.</summary>
        public static PropForm Of(string id, string kind, int which, out bool sure)
        {
            sure = true; id = id ?? ""; if (id.StartsWith("SNN Fa")) return PropForm.Campfire; if (id.StartsWith("SNS ") || id.StartsWith("SNN ") || id.StartsWith("SNR ")) id = "SN " + id.Substring(4);
            switch (kind)
            {
                case "Portal": case "GuildHallPortal": return Gate(id); case "OneWayContainer": case "ClosedGiftChest": case "ClosedVaultChest": return PropForm.Chest; case "Sign": case "SpiderWeb": return PropForm.None;
                case "Container": if (id.Contains("Bag") || id.EndsWith("Loot")) return PropForm.Bag; break;
                case "MarketNPC": return PropForm.Stall; case "PotionStorage": return PropForm.Alchemy; case "SkilltreeNPC": return PropForm.Relic; case "StarforceNPC": return which == 3 ? PropForm.SnowGlobe : which == 2 ? PropForm.VinePumpkin : PropForm.Saucer; case "RunemasterNPC": case "FortuneTeller": case "DailyLoginRewards": case "QuestRewards": case "CharacterChanger": case "NameChanger": case "YardUpgrader": case "ArenaGuard": case "PetUpgrader": case "MoneyChanger": return PropForm.None;
            }
            string bare = id.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9').TrimEnd(); if (exact.TryGetValue(id, out var f) || exact.TryGetValue(bare, out f)) return f[Math.Min(Math.Max(0, which), f.Length - 1)];
            foreach (var o in open) if (Like(id, 0, o.pattern, 0)) return o.forms[Math.Min(Math.Max(0, which), o.forms.Length - 1)];
            sure = false; int best = int.MaxValue; foreach (string w in ShotStyle.Words(id)) if (wordForm.TryGetValue(w, out var g)) best = Math.Min(best, Array.FindIndex(groups, x => x.form == g)); return best == int.MaxValue ? PropForm.None : groups[best].form;
        }
        private static readonly Dictionary<int, PropForm> known = new Dictionary<int, PropForm>();
        /// <summary>The same for a kind, remembered; only for the main thread.</summary>
        public static PropForm Of(ObjectDef d) { if (!known.TryGetValue(d.Type, out var f)) known[d.Type] = f = Of(d.Id, d.Class, 0, out bool sure) is var g && (sure || d.Model == null && !d.DrawOnGround) ? g : PropForm.None; return f; }
        private static bool Like(string s, int i, string p, int j)
        {
            while (j < p.Length) { if (p[j] == '*') { for (int k = s.Length; k >= i; k--) if (Like(s, k, p, j + 1)) return true; return false; } if (i >= s.Length || s[i] != p[j]) return false; i++; j++; } return i == s.Length;
        }

        private static PropForm Gate(string id)
        {
            if (id.Contains("Wormhole") || id.Contains("Void") || id == "The Inner Workings Portal") return PropForm.Vortex; if (id.StartsWith("Glowing") || id == "Random Realm Portal" || id == "Battle Nexus Portal" || id == "Pet Yard Portal" || id == "The Machine Portal") return PropForm.Oval;
            if (id == "Vault Portal" || id == "Arena Portal" || id.StartsWith("GH") || id.StartsWith("Guild Hall")) return PropForm.Doors; if (id == "Santa Portal" || id == "SW Portal") return PropForm.House; return PropForm.Gate;
        }
        /// <summary>Objects with a flat-faced model of their own keep it, but for these; and of what lies flat on the ground only these grow.</summary>
        public static bool Instead(PropForm f, bool flat) => flat ? f == PropForm.Meadow || f == PropForm.Lilypad || f == PropForm.Fallen : f == PropForm.Pillar || f == PropForm.Fountain || f == PropForm.Crate || f == PropForm.Pumpkin || f == PropForm.Spire || f == PropForm.Column || f == PropForm.Bars || f == PropForm.Notice;
        /// <summary>Forms that turn their front to whoever looks; the others stand in the world as they grew.</summary>
        public static bool Faces(PropForm f)
        {
            switch (f)
            {
                case PropForm.Stall: case PropForm.Alchemy: case PropForm.SnowGlobe: case PropForm.VinePumpkin: case PropForm.Display: case PropForm.Banner: case PropForm.Notice: case PropForm.Snowflake: case PropForm.Heart: case PropForm.Bells: case PropForm.Armor: case PropForm.Deer: case PropForm.Sleigh: case PropForm.Clock: case PropForm.Angel: case PropForm.Sweet: case PropForm.Machine: case PropForm.Statue: case PropForm.Grave: case PropForm.Gate: case PropForm.Oval: case PropForm.Doors: case PropForm.Vortex: case PropForm.Chest: case PropForm.Sign: case PropForm.Fence: case PropForm.Door: case PropForm.Rack: case PropForm.Target: case PropForm.Dummy: case PropForm.House: case PropForm.Tent: case PropForm.Lectern: case PropForm.Wardrobe:
                case PropForm.Snowman: case PropForm.Pumpkin: case PropForm.Star: case PropForm.Relief: case PropForm.Lolly: case PropForm.Cane: case PropForm.Candelabra: case PropForm.Tank: case PropForm.PostLamp: case PropForm.Chair: case PropForm.Lounger: case PropForm.Bag: case PropForm.Books: case PropForm.Book: case PropForm.Table: case PropForm.Globe: case PropForm.Tool: case PropForm.Basket: return true;
            }
            return false;
        }
        /// <summary>How much wider and higher a thing stands when seen from the ground, where walls are 1.8 times as high.</summary>
        public static UnityEngine.Vector2 Grown(PropForm f)
        {
            switch (f) { case PropForm.Broad: case PropForm.Pads: case PropForm.Blossom: case PropForm.Palm: case PropForm.Bare: case PropForm.Trunk: return new UnityEngine.Vector2(1.35f, 1.65f); case PropForm.Fir: case PropForm.DeadFir: case PropForm.XmasTree: return new UnityEngine.Vector2(1.18f, 1.70f); case PropForm.Gate: case PropForm.Oval: case PropForm.Doors: return new UnityEngine.Vector2(1.15f, 1.45f); case PropForm.Stall: case PropForm.Alchemy: return new UnityEngine.Vector2(1.0f, 1.12f); case PropForm.SnowGlobe: case PropForm.Saucer: case PropForm.VinePumpkin: return UnityEngine.Vector2.one; case PropForm.Column: case PropForm.Pillar: case PropForm.House: case PropForm.StreetLamp: case PropForm.PostLamp: case PropForm.Statue: case PropForm.Fountain: case PropForm.Spire: return new UnityEngine.Vector2(1.05f, 1.45f); case PropForm.Branch: return new UnityEngine.Vector2(1.2f, 2.4f); }
            return new UnityEngine.Vector2(1, f == PropForm.Meadow || f == PropForm.Lilypad || f == PropForm.Fallen || f == PropForm.Tuft || f == PropForm.Bag ? 1 : 1.15f);
        }
        /// <summary>Tall enough to hide a fighter: it thins out in front of the player.</summary>
        public static bool Tall(PropForm f) => f == PropForm.Broad || f == PropForm.Pads || f == PropForm.Blossom || f == PropForm.Fir || f == PropForm.DeadFir || f == PropForm.XmasTree || f == PropForm.Palm || f == PropForm.Bare || f == PropForm.Trunk || f == PropForm.Branch || f == PropForm.House || f == PropForm.Pillar || f == PropForm.Column || f == PropForm.Banner || f == PropForm.Statue || f == PropForm.Umbrella;
    }
}
