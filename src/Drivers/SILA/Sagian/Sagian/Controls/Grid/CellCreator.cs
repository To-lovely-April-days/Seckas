
// Type: Sagian.Controls.Grid.CellCreator




using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public abstract class CellCreator
  {
    public abstract CellInternals CreateCell(int row, int column);

    public abstract void AfterCellCreated(CellInternals cell);
  }
}
