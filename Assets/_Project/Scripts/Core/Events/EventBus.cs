using System;
using System.Collections.Generic;

namespace ShadowsOfTheSpire.Core.Events
{
    /// Decoupled pub/sub hub. Every world change (tile modified, building completed, NPC died,
    /// weather changed, trade completed, trust changed, ...) is meant to flow through this so
    /// systems react to state changes regardless of which actor -- player or NPC -- caused them.
    /// Not thread-safe by design: the simulation runs single-threaded on Unity's main thread, so
    /// locking here would be pure overhead for a case that cannot occur.
    public sealed class EventBus : IEventBus
    {
        public static EventBus Instance { get; private set; }

        public static EventBus Initialize()
        {
            Instance = new EventBus();
            return Instance;
        }

        private readonly Dictionary<Type, Delegate> _handlers = new Dictionary<Type, Delegate>();

        // Public constructor: tests build isolated instances instead of sharing static Instance.
        public EventBus()
        {
        }

        public IDisposable Subscribe<T>(Action<T> handler) where T : IGameEvent
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            Type type = typeof(T);
            _handlers.TryGetValue(type, out Delegate existing);
            _handlers[type] = Delegate.Combine(existing, handler);

            return new Subscription<T>(this, handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : IGameEvent
        {
            if (handler == null) return;

            Type type = typeof(T);
            if (!_handlers.TryGetValue(type, out Delegate existing)) return;

            Delegate reduced = Delegate.Remove(existing, handler);
            if (reduced == null) _handlers.Remove(type);
            else _handlers[type] = reduced;
        }

        public void Publish<T>(T gameEvent) where T : IGameEvent
        {
            // Reading the dictionary once into a local snapshots the multicast delegate before
            // invoking it, so a handler that subscribes/unsubscribes mid-dispatch cannot mutate
            // the invocation list this call is iterating -- it only affects the *next* Publish.
            if (!_handlers.TryGetValue(typeof(T), out Delegate raw)) return;

            var handler = (Action<T>)raw;
            foreach (Action<T> single in handler.GetInvocationList())
            {
                try
                {
                    single(gameEvent);
                }
                catch (Exception exception)
                {
                    // One throwing subscriber (e.g. an NPC-death handler) must not break the
                    // rest of the dispatch chain for a single published event.
                    UnityEngine.Debug.LogException(exception);
                }
            }
        }

        public void Clear()
        {
            _handlers.Clear();
        }

        private sealed class Subscription<T> : IDisposable where T : IGameEvent
        {
            private EventBus _bus;
            private Action<T> _handler;

            public Subscription(EventBus bus, Action<T> handler)
            {
                _bus = bus;
                _handler = handler;
            }

            public void Dispose()
            {
                if (_bus == null) return;
                _bus.Unsubscribe(_handler);
                _bus = null;
                _handler = null;
            }
        }
    }
}
