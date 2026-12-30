using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace RotfReborn.Combat
{
    /// <summary>
    /// The small squares of objects/particles: every Particle class of the AIR client is one Kind here, moved with its own numbers.
    /// Pooled; nothing is allocated once the pool has grown. A new one is drawn once where it began and moves from the next frame on, as map.objsToAdd_.
    /// </summary>
    public sealed class Particles
    {
        public enum Kind : byte { Spark, Sparker, Drift, Crumb, Rise, Heal, Stream, Flow, Held, Throw, Circle, Heart, Fountain, Snowy, Beam, Vent, Bubble, Gas, Flake, Free }

        public sealed class P
        {
            public Kind Kind; public double X, Y, Z, Dx, Dy, Dz, PathX, PathY, EndX, EndY, Angle, Radius, Speed, Period;
            public int Size, StartSize, Left, Life, Start; public uint Color, Shown; public Entity Go; public bool Alive, Split, Counted;
        }

        private readonly List<P> live = new List<P>(), born = new List<P>();
        private readonly Stack<P> pool = new Stack<P>();
        private readonly Random random;
        private int counted;
        private World world;
        /// <summary>Particle.canSpawn: blood, hit sparks and shot trails stop at 500 squares.</summary>
        public bool CanSpawn => counted < 500;
        public int Count => live.Count;
        public Random Random => random;

        public Particles(Random random) { this.random = random; }
        public void Enter(World w) { Clear(); world = w; }
        public void Clear() { foreach (var p in live) pool.Push(p); foreach (var p in born) pool.Push(p); live.Clear(); born.Clear(); counted = 0; }

        /// <summary>RandomUtil.plusMinus.</summary>
        public double PlusMinus(double v) => random.NextDouble() * v * 2 - v;
        private bool Inside(double x, double y) => world != null && x >= 0 && y >= 0 && x < world.Width && y < world.Height;
        private static int Px(int percent) => (int)(percent / 100.0 * 5);
        private static int Px(double percent) => Px((int)percent);

        /// <summary>A new particle at a place, or null off the map (addTo fails there). size is Particle's percent.</summary>
        public P Add(Kind kind, uint color, double x, double y, double z, int size, int life = 0)
        {
            if (!Inside(x, y)) return null;
            P p = pool.Count > 0 ? pool.Pop() : new P();
            p.Kind = kind; p.X = p.PathX = x; p.Y = p.PathY = y; p.Z = z; p.Dx = p.Dy = p.Dz = 0; p.Color = color; p.Shown = Shade(color); p.StartSize = size; p.Size = Px(size);
            p.Left = p.Life = life; p.Start = 0; p.Go = null; p.Alive = true; p.Split = false; p.Angle = p.Radius = p.Speed = p.Period = 0; p.Counted = kind != Kind.Free;
            if (p.Counted) counted++;
            born.Add(p);
            return p;
        }

        /// <summary>Particle.updateTexture: 16 steps a channel, so that few textures are needed.</summary>
        private static uint Shade(uint c) { c &= 0xF0F0F0; return c | c >> 4; }

        // ---- the constructors that need more than Add ----

        public void Spark(int size, uint color, int life, double z, double dx, double dy, double x, double y)
        {
            P p = Add(Kind.Spark, color, x, y, z, size, life); if (p != null) { p.Dx = dx; p.Dy = dy; }
        }
        /// <summary>SparkerParticle: runs from a to b and leaves sparks.</summary>
        public void Sparker(int size, uint color, int life, double ax, double ay, double bx, double by)
        {
            P p = Add(Kind.Sparker, color, ax, ay, 0, size, life); if (p != null) { p.Dx = (bx - ax) / life; p.Dy = (by - ay) / life; }
        }
        /// <summary>HitParticle, ExplosionParticle and ExplosionComplexParticle.</summary>
        public void Drift(uint color, double z, int size, int life, double dx, double dy, double x, double y)
        {
            P p = Add(Kind.Drift, color, x, y, z, size, life); if (p != null) { p.Dx = dx; p.Dy = dy; }
        }
        public void Heal(Entity go, uint color, double x, double y, double angle, double dist)
        {
            P p = Add(Kind.Heal, color, x + dist * Math.Cos(angle), y + dist * Math.Sin(angle), random.NextDouble() * 0.3, RandomSize(), 1000);
            if (p != null) { p.Go = go; p.Angle = angle; p.Radius = dist; p.Dz = 0.1 + random.NextDouble() * 0.1; }
        }
        /// <summary>The 60 to 140 % of heal, stream and flow particles.</summary>
        public int RandomSize() => (3 + (int)(random.NextDouble() * 5)) * 20;

        // ---- each frame ----

        /// <summary>Takes away what a ParticleGenerator made, as its removeFromMap.</summary>
        public void DropFree(Entity go)
        {
            foreach (var p in live) if (p.Kind == Kind.Free && p.Go == go) p.Alive = false;
            foreach (var p in born) if (p.Kind == Kind.Free && p.Go == go) p.Alive = false;
        }

        public void Update(int now, int dt)
        {
            for (int i = 0; i < live.Count; i++) live[i].Alive = Step(live[i], now, dt);
            int kept = 0;
            for (int i = 0; i < live.Count; i++)
            {
                P p = live[i];
                if (p.Alive) live[kept++] = p; else { if (p.Counted) counted--; p.Go = null; pool.Push(p); }
            }
            live.RemoveRange(kept, live.Count - kept);
            live.AddRange(born); born.Clear();
        }

        private bool Move(P p, double x, double y) { if (!Inside(x, y)) return false; p.X = x; p.Y = y; return true; }

        private bool Step(P p, int now, int dt)
        {
            if (!p.Alive) return false;
            double s, z;
            switch (p.Kind)
            {
                case Kind.Spark:
                    if ((p.Left -= dt) <= 0) return false;
                    p.X += p.Dx * dt / 1000; p.Y += p.Dy * dt / 1000; p.Size = Px((double)p.Left / p.Life * p.StartSize); return true;
                case Kind.Gas:
                    if ((p.Left -= dt) <= 0) return false;
                    p.X += p.Dx * (random.NextDouble() * p.Radius) * dt / 1000; p.Y += p.Dy * (random.NextDouble() * p.Radius) * dt / 1000; p.Size = Px((double)p.Left / p.Life * p.StartSize); return true;
                case Kind.Sparker:
                    if ((p.Left -= dt) <= 0) return false;
                    p.PathX += p.Dx * dt; p.PathY += p.Dy * dt; Move(p, p.PathX, p.PathY);
                    Spark((int)(100 * (p.Z + 1)), p.Color, 600, p.Z, PlusMinus(1), PlusMinus(1), p.PathX, p.PathY); return true;
                case Kind.Throw:
                    if ((p.Left -= dt) <= 0) return false;
                    p.Z = Math.Sin((double)p.Left / p.Life * Math.PI) * 2; p.Size = 0; // the thrown square itself shows nothing, only its sparks
                    p.PathX += p.Dx * dt; p.PathY += p.Dy * dt; Move(p, p.PathX, p.PathY);
                    Spark((int)(100 * (p.Z + 1)), p.Color, 400, p.Z, PlusMinus(1), PlusMinus(1), p.PathX, p.PathY); return true;
                case Kind.Drift:
                    if ((p.Left -= dt) <= 0) return false;
                    p.X += p.Dx * dt * 0.008; p.Y += p.Dy * dt * 0.008; return true;
                case Kind.Crumb:
                    if ((p.Left -= dt) <= 0) return false;
                    p.X += p.Dx * dt; p.Y += p.Dy * dt; s = Math.Pow(0.97, dt * 0.06); p.Dx *= s; p.Dy *= s; return true; // 0.97 a frame, at the AIR client's 60
                case Kind.Rise: // TeleportParticle
                    if ((p.Left -= dt) <= 0) return false;
                    p.Z += p.Dz * dt * 0.008; return true;
                case Kind.Heal:
                    if ((p.Left -= dt) <= 0) return false;
                    p.X = p.Go.X + p.Radius * Math.Cos(p.Angle); p.Y = p.Go.Y + p.Radius * Math.Sin(p.Angle); p.Z += p.Dz * dt * 0.008; return true;
                case Kind.Stream:
                    if ((p.Left -= dt) <= 0) return false;
                    p.PathX += p.Dx * dt; p.PathY += p.Dy * dt; s = Math.Sin(p.Left / 1000.0 / p.Period);
                    Move(p, p.PathX + p.EndX * s, p.PathY + p.EndY * s); return true; // EndX, EndY: how far it swings aside
                case Kind.Flow:
                {
                    double gx = p.Go.X - p.X, gy = p.Go.Y - p.Y, d = Math.Sqrt(gx * gx + gy * gy);
                    if (d < 0.5) return false;
                    p.Speed += 8.0 * dt / 1000; p.Radius -= p.Speed * dt / 1000; // Radius: maxDist_
                    double to = d - p.Speed * dt / 1000; if (to > p.Radius) to = p.Radius;
                    Move(p, p.Go.X - gx * (to / d), p.Go.Y - gy * (to / d)); return true;
                }
                case Kind.Circle:
                    p.X = p.PathX + p.Radius * Math.Cos(p.Angle); p.Y = p.PathY + p.Radius * Math.Sin(p.Angle); p.Angle += p.Speed * dt * 0.06; return true; // Speed is a frame's turn, at the AIR client's 60
                case Kind.Heart: HeartAt(p, (now - p.Start) / 1000.0); return true;
                case Kind.Fountain:
                    s = (now - p.Start) / 1000.0; Move(p, p.X + p.Dx * dt * 0.0008, p.Y + p.Dy * dt * 0.0008); z = p.Z = 0.75 + 6.5 * s - 4.9 * s * s; return z > 0;
                case Kind.Snowy:
                    s = (now - p.Start) / 1000.0; Move(p, p.X + p.Dx * dt * 0.0008, p.Y + p.Dy * dt * 0.0008);
                    Move(p, p.X + random.NextDouble() * 0.1 - 0.05, p.Y + random.NextDouble() * 0.1 - 0.05); z = p.Z = 0.75 + 2 * s - 0.8 * s * s; return z > 0;
                case Kind.Beam: p.Z = p.Dz - p.Speed * ((now - p.Start) / 1000.0); return p.Z > 0; // Dz: the height it falls from
                case Kind.Vent: p.Z = p.Speed * ((now - p.Start) / 1000.0); return p.Z < 1;
                case Kind.Bubble:
                    if ((p.Left -= dt) <= 0) return false;
                    p.Z = p.Speed * ((now - p.Start) / 1000.0); if (p.Radius > 0) Move(p, p.X + p.Dx * dt * 0.0025, p.Y + p.Dy * dt * 0.0025); return true;
                case Kind.Flake:
                    if ((p.Left -= dt) <= 0) return false;
                    Move(p, p.X + p.Dx * dt, p.Y + p.Dy * dt);
                    if (p.Split && p.Left < p.Life * 0.5)
                    {
                        Flake(p.Size, p.Color, p.Left, p.Angle + Math.PI / 3, p.Radius * 0.5, false, p.X, p.Y); Flake(p.Size, p.Color, p.Left, p.Angle - Math.PI / 3, p.Radius * 0.5, false, p.X, p.Y);
                        p.Split = false;
                    }
                    Spark((int)(100 * (p.Z + 1)), p.Color, 600, p.Z, PlusMinus(1), PlusMinus(1), p.X, p.Y); return true;
                case Kind.Free: // BaseParticle, run by its ParticleGenerator: Dz grows by EndX; times in seconds
                    s = dt / 1000.0; p.Period -= s; if (p.Period <= 0) return false;
                    p.Dz += p.EndX * s; p.X += p.Dx * s; p.Y += p.Dy * s; p.Z += p.Dz * s; return true;
                default: return p.Alive; // Held: its effect moves it
            }
        }

        public void Flake(int size, uint color, int life, double angle, double radius, bool split, double x, double y)
        {
            P p = Add(Kind.Flake, color, x, y, 0, size, life); if (p == null) return;
            p.Angle = angle; p.Radius = radius; p.Split = split; p.Dx = radius * Math.Cos(angle) / life; p.Dy = radius * Math.Sin(angle) / life;
        }

        /// <summary>HeartParticle.move: PathX, PathY is the middle, Speed its own share of the radius.</summary>
        public static void HeartAt(P p, double a)
        {
            double sin = Math.Sin(a), r = p.Radius * p.Speed;
            p.X = p.PathX + sin * sin * sin * r;
            p.Y = p.PathY - (13 * Math.Cos(a) - 5 * Math.Cos(2 * a) - 2 * Math.Cos(3 * a) - Math.Cos(4 * a)) / 16 * r;
        }

        // ---- drawing ----

        private const int MaxPx = 64;
        private readonly SpriteRef[] squares = new SpriteRef[MaxPx + 1];

        /// <summary>TextureRedrawer.redrawSolidSquare in white: the tint colours it, its thin border stays black.</summary>
        private SpriteRef Square(int px)
        {
            px = Mathf.Min(px, MaxPx);
            if (squares[px].Valid) return squares[px];
            int n = px + 2;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Particle " + px };
            var c = new Color32[n * n];
            for (int i = 0; i < c.Length; i++) { int x = i % n, y = i / n; c[i] = x == 0 || y == 0 || x == n - 1 || y == n - 1 ? new Color32(0, 0, 0, 204) : new Color32(255, 255, 255, 255); }
            t.SetPixels32(c); t.Apply();
            return squares[px] = new SpriteRef { Texture = t, Uv = new Rect(0, 0, 1, 1), Width = n, Height = n };
        }

        public void Draw(IWorldView view, Magic.MagicView magic = null)
        {
            for (int i = 0; i < live.Count; i++)
            {
                P p = live[i]; if (p.Size <= 0) continue;
                if (magic != null && magic.On) { magic.Mote(p.X, p.Y, p.Z, (p.Size + 2) * 1.3f, new Color32((byte)(p.Shown >> 16), (byte)(p.Shown >> 8), (byte)p.Shown, 255)); continue; }
                view.DrawSprite(Square(p.Size), (float)p.X, (float)p.Y, (float)p.Z, 20, 0, new Color32((byte)(p.Shown >> 16), (byte)(p.Shown >> 8), (byte)p.Shown, 255));
            }
        }
    }
}
