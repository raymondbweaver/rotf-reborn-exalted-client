using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.Hud
{
    // In first person: health, magic, what we wear and the potions in one row at the bottom, a round map in the corner. The side panel comes with its key or while Alt frees the mouse.
    public sealed partial class HudSystem
    {
        /// <summary>The inventory was opened with its key in first person: the mouse is free for it.</summary>
        public static bool BagOpen { get; private set; }
        /// <summary>How far the side panel is there, 0 to 1; always 1 except in first person.</summary>
        public static float Shown { get; private set; } = 1;
        /// <summary>The panel takes clicks.</summary>
        public static bool Ready => Shown > .5f;
        private int lastHp, lastMp, busyAt; private float calm = 1;

        private void FollowFirstPerson(int dt, IInput input)
        {
            bool slim = FirstPerson.Folded, keys = input != null && input.HotKeysEnabled; if (!slim) BagOpen = false; else if (keys && input.Pressed("switchTabs")) BagOpen = !BagOpen; if (UiDemo.Bag && slim) BagOpen = true;
            bool alt = !FirstPerson.Looking && UnityEngine.Input.GetKey(KeyCode.LeftAlt), near = false; if (slim && !FirstPerson.On && Ctx.Screen == Screen.Game)
            {
                // from above the mouse is free: the window's right edge, a bag to look into or an item on the mouse bring the panel
                float x = Ui.FakeMouse?.x ?? StageUi.FromScreen(UnityEngine.Input.mousePosition).x; near = x >= StageUi.Width - 5 && (Application.isFocused || Ui.FakeMouse.HasValue) || Shown > 0 && x > Ui.PanelX - 12 && x < StageUi.Width + 40 || grids.Dragging || InventoryRules.IsContainer(Ctx.Get<IPanels>()?.Current);
            }
            bool want = !slim || BagOpen || Trading || alt || near; Shown = want && !slim ? 1 : Mathf.MoveTowards(Shown, want ? 1 : 0, dt / 150f);
        }
        /// <summary>using (HudSystem.Fading()) { ... }: what is drawn comes and goes with the side panel.</summary>
        internal static Fade Fading(float times = 1) => new Fade(Shown * times);
        internal readonly struct Fade : System.IDisposable { private readonly Color old; public Fade(float a) { old = GUI.color; GUI.color = new Color(old.r, old.g, old.b, old.a * a); } public void Dispose() => GUI.color = old; }

        private const float SlotW = 37, Gap = 4, PotW = 52, RowW = 2 * PotW + 4 * SlotW + 5 * Gap + 6;
        /// <summary>Where the row at the bottom begins, for what stands above it (PanelSystem).</summary>
        internal static float SlimTop => StageUi.Height - 74;

        private void Slim(Entity me)
        {
            float a = 1 - Shown; if (a <= .01f || !Ui.Repaint) return; float now = Time.unscaledTime, W = StageUi.Width, H = StageUi.Height, x = (W - RowW) / 2, y = H - 10 - SlotW;
            // quiet when nothing happens
            if (me.Hp != lastHp || me.Mp < lastMp || Ctx.Now - me.AttackStart < 4000 && me.AttackStart > 0) busyAt = Ctx.Now; lastHp = me.Hp; lastMp = me.Mp; bool full = me.Hp >= me.MaxHp * .98f && me.Mp >= me.MaxMp * .8f; calm = Mathf.MoveTowards(calm, full && Ctx.Now - busyAt > 6000 ? .55f : 1, Time.unscaledDeltaTime * (full ? .8f : 6));
            using (new Fade(a * calm))
            {
                bool pact = InventoryRules.HasRune(me, 12); float bw = pact ? RowW : (RowW - Gap) / 2, by = y - 19; int level = me.Int(StatType.Level); bool fame = level == 20; float most = fame ? me.Int(StatType.NextClassQuestFame) : me.Int(StatType.NextLevelExp), has = fame ? me.Int(StatType.CurrFame) : me.Int(StatType.Exp);
                StatusBar.Draw(x, by, me.Hp, me.MaxHp, 0, StatusBar.Hp, "HP", w: bw, h: 14, size: 12, always: true); if (!pact) StatusBar.Draw(x + bw + Gap, by, me.Mp, me.MaxMp, 0, StatusBar.Mp, "MP", w: bw, h: 14, size: 12, always: true);
                Ui.Panel(new Rect(x + 2, by - 5, RowW - 4, 2), 1, 0x05070A, .6f, 0x05070A, .6f); if (most > 0) Ui.Panel(new Rect(x + 2, by - 5, (RowW - 4) * Mathf.Clamp01(has / most), 2), 1, fame ? 0xFFB04Au : 0x9BE04Eu, .95f, fame ? 0xE06A10u : 0x4E9A24u, .95f);
                SlimPotion(me, new Rect(x, y, PotW, SlotW), InventoryRules.HealthPotion, "useHealthPotion", 0xFF6A5E); SlimPotion(me, new Rect(x + RowW - PotW, y, PotW, SlotW), InventoryRules.MagicPotion, "useMagicPotion", 0x7DA6FF); float at = x + PotW + Gap + 3;
                for (int i = 0; i < 4; i++) { grids.Quiet(me, i, new Rect(at + i * (SlotW + Gap), y, SlotW, SlotW)); if (i == 1) KeyCap(at + SlotW + Gap + 3, y + 3, "useSpecial"); }
                signs.Clear(); WorldView.WorldObjects.Signs((uint)me.Int(StatType.Condition), (uint)me.Int(StatType.Condition2), Ctx.Now, signs); for (int i = 0; i < signs.Count; i++) { var s = Ui.Sheet(signs[i].sheet, signs[i].index); float cx = W / 2 + (i - (signs.Count - 1) / 2f) * 21, cy = by - 20; Ui.Panel(new Rect(cx - 9.5f, cy - 9.5f, 19, 19), 9.5f, 0x0B0E14, .55f, 0x0B0E14, .65f, Ui.Edge, .22f); Ui.IconWhole(s, cx, cy, 13); }
            }
            using (new Fade(a))
            {
                float r = 58, cx = W - r - 14, cy = r + 14; map.Round(Ctx, cx, cy, r); string place = Ctx.World.Info.DisplayName; if (string.IsNullOrEmpty(place)) place = Ctx.World.Info.Name; Ui.Text(cx - 100, cy + r + 2, place, 11, Ui.Ink, true, Ui.SoftWorld, Align.Center, 200, alpha: .92f, spacing: .04f);
                if (Ctx.Now - entered < 9000) { string key = Ctx.Get<IOptions>()?.KeyName("switchTabs"); if (!string.IsNullOrEmpty(key)) Ui.Text(cx - 100, cy + r + 16, "Inventory: " + key + " or hold Alt", 10.5f, Ui.Ink, true, Ui.SoftWorld, Align.Center, 200); }
            }
        }
        private readonly System.Collections.Generic.List<(string sheet, int index)> signs = new System.Collections.Generic.List<(string, int)>(); private int entered;

        private void SlimPotion(Entity me, Rect r, int type, string key, uint color)
        {
            int have = InventoryRules.PotionCount(me, type); Ui.Panel(r, 6, 0x0B0E14, .50f, 0x1C222D, .60f, Ui.Edge, .20f); Ui.Panel(new Rect(r.x + 1, r.y + 1, r.width - 2, r.height - 2), 5, color, .02f, color, .20f);
            Ui.Art(type == InventoryRules.HealthPotion ? 3 : 4, r.x + 17, r.center.y, 32, have > 0 ? (Color?)null : new Color(.45f, .45f, .5f, .8f)); Ui.Text(r.x + 28, Ui.MiddleY(r.y + 25, 14, true), Numbers.One(have), 14, have > 0 ? Ui.Ink : Ui.Bad, true, Ui.SoftWorld); KeyCap(r.xMax - 15, r.y + 3, key);
        }
        internal static void KeyCap(float x, float y, string option)
        {
            if (!Ui.Repaint) return; string cap = GameApp.Context.Get<IOptions>()?.KeyName(option); if (string.IsNullOrEmpty(cap)) return; if (cap.Length > 2) return; var k = new Rect(x, y, 12, 12); Ui.Panel(k, 3, 0x3A4454, .85f, 0x222936, .85f, Ui.Edge, .3f); Ui.Text(k.x - 4, Ui.MiddleY(k.center.y, 9, true), cap, 9, Ui.Mute, true, null, Align.Center, 20);
        }
    }
}
