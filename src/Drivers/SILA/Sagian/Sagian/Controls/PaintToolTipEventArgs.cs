
// Type: Sagian.Controls.PaintToolTipEventArgs




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PaintToolTipEventArgs : PaintEventArgs
  {
    private Control _Control;
    private string _ToolTip;
    private object _Tag;

    public Control Control => this._Control;

    public string ToolTip
    {
      get => this._ToolTip;
      set => this._ToolTip = value;
    }

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public PaintToolTipEventArgs(
      Graphics graphics,
      Rectangle clipRect,
      Control control,
      string toolTip)
      : base(graphics, clipRect)
    {
      this._Control = control;
      this._ToolTip = toolTip;
    }
  }
}
