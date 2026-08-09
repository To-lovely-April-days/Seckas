 
using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Utilities
{
  [Owner("Chris Payne")]
  public class SplineGradient : Gradient
  {
    public static readonly SplineGradient GreyScale = new SplineGradient(new Color[2]
    {
      Color.Black,
      Color.White
    });
    public static readonly SplineGradient HeatMap = new SplineGradient(new Color[5]
    {
      Color.Blue,
      Color.Aqua,
      Color.Yellow,
      Color.Red,
      Color.Maroon
    });
    public static readonly SplineGradient Rain = new SplineGradient(new Color[5]
    {
      Color.Green,
      Color.Lime,
      Color.Yellow,
      Color.Red,
      Color.White
    });

    public SplineGradient()
    {
    }

    public SplineGradient(Color[] colors)
      : base(colors)
    {
    }

    private byte ComputeChannel(double t, byte p1, byte p2, byte p3, byte p4)
    {
      double num1 = t * t;
      double num2 = num1 * t;
      return (byte) Math.Max(0.0, Math.Min((double) byte.MaxValue, ((double) p1 * (-num2 + 2.0 * num1 - t) + (double) p2 * (3.0 * num2 - 5.0 * num1 + 2.0) + (double) p3 * (-3.0 * num2 + 4.0 * num1 + t) + (double) p4 * (num2 - num1)) * 0.5));
    }

    public override Color this[double percent]
    {
      get
      {
        switch (this.Count)
        {
          case 0:
            return Color.Black;
          case 1:
            return this[0];
          default:
            int num = this.Count - 1;
            int val1 = (int) Math.Floor(percent * (double) num);
            percent -= (double) val1 * (1.0 / (double) num);
            percent *= (double) num;
            Color color1 = this[Math.Max(val1 - 1, 0)];
            Color color2 = this[Math.Min(val1, this.Count - 1)];
            Color color3 = this[Math.Min(val1 + 1, this.Count - 1)];
            Color color4 = this[Math.Min(val1 + 2, this.Count - 1)];
            return Color.FromArgb((int) this.ComputeChannel(percent, color1.A, color2.A, color3.A, color4.A), (int) this.ComputeChannel(percent, color1.R, color2.R, color3.R, color4.R), (int) this.ComputeChannel(percent, color1.G, color2.G, color3.G, color4.G), (int) this.ComputeChannel(percent, color1.B, color2.B, color3.B, color4.B));
        }
      }
    }
  }
}
