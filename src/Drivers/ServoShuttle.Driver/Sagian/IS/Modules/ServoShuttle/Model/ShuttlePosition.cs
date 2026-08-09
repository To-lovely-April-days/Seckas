
using BeckmanCoulter.NetSILAS.Messages;
using BioFoundry.ApplicationManager.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Sa= BeckmanCoulter.NetSILAS.Messages;
namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class ShuttlePosition : XMLStructuredMessage, IComparable<ShuttlePosition>, IComparable
  {
    private const string NAME_KEY = "Name";
    private const string DEVICE_NAME_KEY = "Device Name";
    private const string DISTANCE_KEY = "Distance";
    private const string GRIP_KEY = "Grip";
    private const string BARCODE_READER_KEY = "Barcode Reader?";
    private const string LOCKED_KEY = "Locked?";
    private const string TESTED_KEY = "Tested?";
    private const string INDEX_KEY = "Index";
    private const string MOVEMENTCORRECTION_KEY = "Movement Correction";
    private const double DEFAULT_CARRIER_LENGTH_PORTRAIT = 15.24;

    public ConfigModel Config { get; set; }

    public string Name
    {
      get
      {
        string newName = this.Message.GetValue(nameof (Name));
        if (string.IsNullOrEmpty(newName))
        {
          newName = "NoName";
          this.SetName(newName);
        }
        return newName;
      }
      set
      {
        if (!(value != this.Name))
          return;
        this.SetName(value);
      }
    }

    protected void SetName(string newName)
    {
      this.Message.SetValue("Name", newName);
      this.FirePropertyChanged("Name");
    }

    public string DeviceName
    {
      get => this.Message.GetValue("Device Name");
      set
      {
        bool flag = false;
        if (!(value != this.DeviceName))
          return;
        if (this.Name == "NoName" || this.Name == this.DeviceName)
          flag = true;
        this.Message.SetValue("Device Name", value);
        if (flag)
          this.Name = value;
        this.FirePropertyChanged(nameof (DeviceName));
        this.FirePropertyChanged("Device");
      }
    }

    public DeviceDefinition Device
    {
      get => this.Config == null ? (DeviceDefinition) null : this.Config.AvailableDevices.Where<DeviceDefinition>((Func<DeviceDefinition, bool>) (device => device.Name == this.DeviceName)).FirstOrDefault<DeviceDefinition>();
      set
      {
        this.DeviceName = value != null ? value.Name : "N/A";
        this.FirePropertyChanged("AvailableGrips");
      }
    }

    public IEnumerable<string> AvailableGrips => this.Device != null ? (IEnumerable<string>) this.Device.AvailableGrips : Enumerable.Empty<string>();

    public double Distance
    {
      get
      {
                Sa.Data distance = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (Distance))).FirstOrDefault<Sa.Data>();
        if (distance != null)
          return (double) (XElement) distance;
        this.Message.SetValue(nameof (Distance), 0.ToString());
        return 0.0;
      }
      set
      {
        if (value == this.Distance || this.IsLocked)
          return;
        if (value < 0.0)
          value = 0.0;
        else if (this.Config != null && value > this.Config.Length + 15.24 - 15.24)
          value = this.Config.Length + 15.24 - 15.24;
        value = Math.Round(value, 2);
        this.Message.SetValue(nameof (Distance), value.ToString());
        this.FirePropertyChanged(nameof (Distance));
      }
    }

    public string Grip
    {
      get => this.Message.GetValue(nameof (Grip));
      set
      {
        if (!(value != this.Grip))
          return;
        this.Message.SetValue(nameof (Grip), value);
        this.FirePropertyChanged(nameof (Grip));
      }
    }

    public bool IsBarcodeReader
        {
            get
            {
            Sa.Data data = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Barcode Reader?")).FirstOrDefault<Sa.Data>();
        if (data == null)
        {
          this.Message.SetValue("Barcode Reader?", false.ToString());
          return false;
        }
        bool isBarcodeReader = (bool) (XElement) data;
        if (isBarcodeReader)
        {
          this.SetName("BarcodeReader");
          this.Device = (DeviceDefinition) null;
        }
        return isBarcodeReader;
      }
      set
      {
        bool isBarcodeReader = this.IsBarcodeReader;
        if (value == isBarcodeReader)
          return;
        if (value)
        {
          this.SetName("BarcodeReader");
          this.Device = (DeviceDefinition) null;
        }
        this.Message.SetValue("Barcode Reader?", value ? "True" : "False");
        this.FirePropertyChanged(nameof (IsBarcodeReader));
      }
    }

    public int Index
    {
      get
      {
                Sa.Data index = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (Index))).FirstOrDefault<Sa.Data>();
        if (index != null)
          return (int) (XElement) index;
        this.Message.SetValue(nameof (Index), 0.ToString());
        return 0;
      }
      set
      {
        if (value == this.Index)
          return;
        value = Math.Max(0, Math.Min(100, value));
        this.Message.SetValue(nameof (Index), value.ToString());
        this.FirePropertyChanged(nameof (Index));
      }
    }

    public bool IsLocked
    {
      get
      {
        if (this.IsTested)
          return true;
                Sa.Data data = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Locked?")).FirstOrDefault<Sa.Data>();
        return data != null && (bool) (XElement) data;
      }
      protected set
      {
        if (this.IsLocked == value)
          return;
        this.Message.SetValue("Locked?", value ? "True" : "False");
        this.FirePropertyChanged(nameof (IsLocked));
      }
    }

    public bool IsTested
    {
      get
      {
                Sa.Data data = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Tested?")).FirstOrDefault<Sa.Data>();
        return data != null && (bool) (XElement) data;
      }
      set
      {
        bool isTested = this.IsTested;
        this.IsLocked = value;
        if (value == isTested)
          return;
        this.Message.SetValue("Tested?", value ? "True" : "False");
        this.FirePropertyChanged(nameof (IsTested));
      }
    }

    public double MovementCorrection
    {
      get
      {
                Sa.Data movementCorrection = this.Message.Values.Where<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "Movement Correction")).FirstOrDefault<Sa.Data>();
        if (movementCorrection != null)
          return (double) (XElement) movementCorrection;
        this.Message.SetValue("Movement Correction", 0.ToString());
        return 0.0;
      }
      set
      {
        if (value == (double) this.Index)
          return;
        value = Math.Max(0.0, value);
        this.Message.SetValue("Movement Correction", value.ToString());
        this.FirePropertyChanged(nameof (MovementCorrection));
      }
    }

    public ShuttlePosition()
    {
    }

    public ShuttlePosition(ConfigModel config) => this.Config = config;

    public string GetFullName(string shuttleName) => this.Name;

    public override string ToString() => this.Device == null ? string.Empty : this.Device.Name;

    public int CompareTo(ShuttlePosition other) => this.Distance.CompareTo(other.Distance);

    public int CompareTo(object obj) => obj is ShuttlePosition shuttlePosition ? this.Distance.CompareTo(shuttlePosition.Distance) : throw new ArgumentException("Can only compare ShuttlePositions to other ShuttlePositions.");
  }
}
