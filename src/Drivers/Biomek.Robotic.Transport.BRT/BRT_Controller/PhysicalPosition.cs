 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class PhysicalPosition
  {
    public int Y_MC { get; set; }

    public double Y_CM
    {
      get => Math.Round(BRTConvert.MC_TO_CM(Axis.Y, this.Y_MC), 2);
      set => this.Y_MC = BRTConvert.CM_TO_MC(Axis.Y, value);
    }

    public string Y_CM_Text => this.Y_CM.ToString("0.00");

    public int Z_MC { get; set; }

    public double Z_CM
    {
      get => Math.Round(BRTConvert.MC_TO_CM(Axis.Z, this.Z_MC), 2);
      set => this.Z_MC = BRTConvert.CM_TO_MC(Axis.Z, value);
    }

    public string Z_CM_Text => this.Z_CM.ToString("0.00");

    public int Twist_MC { get; set; }

    public double Twist_CM
    {
      get => Math.Round(BRTConvert.MC_TO_CM(Axis.TWIST, this.Twist_MC), 2);
      set => this.Twist_MC = BRTConvert.CM_TO_MC(Axis.TWIST, value);
    }

    public string Twist_CM_Text => this.Twist_CM.ToString("0.00");

    public int Grip_MC { get; set; }

    public double Grip_CM
    {
      get => Math.Round(BRTConvert.MC_TO_CM(Axis.GRIP, this.Grip_MC), 2);
      set => this.Grip_MC = BRTConvert.CM_TO_MC(Axis.GRIP, value);
    }

    public string Grip_CM_Text => this.Grip_CM.ToString("0.00");

    public int Axis_MC(Axis axis)
    {
      switch (axis)
      {
        case Axis.TWIST:
          return this.Twist_MC;
        case Axis.GRIP:
          return this.Grip_MC;
        case Axis.Z:
          return this.Z_MC;
        case Axis.Y:
          return this.Y_MC;
        default:
          throw new Exception("Unexpected axis: " + (object) axis);
      }
    }

    public double Axis_CM(Axis axis)
    {
      switch (axis)
      {
        case Axis.TWIST:
          return this.Twist_CM;
        case Axis.GRIP:
          return this.Grip_CM;
        case Axis.Z:
          return this.Z_CM;
        case Axis.Y:
          return this.Y_CM;
        default:
          throw new Exception("Unexpected axis: " + (object) axis);
      }
    }

    public static PhysicalPosition operator +(
      PhysicalPosition a,
      PhysicalPosition b)
    {
      return new PhysicalPosition()
      {
        Y_MC = a.Y_MC + b.Y_MC,
        Z_MC = a.Z_MC + b.Z_MC,
        Twist_MC = a.Twist_MC + b.Twist_MC,
        Grip_MC = a.Grip_MC + b.Grip_MC
      };
    }

    public override string ToString() => "Y: " + (object) this.Y_MC + "\tZ: " + (object) this.Z_MC + "\tTWIST: " + (object) this.Twist_MC + "\t GRIP: " + (object) this.Grip_MC;
  }
}
