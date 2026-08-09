 
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class ContextInfo
  {
    private Color _color;
    private Rectangle _gradient;
    private int _contextDepth;
    private Context _context;
    private int _uid;
    private bool _visible = false;

    public ContextInfo(Context c)
    {
      this._context = c;
      this._contextDepth = ContextInfo.CalculateContextDepth(c);
      if (c != null)
        this._uid = c.GetHashCode();
      else
        this._uid = this.GetHashCode();
    }

    public bool Visible
    {
      get => this._visible;
      set => this._visible = value;
    }

    public int UniqueID
    {
      get => this._uid;
      set => this._uid = value;
    }

    public Color Color
    {
      get => this._color;
      set => this._color = value;
    }

    public Context Context
    {
      get => this._context;
      set => this._context = value;
    }

    public Rectangle GradientBounds
    {
      get => this._gradient;
      set => this._gradient = value;
    }

    public static int CalculateContextDepth(Context c)
    {
      int contextDepth = 0;
      for (; c != null; c = c.Parent)
        ++contextDepth;
      return contextDepth;
    }

    public void Draw(Graphics g, QueueBox q, Rectangle bounds, Point offset, int alpha)
    {
      Color color = Color.FromArgb(64, Color.FromArgb(alpha, this._color));
      g.FillRectangle((Brush) new SolidBrush(color), RectUtils.Shift(bounds, offset));
    }
  }
}
