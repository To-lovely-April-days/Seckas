
// Type: Sagian.Controls.Grid.CellCheckBoxData




using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellCheckBoxData : CellRendererData, ISupportCheckState
  {
    private CheckState _CheckState = CheckState.Unchecked;

    public CellCheckBoxData(Cell cell)
      : base(cell)
    {
    }

    public CheckState CheckState
    {
      get => this._CheckState;
      set
      {
        if (this._CheckState == value)
          return;
        this._CheckState = value;
        this.NotifyDataChanged();
        this.Cell.EnsureCellExists();
        this.Cell.Internals.FireCellCheckStateChanged();
      }
    }

    public bool Checked => this.CheckState == CheckState.Checked;

    public override object GetCellValue(Cell cell) => (object) this.CheckState;

    public override void SetCellValue(Cell cell, object value)
    {
      switch (value)
      {
        case bool flag:
          this.CheckState = flag ? CheckState.Checked : CheckState.Unchecked;
          break;
        case CheckState checkState:
          this.CheckState = checkState;
          break;
      }
    }

    public CheckState NextCheckState(bool triState)
    {
      if (triState)
      {
        switch (this.CheckState)
        {
          case CheckState.Unchecked:
            return CheckState.Indeterminate;
          case CheckState.Checked:
            return CheckState.Unchecked;
          case CheckState.Indeterminate:
            return CheckState.Checked;
          default:
            return CheckState.Unchecked;
        }
      }
      else
        return !this.Checked ? CheckState.Checked : CheckState.Unchecked;
    }
  }
}
