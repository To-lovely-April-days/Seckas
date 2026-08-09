 
using System;
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  public class RectUtils
  {
    public static Rectangle FromPoints(int x1, int y1, int x2, int y2) => new Rectangle(Math.Min(x1, x2), Math.Min(y1, y2), Math.Abs(x2 - x1), Math.Abs(y2 - y1));

    public static Rectangle FromPoints(Point p1, Point p2) => new Rectangle(Math.Min(p1.X, p2.X), Math.Min(p1.Y, p2.Y), Math.Abs(p2.X - p1.X), Math.Abs(p2.Y - p1.Y));

    public static Rectangle Shift(Rectangle r, Point p)
    {
      Rectangle rectangle = r;
      rectangle.Offset(p);
      return rectangle;
    }

    public static Rectangle Shift(Rectangle r, int x1, int y1)
    {
      Rectangle rectangle = r;
      rectangle.Offset(x1, y1);
      return rectangle;
    }

    public static Rectangle Merge(Rectangle r1, Rectangle r2) => RectUtils.FromPoints(Math.Min(r1.X, r2.X), Math.Min(r1.Y, r2.Y), Math.Max(r1.Right, r2.Right), Math.Max(r1.Bottom, r2.Bottom));

    public static Rectangle Clip(Rectangle r1, Rectangle r2) => RectUtils.FromPoints(Math.Max(r1.X, r2.X), Math.Max(r1.Y, r2.Y), Math.Min(r1.Right, r2.Right), Math.Min(r1.Bottom, r2.Bottom));

    public static Point Shift(Point p1, Point p2) => new Point(p1.X + p2.X, p1.Y + p2.Y);

    public static Point UpperLeft(Rectangle r) => new Point(r.X, r.Y);

    public static Point LowerRight(Rectangle r) => new Point(r.Right, r.Bottom);

    public static void DrawDashedHLine(
      Graphics g,
      int y,
      int x1,
      int x2,
      int dashWidth,
      int pixelsBetweenDashes,
      Color color)
    {
      if (x1 > x2)
      {
        int num = x2;
        x2 = x1;
        x1 = num;
      }
      for (int x1_1 = x1; x1_1 < x2; x1_1 = x1_1 + dashWidth + pixelsBetweenDashes)
      {
        if (x1_1 + dashWidth > x2)
          dashWidth = x2 - x1_1;
        g.DrawLine(new Pen((Brush) new SolidBrush(color), 1f), x1_1, y, x1_1 + dashWidth, y);
      }
    }

    public static Point UpperLeftMostPoint(Rectangle[] rlst)
    {
      Point point = new Point(rlst[0].X, rlst[0].Y);
      foreach (Rectangle rectangle in rlst)
      {
        if (rectangle.X < point.X)
          point.X = rectangle.X;
        if (rectangle.Y < point.Y)
          point.Y = rectangle.Y;
      }
      return point;
    }

    public static Point LowerRightMostPoint(Rectangle[] rlst)
    {
      Point point = new Point(rlst[0].X + rlst[0].Width, rlst[0].Y + rlst[0].Height);
      foreach (Rectangle rectangle in rlst)
      {
        if (rectangle.X + rectangle.Width > point.X)
          point.X = rectangle.X + rectangle.Width;
        if (rectangle.Y + rectangle.Height > point.Y)
          point.Y = rectangle.Y + rectangle.Height;
      }
      return point;
    }
  }
}
