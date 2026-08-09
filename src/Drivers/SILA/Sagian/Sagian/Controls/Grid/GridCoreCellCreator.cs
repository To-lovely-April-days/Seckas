
// Type: Sagian.Controls.Grid.GridCoreCellCreator




using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class GridCoreCellCreator : CellCreator
  {
    private GridCore Core;

    public GridCoreCellCreator(GridCore core) => this.Core = core;

    public override CellInternals CreateCell(int row, int column) => new CellInternals(this.Core, row, column);

    public override void AfterCellCreated(CellInternals cell) => this.PopulateCellFormatting(cell);

    public virtual void PopulateCellFormatting(CellInternals cell)
    {
      CellTemplate baseTemplate = this.Core.GetBaseTemplate(cell.Row, cell.Column);
      cell.ApplyTemplate(baseTemplate);
    }
  }
}
