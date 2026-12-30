using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>
    /// com.company.assembleegameclient.ui.dialogs.Dialog and DialogsView: one dialog at a time over a dimmed window. Dialogs asked for meanwhile wait
    /// their turn, so no answer is lost. The account frames (Frames.cs) and the fame overview are shown through here too.
    /// </summary>
    [GameSystem(900)]
    public sealed class Dialogs : GameSystem, IDialogs
    {
        private sealed class Box { public string Title, Text, One, Two; public Action OnOne, OnTwo; }
        private readonly List<Box> waiting = new List<Box>(); private Box box; private Modal modal; private string progress; private bool captured;

        public bool Open => box != null || modal != null || progress != null;

        protected override void Init() => Ctx.Provide<IDialogs>(this);
        public override void Start() { if (Ctx.Get<IInventory>() is IInventory i) i.FameClicked += FameOverview; }

        public void Message(string title, string text, string button = "Ok", Action done = null) => Add(new Box { Title = title, Text = text, One = button, OnOne = done });
        public void Ask(string title, string text, string yes, string no, Action onYes, bool yesLeft = false)
            => Add(yesLeft ? new Box { Title = title, Text = text, One = yes, Two = no, OnOne = onYes } : new Box { Title = title, Text = text, One = no, Two = yes, OnTwo = onYes });
        private void Add(Box b) { if (box == null) box = b; else waiting.Add(b); Capture(); }

        public void FameOverview()
        {
            var s = ScreensSystem.Instance; var me = Ctx.World.Player; if (s?.Classes == null || me == null || Ctx.Screen != Screen.Game) return;
            // a character made since the last list has no counters yet
            var c = s.Model.Chars.Find(v => v.Id == Ctx.World.CharId) ?? new SavedChar { Type = me.Type, Skin = me.Int(Protocol.StatType.Texture), CreationDate = DateTime.Now.ToString("MMMM dd, yyyy", System.Globalization.CultureInfo.InvariantCulture), Equipment = new int[0], Metrics = new Metrics() };
            Show(new FameOverview(s, c, me));
        }

        /// <summary>ErrorDialog.</summary>
        internal void Error(string text) => Message("D'oh, this isn't good", "An error has occured:\n" + text);
        /// <summary>A dialog without buttons while the server works ("Deleting Character..."); null ends it.</summary>
        internal void Progress(string text) { progress = text; Capture(); }
        /// <summary>A window of its own; null closes it. The one before is closed first.</summary>
        internal void Show(Modal m) { if (modal == m) return; var old = modal; modal = m; old?.Closed(); m?.Opened(this, Ctx); Capture(); }
        internal Modal Shown => modal;
        /// <summary>Drops every message unanswered (the tour).</summary>
        internal void Forget() { box = null; waiting.Clear(); }
        /// <summary>CloseDialogsSignal: what a death or a lost world does. Messages stay, they still say something.</summary>
        internal void CloseWindows() { progress = null; Show(null); }

        public override void LeaveWorld() { if (modal != null && modal.OfWorld) Show(null); }

        /// <summary>No key plays the game while something is open.</summary>
        private void Capture()
        {
            var i = Ctx.Get<IInput>(); if (i == null) return;
            if (Open) { i.Captured = true; captured = true; } else if (captured) { i.Captured = false; captured = false; }
        }
        private static readonly Func<Vector2, bool> everywhere = _ => true;
        public override void Tick(int now, int dt)
        {
            if (Open || captured) Capture();
            // no hover and no tooltip from anything below; anew each frame, so a window that opens meanwhile does not get above the dialog
            Ui.Uncover(this); if (Open) Ui.Cover(this, everywhere);
        }

        private void Answer(Action what) { box = null; if (waiting.Count > 0) { box = waiting[0]; waiting.RemoveAt(0); } Capture(); what?.Invoke(); }

        public override void DrawUi() { if (Open && Event.current.type == EventType.Repaint) Paint(); }

        /// <summary>
        /// Mouse and keys, handed over by DialogInput before any other part sees the event: IMGUI gives an event to whoever draws first,
        /// and dialogs draw last.
        /// </summary>
        internal void Input() { Paint(); var e = Event.current; if (e.type != EventType.Used && (e.isMouse || e.isKey || e.type == EventType.ScrollWheel)) e.Use(); }

        private void Paint()
        {
            using var on = Ui.Window(this);
            Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0x151515, .6f); // DialogsView.showBackground
            // the lowest is the window, over it a dialog
            if (modal != null) { if (box == null && progress == null) modal.Draw(); else if (Ui.Repaint) { modal.Draw(); Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0x151515, .6f); } }
            if (box != null) Draw(box); else if (progress != null) Draw(new Box { Text = progress });
        }

        private static readonly Fx textShadow = Fx.Shadow(0, 0, 0, 1, 6);
        private void Draw(Box b)
        {
            if (Ui.Modern) { DrawModern(b); return; }
            const float width = 300;
            // Dialog.draw: each part goes below the height of what is there already
            float titleHeight = b.Title == null ? 0 : Ui.Metrics(b.Title, 18, true, width, true).y, top = b.Title == null ? 4 : titleHeight + 8;
            string text = (b.Text ?? "").Replace("\n", "<br/>"); float bottom = top + Ui.Metrics(text, 14, false, width - 40, true).y, height = bottom - (b.Title == null ? 4 : 2), buttons = height + 16;
            if (b.One != null) height = buttons + Ui.TextButtonSize(b.One, 16, 120).y - (b.Title == null ? 4 : 2);
            var r = new Rect(Mathf.Round(StageUi.Width / 2 - width / 2), Mathf.Round(StageUi.Height / 2 - (height + 10) / 2), width, height + 10);
            Panel(r, 4);
            if (b.Title != null) Ui.Text(r.x, r.y + 2, b.Title, 18, 0x57AD62, true, Menu.Shadow8, Align.Center, width, true, true);
            Ui.Text(r.x + 20, r.y + top, text, 14, Menu.Grey, false, textShadow, Align.Center, width - 40, true, true);
            if (b.One == null) return;
            if (b.Two == null) { if (Ui.TextButton(r.x + 90, r.y + buttons, 16, b.One, 120)) Answer(b.OnOne); return; }
            if (Ui.TextButton(r.x + 15, r.y + buttons, 16, b.One, 120)) { Answer(b.OnOne); return; }
            if (Ui.TextButton(r.x + 165, r.y + buttons, 16, b.Two, 120)) Answer(b.OnTwo);
        }

        private void DrawModern(Box b)
        {
            const float width = 350, pad = 24; string text = (b.Text ?? "").Replace("\n", "<br/>"); var tm = b.Title == null ? Vector2.zero : Ui.Measure(b.Title, 19, true, width - 2 * pad, true); float at = b.Title == null ? 20 : 18 + tm.y + 18, th = Ui.Measure(text, 15, false, width - 2 * pad, true, 1).y; bool busy = b.One == null;
            float height = at + th + (busy ? 44 : 72); var r = new Rect(Mathf.Round((StageUi.Width - width) / 2), Mathf.Round((StageUi.Height - height) / 2), width, height); Ui.Card(r, 13, true);
            if (b.Title != null) { Ui.Text(r.x + pad, r.y + 15, b.Title, 19, Ui.Ink, true, Ui.Soft, Align.Center, width - 2 * pad, true, true); Ui.Hair(r.x + pad, r.y + 18 + tm.y + 7, width - 2 * pad); }
            Ui.Text(r.x + pad, r.y + at, text, 15, 0xC6CDDA, false, Ui.Soft, Align.Center, width - 2 * pad, true, true, 1, 1); if (busy) { Menu.Waiting(r.center.x, r.yMax - 22); return; }
            float y = r.yMax - 50, w = b.Two == null ? 150 : (width - 2 * pad - 12) / 2; if (b.Two == null) { if (Choice(r.center.x - w / 2, y, w, b.One, false)) Answer(b.OnOne); return; }
            if (Choice(r.x + pad, y, w, b.One, b.OnOne == null)) { Answer(b.OnOne); return; } if (Choice(r.x + pad + w + 12, y, w, b.Two, b.OnTwo == null)) Answer(b.OnTwo);
        }
        private static bool Choice(float x, float y, float w, string label, bool no)
        {
            var r = new Rect(x, y, w, 32); bool click = Ui.Click(r, out bool over, out bool down); Ui.ButtonFace(r, no ? Ui.Face.Quiet : label == "Delete" ? Ui.Face.Danger : Ui.Face.Primary, over, down); Ui.Text(x, Ui.MiddleY(r.center.y, 16, true), label, 16, Ui.Ink, true, Ui.Soft, Align.Center, w); if (click) Ui.ClickSound(); return click;
        }

        /// <summary>The dark cut-edge box with a white line and a soft shadow behind most windows.</summary>
        internal static void Panel(Rect r, float cut)
        {
            if (!Ui.Repaint) return;
            if (Ui.Modern) { Ui.Card(r, 11, true); return; }
            for (int i = 5; i > 0; i--) Ui.Cut(new Rect(r.x - i, r.y - i, r.width + 2 * i, r.height + 2 * i), cut + i, 0, .1f);
            Ui.Cut(r, cut, 0x363636); Ui.CutFrame(r, cut, 1, 0xFFFFFF);
        }
    }

    /// <summary>A window the Dialogs show: it gets every event first and nothing behind it gets any.</summary>
    internal abstract class Modal
    {
        protected Dialogs Owner { get; private set; } protected GameContext Ctx { get; private set; }
        /// <summary>Goes away with the world it was opened in.</summary>
        public virtual bool OfWorld => false;
        internal void Opened(Dialogs owner, GameContext ctx) { Owner = owner; Ctx = ctx; Start(); }
        protected virtual void Start() { }
        public virtual void Closed() { }
        public abstract void Draw();
        protected bool IsShown => Owner != null && Owner.Shown == this;
        protected void Close() { if (IsShown) Owner.Show(null); }
    }

    /// <summary>Gives the open dialog its events before the HUD and the panels see them.</summary>
    [GameSystem(5)]
    public sealed class DialogInput : GameSystem
    {
        public override void DrawUi()
        {
            var t = Event.current.type; if (t == EventType.Repaint || t == EventType.Layout || t == EventType.Used) return;
            if (Ctx.Get<IDialogs>() is Dialogs d && d.Open) d.Input();
        }
    }
}
