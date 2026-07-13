using System;

namespace ShadowsOfTheSpire.Core.Events
{
    public interface IEventBus
    {
        IDisposable Subscribe<T>(Action<T> handler) where T : IGameEvent;
        void Unsubscribe<T>(Action<T> handler) where T : IGameEvent;
        void Publish<T>(T gameEvent) where T : IGameEvent;
        void Clear();
    }
}
