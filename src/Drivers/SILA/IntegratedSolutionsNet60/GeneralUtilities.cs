using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public abstract class GeneralUtilities
    {
        private GeneralUtilities()
        {
        }

        public static int ConvertToInt32(object value)
        {
            if (value == null)
            {
                throw new InvalidCastException("Cannot convert a null value to an Int32.");
            }
            int result;
            if (value is int)
            {
                result = (int)value;
            }
            else
            {
                int num;
                if (!GeneralUtilities.TryParseInt(value.ToString(), out num))
                {
                    throw new InvalidCastException(string.Format("Cannot convert from {0} to an Int32.", value.GetType()));
                }
                result = num;
            }
            return result;
        }

        public static bool TryParseInt(string value, out int result)
        {
            result = -1;
            bool result2;
            if (value == null)
            {
                result2 = false;
            }
            else
            {
                double a;
                bool flag = double.TryParse(value, NumberStyles.Integer, null, out a);
                if (flag)
                {
                    try
                    {
                        result = checked((int)Math.Round(a));
                    }
                    catch (OverflowException ex)
                    {
                        return false;
                    }
                }
                result2 = flag;
            }
            return result2;
        }

        public static string ToNonNullString(string source)
        {
            string result;
            if (source == null)
            {
                result = "";
            }
            else
            {
                result = source;
            }
            return result;
        }

        public static string ToNonNullTrimmedString(string source)
        {
            string result;
            if (source == null)
            {
                result = "";
            }
            else
            {
                result = source.Trim();
            }
            return result;
        }
    }
}
