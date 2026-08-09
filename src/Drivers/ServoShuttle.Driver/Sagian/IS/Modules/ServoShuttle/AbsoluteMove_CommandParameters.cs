

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class AbsoluteMove_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("CMs")]
    private string _CMs = "0.0";
    [StructuredMessage.KeyName("Speed")]
    private string _Speed = "100";
    [StructuredMessage.KeyName("COM Port")]
    private string _COMPort = "";
    [StructuredMessage.KeyName("Associated Position")]
    private string _AssociatedPosition = "";

    public double CMs
    {
      get => Utils.StrToFloat(this._CMs, 0.0);
      set => this._CMs = value.ToString();
    }

    public int Speed
    {
      get => Utils.StrToInt(this._Speed, 100);
      set => this._Speed = value.ToString();
    }

    public string COMPort
    {
      get => this._COMPort;
      set => this._COMPort = value;
    }

    public string AssociatedPosition
    {
      get => this._AssociatedPosition;
      set => this._AssociatedPosition = value;
    }
  }
}
