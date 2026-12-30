using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>
    /// "-tour folder part", with -offline only: walks through a part of the screens against tools/replay_server.py --http and leaves a numbered
    /// picture of each, for laying beside the video. Parts: account, menus, world, death (needs a connection that ends in one). They can run side by side.
    /// </summary>
    [GameSystem(995)]
    public sealed class ScreensTour : GameSystem
    {
        private readonly List<(string name, int wait, Action act)> steps = new List<(string, int, Action)>(); private int step, at = -1; private string folder, part; private bool shot;

        private static string Arg(string name) => Environment.GetCommandLineArgs().SkipWhile(a => a != name).Skip(1).FirstOrDefault();

        public override void Start()
        {
            if (Arg("-tour") == null || Arg("-offline") == null) return;
            folder = Arg("-tour"); part = Environment.GetCommandLineArgs().SkipWhile(a => a != "-tour").Skip(2).FirstOrDefault(); Directory.CreateDirectory(folder);
            var s = ScreensSystem.Instance; var d = Ctx.Get<IDialogs>() as Dialogs;
            void Add(string name, Action act, int wait = 450) => steps.Add((name, wait, act));
            if (part == "account") { Add("title-guest", () => { }); Add("login", () => d.Show(new LoginFrame())); Add("register", () => d.Show(new RegisterFrame())); Add("forgot", () => d.Show(new ForgotFrame())); }
            Add("signed-in", () => { d.Show(null); s.Account.Login("offline@example.com", "offline", false, e => { if (e != null) Debug.LogError("tour: " + e); }); }, 1200);
            switch (part)
            {
                case "account":
                    Add("account", () => d.Show(new AccountFrame())); Add("password", () => d.Show(new PasswordFrame())); Add("discord", () => d.Show(new DiscordFrame())); Add("discord-code", () => d.Show(new DiscordCodeFrame())); Add("name", () => d.Show(new NameFrame()));
                    Add("logged-out", () => { d.Show(null); s.Session.Logout(); }, 1200);
                    break;
                case "menus":
                    Add("servers", () => s.Flow.Servers()); Add("legends", () => s.Flow.Legends(), 1000); Add("legend-fame", () => s.Flow.ShowFame(1, int.TryParse(Arg("-famechar"), out int id) ? id : -1), 1000); Add("characters", () => s.Flow.Characters());
                    Add("ask-delete", () => d.Ask("Verify Deletion", "Are you really sure you want to delete Tester the Wizard?", "Delete", "Cancel", () => { })); Add("progress", () => { d.Forget(); d.Progress("Deleting Character..."); }); Add("overview", () => { d.Progress(null); d.Show(new FameOverview(s, s.Model.Chars[0])); });
                    Add("classes", () => { d.Show(null); s.Flow.Classes(); }); Add("skins", () => { s.Classes.Select(s.Classes.Classes[0].Type, 0); s.Flow.ClassChosen(); }); Add("classes-again", () => s.Flow.BackFromClasses()); Add("characters-again", () => s.Flow.BackFromClasses());
                    break;
                default:
                    Add("characters", () => s.Flow.Characters()); Add("connecting", () => s.Play(s.Model.Chars[0]), 40); Add("map-loading", () => { }, 200); Add("world", () => { }, 2500);
                    if (part == "death") { Add("dying", () => { }, 1); Add("death-fade", () => { }, 900); Add("death-counting", () => { }, 2600); Add("death-done", () => { }, 5500); Add("death-legends", () => s.Flow.FameClosed(), 1000); Add("after-legends", () => s.Flow.LegendsClosed(), 1500); }
                    else { Add("world-overview", () => d.FameOverview()); Add("back", () => { d.Show(null); s.Session.LeaveGame(); }, 1500); }
                    break;
            }
        }

        public override void Tick(int now, int dt)
        {
            if (folder == null || Ctx.Screen == Screen.Loading) return;
            if (step >= steps.Count) { if (now > at + 600) Application.Quit(); return; }
            var s = steps[step];
            if (at < 0) { if (s.name == "dying" && Ctx.Screen != Screen.Death) return; s.act(); at = now; shot = false; return; }
            if (now - at < s.wait) return;
            if (!shot) { ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"{part}-{step:00}-{s.name}.png")); Debug.Log($"tour: {s.name} on {Ctx.Screen}"); shot = true; return; }
            step++; at = step >= steps.Count ? now : -1;
        }
    }
}
