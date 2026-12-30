using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>Makes every [GameSystem] and runs them. The project needs no hand-built scene.</summary>
    public sealed class GameApp : MonoBehaviour
    {
        private readonly List<GameSystem> systems = new List<GameSystem>();
        public static GameContext Context { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (FindAnyObjectByType<GameApp>() != null) return;
            var go = new GameObject("RotfReborn"); DontDestroyOnLoad(go); go.AddComponent<GameApp>();
        }

        private void Awake()
        {
            Application.runInBackground = true;
            Context = new GameContext();
            var types = typeof(GameApp).Assembly.GetTypes()
                .Select(t => (type: t, at: (GameSystemAttribute)Attribute.GetCustomAttribute(t, typeof(GameSystemAttribute))))
                .Where(t => t.at != null).OrderBy(t => t.at.Order).ThenBy(t => t.type.FullName, StringComparer.Ordinal);
            foreach (var (type, _) in types) Guard(type.Name, () => { var s = (GameSystem)Activator.CreateInstance(type); s.Attach(Context); systems.Add(s); });
            foreach (var s in systems) Guard(s.GetType().Name, s.Start);
        }

        /// <summary>The session part calls these around a change of world.</summary>
        internal void SetWorld(World w)
        {
            foreach (var s in systems) Guard(s.GetType().Name, s.LeaveWorld);
            if (w == null) return;
            Context.World = w;
            Slow.Start(); foreach (var s in systems) { Guard(s.GetType().Name, s.EnterWorld); if (Slow.On) Slow.Part("enter " + s.GetType().Name); }
        }

        private void Update()
        {
            int now = (int)(Time.realtimeSinceStartupAsDouble * 1000), dt = Math.Max(0, now - Context.Now);
            Context.Now = now;
            Slow.Frame(); if (Context.Screen != Screen.Game && !Compile.Done) Compile.Step(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-compile") >= 0 ? 1e9 : 3); Slow.Start(); foreach (var s in systems) { Guard(s, now, dt); if (Slow.On) Slow.Part(s.GetType().Name); }
        }

        private void OnGUI()
        {
            Hud.UiStats.Begin(); StageUi.Begin();
            foreach (var s in systems)
            {
                try { s.DrawUi(); }
                catch (ExitGUIException) { throw; }
                catch (Exception e) { Debug.LogException(e); }
            }
            if (Event.current.type == EventType.Repaint) Hud.UiBatch.Flush();
            StageUi.End(); Hud.UiStats.End();
        }

        private void OnApplicationQuit() { foreach (var s in systems) Guard(s.GetType().Name, s.Quit); }

        private static void Guard(GameSystem s, int now, int dt) { try { s.Tick(now, dt); } catch (Exception e) { Debug.LogException(e); } }
        private static void Guard(string who, Action a) { try { a(); } catch (Exception e) { Debug.LogError(who + ": " + e); } }
    }
}
