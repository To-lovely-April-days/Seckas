 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public static class FirmwareVersionChecker
  {
    public static readonly int VERSION_1_4_0 = FirmwareVersionChecker.CompressVersion(1, 4, 0);
    public static readonly int VERSION_1_3_5 = FirmwareVersionChecker.CompressVersion(1, 3, 5);
    public static readonly int VERSION_PRODUCTION = FirmwareVersionChecker.VERSION_1_3_5;

    public static bool IsVersionGreaterOrEqual(string versionStr, int versionToCompare) => FirmwareVersionChecker.ParseVersion(versionStr) >= versionToCompare;

    private static int ParseVersion(string versionStr)
    {
      try
      {
        versionStr = versionStr.Remove(0, 14);
        versionStr = versionStr.Remove(versionStr.IndexOf(","));
        char[] separator = new char[1]{ '.' };
        string[] strArray = versionStr.Split(separator, 3);
        return FirmwareVersionChecker.CompressVersion(int.Parse(strArray[0]), int.Parse(strArray[1]), int.Parse(strArray[2]));
      }
      catch (FormatException ex)
      {
        return 0;
      }
      catch (ArgumentOutOfRangeException ex)
      {
        return 0;
      }
    }

    public static int CompressVersion(int major, int minor, int build) => major * 100000 + minor * 1000 + build;
  }
}
