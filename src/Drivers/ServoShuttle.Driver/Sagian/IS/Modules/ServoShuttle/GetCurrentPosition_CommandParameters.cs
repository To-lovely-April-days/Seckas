
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class GetCurrentPosition_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("COM Port")]
    private string _COMPort = "";

    public string COMPort
    {
      get => this._COMPort;
      set => this._COMPort = value;
    }
  }
}
