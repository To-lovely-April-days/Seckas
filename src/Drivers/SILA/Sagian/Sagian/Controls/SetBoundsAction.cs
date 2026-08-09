
// Type: Sagian.Controls.SetBoundsAction




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class SetBoundsAction : ActionQueue.Action
  {
    private Control _Control;
    private Rectangle _Bounds;

    public SetBoundsAction(Control ctrl, Rectangle bounds)
    {
      this._Control = ctrl;
      this._Bounds = bounds;
    }

    public override void Go()
    {
      this._Control.Bounds = this._Bounds;
      this.Finished();
    }
  }
}
