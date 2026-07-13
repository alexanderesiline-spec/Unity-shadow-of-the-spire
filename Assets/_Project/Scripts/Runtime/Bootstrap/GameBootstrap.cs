using System;
using UnityEngine;
using ShadowsOfTheSpire.Core.Events;
using ShadowsOfTheSpire.Core.Time;
using ShadowsOfTheSpire.Core.World;

namespace ShadowsOfTheSpire.Runtime.Bootstrap
{
    /// Builds the manager chain from code instead of a hand-authored scene, so the project is
    /// fully runnable in Play Mode before any scene content exists. Runs before scene load so
    /// EventBus/WorldState/GameClock are guaranteed ready for the first scene's Awake calls.
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var calendar = Resources.Load<CalendarConfig>("Config/DefaultCalendarConfig");
            if (calendar == null)
            {
                throw new InvalidOperationException(
                    "Resources/Config/DefaultCalendarConfig.asset is missing; required for GameClock bootstrap.");
            }

            EventBus.Initialize();
            WorldState.Initialize();
            GameClock.Initialize(calendar, EventBus.Instance);

            var driverObject = new GameObject("~GameClockDriver");
            driverObject.AddComponent<ShadowsOfTheSpire.Runtime.Time.GameClockDriver>();
            UnityEngine.Object.DontDestroyOnLoad(driverObject);
        }
    }
}
