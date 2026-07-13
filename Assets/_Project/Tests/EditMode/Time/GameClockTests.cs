using NUnit.Framework;
using UnityEngine;
using ShadowsOfTheSpire.Core.Events;
using ShadowsOfTheSpire.Core.Time;

namespace ShadowsOfTheSpire.Core.Tests.Time
{
    public class GameClockTests
    {
        private EventBus _eventBus;
        private CalendarConfig _calendar;
        private GameClock _clock;

        [SetUp]
        public void SetUp()
        {
            _eventBus = new EventBus();
            _calendar = ScriptableObject.CreateInstance<CalendarConfig>();
            _clock = new GameClock(_calendar, _eventBus);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_calendar);
        }

        [Test]
        public void AdvanceMinutes_One_FiresOnMinuteEvent()
        {
            int minuteEvents = 0;
            _eventBus.Subscribe<OnMinuteEvent>(_ => minuteEvents++);

            _clock.AdvanceMinutes(1);

            Assert.AreEqual(1, minuteEvents);
            Assert.AreEqual(1, _clock.Now.TotalElapsedMinutes);
        }

        [Test]
        public void AdvanceMinutes_CrossingHourBoundary_AlsoFiresOnHourEvent()
        {
            int hourEvents = 0;
            _eventBus.Subscribe<OnHourEvent>(_ => hourEvents++);

            _clock.AdvanceMinutes(_calendar.MinutesPerHour);

            Assert.AreEqual(1, hourEvents);
            Assert.AreEqual(1, _clock.Now.Hour);
        }

        [Test]
        public void AdvanceMinutes_CrossingDayBoundary_AlsoFiresOnDayStartEvent()
        {
            int dayEvents = 0;
            _eventBus.Subscribe<OnDayStartEvent>(_ => dayEvents++);

            _clock.AdvanceMinutes(_calendar.MinutesPerDay);

            Assert.AreEqual(1, dayEvents);
            Assert.AreEqual(1, _clock.Now.Day);
        }

        [Test]
        public void AdvanceMinutes_CrossingSeasonBoundary_FiresOnSeasonChangeEvent_WithCorrectPreviousSeason()
        {
            OnSeasonChangeEvent? received = null;
            _eventBus.Subscribe<OnSeasonChangeEvent>(evt => received = evt);

            _clock.AdvanceMinutes(_calendar.MinutesPerSeason);

            Assert.IsTrue(received.HasValue);
            Assert.AreEqual(0, received.Value.PreviousSeason);
            Assert.AreEqual(1, _clock.Now.Season);
        }

        [Test]
        public void AdvanceMinutes_CrossingYearBoundary_FiresOnYearChangeEvent()
        {
            OnYearChangeEvent? received = null;
            _eventBus.Subscribe<OnYearChangeEvent>(evt => received = evt);

            _clock.AdvanceMinutes(_calendar.MinutesPerYear);

            Assert.IsTrue(received.HasValue);
            Assert.AreEqual(0, received.Value.PreviousYear);
            Assert.AreEqual(1, _clock.Now.Year);
        }

        [Test]
        public void AdvanceMinutes_LargeJump_FiresEveryIntermediateDayBoundary_NotJustFinal()
        {
            int dayEvents = 0;
            _eventBus.Subscribe<OnDayStartEvent>(_ => dayEvents++);

            _clock.AdvanceMinutes(_calendar.MinutesPerDay * 7);

            Assert.AreEqual(7, dayEvents);
        }

        [Test]
        public void TimeScale_Zero_PausesProgression_NoEventsFired()
        {
            int minuteEvents = 0;
            _eventBus.Subscribe<OnMinuteEvent>(_ => minuteEvents++);
            _clock.Pause();

            _clock.Tick(_calendar.SecondsPerGameMinute * 10f);

            Assert.AreEqual(0, minuteEvents);
            Assert.AreEqual(0, _clock.Now.TotalElapsedMinutes);
        }

        [Test]
        public void TimeScale_GreaterThanOne_AdvancesProportionallyFaster()
        {
            _clock.TimeScale = 4f;

            _clock.Tick(_calendar.SecondsPerGameMinute);

            Assert.AreEqual(4, _clock.Now.TotalElapsedMinutes);
        }

        [Test]
        public void Now_ReflectsNonDefaultCalendarConfig()
        {
            _calendar.ConfigureForTests(
                minutesPerHour: 10, hoursPerDay: 2, daysPerSeason: 5, seasonsPerYear: 3,
                seasonNames: new[] { "A", "B", "C" }, secondsPerGameMinute: 1f);
            var clock = new GameClock(_calendar, _eventBus);

            clock.AdvanceMinutes(_calendar.MinutesPerDay); // one full day at the reconfigured scale

            Assert.AreEqual(1, clock.Now.Day);
            Assert.AreEqual(0, clock.Now.Hour);
        }

        [Test]
        public void GameTime_Equality_And_Comparison_BehaveAsExpected()
        {
            _clock.AdvanceMinutes(5);
            GameTime first = _clock.Now;

            var otherClock = new GameClock(_calendar, _eventBus);
            otherClock.AdvanceMinutes(5);
            GameTime second = otherClock.Now;

            Assert.AreEqual(first, second);
            Assert.IsTrue(first <= second);
            Assert.IsFalse(first < second);
        }
    }
}
