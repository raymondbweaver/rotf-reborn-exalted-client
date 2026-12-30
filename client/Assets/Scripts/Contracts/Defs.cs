using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace RotfReborn
{
    /// <summary>One &lt;Object&gt; of the game XML. Anything without a field here is read from Xml. The data part fills these; add fields as you need them.</summary>
    public sealed class ObjectDef
    {
        public int Type; public string Id, DisplayId, Class; public XElement Xml;
        /// <summary>Color says the XML has a &lt;Color&gt;; ColorRgb is its value, -1 without one (ObjectProperties.color_).</summary>
        public bool IsPlayer, IsEnemy, IsItem, Static, OccupySquare, FullOccupy, EnemyOccupySquare, ProtectFromGroundDamage, ProtectFromSink, DrawOnGround, NoMiniMap, Flying, Color;
        public int MinSize = 100, MaxSize = 100, ShadowSize = 100, SlotType, Tier = -1; public float Z, AngleCorrection, Rotation;
        /// <summary>AngleCorrection is in radians, Rotation in degrees, as ObjectProperties has them. HitSound and DeathSound have Character's defaults filled in.</summary>
        public string HitSound, DeathSound, Model, Sheet; public int SheetIndex;
        public Dictionary<int, ProjectileDef> Projectiles = new Dictionary<int, ProjectileDef>();
        public string Name => string.IsNullOrEmpty(DisplayId) ? Id : DisplayId;

        // the rest of ObjectProperties
        public bool DrawUnder, Wind, Teleporter, OnMiniMap, IsChest, IsQuest, ForceDamageIndicator, ShowName, DontFaceAttacks, DontFaceMovement;
        public int ColorRgb = -1, MiniMapColor = 0xFF0000, SizeStep = 5, HealthBar, ShadowColor, BloodColor = 0xFF0000; public float BloodProb;
        public string OldSound, SetName;
        /// <summary>&lt;Sound id="n"&gt;, or null without any.</summary>
        public Dictionary<int, string> Sounds;
        public bool WhileMovingSet, WhileMovingFlying; public float WhileMovingZ;
        public bool IsBook; public string BookName, BookTitle, BookDescription;

        // what the GameObject constructor reads
        public int MaxHitPoints = 200, Defense, Tex1, Tex2; public bool NoHealth, StunImmune, ParalyzeImmune, SlowImmune, DazedImmune, StasisImmune, Invincible;
        /// <summary>The item types a player's or container's slots take, or null.</summary>
        public int[] SlotTypes;

        /// <summary>ObjectLibrary.typeToTextureData_, typeToTopTextureData_ (null without &lt;Top&gt;) and ObjectProperties.portrait_ (null without one).</summary>
        public TextureDef Texture, Top, Portrait;
        /// <summary>Null when the object has none. Play them with ObjectAnimation.</summary>
        public AnimationDef[] Animations, DeathAnimations;

        public bool Soulbound, DropTradable, Rare, Legendary, Epic;

        private static readonly Random random = new Random();
        /// <summary>ObjectProperties.getSize: the size before the server names one; picked at random between MinSize and MaxSize.</summary>
        public int RollSize() => MinSize == MaxSize ? MinSize : MinSize + random.Next(Math.Max(1, (int)((MaxSize - MinSize) / (double)SizeStep))) * SizeStep;
    }

    public sealed class ProjectileDef
    {
        public int BulletType; public string ObjectId; public XElement Xml;
        public int Lifetime, MinDamage, MaxDamage, Size = -1; public float Speed, Magnitude = 3, Amplitude, Frequency = 1;
        public bool MultiHit, PassesCover, ArmorPiercing, ParticleTrail, Wavy, Parametric, Boomerang, FaceDir;

        public bool NoRotation;
        /// <summary>The ConditionEffect ids a hit gives, or null. Index in the AIR client's ConditionEffect.effects_; 0 for a name it does not know.</summary>
        public int[] Effects;
        public int ParticleTrailIntensity = -1, ParticleTrailLifetime = -1, ParticleTrailColor = 0xFF00FF;
        /// <summary>0 none, else 1..12 (ProjectileProperties.easingFromName).</summary>
        public int Easing;
        /// <summary>The SpeedProfile's times, speeds and distance so far, or null.</summary>
        public double[] ProfileTime, ProfileSpeed, ProfileDistance;

        /// <summary>ProjectileProperties.getProgress: how far along its path a shot is after this share (0..1) of its life.</summary>
        public double Progress(double t)
        {
            if (t < 0) t = 0; else if (t > 1) t = 1;
            if (ProfileTime == null) return Ease(Easing, t);
            int i = 0;
            while (i < ProfileTime.Length - 2 && t > ProfileTime[i + 1]) i++;
            double span = ProfileTime[i + 1] - ProfileTime[i], into = t - ProfileTime[i];
            double speed = span > 0 ? ProfileSpeed[i] + (ProfileSpeed[i + 1] - ProfileSpeed[i]) * (into / span) : ProfileSpeed[i];
            return ProfileDistance[i] + into * (ProfileSpeed[i] + speed) / 2;
        }

        public static double Ease(int easing, double t)
        {
            const double back = 1.70158, back1 = back + 1;
            switch (easing)
            {
                case 1: return t * t;
                case 2: return 1 - (1 - t) * (1 - t);
                case 3: return t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;
                case 4: return t * t * t;
                case 5: return 1 - Math.Pow(1 - t, 3);
                case 6: return t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
                case 7: return 1 - Math.Cos(t * Math.PI / 2);
                case 8: return Math.Sin(t * Math.PI / 2);
                case 9: return -(Math.Cos(Math.PI * t) - 1) / 2;
                case 10: return 1 + back1 * Math.Pow(t - 1, 3) + back * Math.Pow(t - 1, 2);
                case 11: return back1 * t * t * t - back * t * t;
                case 12: return t == 0 || t == 1 ? t : Math.Pow(2, -10 * t) * Math.Sin((t * 10 - 0.75) * 2.0943951023931953) + 1;
                default: return t;
            }
        }
    }

    public sealed class GroundDef
    {
        public int Type; public string Id; public XElement Xml;
        public bool NoWalk, Push, Sink, Sinking, SameTypeEdgeMode, RandomOffset, HasEdge; public int MinDamage, MaxDamage, BlendPriority = -1, CompositePriority;
        public float Speed = 1, SlideAmount, XOffset, YOffset; public string Animate; public float AnimateDx, AnimateDy;

        public string DisplayId;
        /// <summary>The tile's picture; its edge, corner and inner corner over a neighbour (null without &lt;Edge&gt;...), and the layer over it (null without &lt;Top&gt;).</summary>
        public TextureDef Texture, Edge, Corner, InnerCorner, Top;
        /// <summary>"Wave", "Flow" or null, as Animate.</summary>
        public string TopAnimate; public float TopAnimateDx, TopAnimateDy;
        /// <summary>GroundLibrary.getColor, 0xRRGGBB: the minimap's colour, &lt;Color&gt; or the picture's most common one.</summary>
        public int MapColor;
    }

    /// <summary>The AIR client's TextureDataConcrete: which picture something shows. ISprites.Of turns it into a sprite.</summary>
    public sealed class TextureDef
    {
        /// <summary>The sheet and the cell; with Animated, the character. Sheet is null when there is no local picture (RemoteTexture, or none).</summary>
        public string Sheet; public int Index; public bool Animated;
        public string MaskSheet; public int MaskIndex;
        /// <summary>RandomTexture: one of these by the object's id or the tile's place. Null otherwise.</summary>
        public TextureDef[] Random;
        /// <summary>AltTexture by its id, or null.</summary>
        public Dictionary<int, TextureDef> Alt;
        public EffectDef Effect;

        /// <summary>TextureData.getTexture: the one of Random this seed (the object's id) shows, itself without Random.</summary>
        public TextureDef Pick(int seed)
        {
            var t = this;
            while (t.Random != null && t.Random.Length > 0) t = t.Random[(seed & int.MaxValue) % t.Random.Length];
            return t;
        }

        /// <summary>GameObject.setAltTexture: itself for 0, null for an id it does not have (the object then keeps what it shows).</summary>
        public TextureDef AltOrSelf(int id) => id == 0 ? this : Alt != null && Alt.TryGetValue(id, out var t) ? t : null;
    }

    /// <summary>EffectProperties: the particles an object gives off.</summary>
    public sealed class EffectDef
    {
        public string Id, Particle, BitmapFile; public uint Color, Color2; public int Size, RangeX, RangeY, Amount, BitmapIndex;
        public float Cooldown, Rate, Speed, SpeedVariance, Spread, Life, LifeVariance, Rise, RiseVariance, RiseAcc, ZOffset, MinRadius, MaxRadius;
    }

    /// <summary>AnimationData: frames shown one after the other, every Period ms.</summary>
    public sealed class AnimationDef { public float Prob = 1; public int Period, PeriodJitter; public bool Sync; public int[] Times; public TextureDef[] Frames; }

    /// <summary>ParticleProperties of the particles XML.</summary>
    public sealed class ParticleDef { public string Id; public TextureDef Texture; public int Size = 100; public float Z, Duration; public AnimationDef[] Animations; }

    /// <summary>A character skin as ParseSkinsXmlCommand reads it.</summary>
    public sealed class SkinDef { public int Type, ClassType, UnlockLevel, Cost, SheetIndex; public string Name, Sheet; public bool Is16x16, Hidden, MultiClass; public ObjectDef Object; }

    /// <summary>A map region (RegionLibrary).</summary>
    public sealed class RegionDef { public int Type; public string Id; public uint Color; }

    /// <summary>One node of the skill tree (desc/NodeAttributes).</summary>
    public sealed class SkillNodeDef
    {
        public int Id, Amount; public string NodeType, AddType, Stat; public bool IsMain, IsBig; public List<MainBoost> MainBoosts = new List<MainBoost>(); public XElement Xml;
        public sealed class MainBoost { public string Type, Stat; public int Value; }
    }

    /// <summary>One object's running animation (objects/animation/Animations). Make one per object that has Animations or DeathAnimations.</summary>
    public sealed class ObjectAnimation
    {
        private static readonly Random random = new Random();
        private readonly AnimationDef[] animations; private int[] nextRun;
        private AnimationDef running; private int frame, frameStart, seed; private bool seeded;

        public ObjectAnimation(AnimationDef[] defs) { animations = defs; }

        /// <summary>The picture to show now instead of the object's own, or null for its own. For ISprites.Of(picture, seed).</summary>
        public TextureDef At(int now, out int seedOut) => At(now, false, out seedOut);
        /// <summary>The same for a DeathAnimation, which stays on its last frame.</summary>
        public TextureDef AtDeath(int now, out int seedOut) => At(now, true, out seedOut);

        private TextureDef At(int now, bool death, out int seedOut)
        {
            if (nextRun == null)
            {
                nextRun = new int[animations.Length];
                for (int i = 0; i < nextRun.Length; i++) { var a = animations[i]; nextRun[i] = a.Sync ? Whole(now, a) : now + Period(a) + (int)(200 * random.NextDouble()); }
            }
            if (running != null)
            {
                var t = Running(now); seedOut = seed;
                if (t != null) return t;
                if (death && frame >= running.Frames.Length - 1) return running.Frames[running.Frames.Length - 1];
                running = null;
            }
            for (int i = 0; i < nextRun.Length; i++)
            {
                if (now <= nextRun[i]) continue;
                var a = animations[i]; int start = nextRun[i];
                nextRun[i] = a.Sync ? Whole(now, a) + a.Period : now + Period(a);
                if (a.Prob != 1 && random.NextDouble() > a.Prob || a.Frames.Length == 0) continue;
                running = a; frame = 0; frameStart = start; seeded = false;
                var t = Running(now); seedOut = seed; return t;
            }
            seedOut = 0; return null;
        }

        private TextureDef Running(int now)
        {
            while (now - frameStart > running.Times[frame])
            {
                if (frame >= running.Frames.Length - 1) return null;
                frameStart += running.Times[frame]; frame++; seeded = false;
            }
            if (!seeded) { seed = random.Next(100); seeded = true; }
            return running.Frames[frame];
        }

        private static int Whole(int now, AnimationDef a) => a.Period <= 0 ? now : now / a.Period * a.Period;
        private static int Period(AnimationDef a) => a.PeriodJitter == 0 ? a.Period : a.Period - a.PeriodJitter + (int)(2 * random.NextDouble() * a.PeriodJitter);
    }

    /// <summary>
    /// An .obj model (engine3d/Model3D) as its flat faces, in tiles: x east, y south, z up, the middle of the object's tile at 0, 0.
    /// u runs right and v down the picture, as in the AIR client; both may leave 0..1 (the picture repeats).
    /// </summary>
    public sealed class ModelDef
    {
        public sealed class Face
        {
            /// <summary>x, y, z and u, v of each corner, in the order the file winds them.</summary>
            public float[] Corners, Uv;
            /// <summary>Drawn in plain colour instead of the picture (the material's name starts with "Solid").</summary>
            public bool Solid;
            public int Count => Corners.Length / 3;
        }
        public string Name; public Face[] Faces;
    }
}
