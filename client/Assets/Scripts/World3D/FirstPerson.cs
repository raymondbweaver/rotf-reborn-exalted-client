using System;
using System.Collections.Generic;
using RotfReborn.Combat;
using RotfReborn.Hud;
using RotfReborn.Protocol;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Seeing through our character's eyes: a key turns it on and off, the mouse turns the head, a cross marks where shots go. Alt gives the mouse back
    /// for the panel. What one cannot see is told: an arc round the cross and a sound from that side for every enemy shot that is going to hit us from
    /// outside the view, the stronger the more it would take and the sooner it comes. The screen's edge turns red only where we were hurt.
    /// </summary>
    [GameSystem(40)] // after the keys, before movement and camera
    public sealed class FirstPerson : GameSystem
    {
        /// <summary>The cursor is caught: the mouse turns the head, and aiming goes by the cross.</summary>
        public static bool Looking { get; private set; }
        public static bool On { get; private set; }
        public static float Pitch { get; private set; }
        /// <summary>First person with the Modern interface's own slim display: the picture's middle is the window's, the side panel only visits.</summary>
        public static bool Slim => On && Ui.Modern;
        /// <summary>The slim display instead of the side panel: always in first person, from above with the option foldPanel.</summary>
        public static bool Folded => Ui.Modern && (On || GameApp.Context.Get<IOptions>()?.Get("foldPanel", false) == true);
        /// <summary>How much of the window's width the side panel takes from the view, stage units.</summary>
        public static float PanelRoom => Folded ? 0 : StageUi.PanelWidth;
        public const float Fov = 62 * Mathf.Deg2Rad;
        private const int Sectors = 32; private readonly float[] danger = new float[Sectors]; private AudioSource speaker; private AudioClip hiss; private int hissAt, shownAt;
        private IOptions options; private IInput input; private IWorldView view; private CombatSystem combat;

        public override void Start() { options = Ctx.Get<IOptions>(); input = Ctx.Get<IInput>(); view = Ctx.Get<IWorldView>(); combat = Ctx.Get<ICombat>() as CombatSystem; }
        public override void LeaveWorld() => Release();
        public override void Quit() => Release();
        private static void Release() { if (Looking) { Looking = false; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }

        public override void Tick(int now, int dt)
        {
            if (options == null || view == null) return; int mode = options.Get("viewMode", 2);
            if (input != null && Ctx.Screen == Screen.Game)
            {
                if (input.Pressed("firstPersonKey")) options.Set("viewMode", mode == 3 ? before : 3); else if (input.Pressed("viewKey")) options.Set("viewMode", (mode + 1) % 4);
                mode = options.Get("viewMode", 2);
            }
            if (mode != applied) Apply(mode, now);
            var me = Ctx.World?.Player; On = options.Get("firstPerson", false) && options.Get("worldLook", 0f) == 0 && me != null && !me.Dead && Ctx.Screen == Screen.Game;
            bool look = On && Application.isFocused && !options.OptionsOpen && !(input.Captured || !input.PlayerEnabled || !input.HotKeysEnabled) && !UnityEngine.Input.GetKey(KeyCode.LeftAlt) && !HudSystem.BagOpen;
            if (look != Looking) { Looking = look; Cursor.lockState = look ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !look; }
            else if (Looking)
            {
                Vector3 d = UnityEngine.Input.mousePositionDelta; float k = 0.0022f * options.Get("lookSpeed", 1f); if (Mathf.Abs(d.x) + Mathf.Abs(d.y) < 600) { view.CameraAngle += d.x * k; Pitch = Mathf.Clamp(Pitch - d.y * k, -0.75f, 1.05f); }
            }
            Watch(me, now, dt);
        }

        // ---- the four ways to see the game (option View)

        /// <summary>0 as the game always looked, 1 flat with real magic, 2 in 3D from above, 3 through our own eyes.</summary>
        private int applied = -1, before = 2, namedAt; private static readonly string[] names = { "Normal view", "Magic view", "3D view", "First person" };
        private void Apply(int mode, int now)
        {
            if (applied >= 0) { namedAt = now; if (mode == 3) before = applied; } applied = mode;
            options.Set("worldLook", mode >= 2 ? 0f : 1f); options.Set("magicShots", mode >= 1 ? 0f : 1f); options.Set("firstPerson", mode == 3); if (mode == 3) { Pitch = 0.12f; shownAt = now; }
        }

        // ---- shots from where we do not look

        private void Watch(Entity me, int now, int dt)
        {
            for (int i = 0; i < Sectors; i++) { danger[i] = Mathf.Max(0, danger[i] - dt / 260f); } Wounds(me, dt); if (!On || combat?.Flying == null) return; int defense = me.Int(StatType.Defense); float most = Mathf.Max(1, me.MaxHp), left = Mathf.Max(1, combat.HpLeft(me));
            float seen = Slim ? 0.96f * Mathf.Atan(Mathf.Tan(Fov / 2) * StageUi.Width / StageUi.Height) : 0.72f, c = Mathf.Cos(view.CameraAngle), s = Mathf.Sin(view.CameraAngle), loudest = 0, side = 0;
            foreach (var shot in combat.Flying)
            {
                if (!shot.HitsPlayers) continue; double dx = shot.X - me.X, dy = shot.Y - me.Y; if (dx * dx + dy * dy > 170) continue;
                float ahead = (float)(dx * s - dy * c), right = (float)(dx * c + dy * s), at = Mathf.Atan2(right, ahead); if (Mathf.Abs(at) < seen && ahead > 0.4f) continue; // in view
                int age = now - shot.StartTime; float worst = 0;
                for (int t = 40; t <= 1100; t += 60)
                {
                    if (age + t > shot.Props.Lifetime) break; shot.Props.PositionAt(age + t, shot.StartX, shot.StartY, shot.Angle, shot.BulletId, shot.SpeedMul, out double x, out double y);
                    double miss = Math.Max(Math.Abs(x - me.X - me.MoveX * t), Math.Abs(y - me.Y - me.MoveY * t)); if (miss > 0.95) continue; float near = (miss < 0.6 ? 1 : 0.45f) * (1.05f - t / 1500f); if (near > worst) worst = near;
                }
                if (worst <= 0) continue; int sector = (int)Mathf.Repeat(at / (2 * Mathf.PI) * Sectors + 0.5f, Sectors);
                // what it would take: a tenth of our health is a warning, a third of it an alarm
                float hit = CombatMath.DamageWithDefense(shot.Damage > 0 ? shot.Damage : shot.Props.MaxDamage, defense, shot.Props.ArmorPiercing, me.Conditions), share = Mathf.Max(hit / most, 0.6f * hit / left), grave = Mathf.Clamp(0.34f + 2.2f * share, 0.34f, 1); danger[sector] = Mathf.Max(danger[sector], worst * grave); if (worst * (0.55f + 0.45f * grave) > loudest) { loudest = worst * (0.55f + 0.45f * grave); side = Mathf.Sin(at); }
            }
            if (loudest > 0.34f && now - hissAt > 330) { hissAt = now; Hiss(loudest, side); }
        }

        private void Hiss(float how, float side)
        {
            float volume = options.Get("playSFX", true) ? options.Get("SFXVolume", 1f) : 0; if (volume <= 0) return;
            if (speaker == null)
            {
                var go = new GameObject("Warning"); UnityEngine.Object.DontDestroyOnLoad(go); speaker = go.AddComponent<AudioSource>(); speaker.spatialBlend = 0; const int rate = 22050; var wave = new float[rate / 5]; var r = new System.Random(3); float low = 0;
                for (int i = 0; i < wave.Length; i++) { float t = i / (float)wave.Length; low += ((float)r.NextDouble() * 2 - 1 - low) * Mathf.Lerp(0.12f, 0.55f, t); wave[i] = (low * 0.8f + 0.25f * Mathf.Sin(i * Mathf.Lerp(0.09f, 0.16f, t))) * Mathf.Sin(t * Mathf.PI) * 0.6f; }
                hiss = AudioClip.Create("Warning", wave.Length, 1, rate, false); hiss.SetData(wave, 0);
            }
            speaker.panStereo = side * 0.9f; speaker.PlayOneShot(hiss, volume * how * 0.55f);
        }

        // ---- on the screen

        public override void DrawUi()
        {
            if (Event.current.type != EventType.Repaint) return; if (namedAt > 0 && Ctx.Now - namedAt < 1800 && Ctx.Screen == Screen.Game) Ui.Text(Middle.x - 200, Middle.y - 170, names[Mathf.Clamp(applied, 0, 3)], 24, 0xFFFFFF, true, Ui.Shadow, Align.Center, 400);
            if (Ctx.Screen == Screen.Game) DrawBlows(); if (!On) return; var m = Middle; Ui.Cross(m.x, m.y, Looking ? 0.92f : 0.30f);
            for (int i = 0; i < Sectors; i++)
            {
                float d = danger[i], l = danger[(i + Sectors - 1) % Sectors], r = danger[(i + 1) % Sectors]; if (d <= 0.03f || d < l || d <= r) continue; /* the strongest of its neighbours speaks for them */ float turn = (i + 0.7f * (r - l) / (d + l + r)) * 2 * Mathf.PI / Sectors, back = Mathf.Clamp01(-Mathf.Cos(turn) * 1.6f - 0.2f), k = Mathf.Clamp01(d); // back: it comes from behind, where nothing else tells of it
                Ui.Arc(m.x, m.y, 122 - 10 * k, turn, 0.20f + 0.10f * k + 0.08f * back, 2.6f + 3.0f * k + 1.6f * back, 3 + 3 * k + 3 * back, new Color(1, Mathf.Lerp(0.80f, 0.15f, k), Mathf.Lerp(0.34f, 0.07f, k)), Mathf.Clamp01(0.52f + 0.60f * k + 0.25f * back) * Mathf.Clamp01(d * 6)); if (back > 0.4f) Ui.Arc(m.x, m.y, 134 - 10 * k, turn, 0.10f + 0.07f * k, 2.2f + 2 * k, 3 + 3 * k, new Color(1, 0.32f, 0.10f), 0.55f * back * Mathf.Clamp01(0.4f + k));
            }
            if (combat != null && Ctx.Now - combat.StruckAt < 260) Ui.Struck(m.x, m.y, 1 - (Ctx.Now - combat.StruckAt) / 260f, combat.StruckDead); // ours hit
            if (Ctx.Now - shownAt < 5000 && shownAt > 0) Ui.Text(m.x - 200, Slim ? 26 : m.y + 120, "First person: hold Alt for the mouse, " + options.KeyName("firstPersonKey") + " to go back", 15, 0xFFFFFF, true, Ui.Shadow, Align.Center, 400);
        }

        // ---- what we lost: a red arc toward where the blow came from, round the cross or, from above, round our figure, and the edges on that side, both as strong as the blow
        private struct Blow { public float Way, Share; public int At; }
        private int health = -1, woundSeen; private Vector4 wound; /* left, right, top, bottom */ private readonly Blow[] blows = new Blow[4]; private int blow; private bool Marks => Ui.Modern && (On || options.Get("worldLook", 0f) == 0);
        /// <summary>A way on the map as an angle on the screen: 0 ahead (up), clockwise.</summary>
        private float OnScreen(float way) { float c = Mathf.Cos(view.CameraAngle), s = Mathf.Sin(view.CameraAngle), dx = Mathf.Cos(way), dy = Mathf.Sin(way); return Mathf.Atan2(dx * c + dy * s, dx * s - dy * c); }
        private void Wounds(Entity me, int dt)
        {
            wound = Vector4.MoveTowards(wound, Vector4.zero, dt / 650f * Mathf.Max(0.35f, wound.magnitude)); if (combat == null || me == null || Ctx.Screen != Screen.Game || !(On || Marks)) { health = -1; return; } int hp = combat.HpLeft(me), lost = health < 0 ? 0 : health - hp; health = hp; if (lost <= 0) return;
            float share = lost / Mathf.Max(1f, me.MaxHp); if (share < 0.008f) return; float how = Mathf.Clamp(0.26f + 2.6f * share, 0.26f, 1); var w = Vector4.one * 0.5f; bool told = combat.WoundAt != woundSeen && Ctx.Now - combat.WoundAt < 400; // else lava, a blast, poison: from everywhere
            if (told) { woundSeen = combat.WoundAt; float t = OnScreen(combat.WoundFrom), s = Mathf.Sin(t), c = Mathf.Cos(t); w = new Vector4(Mathf.Max(0.10f, -s), Mathf.Max(0.10f, s), Mathf.Max(0.10f, c * 0.8f), Mathf.Max(0.10f, -c)); blows[blow = (blow + 1) % blows.Length] = new Blow { Way = combat.WoundFrom, Share = share, At = Ctx.Now }; } wound = Vector4.Max(wound, w * how);
        }
        private void DrawBlows()
        {
            if (!Marks || view == null) return; Vector2 m = On ? Middle : view.PlayerStage - new Vector2(0, 16); foreach (var b in blows)
            {
                if (b.At == 0) continue; float age = (Ctx.Now - b.At) / 1000f; if (age < 0 || age > 1.1f) continue; float k = Mathf.Clamp01(b.Share * 4), a = Mathf.Clamp01((1.1f - age) * 1.6f), kick = Mathf.Exp(-age * 16), r = On ? 78 - 8 * kick : 44 - 6 * kick; Ui.Arc(m.x, m.y, r, OnScreen(b.Way), (On ? 0.34f : 0.42f) + 0.16f * k, (On ? 5 : 3.4f) + 5 * k + 3 * kick, 2 + 3 * k, new Color(1, 0.10f + 0.5f * kick, 0.07f + 0.35f * kick), a);
            }
            if (wound.x + wound.y + wound.z + wound.w > 0.02f) Ui.Edges(On ? wound : wound * 0.55f, On ? 185 : 130, new Color(0.80f, 0.03f, 0.02f));
        }
        /// <summary>Where the cross is on the stage: the middle of the view.</summary>
        public static Vector2 Middle => new Vector2((StageUi.Width - PanelRoom) / 2, StageUi.Height * 13 / 24);
    }
}
