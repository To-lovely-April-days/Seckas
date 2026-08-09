
// Type: Sagian.Controls.Grid.GridViewWindow




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class GridViewWindow : UserControl
  {
    private Container components = (Container) null;
    private GridView _View;
    private Point _MouseDownAt;
    private MouseButtons _LastButtonClicked;
    private bool NeedToUpdateScrollbars = false;
    private bool _Thumbtrack = false;
    private bool _UpdatingScrollbars = false;

    public GridViewWindow()
    {
      this.InitializeComponent();
      this.TabStop = false;
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.UserMouse | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint, true);
      this.SetStyle(ControlStyles.DoubleBuffer, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    public Point LocationOnGridBase
    {
      get
      {
        Point location1 = this.Location;
        Control parent = this.Parent;
        while (true)
        {
          switch (parent)
          {
            case GridBase _:
            case null:
              goto label_3;
            default:
              ref Point local = ref location1;
              int x1 = location1.X;
              Point location2 = parent.Location;
              int x2 = location2.X;
              int x3 = x1 + x2;
              int y1 = location1.Y;
              location2 = parent.Location;
              int y2 = location2.Y;
              int y3 = y1 + y2;
              local = new Point(x3, y3);
              parent = parent.Parent;
              continue;
          }
        }
label_3:
        return location1;
      }
    }

    public GridView View
    {
      get => this._View;
      set
      {
        if (this._View == value)
          return;
        if (this._View != null)
          this.UnhookViewEvents(this._View);
        this._View = value;
        if (this._View == null)
          return;
        this.HookViewEvents(this._View);
      }
    }

    public GridBase Owner => this.View.Owner;

    public GridCore Core => this.Owner.Core;

    public event EventHandler ScrollPositionChanged;

    protected virtual void OnScrollPositionChanged(EventArgs e)
    {
      if (this.ScrollPositionChanged == null)
        return;
      this.ScrollPositionChanged((object) this, e);
    }

    private void HookViewEvents(GridView view)
    {
      view.ShowHorizontalScrollbarChanged += new EventHandler(this.view_ShowHorizontalScrollbarChanged);
      view.ShowVerticalScrollbarChanged += new EventHandler(this.view_ShowVerticalScrollbarChanged);
      view.OffsetChanged += new EventHandler(this.view_OffsetChanged);
      view.Core.RowHeightChanged += new RowHeightChangedEventHandler(this.Core_RowHeightChanged);
      view.Core.ColumnWidthChanged += new ColumnWidthChangedEventHandler(this.Core_ColumnWidthChanged);
      view.Core.Rows.RowUpdateFinished += new EventHandler(this.Rows_RowUpdateFinished);
      view.Core.Columns.ColumnUpdateFinished += new EventHandler(this.Columns_ColumnUpdateFinished);
    }

    private void UnhookViewEvents(GridView view)
    {
      view.ShowHorizontalScrollbarChanged -= new EventHandler(this.view_ShowHorizontalScrollbarChanged);
      view.ShowVerticalScrollbarChanged -= new EventHandler(this.view_ShowVerticalScrollbarChanged);
      view.OffsetChanged -= new EventHandler(this.view_OffsetChanged);
      view.Core.RowHeightChanged -= new RowHeightChangedEventHandler(this.Core_RowHeightChanged);
      view.Core.ColumnWidthChanged -= new ColumnWidthChangedEventHandler(this.Core_ColumnWidthChanged);
      view.Core.Rows.RowUpdateFinished -= new EventHandler(this.Rows_RowUpdateFinished);
      view.Core.Columns.ColumnUpdateFinished -= new EventHandler(this.Columns_ColumnUpdateFinished);
    }

    private void view_ShowHorizontalScrollbarChanged(object sender, EventArgs e) => this.UpdateScrollbars();

    private void view_ShowVerticalScrollbarChanged(object sender, EventArgs e) => this.UpdateScrollbars();

    private void view_OffsetChanged(object sender, EventArgs e)
    {
      int x = this.View.Offset.X;
      int y = this.View.Offset.Y;
      if (x != this.HorzScrollPos && this.View.ShowHorizontalScrollbar)
        this.ScrollHTo(x);
      if (y == this.VertScrollPos || !this.View.ShowVerticalScrollbar)
        return;
      this.ScrollTo(y);
    }

    private void Core_RowHeightChanged(object sender, RowHeightChangedEventArgs e)
    {
      if (this.Core.Rows.Updating || this.Owner.IsUpdating)
        return;
      this.UpdateScrollbars();
    }

    private void Core_ColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e)
    {
      if (this.Core.Columns.Updating || this.Owner.IsUpdating)
        return;
      this.UpdateScrollbars();
    }

    private void Rows_RowUpdateFinished(object sender, EventArgs e) => this.UpdateScrollbars();

    private void Columns_ColumnUpdateFinished(object sender, EventArgs e) => this.UpdateScrollbars();

    public Point RelativizePointToParent(Point p)
    {
      Point locationOnGridBase = this.LocationOnGridBase;
      return new Point(locationOnGridBase.X + p.X, locationOnGridBase.Y + p.Y);
    }

    protected override void OnGotFocus(EventArgs e)
    {
      base.OnGotFocus(e);
      if (!(this.Core.ActiveCell != (Cell) null))
        return;
      this.Owner.InvalidateCellAndSurroundingArea(this.Core.ActiveCell);
    }

    protected override void OnLostFocus(EventArgs e)
    {
      base.OnLostFocus(e);
      if (!(this.Core.ActiveCell != (Cell) null))
        return;
      this.Owner.InvalidateCellAndSurroundingArea(this.Core.ActiveCell);
    }

    protected override bool ProcessKeyPreview(ref Message m) => this.IsInputKey((Keys) ((int) m.WParam & (int) ushort.MaxValue)) ? this.ProcessKeyEventArgs(ref m) : base.ProcessKeyPreview(ref m);

    protected override void OnLoad(EventArgs e)
    {
      base.OnLoad(e);
      if (!this.NeedToUpdateScrollbars)
        return;
      this.BeginInvoke((Delegate) new EventHandler(this.UpdateScrollbarsHandler), (object) this, (object) EventArgs.Empty);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
      if (this.Owner.InputHandler.OnKeyDown(e.KeyCode, e.Modifiers))
        return;
      base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
      if (this.Owner.InputHandler.OnKeyUp(e.KeyCode, e.Modifiers))
        return;
      base.OnKeyUp(e);
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      if (this.Owner.InputHandler.OnKeyPress(e.KeyChar, Control.ModifierKeys))
        return;
      base.OnKeyPress(e);
    }

    protected override bool IsInputKey(Keys keyData) => this.Owner.InputHandler.IsInputKey(keyData, Control.ModifierKeys);

    protected override void OnMouseDown(MouseEventArgs e)
    {
      this._MouseDownAt = this.RelativizePointToParent(new Point(e.X, e.Y));
      this._LastButtonClicked = e.Button;
      if (this.Owner.InputHandler.OnMouseDown(this.RelativizePointToParent(new Point(e.X, e.Y)), e.Button, Control.ModifierKeys))
        return;
      base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      if (this.Owner.InputHandler.OnMouseUp(this.RelativizePointToParent(new Point(e.X, e.Y)), e.Button, Control.ModifierKeys))
        return;
      base.OnMouseUp(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      if (this.Owner.InputHandler.OnMouseMove(this.RelativizePointToParent(new Point(e.X, e.Y)), e.Button, Control.ModifierKeys))
        return;
      base.OnMouseMove(e);
    }

    protected override void OnClick(EventArgs e)
    {
      if (this.Owner.InputHandler.OnClick(this._MouseDownAt, this._LastButtonClicked, Control.ModifierKeys))
        return;
      base.OnClick(e);
    }

    protected override void OnDoubleClick(EventArgs e)
    {
      if (this.Owner.InputHandler.OnDoubleClick(this._MouseDownAt, this._LastButtonClicked, Control.ModifierKeys))
        return;
      base.OnDoubleClick(e);
    }

    protected override void Select(bool directed, bool forward)
    {
      base.Select(directed, forward);
      if (!(this.Core.ActiveCell == (Cell) null))
        return;
      this.Core.ResetActiveCell(FocusChangeReason.Keyboard);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      this.View.DrawCells(e.Graphics, new Point(0, 0));
      if (!this.Owner.IsPrimaryView(this.View))
        return;
      this.Owner.UpdateNonPrimaryViews();
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
      base.OnPaintBackground(pevent);
      if (!this.Owner.GridRenderer.ExtendHeaderBackground || this.Owner.Rows.Count <= 0 || this.Owner.Columns.Count <= 0)
        return;
      if (this.View.ViewType == GridViewType.ColumnHeader)
      {
        Rectangle rectangle = this.View.RelativeCellBounds(this.Owner.Cells[0, this.Owner.Columns.Count - 1]);
        int x = rectangle.X + rectangle.Width;
        Rectangle rect = new Rectangle(x, rectangle.Y, this.Width - x, rectangle.Height);
        if (rect.Width <= 0 || rect.Height <= 0)
          return;
        using (Brush brush = this.Core.ColumnHeaderTemplate.Format.Background.CreateBrush(rect))
          pevent.Graphics.FillRectangle(brush, rect);
        using (Pen pen = new Pen(Color.Black, 1f))
          pevent.Graphics.DrawLine(pen, new Point(rect.Left, rect.Bottom - 1), new Point(rect.Right, rect.Bottom - 1));
      }
      else
      {
        if (this.View.ViewType != GridViewType.RowHeader)
          return;
        Rectangle rectangle = this.View.RelativeCellBounds(this.Owner.Cells[this.Owner.Rows.Count - 1, 0]);
        int y = rectangle.Y + rectangle.Height;
        Rectangle rect = new Rectangle(rectangle.X, y, rectangle.Width, this.Height - y);
        if (rect.Width <= 0 || rect.Height <= 0)
          return;
        using (Brush brush = this.Core.RowHeaderTemplate.Format.Background.CreateBrush(rect))
          pevent.Graphics.FillRectangle(brush, rect);
        using (Pen pen = new Pen(Color.Black, 1f))
          pevent.Graphics.DrawLine(pen, new Point(rect.Right - 1, rect.Top), new Point(rect.Right - 1, rect.Bottom));
      }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
      base.OnMouseWheel(e);
      if (this.View.ViewType != GridViewType.Cells)
        return;
      this.ScrollBy(-e.Delta);
    }

    protected int VertScrollPos => this.IsHandleCreated ? NativeMethods.GetScrollPos(this.Handle, 1) : 0;

    protected int HorzScrollPos => this.IsHandleCreated ? NativeMethods.GetScrollPos(this.Handle, 0) : 0;

    public void ScrollHBy(int deltaX)
    {
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
      int horzScrollPos = this.HorzScrollPos;
      int pos = Math.Max(Math.Min(horzScrollPos + deltaX, lpsi.nMax - this.ClientSize.Width), lpsi.nMin);
      if (pos == horzScrollPos)
        return;
      this.ScrollHTo(pos);
    }

    public void ScrollBy(int deltaY)
    {
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
      int vertScrollPos = this.VertScrollPos;
      int pos = Math.Max(Math.Min(vertScrollPos + deltaY, lpsi.nMax - this.ClientSize.Height), lpsi.nMin);
      if (pos == vertScrollPos)
        return;
      this.ScrollTo(pos);
    }

    public void ScrollHTo(int pos)
    {
      if (pos < 0)
        return;
      int horzScrollPos = this.HorzScrollPos;
      if (horzScrollPos == pos)
        return;
      NativeMethods.RECT prcUpdate = new NativeMethods.RECT();
      NativeMethods.SetScrollPos(this.Handle, 0, pos, true);
      NativeMethods.ScrollWindowEx(this.Handle, horzScrollPos - pos, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref prcUpdate, 1);
      this.Invalidate(NativeMethods.RECT.ToRectangle(prcUpdate), true);
      this.OnScrollPositionChanged(EventArgs.Empty);
      this.View.Offset = new Point(this.HorzScrollPos, this.VertScrollPos);
    }

    public void ScrollTo(int pos)
    {
      int vertScrollPos = this.VertScrollPos;
      if (vertScrollPos == pos)
        return;
      int val2 = Math.Max(this.View.CanvasSize.Height - this.ClientSize.Height, 0);
      pos = Math.Max(pos, 0);
      pos = Math.Min(pos, val2);
      int dy = vertScrollPos - pos;
      NativeMethods.RECT prcUpdate = new NativeMethods.RECT();
      NativeMethods.ScrollWindowEx(this.Handle, 0, dy, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref prcUpdate, 1);
      this.Invalidate(NativeMethods.RECT.ToRectangle(prcUpdate), true);
      NativeMethods.SetScrollPos(this.Handle, 1, pos, true);
      this.OnScrollPositionChanged(EventArgs.Empty);
      this.View.Offset = new Point(this.HorzScrollPos, this.VertScrollPos);
    }

    protected internal int HorzScrollHeight => !this.HorzScrollbarShowing ? 0 : SystemInformation.HorizontalScrollBarHeight;

    protected internal int VertScrollWidth => !this.VertScrollbarShowing ? 0 : SystemInformation.VerticalScrollBarWidth;

    public bool HorzScrollbarShowing
    {
      get
      {
        if (!this.IsHandleCreated)
          return false;
        NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
        lpsi.fMask = 1U;
        NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
        return lpsi.nMax > this.ClientSize.Width;
      }
    }

    public bool VertScrollbarShowing
    {
      get
      {
        if (!this.IsHandleCreated)
          return false;
        NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
        lpsi.fMask = 1U;
        NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
        return lpsi.nMax > this.ClientSize.Height;
      }
    }

    public event EventHandler HorzScrollbarShowingChanged;

    protected virtual void OnHorzScrollbarShowingChanged(EventArgs e)
    {
      if (this.HorzScrollbarShowingChanged == null)
        return;
      this.HorzScrollbarShowingChanged((object) this, e);
    }

    public event EventHandler VertScrollbarShowingChanged;

    protected virtual void OnVertScrollbarShowingChanged(EventArgs e)
    {
      if (this.VertScrollbarShowingChanged == null)
        return;
      this.VertScrollbarShowingChanged((object) this, e);
    }

    public void UpdateScrollbars()
    {
      if (this.Owner.IsUpdatingScrollbars)
        return;
      if (!this.IsHandleCreated)
      {
        this.NeedToUpdateScrollbars = true;
      }
      else
      {
        this.NeedToUpdateScrollbars = false;
        this.UpdateVerticalScrollbar();
        if (this.UpdateHorizontalScrollbar())
          this.UpdateVerticalScrollbar();
        Point offset;
        int num1;
        if (!this.View.ShowHorizontalScrollbar)
        {
          offset = this.View.Offset;
          num1 = offset.X;
        }
        else
          num1 = this.HorzScrollPos;
        int x = num1;
        int num2;
        if (!this.View.ShowVerticalScrollbar)
        {
          offset = this.View.Offset;
          num2 = offset.Y;
        }
        else
          num2 = this.VertScrollPos;
        int y = num2;
        offset = this.View.Offset;
        if (offset.X == x)
        {
          offset = this.View.Offset;
          if (offset.Y == y)
            return;
        }
        this.OnScrollPositionChanged(EventArgs.Empty);
        this.View.Offset = new Point(x, y);
        this.Invalidate();
        if (this.Owner.ActiveView == null)
          return;
        this.Owner.ActiveView.EndInPlaceEdit(true);
      }
    }

    protected bool UpdateVerticalScrollbar()
    {
      bool scrollbarShowing = this.VertScrollbarShowing;
      Size size;
      int num;
      if (!this.View.ShowVerticalScrollbar)
      {
        num = 0;
      }
      else
      {
        size = this.View.CanvasSize;
        num = size.Height;
      }
      int max = num;
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      size = this.ClientSize;
      int height = size.Height;
      NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
      if (lpsi.nMax != max || (long) lpsi.nPage != (long) height)
      {
        lpsi = new NativeMethods.SCROLLINFO(0, max, height);
        NativeMethods.SetScrollInfo(this.Handle, 1, ref lpsi, true);
      }
      if (scrollbarShowing != this.VertScrollbarShowing)
        this.OnVertScrollbarShowingChanged(EventArgs.Empty);
      return scrollbarShowing != this.VertScrollbarShowing;
    }

    protected bool UpdateHorizontalScrollbar()
    {
      bool scrollbarShowing = this.HorzScrollbarShowing;
      Size size;
      int num;
      if (!this.View.ShowHorizontalScrollbar)
      {
        num = 0;
      }
      else
      {
        size = this.View.CanvasSize;
        num = size.Width;
      }
      int max = num;
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      size = this.ClientSize;
      int width = size.Width;
      NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
      if (lpsi.nMax != max || (long) lpsi.nPage != (long) width)
      {
        lpsi = new NativeMethods.SCROLLINFO(0, max, width);
        NativeMethods.SetScrollInfo(this.Handle, 0, ref lpsi, true);
      }
      if (scrollbarShowing != this.HorzScrollbarShowing)
        this.OnHorzScrollbarShowingChanged(EventArgs.Empty);
      return scrollbarShowing != this.HorzScrollbarShowing;
    }

    protected virtual void OnThumbTrackChanged()
    {
    }

    protected bool Thumbtrack
    {
      get => this._Thumbtrack;
      set
      {
        if (this._Thumbtrack == value)
          return;
        this._Thumbtrack = value;
        this.OnThumbTrackChanged();
      }
    }

    private void WhenResized()
    {
      if (this._UpdatingScrollbars || this.Owner.IsUpdating)
        return;
      this._UpdatingScrollbars = true;
      try
      {
        this.UpdateScrollbars();
      }
      finally
      {
        this._UpdatingScrollbars = false;
      }
    }

    protected override void OnResize(EventArgs e)
    {
      this.WhenResized();
      base.OnResize(e);
    }

    protected override void OnMove(EventArgs e)
    {
      base.OnMove(e);
      if (!this.View.PerformingInPlaceEdit)
        return;
      this.Owner.EndInPlaceEdit(true);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
      base.OnSizeChanged(e);
      Rectangle rectangle1 = Rectangle.Empty;
      Rectangle rectangle2 = Rectangle.Empty;
      if (this.Core.ActiveCell != (Cell) null)
        rectangle1 = this.Owner.GetCellBounds(this.Core.ActiveCell);
      this.View.Size = this.ClientSize;
      if (this.Core.ActiveCell != (Cell) null)
        rectangle2 = this.Owner.GetCellBounds(this.Core.ActiveCell);
      if (this.Owner.ActiveView == null || !this.Owner.ActiveView.PerformingInPlaceEdit || !(rectangle1 != rectangle2))
        return;
      this.Owner.ActiveView.EndInPlaceEdit(true);
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 7:
        case 8:
          this.Invalidate();
          this.Update();
          base.WndProc(ref m);
          break;
        case 31:
        case 533:
          this.Update();
          base.WndProc(ref m);
          break;
        case 276:
          this.Owner.EndInPlaceEdit(true);
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              if (this.View.FirstColumnInView > 0)
              {
                this.ScrollHBy(-this.Core.Columns[this.View.FirstColumnInView - 1].Width);
                break;
              }
              this.ScrollHBy(-this.Core.Columns[this.View.FirstColumnInView].Width);
              break;
            case 1:
              this.ScrollHBy(this.Core.Columns[this.View.FirstColumnInView].Width + 1);
              break;
            case 2:
              this.ScrollHBy(-this.ClientSize.Width);
              break;
            case 3:
              this.ScrollHBy(this.ClientSize.Width);
              break;
            case 4:
              this._Thumbtrack = false;
              if (!this.Owner.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
                this.ScrollHTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 5:
              this.Thumbtrack = true;
              if (this.Owner.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
                this.ScrollHTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 8:
              this.Thumbtrack = false;
              break;
          }
          m.Result = IntPtr.Zero;
          break;
        case 277:
          this.Owner.EndInPlaceEdit(true);
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              if (this.View.FirstRowInView > 0)
              {
                this.ScrollBy(-this.Core.Rows[this.View.FirstRowInView - 1].Height);
                break;
              }
              this.ScrollBy(-this.Core.Rows[this.View.FirstRowInView].Height);
              break;
            case 1:
              this.ScrollBy(this.Core.Rows[this.View.FirstRowInView].Height);
              break;
            case 2:
              this.ScrollBy(-this.ClientSize.Height);
              break;
            case 3:
              this.ScrollBy(this.ClientSize.Height);
              break;
            case 4:
              this.Thumbtrack = false;
              if (!this.Owner.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
                this.ScrollTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 5:
              this.Thumbtrack = true;
              if (this.Owner.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
                this.ScrollTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 8:
              this.Thumbtrack = false;
              break;
          }
          m.Result = IntPtr.Zero;
          break;
        default:
          base.WndProc(ref m);
          break;
      }
    }

    private void UpdateScrollbarsHandler(object sender, EventArgs e) => this.UpdateScrollbars();
  }
}
