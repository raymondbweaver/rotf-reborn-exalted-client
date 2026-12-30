using System;
using System.IO;
using System.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// Development only, always together with "-app http://127.0.0.1:9" so that nothing reaches the live server: "-gallery page file.png [angle]" shows a made-up world with what the captures do not hold and saves a picture of it.
    /// Pages: crowd (300 walking players; logs what drawing costs), walls (every shape of connected and cave walls, double walls), models (every 3D model), looks (conditions, dyes, glows, bars, balloons).
    /// </summary>
    [GameSystem(995)]
    public sealed class WorldGallery : GameSystem
    {
        private string page, file; private float angle; private int id = 1000, startedAt; private bool on, shot; private World world; private IGameData data;

        public override void Start()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-gallery"); if (i < 0 || i + 2 >= a.Length) return;
            page = a[i + 1]; file = a[i + 2]; if (i + 3 < a.Length) float.TryParse(a[i + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out angle);
            on = true; data = Ctx.Get<IGameData>();
        }

        private Entity Put(ObjectDef d, float x, float y, params (byte stat, int value)[] stats)
        {
            if (d == null) return null;
            var e = new Entity { Id = id++, Type = d.Type, Def = d, X = x, Y = y, ServerX = x, ServerY = y };
            foreach (var (s, v) in stats) e.Set(new StatValue { Type = s, Int = v });
            world.Add(e); return e;
        }

        public override void Tick(int now, int dt)
        {
            if (!on) return;
            if (world == null) { if (now > 1500 && data.Ready) Build(now); return; }
            Ctx.Get<IWorldView>().CameraAngle = angle; Ctx.Screen = Screen.Game;
            if (page == "looks" && now - startedAt > 300 && balloons != null) { balloons(); balloons = null; }
            if (page == "crowd") Walk(now);
            if (!shot && now - startedAt > 1200) { ScreenCapture.CaptureScreenshot(file); shot = true; }
            if (now - startedAt > (page == "crowd" ? 9000 : 2500)) Application.Quit();
        }
        private Action balloons;

        private void Build(int now)
        {
            startedAt = now; world = new World(new MapInfo { Width = 60, Height = 60, Name = page == "looks" ? "Ocean Trench" : "Gallery", DisplayName = "", Music = "", Background = (sbyte)(page == "walls" ? 1 : 2) });
            UnityEngine.Object.FindAnyObjectByType<GameApp>().SetWorld(world);
            int grass = (data.Ground("Light Grass") ?? data.Grounds.First(g => g.BlendPriority > 0)).Type, water = (data.Ground("Shallow Water") ?? data.Grounds.First(g => g.Sink)).Type;
            for (int x = 16; x < 45; x++) for (int y = 16; y < 45; y++) world.SetTile(x, y, page == "looks" && x > 36 ? water : grass);
            world.PlayerId = id; Put(data.Classes[0], 30.5f, 30.5f, (StatType.Hp, 15), (StatType.MaxHp, 100), (StatType.Breath, 60), (StatType.NameChosen, 1));
            if (page == "walls") Walls(); else if (page == "models") Models(); else if (page == "crowd") Crowd(); else Looks(now);
        }

        private Entity[] crowd; private int logged, frames; private const int People = 300;
        private void Crowd()
        {
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; crowd = new Entity[People]; var c = data.Classes;
            for (int i = 0; i < People; i++)
            {
                crowd[i] = Put(c[i % c.Count], 30, 30, (StatType.Hp, 20 + i % 80), (StatType.MaxHp, 100), (StatType.NumStars, i % 70), (StatType.NameChosen, 1), (StatType.GlowColor, i % 5 == 0 ? 0xFF4000 : 0), (StatType.Tex1, i % 3 == 0 ? 0x01000000 | i * 5000 : 0), (StatType.Condition, i % 7 == 0 ? 8 | 32 : 0));
                crowd[i].Set(new StatValue { Type = StatType.Name, Text = "Player" + i });
            }
        }
        private void Walk(int now)
        {
            for (int i = 0; i < People; i++) { float t = now * 0.0007f + i, r = 1 + i % 12, x = 30.5f + Mathf.Cos(t) * r, y = 30.5f + Mathf.Sin(t) * r; var e = crowd[i]; e.MoveX = -Mathf.Sin(t) * 0.005f; e.MoveY = Mathf.Cos(t) * 0.005f; e.X = x; e.Y = y; }
            frames++; if (logged == 0) logged = now; if (now - logged < 2000) return;
            Debug.Log($"crowd: {frames * 1000.0 / (now - logged):F0} fps; {((WorldViewSystem)Ctx.Get<IWorldView>()).Stats}"); logged = now; frames = 0;
        }

        private static readonly int[] connects = { 0x02020202, 0x01020202, 0x01010202, 0x01020102, 0x01010201, 0x01010101 };
        private void Walls()
        {
            var fences = data.Objects.Where(o => o.Class == "ConnectedWall" && o.Texture?.Sheet != null).Take(2).ToList(); var caves = data.Objects.Where(o => o.Class == "CaveWall").Take(1).ToList(); int row = 0;
            foreach (var d in fences.Concat(caves))
            {
                for (int s = 0; s < 6; s++) for (int t = 0; t < 2; t++) { uint c = (uint)connects[s]; for (int k = 0; k < t; k++) c = c >> 8 | c << 24; Put(d, 20.5f + s * 3 + t * 1.5f, 24.5f + row * 1.75f, (StatType.Connect, (int)c)); }
                row++;
            }
            var wall = data.Objects.First(o => o.Class == "Wall" && o.Texture?.Sheet != null); var tall = data.Objects.Where(o => o.Class == "DoubleWall").Take(3).ToList();
            for (int i = 0; i < 4; i++) Put(wall, 22.5f + i, 34.5f); Put(wall, 22.5f, 35.5f); Put(data.Objects.FirstOrDefault(o => o.Class == "SpiderWeb"), 23.5f, 35.5f);
            for (int i = 0; i < tall.Count; i++) { Put(tall[i], 28.5f + 2 * i, 34.5f); Put(tall[i], 28.5f + 2 * i, 35.5f); }
            foreach (var d in data.Objects.Where(o => o.Class == "Stalagmite")) for (int i = 0; i < 3; i++) Put(d, 35 + i, 33.5f + row++ * 0.5f);
        }

        private void Models()
        {
            int i = 0;
            foreach (var g in data.Objects.Where(o => !string.IsNullOrEmpty(o.Model) && o.Class != "SpiderWeb").GroupBy(o => o.Model)) { Put(g.First(), 20.5f + i % 9 * 2.4f, 22.5f + i / 9 * 2.6f); i++; }
        }

        private void Looks(int now)
        {
            var c = data.Classes; int n = 0; float X() => 20.5f + n % 8 * 2.1f; float Y() => 23.5f + n / 8 * 2.4f;
            Entity P(string name, params (byte, int)[] s) { var e = Put(c[n % c.Count], X(), Y(), s.Concat(new (byte, int)[] { (StatType.MaxHp, 100), (StatType.NumStars, n * 5) }).ToArray()); e.Set(new StatValue { Type = StatType.Name, Text = name }); if (!e.Has(StatType.Hp)) e.Set(new StatValue { Type = StatType.Hp, Int = 100 - n * 5 }); n++; return e; }
            P("Plain"); P("Chosen", (StatType.NameChosen, 1)); P("Paused", (StatType.Condition, 1048576)); P("Stasis", (StatType.Condition, 2097152)); P("Invisible", (StatType.Condition, 4096)); P("Cursed", (StatType.Condition2, 64)); P("Hexed", (StatType.Condition, 134217728)); P("Petrified", (StatType.Condition2, 8));
            P("Glow", (StatType.GlowColor, 0xFF0000)); P("Blue glow", (StatType.GlowColor, 0x3060FF)); P("Dyed", (StatType.Tex1, 0x01FF0000), (StatType.Tex2, 0x010000FF)); P("Cloth", (StatType.Tex1, 0x04000002), (StatType.Tex2, 0x05000003)); P("Conditions", (StatType.Condition, 2 | 8 | 16 | 32 | 16384), (StatType.Condition2, 256 | 1024 | 131072)); P("Big", (StatType.Size, 200)); P("Small", (StatType.Size, 60)); P("Low", (StatType.Hp, 10));
            var flash = P("Self flash"); flash.Set(new StatValue { Type = StatType.Size, Int = 100 });
            var enemy = data.Objects.Where(o => o.IsEnemy && o.Texture != null && o.Texture.Animated && !o.NoMiniMap && !o.Invincible).Take(6).ToList();
            for (int i = 0; i < enemy.Count; i++) { var e = Put(enemy[i], X(), Y(), (StatType.Hp, 100 - i * 18), (StatType.MaxHp, 100), (StatType.GlowEnemyColor, i == 1 ? 0x00FF00 : 0)); if (i == 0) { e.FlashStart = now; e.FlashColor = 0xFF00FF; e.FlashPeriod = 400; e.FlashRepeats = 20; } n++; }
            for (int i = 0; i < 3; i++) { var e = Put(c[i], 38.5f + i * 1.5f, 30.5f, (StatType.Hp, 100), (StatType.MaxHp, 100), (StatType.SinkLevel, i * 24)); e.Set(new StatValue { Type = StatType.Name, Text = "Sunk " + i }); }
            var item = data.Objects.First(o => o.IsItem); var chest = data.Object("Vault Chest"); Put(chest, 25.5f, 33.5f, (StatType.Inventory0, item.Type), (StatType.Inventory3, item.Type));
            var sign = data.Objects.FirstOrDefault(o => o.Class == "Sign"); var board = Put(sign, 29.5f, 35.5f); board?.Set(new StatValue { Type = StatType.Name, Text = "A sign|of two lines" });
            var quest = Put(enemy[0], 30.5f, 5, (StatType.Hp, 70), (StatType.MaxHp, 100)); world.QuestId = quest.Id; var far = Put(c[3], 5, 20.5f, (StatType.Hp, 70), (StatType.MaxHp, 100)); far.Set(new StatValue { Type = StatType.Name, Text = "Far away" });
            balloons = () =>
            {
                void Say(int k, string to, string text) => Ctx.Packets.Raise(new Text { ObjectId = 1001 + k, Name = "x", BubbleTime = 5, Recipient = to, Message = text, CleanText = text });
                Say(8, "", "Hello there :)"); Say(10, "*Guild*", "A longer line that has to be broken into several lines :fire: of text"); Say(12, "*Party*", "Party"); Say(14, "Me", "psst"); Say(17, "", "Raaar!");
                var v = Ctx.Get<IWorldView>(); v.StatusText(world.Player, "-123 [456]", 0xFF0000, 2000, 0, true); v.StatusText(world.Player, "Slowed", 0xFF0000, 3000); v.QueueText(world.Player, "+100 Fame", 0xFF7F00, 3000);
            };
        }
    }
}
