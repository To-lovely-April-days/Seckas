
// Type: Sagian.Controls.UserControlBase




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class UserControlBase : UserControl
  {
    protected override void CreateHandle()
    {
      if (!this.DesignMode)
        ControlBase.CheckParent((Control) this, this.DesignMode);
      base.CreateHandle();
    }
  }
}
