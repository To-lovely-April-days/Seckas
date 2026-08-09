
// Type: Sagian.Controls.ShadedPanel




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [ToolboxBitmap(typeof (ShadedPanel), "Panels.ShadedPanel.bmp")]
  [Owner("Nate Terpstra")]
  public class ShadedPanel : FramedUserControl
  {
    private int FSteps;
    private GradientPainter FGradients;
    private Edges FEdges;
    private Color FLightColor;
    private Color FDarkColor;

    [DefaultValue(Edges.BottomRight)]
    public Edges Edges
    {
      get => this.FEdges;
      set
      {
        if (value == this.FEdges)
          return;
        this.FEdges = value;
        this.FrameSizeChanged();
      }
    }

    [DefaultValue(8)]
    public int Steps
    {
      get => this.FSteps;
      set
      {
        if (value == this.FSteps)
          return;
        this.FSteps = value;
        this.FrameSizeChanged();
      }
    }

    [DefaultValue(typeof (Color), "SystemColors.Control")]
    public Color LightColor
    {
      get => this.FLightColor;
      set
      {
        if (!(value != this.FLightColor))
          return;
        this.FLightColor = value;
        this.InvalidateFrame(false);
      }
    }

    [DefaultValue(typeof (Color), "SystemColors.ControlDarkDark")]
    public Color DarkColor
    {
      get => this.FDarkColor;
      set
      {
        if (!(value != this.FDarkColor))
          return;
        this.FDarkColor = value;
        this.InvalidateFrame(false);
      }
    }

    public ShadedPanel()
    {
      this.FSteps = 8;
      this.FGradients = new GradientPainter();
      this.FLightColor = SystemColors.Control;
      this.FDarkColor = SystemColors.ControlDarkDark;
      this.FEdges = Edges.BottomRight;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
        this.FGradients.Dispose();
      base.Dispose(disposing);
    }

    protected override void OnSystemColorsChanged(EventArgs e)
    {
      this.FGradients.InvalidateGradients();
      this.InvalidateFrame(false);
      base.OnSystemColorsChanged(e);
    }

    protected override void AdjustClientRect(ref Rectangle R) => this.FGradients.AdjustRectForGradient(ref R, this.FEdges, this.FSteps);

    protected override void OnPaintFrame(PaintEventArgs e) => this.FGradients.DrawGradientShadow(e.Graphics, e.ClipRectangle, this.FEdges, this.FLightColor, this.FDarkColor, false, this.FSteps);
  }
}
