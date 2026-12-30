using System;

namespace RotfReborn
{
    /// <summary>
    /// One part of the client (world drawing, combat, a panel...). Every class with [GameSystem] is made at startup by GameApp,
    /// so adding a part never means editing a shared file. Override only what you need. Everything runs on Unity's main thread.
    /// </summary>
    public abstract class GameSystem
    {
        protected GameContext Ctx { get; private set; }
        internal void Attach(GameContext ctx) { Ctx = ctx; Init(); }

        /// <summary>Once, at startup: Ctx.Provide your services and Ctx.Packets.On your packets here. Use other services from Start on.</summary>
        protected virtual void Init() { }
        public virtual void Start() { }
        /// <summary>MapInfo arrived: a new, empty world. Ctx.World is already the new one.</summary>
        public virtual void EnterWorld() { }
        /// <summary>The connection to the current world ended (reconnect, Nexus, death, logout). Drop everything tied to it.</summary>
        public virtual void LeaveWorld() { }
        /// <summary>Every frame in every screen, after packets were handled. now and dt are in ms, as Flash's getTimer.</summary>
        public virtual void Tick(int now, int dt) { }
        /// <summary>Every OnGUI event, in the 800 x 600 stage of the AIR client (StageUi). Check Ctx.Screen.</summary>
        public virtual void DrawUi() { }
        public virtual void Quit() { }
    }

    /// <summary>Order: lower ticks and draws first, so higher draws on top. 0-99 data and session, 100-199 world, 200-299 combat, 300-499 HUD, 500-699 panels, 700-799 screens, 900+ dialogs and tooltips.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class GameSystemAttribute : Attribute
    {
        public int Order { get; }
        public GameSystemAttribute(int order) { Order = order; }
    }

    public enum Screen { Loading, Title, Login, Characters, NewCharacter, Servers, Legends, Connecting, Game, Death, Other }
}
