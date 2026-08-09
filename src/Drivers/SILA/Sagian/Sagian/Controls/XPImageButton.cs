
// Type: Sagian.Controls.XPImageButton




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class XPImageButton : Button
  {
    private static ColorMatrix _MatrixForGrayscale = (ColorMatrix) null;

    public XPImageButton() => this.FlatStyle = FlatStyle.System;

    protected override void WndProc(ref Message m)
    {
      base.WndProc(ref m);
      if (m.Msg != 15 || this.Image == null)
        return;
      using (Graphics graphics = this.CreateGraphics())
        this.DrawImage(graphics);
    }

    protected int ImageXForCenter => (this.ClientSize.Width - this.Image.Width) / 2;

    protected int ImageXForLeft => 4;

    protected int ImageXForRight => this.ClientSize.Width - this.Image.Width - 4;

    protected int ImageYForCenter => (this.ClientSize.Height - this.Image.Height) / 2;

    protected int ImageYForTop => 4;

    protected int ImageYForBottom => this.ClientSize.Height - this.Image.Height - 4;

    protected void DrawImage(Graphics g)
    {
      switch (this.ImageAlign)
      {
        case ContentAlignment.TopLeft:
          this.DrawImage(g, this.ImageXForLeft, this.ImageYForTop);
          break;
        case ContentAlignment.TopCenter:
          this.DrawImage(g, this.ImageXForCenter, this.ImageYForTop);
          break;
        case ContentAlignment.TopRight:
          this.DrawImage(g, this.ImageXForRight, this.ImageYForTop);
          break;
        case ContentAlignment.MiddleLeft:
          this.DrawImage(g, this.ImageXForLeft, this.ImageYForCenter);
          break;
        case ContentAlignment.MiddleCenter:
          this.DrawImage(g, this.ImageXForCenter, this.ImageYForCenter);
          break;
        case ContentAlignment.MiddleRight:
          this.DrawImage(g, this.ImageXForRight, this.ImageYForCenter);
          break;
        case ContentAlignment.BottomLeft:
          this.DrawImage(g, this.ImageXForLeft, this.ImageYForBottom);
          break;
        case ContentAlignment.BottomCenter:
          this.DrawImage(g, this.ImageXForCenter, this.ImageYForBottom);
          break;
        case ContentAlignment.BottomRight:
          this.DrawImage(g, this.ImageXForRight, this.ImageYForBottom);
          break;
      }
    }

    protected static ColorMatrix MatrixForGrayscale
    {
      get
      {
        if (XPImageButton._MatrixForGrayscale == null)
        {
          XPImageButton._MatrixForGrayscale = new ColorMatrix();
          XPImageButton._MatrixForGrayscale.Matrix00 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix01 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix02 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix10 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix11 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix12 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix20 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix21 = 0.5f;
          XPImageButton._MatrixForGrayscale.Matrix22 = 0.5f;
        }
        return XPImageButton._MatrixForGrayscale;
      }
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
      base.OnEnabledChanged(e);
      this.Invalidate();
    }

    protected void DrawImage(Graphics g, int x, int y)
    {
      using (ImageAttributes imageAttr = new ImageAttributes())
      {
        if (!this.Enabled)
          imageAttr.SetColorMatrix(XPImageButton.MatrixForGrayscale);
        Rectangle destRect = new Rectangle(x, y, Math.Min(this.ClientSize.Width, this.Image.Width), Math.Min(this.ClientSize.Height, this.Image.Height));
        g.DrawImage(this.Image, destRect, 0, 0, this.Image.Width, this.Image.Height, GraphicsUnit.Pixel, imageAttr);
      }
    }
  }
}
