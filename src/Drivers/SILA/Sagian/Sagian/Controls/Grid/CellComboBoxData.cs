
// Type: Sagian.Controls.Grid.CellComboBoxData




using System;

namespace Sagian.Controls.Grid
{
  public class CellComboBoxData : CellRendererData, ISupportChoiceList
  {
    private CellChoiceList _Items = new CellChoiceList();
    private int _SelectedIndex = -1;

    public CellComboBoxData(Cell cell)
      : base(cell)
    {
    }

    public CellChoiceList Items
    {
      get => this._Items;
      set
      {
        this._Items = value;
        this._SelectedIndex = value.IndexOf(this.Cell.Text);
        this.NotifyDataChanged();
      }
    }

    public int SelectedIndex
    {
      get => this._SelectedIndex;
      set
      {
        int index = Math.Min(Math.Max(value, -1), this.Items.Count - 1);
        if (this._SelectedIndex == index)
          return;
        this._SelectedIndex = index;
        if (this._SelectedIndex >= 0)
          this.Cell.Text = this.Items[this._SelectedIndex].ToString();
        else
          this.Cell.Text = "";
        this.Cell.EnsureCellExists().FireCellSelectedIndexChanged(index);
        this.NotifyDataChanged();
      }
    }

    public string SelectedValue
    {
      get => this.SelectedIndex < 0 || this.SelectedIndex >= this.Items.Count ? string.Empty : this.Items[this.SelectedIndex];
      set
      {
        if (value == null)
          this.SelectedIndex = -1;
        else
          this.SelectedIndex = this.Items.IndexOf(value);
      }
    }

    public override object GetCellValue(Cell cell) => this.SelectedIndex < 0 ? cell.Value : (object) this.SelectedValue;

    public override void SetCellValue(Cell cell, object value) => this.SelectedValue = value.ToString();

    public override void OnCellTextChanged(Cell cell)
    {
      base.OnCellTextChanged(cell);
      this._SelectedIndex = this.Items.IndexOf(cell.Text);
      this.NotifyDataChanged();
    }
  }
}
