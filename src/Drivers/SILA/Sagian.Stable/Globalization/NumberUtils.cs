// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Globalization.NumberUtils
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Globalization;

namespace Sagian.Stable.Globalization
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
