
// Type: Sagian.Controls.Edges




using System;

namespace Sagian.Controls
{
  [Flags]
  public enum Edges
  {
    Left = 1,
    Top = 2,
    Right = 4,
    Bottom = 8,
    All = Bottom | Right | Top | Left, // 0x0000000F
    BottomRight = Bottom | Right, // 0x0000000C
    TopLeft = Top | Left, // 0x00000003
  }
}
