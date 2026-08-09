
// Type: Sagian.Controls.Grid.AutoFilterGridDataManager




using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  public class AutoFilterGridDataManager : GridDataManagerBase
  {
    private bool AssignedRowTemplate = false;
    private bool _CaseSensitive = false;
    private int _AutoFilterRow = 1;
    private string _AllText = "(All)";
    private IntegerCollection _NonAutoFilterColumns = new IntegerCollection();

    public AutoFilterGridDataManager()
      : this((IContainer) null)
    {
    }

    public AutoFilterGridDataManager(IContainer container)
      : base(container)
    {
    }

    protected override void UpdateGridState()
    {
      if (this.Owner == null)
        return;
      this.UpdateChoiceLists();
      this.UpdateRowStates();
    }

    protected void UpdateRowStates()
    {
      for (int firstDataRow = this.Owner.Core.FirstDataRow; firstDataRow < this.Owner.Core.RowCount; ++firstDataRow)
      {
        if (firstDataRow != this.AutoFilterRow)
          this.Owner.Rows[firstDataRow].Visible = this.RowMatchesFilter(firstDataRow);
        else
          this.Owner.Rows[firstDataRow].Visible = true;
      }
    }

    protected bool RowMatchesFilter(int rowIndex)
    {
      for (int firstDataColumn = this.Owner.Core.FirstDataColumn; firstDataColumn < this.Owner.Core.ColumnCount; ++firstDataColumn)
      {
        if (!this.NonAutoFilterColumns.Contains(firstDataColumn) && this.Owner.Cells[this.AutoFilterRow, firstDataColumn].RendererData is CellComboBoxData rendererData && rendererData.SelectedIndex > 0 && string.Compare(this.Owner.Cells[this.AutoFilterRow, firstDataColumn].Text, this.Owner.Cells[rowIndex, firstDataColumn].Text, !this.CaseSensitive) != 0)
          return false;
      }
      return true;
    }

    protected void UpdateChoiceLists()
    {
      for (int firstDataColumn = this.Owner.Core.FirstDataColumn; firstDataColumn < this.Owner.Core.ColumnCount; ++firstDataColumn)
      {
        if (!this.NonAutoFilterColumns.Contains(firstDataColumn))
        {
          CellChoiceList cellChoiceList = new CellChoiceList();
          cellChoiceList.CaseSensitive = this.CaseSensitive;
          cellChoiceList.Add(this.AllText);
          ICellIterator cellIterator = (ICellIterator) this.Owner.Cells.IterateAcrossColumn(firstDataColumn, this.Owner.Core.FirstDataRow, this.Owner.Core.RowCount - 1);
          while (cellIterator.MoveNext())
          {
            if (cellIterator.Current.Row != this.AutoFilterRow)
            {
              string formattedText = cellIterator.Current.FormattedText;
              if (!cellChoiceList.Contains(formattedText) && formattedText != string.Empty)
                cellChoiceList.Add(formattedText);
            }
          }
          if (this.Owner.Cells[this.AutoFilterRow, firstDataColumn].RendererData is CellComboBoxData)
            this.Owner.Cells[this.AutoFilterRow, firstDataColumn].ChoiceList = cellChoiceList;
        }
      }
    }

    protected override void OnSizeChanged(int rows, int columns)
    {
      base.OnSizeChanged(rows, columns);
      this.DoUpdates();
    }

    protected override void OnCellTextChanged(Cell cell, string oldValue)
    {
      base.OnCellTextChanged(cell, oldValue);
      this.DoUpdates();
    }

    protected override void OnGridLoad()
    {
      base.OnGridLoad();
      this.AssignRowTemplate();
    }

    protected override void OnOwnerChanged()
    {
      base.OnOwnerChanged();
      this.AssignRowTemplate();
    }

    protected CellTemplate CreateAutoFilterTemplate() => new CellTemplate(this.Owner.Core.DefaultTemplate)
    {
      Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(), false, false, CellButtonStyle.System),
      TextAssigner = new CellTextFunction(this.GetAutoFilterInitialText)
    };

    private string GetAutoFilterInitialText(Cell cell) => this.NonAutoFilterColumns.Contains(cell.Column) ? "" : this.AllText;

    private void AssignRowTemplate()
    {
      if (!this.AssignedRowTemplate)
        this.Owner.Core.RowTemplates[this.AutoFilterRow] = this.CreateAutoFilterTemplate();
      this.AssignedRowTemplate = true;
    }

    [DefaultValue(false)]
    public bool CaseSensitive
    {
      get => this._CaseSensitive;
      set
      {
        if (this._CaseSensitive == value)
          return;
        this._CaseSensitive = value;
        if (this.Owner == null)
          return;
        this.DoUpdates();
      }
    }

    [DefaultValue(1)]
    public int AutoFilterRow
    {
      get => this._AutoFilterRow;
      set
      {
        if (this._AutoFilterRow == value)
          return;
        this.Owner.Core.RowTemplates[this._AutoFilterRow] = new CellTemplate(this.Owner.Core.DefaultTemplate);
        if (this.Owner != null)
          this.Owner.Cells.ResetRow(this._AutoFilterRow);
        this._AutoFilterRow = value;
        this.Owner.Core.RowTemplates[this._AutoFilterRow] = this.CreateAutoFilterTemplate();
        if (this.Owner != null)
          this.Owner.Cells.ResetRow(this._AutoFilterRow);
        if (this.Owner == null)
          return;
        this.DoUpdates();
      }
    }

    [DefaultValue("(All)")]
    public string AllText
    {
      get => this._AllText;
      set
      {
        if (!(this._AllText != value))
          return;
        this._AllText = value;
        this.DoUpdates();
      }
    }

    public IntegerCollection NonAutoFilterColumns
    {
      get => this._NonAutoFilterColumns;
      set
      {
        this._NonAutoFilterColumns = value;
        this.DoUpdates();
      }
    }
  }
}
