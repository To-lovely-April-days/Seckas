
// Type: Sagian.Controls.TreeBaseDesigner




using Sagian.TestingFramework;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class TreeBaseDesigner : ControlDesigner
  {
    public override ICollection AssociatedComponents => ((TreeBase) this.Control).AllNodes as ICollection;

    protected override bool GetHitTest(Point point)
    {
      TreeBase control = (TreeBase) this.Control;
      Point client = control.PointToClient(point);
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 23U;
      NativeMethods.GetScrollInfo(this.Control.Handle, 1, ref lpsi);
      if (lpsi.nMax <= lpsi.nMin || client.Y < 0 || client.Y > control.ClientSize.Height)
        return false;
      int x1 = client.X;
      int width1 = control.Width;
      Size border3Dsize = SystemInformation.Border3DSize;
      int num1 = 2 * border3Dsize.Width;
      int num2 = width1 - num1;
      if (x1 > num2)
        return false;
      int x2 = client.X;
      int width2 = control.Width;
      border3Dsize = SystemInformation.Border3DSize;
      int num3 = 2 * border3Dsize.Width;
      int num4 = width2 - num3 - SystemInformation.VerticalScrollBarWidth;
      return x2 >= num4;
    }
  }
}
