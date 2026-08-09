 
using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Utilities
{
  [Owner("Jason Parkhurst")]
  public class Geometry
  {
    private Geometry()
    {
    }

    public static double Dot(Point u, Point v) => (double) (u.X * v.X + u.Y * v.Y);

    public static double Dist(Point a, Point b) => Math.Sqrt(Math.Pow((double) (a.X - b.X), 2.0) + Math.Pow((double) (a.Y - b.Y), 2.0));

    public static double PointToSegment(Point pt, Point lineFrom, Point lineTo)
    {
      Point point = new Point(lineTo.X - lineFrom.X, lineTo.Y - lineFrom.Y);
      double num1 = Geometry.Dot(point, point);
      double num2 = Geometry.Dot(new Point(pt.X - lineFrom.X, pt.Y - lineFrom.Y), point);
      if (num2 <= 0.0)
        return Geometry.Dist(pt, lineFrom);
      if (num1 <= num2)
        return Geometry.Dist(pt, lineTo);
      double num3 = num2 / num1;
      Point b = new Point((int) ((double) lineFrom.X + (double) point.X * num3), (int) ((double) lineFrom.Y + (double) point.Y * num3));
      return Geometry.Dist(pt, b);
    }
  }
}
