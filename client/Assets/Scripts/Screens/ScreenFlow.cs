namespace RotfReborn.Screens
{
    /// <summary>What the flow steers. In the client: Ctx.Screen, and IAccount.ShowScreen and Invalidate of the session part.</summary>
    public interface INavigator
    {
        Screen Current { get; }
        /// <summary>setScreen.</summary>
        void Show(Screen s);
        /// <summary>setScreenWithValidData: first through Loading when the character list is stale.</summary>
        void ShowWithList(Screen s);
        void Invalidate();
    }

    /// <summary>
    /// Which screen follows which outside the world, without drawing (login, logout and a closed world are the session part's): EnterGameCommand, ExitLegendsCommand,
    /// HandleDeathCommand and the mediators of the screens.
    /// </summary>
    public sealed class ScreenFlow
    {
        private readonly INavigator nav;
        public ScreenFlow(INavigator nav) { this.nav = nav; }

        /// <summary>DeathModel: a death that has not been taken all the way to the character screen yet.</summary>
        public bool DeathPending { get; private set; }
        public int FameAccount { get; private set; } = -1; public int FameChar { get; private set; } = -1; public bool FakeDeath { get; private set; }
        /// <summary>True when the fame screen follows the death itself: the picture of the last moment fades, the lines count.</summary>
        public bool FreshDeath { get; private set; }
        /// <summary>In NewCharacter: the skin page rather than the classes.</summary>
        public bool ChoosingSkin { get; private set; }
        private Screen beforeFame = Screen.Title;

        // ---- title
        public enum PlayResult { NoServers, NewGuest, Characters }
        /// <summary>A guest goes straight into the world with a new character, as in EnterGameCommand.</summary>
        public PlayResult Play(int servers, bool registered)
        {
            if (servers == 0) return PlayResult.NoServers;
            if (!registered) return PlayResult.NewGuest;
            Characters(); return PlayResult.Characters;
        }
        public void Title() => nav.Show(Screen.Title);
        public void Servers() => nav.Show(Screen.Servers);
        public void Legends() => nav.Show(Screen.Legends);

        // ---- characters and creation
        public void Characters() { ChoosingSkin = false; nav.ShowWithList(Screen.Characters); }
        public void Classes() { ChoosingSkin = false; nav.Show(Screen.NewCharacter); }
        public void ClassChosen() { ChoosingSkin = true; nav.Show(Screen.NewCharacter); }
        public void BackFromClasses() { if (ChoosingSkin) Classes(); else Characters(); }

        // ---- death and fame
        public void Died(int account, int character, bool fake)
        {
            nav.Invalidate();
            if (!DeathPending) { DeathPending = true; FakeDeath = fake; FameAccount = account; FameChar = character; } // else the first one is shown (HandleDeathCommand)
            Fame(FameAccount, FameChar, true, Screen.Characters);
        }
        /// <summary>A row of the legends or the graveyard.</summary>
        public void ShowFame(int account, int character) { DeathPending = false; FakeDeath = false; Fame(account, character, false, nav.Current); }
        private void Fame(int account, int character, bool fresh, Screen from) { FameAccount = account; FameChar = character; FreshDeath = fresh; beforeFame = from; nav.Show(Screen.Death); }
        /// <summary>Continue, or the fame could not be loaded.</summary>
        public void FameClosed() { if (FreshDeath) Legends(); else nav.ShowWithList(beforeFame); }
        public void LegendsClosed() { if (!DeathPending) { Title(); return; } DeathPending = false; nav.Invalidate(); Characters(); }
    }
}
