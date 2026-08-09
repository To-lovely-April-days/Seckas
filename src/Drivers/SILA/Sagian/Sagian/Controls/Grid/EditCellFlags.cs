
// Type: Sagian.Controls.Grid.EditCellFlags




using System;

namespace Sagian.Controls.Grid
{
  [Flags]
  public enum EditCellFlags
  {
    None = 0,
    F2 = 1,
    SingleClick = 2,
    DoubleClick = 4,
    Typing = 8,
    Default = Typing | DoubleClick | F2, // 0x0000000D
  }
}
