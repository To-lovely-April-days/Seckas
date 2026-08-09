
using Sagian.SILAS2005;
using System.Collections.Generic;

namespace Sagian.IS.Modules.CustomLengthShuttle
{
  public static class ValueListExtensions
  {
    public static IEnumerable<string> Enumerable(this OneBasedValueList list) => ValueListExtensions.GetUnlinkedDevices(list);

    private static IEnumerable<string> GetUnlinkedDevices(OneBasedValueList list)
    {
      for (int i = 1; i <= list.Count; ++i)
        yield return list[i];
    }

    public static IEnumerable<string> Enumerable(this ZeroBasedValueList list) => ValueListExtensions.GetUnlinkedDevices(list);

    private static IEnumerable<string> GetUnlinkedDevices(ZeroBasedValueList list)
    {
      for (int i = 0; i < list.Count; ++i)
        yield return list[i];
    }
  }
}
