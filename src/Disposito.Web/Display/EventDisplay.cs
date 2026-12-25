using System.Globalization;
using Disposito.SharedKernel.Contracts.Events;

namespace Disposito.Web.Display;

public static class EventDisplay
{
    extension(EventResponse src)
    {
        /// <summary>
        /// Days of the event without repeating what they share, such as 24 – 26 Dec 2026
        /// </summary>
        public string Dates
        {
            get
            {
                var start = src.StartDate;
                var end = src.LastDay;

                if (start == end)
                    return Format(start, "d MMM yyyy");

                var startFormat =
                    start.Year != end.Year ? "d MMM yyyy"
                    : start.Month != end.Month ? "d MMM"
                    : "%d";

                return $"{Format(start, startFormat)} – {Format(end, "d MMM yyyy")}";
            }
        }

        // An event without an end lasts for a single day.
        public DateOnly LastDay => src.EndDate ?? src.StartDate;
    }

    private static string Format(DateOnly date, string format) =>
        date.ToString(format, CultureInfo.InvariantCulture);
}
