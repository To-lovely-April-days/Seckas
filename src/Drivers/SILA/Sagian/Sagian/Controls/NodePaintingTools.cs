
// Type: Sagian.Controls.NodePaintingTools




using Sagian.TestingFramework;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodePaintingTools
  {
    public Graphics Graphics;
    public Rectangle ContentsRect;
    public Brush BackBrush;
    public Brush RowBrush;
    public Brush TextBrush;
    public StringFormat Format;
    public Font Font;
    public bool PerformDefaultPaint;

    public NodePaintingTools(
      Graphics graphics,
      Rectangle contents,
      Brush backBrush,
      Brush rowBrush,
      Brush textBrush,
      StringFormat format,
      Font font)
    {
      this.Graphics = graphics;
      this.ContentsRect = contents;
      this.BackBrush = backBrush;
      this.RowBrush = rowBrush;
      this.TextBrush = textBrush;
      this.Format = format;
      this.Font = font;
      this.PerformDefaultPaint = true;
    }
  }
}
