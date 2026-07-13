using ShadowsOfTheSpire.Core.Events;

namespace ShadowsOfTheSpire.Core.Time
{
    /// Owns simulation time. A plain C# class, not a MonoBehaviour, so it can be constructed and
    /// ticked from an Edit Mode test with no GameObjects or scenes involved. It never reads
    /// UnityEngine.Time itself -- Runtime.Time.GameClockDriver is the only thing that supplies a
    /// real deltaTime, keeping this class engine-independent and deterministic to test.
    public sealed class GameClock
    {
        public static GameClock Instance { get; private set; }

        public static GameClock Initialize(CalendarConfig calendar, IEventBus eventBus)
        {
            Instance = new GameClock(calendar, eventBus);
            return Instance;
        }

        private readonly CalendarConfig _calendar;
        private readonly IEventBus _eventBus;
        private float _accumulatedRealSeconds;

        public GameTime Now { get; private set; }

        // 0 = paused, 1 = normal speed, >1 = fast-forward. A float, not a fixed pause/1x/fast
        // enum, so future UI can offer any speed multiplier.
        public float TimeScale { get; set; } = 1f;

        public GameClock(CalendarConfig calendar, IEventBus eventBus)
        {
            _calendar = calendar;
            _eventBus = eventBus;
            Now = new GameTime(0, calendar);
        }

        public void Tick(float realDeltaTimeSeconds)
        {
            if (TimeScale <= 0f) return;

            _accumulatedRealSeconds += realDeltaTimeSeconds * TimeScale;

            int minutes = (int)(_accumulatedRealSeconds / _calendar.SecondsPerGameMinute);
            if (minutes <= 0) return;

            _accumulatedRealSeconds -= minutes * _calendar.SecondsPerGameMinute;
            AdvanceMinutes(minutes);
        }

        // Deterministic entry point tests call directly, bypassing real-time accumulation.
        public void AdvanceMinutes(int minutes)
        {
            for (int i = 0; i < minutes; i++)
            {
                AdvanceSingleMinute();
            }
        }

        public void Pause() => TimeScale = 0f;

        public void Resume(float scale = 1f) => TimeScale = scale;

        private void AdvanceSingleMinute()
        {
            GameTime previous = Now;
            Now = new GameTime(previous.TotalElapsedMinutes + 1, _calendar);

            // Compared one minute at a time (instead of a closed-form jump) so fast-forwarding
            // never skips a boundary event a listener might depend on -- e.g. a week-long
            // fast-forward must still fire seven OnDayStartEvents, not one.
            _eventBus.Publish(new OnMinuteEvent(Now));

            if (Now.Hour != previous.Hour)
                _eventBus.Publish(new OnHourEvent(Now));

            if (Now.Day != previous.Day)
                _eventBus.Publish(new OnDayStartEvent(Now));

            if (Now.Season != previous.Season)
                _eventBus.Publish(new OnSeasonChangeEvent(Now, previous.Season));

            if (Now.Year != previous.Year)
                _eventBus.Publish(new OnYearChangeEvent(Now, previous.Year));
        }
    }
}
