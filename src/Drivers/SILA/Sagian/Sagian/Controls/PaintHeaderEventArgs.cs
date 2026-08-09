
// Type: Sagian.Controls.PaintHeaderEventArgs




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PaintHeaderEventArgs : EventArgs
  {
    [Description("The graphics object to use for painting the well.")]
    public readonly Graphics Graphics;
    [Description("The row of the well.")]
    public readonly int Row;
    [Description("The column of the well.")]
    public readonly int Column;
    [Description("The rectangle in client coordinates of the header block.")]
    public readonly Rectangle HeaderRectangle;
    [Description("Indicates if the header is currently pushed.")]
    public readonly bool Pushed;
    [Description("The text to display in the header.")]
    public string HeaderText;
    [Description("The control will draw this header.")]
    public bool DefaultDrawing;
    [Description("Do not exclude the header area from the background fill.")]
    public bool ExcludeHeaderRectangle;
    [Description("The brush to use when filling the header rectangle if DefaultDrawing is true.")]
    public Brush HeaderBrush;
    [Description("The brush to use when drawing text if DefaultDrawing is true.")]
    public Brush HeaderForeBrush;
    [Description("Draw a raised (or sunken) border if DefaultDrawing is true.")]
    public bool Draw3DBorder;
    [Description("The font to use when drawing the header text if DefaultDrawing is true.")]
    public Font HeaderFont;

    public PaintHeaderEventArgs(
      Graphics g,
      int row,
      int column,
      Rectangle headerRectangle,
      bool pushed,
      Brush headerBrush,
      Brush headerForeBrush,
      Font headerFont,
      string headerText)
    {
      this.Graphics = g;
      this.Row = row;
      this.Column = column;
      this.HeaderRectangle = headerRectangle;
      this.Pushed = pushed;
      this.Draw3DBorder = true;
      this.DefaultDrawing = true;
      this.ExcludeHeaderRectangle = true;
      this.HeaderBrush = headerBrush;
      this.HeaderForeBrush = headerForeBrush;
      this.HeaderFont = headerFont;
      this.HeaderText = headerText;
    }
  }
}
