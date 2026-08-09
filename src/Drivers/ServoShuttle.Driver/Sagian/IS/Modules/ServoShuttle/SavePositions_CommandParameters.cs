
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class SavePositions_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("Positions")]
    private ZeroBasedValueList _Positions = new ZeroBasedValueList();
    [StructuredMessage.KeyName("COM Port")]
    private string _COMPort = "";

    public ZeroBasedValueList Positions
    {
      get => this._Positions;
      set => this._Positions = value;
    }

    public string COMPort
    {
      get => this._COMPort;
      set => this._COMPort = value;
    }
  }
}
