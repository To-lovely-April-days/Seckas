
// Type: Sagian.Controls.ListViewEx




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ListViewEx : ListView, ISupportInitialize
  {
    private const int TimerID = 13;
    private StretchMode _stretchMode = StretchMode.LastColumn;
    private bool _stretchAfter;
    private int _autoSizeColumn = -1;
    private double[] _columnWidths;
    private bool _updating;
    private ListViewEx.HeaderCapture _header;
    private bool _columnResize = true;
    private bool _ShowInsertMarker = false;
    private bool _ScrollOnDrag = true;
    private bool _initializing = false;
    private int scrollMsg = 0;
    private static ListViewItem NoItem = new ListViewItem();
    private ListViewItem _LastItem = ListViewEx.NoItem;
    private ListViewItem _DropTarget = (ListViewItem) null;

    public virtual void BeginInit() => this._initializing = true;

    public virtual void EndInit()
    {
      this.CacheColumnWidths();
      this._initializing = false;
      this.StretchColumns(this.ClientSize.Width);
    }

    [Category("ListView")]
    [Description("Allow the user to resize the columns with the mouse.")]
    [DefaultValue(true)]
    public bool ColumnResize
    {
      get => this._columnResize;
      set
      {
        if (value == this._columnResize)
          return;
        this._columnResize = value;
        if (!this.IsHandleCreated)
          return;
        if (this._columnResize)
          this.DisposeHeaderCapture();
        else
          this.RecreateHeaderCapture();
      }
    }

    [Description("Sets the mode for auto-sizing columns when in Detail view.")]
    [Category("ListView")]
    [DefaultValue(StretchMode.LastColumn)]
    public StretchMode StretchMode
    {
      get => this._stretchMode;
      set
      {
        if (value == this._stretchMode)
          return;
        this._stretchMode = value;
        this._columnWidths = (double[]) null;
      }
    }

    [DefaultValue(-1)]
    [Description("Sets the index of the column to fill the remaining client area when StretchMode is set to ArbitraryColumn.")]
    [Category("ListView")]
    public int AutoSizeColumn
    {
      get => this._autoSizeColumn;
      set
      {
        this._autoSizeColumn = value;
        this._stretchMode = StretchMode.ArbitraryColumn;
      }
    }

    [DefaultValue(false)]
    [Category("ListView")]
    [Description("Displays an insert marker (in Detail View) during drag operations to provide feedback.")]
    public bool ShowInsertMarker
    {
      get => this._ShowInsertMarker;
      set => this._ShowInsertMarker = value;
    }

    [Description("Scrolls the items during drag operations that hover around the edges of the client area.")]
    [DefaultValue(true)]
    [Category("Behavior")]
    public bool ScrollOnDrag
    {
      get => this._ScrollOnDrag;
      set => this._ScrollOnDrag = value;
    }

    [Category("ListView")]
    [Description("Returns the ClientRectangle, excluding the header area.")]
    [Browsable(false)]
    public Rectangle ViewRectangle
    {
      get
      {
        Rectangle clientRectangle = this.ClientRectangle;
        IntPtr hWnd = NativeMethods.SendMessage(this.Handle, 4127, 0, 0);
        if (hWnd != IntPtr.Zero)
        {
          NativeMethods.RECT lParam = new NativeMethods.RECT();
          if (NativeMethods.SendMessage(hWnd, 4615, 0, ref lParam) != IntPtr.Zero)
          {
            clientRectangle.Y += lParam.bottom - lParam.top;
            clientRectangle.Height -= lParam.bottom - lParam.top;
          }
        }
        return clientRectangle;
      }
    }

    [Browsable(false)]
    [Description("Indicates the item that the insert marker is just before for drag and drop operations.\r\nIf DropTarget is null, insert point is after the last item in the list.")]
    public ListViewItem DropTarget => this._DropTarget;

    public int ColumnOrderToIndex(int order) => (int) NativeMethods.SendMessage(this.HeaderHandle, 4623, order, 0);

    public int ColumnIndexToOrder(int index)
    {
      NativeMethods.HDITEM lParam = new NativeMethods.HDITEM();
      lParam.mask = 128U;
      NativeMethods.SendMessage(this.HeaderHandle, 4611, index, ref lParam);
      return lParam.iOrder;
    }

    protected int ClientWindowDifference()
    {
      NativeMethods.RECT lpRect;
      NativeMethods.GetWindowRect(this.Handle, out lpRect);
      return lpRect.right - lpRect.left - this.ClientSize.Width;
    }

    protected void RecalcColumnWidths()
    {
      this._columnWidths = (double[]) null;
      this.CacheColumnWidths();
      this.StretchColumns(this.ClientSize.Width);
    }

    protected void CacheColumnWidths()
    {
      if (this._columnWidths != null || this.Columns.Count == 0)
        return;
      double num = 0.0;
      for (int index = 0; index < this.Columns.Count; ++index)
        num += (double) this.Columns[index].Width;
      this._columnWidths = new double[this.Columns.Count];
      for (int index = 0; index < this.Columns.Count; ++index)
        this._columnWidths[index] = (double) this.Columns[index].Width / num;
    }

    protected void StretchColumn(int columnIndex, int width)
    {
      if (this._initializing || columnIndex < 0 || columnIndex >= this.Columns.Count)
        return;
      int num = width;
      for (int index = 0; index < this.Columns.Count; ++index)
      {
        if (index != columnIndex)
          num -= this.Columns[index].Width;
      }
      this._updating = true;
      try
      {
        this.Columns[columnIndex].Width = num;
      }
      finally
      {
        this._updating = false;
      }
    }

    protected void StretchAllColumns(int width)
    {
      if (this._initializing || this._columnWidths == null || this.Columns.Count == 0)
        return;
      int num1 = width;
      int num2 = 0;
      bool flag = width == this.Width;
      this._updating = true;
      try
      {
        if (flag)
        {
          for (int index = 0; index < this.Columns.Count; ++index)
            num2 += this.Columns[index].Width;
        }
        for (int index = 0; index < this.Columns.Count - 1; ++index)
        {
          double columnWidth = this._columnWidths[index];
          int colWidth = this.Columns[index].Width;
          if (this.GetColumnSize(width, index, ref columnWidth, ref colWidth))
            colWidth = (int) Math.Round(columnWidth * (double) width);
          if (flag)
          {
            num2 = num2 - this.Columns[index].Width + colWidth;
            if (num2 > width)
              this.Columns[index + 1].Width -= num2 + colWidth - width;
          }
          this.Columns[index].Width = colWidth;
          num1 -= colWidth;
        }
        this.Columns[this.Columns.Count - 1].Width = num1;
      }
      finally
      {
        this._updating = false;
      }
    }

    protected virtual void StretchColumns(int width)
    {
      if (this._initializing || this._stretchMode == StretchMode.ArbitraryColumn && this.AutoSizeColumn < 0 || !this.IsHandleCreated)
        return;
      switch (this._stretchMode)
      {
        case StretchMode.FirstColumn:
          this.StretchColumn(0, width);
          break;
        case StretchMode.LastColumn:
          this.StretchColumn(this.Columns.Count - 1, width);
          break;
        case StretchMode.ArbitraryColumn:
          this.StretchColumn(this.AutoSizeColumn, width);
          break;
        case StretchMode.AllColumns:
          this.StretchAllColumns(width);
          break;
      }
    }

    protected void DisposeHeaderCapture()
    {
      if (this._header == null)
        return;
      this._header.ReleaseHandle();
      this._header = (ListViewEx.HeaderCapture) null;
    }

    protected IntPtr HeaderHandle => NativeMethods.SendMessage(this.Handle, 4127, 0, 0);

    protected void RecreateHeaderCapture()
    {
      this.DisposeHeaderCapture();
      IntPtr headerHandle = this.HeaderHandle;
      if (!(headerHandle != IntPtr.Zero))
        return;
      this._header = new ListViewEx.HeaderCapture(headerHandle);
    }

    [Category("ListView")]
    [Description("This event will fire when the StretchMode is set to AllColumns.\nSet the PercentWidth to a value between 0 and 1.")]
    public event ListViewColumnSizeEventHandler ColumnSize;

    protected void OnColumnSize(ListViewColumnSizeEventArgs e)
    {
      if (this.ColumnSize == null)
        return;
      this.ColumnSize((object) this, e);
    }

    protected bool GetColumnSize(int width, int colIndex, ref double percent, ref int colWidth)
    {
      ListViewColumnSizeEventArgs e = new ListViewColumnSizeEventArgs(width, colIndex, percent, colWidth);
      this.OnColumnSize(e);
      percent = e.PercentWidth;
      colWidth = e.ColumnWidth;
      return e.UsePercent;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
      base.OnHandleCreated(e);
      if (this._columnResize)
        return;
      this.RecreateHeaderCapture();
    }

    protected override void SetBoundsCore(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this.IsHandleCreated)
      {
        this._stretchAfter = width > this.Width;
        if (!this._stretchAfter)
          this.StretchColumns(width - this.ClientWindowDifference());
      }
      base.SetBoundsCore(x, y, width, height, specified);
    }

    protected override void OnResize(EventArgs e)
    {
      if (this._stretchAfter && this.IsHandleCreated)
        this.StretchColumns(this.ClientSize.Width);
      base.OnResize(e);
    }

    protected override void WndProc(ref Message m)
    {
      Size clientSize;
      switch (m.Msg)
      {
        case 275:
          if ((int) m.WParam == 13)
          {
            this.HandleScrollingTimer();
            break;
          }
          break;
        case 4123:
        case 4193:
          NativeMethods.LVCOLUMN lparam1 = (NativeMethods.LVCOLUMN) m.GetLParam(typeof (NativeMethods.LVCOLUMN));
          clientSize = this.ClientSize;
          this.StretchColumns(clientSize.Width - lparam1.cx);
          break;
      }
      if (m.Msg == 78)
      {
        NativeMethods.NMHDR lparam2 = (NativeMethods.NMHDR) m.GetLParam(typeof (NativeMethods.NMHDR));
        if (!this._columnResize)
        {
          if (lparam2.code == 4294966990U || lparam2.code == 4294966970U || lparam2.code == 4294966991U || lparam2.code == 4294966971U)
            m.Result = (IntPtr) 1;
          else
            base.WndProc(ref m);
        }
        else
        {
          base.WndProc(ref m);
          switch (lparam2.code)
          {
            case 4294966968:
            case 4294966969:
            case 4294966970:
            case 4294966975:
            case 4294966976:
            case 4294966988:
            case 4294966989:
            case 4294966990:
            case 4294966995:
            case 4294966996:
              if (!this._updating)
              {
                clientSize = this.ClientSize;
                this.StretchColumns(clientSize.Width);
                break;
              }
              break;
            case 4294966985:
            case 4294966986:
              ColumnDragEventArgs e = new ColumnDragEventArgs(((NativeMethods.NMHEADER) m.GetLParam(typeof (NativeMethods.NMHEADER))).iItem);
              if (lparam2.code == 4294966986U)
                this.OnColumnBeginDrag(e);
              else
                this.OnColumnEndDrag(e);
              m.Result = (IntPtr) (e.Cancel ? 1 : 0);
              break;
          }
        }
      }
      else
        base.WndProc(ref m);
      switch (m.Msg)
      {
        case 276:
        case 277:
        case 4103:
        case 4104:
        case 4105:
        case 4173:
          clientSize = this.ClientSize;
          this.StretchColumns(clientSize.Width);
          break;
        case 2024:
          this.RecalcColumnWidths();
          break;
        case 4123:
        case 4124:
        case 4193:
          NativeMethods.PostMessage(this.Handle, 2024, 0, 0);
          break;
        case 4126:
          if (this._updating)
            break;
          this.RecalcColumnWidths();
          break;
      }
    }

    protected override void OnDragEnter(DragEventArgs e)
    {
      base.OnDragEnter(e);
      if (e.Effect == DragDropEffects.None)
        return;
      this.SetInsert(e.X, e.Y, true);
    }

    protected override void OnDragLeave(EventArgs e)
    {
      this.StopDragScrolling();
      this.SetInsert(ListViewEx.NoItem, true);
      base.OnDragLeave(e);
    }

    protected override void OnDragOver(DragEventArgs e)
    {
      this.DoDragScrolling(e.X, e.Y);
      base.OnDragOver(e);
      if (e.Effect == DragDropEffects.None)
        return;
      this.SetInsert(e.X, e.Y, true);
    }

    protected override void OnDragDrop(DragEventArgs e)
    {
      this.StopDragScrolling();
      this.SetInsert(ListViewEx.NoItem, false);
      base.OnDragDrop(e);
    }

    protected void DoDragScrolling(int x, int y)
    {
      if (!this._ScrollOnDrag)
        return;
      Point client = this.PointToClient(new Point(x, y));
      Rectangle viewRectangle = this.ViewRectangle;
      if (client.Y <= viewRectangle.Top + 8)
        this.SetScrollMsg(0);
      else if (client.Y >= viewRectangle.Bottom - 8)
        this.SetScrollMsg(1);
      else
        this.StopDragScrolling();
    }

    protected void SetScrollMsg(int msg)
    {
      this.scrollMsg = msg;
      if (!this.ShouldScroll())
        return;
      this.StartDragScrolling();
      this.HandleScrollingTimer();
    }

    protected void StartDragScrolling() => NativeMethods.SetTimer(this.Handle, 13, 200U, IntPtr.Zero);

    protected void StopDragScrolling() => NativeMethods.KillTimer(this.Handle, 13);

    protected bool IsScrollAtTop()
    {
      int lpMinPos = 0;
      int lpMaxPos = 0;
      return NativeMethods.GetScrollRange(this.Handle, 1, ref lpMinPos, ref lpMaxPos) && NativeMethods.GetScrollPos(this.Handle, 1) == lpMinPos;
    }

    protected bool IsScrollAtBottom()
    {
      int lpMinPos = 0;
      int lpMaxPos = 0;
      return NativeMethods.GetScrollRange(this.Handle, 1, ref lpMinPos, ref lpMaxPos) && NativeMethods.GetScrollPos(this.Handle, 1) == lpMaxPos;
    }

    protected bool ShouldScroll()
    {
      if (this.scrollMsg == 0 && !this.IsScrollAtTop())
        return true;
      return this.scrollMsg == 1 && !this.IsScrollAtBottom();
    }

    protected void HandleScrollingTimer()
    {
      this.DrawInsertAt(this._LastItem);
      NativeMethods.SendMessage(this.Handle, 277, this.scrollMsg, 0);
      this.DrawInsertAt(this._LastItem);
      if (this.ShouldScroll())
        return;
      this.StopDragScrolling();
    }

    protected bool CanInsertAt(ListViewItem item)
    {
      ListViewItemCancelEventArgs e = new ListViewItemCancelEventArgs(item);
      this.OnCanInsert(e);
      return !e.Cancel;
    }

    protected virtual void OnCanInsert(ListViewItemCancelEventArgs e)
    {
      if (this.CanInsert == null)
        return;
      this.CanInsert((object) this, e);
    }

    public event CanInsertEventHandler CanInsert;

    protected void DrawInsertAt(ListViewItem item)
    {
      if (!this._ShowInsertMarker || item == ListViewEx.NoItem)
        return;
      Point point = Point.Empty;
      Point empty = Point.Empty with
      {
        X = this.ClientSize.Width - 2
      };
      point.X = 1;
      Rectangle rectangle;
      if (item == null)
      {
        if (this.Items.Count > 0)
        {
          Rectangle itemRect = this.GetItemRect(this.Items.Count - 1);
          point.Y = itemRect.Bottom;
        }
      }
      else
      {
        rectangle = this.GetItemRect(item.Index);
        point.Y = rectangle.Top;
      }
      empty.Y = point.Y;
      rectangle = this.ViewRectangle;
      if (!rectangle.Contains(point) || !rectangle.Contains(empty))
        return;
      point = this.PointToScreen(point);
      Point screen = this.PointToScreen(empty);
      ControlPaint.DrawReversibleLine(new Point(point.X, point.Y - 2), new Point(point.X + 1, point.Y - 1), SystemColors.Window);
      ControlPaint.DrawReversibleLine(new Point(point.X, point.Y + 1), new Point(point.X + 1, point.Y), SystemColors.Window);
      ControlPaint.DrawReversibleLine(new Point(screen.X, point.Y - 2), new Point(screen.X - 1, point.Y - 1), SystemColors.Window);
      ControlPaint.DrawReversibleLine(new Point(screen.X, point.Y + 1), new Point(screen.X - 1, point.Y), SystemColors.Window);
      ControlPaint.DrawReversibleLine(new Point(point.X + 1, point.Y - 1), new Point(screen.X, point.Y - 1), SystemColors.Window);
      ControlPaint.DrawReversibleLine(new Point(point.X + 1, point.Y), new Point(screen.X, point.Y), SystemColors.Window);
    }

    protected void SetInsert(ListViewItem item, bool setDropTarget)
    {
      if (item == this._LastItem || item != ListViewEx.NoItem && !this.CanInsertAt(item))
        return;
      this.DrawInsertAt(this._LastItem);
      this._LastItem = item;
      if (setDropTarget)
        this._DropTarget = item != ListViewEx.NoItem ? item : (ListViewItem) null;
      this.DrawInsertAt(this._LastItem);
    }

    protected void SetInsert(int x, int y, bool setDropTarget)
    {
      if (this.View != View.Details)
        return;
      Point client = this.PointToClient(new Point(x, y));
      ListViewItem listViewItem = this.GetItemAt(2, client.Y);
      if (listViewItem == null)
      {
        if (client.Y <= 0 && this.Items.Count > 0)
          listViewItem = this.Items[0];
      }
      else
      {
        Rectangle itemRect = this.GetItemRect(listViewItem.Index, ItemBoundsPortion.Entire);
        if (client.Y > itemRect.Top + itemRect.Height / 2)
          listViewItem = listViewItem.Index < this.Items.Count - 1 ? this.Items[listViewItem.Index + 1] : (ListViewItem) null;
      }
      this.SetInsert(listViewItem, setDropTarget);
    }

    protected virtual void OnColumnBeginDrag(ColumnDragEventArgs e)
    {
      if (this.ColumnBeginDrag == null)
        return;
      this.ColumnBeginDrag((object) this, e);
    }

    protected virtual void OnColumnEndDrag(ColumnDragEventArgs e)
    {
      if (this.ColumnEndDrag == null)
        return;
      this.ColumnEndDrag((object) this, e);
    }

    public event ColumnDragEventHandler ColumnBeginDrag;

    public event ColumnDragEventHandler ColumnEndDrag;

    public void StartLabelEdit(ListViewItem item)
    {
      item.EnsureVisible();
      if (!this.Focus())
        return;
      NativeMethods.SendMessage(this.Handle, 4214, item.Index, 0);
    }

    protected class HeaderCapture : NativeWindow
    {
      public HeaderCapture(IntPtr headerWnd) => this.AssignHandle(headerWnd);

      protected override void WndProc(ref Message m)
      {
        if (m.Msg == 32)
          return;
        base.WndProc(ref m);
      }
    }
  }
}
