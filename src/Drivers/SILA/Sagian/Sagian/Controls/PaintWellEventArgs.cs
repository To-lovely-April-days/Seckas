
// Type: Sagian.Controls.PaintWellEventArgs




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PaintWellEventArgs : EventArgs
  {
    [Description("The graphics object to use for painting the well.")]
    public readonly Graphics Graphics;
    [Description("The row of the well.")]
    public readonly int Row;
    [Description("The column of the well.")]
    public readonly int Column;
    [Description("The rectangle in client coordinates of the well.")]
    public Rectangle WellRectangle;
    [Description("Indicates if the well is currently selected.")]
    public readonly bool Selected;
    [Description("The control will draw this well.")]
    public bool DefaultDrawing;
    [Description("The brush to use when filling the well rectangle if DefaultDrawing is true.")]
    public Brush WellBrush;
    [Description("The pen to use when outlining the well rectangle if DefaultDrawing is true.")]
    public Pen WellPen;

    public PaintWellEventArgs(
      Graphics g,
      int row,
      int column,
      Rectangle wellRectangle,
      bool selected,
      Brush wellBrush,
      Pen wellPen)
    {
      this.Graphics = g;
      this.Row = row;
      this.Column = column;
      this.WellRectangle = wellRectangle;
      this.Selected = selected;
      this.DefaultDrawing = true;
      this.WellBrush = wellBrush;
      this.WellPen = wellPen;
    }
  }
}
