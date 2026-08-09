

using IntegratedSolutionsNet60.UI.WPF.Converters;
using Sagian.IS.Modules.ServoShuttle.Model;
using Sagian.SILAS2005;
using System;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class Configuration : StructuredMessage
  {
    public const string DEFAULT_COMPORT = "COM2";
    public const string DEFAULT_MAXSPEED = "100";
    public const string DEFAULT_RAMPSPEED = "100";
    public const string DEFAULT_ALWAYSREADBARCODE = "True";
    public const string DEFAULT_BARCODEREADERRETRIES = "3";
    public const double DEFAULT_LENGTH = 0.0;
    public const string DEFAULT_LANDSCAPE = "False";
    public const double MAXIMUM_MAXSPEED = 100.0;
    public const double MINIMUM_MAXSPEED = 10.0;
    public const double MAXIMUM_RAMPSPEED = 100.0;
    public const double MINIMUM_RAMPSPEED = 10.0;
    public const string DEFAULT_BARCODEREADERSETTING = "When passing reader";
    public const string DEFAULT_BIOMEKADDLABWARESCRIPT = "Set Helper = CreateObject(\"FXHelper.Helper\") \n Positions(\"{0}\").AddLabware(Helper.GetOrCreateLabware(\"{1}\",\"{2}\",\"{3}\",World)) \n World.Devices.Pipettor1.SavePodPositions";
    public const string DEFAULT_BIOMEKREMOVELABWARESCRIPT = "while Positions(\"{0}\").StackDepth > 0 \n Positions(\"{0}\").RemoveLabware \n wend";
    private static DescriptiveEnumConverter enumConverter = new DescriptiveEnumConverter(typeof (BarcodeReaderSetting));
    [StructuredMessage.KeyName("Com Port")]
    private string _ComPort = "COM2";
    [StructuredMessage.KeyName("Max Speed")]
    private string _MaxSpeed = "100";
    [StructuredMessage.KeyName("Ramp Speed")]
    private string _RampSpeed = "100";
    [StructuredMessage.KeyName("Barcode Read Setting")]
    public string _BarcodeReaderSetting = "When passing reader";
    [StructuredMessage.KeyName("Always Replace Barcode?")]
    private string _AlwaysReplaceBarcode = false.ToString();
    [StructuredMessage.KeyName("Barcode Reader Retries")]
    private string _BarcodeReaderRetries = "3";
    [StructuredMessage.KeyName("Log Failed Attempts?")]
    private string _LogFailedAttempts = "False";
    [StructuredMessage.KeyName("Length")]
    private string _Length = 0.0.ToString();
    [StructuredMessage.KeyName("Landscape?")]
    private string _Landscape = "False";
    [StructuredMessage.KeyName("Home On Left")]
    private string _HomeOnLeft = "False";
    [StructuredMessage.KeyName("Positions")]
    public KeeperShuttlePositions Positions;
    [StructuredMessage.KeyName("TimeEstimates")]
    private TimeEstimates _TimeEstimates = new TimeEstimates();
    [StructuredMessage.KeyName("UnlinkedDevices")]
    private OneBasedValueList _UnlinkedDevices = new OneBasedValueList();
    [StructuredMessage.KeyName("Biomek Add Labware Script")]
    private string _BiomekAddLabwareScript = "";
    [StructuredMessage.KeyName("Biomek Remove Labware Script")]
    private string _BiomekRemoveLabwareScript = "";
    [StructuredMessage.KeyName("Shuttle Plugin Response Timeout")]
    private string _ShuttlePluginResponseTimeout = "5000";
    [StructuredMessage.KeyName("Biomeks Needing Labware Scripts")]
    public ZeroBasedValueList BiomeksNeedingLabwareScripts = new ZeroBasedValueList();
    [StructuredMessage.KeyName("Pipetting and Delidding Device")]
    public string PipettingDeliddingDevice = string.Empty;

    public string ComPort
    {
      get => this._ComPort;
      set => this._ComPort = value;
    }

    public int MaxSpeed
    {
      get => Math.Max(1, Math.Min(100, (int) Utils.StrToFloat(this._MaxSpeed, 100.0)));
      set => this._MaxSpeed = value.ToString();
    }

    public int RampSpeed
    {
      get => Math.Max(1, Math.Min(100, (int) Utils.StrToFloat(this._RampSpeed, 100.0)));
      set => this._RampSpeed = value.ToString();
    }

    public BarcodeReaderSetting BarcodeReaderSetting
    {
      get => (BarcodeReaderSetting) Configuration.enumConverter.ConvertFrom((object) this._BarcodeReaderSetting);
      set => this._BarcodeReaderSetting = (string) Configuration.enumConverter.ConvertTo((object) value, typeof (string));
    }

    public bool AlwaysReplaceBarcode
    {
      get => this._AlwaysReplaceBarcode == true.ToString();
      set => this._AlwaysReplaceBarcode = value.ToString();
    }

    public int BarcodeReaderRetries
    {
      get => Math.Max(0, Math.Min(20, (int) Utils.StrToFloat(this._BarcodeReaderRetries, 1.0)));
      set => this._BarcodeReaderRetries = value.ToString();
    }

    public bool LogFailedAttempts
    {
      get => this._LogFailedAttempts.Equals("True", StringComparison.CurrentCultureIgnoreCase);
      set => this._LogFailedAttempts = value.ToString();
    }

    public double Length
    {
      get => Math.Max(0.0, Utils.StrToFloat(this._Length, 0.0));
      set => this._Length = value.ToString();
    }

    public bool Landscape
    {
      get => this._Landscape == true.ToString();
      set => this._Landscape = value.ToString();
    }

    public bool HomeOnLeft
    {
      get => this._HomeOnLeft == true.ToString();
      set => this._HomeOnLeft = value.ToString();
    }

    public TimeEstimates TimeEstimates
    {
      get => this._TimeEstimates;
      set => this._TimeEstimates = value;
    }

    public OneBasedValueList UnlinkedDevices
    {
      get => this._UnlinkedDevices;
      set => this._UnlinkedDevices = value;
    }

    public string BiomekAddLabwareScript
    {
      get
      {
        if (string.IsNullOrEmpty(this._BiomekAddLabwareScript.Trim()))
          this._BiomekAddLabwareScript = "Set Helper = CreateObject(\"FXHelper.Helper\") \n Positions(\"{0}\").AddLabware(Helper.GetOrCreateLabware(\"{1}\",\"{2}\",\"{3}\",World)) \n World.Devices.Pipettor1.SavePodPositions";
        return this._BiomekAddLabwareScript;
      }
      set => this._BiomekAddLabwareScript = value;
    }

    public string BiomekRemoveLabwareScript
    {
      get
      {
        if (string.IsNullOrEmpty(this._BiomekRemoveLabwareScript.Trim()))
          this._BiomekRemoveLabwareScript = "while Positions(\"{0}\").StackDepth > 0 \n Positions(\"{0}\").RemoveLabware \n wend";
        return this._BiomekRemoveLabwareScript;
      }
      set => this._BiomekRemoveLabwareScript = value;
    }

    public int ShuttlePluginResponseTimeout
    {
      get => (int) Utils.StrToFloat(this._ShuttlePluginResponseTimeout, 5000.0);
      set => this._ShuttlePluginResponseTimeout = value.ToString();
    }
  }
}
