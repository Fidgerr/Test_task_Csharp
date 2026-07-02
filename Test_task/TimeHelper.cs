using System;
using System.Globalization;

namespace TrainSchedule
{
    public static class TimeHelper
    {
        private const string TimeFormat = "HH:mm";

        public static bool TryParseTime(string input, out DateTime result)
        {
            return DateTime.TryParseExact(input, TimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result);
        }

        public static string FormatTime(DateTime time)
        {
            return time.ToString(TimeFormat);
        }
    }
}
