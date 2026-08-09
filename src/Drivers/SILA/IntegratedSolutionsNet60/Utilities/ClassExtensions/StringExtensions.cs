using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Utilities.ClassExtensions
{
    public static class StringExtensions
    {
        public static bool TryParseInt(this string value, out int result)
        {
            return GeneralUtilities.TryParseInt(value, out result);
        }

        public static string ToNonNullString(this string source)
        {
            return GeneralUtilities.ToNonNullString(source);
        }

        public static string ToNonNullTrimmedString(this string source)
        {
            return GeneralUtilities.ToNonNullTrimmedString(source);
        }
    }
}
