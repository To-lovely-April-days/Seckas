using BioFoundry.ApplicationManager.Datas;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class JobDataExtensions
    {
        public static string GetRowRunId(this string[] row)
        {
            return GetRowDataIfAny(row, "RunId");
        }

        public static string GetRowStartTime(this string[] row)
        {
            return GetRowDataIfAny(row, "StartTime");
        }

        public static string GetRowCreationDate(this string[] row)
        {
            return GetRowDataIfAny(row, "CreationDate");
        }

        private static string GetRowDataIfAny(string[] row, string header)
        {
            int num = JobData.Headers.IndexOf(header);
            if (num != -1)
            {
                return row[num];
            }
            return null;
        }
    }
}
