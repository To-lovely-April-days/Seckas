 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public static class BRTConvert
  {
    private static double[] Factors = new double[4];

    public static double TwistMotorCountsPerDegree
    {
      get => BRTConvert.Factors[0];
      set => BRTConvert.Factors[0] = value;
    }

    public static double GripMotorCountsPerCm
    {
      get => BRTConvert.Factors[1];
      set => BRTConvert.Factors[1] = value;
    }

    public static double ZMotorCountsPerCm
    {
      get => BRTConvert.Factors[2];
      set => BRTConvert.Factors[2] = value;
    }

    public static double YMotorCountsPerCm
    {
      get => BRTConvert.Factors[3];
      set => BRTConvert.Factors[3] = value;
    }

    public static double MC_TO_CM(Axis axis, int motorCounts) => (double) motorCounts / BRTConvert.Factors[(int) axis];

    public static int CM_TO_MC(Axis axis, double centimeters) => (int) Math.Round(centimeters * BRTConvert.Factors[(int) axis]);
  }
}
