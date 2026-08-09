
using BeckmanCoulter.NetSILAS.Messages;
using System;
using System.Linq;
using System.Xml.Linq;
using Sa = BeckmanCoulter.NetSILAS.Messages;
namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class ReadBarcodeSettings : XMLStructuredMessage
  {
    public const string MAX_SPEED_KEY = "Max Speed";
    public const string RAMP_SPEED_KEY = "Ramp Speed";
    public const string BARCODE_READER_RETRIES_KEY = "Barcode Reader Retries";
    public const string LOG_FAILED_ATTEMPTS_KEY = "Log Failed Attempts?";
    public const int DEFAULT_BARCODE_READER_RETRIES = 5;
    public const bool DEFAULT_LOG_FAILED_ATTEMPTS = false;

    public int MaxSpeed
    {
      get
      {
                Sa.Data data = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Max Speed")).FirstOrDefault<Sa.Data>();
        return data == null ? 100 : (int) (XElement) data;
      }
      set
      {
        Decimal maxSpeed = (Decimal) this.MaxSpeed;
        if (!((Decimal) value != maxSpeed))
          return;
        this.Message.SetValue("Max Speed", value.ToString());
        this.FirePropertyChanged(nameof (MaxSpeed));
      }
    }

    public int RampSpeed
    {
      get
      {
                Sa.Data data = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Ramp Speed")).FirstOrDefault<Sa.Data>();
        return data == null ? 100 : (int) (XElement) data;
      }
      set
      {
        Decimal rampSpeed = (Decimal) this.RampSpeed;
        if (!((Decimal) value != rampSpeed))
          return;
        this.Message.SetValue("Ramp Speed", value.ToString());
        this.FirePropertyChanged(nameof (RampSpeed));
      }
    }

    public int BarcodeReaderRetries
    {
      get
      {
                Sa.Data barcodeReaderRetries = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Barcode Reader Retries")).FirstOrDefault<Sa.Data>();
        if (barcodeReaderRetries != null)
          return (int) (XElement) barcodeReaderRetries;
        this.Message.SetValue("Barcode Reader Retries", 5.ToString());
        return 5;
      }
      set
      {
        int barcodeReaderRetries = this.BarcodeReaderRetries;
        if (value == barcodeReaderRetries)
          return;
        this.Message.SetValue("Barcode Reader Retries", value.ToString());
        this.FirePropertyChanged(nameof (BarcodeReaderRetries));
      }
    }

    public bool LogFailedAttempts
    {
      get
      {
                Sa.Data logFailedAttempts = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Log Failed Attempts?")).FirstOrDefault<Sa.Data>();
        if (logFailedAttempts != null)
          return (bool) (XElement) logFailedAttempts;
        this.Message.SetValue("Log Failed Attempts?", false.ToString());
        return false;
      }
      set
      {
        bool logFailedAttempts = this.LogFailedAttempts;
        if (value == logFailedAttempts)
          return;
        this.Message.SetValue("Log Failed Attempts?", value.ToString());
        this.FirePropertyChanged(nameof (LogFailedAttempts));
      }
    }

    public ReadBarcodeSettings(Message msg)
      : base(msg)
    {
    }
  }
}
