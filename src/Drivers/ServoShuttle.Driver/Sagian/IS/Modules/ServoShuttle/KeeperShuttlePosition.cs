

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class KeeperShuttlePosition : StructuredMessage
  {
    [StructuredMessage.KeyName("DeviceName")]
    private string _DeviceName = "";
    [StructuredMessage.KeyName("Name")]
    private string _Name = " ";
    [StructuredMessage.KeyName("Distance")]
    private string _Distance = "0.0";
    [StructuredMessage.KeyName("Grip")]
    private string _Grip = " ";
    [StructuredMessage.KeyName("Index")]
    private string _Index = "0";
    [StructuredMessage.KeyName("Tested?")]
    private string _Tested = false.ToString();
    [StructuredMessage.KeyName("Locked?")]
    private string _Locked = false.ToString();
    [StructuredMessage.KeyName("Barcode Reader?")]
    private string _BarcodeReader = false.ToString();
    [StructuredMessage.KeyName("Movement Correction")]
    private string _MovementCorrection = "0";

    public string DeviceName
    {
      get => this._DeviceName;
      set => this._DeviceName = value;
    }

    public string Name
    {
      get => this._Name;
      set => this._Name = value;
    }

    public double Distance
    {
      get => Utils.StrToFloat(this._Distance, 0.0);
      set => this._Distance = value.ToString();
    }

    public string Grip
    {
      get => this._Grip;
      set => this._Grip = value;
    }

    public int Index
    {
      get => Utils.StrToInt(this._Index, 0);
      set => this._Index = value.ToString();
    }

    public bool Tested
    {
      get => this._Tested == true.ToString();
      set => this._Tested = value.ToString();
    }

    public bool Locked
    {
      get => this._Locked == true.ToString();
      set => this._Locked = value.ToString();
    }

    public bool BarcodeReader
    {
      get => this._BarcodeReader == true.ToString();
      set => this._BarcodeReader = value.ToString();
    }

    public double MovementCorrection
    {
      get => Utils.StrToFloat(this._MovementCorrection, 0.0);
      set => this._MovementCorrection = value.ToString();
    }
  }
}
