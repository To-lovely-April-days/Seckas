

using System;
using System.Globalization;

namespace Sagian.IS.Modules.ServoShuttle
{
  public abstract class Utils
  {
    public static int StrToInt(string str, int defaultValue)
    {
      int num;
      return !Utils.StrToInt(str, out num) ? defaultValue : num;
    }

    public static bool StrToInt(string str, out int value)
    {
      double result;
      if (double.TryParse(str, NumberStyles.Integer, (IFormatProvider) null, out result))
      {
        value = (int) result;
        return true;
      }
      value = 0;
      return false;
    }

    public static double StrToFloat(string str, double defaultValue)
    {
      double num;
      return !Utils.StrToFloat(str, out num) ? defaultValue : num;
    }

    public static bool StrToFloat(string str, out double value)
    {
      double result;
      if (double.TryParse(str, NumberStyles.Float, (IFormatProvider) null, out result))
      {
        value = result;
        return true;
      }
      value = 0.0;
      return false;
    }
  }
}
