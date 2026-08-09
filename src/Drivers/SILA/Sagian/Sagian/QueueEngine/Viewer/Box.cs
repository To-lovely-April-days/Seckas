 

using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.QueueEngine.Viewer
{
  internal abstract class Box
  {
    internal bool _visited;
    private Color _mainColor = Color.Yellow;
    private Color _textColor = Color.Black;
    private Font _textFont;
    private Point _textOffset = new Point(2, 2);
    private Stack _clipStack;
    private bool _hasFocus;
    private string _text = "";
    private Rectangle _bounds;
    private bool _active = true;

    private void PushClip(Graphics g, Rectangle rect)
    {
      this._clipStack.Push((object) g.Clip);
      g.Clip = new Region(rect);
    }

    private void PopClip(Graphics g) => g.Clip = (Region) this._clipStack.Pop();

    public Rectangle Bounds
    {
      get => this._bounds;
      set => this._bounds = value;
    }

    public int Width
    {
      get => this._bounds.Width;
      set => this._bounds.Width = value;
    }

    public int Height
    {
      get => this._bounds.Height;
      set => this._bounds.Height = value;
    }

    public Point Location
    {
      get => this._bounds.Location;
      set
      {
        this._bounds.X = value.X;
        this._bounds.Y = value.Y;
      }
    }

    public bool Active
    {
      get => this._active;
      set => this._active = value;
    }

    public string Text
    {
      get => this._text;
      set => this._text = value;
    }

    public Size Size
    {
      get => new Size(this._bounds.Width, this._bounds.Height);
      set
      {
        this._bounds.Width = value.Width;
        this._bounds.Height = value.Height;
      }
    }

    public Color MainColor
    {
      get => this._mainColor;
      set => this._mainColor = value;
    }

    public Color TextColor
    {
      get => this._textColor;
      set => this._textColor = value;
    }

    public Font Font
    {
      get => this._textFont;
      set => this._textFont = value;
    }

    public Point TextOffset
    {
      get => this._textOffset;
      set => this._textOffset = value;
    }

    public bool HasFocus => this._hasFocus;

    public Box(Rectangle p)
    {
      this._clipStack = new Stack();
      this._bounds = p;
      this._hasFocus = false;
    }

    public static bool ShiftKeyPressed() => (Control.ModifierKeys & Keys.Shift) != Keys.None;

    public static bool CtrlKeyPressed()
    {
      Keys modifierKeys = Control.ModifierKeys;
      return (modifierKeys & Keys.LControlKey) != Keys.None || (modifierKeys & Keys.RControlKey) != Keys.None || (modifierKeys & Keys.Control) != Keys.None;
    }

    public virtual void Draw(Graphics g, Point offset, QueueBox q) => this.DrawText(g, this.Bounds, offset, this.Text, this.TextColor);

    public virtual void DrawText(
      Graphics g,
      Rectangle cell,
      Point offset,
      string text,
      Color color)
    {
      this.PushClip(g, cell);
      if (text != null && text != string.Empty)
      {
        Rectangle layoutRectangle = RectUtils.Shift(cell, this._textOffset.X + offset.X, this._textOffset.Y + offset.Y);
        g.DrawString(text, this._textFont, (Brush) new SolidBrush(color), (RectangleF) layoutRectangle, new StringFormat(StringFormatFlags.LineLimit));
      }
      this.PopClip(g);
    }

    public virtual bool Contains(Rectangle r) => this.Bounds.Contains(r) || this.Bounds.IntersectsWith(r);

    public virtual bool HitTest(Point p) => this.Active && this.Bounds.Contains(p);

    public virtual void OnGetFocus(Point offset, Point mouse, QueueBox q)
    {
      this._hasFocus = true;
      if (!(this.Text != string.Empty))
        return;
      q.toolTip1.SetToolTip((Control) q, this.Text);
      q.toolTip1.Active = true;
    }

    public virtual void OnLoseFocus(Point offset, Point mouse, QueueBox q)
    {
      this._hasFocus = false;
      q.toolTip1.Active = false;
    }

    public virtual void OnMouseDown(Point offset, Point mouse, QueueBox q)
    {
    }

    public virtual bool TestMouseDown(Point offset, Point mouse, QueueBox q)
    {
      if (!this.HasFocus || !this.Active)
        return false;
      this.OnMouseDown(offset, mouse, q);
      return true;
    }

    public virtual void Deselect(QueueBox q, Point offset)
    {
    }

    public virtual void Fade(QueueBox q, Point offset)
    {
    }

    public virtual void SelectActionsUsingResource(QueueBox q, Point offset, object res)
    {
    }

    public virtual void ToggleSelectActionsUsingResource(QueueBox q, Point offset, object res)
    {
    }

    public virtual void InvalidateMe(QueueBox q, Point offset) => q.InvalidateMe(RectUtils.Shift(this.Bounds, offset));

    public virtual bool CheckForGetFocus(Point offset, Point mouse, QueueBox q)
    {
      if (this._hasFocus || !this.HitTest(mouse) || !this.Active)
        return false;
      this.OnGetFocus(offset, mouse, q);
      return true;
    }

    public virtual bool CheckForLoseFocus(Point offset, Point mouse, QueueBox q)
    {
      if (!this._hasFocus || this.HitTest(mouse) || !this.Active)
        return false;
      this.OnLoseFocus(offset, mouse, q);
      return true;
    }

    public virtual void DrawContext(Graphics g, Point offset, QueueBox q)
    {
    }

    public virtual void MarkAllUnvisited() => this._visited = false;

    public static Rectangle Shift(Rectangle r, Point p) => new Rectangle(r.X + p.X, r.Y + p.Y, r.Width, r.Height);

    public static Rectangle RectFromCoords(Point p1, Point p2) => new Rectangle(p1.X, p1.Y, Math.Abs(p2.X - p1.X), Math.Abs(p2.Y - p1.Y));

    public static Color BlendColors(Color c1, Color c2) => Color.FromArgb((int) Math.Min(c1.A, c2.A), ((int) c1.R + (int) c2.R) / 2, ((int) c1.G + (int) c2.G) / 2, ((int) c1.B + (int) c2.B) / 2);
  }
}
