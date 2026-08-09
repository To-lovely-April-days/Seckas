 
using System;
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal abstract class SelectableBox : Box
  {
    private SelectionState _currentState = SelectionState.Normal;
    private GradientPainter _gradientPainter;
    private Rectangle _paintBounds;

    public event SelectionStateChangedHandler SelectionStateChanged;

    public SelectableBox(Rectangle r)
      : base(r)
    {
      this._gradientPainter = new GradientPainter();
    }

    public SelectionState CurrentState
    {
      get => !this.Active ? SelectionState.Normal : this._currentState;
      set
      {
        this._currentState = value;
        this.DoSelectionStateChanged();
      }
    }

    public Rectangle PaintBounds
    {
      get => this._paintBounds;
      set => this._paintBounds = value;
    }

    protected void DoSelectionStateChanged()
    {
      if (this.SelectionStateChanged == null)
        return;
      this.SelectionStateChanged((object) this);
    }

    public override void InvalidateMe(QueueBox q, Point offset)
    {
      QueueBox queueBox = q;
      Rectangle paintBounds = this.PaintBounds;
      int x = paintBounds.X - 1;
      paintBounds = this.PaintBounds;
      int y = paintBounds.Y - 1;
      paintBounds = this.PaintBounds;
      int width = paintBounds.Width + 2;
      paintBounds = this.PaintBounds;
      int height = paintBounds.Height + 2;
      Rectangle rect = RectUtils.Shift(new Rectangle(x, y, width, height), offset);
      queueBox.InvalidateMe(rect);
    }

    public virtual Rectangle CalculatePaintBounds(QueueBox q)
    {
      int num1 = Math.Max(q._bumpPixels, q._glowPixels);
      int num2 = Math.Max(q._shadowPixels, q._glowPixels) * 2;
      Rectangle bounds = this.Bounds;
      int x = bounds.X - num1;
      bounds = this.Bounds;
      int y = bounds.Y - num1;
      bounds = this.Bounds;
      int width = bounds.Width + num2;
      bounds = this.Bounds;
      int height = bounds.Height + num2;
      return new Rectangle(x, y, width, height);
    }

    public Rectangle DrawCell(
      Graphics g,
      QueueBox q,
      Rectangle rect,
      Color filling,
      Color border,
      bool dashedTop,
      bool dashedBottom,
      string text,
      SelectionState state,
      bool focus)
    {
      DateTime now = DateTime.Now;
      Rectangle rectangle = rect;
      if (focus && state != SelectionState.Selected)
      {
        rectangle.Offset(-q._bumpPixels, -q._bumpPixels);
        Rectangle r = rectangle;
        r.X += q._shadowPixels;
        r.Y += q._shadowPixels;
        if (q._shadowPixels > 0)
          this._gradientPainter.DrawGradientShadow(g, r, Edges.BottomRight, Color.FromArgb(0, SystemColors.ControlDarkDark), Color.FromArgb((int) byte.MaxValue, SystemColors.ControlDarkDark), false, q._shadowPixels);
      }
      if (state == SelectionState.Faded)
        border = Color.FromArgb(128, border);
      if (state == SelectionState.Selected)
        filling = Color.FromArgb(210, filling);
      g.FillRectangle((Brush) new SolidBrush(filling), rectangle);
      Pen pen = new Pen((Brush) new SolidBrush(border), 1f);
      int x = rectangle.X;
      int y = rectangle.Y;
      int num1 = x + rectangle.Width;
      int num2 = y + rectangle.Height;
      if (!dashedTop)
        g.DrawLine(pen, x, y, num1, y);
      else
        RectUtils.DrawDashedHLine(g, y - 1, x, num1, 5, 5, border);
      if (!dashedBottom)
        g.DrawLine(pen, x, num2, num1, num2);
      else
        RectUtils.DrawDashedHLine(g, num2, x, num1, 5, 5, border);
      g.DrawLine(pen, x, y, x, num2);
      g.DrawLine(pen, num1, y, num1, num2);
      if ((double) filling.GetBrightness() < 0.49)
        this.DrawText(g, rectangle, new Point(0, 0), text, Color.White);
      else
        this.DrawText(g, rectangle, new Point(0, 0), text, Color.Black);
      if (state == SelectionState.Selected)
      {
        Color color = Color.FromArgb(64, SystemColors.Highlight);
        g.FillRectangle((Brush) new SolidBrush(color), rectangle);
        Rectangle r = rectangle;
        this._gradientPainter.AdjustRectForGradient(ref r, Edges.All, -q._glowPixels);
        ++r.Width;
        ++r.Height;
        if (dashedTop)
        {
          ++r.Height;
          --r.Y;
        }
        if (q._glowPixels > 0)
          this._gradientPainter.DrawGradientShadow(g, r, Edges.All, Color.FromArgb(0, SystemColors.Highlight), Color.FromArgb((int) byte.MaxValue, SystemColors.Highlight), q.InvertedGradient, q._glowPixels);
      }
      q._cellTime += DateTime.Now - now;
      return rectangle;
    }

    public override void OnGetFocus(Point offset, Point mouse, QueueBox q)
    {
      base.OnGetFocus(offset, mouse, q);
      this.InvalidateMe(q, offset);
    }

    public override void OnLoseFocus(Point offset, Point mouse, QueueBox q)
    {
      base.OnLoseFocus(offset, mouse, q);
      this.InvalidateMe(q, offset);
    }

    public override void OnMouseDown(Point offset, Point mouse, QueueBox q)
    {
      if (Box.CtrlKeyPressed())
        this.CurrentState = this.CurrentState == SelectionState.Selected ? SelectionState.Normal : SelectionState.Selected;
      else
        this.CurrentState = SelectionState.Selected;
    }

    public override void Deselect(QueueBox q, Point offset)
    {
      int currentState = (int) this.CurrentState;
      this.CurrentState = SelectionState.Normal;
    }
  }
}
