
// Type: Sagian.Controls.HidePopupEventArgs




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class HidePopupEventArgs : EventArgs
  {
    private bool _AllowHide = true;
    public readonly Control Control;
    public readonly Point Point;

    public bool AllowHide
    {
      get => this._AllowHide;
      set => this._AllowHide = value;
    }

    public HidePopupEventArgs(Control ctrl, Point p)
    {
      this.Control = ctrl;
      this.Point = p;
    }
  }
}
