
// Type: Sagian.Controls.Grid.CellMatrix




using Sagian.Collections;
using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  public class CellMatrix
  {
    private CellMatrix.CellLinkHeader Rows;
    private CellMatrix.CellLinkHeader Columns;
    private CellCreator Creator;
    private GridCore Owner;
    private CellSpanTable SpanTable;
    private int _RowCount;
    private int _ColumnCount;

    public CellMatrix(GridCore owner, CellCreator creator)
    {
      this.Owner = owner;
      this.SpanTable = new CellSpanTable(owner);
      this.Rows = new CellMatrix.CellLinkHeader(CellMatrix.CellLinkHeader.LinkType.Rows, this);
      this.Columns = new CellMatrix.CellLinkHeader(CellMatrix.CellLinkHeader.LinkType.Columns, this);
      this.Creator = creator;
    }

    public int RowCount
    {
      get => this._RowCount;
      set
      {
        if (this._RowCount == value)
          return;
        this.ChangeSize(value, this._ColumnCount);
      }
    }

    public int ColumnCount
    {
      get => this._ColumnCount;
      set
      {
        if (this._ColumnCount == value)
          return;
        this.ChangeSize(this._RowCount, value);
      }
    }

    public GridSize Size
    {
      get => new GridSize(this.RowCount, this.ColumnCount);
      set
      {
        if (value.Rows == this.RowCount && value.Columns == this.ColumnCount)
          return;
        this.ChangeSize(value.Rows, value.Columns);
      }
    }

    public Cell this[int row, int column]
    {
      get
      {
        this.ValidateCoordinates(row, column);
        return this.SpanTable.Parent(this.Owner.CreateCellWrapper(row, column));
      }
    }

    public Cell this[CellCoordinates coords] => this[coords.Row, coords.Column];

    public Cell Parent(Cell cell) => this.SpanTable.Parent(cell);

    public CellCollection Children(Cell cell) => this.SpanTable.Children(cell);

    public IEnumerable GetSubsumedCells() => this.SpanTable.GetSubsumedCells();

    public IEnumerable GetParentCells() => this.SpanTable.GetParentCells();

    public GridRowIterator IterateAcrossRow(
      int rowIndex,
      int startColumn,
      int endColumn)
    {
      return new GridRowIterator(this.Owner, this.Rows[rowIndex].List, rowIndex, Math.Max(startColumn, 0), Math.Min(endColumn, this.ColumnCount - 1));
    }

    public GridColumnIterator IterateAcrossColumn(
      int columnIndex,
      int startRow,
      int endRow)
    {
      return new GridColumnIterator(this.Owner, this.Columns[columnIndex].List, columnIndex, Math.Max(startRow, 0), Math.Max(endRow, this.ColumnCount - 1));
    }

    public void UnspanCell(int row, int column)
    {
      Cell ifExists1 = this.GetIfExists(row, column, false);
      if (!(ifExists1 != (Cell) null))
        return;
      if (ifExists1.ParentCell != (Cell) null)
      {
        this.UnspanCell(ifExists1.ParentCell.Row, ifExists1.ParentCell.Column);
      }
      else
      {
        if (ifExists1.RowSpan <= 1 && ifExists1.ColumnSpan <= 1)
          return;
        int rowSpan = ifExists1.RowSpan;
        int columnSpan = ifExists1.ColumnSpan;
        for (int index1 = 0; index1 < rowSpan; ++index1)
        {
          for (int index2 = 0; index2 < columnSpan; ++index2)
          {
            Cell ifExists2 = this.GetIfExists(ifExists1.Row + index1, ifExists1.Column + index2, false);
            if (ifExists2 != (Cell) null)
            {
              ifExists2.Internals.ResetSpan();
              this.SpanTable.Remove(ifExists2);
            }
          }
        }
      }
    }

    public void Subsume(Cell parent, Cell child) => this.SpanTable.Subsume(parent, child);

    public void ResetRow(int row)
    {
      for (int column = 0; column < this.ColumnCount; ++column)
        this.ResetCell(row, column);
    }

    public void ResetColumn(int col)
    {
      for (int row = 0; row < this.RowCount; ++row)
        this.ResetCell(row, col);
    }

    public void ResetCell(int row, int column)
    {
      if (this.RowCount <= row || this.ColumnCount <= column)
        return;
      this.Rows[row].RemoveCell(column);
      this.Columns[column].RemoveCell(row);
    }

    public Cell GetIfExists(int row, int column, bool lookupParentCell)
    {
      CellInternals cellInternals = this.GetCellInternals(row, column, lookupParentCell);
      return cellInternals == null ? (Cell) null : this.Owner.CreateCellWrapper(cellInternals);
    }

    public CellInternals GetCellInternals(int row, int column, bool lookupParentCell)
    {
      CellInternals cellInternals = row >= column ? this.Columns[column].Find(row) : this.Rows[row].Find(column);
      return cellInternals != null && cellInternals.ParentCell != null && lookupParentCell ? cellInternals.ParentCell : cellInternals;
    }

    public CellInternals GetOrCreateCellInternals(
      int row,
      int column,
      bool lookupParentCell)
    {
      return this.GetCellInternals(row, column, lookupParentCell) ?? this.InsertCell(row, column);
    }

    public Cell GetCellWithBounds(int row, int column)
    {
      if (row < 0 || column < 0)
        return (Cell) null;
      return row >= this.RowCount || column >= this.ColumnCount ? (Cell) null : this[row, column];
    }

    protected void UnspanAllCellsInRow(int rowIndex)
    {
      GridRowIterator gridRowIterator = this.IterateAcrossRow(rowIndex, 0, this.ColumnCount);
      while (gridRowIterator.JumpToNextRealCell())
        this.UnspanCell(gridRowIterator.Current.Row, gridRowIterator.Current.Column);
    }

    protected void UnspanAllCellsInColumn(int columnIndex)
    {
      GridColumnIterator gridColumnIterator = this.IterateAcrossColumn(columnIndex, 0, this.RowCount);
      while (gridColumnIterator.JumpToNextRealCell())
        this.UnspanCell(gridColumnIterator.Current.Row, gridColumnIterator.Current.Column);
    }

    protected void RemoveRowDataInternal(int rowIndex, bool updateDependentRows)
    {
      for (int index = 0; index < this.ColumnCount; ++index)
      {
        this.Columns[index].RemoveCell(rowIndex);
        if (updateDependentRows)
        {
          GridColumnIterator gridColumnIterator = this.IterateAcrossColumn(index, rowIndex, this.RowCount);
          while (gridColumnIterator.JumpToNextRealCell())
          {
            int num = gridColumnIterator.Current.Row - 1;
            gridColumnIterator.ChangeCurrentKey(num);
            gridColumnIterator.Current.Internals.ChangeCoordinates(num, gridColumnIterator.Current.Column);
          }
        }
      }
    }

    protected void RemoveColumnDataInternal(int columnIndex, bool updateDependentRows)
    {
      for (int index = 0; index < this.RowCount; ++index)
      {
        this.Rows[index].RemoveCell(columnIndex);
        if (updateDependentRows)
        {
          GridRowIterator gridRowIterator = this.IterateAcrossRow(index, columnIndex, this.ColumnCount);
          while (gridRowIterator.JumpToNextRealCell())
          {
            gridRowIterator.ChangeCurrentKey(gridRowIterator.Current.Column - 1);
            gridRowIterator.Current.Internals.ChangeCoordinates(gridRowIterator.Current.Row, gridRowIterator.Current.Column - 1);
          }
        }
      }
    }

    internal void RemoveRow(int rowIndex)
    {
      this.UnspanAllCellsInRow(rowIndex);
      this.Rows.RemoveAt(rowIndex);
      this.RemoveRowDataInternal(rowIndex, true);
      this._RowCount = this.RowCount - 1;
      this.OnSizeChanged(new GridSizeChangedEventArgs(this.RowCount, this.ColumnCount));
    }

    internal void RemoveColumn(int columnIndex)
    {
      this.UnspanAllCellsInColumn(columnIndex);
      this.Columns.RemoveAt(columnIndex);
      this.RemoveColumnDataInternal(columnIndex, true);
      this._ColumnCount = this.ColumnCount - 1;
      this.OnSizeChanged(new GridSizeChangedEventArgs(this.RowCount, this.ColumnCount));
    }

    protected void ValidateCoordinates(int row, int column)
    {
      if (row < 0 || row >= this.RowCount)
        throw new ArgumentOutOfRangeException(nameof (row));
      if (column < 0 || column >= this.ColumnCount)
        throw new ArgumentOutOfRangeException(nameof (column));
    }

    protected virtual void ChangeSize(int rows, int columns)
    {
      if (!this.CanSizeChange(rows, columns))
        return;
      if (rows < this._RowCount)
      {
        for (int rowIndex = rows; rowIndex < this._RowCount; ++rowIndex)
        {
          this.UnspanAllCellsInRow(rowIndex);
          this.RemoveRowDataInternal(rowIndex, false);
        }
      }
      if (columns < this._ColumnCount)
      {
        for (int columnIndex = columns; columnIndex < this._ColumnCount; ++columnIndex)
        {
          this.UnspanAllCellsInColumn(columnIndex);
          this.RemoveColumnDataInternal(columnIndex, false);
        }
      }
      this.Rows.Resize(rows);
      this.Columns.Resize(columns);
      this._RowCount = rows;
      this._ColumnCount = columns;
      this.OnSizeChanged(new GridSizeChangedEventArgs(rows, columns));
    }

    private CellInternals InsertCell(int row, int column)
    {
      CellInternals cell = this.CreateCell(row, column);
      this.Rows[row].AddCell(cell);
      this.Columns[column].AddCell(cell);
      this.Creator.AfterCellCreated(cell);
      return cell;
    }

    protected virtual CellInternals CreateCell(int row, int column)
    {
      CellInternals cell = this.Creator.CreateCell(row, column);
      this.HookEvents(cell);
      this.OnCellCreated(new CellEventArgs(cell.Wrapper));
      return cell;
    }

    internal void ClearInternals()
    {
      this.Rows.Clear();
      this.Columns.Clear();
    }

    protected virtual bool CanSizeChange(int rows, int columns)
    {
      GridSizeChangingEventArgs e = new GridSizeChangingEventArgs(rows, columns);
      this.OnSizeChanging(e);
      return !e.Cancel;
    }

    protected virtual void HookEvents(CellInternals cell)
    {
      cell.TextChanged += new CellTextEventHandler(this.cell_TextChanged);
      cell.TextChanging += new CellTextChangingEventHandler(this.cell_TextChanging);
      cell.ValueChanged += new CellValueEventHandler(this.cell_ValueChanged);
      cell.BeforeValidate += new CellTextEventHandler(this.cell_BeforeValidate);
      cell.ValidateSucceeded += new CellTextEventHandler(this.cell_ValidateSucceeded);
      cell.ValidateFailed += new CellValidateFailedEventHandler(this.cell_ValidateFailed);
      cell.ValidatorChanged += new CellValidatorChangedEventHandler(this.cell_ValidatorChanged);
      cell.ValidatorChanging += new CellValidatorChangingEventHandler(this.cell_ValidatorChanging);
      cell.RendererChanged += new CellRendererChangedEventHandler(this.cell_RendererChanged);
      cell.RendererChanging += new CellRendererChangingEventHandler(this.cell_RendererChanging);
      cell.FormatChanged += new CellFormatChangedEventHandler(this.cell_FormatChanged);
      cell.FormatChanging += new CellFormatChangingEventHandler(this.cell_FormatChanging);
      cell.RendererDataChanged += new CellEventHandler(this.cell_RendererDataChanged);
      cell.CellButtonClicked += new CellEventHandler(this.cell_CellButtonClicked);
      cell.CellCheckStateChanged += new CellEventHandler(this.cell_CellCheckStateChanged);
      cell.CellSelectedIndexChanged += new CellSelectedIndexEventHandler(this.cell_CellSelectedIndexChanged);
      cell.SpanChanged += new CellSpanChangedEventHandler(this.cell_SpanChanged);
    }

    protected virtual void UnhookEvents(CellInternals cell)
    {
      cell.TextChanged -= new CellTextEventHandler(this.cell_TextChanged);
      cell.TextChanging -= new CellTextChangingEventHandler(this.cell_TextChanging);
      cell.ValueChanged -= new CellValueEventHandler(this.cell_ValueChanged);
      cell.BeforeValidate -= new CellTextEventHandler(this.cell_BeforeValidate);
      cell.ValidateSucceeded -= new CellTextEventHandler(this.cell_ValidateSucceeded);
      cell.ValidateFailed -= new CellValidateFailedEventHandler(this.cell_ValidateFailed);
      cell.ValidatorChanged -= new CellValidatorChangedEventHandler(this.cell_ValidatorChanged);
      cell.ValidatorChanging -= new CellValidatorChangingEventHandler(this.cell_ValidatorChanging);
      cell.RendererChanged -= new CellRendererChangedEventHandler(this.cell_RendererChanged);
      cell.RendererChanging -= new CellRendererChangingEventHandler(this.cell_RendererChanging);
      cell.FormatChanged -= new CellFormatChangedEventHandler(this.cell_FormatChanged);
      cell.FormatChanging -= new CellFormatChangingEventHandler(this.cell_FormatChanging);
      cell.RendererDataChanged -= new CellEventHandler(this.cell_RendererDataChanged);
      cell.CellButtonClicked -= new CellEventHandler(this.cell_CellButtonClicked);
      cell.CellCheckStateChanged -= new CellEventHandler(this.cell_CellCheckStateChanged);
      cell.CellSelectedIndexChanged -= new CellSelectedIndexEventHandler(this.cell_CellSelectedIndexChanged);
      cell.SpanChanged -= new CellSpanChangedEventHandler(this.cell_SpanChanged);
    }

    public event GridSizeChangingEventHandler SizeChanging;

    public event GridSizeChangedEventHandler SizeChanged;

    public event CellValueEventHandler CellValueChanged;

    public event CellTextChangingEventHandler CellTextChanging;

    public event CellTextEventHandler CellTextChanged;

    public event CellTextEventHandler BeforeCellValidate;

    public event CellTextEventHandler CellValidateSucceeded;

    public event CellValidateFailedEventHandler CellValidateFailed;

    public event CellValidatorChangedEventHandler CellValidatorChanged;

    public event CellValidatorChangingEventHandler CellValidatorChanging;

    public event CellRendererChangedEventHandler CellRendererChanged;

    public event CellRendererChangingEventHandler CellRendererChanging;

    public event CellFormatChangedEventHandler CellFormatChanged;

    public event CellFormatChangingEventHandler CellFormatChanging;

    public event CellEventHandler CellCreated;

    public event CellEventHandler CellRendererDataChanged;

    public event CellEventHandler CellButtonClicked;

    public event CellEventHandler CellCheckStateChanged;

    public event CellSelectedIndexEventHandler CellSelectedIndexChanged;

    public event CellSpanChangedEventHandler CellSpanChanged;

    protected virtual void OnCellValueChanged(CellValueEventArgs e)
    {
      if (this.CellValueChanged == null)
        return;
      this.CellValueChanged((object) this, e);
    }

    protected virtual void OnCellSpanChanged(CellSpanChangedEventArgs e)
    {
      if (this.CellSpanChanged == null)
        return;
      this.CellSpanChanged((object) this, e);
    }

    protected virtual void OnCellButtonClicked(CellEventArgs e)
    {
      if (this.CellButtonClicked == null)
        return;
      this.CellButtonClicked((object) this, e);
    }

    protected virtual void OnCellCheckStateChanged(CellEventArgs e)
    {
      if (this.CellCheckStateChanged == null)
        return;
      this.CellCheckStateChanged((object) this, e);
    }

    protected virtual void OnCellSelectedIndexChanged(CellSelectedIndexEventArgs e)
    {
      if (this.CellSelectedIndexChanged == null)
        return;
      this.CellSelectedIndexChanged((object) this, e);
    }

    protected virtual void OnCellRendererDataChanged(CellEventArgs e)
    {
      if (this.CellRendererDataChanged == null)
        return;
      this.CellRendererDataChanged((object) this, e);
    }

    protected virtual void OnCellCreated(CellEventArgs e)
    {
      if (this.CellCreated == null)
        return;
      this.CellCreated((object) this, e);
    }

    protected virtual void OnSizeChanging(GridSizeChangingEventArgs e)
    {
      if (this.SizeChanging == null)
        return;
      this.SizeChanging((object) this, e);
    }

    protected virtual void OnSizeChanged(GridSizeChangedEventArgs e)
    {
      if (this.SizeChanged == null)
        return;
      this.SizeChanged((object) this, e);
    }

    protected virtual void OnCellTextChanging(CellTextChangingEventArgs e)
    {
      if (this.CellTextChanging == null)
        return;
      this.CellTextChanging((object) this, e);
    }

    protected virtual void OnCellTextChanged(CellTextEventArgs e)
    {
      if (this.CellTextChanged == null)
        return;
      this.CellTextChanged((object) this, e);
    }

    protected virtual void OnBeforeCellValidate(CellTextEventArgs e)
    {
      if (this.BeforeCellValidate == null)
        return;
      this.BeforeCellValidate((object) this, e);
    }

    protected virtual void OnCellValidateSucceeded(CellTextEventArgs e)
    {
      if (this.CellValidateSucceeded == null)
        return;
      this.CellValidateSucceeded((object) this, e);
    }

    protected virtual void OnCellValidateFailed(CellValidateFailedEventArgs e)
    {
      if (this.CellValidateFailed == null)
        return;
      this.CellValidateFailed((object) this, e);
    }

    protected virtual void OnCellValidatorChanging(CellValidatorChangingEventArgs e)
    {
      if (this.CellValidatorChanging == null)
        return;
      this.CellValidatorChanging((object) this, e);
    }

    protected virtual void OnCellValidatorChanged(CellValidatorChangedEventArgs e)
    {
      if (this.CellValidatorChanged == null)
        return;
      this.CellValidatorChanged((object) this, e);
    }

    protected virtual void OnCellRendererChanging(CellRendererChangingEventArgs e)
    {
      if (this.CellRendererChanging == null)
        return;
      this.CellRendererChanging((object) this, e);
    }

    protected virtual void OnCellRendererChanged(CellRendererChangedEventArgs e)
    {
      if (this.CellRendererChanged == null)
        return;
      this.CellRendererChanged((object) this, e);
    }

    protected virtual void OnCellFormatChanged(CellFormatChangedEventArgs e)
    {
      if (this.CellFormatChanged == null)
        return;
      this.CellFormatChanged((object) this, e);
    }

    protected virtual void OnCellFormatChanging(CellFormatChangingEventArgs e)
    {
      if (this.CellFormatChanging == null)
        return;
      this.CellFormatChanging((object) this, e);
    }

    private void cell_ValueChanged(object sender, CellValueEventArgs e) => this.OnCellValueChanged(e);

    private void cell_TextChanged(object sender, CellTextEventArgs e) => this.OnCellTextChanged(e);

    private void cell_TextChanging(object sender, CellTextChangingEventArgs e) => this.OnCellTextChanging(e);

    private void cell_BeforeValidate(object sender, CellTextEventArgs e) => this.OnBeforeCellValidate(e);

    private void cell_ValidateSucceeded(object sender, CellTextEventArgs e) => this.OnCellValidateSucceeded(e);

    private void cell_ValidateFailed(object sender, CellValidateFailedEventArgs e) => this.OnCellValidateFailed(e);

    private void cell_ValidatorChanged(object sender, CellValidatorChangedEventArgs e) => this.OnCellValidatorChanged(e);

    private void cell_ValidatorChanging(object sender, CellValidatorChangingEventArgs e) => this.OnCellValidatorChanging(e);

    private void cell_RendererChanged(object sender, CellRendererChangedEventArgs e) => this.OnCellRendererChanged(e);

    private void cell_RendererChanging(object sender, CellRendererChangingEventArgs e) => this.OnCellRendererChanging(e);

    private void cell_FormatChanged(object sender, CellFormatChangedEventArgs e) => this.OnCellFormatChanged(e);

    private void cell_FormatChanging(object sender, CellFormatChangingEventArgs e) => this.OnCellFormatChanging(e);

    private void cell_RendererDataChanged(object sender, CellEventArgs e) => this.OnCellRendererDataChanged(e);

    private void cell_CellButtonClicked(object sender, CellEventArgs e) => this.OnCellButtonClicked(e);

    private void cell_CellCheckStateChanged(object sender, CellEventArgs e) => this.OnCellCheckStateChanged(e);

    private void cell_SpanChanged(object sender, CellSpanChangedEventArgs e) => this.OnCellSpanChanged(e);

    private void cell_CellSelectedIndexChanged(object sender, CellSelectedIndexEventArgs e) => this.OnCellSelectedIndexChanged(e);

    private class CellLinkEntry
    {
      private CellMatrix Matrix;
      private SkipList _List;
      private CellMatrix.CellLinkHeader.LinkType Type;

      public SkipList List
      {
        get
        {
          if (this._List == null)
            this._List = new SkipList(this.MaxListSize * 2);
          return this._List;
        }
      }

      private int MaxListSize => this.Type != CellMatrix.CellLinkHeader.LinkType.Rows ? this.Matrix.RowCount : this.Matrix.ColumnCount;

      public CellLinkEntry(CellMatrix.CellLinkHeader.LinkType type, CellMatrix matrix)
      {
        this.Matrix = matrix;
        this.Type = type;
      }

      public void AddCell(CellInternals cell) => this.List.Insert((object) (this.Type == CellMatrix.CellLinkHeader.LinkType.Rows ? cell.Column : cell.Row), (object) cell);

      public void RemoveCell(int index) => this.List.Remove((object) index);

      public CellInternals Find(int index) => (CellInternals) this.List[(object) index];
    }

    private class CellLinkHeader : CollectionBase
    {
      private CellMatrix Matrix;
      private CellMatrix.CellLinkHeader.LinkType Type;

      public CellLinkHeader(CellMatrix.CellLinkHeader.LinkType type, CellMatrix matrix)
      {
        this.Matrix = matrix;
        this.Type = type;
      }

      public CellMatrix.CellLinkEntry this[int index] => (CellMatrix.CellLinkEntry) this.List[index];

      public void Resize(int size)
      {
        while (this.Count < size)
          this.Add(new CellMatrix.CellLinkEntry(this.Type, this.Matrix));
        while (this.Count > size)
          this.RemoveAt(this.Count - 1);
      }

      protected void Add(CellMatrix.CellLinkEntry entry) => this.List.Add((object) entry);

      public enum LinkType
      {
        Rows,
        Columns,
      }
    }
  }
}
