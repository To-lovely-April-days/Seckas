
using Sagian.SILAS2005;
using System.Collections.Generic;

namespace Sagian.IS.Modules.CustomLengthShuttle
{
  public static class MessageListExtensions
  {
    public static IEnumerable<T> Enumerable<T>(this ZeroBasedMessageList list) where T : StructuredMessage
    {
      for (int i = 0; i < list.Count; ++i)
        yield return (T) StructuredMessage.LoadFrom(list[i], typeof (T));
    }

    public static IEnumerable<T> Enumerable<T>(this OneBasedMessageList list) where T : StructuredMessage
    {
      for (int i = 1; i <= list.Count; ++i)
        yield return (T) StructuredMessage.LoadFrom(list[i], typeof (T));
    }
  }
}
