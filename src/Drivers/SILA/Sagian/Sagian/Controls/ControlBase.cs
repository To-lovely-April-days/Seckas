
// Type: Sagian.Controls.ControlBase




using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class ControlBase : Control
  {
    internal static void CheckParent(Control c, bool designMode)
    {
      if (c.Parent == null)
      {
        string message = string.Format("CreateHandle was called before a control of type {0} was given a parent.", (object) c.GetType().FullName);
        if (designMode)
          message = message + "\r\n" + Environment.StackTrace;
        throw new ApplicationException(message);
      }
    }

    protected override void CreateHandle()
    {
      if (!this.DesignMode)
        ControlBase.CheckParent((Control) this, this.DesignMode);
      base.CreateHandle();
    }
  }
}
