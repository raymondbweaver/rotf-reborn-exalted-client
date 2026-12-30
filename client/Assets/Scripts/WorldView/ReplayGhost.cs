using System;
using System.Collections.Generic;
using System.IO;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// Development only, with "-replay" against tools/replay_server.py: "-ghost capture.frames conn" moves our character and camera as the recorded player did,
    /// tick by tick, so the picture can be laid beside the video. "-shots folder 60,61.5" saves a screenshot at those capture seconds and quits after the last.
    /// "-stats" logs frame times and the atlas every 5 s.
    /// </summary>
    [GameSystem(60)] // after movement (50), before the camera (100)
    public sealed class ReplayGhost : GameSystem
    {
        private struct Step { public double Time; public float X, Y; public int Angle; }
        private readonly Dictionary<int, Step> steps = new Dictionary<int, Step>(); private readonly Queue<double> shots = new Queue<double>();
        private string folder; private bool on, stats; private int tick = -1, tickAt, quitAt; private int frames, worst, since; private double sum;

        public override void Start()
        {
            var a = Environment.GetCommandLineArgs(); if (Array.IndexOf(a, "-replay") < 0) return;
            int i = Array.IndexOf(a, "-ghost"); if (i >= 0 && i + 2 < a.Length) Load(a[i + 1], int.Parse(a[i + 2]));
            i = Array.IndexOf(a, "-arm"); if (i >= 0 && i + 1 < a.Length) arm = Convert.ToInt32(a[i + 1], 16);
            i = Array.IndexOf(a, "-view"); Ctx.Get<IOptions>()?.Set("viewMode", Array.IndexOf(a, "-first") >= 0 ? 3 : i >= 0 && i + 1 < a.Length ? int.Parse(a[i + 1]) : 2);
            i = Array.IndexOf(a, "-use"); if (i >= 0 && i + 2 < a.Length) { tool = Convert.ToInt32(a[i + 1], 16); every = double.Parse(a[i + 2], System.Globalization.CultureInfo.InvariantCulture); }
            i = Array.IndexOf(a, "-ill"); if (i >= 0 && i + 1 < a.Length) ill = int.Parse(a[i + 1]);
            for (int k = 0; k + 2 < a.Length; k++) if (a[k] == "-set") Ctx.Get<IOptions>()?.Set(a[k + 1], float.Parse(a[k + 2], System.Globalization.CultureInfo.InvariantCulture));
            i = Array.IndexOf(a, "-shots"); if (i >= 0 && i + 2 < a.Length) { folder = a[i + 1]; Directory.CreateDirectory(folder); foreach (string s in a[i + 2].Split(',')) shots.Enqueue(double.Parse(s, System.Globalization.CultureInfo.InvariantCulture)); }
            stats = Array.IndexOf(a, "-stats") >= 0; if (stats) QualitySettings.vSyncCount = 0;
            if (on) Ctx.Packets.On<NewTick>(p => { tick = p.TickId; tickAt = Ctx.Now; });
        }
        public override void EnterWorld() => tick = -1;

        private void Load(string file, int conn)
        {
            using (var r = new BinaryReader(File.OpenRead(file)))
                while (r.BaseStream.Position < r.BaseStream.Length)
                {
                    int c = r.ReadInt32(); double t = r.ReadDouble(); char way = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32());
                    if (c != conn || way != 'C' || f[0] != (byte)PacketId.Move) continue;
                    var w = new WireReader(f, 1, f.Length - 1); int id = w.I32(); w.I32(); float x = w.F32(), y = w.F32(); int records = w.U16();
                    for (int i = 0; i < records; i++) { w.I32(); w.F32(); w.F32(); }
                    int batch = w.U16(); if (batch > 0) { steps[id] = new Step { Time = t, X = x, Y = y, Angle = -1 }; continue; }
                    w.U8(); steps[id] = new Step { Time = t, X = x, Y = y, Angle = w.U8() };
                }
            on = steps.Count > 0; Debug.Log("ghost: " + steps.Count + " steps");
        }

        public override void Tick(int now, int dt)
        {
            if (stats && Ctx.Screen == Screen.Game) Measure(now, dt);
            if (quitAt > 0 && now > quitAt) { Application.Quit(); return; }
            if (walk && Ctx.World.Player != null && Ctx.Screen == Screen.Game)
            {
                // "-walk": to the right and back through the real movement code, shooting straight up through the real weapon code; -shots counts from when we stood there
                if (enteredAt == 0) enteredAt = now; double since = (now - enteredAt) / 1000.0; (Ctx.Get<IMovement>() as Controls.MovementSystem)?.SetInput(0, since % 4 < 2 ? 1 : -1, 0); Ctx.Get<ICombat>()?.Shoot(-Mathf.PI / 2); Fire(now, Ctx.World.Player);
                if (shots.Count > 0 && since >= shots.Peek()) { ScreenCapture.CaptureScreenshot(Path.Combine(folder, "w" + shots.Dequeue().ToString("000.00", System.Globalization.CultureInfo.InvariantCulture) + ".png")); if (shots.Count == 0) quitAt = now + 1500; }
                return;
            }
            ClipRecorder.Here = Ctx.Screen == Screen.Game && Ctx.World.Player != null; if (act && ClipRecorder.Here) Act(now);
            var me = Ctx.World.Player; if (!on || me == null || !steps.TryGetValue(tick, out var a)) return;
            if (!steps.TryGetValue(tick + 1, out var b)) b = a;
            float part = Mathf.Clamp01((float)((now - tickAt) / Math.Max(1, (b.Time - a.Time) * 1000))); float ms = Mathf.Max(1, (float)(b.Time - a.Time) * 1000);
            me.X = Mathf.Lerp(a.X, b.X, part); me.Y = Mathf.Lerp(a.Y, b.Y, part); me.MoveX = (b.X - a.X) / ms; me.MoveY = (b.Y - a.Y) / ms;
            if (a.Angle >= 0) Ctx.Get<IWorldView>().CameraAngle = a.Angle * 2 * Mathf.PI / 256;
            double time = a.Time + part * (b.Time - a.Time); Fire(now, me); if (ill != 0) me.Set(new StatValue { Type = StatType.Condition, Int = ill });
            if (shots.Count > 0 && time >= shots.Peek())
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, "t" + shots.Dequeue().ToString("000.00", System.Globalization.CultureInfo.InvariantCulture) + ".png"));
                if (shots.Count == 0) quitAt = now + 1500;
            }
        }

        /// <summary>"-arm type": our character fires that weapon in every direction in turn, to look at its shots.</summary>
        private readonly bool walk = Array.IndexOf(Environment.GetCommandLineArgs(), "-walk") >= 0; private int enteredAt;
        private int arm, volley, fireAt, ill; // "-ill bits": our conditions, 128 blind, 512 drunk, 1048576 paused
        /// <summary>"-use type seconds": our character holds that ability item and uses it every so many seconds.</summary>
        private int tool; private double every = 1;
        /// <summary>"-act": everybody round us fights with his own weapon and uses his ability, in turns; who has nothing gets the best of his class.</summary>
        private readonly bool act = Array.IndexOf(Environment.GetCommandLineArgs(), "-act") >= 0; private readonly Dictionary<int, int> best = new Dictionary<int, int>(), strikeAt = new Dictionary<int, int>(); private int struck;
        private void Act(int now)
        {
            var combat = Ctx.Get<ICombat>() as Combat.CombatSystem; var data = Ctx.Get<IGameData>(); if (combat == null || data == null) return;
            if (best.Count == 0) foreach (var o in data.Objects) if (o.IsItem && o.Tier > 0 && (!best.TryGetValue(o.SlotType, out int b) || data.Object(b).Tier < o.Tier && o.Tier < 13)) best[o.SlotType] = o.Type;
            foreach (var e in Ctx.World.Entities.Values)
            {
                if (!e.IsPlayer || e == Ctx.World.Player || e.Def.SlotTypes == null) continue; for (int i = 0; i < 4 && i < e.Def.SlotTypes.Length; i++) if (e.Item(i) <= 0 && best.TryGetValue(e.Def.SlotTypes[i], out int item)) e.Set(new StatValue { Type = (byte)(StatType.Inventory0 + i), Int = item });
                if (!strikeAt.TryGetValue(e.Id, out int at)) strikeAt[e.Id] = at = now + e.Id % 900; if (now < at) continue; int turn = (now / 3000 + e.Id) % 4; strikeAt[e.Id] = now + (turn == 3 ? 1500 : 420);
                if (turn == 3) e.AbilityStart = now; else combat.Pretend(e, e.Item(0), (e.Id % 7) * 0.9f + now / 9000f, ++struck * 8 & 32767);
            }
        }
        private void Use(int now, Entity me) { if (tool == 0) return; me.Set(new StatValue { Type = StatType.Inventory0 + 1, Int = tool }); if (now - me.AbilityStart > every * 1000) me.AbilityStart = now; }
        private void Fire(int now, Entity me) { Use(now, me); if (arm != 0) me.Set(new StatValue { Type = StatType.Inventory0, Int = arm }); if (arm == 0 || now < fireAt) return; fireAt = now + 420; volley++; float to = World3D.FirstPerson.On ? Ctx.Get<IWorldView>().CameraAngle - Mathf.PI / 2 : volley * 0.9f; me.AttackAngle = to; me.AttackStart = now; me.AttackPeriod = 400; (Ctx.Get<ICombat>() as Combat.CombatSystem)?.Replayed(arm, volley * 16, to, me.X, me.Y); }

        private long garbage;
        private void Measure(int now, int dt)
        {
            frames++; sum += Time.unscaledDeltaTime * 1000; worst = Math.Max(worst, dt); if (since == 0) { since = now; garbage = GC.CollectionCount(0); }
            if (now - since < 5000) return;
            Debug.Log($"frames: {frames * 1000.0 / (now - since):F0} fps, mean {sum / frames:F2} ms, worst {worst} ms, collections {GC.CollectionCount(0) - garbage}; {(Ctx.Get<IWorldView>() as WorldViewSystem)?.Stats}");
            frames = worst = 0; sum = 0; since = now; garbage = GC.CollectionCount(0);
        }
    }
}
