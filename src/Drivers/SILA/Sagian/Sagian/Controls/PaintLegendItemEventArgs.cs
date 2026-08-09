
// Type: Sagian.Controls.PaintLegendItemEventArgs




using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class PaintLegendItemEventArgs : EventArgs
  {
    private Graphics _Graphics;
    private LegendItem _Item;
    private Rectangle _Bounds;
    private bool _PerformDefaultPaint = true;

    public Graphics Graphics => this._Graphics;

    public LegendItem Item => this._Item;

    public Rectangle Bounds => this._Bounds;

    public bool PerformDefaultPaint
    {
      get => this._PerformDefaultPaint;
      set => this._PerformDefaultPaint = value;
    }

    public PaintLegendItemEventArgs(LegendItem item, Rectangle bounds, Graphics g)
    {
      this._Graphics = g;
      this._Item = item;
      this._Bounds = bounds;
    }
  }
}
