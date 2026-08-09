
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class TimeEstimates : StructuredMessage
  {
    [StructuredMessage.KeyName("CommandDefaultsInMs")]
    private CommandDefaultsInMs _CommandDefaultsInMs = new CommandDefaultsInMs();

    public CommandDefaultsInMs CommandDefaultsInMs => this._CommandDefaultsInMs;
  }
}
