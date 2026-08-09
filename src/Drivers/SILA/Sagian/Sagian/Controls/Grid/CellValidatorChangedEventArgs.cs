
// Type: Sagian.Controls.Grid.CellValidatorChangedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class CellValidatorChangedEventArgs : EventArgs
  {
    private CellValidator _NewValidator;
    private Cell _Cell;

    public CellValidator NewValidator => this._NewValidator;

    public Cell Cell => this._Cell;

    public CellValidatorChangedEventArgs(Cell cell, CellValidator newValidator)
    {
      this._Cell = cell;
      this._NewValidator = newValidator;
    }
  }
}
