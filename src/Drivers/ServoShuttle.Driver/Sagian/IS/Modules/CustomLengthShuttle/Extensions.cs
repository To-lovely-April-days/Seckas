
using Sagian.IS.Modules.ServoShuttle;
using Sagian.SILAS2005;
using System.Collections.Generic;

namespace Sagian.IS.Modules.CustomLengthShuttle
{
  public static class Extensions
  {
    public static IEnumerable<PositionBlock> ToEnumerable(
      this PositionCollection collection)
    {
      for (int x = 0; x < collection.Count; ++x)
      {
        if (collection[x] == null)
          yield return (PositionBlock) null;
        else
          yield return (PositionBlock) StructuredMessage.LoadFrom(collection[x], typeof (PositionBlock));
      }
    }

    public static IEnumerable<Position> ToEnumerable(this Positions positions)
    {
      for (int x = 0; x < positions.Count; ++x)
        yield return (Position) StructuredMessage.LoadFrom(positions[x], typeof (Position));
    }
  }
}
