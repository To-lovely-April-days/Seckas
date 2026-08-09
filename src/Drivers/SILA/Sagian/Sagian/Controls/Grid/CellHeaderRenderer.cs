
// Type: Sagian.Controls.Grid.CellHeaderRenderer




using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellHeaderRenderer : CellRenderer
  {
    private HeaderType _HeaderType = HeaderType.Table;
    private int _ColumnResizeCursorSensitivity = 5;
    private int _RowResizeCursorSensitivity = 3;
    private bool _AmResizing = false;
    private Point _ResizeDownAt = Point.Empty;
    private Cell _ResizingCell = (Cell) null;

    public static CellHeaderRenderer TableHeader => new CellHeaderRenderer(HeaderType.Table);

    public static CellHeaderRenderer RowHeader => new CellHeaderRenderer(HeaderType.Row);

    public static CellHeaderRenderer ColumnHeader => new CellHeaderRenderer(HeaderType.Column);

    public static CellHeaderRenderer Default => CellHeaderRenderer.TableHeader;

    public CellHeaderRenderer(HeaderType type) => this._HeaderType = type;

    [DefaultValue(HeaderType.Table)]
    public HeaderType HeaderType
    {
      get => this._HeaderType;
      set
      {
        if (this._HeaderType == value)
          return;
        this._HeaderType = value;
        this.ContentsChanged();
      }
    }

    [DefaultValue(5)]
    public int ColumnResizeCursorSensitivity
    {
      get => this._ColumnResizeCursorSensitivity;
      set => this._ColumnResizeCursorSensitivity = value;
    }

    [DefaultValue(3)]
    public int RowResizeCursorSensitivity
    {
      get => this._RowResizeCursorSensitivity;
      set => this._RowResizeCursorSensitivity = value;
    }

    public Cell ResizingCell => this._ResizingCell;

    public override bool OnCellMouseDown(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
      this._AmResizing = false;
      if (button == MouseButtons.Left && this.CanResize(cell) && this.PointIsOnEdge(cell, p))
      {
        this._AmResizing = true;
        this._ResizeDownAt = p;
      }
      if (!this._AmResizing && (button & this.Owner.InputHandler.MouseButtonsThatChangeActiveCell) != MouseButtons.None)
      {
        if (this.HeaderType == HeaderType.Table && (this.Core.SelectionStyle & SelectionStyle.WholeGrid) != SelectionStyle.None)
        {
          this.Owner.BeginUpdate();
          try
          {
            this.Core.WholeGridSelected = true;
          }
          finally
          {
            this.Owner.EndUpdate(true);
          }
        }
        else if (this.HeaderType == HeaderType.Row && (this.Core.SelectionStyle & SelectionStyle.Rows) != SelectionStyle.None)
        {
          if (GridInputHandler.ShiftKeyPressed(modifierKeys) && this.Core.RowSelectionAnchor != null && this.Core.MultiSelectRows)
          {
            this.SelectRowsBetween(this.Core.RowSelectionAnchor.Index, cell.Row);
            this.Core.ColumnSelectionAnchor = (GridColumnInfo) null;
          }
          else
          {
            this.Core.WholeGridSelected = false;
            this.Core.DeselectAllColumns();
            this.Core.DeselectAllRows();
            this.Core.Selection = this.Core.GetRangeForRow(cell.Row);
            this.Core.Rows[cell.Row].Selected = true;
            this.Core.ActiveCell = (Cell) null;
            this.Core.CellSelectionAnchor = (Cell) null;
            this.Core.RowSelectionAnchor = this.Core.Rows[cell.Row];
            this.Core.ColumnSelectionAnchor = (GridColumnInfo) null;
          }
        }
        else if (this.HeaderType == HeaderType.Column && (this.Core.SelectionStyle & SelectionStyle.Columns) != SelectionStyle.None)
        {
          if (GridInputHandler.ShiftKeyPressed(modifierKeys) && this.Core.ColumnSelectionAnchor != null && this.Core.MultiSelectColumns)
          {
            this.SelectColumnsBetween(this.Core.ColumnSelectionAnchor.Index, cell.Column);
            this.Core.RowSelectionAnchor = (GridRowInfo) null;
          }
          else
          {
            this.Core.WholeGridSelected = false;
            this.Core.DeselectAllColumns();
            this.Core.DeselectAllRows();
            this.Core.Selection = this.Core.GetRangeForColumn(cell.Column);
            this.Core.Columns[cell.Column].Selected = true;
            this.Core.ActiveCell = (Cell) null;
            this.Core.CellSelectionAnchor = (Cell) null;
            this.Core.ColumnSelectionAnchor = this.Core.Columns[cell.Column];
            this.Core.RowSelectionAnchor = (GridRowInfo) null;
          }
        }
      }
      base.OnCellMouseDown(cell, p, button, modifierKeys);
      return true;
    }

    public override void OnCellDoubleClick(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
      base.OnCellDoubleClick(cell, p, button, modifierKeys);
      if (button != MouseButtons.Left || !this.CanResize(cell) || !this.PointIsOnEdge(cell, p))
        return;
      if (this.HeaderType == HeaderType.Column && this.Core.CanAutoResizeColumns)
      {
        this.Owner.BeginUpdate();
        this.Core.Columns.BeginUpdate();
        try
        {
          this.Core.Columns[cell.Column].Width = this.Core.CalculateOptimalColumnWidth(cell.Column);
          if (!this.Core.Columns[cell.Column].Selected)
            return;
          for (int index = 0; index < this.Core.ColumnCount; ++index)
          {
            if (this.Core.Columns[index].Selected && index != cell.Column && this.Core.Columns[index].Resizable)
              this.Core.Columns[index].Width = this.Core.CalculateOptimalColumnWidth(index);
          }
        }
        finally
        {
          this.Owner.EndUpdate(true);
          this.Core.Columns.EndUpdate();
        }
      }
      else
      {
        if (this.HeaderType != HeaderType.Row || !this.Core.CanAutoResizeRows)
          return;
        this.Owner.BeginUpdate();
        this.Core.Rows.BeginUpdate();
        try
        {
          this.Core.Rows[cell.Row].Height = this.Core.CalculateOptimalRowHeight(cell.Row);
          if (!this.Core.Rows[cell.Row].Selected)
            return;
          for (int index = 0; index < this.Core.RowCount; ++index)
          {
            if (this.Core.Rows[index].Selected && index != cell.Row && this.Core.Rows[index].Resizable)
              this.Core.Rows[index].Height = this.Core.CalculateOptimalRowHeight(index);
          }
        }
        finally
        {
          this.Owner.EndUpdate(true);
          this.Core.Rows.EndUpdate();
        }
      }
    }

    public override void OnCellMouseMove(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys,
      bool capturedMouseFocus)
    {
      bool flag = false;
      if (cell != (Cell) null && button == MouseButtons.None && this._ResizingCell == (Cell) null && this.PointIsOnEdge(cell, p) && this.CanResize(cell))
      {
        this.Owner.SetCursor(this.GetResizeCursor(cell));
        flag = true;
      }
      if (!flag && this._ResizingCell == (Cell) null)
        this.Owner.RestoreCursor();
      if (cell != (Cell) null && button == MouseButtons.Left && this._ResizingCell == (Cell) null && this.CanResize(cell) && this._AmResizing)
      {
        if (this.HeaderType == HeaderType.Column && Math.Abs(this._ResizeDownAt.X - p.X) > 3)
          this._ResizingCell = cell;
        if (this.HeaderType == HeaderType.Row && Math.Abs(this._ResizeDownAt.Y - p.Y) > 3)
          this._ResizingCell = cell;
      }
      if (this._ResizingCell != (Cell) null)
      {
        this.Owner.SetCursor(this.GetResizeCursor(this._ResizingCell));
        this.Owner.GridRenderer.ResizingCell = this._ResizingCell;
        this.Owner.GridRenderer.ResizingOffset = this.GetResizingOffset(p);
        this.Owner.GridRenderer.ResizeType = this.HeaderType == HeaderType.Column ? GridResizeType.Column : GridResizeType.Row;
      }
      if (!this._AmResizing && cell != (Cell) null && capturedMouseFocus && (button & this.Owner.InputHandler.MouseButtonsThatChangeActiveCell) != MouseButtons.None)
      {
        Point point1 = this.Owner.ActiveView.RelativeUpperLeftOfCell(cell);
        Point point2;
        ref Point local = ref point2;
        int num1 = point1.X + p.X;
        Point point3 = this.Owner.ActiveView.Offset;
        int x1 = point3.X;
        int x2 = num1 + x1;
        int num2 = point1.Y + p.Y;
        point3 = this.Owner.ActiveView.Offset;
        int y1 = point3.Y;
        int y2 = num2 + y1;
        local = new Point(x2, y2);
        if (this.HeaderType != HeaderType.Table || (this.Core.SelectionStyle & SelectionStyle.WholeGrid) == SelectionStyle.None)
        {
          if (this.HeaderType == HeaderType.Row && (this.Core.SelectionStyle & SelectionStyle.Rows) != SelectionStyle.None && this.Core.MultiSelectRows)
          {
            if (this.Core.RowSelectionAnchor != null)
            {
              GridView activeView = this.Owner.ActiveView;
              int y3 = point2.Y;
              point3 = this.Owner.ActiveView.Origin;
              int y4 = point3.Y;
              int y5 = y3 + y4;
              int row = activeView.GetRowIndexFromY(y5);
              if (row == -1)
                row = point2.Y >= 0 ? this.Owner.ActiveView.LastRowInView : 0;
              int num3 = this.Owner.ActiveView.RestrictRowIndex(row);
              if (num3 >= 0 && num3 < this.Core.Rows.Count && !CellHeaderRenderer.Equal(this.GetCurrentSelectedRows(), this.GetRowIndecesToSelectBetween(this.Core.RowSelectionAnchor.Index, num3)))
              {
                this.SelectRowsBetween(this.Core.RowSelectionAnchor.Index, num3);
                this.Core.ColumnSelectionAnchor = (GridColumnInfo) null;
                this.Owner.ScrollRowInView(num3);
              }
            }
          }
          else if (this.HeaderType == HeaderType.Column && (this.Core.SelectionStyle & SelectionStyle.Columns) != SelectionStyle.None && this.Core.MultiSelectColumns && this.Core.ColumnSelectionAnchor != null)
          {
            GridView activeView = this.Owner.ActiveView;
            int x3 = point2.X;
            point3 = this.Owner.ActiveView.Origin;
            int x4 = point3.X;
            int x5 = x3 + x4;
            int column = activeView.GetColumnIndexFromX(x5);
            if (column == -1)
              column = point2.X >= 0 ? this.Owner.ActiveView.LastColumnInView : 0;
            int num4 = this.Owner.ActiveView.RestrictColumnIndex(column);
            if (num4 >= 0 && num4 < this.Core.Columns.Count && !CellHeaderRenderer.Equal(this.GetCurrentSelectedColumns(), this.GetColumnIndecesToSelectBetween(this.Core.ColumnSelectionAnchor.Index, num4)))
            {
              this.SelectColumnsBetween(this.Core.ColumnSelectionAnchor.Index, num4);
              this.Core.RowSelectionAnchor = (GridRowInfo) null;
              this.Owner.ScrollColumnInView(num4);
            }
          }
        }
      }
      base.OnCellMouseMove(cell, p, button, modifierKeys, capturedMouseFocus);
    }

    protected int GetResizingOffset(Point p) => this.HeaderType == HeaderType.Column ? Math.Min(Math.Max(p.X, this.Core.Columns[this._ResizingCell.Column].MinWidth), this.Core.Columns[this._ResizingCell.Column].MaxWidth) : Math.Min(Math.Max(p.Y, this.Core.Rows[this._ResizingCell.Row].MinHeight), this.Core.Rows[this._ResizingCell.Row].MaxHeight);

    protected Cursor GetResizeCursor(Cell cell)
    {
      if (this.HeaderType == HeaderType.Row)
        return Cursors.HSplit;
      return this.HeaderType == HeaderType.Column ? Cursors.VSplit : Cursors.Default;
    }

    protected bool CanResize(Cell cell) => this.HeaderType == HeaderType.Column ? this.Core.CanResizeColumns && this.Core.Columns[cell.Column].Resizable : this.HeaderType == HeaderType.Row && this.Core.CanResizeRows && this.Core.Rows[cell.Row].Resizable;

    protected bool PointIsOnEdge(Cell cell, Point p)
    {
      Rectangle rectangle = this.Owner.ActiveView.RelativeCellBounds(cell);
      if (this.HeaderType == HeaderType.Column)
      {
        if (p.X >= rectangle.Width - this.ColumnResizeCursorSensitivity)
          return true;
      }
      else if (this.HeaderType == HeaderType.Row && p.Y >= rectangle.Height - this.RowResizeCursorSensitivity && this.Core.Rows[cell.Row].Resizable)
        return true;
      return false;
    }

    private ArrayList GetRowIndecesToSelectBetween(int row1, int row2)
    {
      ArrayList indecesToSelectBetween = new ArrayList();
      int num1 = Math.Min(row1, row2);
      int num2 = Math.Max(row1, row2);
      for (int index = num1; index <= num2; ++index)
      {
        if (this.Core.Rows[index].Selectable)
          indecesToSelectBetween.Add((object) index);
      }
      return indecesToSelectBetween;
    }

    private ArrayList GetColumnIndecesToSelectBetween(int col1, int col2)
    {
      ArrayList indecesToSelectBetween = new ArrayList();
      int num1 = Math.Min(col1, col2);
      int num2 = Math.Max(col1, col2);
      for (int index = num1; index <= num2; ++index)
      {
        if (this.Core.Columns[index].Selectable)
          indecesToSelectBetween.Add((object) index);
      }
      return indecesToSelectBetween;
    }

    private ArrayList GetCurrentSelectedRows() => new ArrayList((ICollection) this.Core.SelectedRows);

    private ArrayList GetCurrentSelectedColumns() => new ArrayList((ICollection) this.Core.SelectedColumns);

    private static bool Equal(ArrayList a1, ArrayList a2)
    {
      if (a1.Count != a2.Count)
        return false;
      for (int index = 0; index < a1.Count; ++index)
      {
        if (!a1[index].Equals(a2[index]))
          return false;
      }
      return true;
    }

    private void SelectRowsBetween(int row1, int row2)
    {
      this.Core.DeselectAllRows();
      int row = Math.Min(row1, row2);
      int num = Math.Max(row1, row2);
      for (int index = row; index <= num; ++index)
      {
        if (this.Core.Rows[index].Selectable)
          this.Core.Rows[index].Selected = true;
      }
      this.Core.Selection = new Range(row, 0, num - row + 1, this.Core.ColumnCount);
    }

    private void SelectColumnsBetween(int col1, int col2)
    {
      this.Core.DeselectAllColumns();
      int column = Math.Min(col1, col2);
      int num = Math.Max(col1, col2);
      for (int index = column; index <= num; ++index)
      {
        if (this.Core.Columns[index].Selectable)
          this.Core.Columns[index].Selected = true;
      }
      this.Core.Selection = new Range(0, column, this.Core.RowCount, num - column + 1);
    }

    public override void OnCellMouseUp(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
      base.OnCellMouseUp(cell, p, button, modifierKeys);
      this._AmResizing = false;
      this.Owner.RestoreCursor();
      this.Owner.GridRenderer.ResizeType = GridResizeType.None;
      if (this._ResizingCell != (Cell) null)
      {
        Point point = p;
        if (this.HeaderType == HeaderType.Column)
        {
          this.Core.Columns.BeginUpdate();
          try
          {
            GridColumnInfo column1 = this.Core.Columns[this._ResizingCell.Column];
            column1.Width = CellHeaderRenderer.Bound(point.X, column1.MinWidth, column1.MaxWidth);
            if (column1.Selected)
            {
              foreach (GridColumnInfo column2 in (CollectionBase) this.Core.Columns)
              {
                if (column2.Selected && column2.Resizable)
                  column2.Width = CellHeaderRenderer.Bound(point.X, column2.MinWidth, column2.MaxWidth);
              }
            }
          }
          finally
          {
            this.Core.Columns.EndUpdate();
          }
        }
        else if (this.HeaderType == HeaderType.Row)
        {
          this.Core.Rows.BeginUpdate();
          try
          {
            GridRowInfo row1 = this.Core.Rows[this._ResizingCell.Row];
            row1.Height = CellHeaderRenderer.Bound(point.Y, row1.MinHeight, row1.MaxHeight);
            if (row1.Selected)
            {
              foreach (GridRowInfo row2 in (CollectionBase) this.Core.Rows)
              {
                if (row2.Selected && row2.Resizable)
                  row2.Height = CellHeaderRenderer.Bound(point.Y, row2.MinHeight, row2.MaxHeight);
              }
            }
          }
          finally
          {
            this.Core.Rows.EndUpdate();
          }
        }
      }
      this._ResizingCell = (Cell) null;
    }

    private static int Bound(int x, int min, int max) => Math.Min(Math.Max(x, min), max);

    public override void OnCellMouseEnter(Cell cell, Point p) => base.OnCellMouseEnter(cell, p);

    public override void OnCellMouseLeave(Cell cell)
    {
      base.OnCellMouseLeave(cell);
      this.Owner.RestoreCursor();
    }

    public override bool AllowInPlaceEdit(Cell cell) => false;

    public override bool CellAcceptsFocus(Cell cell, FocusChangeReason reason) => false;

    public override bool CellAcceptsSelectionAnchor(Cell cell) => false;

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }
  }
}
