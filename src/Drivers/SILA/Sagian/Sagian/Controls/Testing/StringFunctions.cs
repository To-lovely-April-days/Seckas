
// Type: Sagian.Controls.Testing.StringFunctions




using Sagian.TestingFramework;
using System.Collections.Specialized;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class StringFunctions
  {
    public static bool ContainsCIS(StringCollection sc, string find) => StringFunctions.IndexOfCIS(sc, find) >= 0;

    public static int IndexOfCIS(StringCollection sc, string find)
    {
      for (int index = 0; index < sc.Count; ++index)
      {
        if (string.Compare(sc[index], find, true) == 0)
          return index;
      }
      return -1;
    }

    public static bool ContainsCIS(string[] sc, string find) => StringFunctions.IndexOfCIS(sc, find) >= 0;

    public static int IndexOfCIS(string[] sc, string find)
    {
      for (int index = 0; index < sc.Length; ++index)
      {
        if (string.Compare(sc[index], find, true) == 0)
          return index;
      }
      return -1;
    }
  }
}
