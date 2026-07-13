using System;

namespace ShadowsOfTheSpire.Core.Time
{
    /// Immutable calendar snapshot derived from a raw elapsed-minute counter and a
    /// CalendarConfig. Kept as a plain struct with no UnityEngine dependency so it is cheap to
    /// pass around and trivial to assert against in Edit Mode tests without constructing any
    /// Unity object.
    public readonly struct GameTime : IEquatable<GameTime>, IComparable<GameTime>
    {
        public long TotalElapsedMinutes { get; }
        public int Minute { get; }
        public int Hour { get; }
        public int Day { get; }
        public int Season { get; }
        public int Year { get; }
        public string SeasonName { get; }

        internal GameTime(long totalElapsedMinutes, CalendarConfig calendar)
        {
            if (calendar == null) throw new ArgumentNullException(nameof(calendar));
            if (totalElapsedMinutes < 0) throw new ArgumentOutOfRangeException(nameof(totalElapsedMinutes));

            TotalElapsedMinutes = totalElapsedMinutes;

            long minutesIntoDay = totalElapsedMinutes % calendar.MinutesPerDay;
            Minute = (int)(minutesIntoDay % calendar.MinutesPerHour);
            Hour = (int)(minutesIntoDay / calendar.MinutesPerHour);

            long totalDays = totalElapsedMinutes / calendar.MinutesPerDay;
            Day = (int)(totalDays % calendar.DaysPerSeason);

            long totalSeasons = totalDays / calendar.DaysPerSeason;
            Season = (int)(totalSeasons % calendar.SeasonsPerYear);

            Year = (int)(totalSeasons / calendar.SeasonsPerYear);

            SeasonName = calendar.GetSeasonName(Season);
        }

        public bool Equals(GameTime other) => TotalElapsedMinutes == other.TotalElapsedMinutes;
        public override bool Equals(object obj) => obj is GameTime other && Equals(other);
        public override int GetHashCode() => TotalElapsedMinutes.GetHashCode();
        public int CompareTo(GameTime other) => TotalElapsedMinutes.CompareTo(other.TotalElapsedMinutes);

        public static bool operator ==(GameTime left, GameTime right) => left.Equals(right);
        public static bool operator !=(GameTime left, GameTime right) => !left.Equals(right);
        public static bool operator <(GameTime left, GameTime right) => left.CompareTo(right) < 0;
        public static bool operator >(GameTime left, GameTime right) => left.CompareTo(right) > 0;
        public static bool operator <=(GameTime left, GameTime right) => left.CompareTo(right) <= 0;
        public static bool operator >=(GameTime left, GameTime right) => left.CompareTo(right) >= 0;

        public override string ToString() =>
            $"Year {Year + 1}, {SeasonName} Day {Day + 1}, {Hour:D2}:{Minute:D2}";
    }
}
