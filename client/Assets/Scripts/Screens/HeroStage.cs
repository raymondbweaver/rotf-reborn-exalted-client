using System.Collections.Generic;
using System.Linq;
using RotfReborn.Hud;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>The chosen hero, large, alive, on a slab of basalt before the burning plain: for the pages of characters, classes and skins. The mouse turns it.</summary>
    internal static class HeroStage
    {
        private static RenderTexture picture; private static float turn, spin; private static bool held; private static int shownType = -1, shownSkin; private static float shownAt; private static bool ready;

        /// <summary>The page's background: the plain nearly sharp, darker where the lists stand.</summary>
        public static void Ground()
        {
            if (!Ui.Repaint) return; Ui.Scene(1.1f, .16f); Ui.Glow(new Rect(-200, -80, 470, Menu.H + 160), 60, 240, 0x05060A, .86f, true); Ui.Panel(new Rect(0, 0, Menu.W, 120), 0, 0x05060A, .72f, 0x05060A, 0, corners: Corners.None); Ui.Panel(new Rect(0, Menu.H - 120, Menu.W, 120), 0, 0x05060A, 0, 0x05060A, .85f, corners: Corners.None);
        }

        /// <summary>worn: weapon, ability, armour, ring, or null. foot: the height the feet stand at.</summary>
        public static void Draw(ClassInfo c, Skin skin, int tex1, int tex2, int[] worn, float cx, float foot, float height, bool dark = false)
        {
            height *= .87f; /* a raised staff stays below the title */
            var area = new Rect(cx - height * .3f, foot - height, height * .6f, height); var e = Event.current; if (e.type == EventType.MouseDown && e.button == 0 && Ui.Over(area)) { held = true; e.Use(); } else if (e.type == EventType.MouseUp) held = false; else if (e.type == EventType.MouseDrag && held) { spin -= e.delta.x * 1.1f; e.Use(); }
            if (!Ui.Repaint || c == null) return; if (!held) spin = Mathf.Lerp(Mathf.Repeat(spin + 180, 360) - 180, 0, 1 - Mathf.Exp(-Time.unscaledDeltaTime * 1.2f)); int skinType = skin?.Id ?? 0; if (shownType != c.Type || shownSkin != skinType) { shownType = c.Type; shownSkin = skinType; shownAt = Time.unscaledTime; ready = false; }
            Ui.Slab(cx, foot + height * .012f, height * .37f); Ui.Glow(new Rect(cx - height * .16f, foot - height * .62f, height * .32f, height * .40f), height * .14f, height * .22f, 0xFF7A2C, .20f, true);
            const float Room = .80f, Fill = .89f * Room; /* room above the head for a staff */ float side = height / Fill; int px = Mathf.Clamp(Mathf.CeilToInt(side * Ui.Scale / 128f) * 128, 256, 2048); if (picture != null && (picture.width != px || !picture.IsCreated())) { picture.Release(); Object.Destroy(picture); picture = null; ready = false; }
            if (picture == null) { picture = new RenderTexture(px, px, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, name = "Hero" }; picture.Create(); }
            int Worn(int i) => worn != null && i < worn.Length && worn[i] > 0 ? worn[i] : 0; float time = Time.realtimeSinceStartup; var role = new Figures.Role { Type = c.Type, Skin = skinType, Tex1 = tex1, Tex2 = tex2, Weapon = Worn(0), Ability = Worn(1), Armor = Worn(2), Ring = Worn(3), Turn = spin + 6 * Mathf.Sin(time * .35f), Act = Figures.Act.Idle, Zoom = Room };
            if (Figures.Stage(role, picture, time)) ready = true; float on = Mathf.Clamp01((Time.unscaledTime - shownAt) * 5), y = foot - side / 2 + side * (1 - Fill) / 2; var r = new Rect(cx - side / 2, y - side / 2, side, side); var tint = dark ? new Color(.05f, .055f, .08f, .92f * on) : new Color(1, .96f, .91f, on);
            // the shadow it throws toward us, the figure, the light of the lava on its edge from below
            Ui.Glow(new Rect(cx - height * .10f, foot - height * .008f, height * .20f, height * .018f), height * .009f, height * .05f, 0, .75f, true);
            if (ready) Ui.Tex(r, picture, new Rect(0, 0, 1, 1), tint); else { var t = Portraits.Whole(skinType != 0 ? skinType : c.Type); if (t != null) Ui.Tex(r, t, new Rect(0, 0, 1, 1), tint); else Ui.Glyph("person", cx, foot - height * .42f, height * .5f, 0x3A414E, .6f, false); }
        }

        private static readonly Dictionary<int, int[]> gear = new Dictionary<int, int[]>();
        /// <summary>A good weapon and ability of a class, to be looked at.</summary>
        public static int[] Show(ClassInfo c)
        {
            if (c == null) return null; if (gear.TryGetValue(c.Type, out var g)) return g; var data = GameApp.Context.Get<IGameData>(); if (data == null || !data.Ready || c.SlotTypes == null || c.SlotTypes.Length < 2) return null; g = new int[4];
            for (int i = 0; i < 2; i++) { int slot = c.SlotTypes[i], most = i == 0 ? 11 : 5; var best = data.Objects.Where(o => o.IsItem && o.SlotType == slot && o.Tier >= 0 && o.Tier <= most).OrderByDescending(o => o.Tier).ThenBy(o => o.Type).FirstOrDefault(); g[i] = best?.Type ?? 0; } return gear[c.Type] = g;
        }

        /// <summary>The five class quests' stars.</summary>
        public static void Stars(float mid, float y, int have, float k = 1) { for (int i = 0; i < 5; i++) Menu.Star(mid + (i - 2.5f) * 14 * k, y, i < have ? Ui.AccentLight : 0x3A4352, k, false); }
    }
}
