using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace RotfReborn.Session
{
    /// <summary>
    /// WebAccount, its login, register and character list tasks, and the AIR client's startup sequence (language, /app/init, the remembered
    /// login, /char/list, title screen). Requests run on worker threads; every result is handled in Tick, on the main thread.
    /// </summary>
    [GameSystem(15)]
    public sealed class AccountSystem : GameSystem, IAccount
    {
        private const int RetryMs = 1000;
        private static readonly Stopwatch Clock = Stopwatch.StartNew();
        private readonly ConcurrentQueue<Action> results = new ConcurrentQueue<Action>();
        private Dictionary<string, string> strings = new Dictionary<string, string>();
        private string userId = "", password, storePath;
        private bool stale = true;
        private Action<string> listDone; private int listRun, listRetryAt = -1; private bool listBusy;

        internal LaunchOptions Options { get; private set; }
        internal ServerModel ServerModel { get; } = new ServerModel();

        public bool LoggedIn => !string.IsNullOrEmpty(password);
        public string Email => LoggedIn ? userId : "";
        public string Name => (string)CharList?.Element("Account")?.Element("Name") ?? "";
        public XElement CharList { get; private set; }
        public XElement AppInit { get; private set; }
        public string LoadingText { get; private set; } = "";
        public string BaseUrl => Options.BaseUrl;
        public string Text(string key) => key != null && strings.TryGetValue(key, out string s) ? s : key;
        public event Action Changed;

        /// <summary>A guest has a made-up id, as WebAccount.getUserId with GUID.create().</summary>
        internal string UserId => userId.Length > 0 ? userId : userId = NewGuid();
        internal string Password => password ?? "";

        protected override void Init()
        {
            Options = LaunchOptions.Parse(Environment.GetCommandLineArgs());
            // The real login never goes to a test server.
            storePath = Path.Combine(Application.persistentDataPath, Options.Local ? "login-offline.dat" : "login.dat");
            Ctx.Provide<IAccount>(this);
        }

        // ---- startup: StartupSequence, in the order of its priorities (news belongs to the screens part) ----

        public override void Start()
        {
            if (Options.Replay) return;
            LoadingText = "Loading...";
            Request("/app/getLanguageStrings", new Dictionary<string, string> { ["languageType"] = "en" }, 3, false, (ok, body) =>
            {
                if (ok) strings = LanguageStrings.Parse(body);
                else Ctx.Get<IDialogs>()?.Message("Error", "Unable to load language [en]");
                LoadAppInit();
            });
        }

        private void LoadAppInit() => Request("/app/init", null, 2, false, (ok, body) =>
        {
            AppInit = ok ? Parse(body) : null;
            if (AppInit != null) { LoadAccount(); return; }
            // The AIR client stops here for good. Trying again costs nothing.
            LoadingText = "Load error, retrying"; After(RetryMs, LoadAppInit);
        });

        /// <summary>WebLoadAccountTask: a remembered login that no longer works is not an error, it just leaves a guest.</summary>
        private void LoadAccount()
        {
            Action<string> list = _ => Refresh(__ => { if (Ctx.Screen == Screen.Loading) Ctx.Screen = Screen.Title; });
            if (LoginStore.TryLoad(storePath, out string mail, out string pass)) Verify(mail, pass, list);
            else list(null);
        }

        // ---- IAccount ----

        public void Login(string email, string pass, bool remember, Action<string> done) => Verify(email, pass, error =>
        {
            if (error == null)
            {
                Remember(remember);
                stale = true; ShowScreen(MenuScreen());
            }
            done?.Invoke(error);
        });

        private void Verify(string email, string pass, Action<string> done) =>
            Request("/account/verify", new Dictionary<string, string> { ["guid"] = email, ["password"] = pass }, 0, false, (ok, body) =>
            {
                if (ok) SetUser(email, pass);
                done(ok ? null : body);
            });

        public void Register(string email, string pass, string name, Action<string> done, string code = "") =>
            Request("/account/register", new Dictionary<string, string> { ["guid"] = UserId, ["newGUID"] = email, ["newPassword"] = pass, ["name"] = name, ["code"] = code ?? "" }, 0, false, (ok, body) =>
            {
                if (ok) { stale = true; SetUser(email, pass); }
                done?.Invoke(ok ? null : body);
            });

        public void ChangePassword(string current, string next, Action<string> done) =>
            Request("/account/changePassword", new Dictionary<string, string> { ["guid"] = UserId, ["password"] = current, ["newPassword"] = next }, 0, false, (ok, body) =>
            {
                if (ok) { SetUser(UserId, next); if (File.Exists(storePath)) Remember(true); }
                done?.Invoke(ok ? null : body);
            });

        /// <summary>WebLogoutCommand.</summary>
        public void Logout() { Clear(); stale = true; ShowScreen(MenuScreen()); }

        private void Clear()
        {
            Remember(false); SetUser(NewGuid(), null);
            (Ctx.Get<ISession>() as SessionSystem)?.ForgetPlayed();
        }

        private void SetUser(string id, string pass) { userId = id; password = pass; Changed?.Invoke(); }

        private void Remember(bool on)
        {
            try { if (on) LoginStore.Save(storePath, userId, Password); else LoginStore.Delete(storePath); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is System.Security.Cryptography.CryptographicException) { Debug.LogWarning("The login could not be " + (on ? "saved: " : "removed: ") + e.GetType().Name); }
        }

        public void Invalidate() => stale = true;

        public void ShowScreen(Screen screen)
        {
            if (!stale) { Ctx.Screen = screen; return; }
            LoadingText = "Loading..."; Ctx.Screen = Screen.Loading;
            // Somebody may have gone elsewhere meanwhile.
            Refresh(_ => { if (Ctx.Screen == Screen.Loading) Ctx.Screen = screen; });
        }

        /// <summary>WebLoginCommand.getTargetScreen: stay where we are, unless that is the game or nothing.</summary>
        private Screen MenuScreen()
        {
            switch (Ctx.Screen) { case Screen.Title: case Screen.Characters: case Screen.NewCharacter: case Screen.Servers: case Screen.Legends: return Ctx.Screen; default: return Screen.Characters; }
        }

        // ---- /char/list: GetCharListTask. It never gives up, so done only ever reports success. ----

        public void Refresh(Action<string> done) { listDone += done; SendList(); }

        private void SendList()
        {
            int run = ++listRun; listRetryAt = -1; listBusy = true; // a list asked for with another login is not waited for
            Request("/char/list", null, 0, true, (ok, body) =>
            {
                if (run != listRun) return;
                listBusy = false;
                XElement list = ok ? Parse(body) : null;
                if (list == null)
                {
                    LoadingText = "Load error, retrying";
                    if (!ok && body == "Account credentials not valid" && LoggedIn) { Clear(); SendList(); } else listRetryAt = Now() + RetryMs;
                    return;
                }
                CharList = list; stale = false;
                ServerModel.SetPlayer(list); ServerModel.SetServers(list);
                var account = list.Element("Account");
                string music = (string)account?.Element("MenuMusic"), ban = (string)list.Element("BanNotice");
                if (!string.IsNullOrEmpty(music)) Ctx.Get<IAudio>()?.Music(music);
                if ((string)list.Element("LogOff") == "true") Clear(); else Changed?.Invoke();
                var done = listDone; listDone = null; done?.Invoke(null);
                if (!string.IsNullOrEmpty(ban)) Ctx.Get<IDialogs>()?.Message("Account Banned", ban, "Close");
            });
        }

        // ---- requests ----

        public void Request(string path, IDictionary<string, string> form, Action<bool, string> done) => Request(path, form, 0, true, done);

        public void Request(string path, IDictionary<string, string> form, int retries, bool signed, Action<bool, string> done)
        {
            var fields = form == null ? new Dictionary<string, string>() : new Dictionary<string, string>(form);
            if (signed) { if (!fields.ContainsKey("guid")) fields["guid"] = UserId; if (!fields.ContainsKey("password")) fields["password"] = Password; }
            string url = Options.BaseUrl + (path.StartsWith("/") ? path : "/" + path);
            ThreadPool.QueueUserWorkItem(_ =>
            {
                bool ok; string body;
                try { ok = AppEngine.Send(url, fields, retries, Now, out body); }
                catch (Exception e) { ok = false; body = AppEngine.NoContact; Debug.LogWarning(path + ": " + e.GetType().Name); } // the type only: a message could quote the form
                results.Enqueue(() => done?.Invoke(ok, body));
            });
        }

        private static int Now() => (int)Clock.ElapsedMilliseconds;
        private void After(int ms, Action what) => ThreadPool.QueueUserWorkItem(_ => { Thread.Sleep(ms); results.Enqueue(what); });

        public override void Tick(int now, int dt)
        {
            while (results.TryDequeue(out var a)) { try { a(); } catch (Exception e) { Debug.LogException(e); } }
            if (listRetryAt >= 0 && !listBusy && Now() >= listRetryAt) SendList();
        }

        private static XElement Parse(string xml) { try { return XElement.Parse(xml); } catch (XmlException) { return null; } }

        /// <summary>GUID.create: 40 upper-case hex digits, new each time.</summary>
        private static string NewGuid()
        {
            var b = new byte[20]; using (var r = System.Security.Cryptography.RandomNumberGenerator.Create()) r.GetBytes(b);
            return BitConverter.ToString(b).Replace("-", "");
        }
    }
}
