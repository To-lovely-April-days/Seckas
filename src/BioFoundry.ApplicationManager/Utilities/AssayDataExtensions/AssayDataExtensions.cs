using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities.AssayDataExtensions
{
    public static class AssayDataExtensions
    {
        private const int RunIdColumnIndex = 3;

        private const int StartTimeColumnIndex = 5;

        private const int EndTimeColumnIndex = 12;

        public static string GetRowRunId(this string[] row)
        {
            return FetchRowValue(row, 3);
        }

        public static string GetRowStartTime(this string[] row)
        {
            return FetchRowValue(row, 5);
        }

        public static string GetRowEndTime(this string[] row)
        {
            return FetchRowValue(row, 12);
        }

        private static string FetchRowValue(string[] row, int index)
        {
            if (row != null && index <= row.Length)
            {
                return row[index];
            }
            return null;
        }
    }
}
