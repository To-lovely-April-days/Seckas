
// Type: Sagian.Controls.SizeToolTipEventArgs




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class SizeToolTipEventArgs : EventArgs
  {
    private Control _Control;
    private string _ToolTip;
    private Size _Size;
    private object _Tag;

    public Control Control => this._Control;

    public string ToolTip
    {
      get => this._ToolTip;
      set => this._ToolTip = value;
    }

    public Size Size
    {
      get => this._Size;
      set => this._Size = value;
    }

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public SizeToolTipEventArgs(Control control, string toolTip, Size size)
    {
      this._Control = control;
      this._ToolTip = toolTip;
      this._Size = size;
    }
  }
}
