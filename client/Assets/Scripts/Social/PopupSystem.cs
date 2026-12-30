using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>The pictures PopupNotification flashes over the world (LootPopupNotification) and the arena's wave display (ArenaMenu, ArenaWaveCountdown).</summary>
    [GameSystem(540)]
    public sealed class PopupSystem : GameSystem
    {
        // ---- popups
        private const int FadeTime = 400, FadeAt = 1000, PopupEnd = 2000, ScareFade = 200;
        private sealed class Popup { public string Name; public Texture2D Picture; public int Start; public bool Scare, Flicker; }
        /// <summary>The loot popups replace each other; the passives' (curse, angel's touch...) lie on top of one another.</summary>
        private Popup loot; private readonly System.Collections.Generic.List<Popup> passives = new System.Collections.Generic.List<Popup>();
        private Texture2D negative;

        protected override void Init()
        {
            Ctx.Packets.On<PopupNotification>(OnPopup);
            Ctx.Packets.On<ImminentArenaWave>(OnWave);
        }

        private void OnPopup(PopupNotification p)
        {
            string name = p.Name.ToUpperInvariant();
            switch (name)
            {
                case "LEGENDARY": loot = Make(name, "LegendaryPopup"); break;
                case "PRIMAL": loot = Make(name, "PrimalPopup"); break;
                case "JUMPSCARE": loot = Make(name, "TrollEmbed"); loot.Scare = loot.Flicker = true; Ctx.Get<IAudio>()?.Sfx("Jumpscare", 5.4f); break;
                case "LOBSTER": loot = Make(name, "Troll2Embed"); loot.Scare = true; Ctx.Get<IAudio>()?.Sfx("Lobster", 2); break;
                case "PHYSICALBARRIER": passives.Add(Make(name, "PhysicalBarrierPopup")); break;
                case "CURSE": passives.Add(Make(name, "CursePopup")); break;
                case "THROWBACK": passives.Add(Make(name, "ThrowbackPopup")); break;
                case "ANGELSTOUCH": passives.Add(Make(name, "AngelsTouchPopup")); break;
                case "LASTHOPE": passives.Add(Make(name, "LastHopePopup")); break;
            }
        }
        private Popup Make(string name, string picture) => new Popup { Name = name, Start = Ctx.Now, Picture = Ctx.Get<ISprites>()?.Picture(picture) };

        private void DrawPopup(Popup p)
        {
            if (Ui.Modern && !p.Scare) { Banner(p); return; }
            if (p.Picture == null) return;
            int t = Ctx.Now - p.Start; float alpha = 1, scale = Ctx.Get<IOptions>()?.Get("popupScale", 1f) ?? 1;
            // Over the middle of the world. The AIR client stretches them with its stage; here they keep their shape.
            var r = new Rect(Mathf.Max(0, Ui.PanelX / 2 - p.Picture.width * scale / 2), 10, p.Picture.width * scale, p.Picture.height * scale);
            var picture = p.Picture;
            if (p.Scare)
            {
                r = new Rect(0, 0, Mathf.Max(StageUi.Width, StageUi.Height * 950 / 600), StageUi.Height);
                if (p.Flicker && t < 100 * 40 && t / 40 % 2 == 0) picture = Negative(p.Picture);
                if (!p.Flicker) alpha = 1 - Mathf.Clamp01((t - 5000) / (float)ScareFade);
            }
            else alpha = t < FadeAt ? Mathf.Clamp01(t / (float)FadeTime) : 1 - Mathf.Clamp01((t - FadeAt) / (float)FadeTime);
            Color old = GUI.color; GUI.color = new Color(1, 1, 1, alpha); Ui.Tex(r, picture); GUI.color = old;
        }

        // the Modern look writes the word itself: it opens from the middle, shines, and goes as the picture does
        private static (string word, string below, uint color) Words(string name)
        {
            switch (name)
            {
                case "LEGENDARY": return ("Legendary", "loot has dropped", 0xFF4F9A); case "PRIMAL": return ("Primal", "loot has dropped", 0xFF4A3D); case "PHYSICALBARRIER": return ("Physical Barrier", null, 0x8FC4FF); case "CURSE": return ("Curse", null, 0xB680FF);
                case "THROWBACK": return ("Throwback", null, 0xFFC46B); case "ANGELSTOUCH": return ("Angel's Touch", null, 0xFFF0B8); case "LASTHOPE": return ("Last Hope", null, 0xFF8A70); default: return (name, null, Ui.AccentLight);
            }
        }
        private void Banner(Popup p)
        {
            int t = Ctx.Now - p.Start; float scale = Ctx.Get<IOptions>()?.Get("popupScale", 1f) ?? 1, alpha = t < FadeAt ? Mathf.Clamp01(t / 250f) : 1 - Mathf.Clamp01((t - FadeAt) / (float)FadeTime), open = 1 - Mathf.Pow(1 - Mathf.Clamp01(t / 420f), 3); if (alpha <= 0) return;
            var (word, below, color) = Words(p.Name); int row = p == loot ? 0 : 1 + passives.IndexOf(p); float size = below != null ? 40 : 28, wide = Ui.CapsWidth(word, size, .2f); Color old = GUI.color; GUI.color = new Color(1, 1, 1, alpha);
            using (Ui.At(Ui.PanelX / 2, 58 + (row == 0 ? 0 : 62 + (row - 1) * 44), scale))
            {
                var core = new Rect(-wide / 2 * open, 14, wide * open, size * .5f); Ui.Glow(core, 10, 60, 0x05060A, .85f, true); Ui.Glow(core, 10, 46, color, .55f, true); Ui.Hair(-wide * .75f * open, 2, wide * 1.5f * open, .9f); Ui.Hair(-wide * .75f * open, 14 + size * 1.15f, wide * 1.5f * open, .9f);
                Ui.Caps(-400, 4, word, size, Pale(color), Align.Center, 800, .2f + .10f * (1 - open)); if (below != null) Ui.Caps(-400, 16 + size * 1.2f, below, 13, Ui.Ink, Align.Center, 800, .3f);
            }
            GUI.color = old;
        }
        /// <summary>That colour, paler, for letters on its own glow.</summary>
        private static uint Pale(uint c) { uint One(int s) => (uint)((c >> s & 255) * .45f + 255 * .55f) << s; return One(16) | One(8) | One(0); }

        private bool Over(Popup p) => Ctx.Now - p.Start >= (p.Flicker ? 2000 : p.Scare ? 7000 : PopupEnd);

        private Texture2D Negative(Texture2D of)
        {
            if (negative != null) return negative;
            // the picture's own copy may not be readable, so go through the graphics card
            var target = RenderTexture.GetTemporary(of.width, of.height, 0); var active = RenderTexture.active;
            Graphics.Blit(of, target); RenderTexture.active = target;
            negative = new Texture2D(of.width, of.height, TextureFormat.RGBA32, false); negative.ReadPixels(new Rect(0, 0, of.width, of.height), 0, 0);
            RenderTexture.active = active; RenderTexture.ReleaseTemporary(target);
            var c = negative.GetPixels32(); for (int i = 0; i < c.Length; i++) c[i] = new Color32((byte)(255 - c[i].r), (byte)(255 - c[i].g), (byte)(255 - c[i].b), c[i].a);
            negative.SetPixels32(c); negative.Apply(); return negative;
        }

        // ---- arena
        private const int WaveSteps = 5, WaveStartTime = 1500; private const uint CountColor = 0xCCCCCC, WaveColor = 0xFCBDB9;
        private static readonly Fx Drop = Fx.Shadow(0, 0, 0, 1, 8), DropStrong = Fx.Shadow(0, 0, 0, 1, 8, 2);
        private int wave, waveAt = -1, clockStart = -1, shownWave;

        private void OnWave(ImminentArenaWave p)
        {
            wave = p.Wave; if (clockStart < 0 && p.CurrentState == 1) clockStart = Ctx.Now;
            if (p.Wave > 0) { waveAt = Ctx.Now; shownWave = p.Wave; }
        }

        private void DrawArena()
        {
            Ui.Text(10 - 11, 10 - 12, "Wave " + wave, 24, Draw.White, true, Drop);
            int seconds = clockStart < 0 ? 0 : (Ctx.Now - clockStart) / 1000; string time = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
            float stageWidth = StageUi.Width, stageHeight = StageUi.Height;
            Ui.Text(10 + stageWidth / 2 - 100 - Ui.Metrics(time, 24, true).x / 2, 10 - 12, time, 24, Draw.White, true, Drop);
            if (waveAt < 0) return;
            int t = Ctx.Now - waveAt; float x = 10 + stageWidth / 2 - 100, y = 10 + stageHeight / 2 - 250;
            if (t < WaveSteps * 1000)
            {
                Centred(x, y, "Next Wave", 20, CountColor); Centred(x, y + Ui.Metrics("Next Wave", 20, true).y, (WaveSteps - t / 1000).ToString(), 42, CountColor);
            }
            else if (t < WaveSteps * 1000 + WaveStartTime)
            {
                var clock = Ctx.Get<ISprites>()?.Picture("ImminentWaveCountdownClock_WaveAsset"); float h = 0;
                if (clock != null) { h = clock.height; Ui.Tex(new Rect(x - clock.width / 2f, y, clock.width, h), clock); }
                float word = Ui.Metrics("Wave", 18, true).y, top = h / 2 - word / 2 - 15;
                Centred(x, y + top, "Wave", 18, WaveColor); Centred(x, y + top + word - 5, shownWave.ToString(), 40, WaveColor); Centred(x, y + h - 5, "Start", 32, Draw.Grey);
            }
            else waveAt = -1;
        }
        private static void Centred(float x, float y, string text, int size, uint color) => Ui.Text(x - Ui.Metrics(text, size, true).x / 2, y, text, size, color, true, DropStrong);

        public override void LeaveWorld() { loot = null; passives.Clear(); wave = 0; waveAt = clockStart = -1; }

        public override void DrawUi()
        {
            if (Ctx.Screen != Screen.Game || !Ui.Repaint) return;
            if (Ctx.World.Info.Name == "Arena") DrawArena();
            if (loot != null) { if (Over(loot)) loot = null; else DrawPopup(loot); }
            for (int i = 0; i < passives.Count; i++) { if (Over(passives[i])) passives.RemoveAt(i--); else DrawPopup(passives[i]); }
        }
    }
}
