using System.Collections.Generic;

namespace RotfReborn.Data
{
    /// <summary>What the AIR client loads and in which order: EmbeddedData.groundFiles and objectFiles, EmbeddedAssets.models_, ConditionEffect.effects_.</summary>
    public static class DataFiles
    {
        // A later file replaces an object or tile of the same type.
        public static readonly string[] Grounds = (@"
            GroundCXML parasiteDenGroundCXML iceCaveGroundCXML stPatricksGroundCXML hanaminexusGroundCXML theMachineGroundCXML mountainTempleGroundCXML
            oryxHordeGroundCXML battleOryxGroundCXML summerNexusGroundCXML autumnNexusGroundCXML xmasNexusGroundCXML epicHiveGroundCXML lostHallsGroundCXML
            santaWorkshopGroundCXML magicWoodsGroundCXML cnidarianReefGroundCXML secludedThicketGroundCXML cursedLibraryGroundCXML lairOfDraconisGroundCXML
            alienInvasionGroundCXML crystalCaveGroundCXML fungalCavernGroundCXML innerWorkingsGroundCXML oryxSanctuaryGroundCXML archbishopGroundCXML
            ancientRuinsGroundCXML CustomGrounds").Split(Blank, System.StringSplitOptions.RemoveEmptyEntries);

        public static readonly string[] Objects = (@"
            CustomItems CustomProj CustomEntities CustomObjects ProjectilesCXML EquipKeysCXML EquipSkinsCXML EquipTestCXML EquipCXML DyesCXML TextilesCXML
            PermapetsCXML TokenCXML GraveStonesCXML WillemTestingCXML TTestingCXML BTestingCXML STestingCXML MTestingCXML KTestingCXML PlayersCXML ContainersCXML
            ObjectsCXML PortalsCXML TestingObjectsCXML StaticObjectsCXML TutorialObjectsCXML TutorialMonstersCXML AlliesCXML HeroesCXML PlayersZombiesCXML PetsCXML
            NPCsCXML ShoreCXML LowCXML MidCXML HighCXML MountainsCXML EncountersCXML ArenaCXML OryxCastleCXML TombOfTheAncientsCXML SpriteWorldCXML UndeadLairCXML
            OceanTrenchCXML ForbiddenJungleCXML OryxChamberCXML OryxChickenChamberCXML OryxWineCellarCXML ManorOfTheImmortalsCXML PirateCaveCXML SnakePitCXML
            SpiderDenCXML AbyssOfDemonsCXML GhostShipCXML MadLabCXML CaveOfAThousandTreasuresCXML CandyLandCXML HauntedCemeteryCXML ForestMazeCXML EpicForestMazeCXML
            EpicPirateCaveCXML EpicSpiderDenCXML NexusDestroyedCXML MiniDungeonHubCXML LairOfDraconisCXML LairOfShaitanCXML ShattersCXML BelladonnaCXML
            PuppetMasterCXML iceCaveObjectsCXML TheHiveCXML ToxicSewersCXML PuppetMasterEncoreCXML IceTombCXML PermaFrostLordCXML parasiteDenObjectsCXML
            stPatricksObjectCXML buffedBunnyObjectCXML theMachineObjectsCXML hanaminexusObjectCXML mountainTempleObjectCXML oryxHordeObjectsCXML
            battleOryxObjectsCXML summerNexusObjectCXML autumnNexusObjectsCXML xmasNexusObjectsCXML epicHiveObjectsCXML lostHallsObjectsCXML santaWorkshopObjectsCXML
            magicWoodsObjectsCXML cnidarianReefObjectsCXML secludedThicketObjectsCXML eventChestObjectsCXML cursedLibraryObjectsCXML lairOfDraconisObjectsCXML
            lairOfShaitanObjectsCXML alienInvasionObjectsCXML crystalCaveObjectsCXML fungalCavernObjectsCXML innerWorkingsObjectsCXML oryxSanctuaryObjectsCXML
            oryxSanctuaryUObjectsCXML archbishopObjectsCXML archbishopObjectsMenCXML ancientRuinsObjectsCXML SkinsCXML").Split(Blank, System.StringSplitOptions.RemoveEmptyEntries);

        /// <summary>Model name in the XML = file in Models/.</summary>
        public static readonly Dictionary<string, string> Models = Pairs(@"
            Japanese Sign=japaneseSign | Monster Tank1=monsterTank1Embed_ | Monster Tank2=monsterTank2Embed_ | Monster Tank3=monsterTank3Embed_ |
            Monster Tank4=monsterTank4Embed_ | GasEmitter=gasEmitter_ | Lab Tank=labTankEmbed_ | Tesla=teslaEmbed_ | CloningVat=cloningVatEmbed_ |
            Crate=crateEmbed_ | ThreeSideCube=threeSideCubeEmbed_ | Squatty3Side=squatty3Side_ | Cube=cubeEmbed_ | Big Cube=bigcubeEmbed_ |
            Ico=icosahedronEmbed_ | Octa=octahedronEmbed_ | Pyramid=pyramidEmbed_ | Tetra=tetrahedronEmbed_ | Dodec=dodecahedronEmbed_ | Pillar=pillarEmbed_ |
            Broken Pillar=brokenPillarEmbed_ | Tower=towerEmbed_ | Obelisk=obeliskEmbed_ | Table=tableEmbed_ | Table Edge=tableEdgeEmbed_ | Sign=signEmbed_ |
            Web=webEmbed_ | Candy Col Broken=candyColBrokenEmbed_ | Candy Col Whole=candyColWholeEmbed_ | Column One and a Half=columnOneAndHalfEmbed_ |
            Two High Wall=twoHighWall_ | Candy Doughnut 1=candyDoughnut1Embed_ | Candy Doughnut 2=candyDoughnut2Embed_ | Candy Doughnut 3=candyDoughnut3Embed_ |
            Candy Doughnut 4=candyDoughnut4Embed_ | Gate=newGateEmbed_ | Gate Entry=newGateEntryEmbed_ | Gate Entry 2=newGateEntry2Embed_ |
            Gate End 1=newGateEnd1Embed_ | Gate End 2=newGateEnd2Embed_ | Monument 1=newMonument1Embed_ | Monument 2=newMonument2Embed_ |
            Monument 3=newMonument3Embed_ | Large Monument 1=largeMonument1Embed_ | Large Monument 2=largeMonument2Embed_ |
            Large Monument 3=largeMonument3Embed_ | Jacko=jackoEmbed_ | Column=templeColumnEmbed_ | Oryx Wall=oryxWallWholeEmbed_ |
            Four High Wall=fourBlockWallEmbed_ | Light Shaft=lightShaftEmbed_ | Light Shaft Quad=lightShaftQuadEmbed_ | Pet Upgrader Obj=petUpgrader_ |
            Oryx Cage=oryxCage_ | Oryx Hung Cage=oryxCageHung_ | Oryx Door=oryxDoor_ |");

        /// <summary>The name's place in this list is what a projectile's ConditionEffect becomes.</summary>
        public static readonly string[] ConditionEffects =
        {
            "Nothing", "Dead", "Quiet", "Weak", "Slowed", "Sick", "Dazed", "Stunned", "Blind", "Hallucinating", "Drunk", "Confused", "Stun Immune", "Invisible",
            "Paralyzed", "Speedy", "Bleeding", "Armor Broken Immune", "Healing", "Damaging", "Berserk", "Paused", "Stasis", "Stasis Immune", "Invincible",
            "Invulnerable", "Armored", "Armor Broken", "Hexed", "Ninja Speedy", "Unstable", "Darkness", "Slowed Immune", "Dazed Immune", "Burning Immune",
            "Paralyzed Immune", "Petrify", "Petrify Immune", "Curse", "Curse Immune", "HP Boost", "MP Boost", "Att Boost", "Def Boost", "Spd Boost", "Vit Boost",
            "Wis Boost", "Dex Boost", "Silenced", "Exposed", "Energized", "HP Debuff", "MP Debuff", "Att Debuff", "Def Debuff", "Spd Debuff", "Vit Debuff",
            "Wis Debuff", "Dex Debuff", "Inspired", "Burning",
        };

        private static char[] Blank => new[] { ' ', '\r', '\n' };
        private static Dictionary<string, string> Pairs(string s)
        {
            var d = new Dictionary<string, string>();
            foreach (string p in s.Split('|')) { int at = p.IndexOf('='); if (at > 0) d[p.Substring(0, at).Trim()] = p.Substring(at + 1).Trim(); }
            return d;
        }
    }
}
