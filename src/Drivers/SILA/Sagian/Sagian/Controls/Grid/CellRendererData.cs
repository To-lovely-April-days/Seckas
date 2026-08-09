
// Type: Sagian.Controls.Grid.CellRendererData




using System;

namespace Sagian.Controls.Grid
{
  public class CellRendererData
  {
    private Cell _Cell;

    public Cell Cell => this._Cell;

    public CellRendererData(Cell cell) => this._Cell = cell;

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    protected void NotifyDataChanged() => this.OnChanged(EventArgs.Empty);

    public virtual object GetCellValue(Cell cell) => (object) cell.Text;

    public virtual void SetCellValue(Cell cell, object value)
    {
      if (value == null)
        cell.Text = "";
      else
        cell.Text = value.ToString();
    }

    public virtual void OnCellTextChanged(Cell cell)
    {
    }

    public virtual void OnCellMoved(Cell newLocation) => this._Cell = newLocation;

    public CellRendererData()
    {
    }
  }
}
