
using Sagian.SILAS2005;
using System;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class ReadBarcode_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("Max Speed")]
    private string _MaxSpeed = "";
    [StructuredMessage.KeyName("Ramp Speed")]
    private string _RampSpeed = "";
    [StructuredMessage.KeyName("Barcode Reader Retries")]
    private string _BarcodeReaderRetries = "";
    [StructuredMessage.KeyName("Log Failed Attempts?")]
    private string _LogFailedAttempts = "False";
    [StructuredMessage.KeyName("COM Port")]
    private string _COMPort = "";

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

    public int BarcodeReaderRetries
    {
      get => Math.Max(0, Math.Min(20, Utils.StrToInt(this._BarcodeReaderRetries, 1)));
      set => this._BarcodeReaderRetries = value.ToString();
    }

    public bool LogFailedAttempts
    {
      get => this._LogFailedAttempts.Equals("True", StringComparison.CurrentCultureIgnoreCase);
      set => this._LogFailedAttempts = value.ToString();
    }

    public string COMPort
    {
      get => this._COMPort;
      set => this._COMPort = value;
    }
  }
}
