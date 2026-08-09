 
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sagian.QueueEngine.Viewer
{
  internal class ActionBox : SelectableBox
  {
    private Sagian.QueueEngine.Action _action;
    private Color _borderColor = Color.Black;
    private Cell[] _cells;
    private int _uid;
    private GradientCellArc[] _arcs;
    private DateTime _startTime;

    public ActionBox(Rectangle p)
      : base(p)
    {
      this._uid = this.GetHashCode();
      this.SelectionStateChanged += new SelectionStateChangedHandler(this.OnSelectionStateChanged);
    }

    public DateTime StartTime
    {
      get => this._startTime;
      set => this._startTime = value;
    }

    public DateTime EndTime => this._startTime + this._action.TimeEstimate;

    public int UniqueID
    {
      get => this._uid;
      set => this._uid = value;
    }

    public Cell[] Cells
    {
      get => this._cells;
      set => this._cells = value;
    }

    public Sagian.QueueEngine.Action Action
    {
      get => this._action;
      set => this._action = value;
    }

    public Color BorderColor
    {
      get => this._borderColor;
      set => this._borderColor = value;
    }

    public override void OnGetFocus(Point offset, Point mouse, QueueBox q)
    {
      base.OnGetFocus(offset, mouse, q);
      if (!q._showRunningTime)
        return;
      ToolTip toolTip1 = q.toolTip1;
      QueueBox queueBox = q;
      string text = this.Text;
      TimeSpan timeSpan = this.StartTime - q._initialTime;
      string str1 = timeSpan.ToString();
      timeSpan = this._action.TimeEstimate;
      string str2 = timeSpan.ToString();
      string caption = string.Format("{0}\nStart Time: {1}, Duration: {2}", (object) text, (object) str1, (object) str2);
      toolTip1.SetToolTip((Control) queueBox, caption);
      q.toolTip1.Active = true;
    }

    public override void OnLoseFocus(Point offset, Point mouse, QueueBox q) => base.OnLoseFocus(offset, mouse, q);

    public override bool Contains(Rectangle r)
    {
      foreach (Cell cell in this._cells)
      {
        if (cell.Bounds.Contains(r) || cell.Bounds.IntersectsWith(r))
          return true;
      }
      return false;
    }

    public void Initialize(QueueBox q)
    {
      this._arcs = new GradientCellArc[Math.Max(0, this._cells.Length - 1)];
      for (int index = 1; index < this._cells.Length; ++index)
      {
        int num1 = q._rowHeight / 10;
        int x1 = this._cells[index - 1].Bounds.X + this._cells[index - 1].Bounds.Width - (int) ((double) q._columnSeparation / 1.5);
        int y = this._cells[index - 1].Bounds.Y + this._cells[index - 1].Bounds.Height - num1;
        int x2 = this._cells[index].Bounds.X + this._cells[index].Bounds.Width + q._columnSeparation / 2;
        int num2 = this._cells[index].Bounds.Y + num1;
        this._arcs[index - 1] = new GradientCellArc();
        this._arcs[index - 1].Gradient = Box.RectFromCoords(new Point(x1, y), new Point(x2, num2 - 1));
        this._arcs[index - 1].Top = new Rectangle(x1, y, x2 - x1, (num2 - y) / 2);
        this._arcs[index - 1].Bottom = new Rectangle(x1, y + (num2 - y) / 2, x2 - x1, (num2 - y) / 2);
      }
    }

    public override Rectangle CalculatePaintBounds(QueueBox q)
    {
      Rectangle r1 = base.CalculatePaintBounds(q);
      foreach (GradientCellArc arc in this._arcs)
        r1 = RectUtils.Merge(RectUtils.Merge(r1, arc.Top), arc.Bottom);
      return r1;
    }

    public override void Draw(Graphics g, Point offset, QueueBox q)
    {
      if (q._showConnectingArcs)
      {
        foreach (GradientCellArc arc in this._arcs)
        {
          Rectangle gradient = arc.Gradient;
          Rectangle top = arc.Top;
          Rectangle bottom = arc.Bottom;
          if (this.CurrentState != SelectionState.Selected && this.HasFocus)
          {
            gradient.Offset(-2, -2);
            top.Offset(-2, -2);
            bottom.Offset(-2, -2);
          }
          gradient.Offset(offset);
          top.Offset(offset);
          bottom.Offset(offset);
          ActionBox.BlendArc(g, this.GetBlendedColor(), this.BorderColor, 2f, gradient, 45f, top, -90f, 90f);
          ActionBox.BlendArc(g, this.BorderColor, this.GetBlendedColor(), 2f, gradient, 90f, bottom, 0.0f, 90f);
        }
      }
      for (int index = 0; index < this._cells.Length; ++index)
        this._cells[index].Draw(g, offset, q, index == 0, index == this._cells.Length - 1);
    }

    public override bool HitTest(Point p)
    {
      foreach (Cell cell in this._cells)
      {
        if (cell.Contains(p))
          return true;
      }
      return false;
    }

    public virtual Color GetBlendedColor()
    {
      Color baseColor = QueueBox.ColorizeWithoutWhite(this.UniqueID);
      return this.CurrentState == SelectionState.Faded ? Color.FromArgb(32, baseColor) : baseColor;
    }

    public override void OnMouseDown(Point offset, Point mouse, QueueBox q)
    {
      if (!Box.ShiftKeyPressed() && !Box.CtrlKeyPressed())
        q.DeselectAll();
      if (Box.CtrlKeyPressed())
        this.CurrentState = this.CurrentState == SelectionState.Selected ? SelectionState.Normal : SelectionState.Selected;
      else
        this.CurrentState = SelectionState.Selected;
      this.InvalidateMe(q, offset);
    }

    public void OnSelectionStateChanged(object sender)
    {
    }

    public override void Fade(QueueBox q, Point offset)
    {
      if (this.CurrentState != SelectionState.Faded)
        this.InvalidateMe(q, offset);
      this.CurrentState = SelectionState.Faded;
    }

    public override void SelectActionsUsingResource(QueueBox q, Point offset, object res)
    {
      if (!this._action.Resources.Contains(res))
        return;
      this.CurrentState = SelectionState.Selected;
      this.InvalidateMe(q, offset);
    }

    public override void ToggleSelectActionsUsingResource(QueueBox q, Point offset, object res)
    {
      if (!this._action.Resources.Contains(res))
        return;
      if (this.CurrentState == SelectionState.Selected)
        this.CurrentState = SelectionState.Faded;
      else
        this.CurrentState = SelectionState.Selected;
      this.InvalidateMe(q, offset);
    }

    public static void BlendArc(
      Graphics g,
      Color c1,
      Color c2,
      float width,
      Rectangle rectArc,
      float gradientAngle,
      Rectangle rectGradient,
      float angle1,
      float sweep)
    {
      if (rectArc.Width <= 0 || rectArc.Height <= 0 || rectGradient.Width <= 0 || rectGradient.Height <= 0)
        return;
      LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectGradient, c1, c2, gradientAngle);
      g.DrawArc(new Pen((Brush) linearGradientBrush, width), rectArc, angle1, sweep);
    }
  }
}
