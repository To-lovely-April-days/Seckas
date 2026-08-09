
using Sagian.SILAS2005;
using System;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class Move_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("MaxSpeed")]
    private string _MaxSpeed = "";
    [StructuredMessage.KeyName("RampSpeed")]
    private string _RampSpeed = "";
    [StructuredMessage.KeyName("ReadBarcode")]
    private string _ReadBarcode;
    [StructuredMessage.KeyName("BarcodeReaderRetries")]
    private string _BarcodeReaderRetries = "";
    [StructuredMessage.KeyName("Position")]
    private KeeperShuttlePosition _Position;

    public int MaxSpeed
    {
      get => Math.Max(1, Math.Min(100, Utils.StrToInt(this._MaxSpeed, 100)));
      set => this._MaxSpeed = value.ToString();
    }

    public int RampSpeed
    {
      get => Math.Max(1, Math.Min(100, Utils.StrToInt(this._RampSpeed, 100)));
      set => this._RampSpeed = value.ToString();
    }

    public bool ReadBarcode
    {
      get => this._ReadBarcode == true.ToString();
      set => this._ReadBarcode = value.ToString();
    }

    public int BarcodeReaderRetries
    {
      get => Math.Max(0, Math.Min(20, Utils.StrToInt(this._BarcodeReaderRetries, 1)));
      set => this._BarcodeReaderRetries = value.ToString();
    }

    public KeeperShuttlePosition Position
    {
      get => this._Position;
      set => this._Position = value;
    }
  }
}
