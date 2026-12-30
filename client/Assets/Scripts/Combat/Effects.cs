using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace RotfReborn.Combat
{
    /// <summary>
    /// The ParticleEffects of the AIR client: what each one gives off. The one-time effects (ShowEffect and the like) are methods; the lasting
    /// ones are Emitters, tied to an object by its XML's &lt;Effect&gt; or started by a level up.
    /// </summary>
    public sealed class Effects
    {
        private readonly Particles particles; private readonly Random random;
        private readonly List<Emitter> emitters = new List<Emitter>(); private readonly List<Picture> pictures = new List<Picture>(); private readonly Stack<Picture> pool = new Stack<Picture>();
        private readonly Dictionary<Entity, int> healAt = new Dictionary<Entity, int>(); private readonly List<Entity> healed = new List<Entity>();
        private readonly Outlined outlined = new Outlined();
        private World world;

        /// <summary>Option reduceParticles (2 all, 1 fewer, 0 hardly any) and disableAllParticles.</summary>
        public int Quality = 2; public bool NoParticles;

        public Effects(Particles particles) { this.particles = particles; random = particles.Random; }
        /// <summary>Exalted's look: abilities burst and strike instead of throwing squares.</summary>
        public Magic.MagicView Magic; private bool Real => Magic != null && Magic.On;
        public void Enter(World w) { Clear(); world = w; }
        public void Clear() { emitters.Clear(); foreach (var p in pictures) { p.Go = null; pool.Push(p); } pictures.Clear(); healAt.Clear(); world = null; }

        private int Pick(int all, int fewer, int least) => Quality == 1 ? fewer : Quality == 0 ? least : all;
        private double Turn => 2 * Math.PI * random.NextDouble();
        private static double Dist(double ax, double ay, double bx, double by) => Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));

        // ---- one-time effects ----

        /// <summary>Sparkers from a middle to n points around it: Nova, AOE, Burst; inward: Collapse.</summary>
        private void Rays(int n, int size, uint color, double x, double y, double radius, Func<int> life, bool inward = false)
        {
            for (int i = 0; i < n; i++)
            {
                double a = i * 2 * Math.PI / n, ex = x + radius * Math.Cos(a), ey = y + radius * Math.Sin(a);
                if (inward) particles.Sparker(size, color, life(), ex, ey, x, y); else particles.Sparker(size, color, life(), x, y, ex, ey);
            }
        }
        private static readonly Func<int> Life200 = () => 200;

        /// <summary>AOEEffect: not thinned by any option.</summary>
        public void Blast(uint color, double x, double y, double radius) { if (Real) { Magic.Nova(color, x, y, radius); return; } Rays((int)(4 + radius * 2), 200, color, x, y, radius, Life200); }
        public void Nova(uint color, double x, double y, double radius) { if (Real) { Magic.Nova(color, x, y, radius); return; } Rays(Pick((int)(4 + radius * 2), (int)(radius * 2), (int)radius), 10, color, x, y, radius, Life200); }
        public void Burst(uint color, double x, double y, double edgeX, double edgeY) { if (Real) { Magic.Nova(color, x, y, Dist(x, y, edgeX, edgeY)); return; } Rays(Pick(24, 12, 1), 100, color, x, y, Dist(x, y, edgeX, edgeY), () => 100 + (int)(random.NextDouble() * 200)); }
        public void Collapse(uint color, double x, double y, double edgeX, double edgeY) { if (Real) { Magic.Nova(color, x, y, Dist(x, y, edgeX, edgeY), true); return; } Rays(Pick(24, 12, 1), 300, color, x, y, Dist(x, y, edgeX, edgeY), Life200, true); }

        public void Ring(uint color, double x, double y, double radius)
        {
            if (Real) { Magic.Nova(color, x, y, radius); return; }
            for (int i = 0, n = Pick(12, 6, 1); i < n; i++)
            {
                double a = i * 2 * Math.PI / n, cos = Math.Cos(a) * radius, sin = Math.Sin(a) * radius;
                particles.Sparker(0, color, 200, x + cos * 0.9, y + sin * 0.9, x + cos, y + sin);
            }
        }

        public void Cone(uint color, double x, double y, double targetX, double targetY, double radius)
        {
            if (Real) { double aim0 = Math.Atan2(targetY - y, targetX - x); for (int i = -2; i <= 2; i++) Magic.Strike(color, x, y, x + radius * Math.Cos(aim0 + i * 0.26), y + radius * Math.Sin(aim0 + i * 0.26), false); return; }
            const double arc = Math.PI / 3; double aim = Math.Atan2(targetY - y, targetX - x);
            for (int i = 0, n = Pick(7, 4, 1); i < n; i++) { double a = aim - arc / 2 + i * arc / n; particles.Sparker(200, color, 100, x, y, x + radius * Math.Cos(a), y + radius * Math.Sin(a)); }
        }

        /// <summary>Flash's Point.interpolate(start, end, f) is the end at 0 and the start at 1.</summary>
        public void Line(uint color, double x, double y, double endX, double endY)
        {
            if (Real) { Magic.Strike(color, x, y, endX, endY, false); return; }
            for (int i = 0, n = Pick(30, 15, 4); i < n; i++) { double f = (double)i / n; particles.Spark(100, color, 700, 0.5, particles.PlusMinus(1), particles.PlusMinus(1), endX + f * (x - endX), endY + f * (y - endY)); }
        }

        public void Lightning(uint color, double x, double y, double endX, double endY, int size)
        {
            if (Real) { Magic.Strike(color, x, y, endX, endY, true); return; }
            double d = Dist(x, y, endX, endY);
            for (int i = 0, n = Pick((int)(d * 3), (int)(d * 2), (int)(3 + d)); i < n; i++)
            {
                double f = (double)i / n, off = d / 200 * Math.Min(i, n - i);
                particles.Spark(size, color, (int)(1000 - f * 900), 0.5, 0, 0, endX + f * (x - endX) + particles.PlusMinus(off), endY + f * (y - endY) + particles.PlusMinus(off));
            }
        }

        public void Teleport(double x, double y)
        {
            if (Real) { Magic.Flash(0x5A8CFF, x, y, 22, 60); return; }
            for (int i = 0, n = Pick(20, 10, 1); i < n; i++)
            {
                double a = Turn, r = 0.7 * random.NextDouble(); var p = particles.Add(Particles.Kind.Rise, 0x0000FF, x + r * Math.Cos(a), y + r * Math.Sin(a), 0, 50, 500 + (int)(1000 * random.NextDouble()));
                if (p != null) p.Dz = 0.1;
            }
        }

        public void Stream(uint color, double x, double y, double endX, double endY)
        {
            for (int i = 0, n = Pick(5, 2, 1); i < n; i++)
            {
                var p = particles.Add(Particles.Kind.Stream, color, x, y, 1.85, particles.RandomSize(), 1500 + (int)(random.NextDouble() * 3000)); if (p == null) continue;
                p.Dx = (endX - x) / p.Life; p.Dy = (endY - y) / p.Life; double v = Dist(x, y, endX, endY) / p.Life;
                if (v > 0) { p.EndX = p.Dy / v * 0.25; p.EndY = -p.Dx / v * 0.25; } else p.EndX = p.EndY = 0;
                p.Period = 0.25 + random.NextDouble() * 0.5;
            }
        }

        public void Flow(uint color, double x, double y, Entity to)
        {
            for (int i = 0, n = Pick(5, 2, 1); i < n; i++)
            {
                var p = particles.Add(Particles.Kind.Flow, color, x, y, 0.5, particles.RandomSize()); if (p == null) continue;
                p.Go = to; p.Speed = random.NextDouble() * 5; p.Radius = Math.Sqrt((double)to.X * to.X + (double)to.Y * to.Y); // measured from (0, 0), as it is there before addObj
            }
        }

        public void Throw(uint color, double x, double y, double endX, double endY, int duration)
        {
            if (Real) { Magic.Lob(color, x, y, endX, endY, duration == 0 ? 1500 : duration); return; }
            var p = particles.Add(Particles.Kind.Throw, color, x, y, 0, 200, duration == 0 ? 1500 : duration);
            if (p != null) { p.Dx = (endX - x) / p.Life; p.Dy = (endY - y) / p.Life; }
        }

        public void Poison(uint color, double x, double y)
        {
            if (Real) { Magic.Motes(color, x, y, 9); return; }
            for (int i = 0, n = Pick(10, 5, 1), life = Pick(400, 200, 100); i < n; i++) particles.Spark(100, color, life, 0.75, particles.PlusMinus(4), particles.PlusMinus(4), x, y);
        }

        public void Heal(uint color, Entity go)
        {
            if (NoParticles) return; if (Real) { Magic.Motes(color, go.X, go.Y, 12); return; }
            for (int i = 0, n = Pick(10, 5, 1); i < n; i++) particles.Heal(go, color, go.X, go.Y, 2 * Math.PI * i / n, 0.3 + 0.4 * random.NextDouble());
        }

        public void BreadCrumb(uint color, Entity go)
        {
            if (NoParticles) return;
            var p = particles.Add(Particles.Kind.Crumb, color, go.X + (random.NextDouble() - 0.5) * 0.3, go.Y + (random.NextDouble() - 0.5) * 0.3, 0.1, 90, 1200); if (p == null) return;
            double a = Turn, v = 0.004 + random.NextDouble() * 0.003; p.Dx = Math.Cos(a) * v; p.Dy = Math.Sin(a) * v;
        }

        // ---- lasting effects ----

        private enum Lasting { Swirl, Circle, Heart, Fountain, Snowy, Beam, Vent, Bubbles, Gas, Pictures, Generator, Notes }

        private sealed class Emitter
        {
            public Lasting Kind; public Entity Go; public EffectDef Fx; public bool OfObject;
            public int Last = -1, Start = -1, Life, Amount; public double Radius, X, Y, Made, Time, Cooldown; public bool Begun, Bounce;
            public uint Color; public Particles.P[] Parts;
        }

        /// <summary>LevelUpEffect: two strands of 20 rising for two seconds.</summary>
        public void LevelUp(Entity go, uint color) => emitters.Add(new Emitter { Kind = Lasting.Swirl, Go = go, Color = color & 0xFFFFFF, Life = 2000, Amount = 20, Parts = new Particles.P[40] });
        /// <summary>InspireEffect: the same, 5 each for one second, overshooting; and SpritesProjectEffect: the ring of music notes.</summary>
        public void Inspire(Entity go, double noteRadius)
        {
            emitters.Add(new Emitter { Kind = Lasting.Swirl, Go = go, Color = 0xFFBA00, Life = 1000, Amount = 5, Parts = new Particles.P[10], Bounce = true });
            emitters.RemoveAll(e => e.Kind == Lasting.Notes && e.Go == go); // spritesProjectEffect.destroy
            emitters.Add(new Emitter { Kind = Lasting.Notes, Go = go, Radius = noteRadius });
        }

        /// <summary>ParticleEffect.fromProps: the effect an object's picture carries.</summary>
        public void Attach(Entity go, EffectDef fx, bool worldParticles)
        {
            if (fx == null || go.Def == null || !go.Def.IsPlayer && !go.Def.IsEnemy && !worldParticles) return;
            var e = new Emitter { Go = go, Fx = fx, OfObject = true, Color = fx.Color, Life = (int)(fx.Life * 1000), Amount = fx.Amount, Radius = fx.MinRadius };
            switch (fx.Id)
            {
                case "ExplosionComplex": Explode(e); return;
                case "Snowflake": Snowflake(e); return;
                case "Fountain": e.Kind = Lasting.Fountain; if (e.Color == 0) e.Color = 4285909; break;
                case "FountainSnowy": e.Kind = Lasting.Snowy; break;
                case "SkyBeam": e.Kind = Lasting.Beam; break;
                case "Circle": e.Kind = Lasting.Circle; break;
                case "Heart": e.Kind = Lasting.Heart; break;
                case "Gas": e.Kind = Lasting.Gas; break;
                case "Vent": e.Kind = Lasting.Vent; break;
                case "Bubbles": e.Kind = Lasting.Bubbles; break;
                case "XMLEffect": e.Kind = Lasting.Pictures; break;
                case "CustomParticles": e.Kind = Lasting.Generator; break;
                default: return; // "Vortex" too: its particles are made with size 0 and never drawn again bigger, so the AIR client shows nothing
            }
            emitters.Add(e);
        }

        public void Detach(Entity go)
        {
            for (int i = emitters.Count - 1; i >= 0; i--)
                if (emitters[i].Go == go && emitters[i].OfObject) { End(emitters[i]); if (emitters[i].Kind == Lasting.Generator) particles.DropFree(go); emitters.RemoveAt(i); }
        }

        private static void End(Emitter e) { if (e.Parts != null) for (int i = 0; i < e.Parts.Length; i++) { if (e.Parts[i] != null) e.Parts[i].Alive = false; e.Parts[i] = null; } }

        private void Explode(Emitter e) // runEasyRendering: a sixth of them
        {
            for (int i = 0, n = e.Amount / 6; i < n; i++)
            {
                double a = Turn, r = e.Fx.MinRadius + random.NextDouble() * (e.Fx.MaxRadius - e.Fx.MinRadius), t = 0.008 * e.Life;
                particles.Drift(e.Color, 0.2, e.Fx.Size, e.Life, r * Math.Cos(a) / t, r * Math.Sin(a) / t, e.Go.X, e.Go.Y);
            }
        }

        private void Snowflake(Emitter e)
        {
            double r = e.Fx.MinRadius + random.NextDouble() * (e.Fx.MaxRadius - e.Fx.MinRadius);
            for (int i = 0; i < 6; i++) particles.Flake(e.Fx.Size, Between(e.Fx.Color, e.Fx.Color2), e.Life, i * 2 * Math.PI / 6, r, true, e.Go.X, e.Go.Y);
        }

        /// <summary>ColorUtil.rangeRandomSmart.</summary>
        private uint Between(uint a, uint b)
        {
            uint C(int shift) { double x = a >> shift & 255, y = b >> shift & 255; return (uint)(y + random.NextDouble() * (x - y)); }
            uint r = C(16), g = C(8); return r << 16 | g << 8 | C(0);
        }
        /// <summary>ColorUtil.randomSmart: 5 % up or down a channel.</summary>
        private uint Near(uint a)
        {
            uint C(int shift) { double x = a >> shift & 255; return (uint)Math.Max(0, Math.Min(255, x + particles.PlusMinus(x * 0.05))); }
            uint r = C(16), g = C(8); return r << 16 | g << 8 | C(0);
        }

        /// <summary>HealingEffect: a white square every half second around each healing player.</summary>
        public void Healing(World w, bool on)
        {
            healed.Clear();
            foreach (var e in w.Entities.Values) if (on && e.IsPlayer && e.Is(Cond.Healing) && !e.Is(Cond.Paused)) healed.Add(e);
            if (healAt.Count > healed.Count) { foreach (var e in new List<Entity>(healAt.Keys)) if (!healed.Contains(e)) healAt.Remove(e); }
            foreach (var e in healed) if (!healAt.ContainsKey(e)) healAt[e] = 0;
        }

        private int frameLeft; // the emitters that make one particle a frame do so at the AIR client's 60 frames a second

        public void Update(int now, int dt)
        {
            if (world == null) return;
            foreach (var e in healed)
                if (now - healAt[e] > 500) { healAt[e] = now; particles.Heal(e, 0xFFFFFF, e.X, e.Y, Turn, 0.3 + 0.4 * random.NextDouble()); }
            frameLeft -= dt; bool frame = frameLeft <= 0; if (frame) frameLeft = Math.Max(0, frameLeft + 16);
            for (int i = emitters.Count - 1; i >= 0; i--)
            {
                Emitter e = emitters[i];
                if (!world.Entities.ContainsKey(e.Go.Id) || !Run(e, now, dt, frame)) { End(e); emitters.RemoveAt(i); }
            }
            for (int i = pictures.Count - 1; i >= 0; i--)
                if (!Move(pictures[i], dt)) { pictures[i].Go = null; pool.Push(pictures[i]); pictures[i] = pictures[pictures.Count - 1]; pictures.RemoveAt(pictures.Count - 1); }
        }

        private bool Run(Emitter e, int now, int dt, bool frame)
        {
            if (e.Last < 0 && e.Kind != Lasting.Swirl) e.Last = Math.Max(0, now - 400);
            double x = e.Go.X, y = e.Go.Y, s = dt / 1000.0;
            switch (e.Kind)
            {
                case Lasting.Swirl:
                    if (e.Start < 0) e.Start = now;
                    double t = (now - e.Start) / (double)e.Life; if (t >= 1) return false;
                    Swirl(e, 0, 0, t); Swirl(e, e.Amount, Math.PI, t); return true;
                case Lasting.Circle:
                    if (!e.Begun)
                    {
                        e.Begun = true; e.Parts = new Particles.P[e.Amount];
                        for (int i = 0; i < e.Amount; i++)
                        {
                            var p = e.Parts[i] = particles.Add(Particles.Kind.Circle, Near(e.Color), x, y, 0.2 + random.NextDouble() * 0.2, 100 + (int)(random.NextDouble() * 20)); if (p == null) continue;
                            p.Angle = 2 * Math.PI / e.Amount * i; p.Radius = e.Radius; p.Speed = e.Fx.Speed; p.X = x + p.Radius * Math.Cos(p.Angle); p.Y = y + p.Radius * Math.Sin(p.Angle);
                        }
                    }
                    foreach (var p in e.Parts) if (p != null) p.Radius = e.Radius;
                    e.Radius = Math.Min(e.Radius + e.Fx.Rise * s, e.Fx.MaxRadius); return (e.Life -= dt) > 0;
                case Lasting.Heart:
                    if (!e.Begun)
                    {
                        e.Begun = true; e.Parts = new Particles.P[e.Amount]; double step = 2 * Math.PI / e.Amount;
                        for (int i = 0; i < e.Amount; i++)
                        {
                            var p = e.Parts[i] = particles.Add(Particles.Kind.Heart, Between(e.Fx.Color, e.Fx.Color2), x, y, 0.4 + Math.Sin(step * i * 1.5) * 0.05, 140 + (int)(random.NextDouble() * 40)); if (p == null) continue;
                            p.Speed = 0.97 + random.NextDouble() * 0.06; p.Radius = e.Radius; p.Start = (int)(now + step * i * 1000); Particles.HeartAt(p, (now - p.Start) / 1000.0);
                        }
                    }
                    foreach (var p in e.Parts) if (p != null) p.Radius = e.Radius;
                    e.Radius = e.Life <= 500 ? Math.Max(e.Radius - 2 * e.Fx.MaxRadius * s, 0) : Math.Min(e.Radius + e.Fx.Rise * s, e.Fx.MaxRadius); return (e.Life -= dt) > 0;
                case Lasting.Fountain: if (frame) { for (int i = e.Last / 150; i < now / 150.0; i++) Spring(e, Particles.Kind.Fountain, i * 150, now); e.Last = now; } return true;
                case Lasting.Snowy: if (frame) { for (int i = e.Last / 50; i < now / 50.0; i += 2) Spring(e, Particles.Kind.Snowy, i * 50, now); e.Last = now; } return true;
                case Lasting.Beam:
                    for (int i = e.Last / 30; i < now / 30; i++)
                    {
                        double a = Turn, r = random.NextDouble() * e.Radius; var p = particles.Add(Particles.Kind.Beam, e.Color, x + r * Math.Cos(a), y + r * Math.Sin(a), e.Fx.ZOffset, 80 + (int)(random.NextDouble() * 40)); if (p == null) continue;
                        p.Dz = e.Fx.ZOffset; p.Speed = e.Fx.Speed + (e.Fx.MaxRadius - r); p.Start = i * 30;
                    }
                    e.Radius = Math.Min(e.Radius + e.Fx.Rise * s, e.Fx.MaxRadius); e.Last = now; return true;
                case Lasting.Vent:
                    for (int i = e.Last / 50; i < now / 50; i++)
                    {
                        double a = random.NextDouble() * Math.PI, r = random.NextDouble() * 0.4, v = random.NextDouble();
                        var p = particles.Add(Particles.Kind.Vent, 2542335, x + r * Math.Cos(a), y + r * Math.Sin(a), 0, 75 + (int)(v * 50)); if (p != null) { p.Speed = 2.5 - v * 1.5; p.Start = i * 50; p.Z = p.Speed * (now - p.Start) / 1000; }
                    }
                    e.Last = now; return true;
                case Lasting.Bubbles:
                    double rate = (1 - e.Fx.Rate) * 400 + 1; if (rate < 1) rate = 1;
                    for (int i = (int)(e.Last / rate); i < (int)(now / rate); i++)
                    {
                        double a = random.NextDouble() * Math.PI, r = random.NextDouble() * 0.4, v = random.NextDouble();
                        var p = particles.Add(Particles.Kind.Bubble, e.Color, x + r * Math.Cos(a), y + r * Math.Sin(a), 0, 75 + (int)(random.NextDouble() * 50), (int)(e.Life - e.Life * (v * (1 - e.Fx.LifeVariance)))); if (p == null) continue;
                        p.Speed = (e.Fx.Speed - e.Fx.Speed * (v * (1 - e.Fx.SpeedVariance))) * 10; p.Start = (int)(i * rate); p.Radius = e.Fx.Spread; p.Dx = random.NextDouble() * e.Fx.Spread - 0.1; p.Dy = random.NextDouble() * e.Fx.Spread - 0.1;
                    }
                    e.Last = now; return true;
                case Lasting.Gas:
                    if (frame) for (int i = 0; i < e.Fx.Rate; i++)
                    {
                        double v = random.NextDouble(), speed = e.Fx.Speed - e.Fx.Speed * (v * (1 - e.Fx.SpeedVariance));
                        var p = particles.Add(Particles.Kind.Gas, e.Color, x, y, 0.75, (int)((random.NextDouble() + 0.3) * 200), Math.Max(1, (int)(e.Life - e.Life * (v * e.Fx.LifeVariance)))); if (p == null) continue;
                        p.Radius = e.Fx.Spread; p.Dx = particles.PlusMinus(speed); p.Dy = particles.PlusMinus(speed);
                    }
                    return true;
                case Lasting.Pictures:
                    if ((e.Cooldown -= s) >= 0) return true;
                    e.Cooldown = e.Fx.Cooldown; double turn = Turn;
                    Show(new Picture { Kind = Lasting.Pictures, Particle = e.Fx.Particle, X = x, Y = y, Left = -1, Dx = Math.Cos(turn) * 0.5, Dy = Math.Sin(turn) * 0.5 }); return true;
                case Lasting.Generator: Generate(e, s); return true;
                default: // Notes: once, 50 ms after it began
                    if (e.Start < 0) e.Start = now;
                    if (now - e.Start < 50) return true;
                    for (int i = 0, n = (int)(8 + e.Radius * 2); i < n; i++)
                    {
                        double a = i * 2 * Math.PI / n;
                        Show(new Picture { Kind = Lasting.Notes, Go = e.Go, X = x, Y = y, Turn = a, Dx = Math.Sin(a) * e.Radius, Dy = Math.Cos(a) * e.Radius, Life = 333, Left = 333, Cell = (int)(random.NextDouble() * 9) });
                    }
                    return false;
            }
        }

        /// <summary>updateSwirl. The parts wait their turn below the ground, circle upwards, and go at one tile high.</summary>
        private void Swirl(Emitter e, int first, double phase, double t)
        {
            double k = t; if (e.Bounce) { double b = t - 1; k = b * b * (2.70158 * b + 1.70158) + 1; } // Back.easeOut
            for (int i = 0; i < e.Amount; i++)
            {
                double share = (double)i / e.Amount, z = k * 2 - 1 + share; ref var p = ref e.Parts[first + i];
                if (z < 0) { if (p != null) p.Z = z; continue; }
                if (z > 1) { if (p != null) { p.Alive = false; p = null; } continue; }
                double a = 2 * Math.PI * share + 2 * Math.PI * k + phase, x = e.Go.X + 0.5 * Math.Cos(a), y = e.Go.Y + 0.5 * Math.Sin(a);
                if (p == null) p = particles.Add(Particles.Kind.Held, e.Color, x, y, z, 100); else { p.X = x; p.Y = y; p.Z = z; }
            }
        }

        private void Spring(Emitter e, Particles.Kind kind, int start, int now)
        {
            double a = Turn, cos = Math.Cos(a), sin = Math.Sin(a), age = now - start, s = age / 1000;
            var p = particles.Add(kind, e.Color, e.Go.X, e.Go.Y, kind == Particles.Kind.Fountain ? 0.75 + 6.5 * s - 4.9 * s * s : 0.75 + 2 * s - 0.8 * s * s, 100);
            if (p != null) { p.Dx = cos; p.Dy = sin; p.Start = start; } // addObj puts it back on the spot, whatever restart moved
        }

        private void Generate(Emitter e, double s)
        {
            var fx = e.Fx; double V(double v) => v * (2 * random.NextDouble() - 1);
            e.Time += s; int n = (int)(fx.Rate * e.Time - e.Made); e.Made += n;
            for (int i = 0; i < n; i++)
            {
                var p = particles.Add(Particles.Kind.Free, e.Color, e.Go.X + V(fx.RangeX), e.Go.Y + V(fx.RangeY), (int)(e.Go.Z + fx.ZOffset), fx.Size * 20); if (p == null) continue; // Size is in pixels here
                p.Go = e.Go; p.Period = fx.Life + V(fx.LifeVariance); p.Dx = fx.Speed + V(fx.SpeedVariance); p.Dy = fx.Speed + V(fx.SpeedVariance); p.Dz = fx.Rise + V(fx.RiseVariance); p.EndX = fx.RiseAcc;
            }
        }

        // ---- pictures: ThrownProjectile, XMLParticle, NoteParticle ----

        private sealed class Picture
        {
            public Lasting Kind; public string Particle; public ParticleDef Def; public ObjectDef Object; public ObjectAnimation Animation; public Entity Go;
            public double X, Y, Z, Dx, Dy, Turn, StartX, StartY; public int Life, Left, Cell, Seed; public bool Thrown;
            public void From(Picture o)
            {
                Kind = o.Kind; Particle = o.Particle; Def = null; Object = o.Object; Animation = null; Go = o.Go; X = o.X; Y = o.Y; Z = o.Z; Dx = o.Dx; Dy = o.Dy; Turn = o.Turn;
                StartX = o.X; StartY = o.Y; Life = o.Life; Left = o.Left; Cell = o.Cell; Seed = o.Seed; Thrown = o.Thrown;
            }
        }
        private int seeds;
        private void Show(Picture made) { made.Seed = seeds++; var p = pool.Count > 0 ? pool.Pop() : new Picture(); p.From(made); pictures.Add(p); }

        /// <summary>ThrowProjectileEffect: an object's picture turning in the air for duration ms.</summary>
        public void ThrowObject(ObjectDef what, double x, double y, double endX, double endY, int duration)
        {
            if (what == null || world == null || x < 0 || y < 0 || x >= world.Width || y >= world.Height) return;
            int life = duration == 0 ? 1500 : duration;
            Show(new Picture { Thrown = true, Object = what, X = x, Y = y, Dx = (endX - x) / life, Dy = (endY - y) / life, Life = life, Left = life });
        }

        private static bool Move(Picture p, int dt)
        {
            if (p.Kind == Lasting.Pictures && !p.Thrown)
            {
                if (p.Left < 0) return true; // its Duration is read when it is first drawn
                p.X += p.Dx * dt / 1000; p.Y += p.Dy * dt / 1000; return (p.Left -= dt) > 0;
            }
            if ((p.Left -= dt) <= 0) return false;
            if (p.Thrown) { p.X += p.Dx * dt; p.Y += p.Dy * dt; p.Z = Math.Sin((double)p.Left / p.Life * Math.PI) * 2; p.Turn += 0.2 * dt * 0.06; return true; } // 0.2 a frame
            double done = 1 - (double)p.Left / p.Life, k = done >= 1 ? 1 : 1 - Math.Pow(2, -10 * done); // Expo.easeOut
            p.X = p.Go.X + k * p.Dx; p.Y = p.Go.Y + k * p.Dy; return true;
        }

        private WorldView.PixelSource pixels; internal WorldView.PixelSource Pixels { set => pixels = value; }
        public void Draw(IWorldView view, ISprites sprites, IGameData data, int now, int dt)
        {
            if (sprites == null) return;
            foreach (var p in pictures)
            {
                SpriteRef s; int size = 80, glow = 0; float turn = 0, z = (float)p.Z;
                bool deep = view is WorldView.WorldViewSystem w && w.Deep;
                if (p.Thrown) { s = sprites.Of(p.Object, p.Seed); turn = (float)p.Turn; if (deep && s.Valid && World3D.ShotModels.Hurl(p.Object, WorldView.Cell.Of(pixels, s.Texture, s.Uv, s.Width, s.Height), p.X, p.Y, p.Z + 0.3, turn)) continue; }
                else if (p.Kind == Lasting.Notes) { s = sprites.Get("lofiparticlesMusicNotes", p.Cell); glow = 0xFFCF40; size = p.Go.Def != null && sprites.Of(p.Go.Def, p.Go.Id).Height == 8 ? 50 : 80; turn = (float)(-p.Turn - view.CameraAngle); if (deep && World3D.ShotModels.Hang(World3D.Bit.Note, 0xFFCF40, p.X, p.Y, p.Z + 0.5, size / 80f * 0.42f, (float)p.Turn + p.Cell)) continue; }
                else
                {
                    if (p.Def == null)
                    {
                        p.Def = data?.Particle(p.Particle); if (p.Def == null) { p.Left = 0; continue; }
                        p.Left = (int)(p.Def.Duration * 1000); p.Z = p.Def.Z; if (p.Def.Animations != null) p.Animation = new ObjectAnimation(p.Def.Animations);
                    }
                    int seed = p.Seed; var shown = p.Animation?.At(now, out seed) ?? p.Def.Texture;
                    s = sprites.Of(shown, seed); size = p.Def.Size;
                    z = (float)p.Z + (s.Height * size / 20f / 2 + 12) / 50; // it stands on its spot, 12 pixels of empty border under it
                }
                s = outlined.Get(s, size, glow);
                if (s.Valid) view.DrawSprite(s, (float)p.X, (float)p.Y, z, 20, turn, Color.white);
            }
        }
    }
}
