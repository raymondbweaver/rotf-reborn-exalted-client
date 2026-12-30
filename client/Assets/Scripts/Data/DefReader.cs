using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace RotfReborn.Data
{
    /// <summary>Makes defs of XML elements as the AIR client's ObjectProperties, ProjectileProperties, GroundProperties, TextureDataConcrete... do.</summary>
    public static class DefReader
    {
        public static ObjectDef Object(XElement x)
        {
            var d = new ObjectDef { Xml = x, Type = x.IntAttr("type"), Id = x.Attr("id") ?? "", Class = x.Text("Class") };
            d.DisplayId = x.Has("DisplayId") ? x.Text("DisplayId") : d.Id;
            if (x.Has("ShadowSize")) d.ShadowSize = x.Int("ShadowSize");
            d.IsPlayer = x.Has("Player"); d.IsEnemy = x.Has("Enemy"); d.IsItem = x.Has("Item");
            d.DrawOnGround = x.Has("DrawOnGround"); d.DrawUnder = d.DrawOnGround || x.Has("DrawUnder"); d.Wind = x.Has("Wind");
            d.OccupySquare = x.Has("OccupySquare"); d.FullOccupy = x.Has("FullOccupy"); d.EnemyOccupySquare = x.Has("EnemyOccupySquare");
            d.Static = x.Has("Static"); d.Teleporter = x.Has("Teleport");
            d.OnMiniMap = x.Has("OnMiniMap");
            if (d.OnMiniMap) { var m = x.Element("OnMiniMap"); if (m.Attribute("color") != null) d.MiniMapColor = m.IntAttr("color"); }
            else if (x.Has("Elite")) d.MiniMapColor = 8131002;
            d.NoMiniMap = x.Has("NoMiniMap"); d.IsChest = x.Has("Chest"); d.IsQuest = x.Has("Quest"); d.ForceDamageIndicator = x.Has("ForceDamageIndicator");
            if (x.Attribute("setType") != null) d.SetName = x.Attr("setName");
            d.HealthBar = x.Int("HealthBar");
            d.ProtectFromGroundDamage = x.Has("ProtectFromGroundDamage"); d.ProtectFromSink = x.Has("ProtectFromSink");
            d.Flying = x.Has("Flying"); d.ShowName = x.Has("ShowName"); d.DontFaceAttacks = x.Has("DontFaceAttacks"); d.DontFaceMovement = x.Has("DontFaceMovement");
            d.Z = (float)x.Num("Z");
            d.Color = x.Has("Color"); if (d.Color) d.ColorRgb = x.Int("Color");
            if (x.Has("Size")) { d.MinSize = d.MaxSize = x.Int("Size"); if (d.MaxSize == -1) d.MinSize = d.MaxSize = 0; }
            else
            {
                if (x.Has("MinSize")) d.MinSize = x.Int("MinSize");
                if (x.Has("MaxSize")) d.MaxSize = x.Int("MaxSize");
                if (x.Has("SizeStep")) d.SizeStep = x.Int("SizeStep");
            }
            if (x.Has("OldSound")) d.OldSound = x.Text("OldSound");
            foreach (var p in x.Elements("Projectile")) { var pd = Projectile(p); d.Projectiles[pd.BulletType] = pd; }
            d.AngleCorrection = (float)(x.Num("AngleCorrection") * Math.PI / 4); d.Rotation = (float)x.Num("Rotation");
            d.BloodProb = (float)x.Num("BloodProb"); if (x.Has("BloodColor")) d.BloodColor = x.Int("BloodColor"); d.ShadowColor = x.Int("ShadowColor");
            foreach (var s in x.Elements("Sound")) (d.Sounds ??= new Dictionary<int, string>())[s.IntAttr("id")] = Xml.Text(s);
            if (x.Has("Portrait")) d.Portrait = Texture(x.Element("Portrait"));
            var moving = x.Element("WhileMoving");
            if (moving != null) { d.WhileMovingSet = true; d.WhileMovingZ = (float)moving.Num("Z"); d.WhileMovingFlying = moving.Has("Flying"); }
            var book = x.Element("Book");
            if (book != null) { d.IsBook = true; d.BookName = book.Attr("Name"); d.BookTitle = book.Attr("Title"); d.BookDescription = book.Attr("Description"); }

            if (x.Has("MaxHitPoints")) d.MaxHitPoints = x.Int("MaxHitPoints");
            d.Defense = x.Int("Defense"); d.NoHealth = x.Has("NoHealth"); d.Tex1 = x.Int("Tex1"); d.Tex2 = x.Int("Tex2");
            if (x.Has("SlotTypes")) d.SlotTypes = Xml.Ints(x.Text("SlotTypes"));
            d.StunImmune = x.Has("StunImmune"); d.ParalyzeImmune = x.Has("ParalyzeImmune"); d.SlowImmune = x.Has("SlowImmune");
            d.DazedImmune = x.Has("DazedImmune"); d.StasisImmune = x.Has("StasisImmune"); d.Invincible = x.Has("Invincible");
            d.HitSound = x.Has("HitSound") ? x.Text("HitSound") : "monster/default_hit";
            d.DeathSound = x.Has("DeathSound") ? x.Text("DeathSound") : "monster/default_death";
            if (x.Has("Model")) d.Model = x.Text("Model");

            d.SlotType = x.Has("SlotType") ? x.Int("SlotType") : -1; if (x.Has("Tier")) d.Tier = x.Int("Tier");
            d.Soulbound = x.Has("Soulbound"); d.DropTradable = x.Has("DropTradable"); d.Rare = x.Has("Rare"); d.Legendary = x.Has("Legendary"); d.Epic = x.Has("Epic");

            d.Texture = Texture(x);
            if (x.Has("Top")) d.Top = Texture(x.Element("Top"));
            if (x.Has("Animation")) d.Animations = Animations(x);
            if (x.Has("DeathAnimation")) d.DeathAnimations = Animations(x.Element("DeathAnimation"));
            var first = d.Texture.Pick(0); d.Sheet = first.Sheet; d.SheetIndex = first.Index;
            return d;
        }

        public static ProjectileDef Projectile(XElement x)
        {
            var p = new ProjectileDef { Xml = x, BulletType = x.IntAttr("id"), ObjectId = x.Text("ObjectId"), Lifetime = x.Int("LifetimeMS"), Speed = x.Int("Speed") };
            if (x.Has("Size")) p.Size = x.Int("Size");
            if (x.Has("Damage")) p.MinDamage = p.MaxDamage = x.Int("Damage"); else { p.MinDamage = x.Int("MinDamage"); p.MaxDamage = x.Int("MaxDamage"); }
            if (x.Has("ConditionEffect")) p.Effects = x.Elements("ConditionEffect").Select(e => Math.Max(0, Array.IndexOf(DataFiles.ConditionEffects, Xml.Text(e)))).ToArray();
            p.MultiHit = x.Has("MultiHit"); p.PassesCover = x.Has("PassesCover"); p.ArmorPiercing = x.Has("ArmorPiercing"); p.ParticleTrail = x.Has("ParticleTrail");
            p.Wavy = x.Has("Wavy"); p.Parametric = x.Has("Parametric"); p.Boomerang = x.Has("Boomerang"); p.FaceDir = x.Has("FaceDir"); p.NoRotation = x.Has("NoRotation");
            if (x.Has("Amplitude")) p.Amplitude = (float)x.Num("Amplitude");
            if (x.Has("Frequency")) p.Frequency = (float)x.Num("Frequency");
            if (x.Has("Magnitude")) p.Magnitude = (float)x.Num("Magnitude");
            var trail = x.Element("ParticleTrail");
            if (trail != null)
            {
                if (trail.Attribute("intensity") != null) p.ParticleTrailIntensity = Xml.ToInt(Xml.ToNumber(trail.Attr("intensity")) * 100);
                if (trail.Attribute("lifetimeMS") != null) p.ParticleTrailLifetime = trail.IntAttr("lifetimeMS");
                p.ParticleTrailColor = Xml.ToInt(Xml.Text(trail)); if (p.ParticleTrailColor == 0) p.ParticleTrailColor = 0xFF00FF;
            }
            if (x.Has("Easing")) p.Easing = Array.IndexOf(Easings, x.Text("Easing").ToLowerInvariant()) + 1;
            if (x.Has("SpeedProfile")) SpeedProfile(p, x.Element("SpeedProfile"));
            return p;
        }

        private static readonly string[] Easings = { "quadin", "quadout", "quadinout", "cubicin", "cubicout", "cubicinout", "sinein", "sineout", "sineinout", "backout", "backin", "elasticout" };

        private static void SpeedProfile(ProjectileDef p, XElement x)
        {
            var t = new List<double>(); var m = new List<double>();
            foreach (var e in x.Elements("Point")) { t.Add(Math.Max(0, Math.Min(1, Xml.ToNumber(e.Attr("t"))))); m.Add(Xml.ToNumber(e.Attr("m"))); }
            if (t.Count == 0) return;
            if (t[0] > 0) { t.Insert(0, 0); m.Insert(0, m[0]); }
            if (t[t.Count - 1] < 1) { t.Add(1); m.Add(m[m.Count - 1]); }
            var way = new double[t.Count];
            for (int i = 1; i < way.Length; i++) way[i] = way[i - 1] + (t[i] - t[i - 1]) * (m[i - 1] + m[i]) / 2;
            p.ProfileTime = t.ToArray(); p.ProfileSpeed = m.ToArray(); p.ProfileDistance = way;
        }

        public static GroundDef Ground(XElement x)
        {
            var g = new GroundDef { Xml = x, Type = x.IntAttr("type"), Id = x.Attr("id") ?? "", NoWalk = x.Has("NoWalk"), Push = x.Has("Push"), Sink = x.Has("Sink"), Sinking = x.Has("Sinking"), RandomOffset = x.Has("RandomOffset") };
            g.DisplayId = x.Has("DisplayId") ? x.Text("DisplayId") : g.Id;
            g.MinDamage = x.Int("MinDamage"); g.MaxDamage = x.Int("MaxDamage");
            if (x.Has("BlendPriority")) g.BlendPriority = x.Int("BlendPriority");
            g.CompositePriority = x.Int("CompositePriority");
            if (x.Has("Speed")) g.Speed = (float)x.Num("Speed");
            g.SlideAmount = (float)x.Num("SlideAmount"); g.XOffset = (float)x.Num("XOffset"); g.YOffset = (float)x.Num("YOffset");
            Animate(x.Element("Animate"), out g.Animate, out g.AnimateDx, out g.AnimateDy);
            g.Texture = Texture(x);
            if (x.Has("Edge"))
            {
                g.HasEdge = true; g.Edge = Texture(x.Element("Edge"));
                if (x.Has("Corner")) g.Corner = Texture(x.Element("Corner"));
                if (x.Has("InnerCorner")) g.InnerCorner = Texture(x.Element("InnerCorner"));
            }
            g.SameTypeEdgeMode = x.Has("SameTypeEdgeMode");
            if (x.Has("Top")) { g.Top = Texture(x.Element("Top")); Animate(x.Element("TopAnimate"), out g.TopAnimate, out g.TopAnimateDx, out g.TopAnimateDy); }
            return g;
        }

        private static void Animate(XElement x, out string kind, out float dx, out float dy)
        {
            kind = null; dx = dy = 0;
            if (x == null) return;
            string t = Xml.Text(x); if (t == "Wave" || t == "Flow") kind = t;
            dx = (float)Xml.ToNumber(x.Attr("dx")); dy = (float)Xml.ToNumber(x.Attr("dy"));
        }

        /// <summary>
        /// TextureDataConcrete of an element that holds Texture, AnimatedTexture, RemoteTexture or RandomTexture (the first of these there
        /// is), and AltTexture, Mask and Effect, or that is itself one of these. Also for elements like DotTexture. Never null.
        /// </summary>
        public static TextureDef Texture(XElement x)
        {
            var t = new TextureDef();
            // RemoteTexture gives no picture here: this client's parse() has no case for it
            Parse(t, x.Element("Texture") ?? x.Element("AnimatedTexture") ?? x.Element("RemoteTexture") ?? x.Element("RandomTexture") ?? x);
            foreach (var alt in x.Elements("AltTexture")) Parse(t, alt);
            if (x.Has("Mask")) Parse(t, x.Element("Mask"));
            if (x.Has("Effect")) Parse(t, x.Element("Effect"));
            return t;
        }

        private static void Parse(TextureDef t, XElement x)
        {
            switch (x.Name.LocalName)
            {
                case "Texture": t.Sheet = x.Text("File"); t.Index = x.Int("Index"); t.Animated = false; break;
                case "AnimatedTexture": t.Sheet = x.Text("File"); t.Index = x.Int("Index"); t.Animated = true; break;
                case "Mask": t.MaskSheet = x.Text("File"); t.MaskIndex = x.Int("Index"); break;
                case "RandomTexture": t.Random = x.Elements().Select(Texture).ToArray(); break;
                case "AltTexture": (t.Alt ??= new Dictionary<int, TextureDef>())[x.IntAttr("id")] = Inner(x); break;
                case "Effect": t.Effect = Effect(x); break;
            }
        }

        // An AltTexture is made from the element itself, whose own name would only matter if it held no picture
        private static TextureDef Inner(XElement x) => x.Has("Texture") || x.Has("AnimatedTexture") || x.Has("RemoteTexture") || x.Has("RandomTexture") ? Texture(x) : new TextureDef { Effect = x.Has("Effect") ? Effect(x.Element("Effect")) : null };

        public static EffectDef Effect(XElement x)
        {
            float N(string name, float none) { double d = Xml.ToNumber(x.Attr(name)); return d == 0 || double.IsNaN(d) ? none : (float)d; }
            int I(string name, int none) { int i = x.IntAttr(name); return i == 0 ? none : i; }
            return new EffectDef
            {
                Id = Xml.Text(x), Particle = x.Attr("particle") ?? "", Cooldown = N("cooldown", 0), Color = (uint)I("color", 0), Color2 = (uint)I("color2", 0),
                Rate = N("rate", 5), Speed = N("speed", 0), SpeedVariance = N("speedVariance", 0.5f), Spread = N("spread", 0), Life = N("life", 1), LifeVariance = N("lifeVariance", 0),
                Size = I("size", 3), Rise = N("rise", 3), RiseVariance = N("riseVariance", 0), RiseAcc = N("riseAcc", 0), RangeX = I("rangeX", 0), RangeY = I("rangeY", 0),
                ZOffset = N("zOffset", 0), MinRadius = N("minRadius", 0), MaxRadius = N("maxRadius", 1), Amount = I("amount", 1), BitmapFile = x.Attr("bitmapFile") ?? "", BitmapIndex = I("bitmapIndex", 0),
            };
        }

        /// <summary>AnimationsData: the Animation children, or the element itself when it has none.</summary>
        public static AnimationDef[] Animations(XElement x) => x.Has("Animation") ? x.Elements("Animation").Select(Animation).ToArray() : new[] { Animation(x) };

        private static AnimationDef Animation(XElement x)
        {
            var frames = x.Elements("Frame").ToArray();
            return new AnimationDef
            {
                Prob = x.Attribute("prob") != null ? (float)Xml.ToNumber(x.Attr("prob")) : 1, Period = Xml.ToInt(Xml.ToNumber(x.Attr("period")) * 1000),
                PeriodJitter = Xml.ToInt(Xml.ToNumber(x.Attr("periodJitter")) * 1000), Sync = x.Attr("sync") == "true",
                Times = frames.Select(f => Xml.ToInt(Xml.ToNumber(f.Attr("time")) * 1000)).ToArray(), Frames = frames.Select(Texture).ToArray(),
            };
        }

        public static ParticleDef Particle(XElement x)
        {
            var p = new ParticleDef { Id = x.Attr("id") ?? "", Texture = Texture(x), Z = (float)x.Num("Z"), Duration = (float)x.Num("Duration") };
            if (x.Has("Size")) p.Size = x.Int("Size");
            if (x.Has("Animation")) p.Animations = Animations(x);
            return p;
        }

        /// <summary>ParseSkinsXmlCommand.</summary>
        public static SkinDef Skin(XElement x, ObjectDef o)
        {
            var t = x.Element("AnimatedTexture"); int cost = x.Int("Cost");
            string sheet = t?.Text("File") ?? "";
            return new SkinDef
            {
                Type = x.IntAttr("type"), Name = x.Attr("id") ?? "", ClassType = x.Int("PlayerClassType"), UnlockLevel = x.Int("UnlockLevel"), Cost = x.Has("Cost") && x.Text("Cost") != "" ? cost : 300,
                Sheet = sheet, SheetIndex = t?.Int("Index") ?? 0, Is16x16 = sheet.IndexOf("16", StringComparison.Ordinal) >= 0, Hidden = x.Has("Hidden"), MultiClass = x.Has("MultiClass"), Object = o,
            };
        }

        /// <summary>desc/NodeAttributes.</summary>
        public static SkillNodeDef SkillNode(XElement x)
        {
            var n = new SkillNodeDef { Xml = x, Id = x.IntAttr("id"), NodeType = x.Attr("type") ?? "", Amount = x.IntAttr("amount"), AddType = x.Attr("addType") ?? "", Stat = x.Attr("stat") ?? "" };
            n.IsMain = n.NodeType == "Main"; n.IsBig = !n.IsMain && n.AddType != "Raw";
            foreach (var b in x.Elements("MainBoost")) n.MainBoosts.Add(new SkillNodeDef.MainBoost { Type = b.Attr("type") ?? "", Stat = b.Attr("stat") ?? "", Value = b.IntAttr("value") });
            return n;
        }
    }
}
