using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>
    /// com.company.assembleegameclient.account.ui.Frame. Body names the parts from top to bottom; it runs once to add up the height and once to draw,
    /// with the AIR frame's running h_ either time.
    /// </summary>
    internal abstract class Frame : Modal
    {
        private const float X = 17;
        protected string Title = "", Left = "", Right = ""; protected float Width = 288;
        /// <summary>The server is working: nothing can be clicked (Frame.disable).</summary>
        protected bool Busy;
        /// <summary>An error in place of the title (the wide frames) until the next try.</summary>
        protected string TitleError;
        private readonly List<UiInput> inputs = new List<UiInput>(); private float h, left, top; private bool drawing, enter; private int next; private int opened;

        protected override void Start() { opened = Ctx.Now; if (inputs.Count > 0) inputs[0].Focused = true; }
        /// <summary>What was typed does not outlive the frame.</summary>
        public override void Closed() { foreach (var i in inputs) { i.Focused = false; i.Text = ""; } }

        protected UiInput NewInput(bool password = false, int max = 0, Func<char, bool> allow = null) { var i = new UiInput { Password = password, MaxLength = max, Allow = allow }; inputs.Add(i); return i; }
        protected static bool Letter(char c) => c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z';
        protected static bool Digit(char c) => c >= '0' && c <= '9';
        protected static bool LetterOrDigit(char c) => Letter(c) || Digit(c);

        protected abstract void Body();
        protected abstract void OnRight();
        protected virtual void OnLeft() => Close();
        /// <summary>How many of the last inputs are not on show: Tab leaves them out.</summary>
        protected virtual int Hidden => 0;

        public override void Draw()
        {
            var e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Tab && inputs.Count > 0) { int n = inputs.Count - Hidden, at = inputs.FindIndex(i => i.Focused); inputs[(at + (e.shift ? n - 1 : 1) + n) % n].Focused = true; e.Use(); }
            drawing = false; h = 100; Body(); float height = h;
            // Frame.onAddedToStage puts its 0, 0 there; the box starts 6 before it
            left = Mathf.Round(StageUi.Width / 2 - (Width - 6) / 2); top = Mathf.Round(StageUi.Height / 2 - height / 2);
            var old = GUI.color; GUI.color = new Color(1, 1, 1, Mathf.Clamp01((Ctx.Now - opened) / 100f + .01f)); // GTween 0.1 s
            Dialogs.Panel(new Rect(left - 6, top - 6, Width, height), 4);
            if (Ui.Modern) Ui.Hair(left, top + 27, Width - 12); else Ui.Cut(new Rect(left - 5, top - 5, Width - 2, 31), 4, 0x4D4D4D, 1, Corners.TL | Corners.TR);
            if (Ui.Modern) Ui.Text(left + 9, top + 2, TitleError ?? Title, 14, TitleError != null ? Menu.Orange : Menu.White, true, Ui.Soft); else Ui.Text(left + 5, top, TitleError ?? Title, 12, TitleError != null ? Menu.Orange : Menu.Grey, false, Ui.ShadowSoft);
            drawing = true; h = 100; enter = false; Body();
            if (Ui.Modern)
            {
                float bw = (Width - 44) / 2, by = top + height - 54; bool right = Foot(new Rect(left + Width - 20 - bw, by, bw, 32), Right, Ui.Face.Primary); if (Left != "" && Foot(new Rect(left + 10, by, bw, 32), Left, Ui.Face.Quiet)) OnLeft(); else if ((right || enter && !Busy) && IsShown) OnRight();
            }
            else if (Left != "" && Ui.ClickText(left + 109, top + height - 52, Left, 18, true, Menu.White, Align.Left, !Busy)) OnLeft();
            else if ((Ui.ClickText(left + Width - 26, top + height - 52, Right, 18, true, Menu.White, Align.Right, !Busy) || enter && !Busy) && IsShown) OnRight();
            GUI.color = old;
        }

        private bool Foot(Rect r, string label, Ui.Face face)
        { bool click = Ui.Click(r, out bool over, out bool down, !Busy); Ui.ButtonFace(r, face, over, down, !Busy); Ui.Text(r.x, Ui.MiddleY(r.center.y, 16, true), label, 16, Busy ? Ui.Faint : Ui.Ink, true, Ui.Soft, Align.Center, r.width); if (click) Ui.ClickSound(); return click; }

        // ---- the parts

        /// <summary>TextInputField: label, box, and the error below it.</summary>
        protected void Field(string label, UiInput input, ref string error)
        {
            float y = top + h - 60, x = left + X; h += 88; if (!drawing) return;
            Ui.Text(x, y, label, 18, Menu.Grey, true, Ui.Shadow);
            Box(new Rect(x - 1, y + 29, 240, 32), input, false);
            string before = input.Text; Type(input, new Rect(x + 6, y + 30, 230, 30)); if (input.Text != before) error = null;
            Ui.Text(x, y + 62, error, 12, Menu.Orange, false, Ui.Shadow);
        }
        /// <summary>LabeledField: the wide frames' field; its border shows an error.</summary>
        protected void Labeled(string label, UiInput input, bool wrong)
        {
            float y = top + h - 60, x = left + X; h += 68; if (!drawing) return;
            Ui.Text(x, y, label, 18, Menu.Grey, true, Ui.Shadow);
            Box(new Rect(x, y + 29, 277, 32), input, wrong);
            Type(input, new Rect(x + 6, y + 30, 268, 30));
        }
        private static void Box(Rect r, UiInput input, bool wrong)
        {
            if (Ui.Modern) Ui.Well(r, 7, .62f, wrong ? Ui.Bad : input.Focused ? Ui.Accent : Ui.Edge, wrong ? .9f : input.Focused ? .8f : .28f);
            else { Ui.Fill(r, wrong ? Menu.Orange : 0x454545); Ui.Fill(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), r.width > 250 ? 0x333333u : 0x363636u); }
        }
        private void Type(UiInput input, Rect r) { if (Busy) Ui.Text(r.x, r.y, input.Password ? new string('*', input.Text.Length) : input.Text, 20, 0x7F7F7F); else if (input.Draw(r, 20, Menu.Grey)) enter = true; }

        /// <summary>ClickableText as a navigation line.</summary>
        protected bool Nav(string text) { float y = top + h - 66; h += 20; return drawing && Ui.ClickText(left + X, y, text, Ui.Modern ? 13 : 12, false, Ui.Modern ? 0x9FC2FFu : Menu.White, Align.Left, !Busy); }
        protected void Plain(string text) { float y = top + h - 66; h += 20; if (drawing) Ui.Text(left + X, y, text, 12, Menu.White, false, Ui.Shadow); }
        protected void Space(float by) => h += by;
        protected void Line(float dy, string text, float size, bool bold) { if (drawing) Ui.Text(left + X, top + h - 100 + dy, text, size, Menu.Grey, bold, bold ? Ui.Shadow : null); }

        private static readonly float[] slash = { 3.4f, .6f, 19.4f, 16.6f, 16.6f, 19.4f, .6f, 3.4f }, back = { 16.6f, .6f, 19.4f, 3.4f, 3.4f, 19.4f, .6f, 16.6f };
        /// <summary>CheckBoxField.</summary>
        protected void Check(string label, ref bool on, float height = 44)
        {
            float y = top + h - 66, x = left + X; h += height; if (!drawing) return;
            var m = Ui.Metrics(label, 16, true); if (Ui.Click(new Rect(x + 1, y + 1, 30 + m.x, 22), out _, out _, !Busy)) on = !on;
            if (Ui.Modern) { var tick = new Rect(x + 2, y + 2, 20, 20); if (on) Ui.ButtonFace(tick, Ui.Face.Primary, false, false); else Ui.Well(tick, 5, .6f, Ui.Edge, .35f); if (on) Ui.Glyph("check", x + 12, y + 12, 15, Ui.Ink); }
            else { Ui.Fill(new Rect(x + 1, y + 1, 22, 22), 0x454545); Ui.Fill(new Rect(x + 3, y + 3, 18, 18), 0x363636); }
            if (on && !Ui.Modern) { Ui.Shape(703, x + 2, y + 2, 20, 20, slash, 0xA5A5A5); Ui.Shape(704, x + 2, y + 2, 20, 20, back, 0xA5A5A5); }
            Ui.Text(x + 30, y, label, 16, Menu.Grey, true, Ui.Shadow);
        }

        /// <summary>A bold 12 px line in pieces: link pieces are blue and clickable. Returns the index of the clicked piece, or -1.</summary>
        protected int Links(float dy, params (string text, bool link)[] parts)
        {
            if (!drawing) return -1;
            float x = left + 6, y = top + h - 66 + dy; int clicked = -1; // 14 in the AIR client, where the text runs over the edge
            for (int i = 0; i < parts.Length; i++)
            {
                float w = Ui.Measure(parts[i].text, 12, true).x;
                if (parts[i].link && Ui.Click(new Rect(x + 2, y + 2, w, 15), out _, out _, !Busy)) clicked = i;
                Ui.Text(x, y, parts[i].text, 12, parts[i].link ? 0x7777EE : Menu.Grey, true, Ui.Shadow); x += w;
            }
            return clicked;
        }
    }

    /// <summary>WebLoginDialog, with the tick that keeps the login on this PC (the AIR client always kept it).</summary>
    internal sealed class LoginFrame : Frame
    {
        private readonly UiInput email, password; private string emailError, passwordError; private bool remember = true;
        public LoginFrame() { Title = "Sign in"; Left = "Cancel"; Right = "Sign in"; email = NewInput(); password = NewInput(true); }
        protected override void Body()
        {
            Field("Email", email, ref emailError); Field("Password", password, ref passwordError);
            Check("Remember me", ref remember, 34);
            if (Nav("Forgot your password?  Click here")) { Owner.Show(new ForgotFrame()); return; }
            if (Nav("New user?  Click here to Register")) Owner.Show(new RegisterFrame());
        }
        protected override void OnRight()
        {
            if (email.Text == "") { emailError = "Not a valid email address"; return; }
            if (password.Text == "") { passwordError = "Password too short"; return; }
            var account = Ctx.Get<IAccount>(); if (account == null) return;
            Busy = true;
            account.Login(email.Text, password.Text, remember, e =>
            {
                Busy = false;
                if (e == null) { Close(); return; }
                e = AccountRules.ErrorText(e);
                // The AIR client opens a dialog for the code here, but nothing in it ever sends the code.
                passwordError = e.Contains("2FA") ? "This account asks for a two-factor code" : e; password.Text = ""; password.Focused = IsShown;
            });
        }
    }

    /// <summary>WebRegisterDialog.</summary>
    internal sealed class RegisterFrame : Frame
    {
        private readonly UiInput name, email, password, again, code; private bool redeem; private List<string> errors = new List<string>();
        public RegisterFrame() { Title = "Register in order to save your progress"; Left = "Cancel"; Right = "Register"; Width = 326; name = NewInput(false, AccountRules.MaxName, Letter); email = NewInput(); password = NewInput(true); again = NewInput(true); code = NewInput(false, 10, LetterOrDigit); }
        protected override int Hidden => redeem ? 0 : 1;
        private bool Wrong(string part) => errors.Exists(e => e.Contains(part));
        protected override void Body()
        {
            Labeled("Player Name", name, Wrong("Player Name")); Labeled("Email", email, Wrong("email")); Labeled("Password", password, Wrong("too short")); Labeled("Retype Password", again, Wrong("match"));
            Space(8); Check("I have a redeem code", ref redeem);
            if (redeem) { Space(6); Labeled("Redeem Code", code, Wrong("Redeem")); Space(-6); }
            Links(0, ("By clicking 'Register', you are indicating that you have", false));
            int link = Links(16, ("read and agreed to the ", false), ("Terms of Use", true), (" and ", false), ("Privacy Policy", true));
            if (link == 1) Application.OpenURL("https://www.kabam.com/corporate/terms-of-service"); if (link == 3) Application.OpenURL("https://www.kabam.com/corporate/privacy-policy");
            Space(44);
            if (Links(0, ("Already registered? ", false), ("here", true), (" to sign in!", false)) == 1) { Owner.Show(new LoginFrame()); return; }
            Space(20);
        }
        protected override void OnRight()
        {
            errors = AccountRules.Register(name.Text, email.Text, password.Text, again.Text); if (redeem && AccountRules.RedeemCode(code.Text) is string bad) errors.Add(bad); TitleError = errors.Count == 0 ? null : AccountRules.Summary(errors); if (errors.Count > 0) return;
            var account = Ctx.Get<IAccount>(); if (account == null) return;
            Busy = true;
            account.Register(email.Text, password.Text, name.Text, e =>
            {
                Busy = false; if (e != null) { TitleError = AccountRules.ErrorText(e); return; }
                account.ShowScreen(Ctx.Screen == Screen.Loading ? Screen.Title : Ctx.Screen); if (IsShown) Owner.Show(new AccountFrame());
            }, redeem ? code.Text : "");
        }
    }

    /// <summary>WebForgotPasswordDialog.</summary>
    internal sealed class ForgotFrame : Frame
    {
        private readonly UiInput email; private string error; private int leaveAt = -1;
        public ForgotFrame() { Title = "Forgot your password?  We'll email it."; Left = "Cancel"; Right = "Submit"; email = NewInput(); }
        protected override void Body()
        {
            if (leaveAt >= 0 && Ctx.Now >= leaveAt) { leaveAt = -1; Owner.Show(new LoginFrame()); return; }
            Field("Email", email, ref error); if (Nav("New user?  Click here to Register")) Owner.Show(new RegisterFrame());
        }
        protected override void OnLeft() => Owner.Show(new LoginFrame());
        protected override void OnRight()
        {
            if (email.Text == "") { error = "Not a valid email address"; return; }
            Busy = true;
            Ctx.Get<IAccount>()?.Request("/account/passwordRecovery", new Dictionary<string, string> { ["guid"] = email.Text }, 0, false, (ok, body) =>
            { error = AccountRules.ErrorText(body); if (ok) leaveAt = Ctx.Now + 1000; else { Busy = false; email.Text = ""; } });
        }
    }

    /// <summary>WebAccountDetailDialog.</summary>
    internal sealed class AccountFrame : Frame
    {
        public AccountFrame() { Title = "Current account"; Right = "Continue"; }
        protected override void Body()
        {
            Line(40, "Currently logged in as:", 18, true); Line(70, Ctx.Get<IAccount>()?.Email, 16, false); Space(88);
            if (Nav("Click here to change password")) { Owner.Show(new PasswordFrame()); return; }
            if (Nav("Not you?  Click here")) { Ctx.Get<ISession>()?.Logout(); Owner.Show(new LoginFrame()); return; }
            if (Nav("Not Verified? Click Here")) Owner.Show(new DiscordFrame());
        }
        protected override void OnRight() => Close();
    }

    /// <summary>WebChangePasswordDialog.</summary>
    internal sealed class PasswordFrame : Frame
    {
        private readonly UiInput old, next, again; private string oldError, nextError, againError;
        public PasswordFrame() { Title = "Change your password"; Left = "Cancel"; Right = "Submit"; old = NewInput(true); next = NewInput(true); again = NewInput(true); }
        protected override void Body() { Field("Password", old, ref oldError); Field("New Password", next, ref nextError); Field("Retype New Password", again, ref againError); }
        protected override void OnLeft() => Owner.Show(new AccountFrame());
        protected override void OnRight()
        {
            if (old.Text.Length < AccountRules.MinPassword) { oldError = "Incorrect password"; return; }
            if (next.Text.Length < AccountRules.MinPassword) { nextError = "New password too short"; return; }
            if (next.Text != again.Text) { againError = "Password does not match"; return; }
            Busy = true;
            Ctx.Get<IAccount>()?.ChangePassword(old.Text, next.Text, e => { Busy = false; if (e != null) oldError = AccountRules.ErrorText(e); else if (IsShown) Owner.Show(new AccountFrame()); });
        }
    }

    /// <summary>WebLinkDiscordDialog.</summary>
    internal sealed class DiscordFrame : Frame
    {
        private readonly UiInput id; private bool wrong;
        public DiscordFrame() { Title = "Enter your Discord ID"; Left = "Close"; Right = "Link"; Width = 326; id = NewInput(false, 19, Digit); }
        protected override void Body() => Labeled("Discord ID", id, wrong);
        protected override void OnRight()
        {
            TitleError = AccountRules.DiscordId(id.Text); wrong = TitleError != null; if (wrong) return;
            Busy = true;
            Ctx.Get<IAccount>()?.Request("/account/linkdiscord", new Dictionary<string, string> { ["discordID"] = id.Text }, (ok, body) => { Busy = false; if (!ok) TitleError = AccountRules.ErrorText(body); else if (IsShown) Owner.Show(new DiscordCodeFrame()); });
        }
    }

    /// <summary>WebVerifyDiscordDialog.</summary>
    internal sealed class DiscordCodeFrame : Frame
    {
        private readonly UiInput code; private bool wrong;
        public DiscordCodeFrame() { Title = "Enter your 10-character Discord code"; Left = "Close"; Right = "Verify"; Width = 326; code = NewInput(false, 10, LetterOrDigit); }
        protected override void Body() => Labeled("Verification Code", code, wrong);
        protected override void OnRight()
        {
            TitleError = AccountRules.DiscordCode(code.Text); wrong = TitleError != null; if (wrong) return;
            Busy = true;
            Ctx.Get<IAccount>()?.Request("/account/verifydiscord", new Dictionary<string, string> { ["code"] = code.Text }, (ok, body) => { Busy = false; if (!ok) TitleError = AccountRules.ErrorText(body); else if (IsShown) Owner.Show(new AccountFrame()); });
        }
    }

    /// <summary>NewChooseNameFrame.</summary>
    internal sealed class NameFrame : Frame
    {
        private readonly UiInput name; private string error;
        public NameFrame() { Title = "Choose a unique account name"; Left = "Cancel"; Right = "Choose"; name = NewInput(false, AccountRules.MaxName, Letter); }
        protected override void Body() { Field("Name", name, ref error); Plain("Maximum 10 characters"); Plain("No numbers, spaces or punctuation"); Plain("Racism or profanity gets you banned"); }
        protected override void OnRight()
        {
            if (name.Text.Length < 1) { error = "Name too short"; return; }
            var account = Ctx.Get<IAccount>(); if (account == null) return;
            Busy = true;
            account.Request("/account/setName", new Dictionary<string, string> { ["name"] = name.Text }, (ok, body) => { Busy = false; if (!ok) { error = AccountRules.ErrorText(body); return; } account.Invalidate(); account.ShowScreen(Screen.Characters); Close(); });
        }
    }
}
