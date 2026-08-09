 
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class FillBox : SelectableBox
  {
    public FillBox(Rectangle p)
      : base(p)
    {
    }

    public override void Draw(Graphics g, Point offset, QueueBox q)
    {
      g.FillRectangle((Brush) new SolidBrush(this.MainColor), Box.Shift(this.Bounds, offset));
      base.Draw(g, offset, q);
    }
  }
}
