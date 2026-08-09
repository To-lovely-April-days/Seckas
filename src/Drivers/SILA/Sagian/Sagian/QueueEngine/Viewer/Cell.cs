 
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class Cell : Box
  {
    private ContextPanel _panel;
    private ActionBox _parent;
    private object _resource;

    public Cell(Rectangle rect)
      : base(rect)
    {
    }

    public object Resource
    {
      get => this._resource;
      set => this._resource = value;
    }

    public ActionBox Parent
    {
      get => this._parent;
      set => this._parent = value;
    }

    public ContextPanel Panel
    {
      get => this._panel;
      set => this._panel = value;
    }

    public bool Contains(Point p) => this.Bounds.Contains(p);

    public override void Draw(Graphics g, Point offset, QueueBox q) => this.Draw(g, offset, q, true, true);

    public void Draw(Graphics g, Point offset, QueueBox q, bool topMost, bool bottomMost)
    {
      this._panel.Alpha = 130;
      this._panel.Draw(g, offset, q);
      string text = this.Parent.Text;
      if (topMost && !bottomMost)
        text += "...";
      else if (!topMost && bottomMost)
        text = "..." + text;
      else if (!topMost && !bottomMost)
        text = "..." + text + "...";
      Rectangle rect = this.Parent.DrawCell(g, q, Box.Shift(this.Bounds, offset), this.Parent.GetBlendedColor(), this.Parent.BorderColor, !topMost, !bottomMost, text, this.Parent.CurrentState, this.Parent.HasFocus);
      if (!(this.Parent.Action.Node is EngineNode))
        return;
      EngineNode node = (EngineNode) this.Parent.Action.Node;
      if (node.State == EngineNodeState.Error)
      {
        Cell.DrawAlphaBorder(g, q, rect, q._errorColor, q._glowPixels);
      }
      else
      {
        int state = (int) node.State;
      }
    }

    public static void DrawAlphaBorder(
      Graphics g,
      QueueBox q,
      Rectangle rect,
      Color color,
      int width)
    {
      for (int index = 0; index < width; ++index)
      {
        Pen pen = new Pen((Brush) new SolidBrush(Color.FromArgb((int) ((float) byte.MaxValue * (float) (1.0 - (double) index / (double) width)), color)), 1f);
        g.DrawRectangle(pen, rect.X - 1 - index, rect.Y - 1 - index, rect.Width + 2 + index * 2, rect.Height + 2 + index * 2);
      }
    }
  }
}
