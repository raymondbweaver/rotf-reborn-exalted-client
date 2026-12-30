using System;
using System.Collections.Generic;
using System.Xml.Linq;
using RotfReborn.Data;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>What the drawing keeps for one entity: the drawing half of objects/GameObject and its kinds.</summary>
    public sealed class ObjectView
    {
        public enum Kinds { Plain, Player, Wall, DoubleWall, ConnectedWall, CaveWall, Stalagmite, Web, Sign, Portal, Container, Merchant }

        public readonly Entity E; public readonly ObjectDef Def; public readonly Kinds Kind;
        public Square Square; public bool Drawn, Shadow;
        /// <summary>posS_: where it stands (z 0) and where its picture's foot is, in map units.</summary>
        public Vector2 Ground, Foot; public int SortValue; public float Z; public bool Flying;
        /// <summary>The top left corner and size of the sprite of this frame (vS_).</summary>
        public Rect Sprite; internal Picture Shown; internal float ShownGrown; internal int ShownIn = -1; // what was drawn of it last, and in which frame
        /// <summary>The health bar's slower second bar, 0 to 1.</summary>
        public float ShownHp = -1;
        /// <summary>Where it last set down a foot, and which.</summary>
        public float StepX = -1, StepY; public bool LeftFoot;
        public float SizeMult = 1; public bool NexusPortal, Loot;
        public ObjectAnimation Animation, Death;
        public WorldShape Shape; public bool ShapeTried, WallFound; public int ConnectType = -1;
        /// <summary>The picture's size without enlargement: texture_.width and height, for texts above the head.</summary>
        public int TextureWidth = 8, TextureHeight = 8;
        public Picture Label; public string LabelText; public int LabelColor, LabelStars; public float LabelScale;
        public TextureDef Texture; private int altTexture; private readonly int rolledSize;
        public World3D.Shown Figure; public ObjectDef HexedAs; public int HallucinateAs = -1; public int MerchantType = -1, MerchantSince;
        public int NextWallCheck; public readonly byte[] WallState = new byte[4];
        public readonly int Color; public readonly float Degrees;

        public ObjectView(Entity e, ISprites sprites, IGameData data)
        {
            E = e; Def = e.Def ?? data.Object(e.Type) ?? new ObjectDef { Type = e.Type, Id = "" }; var x = Def.Xml;
            Kind = Def.IsPlayer ? Kinds.Player : KindOf(Def.Class); Z = Def.Z; Flying = Def.Flying; rolledSize = Def.RollSize(); Texture = Def.Texture?.Pick(e.Id);
            Shadow = Def.ShadowSize > 0 && (Kind < Kinds.Wall || Kind > Kinds.CaveWall);
            if (Def.Animations != null && Def.Animations.Length > 0) Animation = new ObjectAnimation(Def.Animations);
            if (Def.DeathAnimations != null && Def.DeathAnimations.Length > 0) Death = new ObjectAnimation(Def.DeathAnimations);
            // the constructor measures the picture before a random one is picked
            if (Def.Texture != null && Def.Texture.Random == null) { var s = sprites.Of(Def.Texture); if (s.Valid) SizeMult = s.Height / 8f; }
            if (x != null) { NexusPortal = x.Element("NexusPortal") != null; Loot = x.Element("Loot") != null; }
            Color = Def.ColorRgb < 0 ? 0xFFFFFF : Def.ColorRgb; Degrees = Def.Rotation;
        }

        private static Kinds KindOf(string c)
        {
            switch (c)
            {
                case "Wall": return Kinds.Wall; case "DoubleWall": return Kinds.DoubleWall; case "ConnectedWall": return Kinds.ConnectedWall; case "CaveWall": return Kinds.CaveWall;
                case "Stalagmite": return Kinds.Stalagmite; case "SpiderWeb": return Kinds.Web; case "Sign": return Kinds.Sign; case "Portal": case "GuildHallPortal": return Kinds.Portal;
                case "Container": case "OneWayContainer": case "ClosedGiftChest": return c == "ClosedGiftChest" ? Kinds.Plain : Kinds.Container; case "Merchant": return Kinds.Merchant;
                default: return Kinds.Plain;
            }
        }

        public bool IsWall => Kind == Kinds.Wall || Kind == Kinds.DoubleWall;
        public int Size => E.Has(StatType.Size) ? E.Int(StatType.Size) : rolledSize;
        private int sizeSeen, sizeAt, sizeTurns, glowSeen, glowAt, glowTurns;
        /// <summary>The size to draw its picture in. As it is; but one that breathes, another size at every tick, gets one of a few steps and is stretched to its size: else each step were a new picture for each of its frames (BUGS 3).</summary>
        public int SizeToBake(int size, int now)
        {
            if (size != sizeSeen) { sizeTurns = sizeSeen != 0 && now - sizeAt < 1500 ? sizeTurns + 1 : 0; sizeSeen = size; sizeAt = now; }
            if (sizeTurns < 2 || now - sizeAt > 1500 || size < 10) return size; return (int)Math.Round(100 * Math.Pow(1.25, Math.Round(Math.Log(size / 100.0) / Math.Log(1.25) + 0.2)));
        }
        /// <summary>The same for a glow whose colour never rests.</summary>
        public int GlowToBake(int glow, int now)
        {
            if (glow != glowSeen) { glowTurns = now - glowAt < 1500 ? glowTurns + 1 : 0; glowSeen = glow; glowAt = now; }
            return glow == 0 || glow == -1 || glowTurns < 3 || now - glowAt > 1500 ? glow : glow & 0xC0C0C0 | 0x202020;
        }
        // condition_: the names of the conditions do not all sit at their own bit, so these are the bits themselves
        private uint C0 => (uint)E.Int(StatType.Condition); private uint C1 => (uint)E.Int(StatType.Condition2);
        public bool Hallucinating => (C0 & 256) != 0; public bool Invisible => (C0 & 4096) != 0; public bool Paused => (C0 & 1048576) != 0; public bool Stasis => (C0 & 2097152) != 0;
        public bool Invincible => Def.Invincible || (C0 & 8388608) != 0; public bool Invulnerable => (C0 & 16777216) != 0; public bool Hexed => (C0 & 134217728) != 0;
        public bool Petrified => (C1 & 8) != 0; public bool Cursed => (C1 & 64) != 0; public bool Slowed => (C0 & 8) != 0; public bool Speedy => (C0 & (16384 | 268435456)) != 0;
        public bool Blind => (C0 & 128) != 0; public bool Drunk => (C0 & 512) != 0;
        public uint Conditions0 => C0; public uint Conditions1 => C1;

        public int Hp => E.Has(StatType.Hp) ? E.Hp : Def.MaxHitPoints;
        private int maxHp;
        public int MaxHp { get { int m = E.Has(StatType.MaxHp) ? E.MaxHp : Def.MaxHitPoints; if (Kind == Kinds.Player) return m; maxHp = Math.Max(maxHp, Math.Max(m, Hp)); return maxHp; } }

        /// <summary>Which of its pictures (AltTexture) it shows, 0 the first.</summary>
        public int Alt { get; private set; }
        /// <summary>GameObject.setAltTexture; an id the object does not have changes nothing.</summary>
        public void UpdateTexture()
        {
            int alt = E.Int(StatType.AltTexture); if (alt == altTexture) return;
            altTexture = alt; var t = Def.Texture?.AltOrSelf(alt); if (t != null) { Texture = t.Pick(E.Id); Alt = alt; }
        }

        public bool Moving => E.MoveX != 0 || E.MoveY != 0;
    }
}
