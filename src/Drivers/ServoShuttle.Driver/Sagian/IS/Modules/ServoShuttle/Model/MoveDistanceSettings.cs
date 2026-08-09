
using BeckmanCoulter.NetSILAS.Messages;
using System;
using System.Linq;
using System.Xml.Linq;
using Sa = BeckmanCoulter.NetSILAS.Messages;
namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class MoveDistanceSettings : XMLStructuredMessage
  {
    public const string KEY_DISTANCE = "CMs";
    public const string KEY_SPEED = "Speed";
    public const double DEFAULT_DISTANCE = 0.0;
    public const int DEFAULT_SPEED = 100;
    private ConfigModel _configModel;
    private PositionList _AvailablePositions;
    private ShuttlePosition _SelectedPosition;

    public double Distance
    {
      get
      {
        Sa.Data distance = this.Message.Values.FirstOrDefault<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == "CMs"));
        if (distance != null)
          return (double) (XElement) distance;
        this.Message.SetValue("CMs", 0.0.ToString());
        return 0.0;
      }
      set
      {
        double distance = this.Distance;
        if (value == distance)
          return;
        this.Message.SetValue("CMs", value.ToString());
        this.FirePropertyChanged(nameof (Distance));
        if (this.SelectedPosition == null || this.SelectedPosition.Distance == value)
          return;
        this.SelectedPosition = (ShuttlePosition) null;
      }
    }

    public int Speed
    {
      get
      {
        Sa.Data speed = this.Message.Values.FirstOrDefault<Sa.Data>((Func<Sa.Data, bool>) (d => d.Name == nameof (Speed)));
        if (speed != null)
          return (int) (XElement) speed;
        this.Message.SetValue(nameof (Speed), 100.ToString());
        return 100;
      }
      set
      {
        int speed = this.Speed;
        if (value == speed)
          return;
        this.Message.SetValue(nameof (Speed), value.ToString());
        this.FirePropertyChanged(nameof (Speed));
      }
    }

    public PositionList AvailablePositions
    {
      get => this._AvailablePositions;
      set
      {
        this._AvailablePositions = new PositionList(this._configModel);
        foreach (ShuttlePosition shuttlePosition in (MessageList<ShuttlePosition>) value)
        {
          if (shuttlePosition.IsTested && shuttlePosition.Distance >= 0.0 && shuttlePosition.Distance <= this._configModel.Length)
            this._AvailablePositions.Add(shuttlePosition);
        }
        this.FirePropertyChanged(nameof (AvailablePositions));
      }
    }

    public ShuttlePosition SelectedPosition
    {
      get => this._SelectedPosition;
      set
      {
        if (this._SelectedPosition == value)
          return;
        this._SelectedPosition = value;
        this.FirePropertyChanged(nameof (SelectedPosition));
        if (this._SelectedPosition == null)
          return;
        this.Distance = this._SelectedPosition.Distance;
      }
    }

    public bool IsReadOnly => true;

    public double Length => this._configModel.Length;

    public bool HomeOnLeft => this._configModel.HomeOnLeft;

    public bool Landscape => this._configModel.Landscape;

    public MoveDistanceSettings(ConfigModel config)
    {
      this._configModel = config;
      this.AvailablePositions = config.Positions;
    }

    public MoveDistanceSettings(Message msg, ConfigModel config)
      : base(msg)
    {
      this._configModel = config;
      this.AvailablePositions = config.Positions;
    }
  }
}
