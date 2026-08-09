 
using System;
using System.Globalization;

namespace Sagian.Serialization
{
  public class NumberUtils
  {
    private const string INVALID = ":";

    public static string CurrentToInvariant(string s)
    {
      double result;
      return double.TryParse(s, NumberStyles.Number, (IFormatProvider) CultureInfo.CurrentCulture, out result) ? result.ToString((IFormatProvider) CultureInfo.InvariantCulture) : ":" + s;
    }

    public static string InvariantToCurrent(string s) => NumberUtils.InvariantToCurrent(s, (string) null);

    public static string InvariantToCurrent(string s, string userString)
    {
      if (s.StartsWith(":"))
        return s.Substring(":".Length);
      double result1;
      if (!double.TryParse(s, NumberStyles.Number, (IFormatProvider) CultureInfo.InvariantCulture, out result1))
        return s;
      double result2;
      return userString != null && double.TryParse(userString, NumberStyles.Number, (IFormatProvider) CultureInfo.CurrentCulture, out result2) && result2 == result1 ? userString : result1.ToString((IFormatProvider) CultureInfo.CurrentCulture);
    }
  }
}
