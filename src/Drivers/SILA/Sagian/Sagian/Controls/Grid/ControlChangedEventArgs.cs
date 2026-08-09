
// Type: Sagian.Controls.Grid.ControlChangedEventArgs




using System;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class ControlChangedEventArgs : EventArgs
  {
    private Control _OldControl;
    private Control _NewControl;

    public Control OldControl => this._OldControl;

    public Control NewControl => this._NewControl;

    public ControlChangedEventArgs(Control oldc, Control newc)
    {
      this._OldControl = oldc;
      this._NewControl = newc;
    }
  }
}
