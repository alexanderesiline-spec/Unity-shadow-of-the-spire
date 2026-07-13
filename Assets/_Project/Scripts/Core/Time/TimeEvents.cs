using ShadowsOfTheSpire.Core.Events;

namespace ShadowsOfTheSpire.Core.Time
{
    // Structs, not classes: OnMinuteEvent fires every in-game minute, so it must not allocate.
    // IGameEvent works identically for value or reference types, so later phases' class-based
    // events (NPC died, building completed, ...) fit the same Subscribe<T>/Publish<T> shape.

    public readonly struct OnMinuteEvent : IGameEvent
    {
        public readonly GameTime Time;
        public OnMinuteEvent(GameTime time) => Time = time;
    }

    public readonly struct OnHourEvent : IGameEvent
    {
        public readonly GameTime Time;
        public OnHourEvent(GameTime time) => Time = time;
    }

    public readonly struct OnDayStartEvent : IGameEvent
    {
        public readonly GameTime Time;
        public OnDayStartEvent(GameTime time) => Time = time;
    }

    public readonly struct OnSeasonChangeEvent : IGameEvent
    {
        public readonly GameTime Time;
        public readonly int PreviousSeason;

        public OnSeasonChangeEvent(GameTime time, int previousSeason)
        {
            Time = time;
            PreviousSeason = previousSeason;
        }
    }

    public readonly struct OnYearChangeEvent : IGameEvent
    {
        public readonly GameTime Time;
        public readonly int PreviousYear;

        public OnYearChangeEvent(GameTime time, int previousYear)
        {
            Time = time;
            PreviousYear = previousYear;
        }
    }
}
