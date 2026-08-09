
// Type: Sagian.Controls.BorderPanel




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [ToolboxBitmap(typeof (BorderPanel), "Panels.BorderPanel.bmp")]
  [Owner("Nate Terpstra")]
  [Designer(typeof (ParentControlDesigner))]
  public class BorderPanel : FramedUserControl
  {
    private Border3DStyle borderStyle;

    public BorderPanel() => this.borderStyle = Border3DStyle.Raised;

    [DefaultValue(Border3DStyle.Raised)]
    public Border3DStyle Border3DStyle
    {
      get => this.borderStyle;
      set
      {
        if (value == this.borderStyle)
          return;
        if (!this.IsHandleCreated)
        {
          this.borderStyle = value;
        }
        else
        {
          this.SuspendLayout();
          try
          {
            this.InvalidateFrame(true);
            this.borderStyle = value;
            this.FrameSizeChanged();
            this.InvalidateFrame(true);
          }
          finally
          {
            this.ResumeLayout(true);
          }
        }
      }
    }

    protected override void OnPaintFrame(PaintEventArgs e)
    {
      if (this.borderStyle != Border3DStyle.Adjust)
      {
        ControlPaint.DrawBorder3D(e.Graphics, e.ClipRectangle, this.borderStyle);
      }
      else
      {
        using (Pen pen = new Pen(this.BackColor))
        {
          Rectangle clipRectangle = e.ClipRectangle;
          --clipRectangle.Width;
          --clipRectangle.Height;
          e.Graphics.DrawRectangle(pen, clipRectangle);
        }
      }
    }

    protected override void SetClientSizeCore(int x, int y)
    {
      int offset = this.GetOffset();
      this.Size = new Size(x + 2 * offset, y + 2 * offset);
    }

    protected int GetOffset()
    {
      int offset;
      switch (this.borderStyle)
      {
        case Border3DStyle.RaisedOuter:
        case Border3DStyle.SunkenOuter:
        case Border3DStyle.RaisedInner:
        case Border3DStyle.SunkenInner:
        case Border3DStyle.Flat:
          offset = 1;
          break;
        case Border3DStyle.Raised:
        case Border3DStyle.Etched:
        case Border3DStyle.Bump:
        case Border3DStyle.Sunken:
          offset = 2;
          break;
        default:
          offset = 0;
          break;
      }
      return offset;
    }

    protected override void AdjustClientRect(ref Rectangle R)
    {
      int offset = this.GetOffset();
      R.Inflate(-offset, -offset);
    }
  }
}
