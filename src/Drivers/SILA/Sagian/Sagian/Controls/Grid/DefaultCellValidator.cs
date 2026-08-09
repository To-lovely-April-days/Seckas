
// Type: Sagian.Controls.Grid.DefaultCellValidator




using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class DefaultCellValidator : CellValidator
  {
    public static readonly DefaultCellValidator Value = new DefaultCellValidator();

    protected DefaultCellValidator()
    {
    }

    public override bool IsValidText(Cell cell, string text, ref string error) => true;
  }
}
