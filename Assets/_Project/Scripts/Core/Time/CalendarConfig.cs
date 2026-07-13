using UnityEngine;

namespace ShadowsOfTheSpire.Core.Time
{
    /// Data-driven calendar tuning, kept as an asset instead of hardcoded constants so season
    /// length and tick rate can be rebalanced without touching code. Establishes the
    /// ScriptableObject-config pattern the rest of the game's content (races, tiles, goods,
    /// weather tables) follows in later phases.
    [CreateAssetMenu(fileName = "CalendarConfig", menuName = "Shadows of the Spire/Core/Calendar Config")]
    public sealed class CalendarConfig : ScriptableObject
    {
        [Min(1)] [SerializeField] private int minutesPerHour = 60;
        [Min(1)] [SerializeField] private int hoursPerDay = 24;
        [Min(1)] [SerializeField] private int daysPerSeason = 28;
        [Min(1)] [SerializeField] private int seasonsPerYear = 4;
        [SerializeField] private string[] seasonNames = { "Spring", "Summer", "Autumn", "Winter" };

        // Real-time seconds per in-game minute at 1x time scale. Lives here rather than as a
        // code constant so the tick rate is tunable alongside the calendar it drives.
        [Min(0.01f)] [SerializeField] private float secondsPerGameMinute = 1f;

        public int MinutesPerHour => minutesPerHour;
        public int HoursPerDay => hoursPerDay;
        public int DaysPerSeason => daysPerSeason;
        public int SeasonsPerYear => seasonsPerYear;
        public float SecondsPerGameMinute => secondsPerGameMinute;

        public int MinutesPerDay => minutesPerHour * hoursPerDay;
        public int MinutesPerSeason => MinutesPerDay * daysPerSeason;
        public int MinutesPerYear => MinutesPerSeason * seasonsPerYear;

        public string GetSeasonName(int seasonIndex)
        {
            if (seasonNames == null || seasonNames.Length == 0)
                return seasonIndex.ToString();

            return seasonNames[seasonIndex % seasonNames.Length];
        }

        // Test-only configuration hook -- exposed as internal (see AssemblyInfo.cs) rather than
        // reaching into private serialized fields via reflection from the Tests assembly.
        internal void ConfigureForTests(int minutesPerHour, int hoursPerDay, int daysPerSeason,
            int seasonsPerYear, string[] seasonNames, float secondsPerGameMinute)
        {
            this.minutesPerHour = minutesPerHour;
            this.hoursPerDay = hoursPerDay;
            this.daysPerSeason = daysPerSeason;
            this.seasonsPerYear = seasonsPerYear;
            this.seasonNames = seasonNames;
            this.secondsPerGameMinute = secondsPerGameMinute;
        }

        private void OnValidate()
        {
            // Prevents a designer editing seasonsPerYear from silently leaving stale or missing
            // names that would otherwise only surface as an out-of-range failure at runtime.
            if (seasonNames == null) return;
            if (seasonNames.Length == seasonsPerYear) return;

            var resized = new string[seasonsPerYear];
            for (int i = 0; i < resized.Length; i++)
                resized[i] = i < seasonNames.Length ? seasonNames[i] : $"Season {i + 1}";
            seasonNames = resized;
        }
    }
}
