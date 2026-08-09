
// Type: Sagian.Controls.LegendItemBrushEventArgs




using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class LegendItemBrushEventArgs : EventArgs
  {
    private Graphics _Graphics;
    private LegendItem _Item;
    private Rectangle _Bounds;
    private Brush _Brush;

    public Graphics Graphics => this._Graphics;

    public LegendItem Item => this._Item;

    public Rectangle Bounds => this._Bounds;

    public Brush Brush
    {
      get => this._Brush;
      set
      {
        this._Brush.Dispose();
        this._Brush = value;
      }
    }

    public LegendItemBrushEventArgs(LegendItem item, Rectangle bounds, Graphics g, Brush brush)
    {
      this._Brush = brush;
      this._Graphics = g;
      this._Bounds = bounds;
      this._Item = item;
    }

    public LegendItemBrushEventArgs(PaintLegendItemEventArgs args, Brush brush)
      : this(args.Item, args.Bounds, args.Graphics, brush)
    {
    }
  }
}
