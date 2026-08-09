

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class Position : StructuredMessage
  {
    [StructuredMessage.KeyName("Device")]
    public string Device;
    [StructuredMessage.KeyName("PositionName")]
    public string PositionName;
  }
}
