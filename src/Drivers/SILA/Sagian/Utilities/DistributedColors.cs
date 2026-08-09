 
using Sagian.TestingFramework;
using System.Drawing;

namespace Utilities
{
  [Owner("Chris Frolik")]
  public class DistributedColors
  {
    public static Color HLSToColor(double h, double l, double s)
    {
      double num1 = 0.0;
      double num2 = 0.0;
      double num3 = 0.0;
      Color color = Color.White;
      if (s > 0.0)
      {
        double Min = l > 0.5 ? l - s * (1.0 - l) : l * (1.0 - s);
        double Max = 2.0 * l - Min;
        h = (h + 1.0) % 6.0;
        if (h < 2.0)
          DistributedColors.HLSToColor_SetupColors(1.0, ref num1, ref num2, ref num3, h, l, s, Min, Max);
        else if (h < 4.0)
          DistributedColors.HLSToColor_SetupColors(3.0, ref num2, ref num3, ref num1, h, l, s, Min, Max);
        else
          DistributedColors.HLSToColor_SetupColors(5.0, ref num3, ref num1, ref num2, h, l, s, Min, Max);
        color = Color.FromArgb((int) (num1 * (double) byte.MaxValue), (int) (num2 * (double) byte.MaxValue), (int) (num3 * (double) byte.MaxValue));
      }
      return color;
    }

    private static void HLSToColor_SetupColors(
      double hX,
      ref double c1,
      ref double c2,
      ref double c3,
      double h,
      double l,
      double s,
      double Min,
      double Max)
    {
      c1 = Max;
      if (h < hX)
      {
        c2 = Min;
        c3 = c2 - (h - hX) * (Max - Min);
      }
      else
      {
        c3 = Min;
        c2 = c3 + (h - hX) * (Max - Min);
      }
    }

    public static Color Colorize(int index)
    {
      Color black = Color.Black;
      if (index < 0)
        return black;
      double h = 4.0;
      double l = 0.5;
      double s = 1.0;
      double Delta1 = 2.0;
      double Delta2 = -0.2;
      double Delta3 = -0.15;
      int num1 = index;
      int num2 = 0;
      while (num1 != 0)
      {
        switch (num2)
        {
          case 2:
          case 6:
            int Multiplier;
            switch (num1 % 3)
            {
              case 1:
                Multiplier = 1;
                break;
              case 2:
                Multiplier = -1;
                break;
              default:
                Multiplier = 0;
                break;
            }
            DistributedColors.Colorize_Modify(ref l, ref Delta2, Multiplier);
            break;
          case 4:
          case 8:
            DistributedColors.Colorize_Modify(ref s, ref Delta3, num1 % 3);
            break;
          default:
            DistributedColors.Colorize_Modify(ref h, ref Delta1, num1 % 3);
            if (h > 6.0)
            {
              h -= 6.0;
              break;
            }
            break;
        }
        num1 /= 3;
        ++num2;
      }
      return DistributedColors.HLSToColor(h, l, s);
    }

    private static void Colorize_Modify(ref double Value, ref double Delta, int Multiplier)
    {
      if (Multiplier != 0)
        Value += Delta * (double) Multiplier;
      Delta /= 3.0;
    }
  }
}
