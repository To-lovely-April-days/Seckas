
// Type: Sagian.Controls.Grid.GridView




using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  public class GridView
  {
    private GridBase _Owner;
    private GridViewWindow _Window;
    private GridView _HorizontalScrollLink;
    private GridView _VerticalScrollLink;
    private bool _ShowVerticalScrollbar = true;
    private bool _ShowHorizontalScrollbar = true;
    private Point _Origin = new Point(0, 0);
    private Point _Offset = new Point(0, 0);
    private Size _Size = new Size(0, 0);
    private GridViewType _ViewType = GridViewType.Cells;
    private Range _ViewableCells = Range.Empty;
    private bool _PerformingInPlaceEdit = false;

    public GridView(GridBase owner) => this._Owner = owner;

    [Browsable(false)]
    public virtual GridBase Owner => this._Owner;

    [Browsable(false)]
    public virtual GridCore Core => this.Owner.Core;

    public GridViewWindow Window => this._Window;

    internal void SetWindow(GridViewWindow window) => this._Window = window;

    [Browsable(false)]
    public GridView HorizontalScrollLink
    {
      get => this._HorizontalScrollLink;
      set
      {
        if (this._HorizontalScrollLink == value)
          return;
        if (this._HorizontalScrollLink != null)
          this._HorizontalScrollLink.OffsetChanged -= new EventHandler(this.LinkedOffsetChanged);
        this._HorizontalScrollLink = value;
        if (this._HorizontalScrollLink == null)
          return;
        this._HorizontalScrollLink.OffsetChanged += new EventHandler(this.LinkedOffsetChanged);
      }
    }

    [Browsable(false)]
    public GridView VerticalScrollLink
    {
      get => this._VerticalScrollLink;
      set
      {
        if (this._VerticalScrollLink == value)
          return;
        if (this._VerticalScrollLink != null)
          this._VerticalScrollLink.OffsetChanged -= new EventHandler(this.LinkedOffsetChanged);
        this._VerticalScrollLink = value;
        if (this._VerticalScrollLink == null)
          return;
        this._VerticalScrollLink.OffsetChanged += new EventHandler(this.LinkedOffsetChanged);
      }
    }

    [DefaultValue(true)]
    public bool ShowVerticalScrollbar
    {
      get => this._ShowVerticalScrollbar;
      set
      {
        if (this._ShowVerticalScrollbar == value)
          return;
        this._ShowVerticalScrollbar = value;
        this.OnShowVerticalScrollbarChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(true)]
    public bool ShowHorizontalScrollbar
    {
      get => this._ShowHorizontalScrollbar;
      set
      {
        if (this._ShowHorizontalScrollbar == value)
          return;
        this._ShowHorizontalScrollbar = value;
        this.OnShowHorizontalScrollbarChanged(EventArgs.Empty);
      }
    }

    [Browsable(false)]
    public int PageWidthInCells => this.LastColumnInView - this.FirstColumnInView + 1;

    [Browsable(false)]
    public int PageHeightInCells => this.LastRowInView - this.FirstRowInView + 1;

    [Browsable(false)]
    public Point Origin
    {
      get => this._Origin;
      set
      {
        if (!(this._Origin != value))
          return;
        this._Origin = value;
      }
    }

    [Browsable(false)]
    public Point Offset
    {
      get => this._Offset;
      set
      {
        if (!(this._Offset != value))
          return;
        this._Offset = value;
        if (this.Window != null)
          this.Window.Invalidate();
        this.OnOffsetChanged(EventArgs.Empty);
      }
    }

    [Browsable(false)]
    public Point UpperLeftCellLocation
    {
      get
      {
        Point point = this.Origin;
        int x1 = point.X;
        point = this.Offset;
        int x2 = point.X;
        int x3 = x1 + x2;
        point = this.Origin;
        int y1 = point.Y;
        point = this.Offset;
        int y2 = point.Y;
        int y3 = y1 + y2;
        return new Point(x3, y3);
      }
    }

    [Browsable(false)]
    public Size Size
    {
      get => this._Size;
      set
      {
        if (!(this._Size != value))
          return;
        this._Size = value;
        this.OnSizeChanged(EventArgs.Empty);
      }
    }

    [Browsable(false)]
    public GridViewType ViewType
    {
      get => this._ViewType;
      set
      {
        if (this._ViewType == value)
          return;
        this._ViewType = value;
      }
    }

    [Browsable(false)]
    public Range ViewableCells
    {
      get => this._ViewableCells;
      set
      {
        if (!(this._ViewableCells != value))
          return;
        this._ViewableCells = value;
      }
    }

    [Browsable(false)]
    public Size CanvasSize => this.Core.Rows.Count == 0 || this.Core.Columns.Count == 0 ? Size.Empty : this.Owner.GetCanvasSize(this.ViewableCells);

    [Browsable(false)]
    public Rectangle AbsoluteWindowBounds => new Rectangle(this.Window.LocationOnGridBase, this.Window.ClientSize);

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool PerformingInPlaceEdit => this._PerformingInPlaceEdit;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Rectangle Bounds => new Rectangle(this.UpperLeftCellLocation, this.Size);

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int FirstRowInView
    {
      get
      {
        int rowIndexAtY = this.Core.Rows.FindRowIndexAtY(this.UpperLeftCellLocation.Y);
        return rowIndexAtY >= 0 ? Math.Min(Math.Max(rowIndexAtY, this.ViewableCells.Row), this.ViewableCells.LastRow) : this.ViewableCells.Row;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int LastRowInView
    {
      get
      {
        int rowIndexAtY = this.Core.Rows.FindRowIndexAtY(this.UpperLeftCellLocation.Y + this.Size.Height);
        return rowIndexAtY >= 0 ? Math.Min(Math.Max(rowIndexAtY, this.ViewableCells.Row), this.ViewableCells.LastRow) : this.ViewableCells.LastRow;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int FirstColumnInView
    {
      get
      {
        int columnIndexAtX = this.Core.Columns.FindColumnIndexAtX(this.UpperLeftCellLocation.X);
        return columnIndexAtX >= 0 ? Math.Min(Math.Max(columnIndexAtX, this.ViewableCells.Column), this.ViewableCells.LastColumn) : this.ViewableCells.Column;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int LastColumnInView
    {
      get
      {
        int columnIndexAtX = this.Core.Columns.FindColumnIndexAtX(this.UpperLeftCellLocation.X + this.Size.Width);
        return columnIndexAtX >= 0 ? Math.Min(Math.Max(columnIndexAtX, this.ViewableCells.Column), this.ViewableCells.LastColumn) : this.ViewableCells.LastColumn;
      }
    }

    public virtual void DrawCells(Graphics graphics, Point viewDrawingOffset)
    {
      int num1 = Math.Max(this.FirstRowInView, 0);
      int num2 = Math.Min(this.LastRowInView, this.Core.RowCount - 1);
      int startColumn = Math.Max(this.FirstColumnInView, 0);
      int endColumn = Math.Min(this.LastColumnInView, this.Core.ColumnCount - 1);
      for (int index = num1; index <= num2; ++index)
      {
        if (this.Core.Rows[index].Visible)
        {
          ICellIterator cellIterator = (ICellIterator) this.Core.Cells.IterateAcrossRow(index, startColumn, endColumn);
          while (cellIterator.MoveNext())
          {
            if (this.Core.Columns[cellIterator.Current.Column].Visible)
              this.DrawCell(graphics, viewDrawingOffset, cellIterator.Current);
          }
        }
      }
      this.Owner.GridRenderer.DrawFocusRectangle(this, graphics, viewDrawingOffset, this.Owner.ContainsInputFocus());
      this.Owner.GridRenderer.DrawResizeLine(this, graphics, viewDrawingOffset);
    }

    protected virtual void DrawCell(Graphics graphics, Point viewDrawingOffset, Cell cell)
    {
      Rectangle rectangle1 = this.RelativeCellBounds(cell);
      Rectangle rectangle2 = new Rectangle(rectangle1.X + viewDrawingOffset.X, rectangle1.Y + viewDrawingOffset.Y, rectangle1.Width, rectangle1.Height);
      if (!graphics.ClipBounds.IntersectsWith((RectangleF) rectangle2))
        return;
      if (cell.Renderer != null)
        cell.Renderer.RenderCell(this, cell, graphics, rectangle2, this.Core.ActiveCell == cell);
      if (this.Core.CellIsSelected(cell) && (cell != this.Core.ActiveCell || this.Owner.GridRenderer.DrawActiveCellAsSelected(this)))
        this.Owner.GridRenderer.DrawSelectionHighlight(this, graphics, viewDrawingOffset, cell);
      this.Owner.GridRenderer.DrawResizeAnchorLine(this, graphics, viewDrawingOffset, cell);
    }

    public int RestrictColumnIndexToColumnsInViewport(int column)
    {
      if (column < this.FirstColumnInView)
        column = this.FirstColumnInView;
      if (column > this.LastColumnInView)
        column = this.LastColumnInView;
      return column;
    }

    public int RestrictRowIndexToRowsInViewport(int row)
    {
      if (row < this.FirstRowInView)
        row = this.FirstRowInView;
      if (row > this.LastRowInView)
        row = this.LastRowInView;
      return row;
    }

    public int RestrictColumnIndex(int column) => Math.Min(Math.Max(column, this.ViewableCells.Column), this.ViewableCells.LastColumn);

    public int RestrictRowIndex(int row) => Math.Min(Math.Max(row, this.ViewableCells.Row), this.ViewableCells.LastRow);

    public Point ConvertPointToWindowCoords(Point p) => new Point(p.X - this.Window.LocationOnGridBase.X, p.Y - this.Window.LocationOnGridBase.Y);

    public void ScrollInView(Cell cell)
    {
      if (!this.ViewableCells.Contains(cell.Row, cell.Column))
        return;
      Rectangle rectangle = this.RelativeCellBounds(cell);
      rectangle.Offset(this.Offset);
      int x = this.Offset.X;
      int y = this.Offset.Y;
      int num1 = rectangle.Right + this.Origin.X;
      Rectangle bounds = this.Bounds;
      int right1 = bounds.Right;
      if (num1 > right1)
      {
        int width1 = rectangle.Width;
        bounds = this.Bounds;
        int width2 = bounds.Width;
        if (width1 > width2)
        {
          x = rectangle.Left;
        }
        else
        {
          int right2 = rectangle.Right;
          bounds = this.Bounds;
          int width3 = bounds.Width;
          x = right2 - width3;
        }
      }
      int num2 = rectangle.Left + this.Origin.X;
      bounds = this.Bounds;
      int left = bounds.Left;
      if (num2 < left)
        x = rectangle.Left;
      int num3 = rectangle.Bottom + this.Origin.Y;
      bounds = this.Bounds;
      int bottom1 = bounds.Bottom;
      if (num3 > bottom1)
      {
        int height1 = rectangle.Height;
        bounds = this.Bounds;
        int height2 = bounds.Height;
        if (height1 > height2)
        {
          y = rectangle.Top;
        }
        else
        {
          int bottom2 = rectangle.Bottom;
          bounds = this.Bounds;
          int height3 = bounds.Height;
          y = bottom2 - height3;
        }
      }
      int num4 = rectangle.Top + this.Origin.Y;
      bounds = this.Bounds;
      int top = bounds.Top;
      if (num4 < top)
        y = rectangle.Top;
      this.Offset = new Point(x, y);
    }

    public void ScrollRowInView(int row)
    {
      int height = this.Core.Rows[row].Height;
      int num1 = this.RelativeYCoordinateOfRow(row);
      int num2 = num1 + height;
      int num3 = num1 + this.Offset.Y;
      int num4 = num2 + this.Offset.Y;
      int y = this.Offset.Y;
      if (num4 + this.Origin.Y > this.Bounds.Bottom)
        y = height <= this.Bounds.Height ? num4 - this.Bounds.Height : num3;
      if (num3 + this.Origin.Y < this.Bounds.Top)
        y = num3;
      this.Offset = new Point(this.Offset.X, y);
    }

    public void ScrollColumnInView(int column)
    {
      int width = this.Core.Columns[column].Width;
      int num1 = this.RelativeXCoordinateOfColumn(column);
      int num2 = num1 + width;
      int num3 = num1 + this.Offset.X;
      int num4 = num2 + this.Offset.X;
      int x = this.Offset.X;
      if (num4 + this.Origin.X > this.Bounds.Right)
        x = width <= this.Bounds.Width ? num4 - this.Bounds.Width : num3;
      if (num3 + this.Origin.X < this.Bounds.Left)
        x = num3;
      this.Offset = new Point(x, this.Offset.Y);
    }

    public void ScrollToTop(int row)
    {
      int val1 = this.Core.Rows[row].YOffset - this.UpperLeftCellLocation.Y + this.Offset.Y;
      int bottomEdgeY = this.Core.Rows[row].BottomEdgeY;
      int y1 = this.UpperLeftCellLocation.Y;
      int y2 = this.Offset.Y;
      this.Offset = new Point(this.Offset.X, Math.Min(Math.Max(val1, 0), this.CanvasSize.Height - this.Bounds.Height));
    }

    public Point OffsetInCell(Cell cell, Point p)
    {
      Point point = this.RelativeUpperLeftOfCell(cell);
      return new Point(p.X - point.X - this.Offset.X, p.Y - point.Y - this.Offset.Y);
    }

    public bool RowIsInView(int rowIndex) => this.Owner.Rows[rowIndex].YOffset + this.Owner.Rows[rowIndex].Height >= this.UpperLeftCellLocation.Y && this.Owner.Rows[rowIndex].YOffset < this.UpperLeftCellLocation.Y + this.Size.Height;

    public bool ColumnIsInView(int columnIndex) => this.Owner.Columns[columnIndex].XOffset + this.Owner.Columns[columnIndex].Width >= this.UpperLeftCellLocation.X && this.Owner.Columns[columnIndex].XOffset < this.UpperLeftCellLocation.X + this.Size.Width;

    protected bool CanStartInPlaceEdit()
    {
      CancelEventArgs args = new CancelEventArgs();
      this.OnInPlaceEditStarting(args);
      return !args.Cancel;
    }

    public virtual Point RelativizePointToView(Point p)
    {
      Point point = new Point(p.X - this.Window.LocationOnGridBase.X, p.Y - this.Window.LocationOnGridBase.Y);
      return new Point(point.X + this.Offset.X, point.Y + this.Offset.Y);
    }

    public int GetRowIndexFromY(int y) => this.Core.Rows.FindRowIndexAtY(y);

    public int GetColumnIndexFromX(int x) => this.Core.Columns.FindColumnIndexAtX(x);

    public virtual GridHitTestResults HitTest(Point p, int tolerance)
    {
      p = new Point(p.X + this.Origin.X, p.Y + this.Origin.Y);
      if (!this.Bounds.Contains(p))
        return GridHitTestResults.Nowhere;
      int rowIndexFromY = this.GetRowIndexFromY(p.Y);
      int columnIndexFromX = this.GetColumnIndexFromX(p.X);
      if (columnIndexFromX == -1 || rowIndexFromY == -1)
        return GridHitTestResults.Nowhere;
      if (tolerance == 0)
        return new GridHitTestResults(GridHitTestType.Cell, this.Owner.Core.GetCell(rowIndexFromY, columnIndexFromX));
      GridRowInfo row = this.Core.Rows[rowIndexFromY];
      GridColumnInfo column = this.Core.Columns[columnIndexFromX];
      if (p.X - column.XOffset <= tolerance && p.X - column.XOffset >= 0)
        return new GridHitTestResults(GridHitTestType.BetweenCellsHorizontal, this.Owner.Core.GetCellWithBounds(rowIndexFromY, columnIndexFromX - 1), this.Owner.Core.GetCellWithBounds(rowIndexFromY, columnIndexFromX));
      if (column.XOffset - p.X <= tolerance && column.XOffset - p.X >= 0)
        return new GridHitTestResults(GridHitTestType.BetweenCellsHorizontal, this.Owner.Core.GetCellWithBounds(rowIndexFromY, columnIndexFromX), this.Owner.Core.GetCellWithBounds(rowIndexFromY, columnIndexFromX + 1));
      if (p.Y - row.YOffset <= tolerance && p.Y - row.YOffset >= 0)
        return new GridHitTestResults(GridHitTestType.BetweenCellsVertical, this.Owner.Core.GetCellWithBounds(rowIndexFromY - 1, columnIndexFromX), this.Owner.Core.GetCellWithBounds(rowIndexFromY, columnIndexFromX));
      return row.YOffset - p.Y <= tolerance && row.YOffset - p.Y >= 0 ? new GridHitTestResults(GridHitTestType.BetweenCellsVertical, this.Owner.Core.GetCellWithBounds(rowIndexFromY, columnIndexFromX), this.Owner.Core.GetCellWithBounds(rowIndexFromY + 1, columnIndexFromX)) : new GridHitTestResults(GridHitTestType.Cell, this.Owner.Core.GetCell(rowIndexFromY, columnIndexFromX));
    }

    public Point AbsoluteUpperLeftOfCell(Cell cell) => new Point(this.Core.Columns[cell.Column].XOffset, this.Core.Rows[cell.Row].YOffset);

    public int AbsoluteXCoordinateOfColumn(int column) => this.Core.Columns[column].XOffset;

    public int AbsoluteYCoordinateOfRow(int row) => this.Core.Rows[row].YOffset;

    public Point RelativeUpperLeftOfCell(Cell cell)
    {
      Point point = this.AbsoluteUpperLeftOfCell(cell);
      return new Point(point.X - this.UpperLeftCellLocation.X, point.Y - this.UpperLeftCellLocation.Y);
    }

    public int RelativeXCoordinateOfColumn(int column) => this.AbsoluteXCoordinateOfColumn(column) - this.UpperLeftCellLocation.X;

    public int RelativeYCoordinateOfRow(int row) => this.AbsoluteYCoordinateOfRow(row) - this.UpperLeftCellLocation.Y;

    public Rectangle RelativeBounds(Range range)
    {
      Rectangle rectangle = this.RelativeCellBounds(this.Core.Cells[range.Row, range.Column]);
      int index1 = Math.Max(0, range.LastColumn);
      int index2 = Math.Max(0, range.LastRow);
      int val1_1 = this.Owner.Columns[index1].RightEdgeX - this.Owner.Columns[range.Column].XOffset;
      int val1_2 = this.Owner.Rows[index2].BottomEdgeY - this.Owner.Rows[range.Row].YOffset;
      int width = Math.Max(val1_1, rectangle.Width);
      int height = Math.Max(val1_2, rectangle.Height);
      return new Rectangle(rectangle.X, rectangle.Y, width, height);
    }

    public Rectangle RelativeCellBounds(Cell cell)
    {
      Point point = this.RelativeUpperLeftOfCell(cell);
      int width = 0;
      int height = 0;
      for (int index = 0; index < cell.RowSpan; ++index)
        height += this.Owner.Rows[cell.Row + index].Height;
      for (int index = 0; index < cell.ColumnSpan; ++index)
        width += this.Owner.Columns[cell.Column + index].Width;
      return new Rectangle(point.X, point.Y, width, height);
    }

    public bool CellIsVisible(Cell cell)
    {
      Point point = this.AbsoluteUpperLeftOfCell(cell);
      int width = this.Core.Columns[cell.Column].Width;
      int height = this.Core.Rows[cell.Row].Height;
      return new Rectangle(point.X, point.Y, width, height).IntersectsWith(this.Bounds);
    }

    public Size CellSize(Cell cell)
    {
      int width = 0;
      int height = 0;
      for (int index = 0; index < cell.RowSpan; ++index)
        height += this.Owner.Rows[cell.Row + index].Height;
      for (int index = 0; index < cell.ColumnSpan; ++index)
        width += this.Owner.Columns[cell.Column + index].Width;
      return new Size(width, height);
    }

    public bool StartInPlaceEdit(string initialText, IEditInPlaceInfo info)
    {
      if (info == null)
        info = (IEditInPlaceInfo) EditInPlaceInfo.Default;
      if (this.PerformingInPlaceEdit)
        this.EndInPlaceEdit(true);
      if (this.Core.ActiveCell == (Cell) null)
        throw new InvalidOperationException("An in-place edit operation cannot be started when there is no active cell");
      this.Owner.ActiveView = this;
      if (this.Owner.ActiveView != this || this.Core.ActiveCell.Renderer == null || !this.Core.ActiveCell.Enabled || !this.Core.ActiveCell.Renderer.AllowInPlaceEdit(this.Core.ActiveCell) || !this.CanStartInPlaceEdit())
        return false;
      this._PerformingInPlaceEdit = true;
      if (initialText == null)
        this.Core.ActiveCell.Renderer.OnBeginInPlaceEdit(this.Core.ActiveCell, info);
      else
        this.Core.ActiveCell.Renderer.OnBeginInPlaceEdit(this.Core.ActiveCell, initialText, info);
      this.Owner.InvalidateCell(this.Core.ActiveCell);
      this.OnInPlaceEditStarted(EventArgs.Empty);
      return true;
    }

    public void EndInPlaceEdit(bool acceptChanges)
    {
      if (!this.PerformingInPlaceEdit)
        return;
      this._PerformingInPlaceEdit = false;
      this.Core.ActiveCell.Renderer.OnEndInPlaceEdit(this.Core.ActiveCell, acceptChanges);
      this.Owner.InvalidateCell(this.Core.ActiveCell);
      this.OnInPlaceEditFinished(new InPlaceEditFinishedEventArgs(acceptChanges));
    }

    public event CancelEventHandler InPlaceEditStarting;

    public event EventHandler InPlaceEditStarted;

    public event InPlaceEditFinishedEventHandler InPlaceEditFinished;

    public event EventHandler SizeChanged;

    public event EventHandler OffsetChanged;

    public event EventHandler ShowVerticalScrollbarChanged;

    public event EventHandler ShowHorizontalScrollbarChanged;

    protected virtual void OnInPlaceEditStarting(CancelEventArgs args)
    {
      if (this.InPlaceEditStarting == null)
        return;
      this.InPlaceEditStarting((object) this, args);
    }

    protected virtual void OnInPlaceEditStarted(EventArgs args)
    {
      if (this.InPlaceEditStarted == null)
        return;
      this.InPlaceEditStarted((object) this, args);
    }

    protected virtual void OnInPlaceEditFinished(InPlaceEditFinishedEventArgs args)
    {
      if (this.InPlaceEditFinished == null)
        return;
      this.InPlaceEditFinished((object) this, args);
    }

    protected virtual void OnSizeChanged(EventArgs e)
    {
      if (this.SizeChanged == null)
        return;
      this.SizeChanged((object) this, e);
    }

    protected virtual void OnOffsetChanged(EventArgs e)
    {
      if (this.OffsetChanged == null)
        return;
      this.OffsetChanged((object) this, e);
    }

    protected virtual void OnShowVerticalScrollbarChanged(EventArgs e)
    {
      if (this.ShowVerticalScrollbarChanged == null)
        return;
      this.ShowVerticalScrollbarChanged((object) this, e);
    }

    protected virtual void OnShowHorizontalScrollbarChanged(EventArgs e)
    {
      if (this.ShowHorizontalScrollbarChanged == null)
        return;
      this.ShowHorizontalScrollbarChanged((object) this, e);
    }

    private void LinkedOffsetChanged(object sender, EventArgs e)
    {
      int x = this.Offset.X;
      int y = this.Offset.Y;
      if (this.HorizontalScrollLink != null)
        x = this.HorizontalScrollLink.Offset.X;
      if (this.VerticalScrollLink != null)
        y = this.VerticalScrollLink.Offset.Y;
      this.Offset = new Point(x, y);
    }
  }
}
