
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class InstallerTool : StructuredMessage
  {
    [StructuredMessage.KeyName("Combined Positions")]
    public CombinedPositions CombinedPositions;
  }
}
