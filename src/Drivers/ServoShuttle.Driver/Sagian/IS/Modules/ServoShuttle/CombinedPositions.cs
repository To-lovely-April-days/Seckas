

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class CombinedPositions : StructuredMessage
  {
    [StructuredMessage.KeyName("Collection")]
    public PositionCollection Collection;
  }
}
