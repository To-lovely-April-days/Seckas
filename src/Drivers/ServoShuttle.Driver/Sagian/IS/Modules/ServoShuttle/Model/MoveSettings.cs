
using BeckmanCoulter.NetSILAS.Messages;
using System;
using System.Linq;
using System.Xml.Linq;
using Sa = BeckmanCoulter.NetSILAS.Messages;
namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class MoveSettings : XMLStructuredMessage
  {
    public const string KEY_SELECTED_POSITION = "Position";
    public const string KEY_MAX_SPEED = "MaxSpeed";
    public const string KEY_RAMP_SPEED = "RampSpeed";
    public const string KEY_READ_BARCODE = "ReadBarcode";
    public const string KEY_BARCODE_READER_RETRIES = "BarcodeReaderRetries";
    public const int DEFAULT_BARCODE_READER_RETRIES = 5;
    private ConfigModel _config;
    private bool _IsActionConfiguration;
    private PositionList _AvailablePositions;
    private ShuttlePosition _Position;

    public bool IsReadOnly => true;

    public bool IsActionConfiguration
    {
      get => this._IsActionConfiguration;
      set
      {
        if (this._IsActionConfiguration == value)
          return;
        this._IsActionConfiguration = value;
        this.FirePropertyChanged(nameof (IsActionConfiguration));
      }
    }

    public PositionList AvailablePositions
    {
      get => this._AvailablePositions;
      set
      {
        this._AvailablePositions = new PositionList(this._config);
        foreach (ShuttlePosition shuttlePosition in (MessageList<ShuttlePosition>) value)
        {
          if (shuttlePosition.IsTested && shuttlePosition.Distance >= 0.0 && shuttlePosition.Distance <= this._config.Length)
            this._AvailablePositions.Add(shuttlePosition);
        }
        this.FirePropertyChanged(nameof (AvailablePositions));
      }
    }

    public ShuttlePosition Position
    {
      get
      {
        if (this._Position == null)
        {
          this._Position = new ShuttlePosition(this._config);
          this.Message.SetMessage(nameof (Position), this._Position.Message);
        }
        return this._Position;
      }
      set
      {
        this.Message.SetMessage(nameof (Position), value.Message);
        value.Config = this._config;
        this._Position = value;
        this.FirePropertyChanged(nameof (Position));
      }
    }

    public int MaxSpeed
    {
      get
      {
                Sa.Data maxSpeed = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (MaxSpeed))).FirstOrDefault<Sa.Data>();
        if (maxSpeed != null)
          return (int) (XElement) maxSpeed;
        this.Message.SetValue(nameof (MaxSpeed), 100.ToString());
        return 100;
      }
      set
      {
        Decimal maxSpeed = (Decimal) this.MaxSpeed;
        if (!((Decimal) value != maxSpeed))
          return;
        this.Message.SetValue(nameof (MaxSpeed), value.ToString());
        this.FirePropertyChanged(nameof (MaxSpeed));
      }
    }

    public int RampSpeed
    {
      get
      {
                Sa.Data rampSpeed = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (RampSpeed))).FirstOrDefault<Sa.Data>();
        if (rampSpeed != null)
          return (int) (XElement) rampSpeed;
        this.Message.SetValue(nameof (RampSpeed), 100.ToString());
        return 100;
      }
      set
      {
        Decimal rampSpeed = (Decimal) this.RampSpeed;
        if (!((Decimal) value != rampSpeed))
          return;
        this.Message.SetValue(nameof (RampSpeed), value.ToString());
        this.FirePropertyChanged(nameof (RampSpeed));
      }
    }

    public bool ReadBarcode
    {
      get
      {
                Sa.Data readBarcode = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (ReadBarcode))).FirstOrDefault<Sa.Data>();
        if (readBarcode != null)
          return (bool) (XElement) readBarcode;
        this.Message.SetValue(nameof (ReadBarcode), false.ToString());
        return false;
      }
      set
      {
        bool readBarcode = this.ReadBarcode;
        if (value == readBarcode)
          return;
        this.Message.SetValue(nameof (ReadBarcode), value ? "True" : "False");
        this.FirePropertyChanged(nameof (ReadBarcode));
      }
    }

    public int BarcodeReaderRetries
    {
      get
      {
                Sa.Data barcodeReaderRetries = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (BarcodeReaderRetries))).FirstOrDefault<Sa.Data>();
        if (barcodeReaderRetries != null)
          return (int) (XElement) barcodeReaderRetries;
        this.Message.SetValue(nameof (BarcodeReaderRetries), 5.ToString());
        return 5;
      }
      set
      {
        int barcodeReaderRetries = this.BarcodeReaderRetries;
        if (value == barcodeReaderRetries)
          return;
        this.Message.SetValue(nameof (BarcodeReaderRetries), value.ToString());
        this.FirePropertyChanged(nameof (BarcodeReaderRetries));
      }
    }

    public bool Landscape => this._config.Landscape;

    public bool HomeOnLeft => this._config.HomeOnLeft;

    public double Length => this._config.Length;

    public MoveSettings(ConfigModel config)
    {
      this._config = config;
      this.AvailablePositions = config.Positions;
      if (this.AvailablePositions.Count <= 0)
        return;
      this.Position = this.AvailablePositions[0];
    }

    public MoveSettings(Message msg, ConfigModel config)
      : base(msg)
    {
      this._config = config;
      this.AvailablePositions = config.Positions;
      XElement other = msg.Elements((XName) "Message").Where<XElement>((Func<XElement, bool>) (x => x.Attribute((XName) "name").Value == nameof (Position))).FirstOrDefault<XElement>();
      if (other != null)
      {
        Message message = new Message(other);
        ShuttlePosition shuttlePosition = new ShuttlePosition(config);
        shuttlePosition.Message = message;
        this.Position = shuttlePosition;
      }
      else
      {
        if (this.AvailablePositions.Count <= 0)
          return;
        this.Position = this.AvailablePositions[0];
      }
    }
  }
}
