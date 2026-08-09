
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class Labware : StructuredMessage
  {
    [StructuredMessage.KeyName("ID")]
    public string ID;
    [StructuredMessage.KeyName("LabwareClass")]
    public string Class;
    [StructuredMessage.KeyName("LabwareName")]
    public string Name;
  }
}
