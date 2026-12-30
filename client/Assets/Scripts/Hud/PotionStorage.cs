using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>The Potion Storage window, for whoever wants to open it.</summary>
    public interface IPotionStorage { bool Open { get; } void Show(); }

    /// <summary>
    /// kabam.rotmg.storage, the Potion Storage. What it does is the AIR client's: the request, what each button takes, its packet, when a button is off.
    /// How it looks is our own, at the user's wish (the original stretches everything sideways): a panel of cards over the dimmed world, drawn as shapes
    /// so it is sharp at any window size.
    /// </summary>
    [GameSystem(600)]
    public sealed class PotionStorageSystem : GameSystem, IPanelProvider, IPotionStorage
    {
        private static readonly int[] pictures = { 38, 39, 52, 53, 54, 55, 48, 49 };
        private static readonly string[] names = { "Potion of Life", "Potion of Mana", "Potion of Attack", "Potion of Defense", "Potion of Speed", "Potion of Dexterity", "Potion of Vitality", "Potion of Wisdom" };
        private static readonly string[] raises = { "Maximum HP", "Maximum MP", "Attack", "Defense", "Speed", "Dexterity", "Vitality", "Wisdom" };
        private static readonly int[] items = { 2793, 2794, 2591, 2592, 2593, 2636, 2612, 2613 }; // PotionsContainer.potionsToIndex
        private static readonly uint[] colors = { 0x5EDDDD, 0xFFEA55, 0xE87EE8, 0x9A9A9A, 0x70E08C, 0xFD9D3E, 0xF53434, 0x77B5F2 }; // its fillColors, defense lighter to be seen on dark
        private static readonly (byte stat, byte boost)[] stats = { (StatType.Hp, StatType.MaxHpBoost), (StatType.Mp, StatType.MaxMpBoost), (StatType.Attack, StatType.AttackBoost), (StatType.Defense, StatType.DefenseBoost),
            (StatType.Speed, StatType.SpeedBoost), (StatType.Dexterity, StatType.DexterityBoost), (StatType.Vitality, StatType.VitalityBoost), (StatType.Wisdom, StatType.WisdomBoost) };
        private const float W = 640, H = 480, CardW = 296, CardH = 88, Gap = 8;

        private bool open; private PotionStock stock; private readonly int[] needed = new int[8]; private readonly bool[] room = new bool[8]; private int asked; private float openedAt; private bool failed; private readonly float[] changed = new float[8]; private readonly string[] text = new string[8], tips = new string[8];
        public bool Open => open;

        protected override void Init() => Ctx.Provide<IPotionStorage>(this);
        public override void Start() => Ctx.Get<IPanels>()?.Register(this, "PotionStorage");
        public override void LeaveWorld() => Close();

        // ButtonPanel: title and button
        public void DrawPanel(Entity e, Rect area)
        {
            const string title = "Potion Storage"; Ui.Text(area.x, area.y + 6, title, 18, 0xFFFFFF, true, Ui.Shadow, Align.Center, area.width, true);
            var z = Ui.TextButtonSize("View", 16); if (Ui.TextButton(area.x + area.width / 2 - z.x / 2, area.yMax - z.y - 4, 16, "View")) Show();
        }
        public void Interact(Entity e) => Show();
        public void PanelShown(Entity e, bool shown) { }

        public void Show()
        {
            if (open) return;
            open = true; Ui.Cover(this, _ => true); openedAt = Time.realtimeSinceStartup; Input(false); Ask();
        }

        private void Ask()
        {
            stock = null; failed = false; int mine = ++asked;
            Ctx.Get<IAccount>()?.Request("/account/grabPotions", new Dictionary<string, string> { ["offset"] = "15" }, (ok, body) =>
            {
                if (mine != asked || !open) return;
                var s = new PotionStock(); if (!ok || !s.Read(body)) { failed = true; Debug.LogWarning("grabPotions: " + (ok ? "unreadable reply" : "no reply")); return; }
                // the rows remember the stats of the moment they are made; they are not read again
                var me = Ctx.World.Player; var max = ClassMax.Of(me?.Def);
                for (int i = 0; i < 8; i++) needed[i] = me == null ? 0 : (i == 0 ? max.Hp : i == 1 ? max.Mp : max.Stat(i - 2)) - (me.Int(stats[i].stat) - me.Int(stats[i].boost));
                for (int i = 0; i < 8; i++) room[i] = needed[i] > 0;
                stock = s; for (int i = 0; i < 8; i++) { changed[i] = -10; Write(i); }
            });
        }
        private void Close() { if (!open) return; open = false; Ui.Uncover(this); asked++; Input(true); }
        private void Input(bool on) { var i = Ctx.Get<IInput>(); if (i != null) { i.PlayerEnabled = on; i.HotKeysEnabled = on; } }

        public override void DrawUi() { if (Drawing) Window(); }
        /// <summary>IMGUI gives an event to whoever asks first: the window's come here before the panel and the menus under it see them. After dialogs (5) and social's windows (6).</summary>
        [GameSystem(7)]
        public sealed class Early : GameSystem { public override void DrawUi() { if (!Drawing) (Ctx.Get<IPotionStorage>() as PotionStorageSystem)?.Window(); } }
        private static bool Drawing => Event.current.type == EventType.Repaint || Event.current.type == EventType.Layout;

        internal void Window()
        {
            if (!open || Ctx.Screen != Screen.Game) return;
            using (Ui.Window(this)) Draw();
        }

        private void Draw()
        {
            var e = Event.current; if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape) { e.Use(); Close(); return; }
            float shown = Mathf.Clamp01((Time.realtimeSinceStartup - openedAt) / .15f); var old = GUI.color; bool done;
            Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0, .62f * shown); GUI.color = new Color(1, 1, 1, shown);
            // one scale both ways; smaller only where the window has no room for it
            float k = Mathf.Min(1, (StageUi.Width - 16) / W, (StageUi.Height - 40) / (H + 14));
            using (Ui.At((StageUi.Width - W * k) / 2, (StageUi.Height - (H - 14) * k) / 2, k)) done = Panel();
            GUI.color = old; Ui.Block(new Rect(0, 0, StageUi.Width, StageUi.Height)); if (done) Close();
        }

        private bool Panel()
        {
            if (Ui.Modern) { Ui.Card(new Rect(0, -14, W, H + 14), 14, true); Ui.Caps(0, -4, "Potion Storage", 24, Ui.Ink, Align.Center, W, .16f); Ui.Hair(40, 36, W - 80); }
            else {
            Ui.BoxShadow(new Rect(0, 0, W, H), 14, 24, .9f); Frame(new Rect(0, 0, W, H), 14, 0x242222); Frame(new Rect(W / 2 - 125, -14, 250, 48), 10, 0x1E1E1E);
            Ui.Text(W / 2 - 125, -14 + 11.5f, "Potion Storage", 24, 0xFFFFFF, true, Ui.Shadow, Align.Center, 250);
            for (int s = -1; s <= 1; s += 2) Ornament(W / 2 + s * 143, 17, s, 151);
            }
            if (stock != null) for (int i = 0; i < 8; i++) Card(i, 20 + i % 2 * (CardW + Gap), 48 + i / 2 * (CardH + Gap));
            else
            {
                Ui.Text(0, 200, failed ? "Your potions could not be loaded." : "Loading...", 18, 0xB3B3B3, true, Ui.Shadow, Align.Center, W);
                if (failed && Button(1, W / 2 - 55, 236, 110, 28, "Try again", 15, true)) Ask();
            }
            if (!Ui.Modern) for (int s = -1; s <= 1; s += 2) Ornament(W / 2 + s * 82, H - 25, s, 212);
            return Button(0, W / 2 - 65, H - 42, 130, 34, "Done", 19, true);
        }

        // Grey line outside, a dark one, the filling: the frames of UIAssets_UI
        private static void Frame(Rect r, float cut, uint fill)
        {
            Ui.Cut(r, cut, 0x525252); r = Inset(r, 2); Ui.Cut(r, cut - 1, 0x484848); r = Inset(r, 1.5f); Ui.Cut(r, cut - 1.5f, 0x2D2D2D); Ui.Cut(Inset(r, 1.5f), cut - 2, fill);
        }
        private static Rect Inset(Rect r, float by) => new Rect(r.x + by, r.y + by, r.width - 2 * by, r.height - 2 * by);

        // A line from x outward with a large and a small diamond, as popup_header_title ends in
        private static void Ornament(float x, float y, int side, float length)
        {
            float end = x + side * length; Ui.Fill(Rect.MinMaxRect(Mathf.Min(x, end), y - 1, Mathf.Max(x, end), y + 1), 0x3E3C3C);
            Diamond(end, y, 9, 0x525252); Diamond(end, y, 6.5f, 0x1E1E1E); Diamond(end, y, 3, 0xA0A0A0); Diamond(end - side * 15, y, 5, 0x525252); Diamond(end - side * 15, y, 2.5f, 0x1E1E1E);
        }
        private static void Diamond(float x, float y, float r, uint rgb) => Ui.Pointed(x - r, y - r, 2 * r, 2 * r, 0, rgb);

        private void Write(int i) => text[i] = stock.Most > 0 ? stock.Count[i] + " / " + stock.Most : stock.Count[i].ToString();

        private void Card(int i, float x, float y)
        {
            int n = stock.Count[i]; bool some = n > 0, more = some && room[i]; uint color = colors[i]; float flash = Mathf.Clamp01(1 - (Time.realtimeSinceStartup - changed[i]) / .5f);
            var card = new Rect(x, y, CardW, CardH); bool over = Ui.Over(card);
            if (Ui.Modern) { if (Ui.Repaint) Ui.Tile(card, 9, Ui.Ease(Ui.IdOf(card, 81), over)); } else { Ui.Cut(card, 7, over ? 0x5A5A5Au : 0x454343); Ui.Cut(Inset(card, 1.5f), 6.5f, over ? 0x343232u : 0x2E2C2C); }
            // the slot in the potion's colour, paler while it is empty
            var slot = new Rect(x + 10, y + 13, 62, 62); if (Ui.Modern) { Ui.Panel(slot, 9, 0x0B0E14, .9f, color, some ? .34f : .08f, color, some ? .6f : .22f, 1.2f); if (some) Ui.Glow(new Rect(x + 26, y + 40, 30, 20), 10, 16, color, .30f, true); }
            else { Ui.Cut(slot, 7, color, some ? .75f : .3f); Ui.Cut(Inset(slot, 1.5f), 6.5f, 0x1A1919); Ui.Cut(Inset(slot, 1.5f), 6.5f, color, some ? .2f : .07f); }
            Ui.IconWhole(Ui.Sheet("lofiObj2", pictures[i]), x + 41, y + 44, 53, Look.Normal, some ? (Color?)null : new Color(1, 1, 1, .5f));
            float tx = x + 82, right = x + CardW - 10, width = right - tx;
            Ui.Text(tx - 2, y + 5, names[i], 15, some ? 0xF0F0F0u : 0xB8B8B8, true, Ui.Shadow);
            uint count = some ? stock.Most > 0 && n >= stock.Most ? 0xDBA827u : 0xF0F0F0u : 0x9A9A9A; if (flash > 0) count = Mix(count, color, flash);
            Ui.Text(right - 98, y + 5, text[i], 15, count, true, Ui.Shadow, Align.Right, 100);
            Ui.Text(tx - 2, y + 20, "Raises " + raises[i], 12, 0x9C9C9C, false, Ui.Shadow);
            if (stock.Most > 0)
            {
                var bar = new Rect(tx, y + 43, width, 5); if (Ui.Modern) Ui.Bar(bar, n / (float)stock.Most, color, color); else { Ui.Fill(bar, 0x161515); bar.width = width * Mathf.Clamp01(n / (float)stock.Most); Ui.Fill(bar, color); if (flash > 0) Ui.Fill(bar, 0xFFFFFF, flash * .7f); }
            }
            int action = -1; const float bh = 25; float by = y + 55, sell = 58, max = 58, use = width - sell - max - 8;
            if (Button(0, tx, by, sell, bh, "Sell", 13, some)) action = PotionStock.Sell;
            if (Button(1, tx + sell + 4, by, max, bh, "Max", 13, more)) action = PotionStock.Max;
            if (Button(1, tx + sell + max + 8, by, use, bh, "Consume", 13, more)) action = PotionStock.Consume;
            if (some && !more && Ui.Over(new Rect(tx + sell + 4, by, width - sell - 4, bh))) Ctx.Get<ITooltips>()?.Text(null, "Your " + raises[i] + " needs no more of these.");
            else if (more && Ui.Over(new Rect(tx + sell + 4, by, max, bh))) Ctx.Get<ITooltips>()?.Text(null, "Consume as many as your " + raises[i] + " still needs.");
            else if (over && !Ui.Over(new Rect(tx, by, width, bh))) Ctx.Get<ITooltips>()?.Text(names[i], tips[i] ??= Ctx.Get<IGameData>()?.Object(items[i])?.Xml?.Element("Description")?.Value ?? "Raises " + raises[i] + ".");
            if (action < 0) return;
            int took = stock.Take(i, action, needed[i]); if (took <= 0) return;
            room[i] = needed[i] - took > 0; // from the first stats each time, as there
            changed[i] = Time.realtimeSinceStartup; Write(i); Ctx.Send(new PotionStorageInteraction { Type = i, Action = action });
        }

        private static uint Mix(uint a, uint b, float t)
        {
            uint One(int shift) => (uint)Mathf.RoundToInt(Mathf.Lerp(a >> shift & 255, b >> shift & 255, t)) << shift; return One(16) | One(8) | One(0);
        }

        // edge, light rim, dark rim, upper and lower half, text; the colours of generic_green_button and generic_gray_button, lighter under the mouse, darker while pressed, flat when off
        private static readonly uint[][] looks =
        {
            new uint[] { 0x183607, 0x66C92A, 0x275C3F, 0x3C9A33, 0x357F31, 0xFFFFFF }, new uint[] { 0x1F1F1F, 0xA8A8A8, 0x4A4A4A, 0x757575, 0x666666, 0xFFFFFF },
            new uint[] { 0x2A6010, 0x9CF05A, 0x3A8A55, 0x4FB944, 0x459F40, 0xFFFFFF }, new uint[] { 0x303030, 0xE2E2E2, 0x6A6A6A, 0x979797, 0x868686, 0xFFFFFF },
            new uint[] { 0x122A05, 0x275C3F, 0x4FA324, 0x2F7A2A, 0x34862E, 0xE8E8E8 }, new uint[] { 0x161616, 0x3E3E3E, 0x8A8A8A, 0x565656, 0x606060, 0xE8E8E8 },
            new uint[] { 0x3C3A3A, 0x2A2828, 0x2A2828, 0x2A2828, 0x2A2828, 0x7C7C7C },
        };

        /// <summary>A diamond-ended button drawn as shapes. kind 0 green, 1 grey.</summary>
        private static bool Button(int kind, float x, float y, float w, float h, string label, float size, bool enabled)
        {
            bool click = Ui.Click(new Rect(x, y, w, h), out bool over, out bool down, enabled); var c = looks[!enabled ? 6 : down ? 4 + kind : over ? 2 + kind : kind]; float drop = down ? 1 : 0;
            if (Ui.Modern) { Ui.ButtonFace(new Rect(x, y, w, h), kind == 0 && label != "Sell" ? Ui.Face.Primary : Ui.Face.Quiet, over, down, enabled); Ui.Text(x, Ui.MiddleY(y + h / 2, size, true), label, size, enabled ? Ui.Ink : Ui.Faint, true, Ui.Soft, Align.Center, w); if (click) Ui.ClickSound(); return click; }
            Ui.Pointed(x, y, w, h, 0, c[0]); Ui.Pointed(x, y, w, h, 1.25f, c[1], 1); Ui.Pointed(x, y, w, h, 1.25f, c[2], 2); Ui.Pointed(x, y, w, h, 2.5f, c[3], 1); Ui.Pointed(x, y, w, h, 2.5f, c[4], 2);
            // capitals are 0.674 em high: their middle on the button's
            Ui.Text(x, y + h / 2 - 2 - size * (.75f - .337f) + drop, label, size, c[5], true, enabled ? Ui.Shadow : null, Align.Center, w);
            if (click) Ui.ClickSound(); return click;
        }
    }
}
