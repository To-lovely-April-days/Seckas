
// Type: Sagian.Controls.ContainerControlBase




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class ContainerControlBase : ContainerControl
  {
    protected override void CreateHandle()
    {
      if (!this.DesignMode)
        ControlBase.CheckParent((Control) this, this.DesignMode);
      base.CreateHandle();
    }
  }
}
