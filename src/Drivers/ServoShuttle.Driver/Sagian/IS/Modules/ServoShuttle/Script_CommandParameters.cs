
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class Script_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("Labware")]
    public string Labware = "";
    [StructuredMessage.KeyName("PredictedActionCount")]
    public string PredictedActionCount = "1";
    [StructuredMessage.KeyName("Run While Enqueuing")]
    public string RunWhileEnqueuing = "True";
    [StructuredMessage.KeyName("Time")]
    public string Time = "500";
    [StructuredMessage.KeyName("Script")]
    public string Script = "";
    [StructuredMessage.KeyName("WarpFactor")]
    public string WarpFactor = "1";
  }
}
