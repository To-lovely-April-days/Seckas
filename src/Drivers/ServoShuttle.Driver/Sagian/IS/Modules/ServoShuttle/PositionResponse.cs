
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class PositionResponse : AddressedMessage
  {
    [StructuredMessage.KeyName("Error?")]
    private string _Error;
    [StructuredMessage.KeyName("Error Description")]
    public string ErrorDescription;
    [StructuredMessage.KeyName("Found Device?")]
    private string _FoundDevice;
    [StructuredMessage.KeyName("Device")]
    public string Device;
    [StructuredMessage.KeyName("Grip")]
    public string Grip;
    [StructuredMessage.KeyName("Labware")]
    public LabwareResponse Labware;

    public bool Error
    {
      get => this._Error == true.ToString();
      set => this._Error = value.ToString();
    }

    public bool FoundDevice
    {
      get => this._FoundDevice == true.ToString();
      set => this._FoundDevice = value.ToString();
    }
  }
}
