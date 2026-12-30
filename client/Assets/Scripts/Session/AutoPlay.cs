using System.Linq;

namespace RotfReborn.Session
{
    /// <summary>"-autoplay", against the offline server only: signs in through IAccount as the login dialog would and enters with the first
    /// character, so one start tests the whole path. The login is made up and remembered, so a second start tests that too.</summary>
    [GameSystem(990)]
    public sealed class AutoPlay : GameSystem
    {
        private bool on, asked;

        public override void Start() => on = (Ctx.Get<IAccount>() as AccountSystem)?.Options.AutoPlay == true;

        public override void Tick(int now, int dt)
        {
            if (!on || Ctx.Screen == Screen.Loading) return;
            var account = Ctx.Get<IAccount>();
            if (!account.LoggedIn)
            {
                if (asked) return;
                asked = true;
                UnityEngine.Debug.Log("autoplay: signing in");
                account.Login("offline@example.com", "offline", true, e => { if (e != null) { on = false; UnityEngine.Debug.LogError("autoplay: " + e); } });
                return;
            }
            on = false;
            var first = account.CharList?.Elements("Char").FirstOrDefault();
            UnityEngine.Debug.Log("autoplay: " + (asked ? "signed in" : "remembered login") + ", character " + (first?.Attribute("id")?.Value ?? "none"));
            if (first != null) Ctx.Get<ISession>().EnterGame((int)first.Attribute("id"));
        }
    }
}
