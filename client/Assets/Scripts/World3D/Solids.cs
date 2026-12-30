using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>The 3D side of WorldObjects: what the flat drawing lays down as pictures stands here as bodies, blocks and lights.</summary>
    public sealed partial class WorldObjects
    {
        public Scene3D Scene; private bool Solid => Scene != null && Scene.On;
        private readonly Dictionary<int, Light3> glows = new Dictionary<int, Light3>(); private static readonly HashSet<string> burning = new HashSet<string> { "torch", "lantern", "lamp", "brazier", "candle", "candles", "campfire", "bonfire", "fireplace", "fire", "flame", "chandelier" };

        private readonly HashSet<string> names = Array.IndexOf(Environment.GetCommandLineArgs(), "-stats") >= 0 ? new HashSet<string>() : null;

        private void SolidSprite(ObjectView v, Cell cell, Cell mask, int size, int glow, int tex1, int tex2, Look.Flag flags, byte low, byte alpha)
        {
            float px = 0.1f * size / 100; v.Foot = cam.Project(v.E.X, v.E.Y, v.Z); Vector2 head = cam.Project(v.E.X, v.E.Y, v.Z + cell.H * px * 1.05f); float s = cam.ScaleAt(v.E.X, v.E.Y), wide = cell.W * px * WorldCamera.Tile * s; v.Sprite = new Rect(v.Foot.x - wide / 2, head.y, wide, v.Foot.y - head.y); if (SolidProp(v, size, alpha / 255f)) return;
            var skin = Scene3D.Figure; float solid = alpha / 255f; if (Scene.First && v != Player) { float dx = v.E.X - (float)cam.X, dy = v.E.Y - (float)cam.Y; solid *= Mathf.Clamp01((dx * dx + dy * dy - 0.10f) * 3.2f); if (solid <= 0.02f) { Shine(v, cell, px, glow); return; } } skin.Tint = new Vector4(1, 1, 1, solid); Color32 t = WorldBatch.White, add = WorldBatch.None; Flash(v, ref t, ref add); if (t.r < 255) { float k = 1 - t.r / 255f; skin.Flash = new Vector4(add.r / 255f / k, add.g / 255f / k, add.b / 255f / k, k); }
            if ((v.Def.IsEnemy || v.Kind == ObjectView.Kinds.Player) && !v.Flying && v.Moving && !Treads(v)) Walk(v, size);
            int sink = v.Square.Sink + v.E.Int(StatType.SinkLevel) / 4; if (sink > 0 && (v.Flying || v.Square.Object != null && v.Square.Object.Def.ProtectFromSink)) sink = 0;
            // alive: it breathes, and steps when it walks
            float roll = 0, up = 0, tall = 1.12f; if (v.Def.IsEnemy || v.Kind == ObjectView.Kinds.Player) { float beat = now / 1000f + (v.E.Id & 63) * 0.37f; if (v.Moving) { up = Mathf.Abs(Mathf.Sin(beat * 9)) * 0.05f; roll = Mathf.Sin(beat * 9) * 3.5f; } else tall *= 1 + 0.018f * Mathf.Sin(beat * 2.4f); }
            if (v == Player && Scene.First) { if (v.Moving) Walk(v, size); Hand(v); return; }
            if (names != null && names.Add(v.Def.Id)) Debug.Log($"body \"{v.Def.Id}\" class {v.Def.Class} {cell.W}x{cell.H} size {size}{(v.Def.Static ? " static" : "")}{(v.Def.IsEnemy ? " enemy" : "")}");
            if (IsBeing(v) && Figure(v, cell, size, tex1, tex2, flags, low, sink, skin)) { Shine(v, cell, px, glow); return; }
            var p = baker.Get(new Look { Cell = cell, Mask = tex1 != 0 || tex2 != 0 ? mask : default, Size = 100, Tex1 = tex1, Tex2 = tex2, Flags = flags | Look.Flag.Small, Low = low }); var body = Scene.Bodies.Of(cell); if (p == null) return;
            Scene.Draw(body, Matrix4x4.TRS(Scene3D.At(v.E.X, v.E.Y, v.Z + up - sink / 50f), Scene.Facing() * Quaternion.Euler(0, 0, roll), new Vector3(px, px * tall, px)), p, skin);
            Shine(v, cell, px, glow);
        }

        /// <summary>Leaves a print every step, left and right in turn.</summary>
        private void Walk(ObjectView v, int size)
        {
            float dx = v.E.X - v.StepX, dy = v.E.Y - v.StepY, far = dx * dx + dy * dy, big = Mathf.Clamp(size / 100f * v.SizeMult, 0.6f, 3); if (far < 0.075f * big) return; v.StepX = v.E.X; v.StepY = v.E.Y; v.LeftFoot = !v.LeftFoot; if (far > 4) return;
            float a = Mathf.Atan2(dy, dx), side = (v.LeftFoot ? 0.075f : -0.075f) * big; Scene.Step(v.E.X - Mathf.Sin(a) * side, v.E.Y + Mathf.Cos(a) * side, a, 0.085f * big); Puff(v.E.X - Mathf.Sin(a) * side, v.E.Y + Mathf.Cos(a) * side, a, 0.7f * big, 1);
        }

        /// <summary>Torches, portals and whoever wears a glow light their surroundings.</summary>
        private void Shine(ObjectView v, Cell cell, float px, int glow)
        {
            if (glow != 0 && glow != -1) Scene.Lights.Add(new Light3 { At = Scene3D.At(v.E.X, v.E.Y, 0.7), Reach = 3.2f, Color = Rgb(glow) * 1.6f });
            if (!glows.TryGetValue(v.E.Type, out var g))
            {
                bool fire = false; if (!v.Def.IsEnemy) foreach (string w in ShotStyle.Words(v.Def.Id)) fire |= burning.Contains(w);
                if (fire) g = new Light3 { Reach = 6.5f, Color = new Color(1, 0.52f, 0.17f) * 3.4f };
                else if (v.Kind == ObjectView.Kinds.Portal) { var argb = new uint[cell.W * cell.H]; for (int y = 0; y < cell.H; y++) for (int x = 0; x < cell.W; x++) { Color32 c = cell.At(x, y); argb[y * cell.W + x] = (uint)(c.a << 24 | c.r << 16 | c.g << 8 | c.b); } g = new Light3 { Reach = 4, Color = Rgb(ShotStyle.Measure(argb, cell.W, cell.H, 0).Rgb) * 1.5f }; }
                glows[v.E.Type] = g;
            }
            if (g.Reach <= 0) return; float t = now / 1000f + v.E.Id * 1.7f, flicker = 1 + 0.10f * Mathf.Sin(t * 11) + 0.07f * Mathf.Sin(t * 23.7f + 1); g.At = Scene3D.At(v.E.X, v.E.Y, v.Z + cell.H * px * 0.8f) - Scene.Facing() * Vector3.forward * 0.35f; g.Color *= flicker; Scene.Lights.Add(g);
        }
        private static Color Rgb(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);

        private void SolidFlat(ObjectView v)
        {
            if (SolidProp(v, 100, 1)) return;
            var c = Picture(v, out _, out _); if (!c.Valid) return; var p = baker.Get(new Look { Cell = c, Size = 100, Flags = Look.Flag.Small }); if (p == null) return; float px = 1f / Math.Max(1, (int)v.Square.Own.W); var skin = Scene3D.Figure; skin.Surface = new Vector4(0.8f, 0, 0.6f, 0);
            Scene.Draw(Scene.Bodies.Of(c), Matrix4x4.TRS(Scene3D.At(v.Square.X + 0.5, v.Square.Y + 1, 0), Quaternion.Euler(90, 0, 0), new Vector3(px, px, px * 0.12f)), p, skin);
        }

        private readonly Dictionary<int, float> stuffs = new Dictionary<int, float>();
        /// <summary>What a wall is made of, by its name, else by its colour: boards for the browns, blocks for the rest; hedges, crystal and the like stay as they are.</summary>
        private Scene3D.Skin Built(ObjectView v)
        {
            var skin = Scene3D.Stone; if (!stuffs.TryGetValue(v.E.Type, out float f))
            {
                var words = ShotStyle.Words(v.Def.Id); bool Any(string list) { foreach (string w in words) if (Array.IndexOf(list.Split(' '), w) >= 0) return true; return false; }
                if (Any("hedge bush leaf vine crystal ice glass web energy lava water coral flesh candy cloud void snow")) f = 0; else if (Any("wood wooden plank log fence door bark dock ship pirate")) f = 1; else if (Any("stone brick rock castle temple tomb cave marble wall") && !Any("nexus")) f = 2;
                var c = Hue(v.E.Type | 1 << 24, CellOf(sprites.Of(v.Texture, 0), out _)); Color.RGBToHSV(c, out float h, out float sat, out _); if (f != 1 && f != 0 && h > 0.03f && h < 0.13f && sat > 0.45f) f = 1; else if (f == 0 && words.Count > 0 && h > 0.03f && h < 0.13f && sat > 0.5f && !Any("lava candy crystal")) f = 1; if (v.Kind == ObjectView.Kinds.CaveWall || v.Kind == ObjectView.Kinds.Stalagmite) f = 0; stuffs[v.E.Type] = f;
            }
            skin.Stuff = f; return skin;
        }

        private void SolidWall(ObjectView v, int high)
        {
            if (RealWall(v, high)) return;
            int x = (int)v.E.X, y = (int)v.E.Y; var side = baker.Raw(Picture(v, out _, out _)); var stone = Built(v); var top = baker.Raw(CellOf(sprites.Of(v.Def.Top, v.E.Id), out _)); var at = Matrix4x4.TRS(Scene3D.At(x + 0.5, y + 0.5), Quaternion.identity, new Vector3(1, Scene.Tall, 1));
            if (!Scene.Known(blockKeys[high - 1], out var sides)) sides = Scene.Shape(blockKeys[high - 1], Block(high), false); if (!Scene.Known(topKeys[high - 1], out var lid)) lid = Scene.Shape(topKeys[high - 1], Block(high), true);
            Scene.Draw(sides, at, side, stone); Scene.Draw(lid, at, top ?? side, stone);
        }
        private static readonly object[] blockKeys = { new object(), new object() }, topKeys = { new object(), new object() };
        private static WorldShape Block(int high)
        {
            const float e = 0.5f, b = 0.045f; var s = new WorldShape(); Vector3 V(float x, float y, float z) => new Vector3(x, y, z); Vector2 U(float x, float y) => new Vector2(x, y);
            for (int turn = 0; turn < 360; turn += 90)
            {
                for (int i = 0; i < high; i++) s.Add(turn, U(0, i + 1 == high ? b : 0), U(1, i + 1 == high ? b : 0), U(0, 1), null, V(-e, e, high - i - (i == 0 ? b : 0)), V(e, e, high - i - (i == 0 ? b : 0)), V(e, e, high - i - 1), V(-e, e, high - i - 1));
                s.Add(turn, U(b, 0), U(1 - b, 0), U(0, b), null, V(-e + b, e - b, high), V(e - b, e - b, high), V(e, e, high - b), V(-e, e, high - b)); // the worn edge
            }
            var t = s.Add(0, U(0, 0), U(1, 0), U(0, 1), null, V(-e + b, -e + b, high), V(e - b, -e + b, high), V(e - b, e - b, high), V(-e + b, e - b, high)); t.Texture = new Cell(new PixelSource.Sheet(), 0, 0, 1, 1); return s;
        }

        private void SolidShape(ObjectView v, Cell own)
        {
            if (SolidProp(v, 100, 1) || Low(v.Def) && RealWall(v, 0) || Tall(v.Def) && RealWall(v, 2)) return;
            var shape = v.Shape; if (shape.Faces.Count == 0) return; var skin = Built(v); var plain = skin; Picture p = null; if (shape.Faces[0].Solid) { var c = Rgb(v.Color); skin.Tint = new Vector4(c.r, c.g, c.b, 1); } else p = baker.Raw(own);
            var at = Matrix4x4.TRS(Scene3D.At(v.E.X, v.E.Y), Quaternion.identity, new Vector3(1, Scene.Tall, 1)); Scene.Draw(Scene.Shape(shape, shape, false), at, p, skin);
            foreach (var f in shape.Faces) if (f.Texture.Valid) { Scene.Draw(Scene.Shape(shape.Faces, shape, true), at, baker.Raw(f.Texture), plain); break; }
        }
    }
}
