
// Type: Sagian.Controls.Grid.GridCore




using Sagian.IO;
using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (GridCoreTypeConverter))]
  [Serializable]
  public class GridCore
  {
    private CellMatrix _Cells;
    private GridRowInfoCollection _Rows;
    private GridColumnInfoCollection _Columns;
    private GridColumnInfoCollection _SelectedColumns;
    private GridRowInfoCollection _SelectedRows;
    private Range _Selection = Range.Empty;
    private bool _CanResizeRows = true;
    private bool _CanResizeColumns = true;
    private bool _MultiSelectRows = true;
    private bool _MultiSelectColumns = true;
    private bool _CanAutoResizeRows = true;
    private bool _CanAutoResizeColumns = true;
    private bool _HasRowHeader = true;
    private bool _HasColumnHeader = true;
    private bool _WholeGridSelected = false;
    private CellTemplateCollection _CellTemplates = new CellTemplateCollection();
    private CellTemplateCollection _RowTemplates = new CellTemplateCollection();
    private CellTemplateCollection _ColumnTemplates = new CellTemplateCollection();
    private SelectionStyle _SelectionStyle = SelectionStyle.All;
    private Cell _ActiveCell = (Cell) null;
    private Cell _CellSelectionAnchor = (Cell) null;
    private GridRowInfo _RowSelectionAnchor = (GridRowInfo) null;
    private GridColumnInfo _ColumnSelectionAnchor = (GridColumnInfo) null;
    private bool _FavorRowFormatTemplates = true;
    private CellTemplate _DefaultTemplate;
    private Cell _CachedCell;

    public GridCore()
    {
      this._Cells = new CellMatrix(this, (CellCreator) new GridCoreCellCreator(this));
      DefaultCellTemplates.BuildTemplates(this._CellTemplates);
      this._Rows = new GridRowInfoCollection(this);
      this._Columns = new GridColumnInfoCollection(this);
      this._Rows.PropogateEvents = true;
      this._Columns.PropogateEvents = true;
      this._Rows.EnsureCount(this.Cells.RowCount);
      this._Columns.EnsureCount(this.Cells.ColumnCount);
      this._SelectedRows = new GridRowInfoCollection(this);
      this._SelectedColumns = new GridColumnInfoCollection(this);
      this.Cells.SizeChanged += new GridSizeChangedEventHandler(this.HandleCellsSizeChanged);
      this.Cells.SizeChanging += new GridSizeChangingEventHandler(this.HandleCellsSizeChanging);
      this.Cells.BeforeCellValidate += new CellTextEventHandler(this.HandleBeforeCellValidate);
      this.Cells.CellTextChanged += new CellTextEventHandler(this.HandleCellTextChanged);
      this.Cells.CellTextChanging += new CellTextChangingEventHandler(this.HandleCellTextChanging);
      this.Cells.CellValidateFailed += new CellValidateFailedEventHandler(this.HandleCellValidateFailed);
      this.Cells.CellValidateSucceeded += new CellTextEventHandler(this.HandleCellValidateSucceeded);
      this.Cells.CellValidatorChanged += new CellValidatorChangedEventHandler(this.HandleCellValidatorChanged);
      this.Cells.CellValidatorChanging += new CellValidatorChangingEventHandler(this.HandleCellValidatorChanging);
      this.Cells.CellRendererChanged += new CellRendererChangedEventHandler(this.HandleCellRendererChanged);
      this.Cells.CellRendererChanging += new CellRendererChangingEventHandler(this.HandleCellRendererChanging);
      this.Cells.CellFormatChanged += new CellFormatChangedEventHandler(this.HandleCellFormatChanged);
      this.Cells.CellFormatChanging += new CellFormatChangingEventHandler(this.HandleCellFormatChanging);
      this.Cells.CellRendererDataChanged += new CellEventHandler(this.HandleCellRendererDataChanged);
      this.Cells.CellButtonClicked += new CellEventHandler(this.HandleCellButtonClicked);
      this.Cells.CellCheckStateChanged += new CellEventHandler(this.HandleCellCheckStateChanged);
      this.Cells.CellSelectedIndexChanged += new CellSelectedIndexEventHandler(this.HandleCellSelectedIndexChanged);
      this.Cells.CellSpanChanged += new CellSpanChangedEventHandler(this.HandleCellSpanChanged);
      this.Cells.CellValueChanged += new CellValueEventHandler(this.HandleCellValueChanged);
      this.Rows.RowHeightChanged += new RowHeightChangedEventHandler(this.HandleRowHeightChanged);
      this.Rows.RowHeightChanging += new RowHeightChangingEventHandler(this.HandleRowHeightChanging);
      this.Rows.SelectionChanged += new GridIndexEventHandler(this.HandleRowSelectionChanged);
      this.Rows.SelectionChanging += new GridIndexCancelEventHandler(this.HandleRowSelectionChanging);
      this.Rows.VisibleChanged += new GridIndexEventHandler(this.HandleRowVisibleChanged);
      this.Columns.ColumnWidthChanged += new ColumnWidthChangedEventHandler(this.HandleColumnWidthChanged);
      this.Columns.ColumnWidthChanging += new ColumnWidthChangingEventHandler(this.HandleColumnWidthChanging);
      this.Columns.SelectionChanged += new GridIndexEventHandler(this.HandleColumnSelectionChanged);
      this.Columns.SelectionChanging += new GridIndexCancelEventHandler(this.HandleColumnSelectionChanging);
      this.Columns.VisibleChanged += new GridIndexEventHandler(this.HandleColumnVisibleChanged);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CellMatrix Cells => this._Cells;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GridRowInfoCollection Rows => this._Rows;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public GridColumnInfoCollection Columns => this._Columns;

    public GridColumnInfoCollection SelectedColumns => this._SelectedColumns;

    public GridRowInfoCollection SelectedRows => this._SelectedRows;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Range Selection
    {
      get => this._Selection;
      set
      {
        if (this._Selection.Equals((object) value) || !this.CanChangeSelection(value))
          return;
        Range selection = this._Selection;
        this._Selection = value;
        this.OnSelectionChanged(new GridSelectionChangedEventArgs(selection, value));
      }
    }

    [Description("If true, then the user will be able to resize rows by clicking and dragging between cells in the row header.  This property is ignored if your grid does not have a row header.")]
    [DefaultValue(true)]
    public bool CanResizeRows
    {
      get => this._CanResizeRows;
      set => this._CanResizeRows = value;
    }

    [DefaultValue(true)]
    [Description("If true, then the user will be able to resize columns by clicking and dragging between cells in the column header.  This property is ignored if your grid does not have a column header.")]
    public bool CanResizeColumns
    {
      get => this._CanResizeColumns;
      set => this._CanResizeColumns = value;
    }

    [DefaultValue(true)]
    [Description("If true, then the user will be able to select multiple rows by clicking on a row header and dragging, or by using Shift+Click.  This property is ignored if your grid does not have a row header, or if your SelectionStyle does not support Row selection.")]
    public bool MultiSelectRows
    {
      get => this._MultiSelectRows;
      set => this._MultiSelectRows = value;
    }

    [DefaultValue(true)]
    [Description("If true, then the user will be able to select multiple columns by clicking on a column header and dragging, or by using Shift+Click.  This property is ignored if your grid does not have a column header, or if your SelectionStyle does not support Column selection.")]
    public bool MultiSelectColumns
    {
      get => this._MultiSelectColumns;
      set => this._MultiSelectColumns = value;
    }

    [Description("If true, and CanResizeRows is true, then double-clicking on a row separator will auto-size the row.")]
    [DefaultValue(true)]
    public bool CanAutoResizeRows
    {
      get => this._CanAutoResizeRows;
      set => this._CanAutoResizeRows = value;
    }

    [DefaultValue(true)]
    [Description("If true, and CanResizeColumns is true, then double-clicking on a column separator will auto-size the row.")]
    public bool CanAutoResizeColumns
    {
      get => this._CanAutoResizeColumns;
      set => this._CanAutoResizeColumns = value;
    }

    [DefaultValue(true)]
    [Description("If true, then the column at index 0 will be used as a row header.  If you've got a row header, then the value for ColumnCount will include this header column.")]
    public bool HasRowHeader
    {
      get => this._HasRowHeader;
      set
      {
        if (this._HasRowHeader == value)
          return;
        this._HasRowHeader = value;
        for (int row = 0; row < this.RowCount; ++row)
          this.Cells.ResetCell(row, 0);
        if (this.ColumnCount > 0)
        {
          this.Columns[0].Selectable = false;
          this.Columns[0].Resizable = false;
        }
        this.OnHeaderStyleChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(true)]
    [Description("If true, then the row at index 0 will be used as a column header.  If you've got a column header, then the value for RowCount will include this header row.")]
    public bool HasColumnHeader
    {
      get => this._HasColumnHeader;
      set
      {
        if (this._HasColumnHeader == value)
          return;
        this._HasColumnHeader = value;
        for (int column = 0; column < this.ColumnCount; ++column)
          this.Cells.ResetCell(0, column);
        if (this.RowCount > 0)
        {
          this.Rows[0].Selectable = false;
          this.Rows[0].Resizable = false;
        }
        this.OnHeaderStyleChanged(EventArgs.Empty);
      }
    }

    [Browsable(false)]
    public int FirstDataRow => !this.HasColumnHeader ? 0 : 1;

    [Browsable(false)]
    public int FirstDataColumn => !this.HasRowHeader ? 0 : 1;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool WholeGridSelected
    {
      get => this._WholeGridSelected;
      set
      {
        if (this._WholeGridSelected == value)
          return;
        this._RowSelectionAnchor = (GridRowInfo) null;
        this._ColumnSelectionAnchor = (GridColumnInfo) null;
        this.CellSelectionAnchor = (Cell) null;
        this._WholeGridSelected = value;
        if (value)
        {
          this.Selection = new Range(0, 0, this.RowCount, this.ColumnCount);
        }
        else
        {
          this.DeselectAllRows();
          this.DeselectAllColumns();
          this.Selection = Range.Empty;
        }
        this.OnWholeGridSelectedChanged(EventArgs.Empty);
      }
    }

    [Description("A collection of the default cell templates, accessible by name.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CellTemplateCollection CellTemplates => this._CellTemplates;

    [Description("Templates for each row in the grid.")]
    public CellTemplateCollection RowTemplates => this._RowTemplates;

    [Description("Templates for each column in the grid.")]
    public CellTemplateCollection ColumnTemplates => this._ColumnTemplates;

    [Description("Specifies how cells, rows, and columns can be selected.")]
    public SelectionStyle SelectionStyle
    {
      get => this._SelectionStyle;
      set
      {
        if (this._SelectionStyle == value)
          return;
        this._SelectionStyle = value;
        this.OnSelectionStyleChanged(EventArgs.Empty);
      }
    }

    protected virtual bool ShouldSerializeSelectionStyle() => this.SelectionStyle != SelectionStyle.All;

    [Description("The number of rows in the grid, including the header (if HasColumnHeader is set to true).")]
    public int RowCount
    {
      get => this.Cells.RowCount;
      set => this.Cells.RowCount = value;
    }

    [Description("The number of columns in the grid, including the header (if HasRowHeader is set to true).")]
    public int ColumnCount
    {
      get => this.Cells.ColumnCount;
      set => this.Cells.ColumnCount = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Cell ActiveCell
    {
      get => this._ActiveCell;
      set
      {
        if (!(this._ActiveCell != value) || !this.CanChangeActiveCell(value))
          return;
        this.OnBeforeActiveCellChanged(new CellEventArgs(value));
        if (this._ActiveCell != (Cell) null && this._ActiveCell.Renderer != null)
          this._ActiveCell.Renderer.OnCellLostFocus(this._ActiveCell);
        this._ActiveCell = value;
        if (value != (Cell) null)
        {
          this.RowSelectionAnchor = (GridRowInfo) null;
          this.ColumnSelectionAnchor = (GridColumnInfo) null;
          this.WholeGridSelected = false;
          this.Selection = Range.Empty;
          this.DeselectAllRows();
          this.DeselectAllColumns();
          if (this._ActiveCell.Renderer != null)
            this._ActiveCell.Renderer.OnCellGotFocus(this._ActiveCell);
        }
        this.OnActiveCellChanged(new CellEventArgs(value));
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Cell CellSelectionAnchor
    {
      get => this._CellSelectionAnchor != (Cell) null ? this._CellSelectionAnchor : this.ActiveCell;
      set
      {
        if (!(this._CellSelectionAnchor != value))
          return;
        this._CellSelectionAnchor = value;
        this.OnCellSelectionAnchorChanged(new CellEventArgs(value));
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GridRowInfo RowSelectionAnchor
    {
      get => this._RowSelectionAnchor;
      set => this._RowSelectionAnchor = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public GridColumnInfo ColumnSelectionAnchor
    {
      get => this._ColumnSelectionAnchor;
      set => this._ColumnSelectionAnchor = value;
    }

    [Description("If true, then row formatting templates will take precedence over column formatting templates.")]
    [DefaultValue(true)]
    public bool FavorRowFormatTemplates
    {
      get => this._FavorRowFormatTemplates;
      set => this._FavorRowFormatTemplates = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public CellTemplate DefaultTemplate
    {
      get
      {
        if (this._DefaultTemplate == null)
          this._DefaultTemplate = this.CellTemplates["Default"];
        return this._DefaultTemplate;
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public CellTemplate RowHeaderTemplate => this.CellTemplates[DefaultCellTemplates.RowHeaderName];

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CellTemplate ColumnHeaderTemplate => this.CellTemplates[DefaultCellTemplates.ColumnHeaderName];

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CellTemplate TableHeaderTemplate => this.CellTemplates[DefaultCellTemplates.TableHeaderName];

    public void ResetActiveCell(FocusChangeReason reason)
    {
      if (this.RowCount <= this.FirstDataRow || this.ColumnCount <= this.FirstDataColumn)
        return;
      for (int firstDataRow = this.FirstDataRow; firstDataRow < this.RowCount; ++firstDataRow)
      {
        for (int firstDataColumn = this.FirstDataColumn; firstDataColumn < this.ColumnCount; ++firstDataColumn)
        {
          Cell cell = this.Cells[firstDataRow, firstDataColumn];
          if (cell.Renderer.CellAcceptsFocus(cell, reason))
          {
            this.ActiveCell = cell;
            return;
          }
        }
      }
    }

    public void DoCellActiveTextChanged(Cell cell) => this.OnCellActiveTextChanged(new CellTextEventArgs(cell, cell.ActiveText));

    public virtual bool DeleteCellText(Cell cell)
    {
      if (cell.ReadOnly || cell.Renderer == null || !cell.Renderer.CanDelete(cell))
        return false;
      if (cell.Text != string.Empty)
        cell.Text = "";
      if (cell.RendererData == null)
        cell.Value = (object) "";
      return true;
    }

    public void DeleteSelectionText()
    {
      CancelEventArgs e = new CancelEventArgs();
      this.OnDeletingSelectedCellText(e);
      if (e.Cancel)
        return;
      this.OnBeforeDeleteSelectedCellText(EventArgs.Empty);
      int row = this.Selection.Row;
      while (true)
      {
        int num = row;
        Range selection = this.Selection;
        int lastRow = selection.LastRow;
        if (num <= lastRow)
        {
          CellMatrix cells = this.Cells;
          int rowIndex = row;
          selection = this.Selection;
          int column = selection.Column;
          selection = this.Selection;
          int lastColumn = selection.LastColumn;
          ICellIterator cellIterator = (ICellIterator) cells.IterateAcrossRow(rowIndex, column, lastColumn);
          while (cellIterator.JumpToNextRealCell())
            this.DeleteCellText(cellIterator.Current);
          ++row;
        }
        else
          break;
      }
      this.OnDeletedSelectedCellText(EventArgs.Empty);
    }

    public int FindColumnWithHeader(string header, bool caseSensitive)
    {
      ICellIterator cellIterator = (ICellIterator) this.Cells.IterateAcrossRow(0, this.FirstDataColumn, this.ColumnCount - 1);
      while (cellIterator.MoveNext())
      {
        if (string.Compare(cellIterator.Current.Text, header, !caseSensitive) == 0)
          return cellIterator.Current.Column;
      }
      return -1;
    }

    public Cell GetCell(CellCoordinates coords) => this.GetCell(coords.Row, coords.Column);

    public Cell GetCell(int row, int column) => this.Cells[row, column];

    public string GetBaseText(Cell cell)
    {
      CellTemplate baseTemplate = this.GetBaseTemplate(cell.Row, cell.Column);
      return baseTemplate.TextAssigner != null ? baseTemplate.TextAssigner(cell) : "";
    }

    public CellTemplate GetBaseTemplate(int row, int column)
    {
      if (row == 0 && column == 0 && this.HasColumnHeader && this.HasRowHeader)
        return this.CellTemplates["TableHeader"];
      if (column == 0 && this.HasRowHeader)
        return this.RowHeaderTemplate;
      if (row == 0 && this.HasColumnHeader)
        return this.ColumnHeaderTemplate;
      if (this.FavorRowFormatTemplates)
      {
        if (this.RowTemplates.Count > row && this.RowTemplates[row] != null)
          return this.RowTemplates[row];
        if (this.ColumnTemplates.Count > column && this.ColumnTemplates[column] != null)
          return this.ColumnTemplates[column];
      }
      else
      {
        if (this.ColumnTemplates.Count > column && this.ColumnTemplates[column] != null)
          return this.ColumnTemplates[column];
        if (this.RowTemplates.Count > row && this.RowTemplates[row] != null)
          return this.RowTemplates[row];
      }
      return this.DefaultTemplate;
    }

    public CellFormat GetBaseFormat(int row, int column) => this.GetBaseTemplate(row, column).Format;

    public CellRenderer GetBaseRenderer(int row, int column) => this.GetBaseTemplate(row, column).Renderer;

    public bool CellIsSelected(CellCoordinates coords) => this.CellIsSelected(this.Cells[coords]);

    public bool CellIsSelected(Cell info)
    {
      if (this.WholeGridSelected || this.Rows[info.Row].Selected || this.Columns[info.Column].Selected)
        return true;
      CellCollection cellCollection = this.Cells.Children(info);
      if (cellCollection != null)
      {
        foreach (Cell cell in (CollectionBase) cellCollection)
        {
          if (this.Selection.Contains(cell.Row, cell.Column))
            return true;
        }
      }
      return this.Selection.Contains(info.Row, info.Column);
    }

    public bool CellIsSelected(int row, int column) => this.CellIsSelected(this.Cells[row, column]);

    public void SpanCell(Cell cell, int rowSpan, int columnSpan)
    {
      if (rowSpan < 1)
        throw new ArgumentOutOfRangeException(nameof (rowSpan), "Row Span must be at least 1");
      if (columnSpan < 1)
        throw new ArgumentOutOfRangeException("columnsSpan", "Column Span must be at least 1");
      for (int index1 = 0; index1 < rowSpan; ++index1)
      {
        for (int index2 = 0; index2 < columnSpan; ++index2)
          this.UnspanCell(cell.Row + index1, cell.Column + index1);
      }
      if (rowSpan <= 1 && columnSpan <= 1)
        return;
      for (int index3 = 0; index3 < rowSpan; ++index3)
      {
        for (int index4 = 0; index4 < columnSpan; ++index4)
        {
          if (index3 != 0 || index4 != 0)
          {
            Cell parent = cell;
            Cell cell1 = this.Cells[cell.Row + index3, cell.Column + index4];
            parent.EnsureCellExists();
            cell1.EnsureCellExists();
            cell1.Internals.Subsume(parent.Internals);
            this.Cells.Subsume(parent, cell1);
          }
        }
      }
      cell.EnsureCellExists().SetSpan(rowSpan, columnSpan);
    }

    public void UnspanCell(int row, int column) => this.Cells.UnspanCell(row, column);

    public void AutoSizeRowHeader()
    {
      if (!this.HasRowHeader || this.ColumnCount <= 0)
        return;
      this.Columns[0].Width = this.CalculateOptimalColumnWidth(0);
    }

    public void AutoSizeAllColumns() => this.AutoSizeAllColumns(80);

    public void AutoSizeAllColumns(int minWidth)
    {
      for (int index = 0; index < this.ColumnCount; ++index)
      {
        if (index != 0 || !this.HasRowHeader)
          this.Columns[index].Width = Math.Max(minWidth, this.CalculateOptimalColumnWidth(index));
      }
    }

    public void AutoSizeAllColumns(int minWidth, int maxWidth)
    {
      for (int index = 0; index < this.ColumnCount; ++index)
      {
        if (index != 0 || !this.HasRowHeader)
          this.Columns[index].Width = Math.Min(Math.Max(minWidth, this.CalculateOptimalColumnWidth(index)), maxWidth);
      }
    }

    public void AutoSizeAllRows()
    {
      for (int index = 0; index < this.RowCount; ++index)
      {
        if (index != 0 || !this.HasColumnHeader)
          this.Rows[index].Height = this.CalculateOptimalRowHeight(index);
      }
    }

    public int CalculateOptimalRowHeight(int rowIndex)
    {
      int val1 = Math.Max(this.Rows[rowIndex].MinHeight, 18);
      ICellIterator cellIterator = (ICellIterator) this.Cells.IterateAcrossRow(rowIndex, 0, this.Columns.Count - 1);
      while (cellIterator.JumpToNextRealCell())
      {
        if (cellIterator.Current.Renderer != null && cellIterator.Current.RowSpan == 1 && this.Columns[cellIterator.Current.Column].Visible)
          val1 = Math.Max(val1, cellIterator.Current.Renderer.GetOptimalCellHeight(cellIterator.Current));
      }
      return Math.Min(val1, this.Rows[rowIndex].MaxHeight);
    }

    public int CalculateOptimalColumnWidth(int columnIndex)
    {
      int val1 = this.Columns[columnIndex].MinWidth;
      ICellIterator cellIterator = (ICellIterator) this.Cells.IterateAcrossColumn(columnIndex, 0, this.Rows.Count - 1);
      while (cellIterator.JumpToNextRealCell())
      {
        if (cellIterator.Current.Renderer != null && cellIterator.Current.ColumnSpan == 1 && this.Rows[cellIterator.Current.Row].Visible)
          val1 = Math.Max(val1, cellIterator.Current.Renderer.GetOptimalCellWidth(cellIterator.Current));
      }
      return Math.Min(val1, this.Columns[columnIndex].MaxWidth);
    }

    public void ClearSelection()
    {
      this.ActiveCell = (Cell) null;
      this.WholeGridSelected = false;
      this.DeselectAllRows();
      this.DeselectAllColumns();
      this.Selection = Range.Empty;
    }

    public void DeselectAllColumns()
    {
      if (this.SelectedColumns.Count > this.ColumnCount / 2)
      {
        this.Columns.BeginUpdate();
        try
        {
          for (int index = 0; index < this.Columns.Count; ++index)
            this.Columns[index].Selected = false;
        }
        finally
        {
          this.Columns.EndUpdate();
          ((CollectionBase) this.SelectedColumns).Clear();
        }
      }
      else
      {
        while (this.SelectedColumns.Count > 0)
        {
          if (this.SelectedColumns[this.SelectedColumns.Count - 1].Selected)
            this.SelectedColumns[this.SelectedColumns.Count - 1].Selected = false;
          else
            ((CollectionBase) this.SelectedColumns).RemoveAt(this.SelectedColumns.Count - 1);
        }
      }
    }

    public void DeselectAllRows()
    {
      if (this.SelectedRows.Count > this.RowCount / 2)
      {
        this.Rows.BeginUpdate();
        try
        {
          for (int index = 0; index < this.Rows.Count; ++index)
            this.Rows[index].Selected = false;
        }
        finally
        {
          this.Rows.EndUpdate();
          ((CollectionBase) this.SelectedRows).Clear();
        }
      }
      else
      {
        while (this.SelectedRows.Count > 0)
        {
          if (this.SelectedRows[this.SelectedRows.Count - 1].Selected)
            this.SelectedRows[this.SelectedRows.Count - 1].Selected = false;
          else
            ((CollectionBase) this.SelectedRows).RemoveAt(this.SelectedRows.Count - 1);
        }
      }
    }

    public Range GetRangeForRowHeaders()
    {
      if (!this.HasRowHeader || this.ColumnCount <= 0)
        return Range.Empty;
      return this.HasColumnHeader ? new Range(1, 0, this.RowCount - 1, 1) : this.GetRangeForColumn(0);
    }

    public Range GetRangeForColumnHeaders()
    {
      if (!this.HasColumnHeader || this.RowCount <= 0)
        return Range.Empty;
      return this.HasRowHeader ? new Range(0, 1, 1, this.ColumnCount - 1) : this.GetRangeForRow(0);
    }

    public Range GetRangeForInnerCells() => this.RowCount == 0 || this.ColumnCount == 0 ? Range.Empty : new Range(this.HasColumnHeader ? 1 : 0, this.HasRowHeader ? 1 : 0, this.HasColumnHeader ? this.RowCount - 1 : this.RowCount, this.HasRowHeader ? this.ColumnCount - 1 : this.ColumnCount);

    public Range GetRangeForRow(int rowIndex) => new Range(rowIndex, 0, 1, this.ColumnCount);

    public Range GetRangeForRows(int rowIndex1, int rowIndex2)
    {
      int row = Math.Min(rowIndex1, rowIndex2);
      int num = Math.Max(rowIndex1, rowIndex2);
      return new Range(row, 0, num - row + 1, this.ColumnCount);
    }

    public Range GetRangeForColumn(int columnIndex) => new Range(0, columnIndex, this.RowCount, 1);

    public Range GetRangeForColumns(int columnIndex1, int columnIndex2)
    {
      int column = Math.Min(columnIndex1, columnIndex2);
      int num = Math.Max(columnIndex1, columnIndex2);
      return new Range(0, column, this.RowCount, num - column + 1);
    }

    public void ApplyTemplateToRange(Range range, string templateName)
    {
      CellTemplate cellTemplate = this.CellTemplates[templateName];
      if (cellTemplate == null)
        throw new ArgumentException(string.Format("There is no cell template named '{0}'", (object) templateName), nameof (templateName));
      for (int index1 = 0; index1 < range.RowCount; ++index1)
      {
        for (int index2 = 0; index2 < range.ColumnCount; ++index2)
          this.Cells[index1 + range.Row, index2 + range.Column].ApplyTemplate(cellTemplate);
      }
    }

    public void ApplyTemplateToCell(Cell cell, string templateName) => cell.ApplyTemplate(this.CellTemplates[templateName] ?? throw new ArgumentException(string.Format("There is no cell template named '{0}'", (object) templateName), nameof (templateName)));

    public bool CoordinatesAreValid(int row, int column) => row >= 0 && column >= 0 && row < this.RowCount && column < this.ColumnCount;

    public bool CoordinatesAreValid(CellCoordinates coords) => this.CoordinatesAreValid(coords.Row, coords.Column);

    public bool ActiveCellIsOnEdge(GridMovement move, FocusChangeReason reason)
    {
      if (this.ActiveCell == (Cell) null)
        return false;
      CellCoordinates cellCoordinates = this.ActiveCell.Coordinates;
      do
      {
        cellCoordinates = this.CalculateGridMovement(cellCoordinates, move);
      }
      while (this.CoordinatesAreValid(cellCoordinates) && !this.Cells[cellCoordinates].AcceptsFocus(reason));
      return !this.CoordinatesAreValid(cellCoordinates);
    }

    public bool MoveFocus(GridMovement moveTo, bool selectCells, FocusChangeReason reason)
    {
      if (this.ActiveCell == (Cell) null)
        return false;
      CellCoordinates gridMovement;
      GridMovement offset;
      for (gridMovement = this.CalculateGridMovement(this.ActiveCell.Coordinates, moveTo); this.CoordinatesAreValid(gridMovement) && !this.Cells[gridMovement].AcceptsFocus(reason); gridMovement = this.CalculateGridMovement(gridMovement, offset))
        offset = this.SkipCell(moveTo);
      if (!this.CoordinatesAreValid(gridMovement) || gridMovement == this.ActiveCell.Coordinates)
        return false;
      Cell cellSelectionAnchor = this.CellSelectionAnchor;
      return this.MoveFocusTo(gridMovement.Row, gridMovement.Column, selectCells, reason);
    }

    public CellCoordinates CalculateGridMovement(
      CellCoordinates start,
      GridMovement offset)
    {
      CellCoordinates cellAt = this.GetCellAt(start, offset);
      if (!this.CoordinatesAreValid(cellAt) || !this.CoordinatesAreValid(start))
        return cellAt;
      if (this.Cells[cellAt].Coordinates == this.Cells[start].Coordinates)
      {
        if (offset == GridMovement.Down)
          return new CellCoordinates(start.Row + this.Cells[start].RowSpan, start.Column);
        if (offset == GridMovement.Right)
          return new CellCoordinates(start.Row, start.Column + this.Cells[start].ColumnSpan);
      }
      if (!this.Rows[cellAt.Row].Visible)
      {
        switch (offset)
        {
          case GridMovement.Up:
            return this.CalculateGridMovement(cellAt, offset);
          case GridMovement.Down:
            return this.CalculateGridMovement(cellAt, offset);
          case GridMovement.Top:
            return this.CalculateGridMovement(cellAt, GridMovement.Down);
          case GridMovement.Bottom:
            return this.CalculateGridMovement(cellAt, GridMovement.Up);
        }
      }
      if (!this.Columns[cellAt.Column].Visible)
      {
        switch (offset)
        {
          case GridMovement.Left:
            return this.CalculateGridMovement(cellAt, offset);
          case GridMovement.Right:
            return this.CalculateGridMovement(cellAt, offset);
          case GridMovement.Home:
            return this.CalculateGridMovement(cellAt, GridMovement.Right);
          case GridMovement.End:
            return this.CalculateGridMovement(cellAt, GridMovement.Left);
        }
      }
      return cellAt;
    }

    private CellCoordinates GetCellAt(CellCoordinates start, GridMovement offset)
    {
      switch (offset)
      {
        case GridMovement.None:
          return start;
        case GridMovement.Left:
          return new CellCoordinates(start.Row, start.Column - 1);
        case GridMovement.Right:
          return new CellCoordinates(start.Row, start.Column + 1);
        case GridMovement.Up:
          return new CellCoordinates(start.Row - 1, start.Column);
        case GridMovement.Down:
          return new CellCoordinates(start.Row + 1, start.Column);
        case GridMovement.Home:
          return new CellCoordinates(start.Row, 0);
        case GridMovement.End:
          return new CellCoordinates(start.Row, this.ColumnCount - 1);
        case GridMovement.Top:
          return new CellCoordinates(0, start.Column);
        case GridMovement.Bottom:
          return new CellCoordinates(this.RowCount - 1, start.Column);
        default:
          throw new ArgumentException(string.Format("GridMovement value '{0}' is not covered in CalculateGridMovement", (object) offset.ToString()));
      }
    }

    public GridMovement ReverseDirection(GridMovement move)
    {
      switch (move)
      {
        case GridMovement.None:
          return move;
        case GridMovement.Left:
          return GridMovement.Right;
        case GridMovement.Right:
          return GridMovement.Left;
        case GridMovement.Up:
          return GridMovement.Down;
        case GridMovement.Down:
          return GridMovement.Up;
        case GridMovement.Home:
          return GridMovement.End;
        case GridMovement.End:
          return GridMovement.Home;
        case GridMovement.Top:
          return GridMovement.Bottom;
        case GridMovement.Bottom:
          return GridMovement.Top;
        default:
          return move;
      }
    }

    private GridMovement SkipCell(GridMovement offset)
    {
      switch (offset)
      {
        case GridMovement.None:
        case GridMovement.Left:
        case GridMovement.Right:
        case GridMovement.Up:
        case GridMovement.Down:
          return offset;
        case GridMovement.Home:
          return GridMovement.Right;
        case GridMovement.End:
          return GridMovement.Left;
        case GridMovement.Top:
          return GridMovement.Down;
        case GridMovement.Bottom:
          return GridMovement.Up;
        default:
          return offset;
      }
    }

    public Cell GetCellWithBounds(int row, int column)
    {
      if (row < 0 || column < 0)
        return (Cell) null;
      return row >= this.RowCount || column >= this.ColumnCount ? (Cell) null : this.CreateCellWrapper(row, column);
    }

    public bool MoveSelectionAnchorTo(CellCoordinates coords) => this.CoordinatesAreValid(coords) && this.MoveSelectionAnchorTo(this.GetCell(coords));

    public bool MoveSelectionAnchorTo(Cell cell)
    {
      if ((this.SelectionStyle & SelectionStyle.Cells) == SelectionStyle.None || this.ActiveCell == (Cell) null || cell.Renderer == null || !cell.Renderer.CellAcceptsSelectionAnchor(cell))
        return false;
      this.DeselectAllRows();
      this.DeselectAllColumns();
      this.Selection = Range.FromTwoPoints(cell.Row, cell.Column, this.ActiveCell.Row, this.ActiveCell.Column);
      this.CellSelectionAnchor = cell;
      return true;
    }

    public bool MoveSelectionAnchorTo(Cell cell, bool tryAlternateCells)
    {
      if ((this.SelectionStyle & SelectionStyle.Cells) == SelectionStyle.None || this.ActiveCell == (Cell) null)
        return false;
      if (this.MoveSelectionAnchorTo(cell))
        return true;
      if (!tryAlternateCells)
        return false;
      GridMovement verticalDirection = GridCore.GetVerticalDirection(cell.Row, this.ActiveCell.Row);
      GridMovement horizontalDirection = GridCore.GetHorizontalDirection(cell.Column, this.ActiveCell.Column);
      CellCoordinates gridMovement1 = this.CalculateGridMovement(cell.Coordinates, verticalDirection);
      CellCoordinates gridMovement2 = this.CalculateGridMovement(cell.Coordinates, horizontalDirection);
      if (this.CoordinatesAreValid(gridMovement1) && this.MoveSelectionAnchorTo(this.GetCell(gridMovement1), false) || this.CoordinatesAreValid(gridMovement2) && this.MoveSelectionAnchorTo(this.GetCell(gridMovement2), false))
        return true;
      CellCoordinates gridMovement3 = this.CalculateGridMovement(this.CalculateGridMovement(cell.Coordinates, horizontalDirection), verticalDirection);
      return this.CoordinatesAreValid(gridMovement3) && this.MoveSelectionAnchorTo(this.GetCell(gridMovement3), tryAlternateCells);
    }

    public bool MoveFocusTo(int row, int column, bool selectCells, FocusChangeReason reason)
    {
      if (row < 0 || column < 0 || row >= this.RowCount || column >= this.ColumnCount)
        return false;
      if ((this.SelectionStyle & SelectionStyle.Cells) == SelectionStyle.None)
        selectCells = false;
      if (this.Cells[row, column].Renderer == null || !this.Cells[row, column].AcceptsFocus(reason))
        return false;
      Cell cellSelectionAnchor = this.CellSelectionAnchor;
      this.ActiveCell = this.Cells[row, column];
      if (selectCells && cellSelectionAnchor != (Cell) null && (this.SelectionStyle & SelectionStyle.Cells) != SelectionStyle.None)
      {
        this.DeselectAllRows();
        this.DeselectAllColumns();
        this.CellSelectionAnchor = cellSelectionAnchor;
        this.Selection = Range.FromTwoPoints(cellSelectionAnchor.Row, cellSelectionAnchor.Column, this.ActiveCell.Row, this.ActiveCell.Column);
      }
      else
      {
        this.CellSelectionAnchor = (Cell) null;
        if ((this.SelectionStyle & SelectionStyle.Cells) != SelectionStyle.None)
          this.Selection = new Range(this.ActiveCell.Coordinates, new GridSize(1, 1));
      }
      return true;
    }

    public bool MoveFocusTo(Cell cell, bool selectCells, FocusChangeReason reason) => this.MoveFocusTo(cell.Row, cell.Column, selectCells, reason);

    public bool MoveFocusTo(
      Cell cell,
      bool tryAlternateCells,
      bool selectCells,
      FocusChangeReason reason)
    {
      if (this.MoveFocusTo(cell, selectCells, reason))
        return true;
      if (!tryAlternateCells)
        return false;
      GridMovement verticalDirection = GridCore.GetVerticalDirection(cell.Row, this.CellSelectionAnchor.Row);
      GridMovement horizontalDirection = GridCore.GetHorizontalDirection(cell.Column, this.CellSelectionAnchor.Column);
      CellCoordinates gridMovement1 = this.CalculateGridMovement(cell.Coordinates, verticalDirection);
      CellCoordinates gridMovement2 = this.CalculateGridMovement(cell.Coordinates, horizontalDirection);
      if (this.CoordinatesAreValid(gridMovement1) && this.MoveFocusTo(this.GetCell(gridMovement1), false, selectCells, reason) || this.CoordinatesAreValid(gridMovement2) && this.MoveFocusTo(this.GetCell(gridMovement2), false, selectCells, reason))
        return true;
      CellCoordinates gridMovement3 = this.CalculateGridMovement(this.CalculateGridMovement(cell.Coordinates, horizontalDirection), verticalDirection);
      return this.CoordinatesAreValid(gridMovement3) && this.MoveFocusTo(this.GetCell(gridMovement3), tryAlternateCells, selectCells, reason);
    }

    protected static GridMovement GetHorizontalDirection(int startColumn, int endColumn)
    {
      if (startColumn == endColumn)
        return GridMovement.None;
      return startColumn < endColumn ? GridMovement.Right : GridMovement.Left;
    }

    protected static GridMovement GetVerticalDirection(int startRow, int endRow)
    {
      if (startRow == endRow)
        return GridMovement.None;
      return startRow < endRow ? GridMovement.Down : GridMovement.Up;
    }

    public bool RangeIsValid(Range range) => range.Row >= 0 && range.Column >= 0 && range.LastRow < this.Rows.Count && range.LastColumn < this.Columns.Count;

    public void RemoveRow(int rowIndex)
    {
      if (rowIndex < 0 || rowIndex >= this.Rows.Count)
        throw new ArgumentOutOfRangeException(nameof (rowIndex));
      GridIndexCancelEventArgs args = new GridIndexCancelEventArgs(rowIndex);
      this.OnBeforeRowRemoved(args);
      if (args.Cancel)
        return;
      this.Rows[rowIndex].Selected = false;
      ((CollectionBase) this.Rows).RemoveAt(rowIndex);
      if (this.RowTemplates.Count > rowIndex)
        this.RowTemplates.RemoveAt(rowIndex);
      this.Cells.RemoveRow(rowIndex);
      this.Selection = Range.Empty;
      this.ActiveCell = (Cell) null;
      if (this.CellSelectionAnchor != (Cell) null)
      {
        if (this.CellSelectionAnchor.Row >= this.RowCount)
          this.CellSelectionAnchor = (Cell) null;
        else
          this.CellSelectionAnchor.RefreshData();
      }
      this.OnRowRemoved(new GridIndexEventArgs(rowIndex));
    }

    public void RemoveColumn(int columnIndex)
    {
      if (columnIndex < 0 || columnIndex >= this.Columns.Count)
        throw new ArgumentOutOfRangeException(nameof (columnIndex));
      GridIndexCancelEventArgs args = new GridIndexCancelEventArgs(columnIndex);
      this.OnBeforeColumnRemoved(args);
      if (args.Cancel)
        return;
      this.Columns[columnIndex].Selected = false;
      ((CollectionBase) this.Columns).RemoveAt(columnIndex);
      if (this.ColumnTemplates.Count > columnIndex)
        this.ColumnTemplates.RemoveAt(columnIndex);
      this.Cells.RemoveColumn(columnIndex);
      this.Selection = Range.Empty;
      this.ActiveCell = (Cell) null;
      if (this.CellSelectionAnchor != (Cell) null)
      {
        if (this.CellSelectionAnchor.Column >= this.ColumnCount)
          this.CellSelectionAnchor = (Cell) null;
        else
          this.CellSelectionAnchor.RefreshData();
      }
      this.OnColumnRemoved(new GridIndexEventArgs(columnIndex));
    }

    public void CopyContentsToCSV(CommaSeparatedValuesFile csv) => this.CopyContentsToCSV(csv, new Range(0, 0, this.RowCount, this.ColumnCount));

    public void CopyContentsToCSV(CommaSeparatedValuesFile csv, Range rangeToCopy)
    {
      for (int row = 0; row < rangeToCopy.RowCount; ++row)
      {
        for (int col = 0; col < rangeToCopy.ColumnCount; ++col)
          csv[row, col] = this.Cells[row + rangeToCopy.Row, col + rangeToCopy.Column].Text;
      }
    }

    protected Cell CachedCell
    {
      get => this._CachedCell;
      set => this._CachedCell = value;
    }

    protected bool CanChangeActiveCell(Cell newActiveCell)
    {
      CancelCellEventArgs args = new CancelCellEventArgs(newActiveCell);
      this.OnActiveCellChanging(args);
      return !args.Cancel;
    }

    protected internal virtual Cell CreateCellWrapperWithoutCache(int row, int column) => new Cell(this, row, column);

    protected internal virtual Cell CreateCellWrapper(int row, int column)
    {
      if (this.CachedCell == (Cell) null || this.CachedCell.Row != row || this.CachedCell.Column != column)
        this.CachedCell = new Cell(this, row, column);
      return this.CachedCell;
    }

    protected internal virtual Cell CreateCellWrapper(CellInternals internals)
    {
      if (this.CachedCell == (Cell) null || this.CachedCell.Row != internals.Row || this.CachedCell.Column != internals.Column)
        this.CachedCell = new Cell(internals);
      return this.CachedCell;
    }

    internal void UnhookCells()
    {
      for (int rowIndex = 0; rowIndex < this.RowCount; ++rowIndex)
      {
        GridRowIterator gridRowIterator = this.Cells.IterateAcrossRow(rowIndex, 0, this.ColumnCount);
        while (gridRowIterator.JumpToNextRealCell())
        {
          this.UnspanCell(gridRowIterator.Current.Row, gridRowIterator.Current.Column);
          gridRowIterator.Current.Internals.UnhookFromCore();
        }
      }
      this.Cells.ClearInternals();
    }

    public event CellTextEventHandler CellActiveTextChanged;

    public event CellEventHandler BeforeActiveCellChanged;

    public event RowHeightChangingEventHandler RowHeightChanging;

    public event RowHeightChangedEventHandler RowHeightChanged;

    public event ColumnWidthChangedEventHandler ColumnWidthChanged;

    public event ColumnWidthChangingEventHandler ColumnWidthChanging;

    public event GridSizeChangedEventHandler SizeChanged;

    public event GridSizeChangingEventHandler SizeChanging;

    public event CellTextEventHandler BeforeCellValidate;

    public event CellTextEventHandler CellTextChanged;

    public event CellTextChangingEventHandler CellTextChanging;

    public event CellValueEventHandler CellValueChanged;

    public event CellValidateFailedEventHandler CellValidateFailed;

    public event CellTextEventHandler CellValidateSucceeded;

    public event CellValidatorChangedEventHandler CellValidatorChanged;

    public event CellValidatorChangingEventHandler CellValidatorChanging;

    public event CellRendererChangedEventHandler CellRendererChanged;

    public event CellRendererChangingEventHandler CellRendererChanging;

    public event GridIndexEventHandler ColumnInserted;

    public event GridIndexEventHandler ColumnRemoved;

    public event GridIndexCancelEventHandler BeforeColumnRemoved;

    public event GridIndexEventHandler RowInserted;

    public event GridIndexEventHandler RowRemoved;

    public event GridIndexCancelEventHandler BeforeRowRemoved;

    public event GridIndexCancelEventHandler RowSelectionChanging;

    public event GridIndexEventHandler RowSelectionChanged;

    public event GridIndexCancelEventHandler ColumnSelectionChanging;

    public event GridIndexEventHandler ColumnSelectionChanged;

    public event EventHandler SelectionStyleChanged;

    public event CancelCellEventHandler ActiveCellChanging;

    public event CellEventHandler ActiveCellChanged;

    public event CellFormatChangedEventHandler CellFormatChanged;

    public event CellFormatChangingEventHandler CellFormatChanging;

    public event EventHandler HeaderStyleChanged;

    public event EventHandler WholeGridSelectedChanged;

    public event CellEventHandler CellSelectionAnchorChanged;

    public event GridSelectionChangingEventHandler SelectionChanging;

    public event GridSelectionChangedEventHandler SelectionChanged;

    public event CellEventHandler CellRendererDataChanged;

    public event CellEventHandler CellButtonClicked;

    public event CellEventHandler CellCheckStateChanged;

    public event CellSelectedIndexEventHandler CellSelectedIndexChanged;

    public event CellSpanChangedEventHandler CellSpanChanged;

    public event GridIndexEventHandler RowVisibleChanged;

    public event GridIndexEventHandler ColumnVisibleChanged;

    public event CancelEventHandler DeletingSelectedCellText;

    public event EventHandler BeforeDeleteSelectedCellText;

    public event EventHandler DeletedSelectedCellText;

    protected virtual void OnDeletingSelectedCellText(CancelEventArgs e)
    {
      if (this.DeletingSelectedCellText == null)
        return;
      this.DeletingSelectedCellText((object) this, e);
    }

    protected virtual void OnBeforeDeleteSelectedCellText(EventArgs e)
    {
      if (this.BeforeDeleteSelectedCellText == null)
        return;
      this.BeforeDeleteSelectedCellText((object) this, e);
    }

    protected virtual void OnDeletedSelectedCellText(EventArgs e)
    {
      if (this.DeletedSelectedCellText == null)
        return;
      this.DeletedSelectedCellText((object) this, e);
    }

    protected virtual void OnCellActiveTextChanged(CellTextEventArgs e)
    {
      if (this.CellActiveTextChanged == null)
        return;
      this.CellActiveTextChanged((object) this, e);
    }

    protected virtual void OnRowVisibleChanged(GridIndexEventArgs e)
    {
      if (this.RowVisibleChanged == null)
        return;
      this.RowVisibleChanged((object) this, e);
    }

    protected virtual void OnColumnVisibleChanged(GridIndexEventArgs e)
    {
      if (this.ColumnVisibleChanged == null)
        return;
      this.ColumnVisibleChanged((object) this, e);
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

    protected virtual void OnCellRendererDataChanged(CellEventArgs args)
    {
      if (this.CellRendererDataChanged == null)
        return;
      this.CellRendererDataChanged((object) this, args);
    }

    protected virtual void OnSelectionChanging(GridSelectionChangingEventArgs args)
    {
      if (this.SelectionChanging == null)
        return;
      this.SelectionChanging((object) this, args);
    }

    protected virtual void OnSelectionChanged(GridSelectionChangedEventArgs args)
    {
      if (this.SelectionChanged == null)
        return;
      this.SelectionChanged((object) this, args);
    }

    protected virtual void OnCellSelectionAnchorChanged(CellEventArgs args)
    {
      if (this.CellSelectionAnchorChanged == null)
        return;
      this.CellSelectionAnchorChanged((object) this, args);
    }

    protected virtual void OnWholeGridSelectedChanged(EventArgs args)
    {
      if (this.WholeGridSelectedChanged == null)
        return;
      this.WholeGridSelectedChanged((object) this, args);
    }

    protected virtual void OnHeaderStyleChanged(EventArgs args)
    {
      if (this.HeaderStyleChanged == null)
        return;
      this.HeaderStyleChanged((object) this, args);
    }

    protected virtual void OnBeforeActiveCellChanged(CellEventArgs args)
    {
      if (this.BeforeActiveCellChanged == null)
        return;
      this.BeforeActiveCellChanged((object) this, args);
    }

    protected virtual void OnSizeChanged(GridSizeChangedEventArgs args)
    {
      if (this.SizeChanged == null)
        return;
      this.SizeChanged((object) this, args);
    }

    protected virtual void OnSizeChanging(GridSizeChangingEventArgs args)
    {
      if (this.SizeChanging == null)
        return;
      this.SizeChanging((object) this, args);
    }

    protected virtual void OnRowHeightChanging(RowHeightChangingEventArgs args)
    {
      if (this.RowHeightChanging == null)
        return;
      this.RowHeightChanging((object) this, args);
    }

    protected virtual void OnRowHeightChanged(RowHeightChangedEventArgs args)
    {
      if (this.RowHeightChanged == null)
        return;
      this.RowHeightChanged((object) this, args);
    }

    protected virtual void OnColumnWidthChanging(ColumnWidthChangingEventArgs args)
    {
      if (this.ColumnWidthChanging == null)
        return;
      this.ColumnWidthChanging((object) this, args);
    }

    protected virtual void OnColumnWidthChanged(ColumnWidthChangedEventArgs args)
    {
      if (this.ColumnWidthChanged == null)
        return;
      this.ColumnWidthChanged((object) this, args);
    }

    protected virtual void OnBeforeCellValidate(CellTextEventArgs args)
    {
      if (this.BeforeCellValidate == null)
        return;
      this.BeforeCellValidate((object) this, args);
    }

    protected virtual void OnCellTextChanged(CellTextEventArgs args)
    {
      if (this.CellTextChanged == null)
        return;
      this.CellTextChanged((object) this, args);
    }

    protected virtual void OnCellValueChanged(CellValueEventArgs args)
    {
      if (this.CellValueChanged == null)
        return;
      this.CellValueChanged((object) this, args);
    }

    protected virtual void OnCellTextChanging(CellTextChangingEventArgs args)
    {
      if (this.CellTextChanging == null)
        return;
      this.CellTextChanging((object) this, args);
    }

    protected virtual void OnCellValidateFailed(CellValidateFailedEventArgs args)
    {
      if (this.CellValidateFailed == null)
        return;
      this.CellValidateFailed((object) this, args);
    }

    protected virtual void OnCellValidateSucceeded(CellTextEventArgs args)
    {
      if (this.CellValidateSucceeded == null)
        return;
      this.CellValidateSucceeded((object) this, args);
    }

    protected virtual void OnCellValidatorChanged(CellValidatorChangedEventArgs args)
    {
      if (this.CellValidatorChanged == null)
        return;
      this.CellValidatorChanged((object) this, args);
    }

    protected virtual void OnCellValidatorChanging(CellValidatorChangingEventArgs args)
    {
      if (this.CellValidatorChanging == null)
        return;
      this.CellValidatorChanging((object) this, args);
    }

    protected virtual void OnCellRendererChanged(CellRendererChangedEventArgs args)
    {
      if (this.CellRendererChanged == null)
        return;
      this.CellRendererChanged((object) this, args);
    }

    protected virtual void OnCellRendererChanging(CellRendererChangingEventArgs args)
    {
      if (this.CellRendererChanging == null)
        return;
      this.CellRendererChanging((object) this, args);
    }

    protected virtual void OnColumnInserted(GridIndexEventArgs args)
    {
      if (this.ColumnInserted == null)
        return;
      this.ColumnInserted((object) this, args);
    }

    protected virtual void OnBeforeColumnRemoved(GridIndexCancelEventArgs args)
    {
      if (this.BeforeColumnRemoved == null)
        return;
      this.BeforeColumnRemoved((object) this, args);
    }

    protected virtual void OnColumnRemoved(GridIndexEventArgs args)
    {
      if (this.ColumnRemoved == null)
        return;
      this.ColumnRemoved((object) this, args);
    }

    protected virtual void OnRowInserted(GridIndexEventArgs args)
    {
      if (this.RowInserted == null)
        return;
      this.RowInserted((object) this, args);
    }

    protected virtual void OnBeforeRowRemoved(GridIndexCancelEventArgs args)
    {
      if (this.BeforeRowRemoved == null)
        return;
      this.BeforeRowRemoved((object) this, args);
    }

    protected virtual void OnRowRemoved(GridIndexEventArgs args)
    {
      if (this.RowRemoved == null)
        return;
      this.RowRemoved((object) this, args);
    }

    protected virtual void OnRowSelectionChanging(GridIndexCancelEventArgs args)
    {
      if (this.RowSelectionChanging == null)
        return;
      this.RowSelectionChanging((object) this, args);
    }

    protected virtual void OnRowSelectionChanged(GridIndexEventArgs args)
    {
      if (this.RowSelectionChanged == null)
        return;
      this.RowSelectionChanged((object) this, args);
    }

    protected virtual void OnColumnSelectionChanging(GridIndexCancelEventArgs args)
    {
      if (this.ColumnSelectionChanging == null)
        return;
      this.ColumnSelectionChanging((object) this, args);
    }

    protected virtual void OnColumnSelectionChanged(GridIndexEventArgs args)
    {
      if (this.ColumnSelectionChanged == null)
        return;
      this.ColumnSelectionChanged((object) this, args);
    }

    protected virtual void OnSelectionStyleChanged(EventArgs e)
    {
      if (this.SelectionStyleChanged == null)
        return;
      this.SelectionStyleChanged((object) this, e);
    }

    protected virtual void OnActiveCellChanging(CancelCellEventArgs args)
    {
      if (this.ActiveCellChanging == null)
        return;
      this.ActiveCellChanging((object) this, args);
    }

    protected virtual void OnActiveCellChanged(CellEventArgs args)
    {
      if (this.ActiveCellChanged == null)
        return;
      this.ActiveCellChanged((object) this, args);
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

    protected bool CanChangeSelection(Range newSelection)
    {
      GridSelectionChangingEventArgs args = new GridSelectionChangingEventArgs(this._Selection, newSelection);
      this.OnSelectionChanging(args);
      return !args.Cancel;
    }

    private void HandleCellsSizeChanged(object sender, GridSizeChangedEventArgs e)
    {
      this.Rows.EnsureCount(this.Cells.RowCount);
      this.Columns.EnsureCount(this.Cells.ColumnCount);
      if (this.HasColumnHeader && this.RowCount > 0)
      {
        this.Rows[0].Selectable = false;
        this.Rows[0].Resizable = false;
      }
      if (this.HasRowHeader && this.ColumnCount > 0)
      {
        this.Columns[0].Selectable = false;
        this.Columns[0].Resizable = false;
      }
      this.OnSizeChanged(e);
    }

    private void HandleCellsSizeChanging(object sender, GridSizeChangingEventArgs e)
    {
      this.OnSizeChanging(e);
      if (e.Cancel || !(this.ActiveCell != (Cell) null) || this.ActiveCell.Row < e.Rows && this.ActiveCell.Column < e.Columns)
        return;
      this.ActiveCell = (Cell) null;
    }

    private void HandleRowHeightChanged(object sender, RowHeightChangedEventArgs e) => this.OnRowHeightChanged(e);

    private void HandleColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e) => this.OnColumnWidthChanged(e);

    private void HandleRowHeightChanging(object sender, RowHeightChangingEventArgs e) => this.OnRowHeightChanging(e);

    private void HandleColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e) => this.OnColumnWidthChanging(e);

    private void HandleBeforeCellValidate(object sender, CellTextEventArgs e) => this.OnBeforeCellValidate(e);

    private void HandleCellValueChanged(object sender, CellValueEventArgs e) => this.OnCellValueChanged(e);

    private void HandleCellTextChanged(object sender, CellTextEventArgs e)
    {
      this.DoCellActiveTextChanged(e.Cell);
      this.OnCellTextChanged(e);
    }

    private void HandleCellTextChanging(object sender, CellTextChangingEventArgs e) => this.OnCellTextChanging(e);

    private void HandleCellValidateFailed(object sender, CellValidateFailedEventArgs e) => this.OnCellValidateFailed(e);

    private void HandleCellValidateSucceeded(object sender, CellTextEventArgs e) => this.OnCellValidateSucceeded(e);

    private void HandleCellValidatorChanged(object sender, CellValidatorChangedEventArgs e) => this.OnCellValidatorChanged(e);

    private void HandleCellValidatorChanging(object sender, CellValidatorChangingEventArgs e) => this.OnCellValidatorChanging(e);

    private void HandleRowSelectionChanged(object sender, GridIndexEventArgs e)
    {
      if (!this.Rows.Updating)
      {
        if (this.Rows[e.Index].Selected)
          this.SelectedRows.Add(this.Rows[e.Index]);
        else
          this.SelectedRows.Remove(this.Rows[e.Index]);
      }
      if (!this.Rows[e.Index].Selected)
        this.WholeGridSelected = false;
      this.OnRowSelectionChanged(e);
    }

    private void HandleRowSelectionChanging(object sender, GridIndexCancelEventArgs e) => this.OnRowSelectionChanging(e);

    private void HandleColumnSelectionChanged(object sender, GridIndexEventArgs e)
    {
      if (!this.Columns.Updating)
      {
        if (this.Columns[e.Index].Selected)
          this.SelectedColumns.Add(this.Columns[e.Index]);
        else
          this.SelectedColumns.Remove(this.Columns[e.Index]);
      }
      if (!this.Columns[e.Index].Selected)
        this.WholeGridSelected = false;
      this.OnColumnSelectionChanged(e);
    }

    private void HandleColumnSelectionChanging(object sender, GridIndexCancelEventArgs e) => this.OnColumnSelectionChanging(e);

    private void HandleCellRendererChanged(object sender, CellRendererChangedEventArgs e) => this.OnCellRendererChanged(e);

    private void HandleCellRendererChanging(object sender, CellRendererChangingEventArgs e) => this.OnCellRendererChanging(e);

    private void HandleCellFormatChanged(object sender, CellFormatChangedEventArgs e) => this.OnCellFormatChanged(e);

    private void HandleCellFormatChanging(object sender, CellFormatChangingEventArgs e) => this.OnCellFormatChanging(e);

    private void HandleCellRendererDataChanged(object sender, CellEventArgs e) => this.OnCellRendererDataChanged(e);

    private void HandleCellButtonClicked(object sender, CellEventArgs e) => this.OnCellButtonClicked(e);

    private void HandleCellCheckStateChanged(object sender, CellEventArgs e) => this.OnCellCheckStateChanged(e);

    private void HandleCellSpanChanged(object sender, CellSpanChangedEventArgs e) => this.OnCellSpanChanged(e);

    private void HandleRowVisibleChanged(object sender, GridIndexEventArgs e) => this.OnRowVisibleChanged(e);

    private void HandleColumnVisibleChanged(object sender, GridIndexEventArgs e) => this.OnColumnVisibleChanged(e);

    private void HandleCellSelectedIndexChanged(object sender, CellSelectedIndexEventArgs e) => this.OnCellSelectedIndexChanged(e);
  }
}
