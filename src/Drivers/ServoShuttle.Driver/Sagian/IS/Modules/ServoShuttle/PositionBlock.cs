

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class PositionBlock : StructuredMessage
  {
    [StructuredMessage.KeyName("Positions")]
    public Positions Positions;
  }
}
