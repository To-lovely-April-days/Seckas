 
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class BorderBox : Box
  {
    public BorderBox(Rectangle p)
      : base(p)
    {
    }

    public override void Draw(Graphics g, Point offset, QueueBox q)
    {
      Pen pen = new Pen((Brush) new SolidBrush(this.MainColor), 1f);
      g.DrawRectangle(pen, Box.Shift(this.Bounds, offset));
      base.Draw(g, offset, q);
    }
  }
}
