 
namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class AxesLimits
  {
    private const int MIN_Y_DEFAULT = -2000;
    private const int MAX_Y_DEFAULT = 135000;
    private const int MIN_Z_DEFAULT = -1173000;
    private const int MAX_Z_DEFAULT = 2200;
    private const int MIN_TWIST_DEFAULT = -500000;
    private const int MAX_TWIST_DEFAULT = 500000;
    private const int MIN_GRIP_DEFAULT = -8944;
    private const int MAX_GRIP_DEFAULT = 62919;
    public static readonly SingleAxisLimits Y_AXIS_LIMITS_DEFAULT = new SingleAxisLimits(Axis.Y, -2000, 135000);
    public static readonly SingleAxisLimits Z_AXIS_LIMITS_DEFAULT = new SingleAxisLimits(Axis.Z, -1173000, 2200);
    public static readonly SingleAxisLimits TWIST_AXIS_LIMITS_DEFAULT = new SingleAxisLimits(Axis.TWIST, -500000, 500000);
    public static readonly SingleAxisLimits GRIP_AXIS_LIMITS_DEFAULT = new SingleAxisLimits(Axis.GRIP, -8944, 62919);
    private SingleAxisLimits _Y = AxesLimits.Y_AXIS_LIMITS_DEFAULT;
    private SingleAxisLimits _Z = AxesLimits.Z_AXIS_LIMITS_DEFAULT;
    private SingleAxisLimits _Twist = AxesLimits.TWIST_AXIS_LIMITS_DEFAULT;
    private SingleAxisLimits _Grip = AxesLimits.GRIP_AXIS_LIMITS_DEFAULT;

    public SingleAxisLimits Y
    {
      get => this._Y;
      set => this._Y = value;
    }

    public SingleAxisLimits Z
    {
      get => this._Z;
      set => this._Z = value;
    }

    public SingleAxisLimits Twist
    {
      get => this._Twist;
      set => this._Twist = value;
    }

    public SingleAxisLimits Grip
    {
      get => this._Grip;
      set => this._Grip = value;
    }

    public static SingleAxisLimits DefaultLimits(Axis axis)
    {
      SingleAxisLimits singleAxisLimits = (SingleAxisLimits) null;
      switch (axis)
      {
        case Axis.TWIST:
          singleAxisLimits = AxesLimits.TWIST_AXIS_LIMITS_DEFAULT;
          break;
        case Axis.GRIP:
          singleAxisLimits = AxesLimits.GRIP_AXIS_LIMITS_DEFAULT;
          break;
        case Axis.Z:
          singleAxisLimits = AxesLimits.Z_AXIS_LIMITS_DEFAULT;
          break;
        case Axis.Y:
          singleAxisLimits = AxesLimits.Y_AXIS_LIMITS_DEFAULT;
          break;
      }
      return singleAxisLimits;
    }

    public override string ToString() => string.Format("{0} {1} {2} {3}", (object) this.Y, (object) this.Z, (object) this.Twist, (object) this.Grip);

    public void SetLimits(Axis axis, SingleAxisLimits limits) => this.SetLimits(axis, limits.Min_MC, limits.Max_MC);

    public void SetLimits(Axis axis, int min, int max)
    {
      switch (axis)
      {
        case Axis.TWIST:
          this.Twist.Min_MC = min;
          this.Twist.Max_MC = max;
          break;
        case Axis.GRIP:
          this.Grip.Min_MC = min;
          this.Grip.Max_MC = max;
          break;
        case Axis.Z:
          this.Z.Min_MC = min;
          this.Z.Max_MC = max;
          break;
        case Axis.Y:
          this.Y.Min_MC = min;
          this.Y.Max_MC = max;
          break;
      }
    }
  }
}
