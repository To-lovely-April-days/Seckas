 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class SingleAxisLimits
  {
    public int Min_MC { get; set; }

    public double Min_CM
    {
      get => Math.Round(BRTConvert.MC_TO_CM(this.Axis, this.Min_MC), 2);
      set => this.Min_MC = BRTConvert.CM_TO_MC(this.Axis, value);
    }

    public int Max_MC { get; set; }

    public double Max_CM
    {
      get => Math.Round(BRTConvert.MC_TO_CM(this.Axis, this.Max_MC), 2);
      set => this.Max_MC = BRTConvert.CM_TO_MC(this.Axis, value);
    }

    public Axis Axis { get; set; }

    public SingleAxisLimits()
    {
      this.Min_MC = 0;
      this.Max_MC = 0;
    }

    public SingleAxisLimits(Axis axis, int min, int max)
    {
      this.Axis = axis;
      this.Min_MC = min;
      this.Max_MC = max;
    }

    public override string ToString() => string.Format("{0} Min: {1} Max: {2}", (object) Enum.GetName(typeof (Axis), (object) this.Axis), (object) this.Min_CM, (object) this.Max_CM);

    public SingleAxisLimits Clone() => new SingleAxisLimits(this.Axis, this.Min_MC, this.Max_MC);
  }
}
