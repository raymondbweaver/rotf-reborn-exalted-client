using System.Collections.Generic;
using RotfReborn.Data;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>kabam.rotmg.minimap.view.MiniMap: the known tiles, everything alive as 4 x 4 dots (at the rim when further away), our arrow, zoom buttons.</summary>
    internal sealed class Minimap
    {
        private const float Size = 192, In0 = 4; // In0: how much smaller the Modern frame is than what takes clicks
        private Texture2D picture; private int w, h; private bool dirty; private int zoom; private readonly List<float> zooms = new List<float>();
        private readonly Dictionary<int, uint> colors = new Dictionary<int, uint>(); // by object type
        private readonly List<Entity> near = new List<Entity>(); private World world; private GameContext ctx;

        public void Enter(GameContext c)
        {
            ctx = c; world = c.World; w = Mathf.Max(1, world.Width); h = Mathf.Max(1, world.Height);
            if (picture != null && (picture.width != w || picture.height != h)) { Object.Destroy(picture); picture = null; } if (picture == null) picture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var black = picture.GetPixelData<Color32>(0); black[0] = new Color32(0, 0, 0, 255); for (int i = 1; i < black.Length; i *= 2) Unity.Collections.NativeArray<Color32>.Copy(black, 0, black, i, Mathf.Min(i, black.Length - i)); /* four million one by one took 20 ms */ dirty = true; x0 = y0 = 0; x1 = w - 1; y1 = h - 1;
            float least = Mathf.Max(Size / w, Size / h); zooms.Clear();
            for (float z = 4; z > least; z /= 2) zooms.Add(z);
            zooms.Add(least); zoom = Mathf.Min(zoom, zooms.Count - 1);
            world.TileChanged += Tile; world.Added += Added;
        }
        public void Leave(GameContext c) { if (world == null) return; world.TileChanged -= Tile; world.Added -= Added; }

        private void Put(int x, int y, uint rgb)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            var p = picture.GetPixelData<Color32>(0); p[(h - 1 - y) * w + x] = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255); if (!dirty) { dirty = true; x0 = x1 = x; y0 = y1 = h - 1 - y; } else { x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, h - 1 - y); y1 = Mathf.Max(y1, h - 1 - y); }
        }
        // a realm's map is 16 MB: only the part that changed goes to the graphics card
        private int x0, x1, y0, y1; private Texture2D piece; private const int Piece = 128;
        private void Send()
        {
            if (!dirty) return; dirty = false; int pw = x1 - x0 + 1, ph = y1 - y0 + 1; if (pw > Piece || ph > Piece || w <= Piece && h <= Piece) { picture.Apply(false); return; }
            if (piece == null) piece = new Texture2D(Piece, Piece, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; var from = picture.GetPixelData<Color32>(0); var to = piece.GetPixelData<Color32>(0); for (int y = 0; y < ph; y++) Unity.Collections.NativeArray<Color32>.Copy(from, (y0 + y) * w + x0, to, y * Piece, pw); piece.Apply(false); Graphics.CopyTexture(piece, 0, 0, 0, 0, pw, ph, picture, 0, 0, x0, y0);
        }
        private void Tile(int x, int y, int type) { var g = ctx.Get<IGameData>()?.Ground(type); if (g != null) Put(x, y, (uint)g.MapColor); }
        // GameServerConnection.addObject: things that fill their square are part of the map
        private void Added(Entity e) { var d = e.Def; if (d != null && d.Static && d.OccupySquare && !d.NoMiniMap) Put((int)e.X, (int)e.Y, ColorOf(e)); }
        private uint ColorOf(Entity e)
        {
            if (colors.TryGetValue(e.Type, out uint c)) return c;
            var s = ctx.Get<ISprites>(); if (s == null) return 0;
            return colors[e.Type] = (uint)s.CommonColor(s.Of(e.Def, e.Id));
        }

        /// <summary>-1 in, 1 out, as MiniMap.zoomIn and zoomOut.</summary>
        public void Zoom(int by) { if (zooms.Count > 0) zoom = Mathf.Clamp(zoom + by, 0, zooms.Count - 1); }

        public void Draw(GameContext c, float x, float y, bool active)
        {
            var me = c.World.Player; if (picture == null) return;
            if (Ui.Modern) Ui.Pane(new Rect(x + In0, y + In0, Size - 2 * In0, Size - 2 * In0), 12); else Ui.Fill(new Rect(x, y, Size, Size), 0x1B1B1B);
            float cx = x + Size / 2, cy = y + Size / 2; Entity quest = null; near.Clear();
            if (me != null && Ui.Repaint)
            {
                Send();
                float z = zooms[zoom], tx = Shift(-me.X * z, w * z), ty = Shift(-me.Y * z, h * z);
                bool modern = Ui.Modern; float rim = Size / 2 - (modern ? In0 + 2 : 0), x0 = Mathf.Max(-rim, tx), y0 = Mathf.Max(-rim, ty), x1 = Mathf.Min(rim, tx + w * z), y1 = Mathf.Min(rim, ty + h * z);
                var uv = Rect.MinMaxRect((x0 - tx) / z / w, 1 - (y1 - ty) / z / h, (x1 - tx) / z / w, 1 - (y0 - ty) / z / h); if (modern) using (new HudSystem.Fade(.90f)) Ui.MapPicture(Rect.MinMaxRect(cx + x0, cy + y0, cx + x1, cy + y1), 10, picture, uv); else GUI.DrawTextureWithTexCoords(Rect.MinMaxRect(cx + x0, cy + y0, cx + x1, cy + y1), picture, uv);
                Vector2 mouse = Ui.Mouse - new Vector2(cx, cy); bool over = active && Ui.Over(new Rect(x, y, Size, Size)); var social = c.Get<ISocial>(); if (social?.MenuOpen ?? false) over = false;
                // nothing clips the dots: at the rim half of one lies on the frame, as there
                foreach (var e in c.World.Entities.Values)
                {
                    var d = e.Def; if (d == null || d.NoMiniMap || e == me) continue;
                    uint color;
                    if (d.IsPlayer) color = InventoryRules.Paused(e) ? 0x7F7F7Fu : social != null && social.PartyMember(e) ? 0xD98EFFu : social != null && social.GuildMate(e) ? 0x00FF00u : 0xFFFF00;
                    else if (d.Class == "Character") color = d.IsEnemy ? (uint)d.MiniMapColor : ColorOf(e);
                    else if (d.Class == "Portal" || d.Class == "GuildHallPortal") color = 0x0000FF;
                    else continue;
                    float px = tx + e.X * z, py = ty + e.Y * z;
                    bool far = px <= -Size / 2 || px >= Size / 2 || py <= -Size / 2 || py >= Size / 2; if (far) Rim(ref px, ref py);
                    if (over && (mouse.x - px) * (mouse.x - px) + (mouse.y - py) * (mouse.y - py) < 25)
                    {
                        if (d.IsPlayer) near.Add(e);
                        else if (d.IsEnemy && (d.IsQuest || d.MiniMapColor != 0xFF0000) && c.World.Info.AllowPlayerTeleport) quest = e;
                    }
                    if (!modern) { Ui.Fill(new Rect(cx + px - 2, cy + py - 2, 4, 4), color); continue; }
                    // the ones far away smaller and fainter on the frame; the quest a diamond, portals rings
                    const float In = Size / 2 - 7 - In0; float mx = cx + Mathf.Clamp(px, -In, In), my = cy + Mathf.Clamp(py, -In, In - 18), size = far ? 1.7f : 2.6f, alpha = far ? .75f : 1;
                    if (d.IsEnemy && (d.IsQuest || d.MiniMapColor != 0xFF0000)) Ui.Mark(3, mx, my, far ? 3.4f : 4.6f, color == 0xFF0000 ? 0xFF5A4Eu : Ui.Tone(color)); else if (color == 0x0000FF) Ui.Mark(2, mx, my, far ? 2.8f : 3.8f, 0x78B4FF, alpha); else Ui.Mark(0, mx, my, size, Ui.Tone(color), alpha);
                }
                if (modern)
                {
                    float ax = cx + tx + me.X * z, ay = cy + ty + me.Y * z, turn = c.Get<IWorldView>()?.CameraAngle ?? 0; Ui.Mark(4, ax, ay, 34, 0xFFFFFF, .30f, turn); Ui.Mark(1, ax, ay, 6, 0xFFFFFF, 1, turn);
                    Ui.Panel(new Rect(x + 2 + In0, y + Size - 27 - In0, Size - 4 - 2 * In0, 25), 10, 0x05070A, 0, 0x05070A, .85f, corners: Corners.BL | Corners.BR); string place = c.World.Info.DisplayName; if (string.IsNullOrEmpty(place)) place = c.World.Info.Name;
                    using (Ui.Clip(new Rect(x + 8 + In0, y + Size - 24 - In0, Size - 16 - 2 * In0, 22))) Ui.Caps(x + 8 + In0, y + Size - 19 - In0, place, 11, Ui.Ink, spacing: .10f);
                    Ui.Panel(new Rect(x + In0, y + In0, Size - 2 * In0, Size - 2 * In0), 12, 0, 0, 0, 0, Ui.Edge, .30f, 1.2f);
                }
                else Arrow(c, cx + tx + me.X * z, cy + ty + me.Y * z);
                if (near.Count > 0 && quest != null) { if (c.Get<IOptions>()?.Get("minimapTooltipPriority", "Quest") == "Players") quest = null; else near.Clear(); } // one tooltip, and the click is for the one shown
                overPlayers.Clear(); overPlayers.AddRange(near); overQuest = quest;
                var tips = c.Get<ITooltips>(); if (near.Count > 0) tips?.Players(overPlayers); else if (quest != null) tips?.Quest(quest);
            }
            Buttons(x + Size - 20, y);
            var ev = Event.current;
            if (active && ev.type == EventType.MouseDown && ev.button == 0 && Ui.Over(new Rect(x, y, Size, Size)))
            {
                if (overPlayers.Count > 0) c.Get<ISocial>()?.PlayersMenu(overPlayers.ToArray()); else if (overQuest != null) c.Get<ISocial>()?.QuestMenu(overQuest);
                ev.Use();
            }
        }
        /// <summary>First person's map: a circle round us, what lies ahead is up.</summary>
        public void Round(GameContext c, float cx, float cy, float r)
        {
            var me = c.World.Player; if (picture == null || me == null || !Ui.Repaint) return; Send(); float z = Mathf.Max(1.6f, zooms[zoom]), turn = c.Get<IWorldView>()?.CameraAngle ?? 0, cos = Mathf.Cos(turn), sin = Mathf.Sin(turn); var social = c.Get<ISocial>();
            Ui.Glow(new Rect(cx - r, cy - r, 2 * r, 2 * r), r, 9, 0, .35f, false, 1); Ui.MapRound(cx, cy, r, picture, new Vector2(me.X, me.Y), 1 / z, turn); Ui.Panel(new Rect(cx - r, cy - r, 2 * r, 2 * r), r, 0, 0, 0, 0, Ui.Edge, .42f, 1.3f);
            foreach (var e in c.World.Entities.Values)
            {
                var d = e.Def; if (d == null || d.NoMiniMap || e == me) continue; uint color; bool portal = false, quest = d.IsEnemy && (d.IsQuest || d.MiniMapColor != 0xFF0000), known = false;
                if (d.IsPlayer) { known = social != null && social.PartyMember(e); color = InventoryRules.Paused(e) ? 0x7F7F7Fu : known ? 0xD98EFFu : social != null && social.GuildMate(e) ? 0x00FF00u : 0xFFFF00; } else if (d.Class == "Character") color = d.IsEnemy ? (uint)d.MiniMapColor : ColorOf(e); else if (d.Class == "Portal" || d.Class == "GuildHallPortal") { color = 0x0000FF; portal = true; } else continue;
                float dx = (e.X - me.X) * z, dy = (e.Y - me.Y) * z, px = dx * cos + dy * sin, py = dy * cos - dx * sin, far = Mathf.Sqrt(px * px + py * py), edge = r - 4; bool off = far > edge; if (off) { if (!quest && !known) continue; px *= edge / far; py *= edge / far; } float fade = off ? .9f : Mathf.Clamp01((r - far) / 8);
                if (quest) Ui.Mark(3, cx + px, cy + py, 4, color == 0xFF0000 ? 0xFF5A4Eu : Ui.Tone(color)); else if (portal) Ui.Mark(2, cx + px, cy + py, 3.2f, 0x78B4FF, fade); else Ui.Mark(0, cx + px, cy + py, 2.1f, Ui.Tone(color), fade);
            }
            Ui.Mark(4, cx, cy, 30, 0xFFFFFF, .28f); Ui.Mark(1, cx, cy, 5.2f, 0xFFFFFF); float n = r - 7; Ui.Text(cx - sin * n - 10, Ui.MiddleY(cy - cos * n, 9.5f, true), "N", 9.5f, Ui.Ink, true, Ui.SoftWorld, Align.Center, 20);
        }
        private readonly List<Entity> overPlayers = new List<Entity>(); private Entity overQuest;

        // the map's left edge from the middle, kept so that no empty space shows while the map is larger than the frame
        private static float Shift(float left, float length)
        {
            if (left > -Size / 2) return -Size / 2;
            return left + length < Size / 2 ? Size / 2 - length : left;
        }

        // RectangleUtil.lineSegmentIntersectXY from the middle
        private static void Rim(ref float x, ref float y)
        {
            float half = Size / 2, k = Mathf.Min(x == 0 ? 1e9f : half / Mathf.Abs(x), y == 0 ? 1e9f : half / Mathf.Abs(y)); x *= k; y *= k;
        }

        // blueArrow_: lofiInterface 54 stretched to 8 x 32 and turned with the camera
        private static void Arrow(GameContext c, float x, float y)
        {
            var s = Ui.Sheet("lofiInterface", 54); if (!s.Valid) return;
            float angle = c.Get<IWorldView>()?.CameraAngle ?? 0; var old = GUI.matrix; float sx = 8f / s.Width, sy = 32f / s.Height;
            GUI.matrix = old * Matrix4x4.TRS(new Vector3(x, y), Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg), Vector3.one) * Matrix4x4.TRS(new Vector3(-4 * sx, -5 * sy), Quaternion.identity, new Vector3(sx, sy, 1));
            var uv = s.Uv; float edge = uv.width / s.Width * .02f, side = uv.height / s.Height * .02f; s.Uv = new Rect(uv.x + edge, uv.y + side, uv.width - 2 * edge, uv.height - 2 * side); // turned, its rim would show the neighbour cell
            Ui.Picture(s, new Rect(0, 0, s.Width, s.Height), new Color(0, 0, 1)); GUI.matrix = old;
        }

        private void Buttons(float x, float y)
        {
            if (Ui.Modern) { x -= In0; y += In0 - 2; if (Ui.RoundButton("plus", x + 5, y + 15, 8, out _, Ui.Ink, zoom > 0)) Zoom(-1); if (Ui.RoundButton("minus", x + 5, y + 35, 8, out _, Ui.Ink, zoom < zooms.Count - 1)) Zoom(1); return; }
            var fade = new Color(.5f, .5f, .5f);
            if (Ui.Click(new Rect(x, y + 4, 16, 8))) Zoom(-1);
            if (Ui.Click(new Rect(x, y + 14, 16, 10))) Zoom(1);
            Ui.Picture(Ui.Sheet("lofiInterface", 54), new Rect(x, y + 4, 16, 16), zoom > 0 ? Color.white : fade);
            Ui.Picture(Ui.Sheet("lofiInterface", 55), new Rect(x, y + 14, 16, 16), zoom < zooms.Count - 1 ? Color.white : fade);
        }
    }
}
