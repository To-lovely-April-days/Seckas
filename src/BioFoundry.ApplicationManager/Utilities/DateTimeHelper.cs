using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    internal static class DateTimeHelper
    {
        public static string ConvertDateTimeToNewFormatIfPossible(string dateTime, string currentDateTimeFormat, string newDateTimeFormat)
        {
            if (string.IsNullOrWhiteSpace(dateTime))
            {
                return dateTime;
            }
            DateTime dateTime2;
            if (DateTime.TryParseExact(dateTime, currentDateTimeFormat, null, DateTimeStyles.None, out dateTime2))
            {
                return dateTime2.ToString(newDateTimeFormat);
            }
            DateTime dateTime3;
            if (DateTime.TryParse(dateTime, out dateTime3))
            {
                return dateTime3.ToString(newDateTimeFormat);
            }
            return dateTime;
        }
    }
}
