using System.Runtime.CompilerServices;

// Lets Edit Mode tests configure a CalendarConfig instance directly (see
// CalendarConfig.ConfigureForTests) instead of poking private serialized fields via reflection.
[assembly: InternalsVisibleTo("ShadowsOfTheSpire.Core.Tests")]
