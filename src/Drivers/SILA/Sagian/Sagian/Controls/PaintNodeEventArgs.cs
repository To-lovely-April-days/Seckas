
// Type: Sagian.Controls.PaintNodeEventArgs




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PaintNodeEventArgs : PaintEventArgs
  {
    public Point Origin;
    public Point OriginInTree;
    public Node Node;
    public Pen LinesPen;
    public bool PerformDefaultPaint;
    public Rectangle RowRect;

    public PaintNodeEventArgs(
      Graphics g,
      Rectangle clipRectangle,
      Point origin,
      Node node,
      Pen linesPen,
      Point originInTree)
      : this(g, clipRectangle, origin, node, linesPen, originInTree, clipRectangle)
    {
    }

    public PaintNodeEventArgs(
      Graphics g,
      Rectangle clipRectangle,
      Point origin,
      Node node,
      Pen linesPen,
      Point originInTree,
      Rectangle rowRect)
      : base(g, clipRectangle)
    {
      this.Origin = origin;
      this.Node = node;
      this.LinesPen = linesPen;
      this.PerformDefaultPaint = true;
      this.OriginInTree = originInTree;
      this.RowRect = rowRect;
    }
  }
}
