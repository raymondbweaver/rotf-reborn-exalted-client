using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using RotfReborn.Magic;
using RotfReborn.Session;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.Combat
{
    /// <summary>
    /// Shots, hits, damage, abilities and their effects: the fighting side of the AIR client's Player, GameObject, Projectile and
    /// GameServerConnection. The rules are in Maths (no Unity, tested on captured fights); this class joins them to the game.
    /// </summary>
    [GameSystem(210)]
    public sealed partial class CombatSystem : GameSystem, ICombat, ICombatHud, ICombatEvents
    {
        private readonly System.Random random = new System.Random();
        private readonly Dictionary<int, int> dealt = new Dictionary<int, int>(); // Parameters.DamageCounter
        private readonly Dictionary<int, int> hurt = new Dictionary<int, int>(); // damage shown since the server last named an object's HP
        private readonly Dictionary<int, int> lavaAt = new Dictionary<int, int>(); // Square.lastDamage_
        private BodyLibrary bodies;
        private ShotField field; private Volley volley; private Ability ability;
        private Particles particles; private Effects effects; private BloodColors blood;
        private World world;
        private IGameData data; private IOptions options; private IWorldView view; private IAudio audio; private IMovement movement;

        public event Action<Entity> BossHit;
        /// <summary>Every shot in the air.</summary>
        public IReadOnlyList<Shot> Flying => field?.Shots;
        public int NextAbility => ability?.NextUse ?? 0;
        public int DamageTo(int objectId) => dealt.TryGetValue(objectId, out int d) ? d : 0;
        public int HpLeft(Entity e) => Math.Max(0, BodyLibrary.Hp(e, bodies.Of(e)) - (hurt.TryGetValue(e.Id, out int h) ? h : 0));

        protected override void Init()
        {
            Ctx.Provide<ICombat>(this); Ctx.Provide<ICombatHud>(this);
            bodies = new BodyLibrary(t => data?.Object(t));
            particles = new Particles(random);
            effects = new Effects(particles);
            Ctx.Packets.On<MapInfo>(OnMapInfo);
            Ctx.Packets.On<NewTick>(p => { if (volley != null) volley.LastMove = Ctx.Now; }); // each NewTick is answered by one Move
            Ctx.Packets.On<EnemyShoot>(OnEnemyShoot);
            Ctx.Packets.On<ServerPlayerShoot>(OnServerPlayerShoot);
            Ctx.Packets.On<AllyShoot>(OnAllyShoot);
            Ctx.Packets.On<Damage>(OnDamage);
            Ctx.Packets.On<Aoe>(OnAoe);
            Ctx.Packets.On<ShowEffect>(OnShowEffect);
            Ctx.Packets.On<Notification>(OnNotification);
        }

        public override void Start()
        {
            data = Ctx.Get<IGameData>(); options = Ctx.Get<IOptions>(); view = Ctx.Get<IWorldView>(); audio = Ctx.Get<IAudio>(); movement = Ctx.Get<IMovement>();
            blood = new BloodColors(Ctx.Get<ISprites>(), random); World3D.Sculptor.ReadyShots(); effects.Pixels = shotPixels;
        }

        // Not in EnterWorld: the session makes the world's random numbers after it.
        private void OnMapInfo(MapInfo p)
        {
            LeaveWorld();
            var session = Ctx.Get<ISession>();
            world = Ctx.World;
            volley = new Volley(session.Rand); ability = new Ability();
            field = new ShotField(world, bodies, t => data?.Ground(t), this, session.EvasionRand, random) { Ended = OnShotEnded };
            particles.Enter(world); effects.Enter(world);
            world.Added += OnAdded; world.Removed += OnRemoved; world.StatsChanged += OnStats; world.LeveledUp += OnLevelUp; world.Gained += OnGained;
        }

        public override void LeaveWorld()
        {
            if (world == null) return;
            world.Added -= OnAdded; world.Removed -= OnRemoved; world.StatsChanged -= OnStats; world.LeveledUp -= OnLevelUp; world.Gained -= OnGained;
            field.Close(); particles.Clear(); effects.Clear(); dealt.Clear(); hurt.Clear(); lavaAt.Clear();
            world = null; field = null; volley = null; ability = null;
        }

        private void OnAdded(Entity e) => effects.Attach(e, Has(e), WorldParticles);
        private void OnRemoved(Entity e) { effects.Detach(e); dealt.Remove(e.Id); hurt.Remove(e.Id); }
        private static EffectDef Has(Entity e) => e.Def?.Texture?.Pick(e.Id).AltOrSelf(e.Int(StatType.AltTexture))?.Effect;

        private void OnStats(Entity e, IReadOnlyList<byte> changed)
        {
            for (int i = 0; i < changed.Count; i++)
            {
                if (changed[i] == StatType.Hp) hurt.Remove(e.Id);
                else if (changed[i] == StatType.Corerunes && e.Id == world.PlayerId) field.Onslaught = (volley.Runes = Runes.Parse(e.Text(StatType.Corerunes))).Onslaught;
                else if (changed[i] == StatType.AltTexture && world.Entities.ContainsKey(e.Id)) { effects.Detach(e); effects.Attach(e, Has(e), WorldParticles); }
            }
        }

        public override void Tick(int now, int dt)
        {
            if (field == null || Ctx.Screen != Screen.Game && Ctx.Screen != Screen.Connecting) return;
            // as Map.update: the objects (movement did those), the ground under us, effects, then shots and particles
            BurnFeet(now);
            effects.Magic = Ctx.Get<MagicView>(); effects.Quality = Reduce; effects.NoParticles = Option("disableAllParticles", false);
            effects.Healing(world, Reduce != 0);
            effects.Update(now, dt);
            Slow.Part("combat"); field.Update(now, Option("smartProjectiles", false)); Slow.Part("shots fly");
            particles.Update(now, dt);
            if (view == null) return;
            Slow.Part("particles"); DrawShots(now); Slow.Part("shots drawn");
            particles.Draw(view, Ctx.Get<MagicView>()); effects.Draw(view, Ctx.Get<ISprites>(), data, now, dt);
        }

        // ---- options, by their names in Parameters.data_ ----

        private T Option<T>(string key, T fallback) => options == null ? fallback : options.Get(key, fallback);
        /// <summary>0 hardly any, 1 fewer, 2 all.</summary>
        private int Reduce => Option("reduceParticles", 2);
        // hideParticles says what to HIDE: 0 the world's, 1 other players', 2 both (the default), 3 none
        private bool WorldParticles { get { int h = Option("hideParticles", 2); return h != 0 && h != 2; } }
        private bool OtherPlayerParticles { get { int h = Option("hideParticles", 2); return h != 1 && h != 2; } }

        // ---- shooting ----

        /// <summary>attemptAttackAngle and shoot.</summary>
        public void Shoot(float angle)
        {
            Entity me = world?.Player;
            if (me == null || field == null || world.Info.DisableShooting || me.Is(Cond.Stunned | Cond.Paused | Cond.Petrified)) return;
            int type = me.Item(0);
            if (type == -1) { Ctx.Get<IChat>()?.Line("*Error*", "You do not have a weapon equipped!"); return; }
            BodyDef weapon = bodies.Get(type); if (weapon == null) return;
            int now = Ctx.Now;
            me.AttackPeriod = Volley.Period(me, weapon);
            if (now < (long)me.AttackStart + me.AttackPeriod) return;
            double a = (view?.CameraAngle ?? 0) + angle;
            me.AttackAngle = (float)a; me.AttackStart = now;
            Fire(me, weapon, now, a, false);
        }

        private void Fire(Entity me, BodyDef item, int now, double angle, bool byAbility)
        {
            PlayerShoot p = volley.Fire(field, me, bodies.Of(me), item, now, angle, byAbility);
            if (p == null) return;
            if (item.Def.OldSound != null) audio?.Sfx(item.Def.OldSound, 0.75f, true);
            if (movement != null) { p.CameraAngle = movement.CameraByte; p.MouseX = movement.MouseXByte; p.MouseY = movement.MouseYByte; }
            Ctx.Queue(p);
        }

        /// <summary>useAltWeapon. target is map.mouseX and mouseY.</summary>
        public bool UseAbility(Vector2 target, bool start)
        {
            Entity me = world?.Player;
            if (me == null || field == null || view == null || world.Info.DisableAbilities) return false;
            int type = me.Item(1); if (type == -1) return false;
            float cos = Mathf.Cos(view.CameraAngle), sin = Mathf.Sin(view.CameraAngle); var at = new Vector2(me.X + (target.x * cos - target.y * sin) / 50, me.Y + (target.x * sin + target.y * cos) / 50);
            (double, double)? square = null; // pSTopW: the middle of the square under the mouse, if its ground is known
            if (at.x >= 0 && at.y >= 0 && world.TileAt((int)at.x, (int)at.y) != World.NoTile) square = ((int)at.x + 0.5, (int)at.y + 0.5);
            var answer = ability.Use(me, bodies.Of(me), bodies.Get(type), volley.Runes, Ctx.Now, target.x, target.y, square, view.CameraAngle, start, Standable);
            if (answer.Sound != null) audio?.Sfx(answer.Sound);
            if (answer.Packet != null) Ctx.Send(answer.Packet); if (start && (answer.Packet != null || answer.Shoots)) me.AbilityStart = Ctx.Now;
            if (answer.Shoots) Fire(me, bodies.Get(type), Ctx.Now, view.CameraAngle + Math.Atan2(target.y, target.x), true);
            return answer.Used;
        }

        /// <summary>Player.isValidPosition, which the movement part has.</summary>
        private bool Standable(double x, double y)
        {
            if (!(movement is Controls.IMoveMap map)) return true;
            var mover = new Controls.PlayerMover(map); mover.Place(world.Player.X, world.Player.Y); return mover.Valid(x, y);
        }

        /// <summary>For ReplayGhost: somebody else attacks with what he holds, as AllyShoot would say it.</summary>
        internal void Pretend(Entity e, int type, float angle, int bullet)
        {
            BodyDef w = bodies.Get(type); if (field == null || w == null) return; int n = Math.Max(1, w.NumShots); float gap = (float)w.ArcGap * Mathf.Deg2Rad; OnAllyShoot(new AllyShoot { OwnerId = e.Id, ContainerType = type, BulletId = (ushort)bullet, NumShots = (byte)n, StartAngle = angle - gap * (n - 1) / 2f, AngleInc = gap });
            if (e.AttackPeriod < 220) e.AttackPeriod = 220;
        }

        /// <summary>For ReplayGhost: every shot of a weapon, only to be looked at.</summary>
        internal void Replayed(int type, int bullet, float angle, float x, float y)
        {
            BodyDef weapon = bodies.Get(type); if (field == null || weapon == null) return; int n = Math.Max(1, weapon.NumShots); float gap = (float)weapon.ArcGap * Mathf.Deg2Rad;
            for (int i = 0; i < n; i++) field.Add(type, 0, world.PlayerId, bullet + i, angle + gap * (i - (n - 1) / 2f), Ctx.Now, x, y, 0);
        }

        // ---- other people's shots ----

        private void OnEnemyShoot(EnemyShoot p)
        {
            if (field == null || !world.Entities.TryGetValue(p.OwnerId, out var e) || e.Dead) return; // shootAck: an empty method, nothing is ever sent
            for (int i = 0; i < p.NumShots; i++) field.Add(e.Type, p.BulletType, p.OwnerId, p.BulletId + i, p.Angle + p.AngleInc * i, Ctx.Now, p.StartingPos.X, p.StartingPos.Y, p.Damage);
            Attack(e, p.Angle + p.AngleInc * ((p.NumShots - 1) / 2f), 300);
        }

        /// <summary>Shots the server makes for our abilities. Other people's are not shown.</summary>
        private void OnServerPlayerShoot(ServerPlayerShoot p)
        {
            if (world != null && p.OwnerId != world.PlayerId && world.Entities.TryGetValue(p.OwnerId, out var other)) other.AbilityStart = Ctx.Now;
            if (field == null || p.OwnerId != world.PlayerId || world.Player == null || world.Player.Dead) return;
            field.Add(p.ContainerType, 0, p.OwnerId, p.BulletId, p.Angle, Ctx.Now, p.StartingPos.X, p.StartingPos.Y, p.Damage);
        }

        private bool Deep => view is WorldView.WorldViewSystem w && w.Deep;
        /// <summary>Whether other players' shots are to be seen: the 3D views and the flat ones have a switch each, and only its own counts.</summary>
        private bool AlliesShown => Shown(Deep, Option("allyShots", false), Option("allyShotsDeep", true));
        internal static bool Shown(bool deep, bool flat, bool inDeep) => deep ? inDeep : flat;
        private bool Others(Shot s) => !s.HitsPlayers && world != null && s.OwnerId != world.PlayerId;
        /// <summary>A shot of somebody the option Hide Players leaves out.</summary>
        private bool OfHidden(Shot s) => Others(s) && world.Entities.TryGetValue(s.OwnerId, out var e) && (Ctx.Get<ISocial>()?.Hidden(e) ?? false);
        private void OnAllyShoot(AllyShoot p)
        {
            if (field == null || !world.Entities.TryGetValue(p.OwnerId, out var e) || e.Dead || (Ctx.Get<ISocial>()?.Hidden(e) ?? false)) return;
            if (AlliesShown && (!Deep || field.Shots.Count < 260)) for (int i = 0; i < p.NumShots; i++) field.Add(p.ContainerType, 0, p.OwnerId, p.BulletId + i, p.StartAngle + i * p.AngleInc, Ctx.Now, e.X, e.Y, 0);
            BodyDef weapon = bodies.Get(p.ContainerType);
            if (e.IsPlayer) { if (weapon != null && weapon.HasRateOfFire) Attack(e, p.StartAngle, Volley.Period(e, weapon)); } // Player.setAttack
            else Attack(e, p.StartAngle, 300);
        }

        private void Attack(Entity e, float angle, int period) { e.AttackAngle = angle; e.AttackStart = Ctx.Now; e.AttackPeriod = period; }

        // ---- drawing ----

        private void DrawShots(int now)
        {
            bool smart = Option("smartProjectiles", false), trails = Option("eyeCandyParticles", true) && WorldParticles;
            bool hideOthers = !AlliesShown; var shots = field.Shots; var magic = Ctx.Get<MagicView>(); if (magic != null && !magic.On) magic = null; magic?.Crowd(shots.Count);
            for (int i = 0; i < shots.Count; i++)
            {
                Shot s = shots[i];
                if (!(s.Look is ShotLook look)) s.Look = look = LookOf(s);
                if (look.Def == null || hideOthers && Others(s) || OfHidden(s)) continue; // switched off: also what is in the air already
                if (magic != null && look.Style != null) { magic.Draw(s, look.Style, look.Size, !s.HitsPlayers && s.OwnerId != world.PlayerId, look.Design); if (look.Style.Form != Form.Thing || magic.Solid) continue; /* a thing's picture only while its body is being made, and in the flat world */ }
                else if (s.Props.ParticleTrail && now - s.LastTrail >= 50 && trails && particles.CanSpawn)
                {
                    s.LastTrail = now; // the trail is always this pink: the AIR client reads the XML's colour but does not use it
                    particles.Spark(100, 0xFF00FF, 600, 0.5, particles.PlusMinus(3), particles.PlusMinus(3), s.X, s.Y);
                }
                double spin = look.Def.Rotation == 0 ? 0 : now / look.Def.Rotation; // in radians though the XML's number is large
                float turn = (float)((smart ? s.DirAngle : s.Angle) - view.CameraAngle + look.Def.AngleCorrection + spin);
                view.DrawProjectile(new WorldSprite { Sprite = look.Sprite, X = (float)s.X, Y = (float)s.Y, Z = (float)s.Z, Size = look.Size, Rotation = turn, Tint = Color.white, SortKey = s.ContainerType, ShadowSize = 0 });
            }
        }

        private sealed class ShotLook { public int Pick; public Cell Cell; public World3D.ShotDesign Design; public ObjectDef Def; public SpriteRef Sprite; public float Size; public ShotStyle Style; }
        private void OnShotEnded(Shot s, ShotEnd how) { if (Others(s) && !AlliesShown || OfHidden(s)) return; if (how == ShotEnd.Target) World3D.Blows.Note(s.X, s.Y, s.Angle); if (how == ShotEnd.Target && s.OwnerId == world?.PlayerId) World3D.HandMoves.Struck(World3D.Scene3D.At(s.X, s.Y, s.Z)); else if (how != ShotEnd.Edge && s.OwnerId == world?.PlayerId) World3D.HandMoves.Fell(World3D.Scene3D.At(s.X, s.Y, how == ShotEnd.Wall ? s.Z : 0.02), how == ShotEnd.Wall); if (s.Look is ShotLook look && look.Style != null) Ctx.Get<MagicView>()?.Ended(s, look.Style, look.Size, how, look.Design); }
        private readonly Dictionary<ProjectileDef, List<ShotLook>> looks = new Dictionary<ProjectileDef, List<ShotLook>>();
        private int shotSeed;

        /// <summary>What the magic look makes of a picture: from its name, its pixels and the weapon that fires it.</summary>
        private ShotStyle StyleOf(Shot s, ObjectDef def, SpriteRef sprite, bool manyPictures)
        {
            var cell = Cell.Of(shotPixels, sprite.Texture, sprite.Uv, sprite.Width, sprite.Height); var argb = new uint[cell.W * cell.H];
            for (int y = 0; y < cell.H; y++) for (int x = 0; x < cell.W; x++) { Color32 c = cell.At(x, y); argb[y * cell.W + x] = (uint)(c.a << 24 | c.r << 16 | c.g << 8 | c.b); }
            var from = s.Container.Def; var style = ShotStyle.Of(s.Props.ObjectId, ShotStyle.Measure(argb, cell.W, cell.H, -def.AngleCorrection), from.IsItem ? from.SlotType : 0, manyPictures);
            if (logShots) Debug.Log($"shot \"{s.Props.ObjectId}\" of {from.Id}: {style.Element} {style.Form} #{style.Rgb:X6}, {style.Length:F0}x{style.Width:F0} pixels"); return style;
        }
        private PixelSource shotPixels => ownPixels ?? (ownPixels = (view as WorldViewSystem)?.Pixels ?? new PixelSource()); /* the same as the world's: reading a sheet takes long */ private PixelSource ownPixels; private readonly bool logShots = Array.IndexOf(Environment.GetCommandLineArgs(), "-stats") >= 0;

        /// <summary>The picture and size Projectile.reset gives a shot. Kept per kind, and per picture when the kind picks one at random.</summary>
        /// <summary>What the 3D world makes of it: from who fires it and what is told of him.</summary>
        private World3D.ShotDesign DesignOf(Shot s, ObjectDef def, ShotLook look) { var from = s.Container.Def; string told = from.Xml?.Element("Description")?.Value ?? ""; return World3D.ShotRules.Of(from.Id, def.Id, told + " " + World3D.Lore.Of(from.Id), !from.IsItem, from.IsItem ? from.SlotType : 0, from.Type * 7919 & 0xFFFF, look.Pick, look.Style, World3D.FigureInk.FlatOf(look.Cell), -(float)def.AngleCorrection); }
        private ShotLook LookOf(Shot s)
        {
            if (!looks.TryGetValue(s.Props, out var list)) looks[s.Props] = list = new List<ShotLook>(); long t0 = Slow.Add("", 0);
            ObjectDef def = s.Props.ObjectId == null ? null : data?.Object(s.Props.ObjectId);
            int kinds = def?.Texture?.Random == null || def.Texture.Random.Length == 0 ? 1 : def.Texture.Random.Length;
            if (list.Count == 0)
                for (int i = 0; i < kinds; i++)
                {
                    var look = new ShotLook { Pick = i, Def = def, Size = s.Props.Size > 0 ? s.Props.Size : s.Container.Size };
                    if (def != null)
                    {
                        look.Sprite = Ctx.Get<ISprites>()?.Of(def, i) ?? default;
                        if (look.Sprite.Width >= 16) look.Size = (int)(look.Size / (look.Sprite.Width / 8.0));
                        if (!look.Sprite.Valid) look.Def = null; else { look.Cell = Cell.Of(shotPixels, look.Sprite.Texture, look.Sprite.Uv, look.Sprite.Width, look.Sprite.Height); t0 = Slow.Add("new shot: picture", t0); } if (look.Def != null) look.Design = null; if (look.Def != null) { look.Style = StyleOf(s, def, look.Sprite, kinds > 1); t0 = Slow.Add("new shot: style", t0); look.Design = DesignOf(s, def, look); t0 = Slow.Add("new shot: design", t0); }
                    }
                    list.Add(look);
                }
            return list[(shotSeed++ & int.MaxValue) % list.Count];
        }
    }
}
