
// Type: Sagian.Controls.Grid.SelectionStyle




using System;

namespace Sagian.Controls.Grid
{
  [Flags]
  public enum SelectionStyle
  {
    None = 0,
    Cells = 1,
    Rows = 2,
    Columns = 4,
    WholeGrid = 8,
    All = WholeGrid | Columns | Rows | Cells, // 0x0000000F
  }
}
