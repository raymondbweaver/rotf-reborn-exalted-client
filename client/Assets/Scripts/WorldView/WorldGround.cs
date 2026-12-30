using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>map/Square: one tile as it is drawn. Made when something asks for it.</summary>
    public sealed class Square
    {
        public int X, Y, Type = TileBlender.Nothing; public GroundDef Def;
        /// <summary>The static object on it (square_.obj_).</summary>
        public ObjectView Object;
        /// <summary>In the frame this names it was in view, so what stands on it is drawn.</summary>
        public int LastVisible = -1;
        public int Sink; public bool Built; public Cell Own, Face, Over; public float XOffset, YOffset; public bool HasTexture => Own.Valid;
        /// <summary>faces_ is not empty: it was in view since it last changed.</summary>
        public bool HasFace, Known;
    }

    /// <summary>The ground: Map.draw's loop over the squares around the player, Square and SquareFace.</summary>
    public sealed class WorldGround
    {
        private static readonly int[] lookup = { 26171, 44789, 20333, 70429, 98257, 59393, 33961 };
        private readonly SpriteBaker baker; private readonly TileBlender blender; private readonly Func<int, GroundDef> ground; private readonly Func<TextureDef, int, Cell> cellOf;
        private readonly List<Vector3Int> offsets = new List<Vector3Int>(); private readonly List<Square> tops = new List<Square>(); private readonly System.Random random = new System.Random();
        private World world; private readonly Field<Square> squares = new Field<Square>();

        public WorldGround(SpriteBaker baker, TileBlender blender, Func<int, GroundDef> ground, Func<TextureDef, int, Cell> cellOf)
        {
            this.baker = baker; this.blender = blender; this.ground = ground; this.cellOf = cellOf;
            blender.Known = (x, y) => squares[x, y]?.Known ?? false;
            for (int x = -15; x <= 15; x++) for (int y = -15; y <= 15; y++) if (x * x + y * y <= 225) offsets.Add(new Vector3Int(x, y, x * x + y * y));
            offsets.Sort((a, b) => a.z - b.z); // buildVisOffsets: nearest first
        }

        public void Enter(World w) { world = w; squares.Enter(w.Width, w.Height); tops.Clear(); }

        /// <summary>Map.getSquare, or null outside the map.</summary>
        public Square At(int x, int y)
        {
            if (world == null || !world.Inside(x, y)) return null;
            var s = squares[x, y];
            if (s == null) { squares[x, y] = s = new Square { X = x, Y = y }; int t = world.TileAt(x, y); if (t != TileBlender.Nothing) SetType(s, t); }
            return s;
        }

        private static int Hash(int x, int y) => (int)((long)((x << 16 | y) ^ 81397550) * lookup[(x + y) % 7] % 65535);

        private void SetType(Square s, int type)
        {
            s.Type = type; s.Def = ground(type); s.Own = s.Def == null ? default : cellOf(s.Def.Texture, Hash(s.X, s.Y)); s.Built = false; s.HasFace = false;
        }

        /// <summary>Map.setGroundTile: the neighbours' blending changes too.</summary>
        public void Changed(int x, int y, int type)
        {
            if (!world.Inside(x, y)) return;
            var own = At(x, y); own.Known = true; SetType(own, type);
            for (int i = Math.Max(0, x - 1); i <= Math.Min(world.Width - 1, x + 1); i++)
                for (int j = Math.Max(0, y - 1); j <= Math.Min(world.Height - 1, y + 1); j++)
                { var n = squares[i, j]; if (n != null && (n.Def != null && n.Def.HasEdge || n.Type != type)) { n.Built = false; n.HasFace = false; } }
        }

        private void Build(Square s)
        {
            s.Built = true; var d = s.Def; s.XOffset = s.YOffset = 0; Cell changed;
            if (d.Animate != null) { changed = blender.Redraw(world, s.X, s.Y, false); s.Face = s.Own; s.Over = changed; s.XOffset = s.YOffset = d.XOffset; }
            else
            {
                changed = blender.Redraw(world, s.X, s.Y, true); s.Over = default; s.Face = changed.Valid ? changed : s.Own;
                if (!changed.Valid)
                {
                    if (d.RandomOffset) { s.XOffset = random.Next(s.Own.W) / (float)s.Own.W; s.YOffset = random.Next(s.Own.H) / (float)s.Own.H; }
                    else { s.XOffset = d.XOffset; s.YOffset = d.YOffset; }
                }
            }
            s.Sink = d.Sink ? changed.Valid ? 6 : 12 : 0;
        }

        public void Draw(WorldBatch batch, WorldCamera cam, int frame, int now, double centerX, double centerY)
        {
            tops.Clear(); int cx = (int)centerX, cy = (int)centerY;
            Vector2 right = cam.Project(cam.X + 1, cam.Y), down = cam.Project(cam.X, cam.Y + 1);
            for (int i = 0; i < offsets.Count; i++)
            {
                var o = offsets[i]; if (o.z > cam.MaxDistSq) break;
                var s = At(o.x + cx, o.y + cy); if (s == null) continue;
                s.LastVisible = frame;
                if (!s.HasTexture) continue;
                if (!s.Built) Build(s);
                Vector2 a = cam.Project(s.X, s.Y), b = a + right, c = b + down, d = a + down;
                s.HasFace = true;
                if (Outside(cam, a, b, c, d)) { if (a.y < cam.Bottom) s.LastVisible = -1; } // below the window it still counts: tall things on it reach into view
                else
                {
                    float x = s.XOffset, y = s.YOffset; if (s.Def.Animate != null) Move(s.Def.Animate, s.Def.AnimateDx, s.Def.AnimateDy, now, ref x, ref y);
                    Face(batch, s.Face, a, b, c, d, x, y, s.Def.Animate != null);
                    if (s.Over.Valid) Face(batch, s.Over, a, b, c, d, 0, 0, false);
                }
                if (s.Def.Top != null) tops.Add(s);
            }
        }

        /// <summary>For the 3D world: the same squares, seen as far as the server shows them, handed over instead of drawn.</summary>
        public void Visit(World3D.Scene3D scene, int frame, double centerX, double centerY)
        {
            tops.Clear(); int cx = (int)centerX, cy = (int)centerY;
            for (int y = cy - 19; y <= cy + 19; y++)
                for (int x = cx - 19; x <= cx + 19; x++)
                {
                    int d = (x - cx) * (x - cx) + (y - cy) * (y - cy); var s = d <= 18 * 18 ? At(x, y) : null; if (s == null || !s.HasTexture) { scene.NoTile(x, y); if (s != null) s.LastVisible = frame; continue; }
                    s.LastVisible = d <= 256 ? frame : -1; if (!s.Built) Build(s); s.HasFace = true; scene.Tile(s); if (s.Def.Top != null) tops.Add(s);
                }
        }

        /// <summary>The layers over everything (Square.drawTop), one tile up.</summary>
        public void DrawTops(WorldBatch batch, WorldCamera cam, int now)
        {
            foreach (var s in tops)
            {
                Vector2 a = cam.Project(s.X, s.Y, 1), b = cam.Project(s.X + 1, s.Y, 1), c = cam.Project(s.X + 1, s.Y + 1, 1), d = cam.Project(s.X, s.Y + 1, 1); if (Outside(cam, a, b, c, d)) continue;
                float x = 0, y = 0; if (s.Def.TopAnimate != null) Move(s.Def.TopAnimate, s.Def.TopAnimateDx, s.Def.TopAnimateDy, now, ref x, ref y);
                Face(batch, cellOf(s.Def.Top, 0), a, b, c, d, x, y, s.Def.TopAnimate != null);
            }
        }

        private static void Move(string how, float dx, float dy, int now, ref float x, ref float y)
        {
            double t = now / 1000.0;
            if (how == "Wave") { x += (float)Math.Sin(dx * t); y += (float)Math.Sin(dy * t); }
            else if (how == "Flow") { double fx = dx * t, fy = dy * t; x += (float)(fx - Math.Floor(fx)); y += (float)(fy - Math.Floor(fy)); }
        }

        private void Face(WorldBatch batch, Cell cell, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float x, float y, bool repeat)
        {
            var p = baker.Raw(cell); if (p == null) return;
            float w = p.W, h = p.H; x *= w; y *= h;
            batch.Face(p, a, b, c, d, new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h), WorldBatch.White, repeat || x != 0 || y != 0 ? WorldBatch.Repeat : WorldBatch.Clamp);
        }

        /// <summary>Face3D.draw leaves a face out when all its corners are more than 10 units outside the window.</summary>
        private static bool Outside(WorldCamera cam, Vector2 a, Vector2 b, Vector2 c, Vector2 d) => !(In(cam, a) || In(cam, b) || In(cam, c) || In(cam, d));
        private static bool In(WorldCamera cam, Vector2 p) => p.x >= cam.Left - 10 && p.x <= cam.Right + 10 && p.y >= cam.Top - 10 && p.y <= cam.Bottom + 10;
    }
}
