using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>What every GameSystem shares.</summary>
    public sealed class GameContext
    {
        private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public PacketBus Packets { get; } = new PacketBus();
        /// <summary>The current world. Never null; empty before the first MapInfo.</summary>
        public World World { get; internal set; } = new World(new MapInfo { Name = "", DisplayName = "", Music = "" });
        /// <summary>Milliseconds since start, fixed for the whole frame: the AIR client's gs_.lastUpdate_, used in packets.</summary>
        public int Now { get; internal set; }

        private Screen screen = Screen.Loading;
        public event Action<Screen> ScreenChanged;
        public Screen Screen { get => screen; set { if (screen == value) return; screen = value; ScreenChanged?.Invoke(value); } }

        public void Provide<T>(T service) where T : class
        {
            if (services.ContainsKey(typeof(T))) throw new InvalidOperationException(typeof(T).Name + " is provided twice");
            services[typeof(T)] = service;
        }
        /// <summary>A service, or null while nobody provides it (another part may not be merged yet: use ?. and carry on).</summary>
        public T Get<T>() where T : class => services.TryGetValue(typeof(T), out var s) ? (T)s : null;

        /// <summary>Send now. For packets the AIR client puts in its batchQueue_ use Queue.</summary>
        public void Send(OutPacket p) => Get<ISession>()?.Send(p);
        /// <summary>Ride in the next Move, as the AIR client's batchQueue_.enqueue.</summary>
        public void Queue(OutPacket p) => Get<ISession>()?.Queue(p);
    }

    /// <summary>Hands each received packet to whoever asked for its type, in GameSystem order. One failing handler does not stop the others.</summary>
    public sealed class PacketBus
    {
        private readonly Dictionary<Type, List<Action<InPacket>>> handlers = new Dictionary<Type, List<Action<InPacket>>>();

        public void On<T>(Action<T> handler) where T : InPacket
        {
            if (!handlers.TryGetValue(typeof(T), out var list)) handlers[typeof(T)] = list = new List<Action<InPacket>>();
            list.Add(p => handler((T)p));
        }

        public void Raise(InPacket p)
        {
            if (!handlers.TryGetValue(p.GetType(), out var list)) return;
            foreach (var h in list) { try { h(p); } catch (Exception e) { Debug.LogException(e); } }
        }
    }
}
