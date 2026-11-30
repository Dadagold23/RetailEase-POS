using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class DateTimeHelper
    {
        public static DateTime EPOCH = new DateTime(1970, 1, 1, 0, 0, 0, 0);

        public static long CurrentEpochTime
        {
            get
            {
                return (long)DateTime.UtcNow.Subtract(DateTimeHelper.EPOCH).TotalMilliseconds;
            }
        }

        public static long GetEpochTimeFromDateTime(DateTime datetime)
        {
            return (long)datetime.Subtract(DateTimeHelper.EPOCH).TotalMilliseconds;
        }

        public static long GetEpochTimeFromDateTime(TimeSpan timespan)
        {
            return DateTimeHelper.GetEpochTimeFromDateTime(DateTime.UtcNow.Add(timespan));
        }

        public static DateTime ConvertUTCToLocal(DateTime utc, string timeZone)
        {
            var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            return TimeZoneInfo.ConvertTimeFromUtc(utc, timeZoneInfo);
        }
    }
}
