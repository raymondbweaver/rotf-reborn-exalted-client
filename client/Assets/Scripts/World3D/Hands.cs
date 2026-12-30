using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// What we see of ourselves in first person: arms, the weapon in its grip, and the ability's item when it is used. HandMoves.cs says how they move, HandRig.cs hangs the arms on that,
    /// HandForge.cs and SleeveForge.cs make them, HandInk.cs draws them; here they get what the game says and the colours of what we wear.
    /// </summary>
    public sealed partial class WorldObjects
    {
        // SlotType of the game's items
        private const int Sword = 1, Dagger = 2, Bow = 3, Tome = 4, Shield = 5, Wand = 8, Spell = 11, Seal = 12, Cloak = 13, Quiver = 15, Helm = 16, Staff = 17, Poison = 18, Skull = 19, Trap = 20, Orb = 21, Prism = 22, Scepter = 23, Katana = 24, Star = 25, Waki = 27, Lute = 28;
        private readonly Dictionary<int, Color> hues = new Dictionary<int, Color>(); private readonly HandMoves moves = new HandMoves(); private readonly HandInk.Dress dress = new HandInk.Dress(); private int dressOf = -2, lastHp = -1, armShown; private float handTime;
        /// <summary>For HandsLab: time as it sets it, in milliseconds, or -1.</summary>
        public static double LabTime = -1;

        private void Hand(ObjectView v)
        {
            if (!moves.Ready || Slow.Off("hands")) return; var me = v.E; if (dressOf != me.Item(2)) Dressed(v); double clock = LabTime >= 0 ? LabTime : now; float time = (float)(clock % 3600000) / 1000f, step = handTime == 0 ? 0.016f : Mathf.Clamp(time - handTime, 0, 0.1f); handTime = time;
            var weapon = Worn(v, 0, out var cell); var tool = Worn(v, 1, out var toolCell); if (weapon != null && weapon.SlotType != Sword && weapon.SlotType != Dagger && weapon.SlotType != Bow && weapon.SlotType != Wand && weapon.SlotType != Staff && weapon.SlotType != Katana) weapon = null;
            // a new weapon: the old one goes down first, then the other comes up; who strikes meanwhile has it at once
            if (!heldYet) { heldYet = true; heldNow = weapon; heldCell = cell; swapAt = -9; } if (weapon != heldNow && !(swapAt > -5 && time - swapAt < 0.15f)) { if (swapAt < -5 || time - swapAt > 0.5f) swapAt = time; else if (time - swapAt >= 0.15f) { heldNow = weapon; heldCell = cell; } } if (weapon != heldNow && clock - me.AttackStart < me.AttackPeriod && clock - me.AttackStart >= 0) { heldNow = weapon; heldCell = cell; swapAt = -9; } float swap = time - swapAt, lowered = swapAt < -5 || swap > 0.42f ? 0 : swap < 0.15f ? Mathf.SmoothStep(0, 1, swap / 0.15f) : 1 - Mathf.SmoothStep(0, 1, (swap - 0.15f) / 0.27f); weapon = heldNow; cell = heldCell; int kind = weapon?.SlotType ?? 0, use = tool?.SlotType ?? 0; bool real = Weapons.Held(weapon, cell, out var mesh, out var slots, out var colors, out var nock, out float length); bool realTool = Weapons.Held(tool, toolCell, out var toolMesh, out var toolSlots, out var toolColors, out _, out float toolLength);
            int hp = v.Hp; float hurt = lastHp > 0 && hp < lastHp && hp > 0 ? Mathf.Clamp(0.45f + (lastHp - hp) / 160f, 0.45f, 1.2f) : 0; lastHp = hp; if (LabHurt) { LabHurt = false; hurt = 0.8f; } float speed = Mathf.Sqrt(me.MoveX * me.MoveX + me.MoveY * me.MoveY) * 1000; var hue = weapon == null ? Color.white : Hue(weapon.Type, cell); moves.SparkColor = hue;
            { var o0 = Scene3D.Flat(cam.X, cam.Y, cam.EyeHeight); var r0 = Quaternion.Euler(cam.Pitch * Mathf.Rad2Deg, cam.Angle * Mathf.Rad2Deg, 0); HandMoves.LastEye = p => o0 + r0 * p; }
            moves.Tick(new HandMoves.Now { Time = time, Step = step, Kind = kind, Use = use, WeaponType = weapon?.Type ?? 0, ToolType = tool?.Type ?? 0, Length = length, Nock = nock, Shot = (float)Math.Min(1e8, clock - me.AttackStart), Period = me.AttackPeriod, Used = (float)Math.Min(1e8, clock - me.AbilityStart), Lasts = Lasts(use), Walks = LabWalk >= 0 ? LabWalk > 0 : v.Moving && !v.Paused, Speed = LabWalk >= 0 ? LabWalk : speed, Yaw = cam.Angle + LabLook.x, Pitch = cam.Pitch + LabLook.y, Hurt = hurt, Down = lowered });
            var home = Scene3D.Flat(cam.X, cam.Y, cam.EyeHeight); var eye = HandInk.Eye(home, Quaternion.Euler(cam.Pitch * Mathf.Rad2Deg, cam.Angle * Mathf.Rad2Deg, 0)); var tint = new Vector4(1, 1, 1, v.Invisible ? 0.5f : 1); var flash = new Vector4(0, 0, 0, 0); if (hurt > 0) hurtAt = time; float ache = 1 - (time - hurtAt) / 0.18f; if (ache > 0 && ache <= 1) flash = new Vector4(0.9f, 0.10f, 0.06f, ache * 0.07f);
            HandInk.Begin(); HandInk.Rods(moves.Right.Arm, false, eye); var held = eye * moves.Weapon.Matrix; var used = eye * moves.Tool.Matrix;
            if (moves.WeaponShown && weapon != null) { float foot = kind == Staff ? -length * 0.38f : kind == Bow ? -0.10f : -0.06f; HandInk.Rod(held.MultiplyPoint3x4(new Vector3(0, foot, 0)), held.MultiplyPoint3x4(new Vector3(0, kind == Bow ? 0.10f : 0.06f, 0)), kind == Staff || kind == Bow ? 0.013f : 0.011f, 0.011f); if (kind != Bow) HandInk.Rod(held.MultiplyPoint3x4(new Vector3(0, 0.05f, 0)), held.MultiplyPoint3x4(new Vector3(0, length * 0.80f, 0)), 0.010f, 0.008f); }
            { var l = moves.Left.Arm.Hand.P; l.x = -l.x; HandInk.Between(moves.WeaponShown && weapon != null ? kind == Bow ? 1 : 2 : 0, !moves.Left.Shown || (l - moves.Right.Arm.Hand.P).sqrMagnitude < 0.036f); } if (moves.Left.Shown) HandInk.Rods(moves.Left.Arm, true, eye);
            var pure = Pure(hue); var tip = moves.Weapon * new Vector3(0, length * (kind == Staff ? 0.555f : 0.68f), 0); var heart = tool == null ? Vector3.zero : use == Scepter ? moves.Tool * new Vector3(0, toolLength * 0.60f, 0) : use == Spell ? moves.Tool * new Vector3(0, -0.10f, -0.02f) : moves.Tool.P; var toolHue = tool == null ? Color.white : Pure(Hue(tool.Type, toolCell)); bool casts = kind == Staff || kind == Wand; HandInk.Gleam(0, eye.MultiplyVector(tip), 0.24f, pure, casts ? 0.10f + moves.Fire * 6.5f : 0); HandInk.Gleam(1, eye.MultiplyVector(heart), 0.13f, toolHue, moves.ToolShown ? moves.Shine * 2.6f : 0);
            if (casts && moves.WeaponShown) { HandInk.Flare(tip, 0.075f + 0.15f * moves.Fire, pure, moves.Fire * 0.9f); if (moves.Gather > 0.02f) HandInk.Gather(tip, pure, time, moves.Gather); } if (moves.ToolShown && moves.Shine > 0.9f && use != Shield && use != Cloak && use != Waki) HandInk.Flare(heart, 0.10f + 0.07f * moves.Shine, toolHue, (moves.Shine - 0.9f) * 0.75f); if (moves.Landed < 1) HandInk.Landed(0.024f + 0.018f * Mathf.Pow(moves.Landed, 0.4f), Mathf.Pow(1 - moves.Landed, 0.6f));
            { bool leaves = moves.WeaponShown && (casts || kind == Bow) && lowered < 0.5f; var w0 = home + eye.MultiplyVector(kind == Bow ? moves.Weapon * new Vector3(-0.016f, 0.02f, 0.05f) : tip); HandInk.Muzzle = leaves ? new Vector3(w0.x, -w0.z, w0.y - Scene3D.Hill(w0.x, -w0.z)) : new Vector3(float.NaN, 0, 0); var soil = (Vector4)Shader.GetGlobalVector("_SoilCol"); moves.DustColor = Color.Lerp(new Color(Mathf.Sqrt(soil.x) * 1.5f, Mathf.Sqrt(soil.y) * 1.5f, Mathf.Sqrt(soil.z) * 1.5f), Color.white, 0.35f); }
            HandInk.Shade(); bool arm = moves.WeaponShown || kind == Bow || use == Lute || use == Helm; if (arm) HandInk.Draw(moves.Right.Arm, false, eye, dress, tint, flash, moves.Sway); if (moves.Left.Shown) HandInk.Draw(moves.Left.Arm, true, eye, dress, tint, flash, moves.Sway); Jewel(v, eye, tint, flash, arm);
            if (weapon != null && moves.WeaponShown)
            {
                if (real) { var way = moves.WeaponWay; way.Fire = Mathf.Max(way.Fire, moves.Fire); var seen = tint; if ((kind == Sword || kind == Katana || kind == Dagger) && tint.w > 0.9f) seen.w = moves.Cut > 0.62f ? 0.88f : 1; /* the blade stays in sight all the way */ HandInk.Thing(mesh, slots, colors, (weapon.Type * 37 & 255) / 255f, held, way, seen, flash, kind == Bow); } else if (kind != 0) Picture(weapon, cell, Matrix4x4.Translate(home) * held, kind == Dagger ? 0.27f : kind == Wand ? 0.30f : 0.50f, kind == Bow ? 0.5f : 0.17f);
                Vector3 Tip(float t) => new Vector3(0, length * t, 0); if (moves.Fire > 0.02f && kind != Bow) Scene.Lights.Add(new Light3 { At = home + eye.MultiplyVector(tip), Reach = 4.5f, Color = pure * (moves.Fire * 1.3f) });
                
            }
            HandInk.Smear(cam, time, Color.Lerp(Color.white, Pure(hue), 0.75f), tool == null ? Color.white : Color.Lerp(Color.white, toolHue, 0.75f), kind == Dagger ? 0.09f : 0.12f); if (tool == null || !moves.ToolShown) return; var solid = tint; solid.w *= moves.ToolSolid; if (realTool) HandInk.Thing(toolMesh, toolSlots, toolColors, (tool.Type * 37 & 255) / 255f, used, moves.ToolWay, solid, flash, true); else Picture(tool, toolCell, Matrix4x4.Translate(home) * used, use == Waki || use == Scepter ? 0.34f : use == Shield || use == Lute ? 0.38f : 0.19f, use == Waki || use == Scepter ? 0.17f : 0.5f);
            if (use == Waki) HandInk.Sweep(1, moves.Tool * new Vector3(0, toolLength * 0.18f, 0), moves.Tool * new Vector3(0, toolLength * 0.78f, 0), time, moves.ToolCut);
            if (moves.Shine > 0.02f) { var at = use == Scepter ? used.MultiplyPoint3x4(new Vector3(0, toolLength * 0.6f, 0)) : (Vector3)used.GetColumn(3); Scene.Lights.Add(new Light3 { At = home + at, Reach = 4.2f, Color = Hue(tool.Type, toolCell) * (moves.Shine * 0.62f) }); }
        }
        /// <summary>Light has the colour of its stone, only purer.</summary>
        private static Color Pure(Color c) { Color.RGBToHSV(c, out float h, out float s, out _); return Color.HSVToRGB(h, s < 0.12f ? s : Mathf.Clamp(s * 1.25f, 0.45f, 0.88f), 1); }
        /// <summary>For HandsLab: a blow taken now.</summary>
        public static bool LabHurt; private float hurtAt = -9;
        private bool heldYet; private ObjectDef heldNow; private Cell heldCell; private float swapAt = -9;
        /// <summary>For HandsLab: walking so many tiles a second, looking about by so much.</summary>
        public static float LabWalk = -1; public static Vector2 LabLook;
        private static int Lasts(int use) => use == Cloak || use == Helm || use == Lute || use == Tome ? 900 : use == Shield || use == Star || use == Waki || use == Quiver ? 520 : 680;

        /// <summary>What we wear on our arms, in the colours of the armour: cloth muted as real dye is, steel and leather only tinted with it.</summary>
        private void Dressed(ObjectView v)
        {
            var me = v.E; dressOf = me.Item(2); var coat = data.Object(dressOf); int slot = coat?.SlotType ?? 14; var cell = coat != null ? CellOf(sprites.Of(coat), out _) : PlayerCell(v); var main = Hue(coat != null ? coat.Type : -me.Type, cell); var second = Second(cell, main); dress.Hand = slot == 7 ? HandForge.Wear.Gauntlet : slot == 6 ? HandForge.Wear.Glove : HandForge.Wear.Bare; dress.Sleeve = slot == 7 ? SleeveForge.Wear.Plate : slot == 6 ? SleeveForge.Wear.Leather : SleeveForge.Wear.Robe;
            Color.RGBToHSV(main, out float h, out float s, out float b); Color Dyed(float sat, float light) => Color.HSVToRGB(h, Mathf.Clamp01(s * sat), Mathf.Clamp01(b * light)); var cloth = Color.HSVToRGB(h, Mathf.Min(s * 0.68f, 0.52f), b * 0.47f); if (b > 0.75f && s < 0.25f) cloth = Dyed(0.8f, 0.66f); var brown = new Color(0.30f, 0.20f, 0.13f); var leather = Color.Lerp(brown, Dyed(0.75f, 0.45f), 0.42f); var steel = Color.Lerp(new Color(0.62f, 0.64f, 0.67f), Color.HSVToRGB(h, Mathf.Min(s, 0.45f), Mathf.Clamp(b, 0.35f, 0.80f)), 0.42f);
            Color.RGBToHSV(second, out float h2, out float s2, out float b2); bool goldish = s2 > 0.3f && h2 > 0.08f && h2 < 0.18f || s2 < 0.15f && b2 > 0.5f; var thread = goldish ? Color.HSVToRGB(h2, s2 * 0.75f, b2 * 0.80f) : new Color(0.72f, 0.55f, 0.27f); dress.Dye[HandForge.Leather] = leather; dress.Dye[HandForge.Steel] = steel; dress.Dye[HandForge.Gold] = slot == 14 ? thread : new Color(0.72f, 0.56f, 0.30f); dress.Dye[HandForge.Cloth] = cloth; dress.Dye[HandForge.Lining] = Color.Lerp(cloth, Color.black, 0.45f); dress.Dye[HandForge.Trim] = Color.Lerp(cloth, Color.black, 0.36f); dress.Dye[HandForge.Linen] = new Color(0.55f, 0.50f, 0.42f); dress.Skin = new Vector4(0.655f, 0.505f, 0.425f, 1); dress.Trim = Math.Max(0, dressOf) * 7 / 3 & 3;
        }
        /// <summary>A picture's colour that is least like its strongest one.</summary>
        private static Color Second(Cell c, Color main) { var best = main; float most = 0; if (c.Valid) for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) { Color32 p = c.At(x, y); if (p.a < 100) continue; Color q = p; float far = Mathf.Abs(q.r - main.r) + Mathf.Abs(q.g - main.g) + Mathf.Abs(q.b - main.b), light = Mathf.Max(q.r, Mathf.Max(q.g, q.b)); if (light < 0.25f) far *= 0.3f; if (far > most) { most = far; best = q; } } return best; }

        /// <summary>For the odd thing whose picture says it better than a model: the picture itself in the hand.</summary>
        private void Picture(ObjectDef d, Cell c, Matrix4x4 at, float size, float grip) { CellOf(sprites.Of(d), out var mask); if (!c.Valid) return; bool aslant = grip < 0.4f || size > 0.45f; float px = size / ((aslant ? 1.414f : 1) * Math.Max((int)c.W, (int)c.H)); Item(d, c, mask, at * Matrix4x4.TRS(new Vector3(0, size * (0.5f - grip), 0), Quaternion.Euler(0, 0, aslant ? 45 : 0), Vector3.one * px) * Matrix4x4.Translate(new Vector3(0, -c.H / 2f, 0))); }

        private void Item(ObjectDef d, Cell c, Cell mask, Matrix4x4 at)
        {
            if (!c.Valid) return; var p = baker.Get(new Look { Cell = c, Mask = mask, Size = 100, Tex1 = d.Tex1, Tex2 = d.Tex2, Flags = Look.Flag.Small }); if (p != null) Scene.Draw(Scene.Bodies.Of(c), at, p, Scene3D.Figure);
        }
        /// <summary>The accessory as we see it on ourselves: its own model on the thumb, or over the end of the sleeve; what hangs elsewhere on us is for others to see. RelicsRingsAHand.cs fits it, HandJewels.cs keeps it.</summary>
        private void Jewel(ObjectView v, in Matrix4x4 eye, Vector4 tint, Vector4 flash, bool right)
        {
            var d = Worn(v, 3, out var cell); if (d == null || !HandJewels.Of(d, cell, (int)dress.Hand, out var mesh, out var slots, out var colors, out var place)) return; float seed = (d.Type * 37 & 255) / 255f; var way = new HandInk.Way { Fire = 0.35f * Mathf.Max(moves.Fire, moves.Shine) }; // its stones answer when we shoot or cast
            if (place == Sculptor.OwnPlace.Finger) { if (right) HandInk.Thing(mesh, slots, colors, seed, eye * (moves.Right.Arm.F[HandRig.Thumb + 1] * new Frame(new Vector3(0, 0, Sculptor.OwnRingAt), Quaternion.identity)).Matrix, way, tint, flash); return; }
            if (right) HandInk.Thing(mesh, slots, colors, seed, eye * moves.Right.Arm.F[HandRig.Fore].Matrix, way, tint, flash); if (place == Sculptor.OwnPlace.Both && moves.Left.Shown) HandInk.Thing(mesh, slots, colors, seed, eye * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * moves.Left.Arm.F[HandRig.Fore].Matrix, way, tint, flash, true);
        }
        private Cell PlayerCell(ObjectView v) { int size = 0; return PlayerPicture(v, out _, ref size); }

        /// <summary>A picture's strongest colour, kept by type.</summary>
        private Color Hue(int type, Cell c)
        {
            if (hues.TryGetValue(type, out var h)) return h; if (!c.Valid) return Color.grey; var argb = new uint[c.W * c.H];
            for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) { Color32 p = c.At(x, y); argb[y * c.W + x] = (uint)(p.a << 24 | p.r << 16 | p.g << 8 | p.b); }
            return hues[type] = Rgb(ShotStyle.Measure(argb, c.W, c.H, 0).Rgb);
        }
    }
}
