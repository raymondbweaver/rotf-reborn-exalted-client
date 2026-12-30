using System;
using System.Collections.Generic;
using RotfReborn.World3D;
using UnityEngine;
using UnityEngine.Rendering;
using Motion = RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>Pictures of figures for the interface.</summary>
    public static class Figures
    {
        /// <summary>How much of a picture's height somebody fills from his soles to his crown, in the middle of it. What he holds may stand higher.</summary>
        public const float Fill = 0.89f;
        internal static Func<int, int, bool, Texture> Painter;
        /// <summary>A class, skin or enemy (its object type) as a picture of size x size pixels on clear ground, with soft light, turned a little: head and shoulders, or all of it.
        /// Null while it is still being made, or when there is only its sprite. Kept, so it may be asked for every frame.</summary>
        public static Texture Portrait(int type, int size, bool bust) => Painter?.Invoke(type, size, bust);

        /// <summary>Somebody on a stage: who it is, what it wears and holds, which way it is turned and what it does. Item fields are object types, 0 for none.</summary>
        public struct Role
        {
            public int Type, Skin, Tex1, Tex2; /* a class with its skin and dyes, or an enemy */ public int Weapon, Ability, Armor, Ring; public float Turn; /* degrees, 0 looks at us */ public Act Act; public bool Bust; /* head and shoulders instead of all of it */ public float Zoom; /* 1 as usual, 0 counts as 1 */
        }
        public enum Act { Idle, Walk, Attack, Ability }
        internal static Func<Role, RenderTexture, float, bool> Director;
        /// <summary>Draws a living figure on clear ground into a texture of any size up to 2048, for this moment (seconds, always going up: Time.realtimeSinceStartup will do). Call it every frame it is shown.
        /// False: it is still being made and the texture was left alone. Transparent where nobody stands; the picture is in screen colours, alpha not multiplied.</summary>
        public static bool Stage(in Role who, RenderTexture to, float time) => Director != null && to != null && Director(who, to, time);
    }

    /// <summary>Takes pictures apart from the world's cameras, in a light of its own: a warm lamp before the figure, a cool one behind that draws the outline, a dim sky.</summary>
    internal static class Painter3D
    {
        private static Material ink, film; private static readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); private static CommandBuffer cmd; private static readonly Vector4[] lampAt = new Vector4[48], lampColor = new Vector4[48];

        /// <summary>What was drawn since FigureInk.Studio began goes into the texture. mid and reach: what the picture shows, in the figure's units.</summary>
        public static void Take(RenderTexture to, Vector3 mid, float reach, float across, float time)
        {
            if (ink == null) { ink = new Material(Resources.Load<Shader>("World3D/Figure3D")) { hideFlags = HideFlags.HideAndDontSave }; film = new Material(Resources.Load<Shader>("World3D/Portrait3D")) { hideFlags = HideFlags.HideAndDontSave }; cmd = new CommandBuffer { name = "Portrait" }; }
            const float fov = 20; float wide = to.width / (float)to.height, far = Mathf.Max(reach, across / wide) / Mathf.Tan(fov / 2 * Mathf.Deg2Rad); var look = Quaternion.Euler(7, 180, 0); var eye = mid - look * Vector3.forward * far; var view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(eye, look, Vector3.one).inverse; var proj = Matrix4x4.Perspective(fov, wide, far * 0.2f, far * 3);
            var sun = (look * new Vector3(-0.62f, 0.55f, -0.72f)).normalized; float glow = reach * reach; void Lamp(int i, Vector3 at, Vector4 color) { lampAt[i] = mid + look * at * reach * 2.2f; lampAt[i].w = reach * 9; lampColor[i] = color * (glow * 9 + 0.35f); } Lamp(0, new Vector3(0.95f, 0.45f, 0.70f), new Vector4(0.80f, 1.05f, 1.65f, 0)); Lamp(1, new Vector3(-0.85f, 0.70f, 0.80f), new Vector4(0.50f, 0.55f, 0.70f, 0)); Lamp(2, new Vector3(0.75f, -0.15f, -0.90f), new Vector4(0.14f, 0.13f, 0.13f, 0));
            bool stage = to.height >= 600; if (stage) { sun = (look * new Vector3(-0.92f, 0.62f, -0.34f)).normalized; Lamp(0, new Vector3(0.95f, 0.10f, 0.60f), new Vector4(3.0f, 1.15f, 0.34f, 0)); Lamp(1, new Vector3(-0.90f, 0.75f, 0.75f), new Vector4(0.75f, 0.55f, 1.10f, 0)); Lamp(2, new Vector3(0.55f, -0.75f, -0.80f), new Vector4(0.42f, 0.16f, 0.05f, 0)); } // before the volcano: evening from one side, lava from behind and below
            block.Clear(); block.SetFloat("_StageOn", 0); block.SetVector("_SunDir", sun); block.SetVector("_SunCol", stage ? new Vector4(1.42f, 1.14f, 0.94f, 0) : new Vector4(1.42f, 1.22f, 1.00f, 0)); block.SetVector("_SkyCol", stage ? new Vector4(0.15f, 0.16f, 0.23f, 0) : new Vector4(0.20f, 0.24f, 0.33f, 0)); block.SetVector("_SoilCol", stage ? new Vector4(0.13f, 0.070f, 0.045f, 0) : new Vector4(0.15f, 0.12f, 0.10f, 0)); block.SetVector("_Air", stage ? new Vector4(0.60f, 0.24f, 0.12f, 0) : new Vector4(0.40f, 0.38f, 0.40f, 0)); block.SetVector("_Zenith", stage ? new Vector4(0.09f, 0.05f, 0.14f, 0) : new Vector4(0.10f, 0.12f, 0.18f, 0)); block.SetVectorArray("_L3Pos", lampAt); block.SetVectorArray("_L3Col", lampColor); block.SetFloat("_L3Count", 3); block.SetFloat("_Sight", 1e4f); block.SetFloat("_Clouds", 0); block.SetFloat("_Time3", time); block.SetFloat("_TilePx", to.height); block.SetVector("_Grey", Vector4.zero); block.SetVector("_Haze", Vector4.zero); block.SetVector("_Focus", Vector4.zero); block.SetVector("_WorldSpaceCameraPos", eye);
            var d = new RenderTextureDescriptor(to.width, to.height, RenderTextureFormat.ARGBHalf, 24) { msaaSamples = 4, sRGB = false }; var big = RenderTexture.GetTemporary(d); cmd.Clear();
            // what the figure's own hood, arms and cloak keep from the light: seen once from where the sun stands
            var from = Quaternion.LookRotation(-sun, Vector3.up); float room = Mathf.Max(reach, across) * 1.5f; var sunView = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(mid + sun * room * 2, from, Vector3.one).inverse; var sunProj = Matrix4x4.Ortho(-room, room, -room, room, 0.01f, room * 4); int edge = to.height >= 600 ? 2048 : 512; var shade = RenderTexture.GetTemporary(new RenderTextureDescriptor(edge, edge, RenderTextureFormat.RFloat, 24) { sRGB = false }); shade.filterMode = FilterMode.Point; FigureInk.Pack(ink); cmd.SetRenderTarget(shade); cmd.ClearRenderTarget(true, true, new Color(1e6f, 0, 0, 0)); cmd.SetViewProjectionMatrices(sunView, sunProj); block.SetVector("_StageSun", new Vector4(sun.x, sun.y, sun.z, 0)); FigureInk.Take(cmd, ink, block, 2); block.SetTexture("_StageMap", shade); var right = from * Vector3.right / room; var up = from * Vector3.up / room; block.SetVector("_StageX", new Vector4(right.x, right.y, right.z, -Vector3.Dot(right, mid))); block.SetVector("_StageY", new Vector4(up.x, up.y, up.z, -Vector3.Dot(up, mid))); block.SetFloat("_StageOn", room);
            cmd.SetRenderTarget(big); cmd.ClearRenderTarget(true, true, Color.clear); cmd.SetViewProjectionMatrices(view, proj); FigureInk.Take(cmd, ink, block); cmd.Blit(big, to, film); Graphics.ExecuteCommandBuffer(cmd); RenderTexture.ReleaseTemporary(big); RenderTexture.ReleaseTemporary(shade);
        }
    }
}

namespace RotfReborn.WorldView
{
    public sealed partial class WorldObjects
    {
        private sealed class Taken { public Texture Picture; public int Used; } private readonly Dictionary<(int, int, bool), Taken> portraits = new Dictionary<(int, int, bool), Taken>(); private int portraitAt = -1; private long portraitPixels; private const long PortraitsMost = 24L << 20; // pixels in all: 128 MB with the smaller copies; the longest unseen go first

        /// <summary>One new portrait a frame at the most; the model comes from the same stock as the world's.</summary>
        private Texture PaintPortrait(int type, int size, bool bust)
        {
            var key = (type, size, bust); if (portraits.TryGetValue(key, out var t)) { t.Used = Time.frameCount; if (!(t.Picture is RenderTexture r) || r.IsCreated()) return t.Picture; Drop(key); } int frame = Time.frameCount; if (portraitAt == frame) return null; portraitAt = frame; return Begin(key, type, size, bust, frame);
        }
        private Texture Begin((int, int, bool) key, int type, int size, bool bust, int frame)
        {
            if (stockAt != -frame) { stockAt = -frame; stock.Tick(); }
            var d = data.Object(type); string job = null; TextureDef tex = d?.Texture?.Pick(0); if (skins.TryGetValue(type, out var skin)) { job = data.Object(skin.ClassType)?.Id; tex = new TextureDef { Sheet = skin.Sheet, Index = skin.SheetIndex, Animated = true }; } else if (d == null || tex == null) return null; else if (d.IsPlayer) job = d.Id;
            var front = tex.Animated ? CellOf(sprites.Character(tex.Sheet, tex.Index, Mathf.PI / 2, CharAction.Stand, 0, out _), out _) : CellOf(sprites.Of(tex, 0), out _); if (!front.Valid) return null; int seed = type * 7919 & 0xFFFF; string name = d?.Id ?? skin.Name ?? ""; bool keeper = d != null && job == null && !d.IsEnemy && IsOffice(d.Class); int size0 = d?.MinSize ?? 100; bool flies = d?.Flying ?? false;
            var e = stock.Of(new FigureStock.Key(front, type, -2), () => new Subject { Name = name, Job = job, Skin = job != null && (d == null || !d.IsPlayer), Front = FigureInk.FlatOf(front), Flying = flies, Seed = seed, Size = size0, Keeper = keeper }, 40); /* after the bodies that stand about */ if (e.None) { portraits[key] = new Taken(); return null; } if (!stock.Fine(e)) return null;
            size = Mathf.Clamp(size, 16, 2048); var o = new RenderTexture(size, size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { hideFlags = HideFlags.HideAndDontSave, name = "Portrait", useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear };
            var l = new Shown { Time = 1.1f + seed % 7, Seed = seed % 7, Body = e, Colors = Colored(e, front, default, 0, 0, 0), Scale = 1 }; Shoot(l, o, bust, -25, 1, 1, false); portraits[key] = new Taken { Picture = o, Used = Time.frameCount }; portraitPixels += (long)size * size; while (portraitPixels > PortraitsMost && portraits.Count > 1) { var oldest = key; int at = int.MaxValue; foreach (var p in portraits) if (p.Value.Picture != null && !p.Key.Equals(key) && p.Value.Used < at) { at = p.Value.Used; oldest = p.Key; } if (oldest.Equals(key) || at > Time.frameCount - 5) break; Drop(oldest); } return o;
        }

        private void Drop((int, int, bool) key) { if (portraits.TryGetValue(key, out var t) && t.Picture is RenderTexture r) { portraitPixels -= (long)r.width * r.height; r.Release(); UnityEngine.Object.Destroy(r); } portraits.Remove(key); }

        // ---- the stage

        private sealed class Actor { public Shown L = new Shown { Seed = 2.4f, Scale = 1 }; public Figures.Role Role; public Cell Front, Mask; public int Type; public string Job; public bool Known; public float At = -1; }
        private readonly Dictionary<RenderTexture, Actor> actors = new Dictionary<RenderTexture, Actor>(); private int directedAt = -1;

        private bool Direct(Figures.Role who, RenderTexture to, float time)
        {
            if (directedAt != Time.frameCount) { directedAt = Time.frameCount; if (stockAt != now || world == null || Player == null) stock.Tick(); } if (!actors.TryGetValue(to, out var a)) { if (actors.Count > 12) actors.Clear(); actors[to] = a = new Actor(); } var l = a.L; var o = a.Role;
            if (!a.Known || o.Type != who.Type || o.Skin != who.Skin || o.Weapon != who.Weapon || o.Ability != who.Ability || o.Armor != who.Armor || o.Ring != who.Ring) { a.Known = true; if (!Engage(a, who)) { a.Known = false; return false; } } a.Role = who; var body = l.Want; if (body == null || body.None) return false; body.Used = stock.Now; if (!stock.Fine(body)) { if (l.Body?.Ready != true) return false; body = l.Body; stock.Fine(body); body.Used = stock.Now; }
            var paint = (body, (who.Tex1 * 397 ^ who.Tex2) * 4); if (!paints.TryGetValue(paint, out var colors)) paints[paint] = colors = Colored(body, a.Front, who.Tex1 == 0 && who.Tex2 == 0 ? default : a.Mask, who.Tex1, who.Tex2, 0); l.Body = body; l.Colors = colors;
            // it breathes, walks on the spot, or shows a blow or its ability again and again with a pause between
            float dt = a.At < 0 ? 0.016f : Mathf.Clamp(time - a.At, 0, 0.1f); a.At = time; bool walks = who.Act == Figures.Act.Walk; float beat = Mathf.Repeat(time, 1.5f) / 0.62f; l.Swing = who.Act == Figures.Act.Attack ? Mathf.Min(1, beat) : 1; l.Fight += ((who.Act == Figures.Act.Attack ? 1 : 0) - l.Fight) * (1 - Mathf.Exp(-9 * dt)); float used = Mathf.Repeat(time, 2.2f) / 0.9f; bool uses = who.Act == Figures.Act.Ability && l.Tool_ != 0 && used < 0.94f; if (uses) { l.UseAt = used; ((Life)l).Tool = l.Tool_; } l.Use += ((uses ? 1 : 0) - l.Use) * (1 - Mathf.Exp(-(uses ? 20 : 8) * dt)); if (l.Use < 0.004f) l.Use = 0;
            Motion.Advance(body.Rig, l, dt, walks ? 2.6f : 0, Vector3.forward, walks); Shoot(l, to, who.Bust, who.Turn, who.Zoom <= 0 ? 1 : who.Zoom, time, true); return true;
        }
        /// <summary>Finds who the role is and what it wears, as Recognise does for somebody in the world.</summary>
        private bool Engage(Actor a, in Figures.Role who)
        {
            var d = data.Object(who.Type); if (d?.Texture == null) return false; var tex = d.Texture.Pick(0); int type = who.Type; a.Job = d.IsPlayer ? d.Id : null; if (who.Skin != 0 && skins.TryGetValue(who.Skin, out var skin)) { tex = new TextureDef { Sheet = skin.Sheet, Index = skin.SheetIndex, Animated = true }; type = who.Skin; }
            a.Front = tex.Animated ? CellOf(sprites.Character(tex.Sheet, tex.Index, Mathf.PI / 2, CharAction.Stand, 0, out _), out a.Mask) : CellOf(sprites.Of(tex, 0), out a.Mask); if (!a.Front.Valid) return false; a.Type = type; var l = a.L; ObjectDef Of(int t, out Cell c) { c = default; var x = t <= 0 ? null : data.Object(t); if (x != null) c = CellOf(sprites.Of(x), out _); return c.Valid ? x : null; }
            l.Item = l.Tool = l.Ring = null; l.Tool_ = 0; Hold hold = Hold.None; ObjectDef armour = null; bool head = false, back = false; int look = 0; if (a.Job != null) { l.Item = Of(who.Weapon, out l.ItemCell); hold = HoldOf(l.Item?.SlotType ?? 0); if (hold == Hold.None) l.Item = null; armour = Of(who.Armor, out _); if (armour != null && armour.SlotType != 6 && armour.SlotType != 7 && armour.SlotType != 14) armour = null; l.Tool = Of(who.Ability, out l.ToolCell); l.Tool_ = l.Tool?.SlotType ?? 0; l.Ring = Of(who.Ring, out l.RingCell); if (l.Ring != null && l.Ring.SlotType != 9) l.Ring = null; head = OnHead(l.Ring, l.RingCell) || OnHead(l.Tool, l.ToolCell); back = l.Tool_ == Cloak || l.Tool_ == Quiver; l.Shield = l.Tool_ == Shield; look = 32 | (head ? 64 : 0) | (back ? 128 : 0) | (armour?.Type ?? 0) << 8; }
            string name = d.Id, job = a.Job; bool own = type != who.Type; var front = a.Front; int seed = type * 7919 & 0xFFFF, size = d.MinSize; bool flies = d.Flying; Gear gear = null; if (job != null) { gear = new Gear(); if (armour != null) { var c = CellOf(sprites.Of(armour), out _); gear = new Gear { Slot = armour.SlotType, Tier = armour.Tier, Name = armour.Id, Picture = FigureInk.FlatOf(c) }; } }
            l.Want = stock.Of(new FigureStock.Key(front, type, (int)hold | look), () => new Subject { Name = name, Job = job, Skin = own, Front = FigureInk.FlatOf(front), Flying = flies, Seed = seed, Size = size, HeadTaken = head, BackTaken = back, Cloaked = l.Tool != null && l.Tool.SlotType == Cloak, Gear = gear, Arms = job == null ? (Arming?)null : new Arming { Hold = hold, Apart = true } }); return true;
        }
        /// <summary>Takes the picture. turn: degrees, 0 looks at us, below 0 a little to our left.</summary>
        private void Shoot(Shown l, RenderTexture to, bool bust, float turn, float zoom, float time, bool dressed)
        {
            FigureInk.Studio = true; try
            {
                var b = l.Body; var rig = b.Rig; int bones = FigureInk.Room(rig.Count * 3), colors = l.Colors.Row(b.Slots); Motion.Pose(rig, l, FigureInk.Rows, bones); bool person = rig.Gait == Gait.Human, upright = person || rig.Gait == Gait.Naga; float broad = person ? Broad : 1; l.Yaw = turn * Mathf.Deg2Rad; var at = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, turn, 0), new Vector3(broad, 1, broad)); Vector3 mid; float reach, across;
                if (bust && rig.Head >= 0 || bust && upright) { int h = upright ? Motion.Head : rig.Head; Vector3 head = Bone(b, bones, h, Vector3.zero).GetColumn(3); head = at.MultiplyPoint3x4(head); mid = upright ? head + new Vector3(0, 0.002f, 0) : new Vector3(head.x, head.y - 0.02f, head.z); across = reach = upright ? 0.168f : Mathf.Max(0.24f, b.High * 0.34f); }
                else { mid = new Vector3(0, b.High * 0.5f, 0); reach = b.High * 0.5f / Figures.Fill; across = Mathf.Max(b.Wide * 0.62f, person ? 0.44f : 0); }
                if (dressed) Wear(l, b, at, bones, colors, broad, Vector4.one, Vector4.zero, 4000); else FigureInk.Draw(b.Close, at, bones, colors, 1.14f, l.Seed / 6.3f, Vector4.one, Vector4.zero); Painter3D.Take(to, mid, reach / zoom, across / zoom, time);
            }
            finally { FigureInk.Studio = false; }
        }
    }
}
