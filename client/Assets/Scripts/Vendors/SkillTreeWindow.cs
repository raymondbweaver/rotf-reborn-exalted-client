using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>The skill tree (AIR Skilltree/MemSkilltree, NodeDisplayScreen and NodeIcon).</summary>
    internal sealed class SkillTreeWindow : VendorWindow
    {
        private static List<SkillNode> nodes; private static float left, wide, high; // the icons' bounds, as Sprite.width sees them
        private readonly SkillTreeModel model; private readonly UiScrollbar bar = new UiScrollbar(); private readonly TreeFiles files = new TreeFiles();

        public SkillTreeWindow()
        {
            if (nodes == null)
            {
                var x = Ctx.Get<IGameData>()?.Xml("SkillTreeNodes"); nodes = x == null ? new List<SkillNode>() : SkillNode.Parse(x);
                float l = 1e9f, r = -1e9f, t = 1e9f, b = -1e9f;
                for (int i = 0; i < nodes.Count; i++)
                {
                    var n = nodes[i]; float cx = i % SkillTreeModel.Columns * 60 + 33, cy = i / SkillTreeModel.Columns * 60 + 19, icon = IconBox(n) / 2, off = n.IsBig ? .5f : 0, back = n.BackSize / 2f + 2;
                    l = Mathf.Min(l, cx - Mathf.Max(icon + off, back)); r = Mathf.Max(r, cx + Mathf.Max(icon - off, back)); t = Mathf.Min(t, cy - Mathf.Max(icon - off, back)); b = Mathf.Max(b, cy + Mathf.Max(icon + off, back));
                }
                left = l; wide = r - l; high = b - t;
            }
            model = new SkillTreeModel(nodes) { Maxed = () => PlayerStats.Maxed(Ctx.World.Player), Points = () => Ctx.World.Player?.Int(StatType.Skillpoints) ?? 0 };
            var form = new Dictionary<string, string> { ["accountId"] = Ctx.World.Player.Int(StatType.AccountId).ToString(), ["charId"] = Ctx.World.CharId.ToString() };
            Ctx.Get<IAccount>()?.Request("/char/grabNodes", form, 2, false, (ok, body) => { if (ok) model.Load(body); });
        }
        /// <summary>VendorDemo: a started tree, for the captured character has none.</summary>
        internal void Demo(bool some) => model.Load(some ? "17,18,16,30,31" : "0");

        /// <summary>TextureRedrawer.redraw of an 8 x 8 picture, its margins included.</summary>
        private static float IconBox(SkillNode n) => n.IconSize * .4f + 24;

        public override void Draw(float w)
        {
            if (files.Poll(out byte[] tree)) model.Import(tree);
            if (Ui.Modern) Ui.Scene(4, .84f); else Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0x242222);
            Ui.Slice("new_popup_header", 0, Mathf.Round(-Ui.SliceSize("new_popup_header").y / 2 + 10), w); Ui.Slice("popup_header_title", 0, StageUi.Height - 100, w);
            Ui.Slice("new_menu_header", Mathf.Round(w / 2 - 80), 60, 160, 30); Ui.Slice("new_menu_header", Mathf.Round(w / 2 - 100), -10, 200, 80);
            var t = Ui.Measure("Skill Tree", 24, true) + new Vector2(4, 4); if (Ui.Modern) { Ui.Caps(0, 22, "Skill Tree", 25, Ui.Ink, Align.Center, w, .16f); Ui.Hair(w / 2 - 140, 92, 280, .4f); } else Ui.Text(w / 2 - t.x / 2, 40 - t.y / 2 - 8, "Skill Tree", 24, 0xFFFFFF, true, Ui.Shadow);
            string points = model.Header; Ui.Text(w / 2 - (Ui.Measure(points, 17, true).x + 4) / 2, 66.5f, points, 17, 0xCFCFCF, true, Ui.Shadow);

            SkillNode tip = DrawNodes(w);

            float k = Mathf.Min(1, Mathf.Max(.1f, (w - 24) / 628)), at = (w - 628 * k) / 2, step = 132 * k;
            if (Button("generic_gray_button", "Import", at, StageUi.Height - 82, 100 * k) && model.Maxed()) files.Load();
            bool cancel = Button("generic_gray_button", "Cancel", at + step, StageUi.Height - 82, 100 * k), save = Button("generic_green_button", "Save", at + 2 * step, StageUi.Height - 83, 100 * k);
            if (Button("generic_gray_button", "Check", at + 3 * step, StageUi.Height - 82, 100 * k) && model.Maxed()) Say("Skill Overview!", model.Overview());
            if (Button("generic_gray_button", "Export", at + 4 * step, StageUi.Height - 82, 100 * k)) { var file = model.Export(); if (file != null) files.Save(file); }
            if (tip != null) Tooltip(tip, w);
            if (save && model.Maxed()) Ctx.Send(model.Packet());
            if (save || cancel) Close();
        }

        private SkillNode DrawNodes(float w)
        {
            if (!model.Loaded || nodes.Count == 0) return null; // the AIR client draws the nodes when the reply is there
            SkillNode tip = null; float k = Mathf.Min(1.5f, (w - 35) / wide), scroll = 0, left = (w - 35 - wide * k) / 2, area = 402 + StageUi.Extra, tall = high * k; // grown evenly and centred; the AIR client stretches it sideways
            if (tall > area - 12) { bar.Draw(w - 20, 100, 16, area - 12, area - 12, tall, new Rect(0, 94, w, area)); scroll = bar.Pos * (tall - area + 12); }
            using (Ui.Clip(new Rect(0, 94, w, area)))
                for (int i = 0; i < nodes.Count; i++)
                {
                    var n = nodes[i]; float cx = left + (i % SkillTreeModel.Columns * 60 + 33) * k, cy = 100 + (4 + i / SkillTreeModel.Columns * 60 + 15) * k - scroll, back = n.BackSize; if (cy < 40 || cy > 150 + area) continue;
                    int state = model.State(i); var r = new Rect(cx - (back / 2 + 2) * k, cy - (back / 2 + 2) * k, (back + 4) * k, (back + 4) * k);
                    bool click = Ui.Click(r, out bool over, out _); bool lit = over && state != SkillTreeModel.Hidden;
                    if (Ui.Modern) { if (Ui.Repaint) { bool taken = state == SkillTreeModel.Taken; float on = Ui.Ease(Ui.IdOf(r, 63), lit); if (taken || on > .01f) Ui.Glow(r, 9, 9 * k, Ui.Accent, taken ? .5f : .35f * on); Ui.Panel(r, 9 * k, taken ? 0x6B451Fu : 0x232A36u, .92f, 0x0B0E14, .95f, taken || on > .5f ? Ui.AccentLight : Ui.Edge, taken ? .9f : .2f + .6f * on, taken ? 1.6f : 1); } }
                    else { Ui.Cut(r, 9, state == SkillTreeModel.Taken ? 0x525252u : 0x212121u); Ui.Cut(new Rect(r.x + 4 * k, r.y + 4 * k, r.width - 8 * k, r.height - 8 * k), 7, state == SkillTreeModel.Taken ? 0x1E1E1Eu : 0x1C1C1Cu); if (lit) Ui.Cut(r, 9, 0xFFB63F, .1f); }
                    if (lit) tip = n;
                    if (state != SkillTreeModel.Hidden) Stretched(Ui.Sheet("skillTreeNodes8x8", n.Icon), cx - (n.IsBig ? .5f * k : 0), cy + (n.IsBig ? .5f * k : 0), n.IconSize * .4f * k, n.IconSize * .4f * k, state == SkillTreeModel.Taken ? 1 : .25f);
                    if (click) { string sound = model.Click(i); if (sound != null) Sound(sound); }
                }
            return tip;
        }

        /// <summary>NodeToolTip, 12 right and below the mouse.</summary>
        private static void Tooltip(SkillNode n, float w)
        {
            if (!Ui.Repaint) return;
            var body = Ui.Metrics(n.TipText, 16, false, 150); float height = 30 + body.y - (n.IsMain ? n.Boosts.Count * 7 : 0), x = Mathf.Min(Ui.Mouse.x + 12, w - 228), y = Mathf.Min(Ui.Mouse.y + 12, StageUi.Height - 8 - height);
            var r = new Rect(x - 7, y - 7, 234, height + 14); if (Ui.Modern) Ui.Card(r, 9, true); else { Ui.Cut(r, 4, 0x363636); Ui.CutFrame(r, 4, 2, 0x9B9B9B); }
            Ui.Text(x, y, n.TipTitle, 20, 0xFFFFFF, false, Ui.ShadowSoft, Align.Left, 220, true); Ui.Text(x, y + 30, n.TipText, 16, 0xB3B3B3, false, Ui.ShadowSoft, Align.Left, 150, true);
        }
    }
}
