using System;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Combat
{
    // GameObject.damage with its texts and blood, blasts, burning ground, and what notifications and levels show.
    public sealed partial class CombatSystem
    {
        // ---- what the shot field reports ----

        void ICombatEvents.Send(OutPacket p) => Ctx.Send(p);
        void ICombatEvents.Queue(OutPacket p) => Ctx.Queue(p);
        void ICombatEvents.Miss(Entity target) => view?.StatusText(target, "Miss", 0x3D3D3D, 1500);
        void ICombatEvents.Damage(Entity target, int amount, int[] effects, bool kill, Shot by, bool pierce) => TakeDamage(target, amount, effects, kill, by, pierce);
        void ICombatEvents.CountDamage(Entity target, int amount) => dealt[target.Id] = DamageTo(target.Id) + amount;
        void ICombatEvents.WallSparks(Shot s)
        {
            if (!WorldParticles || Reduce == 0 || (Ctx.Get<Magic.MagicView>()?.On ?? false)) return;
            HitSparks(blood.OfShot(data?.Object(s.Props.ObjectId ?? "")), 100, Reduce == 2 ? 3 : 1, s.Angle, s.Props.Speed, s.X, s.Y);
        }

        // ---- packets ----

        private void OnDamage(Damage p)
        {
            if (field == null) return;
            int me = world.PlayerId;
            bool ours = p.ObjectId == me || p.TargetId == me;
            if (!ours && !Option("allyDamage", true)) return;
            Shot by = p.ObjectId >= 0 && p.BulletId > 0 ? field.Struck(p.ObjectId, p.BulletId) : null;
            if (!world.Entities.TryGetValue(p.TargetId, out var target)) return;
            TakeDamage(target, p.Amount, Array.ConvertAll(p.Effects, b => (int)b), p.Kill, by, p.Pierce);
            if (p.ObjectId == me && bodies.Of(target)?.Tracked == true) dealt[target.Id] = DamageTo(target.Id) + p.Amount;
        }

        private void OnAoe(Aoe p)
        {
            Entity me = world?.Player;
            if (me == null) { Ctx.Send(new AoeAck { Time = Ctx.Now }); return; }
            effects.Blast((uint)p.Color, p.Pos.X, p.Pos.Y, p.Radius);
            BodyDef body = bodies.Of(me);
            if (!me.Is(Cond.Invincible | Cond.Paused) && !(body?.Def.Invincible ?? false))
            {
                double dx = p.Pos.X - me.X, dy = p.Pos.Y - me.Y;
                if (Math.Sqrt(dx * dx + dy * dy) < p.Radius)
                    TakeDamage(me, CombatMath.DamageWithDefense(p.Damage, BodyLibrary.Defense(me, body), false, me.Conditions), p.Effect == 0 ? null : new int[] { p.Effect }, false, null, false);
            }
            Ctx.Send(new AoeAck { Time = Ctx.Now, Position = new WorldPos(me.X, me.Y) });
        }

        /// <summary>The end of Player.update: lava and the like, every half second a square.</summary>
        private void BurnFeet(int now)
        {
            Entity me = world.Player;
            if (me == null || me.Is(Cond.Paused | Cond.Invincible) || (me.Def?.Invincible ?? false)) return;
            int x = (int)me.X, y = (int)me.Y;
            GroundDef g = data?.Ground(world.TileAt(x, y));
            if (g == null || g.MaxDamage <= 0) return;
            int cell = y * world.Width + x;
            if (lavaAt.TryGetValue(cell, out int last) && last + 500 >= now) return;
            Entity on = field.StaticAt(me.X, me.Y); if (on?.Def != null && on.Def.ProtectFromGroundDamage) return;
            int d = (int)volley.Random.NextIntRange((uint)g.MinDamage, (uint)g.MaxDamage);
            TakeDamage(me, d, null, BodyLibrary.Hp(me, bodies.Of(me)) <= d, null, false);
            Ctx.Send(new GroundDamage { Time = now, Position = new WorldPos(me.X, me.Y) });
            lavaAt[cell] = now;
        }

        // ---- GameObject.damage ----

        /// <summary>For the marks on the screen: when a shot last hit us and from which way of the map it came (radians), and when ours last hit, and whether it killed.</summary>
        internal int WoundAt = -100000, StruckAt = -100000; internal float WoundFrom; internal bool StruckDead;

        private void TakeDamage(Entity e, int amount, int[] hits, bool kill, Shot by, bool pierce)
        {
            BodyDef body = bodies.Of(e); bool ground = false; if (by != null && amount > 0) { if (e.Id == world.PlayerId) { WoundAt = Ctx.Now; WoundFrom = (float)by.Angle + Mathf.PI; } else if (by.OwnerId == world.PlayerId && e.Def.IsEnemy) { StruckAt = Ctx.Now; StruckDead = kill; } }
            if (body != null && e.Def.IsEnemy && body.Tracked) BossHit?.Invoke(e);
            if (kill) e.Dead = true;
            else if (hits != null) { int delay = 0; foreach (int h in hits) if (h == 99) ground = true; else Afflict(e, body, h, ref delay); }

            if (WorldParticles && Reduce >= 1)
            {
                var colors = blood.Of(e); bool all = Reduce == 2;
                if (e.Dead) Blood(colors, e.Size, all ? 30 : 10, e.X, e.Y);
                else if (by != null) HitSparks(colors, e.Size, all ? 10 : 3, by.Angle, by.Props.Speed, e.X, e.Y);
                else Blood(colors, e.Size, all ? 10 : 3, e.X, e.Y);
            }
            if (amount <= 0) return;
            bool pierced = e.Is(Cond.ArmorBroken) || by != null && by.Props.ArmorPiercing || ground || pierce;
            int left = BodyLibrary.Hp(e, body) - amount;
            string text = Option("damageHpInfo", true) ? "-" + amount + " [" + left + "]" : "-" + amount;
            int color = pierced ? 0x9000FF : Option("dynamicDamage", true) ? CombatMath.HealthColor((int)((double)left / BodyLibrary.MaxHp(e, body) * 100)) & 0xFFFFFF : 0xFF0000;
            view?.StatusText(e, text, color, 1000, 0, true);
            hurt[e.Id] = (hurt.TryGetValue(e.Id, out int before) ? before : 0) + amount;
        }

        /// <summary>One effect of a hit: its text, and its bit until the server's next word on conditions.</summary>
        private void Afflict(Entity e, BodyDef b, int effect, ref int delay)
        {
            string immune = null; bool Has(ulong bit) => e.Is(bit);
            switch (effect)
            {
                case 3: case 5: case 8: case 9: case 10: case 11: case 12: case 13: case 15: case 16: case 23: case 29: case 30: case 31: case 36: case 48: case 49: break;
                case 2: if (e.Id == world.PlayerId) e.Set(new StatValue { Type = StatType.Mp, Int = 0 }); break;
                case 22: if (b.Def.StasisImmune || Has(Cond.StasisImmune)) immune = "Stasis Immune"; break;
                case 4: if (b.Def.SlowImmune || Has(Cond.SlowedImmune)) immune = "Slowed Immune"; break;
                case 27: if (Has(Cond.ArmorBrokenImmune)) immune = "Armor Broken Immune"; break;
                case 7: if (b.Def.StunImmune || Has(Cond.StunImmune)) immune = "Stunned Immune"; break;
                case 6: if (b.Def.DazedImmune || Has(Cond.DazedImmune)) immune = "Dazed Immune"; break;
                case 14: if (b.Def.ParalyzeImmune || Has(Cond.ParalyzeImmune)) immune = "Paralyze Immune"; break;
                case 35: if (Has(Cond.PetrifiedImmune)) immune = "Petrified Immune"; break;
                case 38: if (Has(Cond.CursedImmune)) immune = "Curse Immune"; break;
                default: return;
            }
            if (immune != null) { view?.StatusText(e, immune, 0xFF0000, 3000); return; }
            byte stat = effect < 32 ? StatType.Condition : StatType.Condition2;
            uint had = (uint)e.Int(stat), bit = ConditionNames.Bit(effect);
            if ((had | bit) == had) return;
            e.Set(new StatValue { Type = stat, Int = (int)(had | bit) });
            view?.StatusText(e, ConditionNames.Name(effect), 0xFF0000, 3000, delay);
            delay += 500;
        }

        /// <summary>HitEffect.spawn. The option's sense is the AIR client's: these sparks show only while noParticlesMaster is ON.</summary>
        private void HitSparks(uint[] colors, int size, int count, double angle, double speed, double x, double y)
        {
            if (!Option("noParticlesMaster", false) || Option("disableAllParticles", false) || colors.Length == 0 || !particles.CanSpawn) return;
            double dx = speed / 600.0 * Math.Cos(angle + Math.PI), dy = speed / 600.0 * Math.Sin(angle + Math.PI);
            for (int i = 0; i < count; i++)
                particles.Drift(colors[(int)(colors.Length * random.NextDouble())], 0.5, size, 200 + (int)(random.NextDouble() * 100), dx + (random.NextDouble() - 0.5) * 0.4, dy + (random.NextDouble() - 0.5) * 0.4, x, y);
        }

        /// <summary>ExplosionEffect.spawn.</summary>
        private void Blood(uint[] colors, int size, int count, double x, double y)
        {
            if (colors.Length == 0 || !particles.CanSpawn) return;
            for (int i = 0; i < count; i++)
                particles.Drift(colors[(int)(colors.Length * random.NextDouble())], 0.5, size, 200 + (int)(random.NextDouble() * 100), random.NextDouble() - 0.5, random.NextDouble() - 0.5, x, y);
        }

        // ---- notifications and levels ----

        public void FloatText(Entity e, string text, Color color, int lifetimeMs = 1000) => view?.StatusText(e, text, Rgb(color), lifetimeMs);
        private static int Rgb(Color c) { Color32 b = c; return b.r << 16 | b.g << 8 | b.b; }

        /// <summary>onNotification's particles; its text is the world part's. An ally's also circle around us: the AIR client passes the wrong player.</summary>
        private void OnNotification(Notification p)
        {
            Entity me = world?.Player;
            if (me == null || p.AddParticles == 0 || !world.Entities.TryGetValue(p.ObjectId, out var e)) return;
            if (e == me || e.Def != null && e.Def.IsEnemy || !Option("noAllyNotifications", false)) effects.LevelUp(me, (uint)p.Color);
        }

        private void OnLevelUp(Entity e)
        {
            string text = "Level Up!";
            if (e == world.Player) { audio?.Sfx("level_up"); if (ClassUnlocks.Any(data?.Classes, id => data.Object(id)?.Type ?? -1, Ctx.Get<IAccount>()?.CharList, e.Type, e.Int(StatType.Level))) text = "New Class Unlocked!"; }
            effects.LevelUp(e, 0x00FF00);
            view?.StatusText(e, text, 0x00FF00, 2000);
        }

        /// <summary>handleExpUp and handleFameUp: experience below level 20, fame at 20.</summary>
        private void OnGained(Entity e, int exp, int fame)
        {
            if (e.Int(StatType.Level, -1) != 20) view?.StatusText(e, "+" + exp + " EXP", 0x00FF00, 1000);
            else if (fame > 0) view?.StatusText(e, "+" + fame + " Fame", 0xE25F00, 1000);
        }
    }
}
