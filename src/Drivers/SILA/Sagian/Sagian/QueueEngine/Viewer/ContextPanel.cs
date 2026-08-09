 

using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class ContextPanel : Box
  {
    private int _alpha = 130;
    private ContextInfo _contextInfo;

    public int Alpha
    {
      get => this._alpha;
      set => this._alpha = value;
    }

    public ContextPanel(Cell cell, int colSep, int rowSep)
      : base(new Rectangle(0, 0, 0, 0))
    {
      Rectangle bounds = cell.Bounds;
      int x = bounds.X - colSep / 2;
      bounds = cell.Bounds;
      int y = bounds.Y - rowSep / 2;
      bounds = cell.Bounds;
      int width = bounds.Width + colSep;
      bounds = cell.Bounds;
      int height = bounds.Height + rowSep;
      this.Bounds = new Rectangle(x, y, width, height);
    }

    public ContextInfo ContextInfo
    {
      get => this._contextInfo;
      set => this._contextInfo = value;
    }

    public override void Draw(Graphics g, Point offset, QueueBox q)
    {
      if (this._contextInfo == null || q.ShowContexts != ShowContexts.Always && (q.ShowContexts != ShowContexts.WhenSelected || !this._contextInfo.Visible))
        return;
      this._contextInfo.Draw(g, q, this.Bounds, offset, this._alpha);
    }
  }
}
