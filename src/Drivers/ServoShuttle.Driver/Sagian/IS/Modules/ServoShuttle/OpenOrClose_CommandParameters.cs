
using Sagian.SILAS2005;
using System;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class OpenOrClose_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("Get?")]
    private string _IsGetting;
    [StructuredMessage.KeyName("Position")]
    private string _Position;
    [StructuredMessage.KeyName("LabwarePosition")]
    public string LabwarePosition;
    [StructuredMessage.KeyName("Speed")]
    private string _MaxSpeedOverride;
    [StructuredMessage.KeyName("RampDownSpeed")]
    private string _RampSpeedOverride;
    [StructuredMessage.KeyName("AdjustSpeed")]
    private string _MaxSpeedIncOverride;
    [StructuredMessage.KeyName("AdjustRamp")]
    private string _RampSpeedIncOverride;
    [StructuredMessage.KeyName("Expected Barcode")]
    private string _ExpectedBarcode = "";
    [StructuredMessage.KeyName("ReadBarcodeAtShuttle?")]
    private string _ReadBarcode = "";

    public bool IsGetting => this._IsGetting.Equals("True", StringComparison.CurrentCultureIgnoreCase);

    public string Position => this._Position;

    public int MaxSpeedOverride
    {
      get => Math.Max(1, Math.Min(100, Utils.StrToInt(this._MaxSpeedOverride, 100)));
      set => this._MaxSpeedOverride = value.ToString();
    }

    public bool HasMaxSpeedOverride => !string.IsNullOrEmpty(this._MaxSpeedOverride);

    public int RampSpeedOverride
    {
      get => Math.Max(1, Math.Min(100, Utils.StrToInt(this._RampSpeedOverride, 100)));
      set => this._RampSpeedOverride = value.ToString();
    }

    public bool HasRampSpeedOverride => !string.IsNullOrEmpty(this._RampSpeedOverride);

    public int MaxSpeedIncOverride
    {
      get => Math.Max(-99, Math.Max(99, Utils.StrToInt(this._MaxSpeedIncOverride, 0)));
      set => this._MaxSpeedIncOverride = value.ToString();
    }

    public bool HasMaxSpeedIncOverride => !string.IsNullOrEmpty(this._RampSpeedIncOverride);

    public int RampSpeedIncOverride
    {
      get => Math.Max(-99, Math.Min(99, Utils.StrToInt(this._RampSpeedIncOverride, 0)));
      set => this._RampSpeedIncOverride = value.ToString();
    }

    public string ExpectedBarcode
    {
      get => this._ExpectedBarcode;
      set => this._ExpectedBarcode = value;
    }

    public bool HasRampSpeedIncOverride => !string.IsNullOrEmpty(this._RampSpeedIncOverride);

    public bool HasReadBarcodeOverride => !string.IsNullOrEmpty(this._ReadBarcode);

    public bool ReadBarcode
    {
      get => this._ReadBarcode.Equals("True", StringComparison.CurrentCultureIgnoreCase);
      set => this._ReadBarcode = value.ToString();
    }
  }
}
