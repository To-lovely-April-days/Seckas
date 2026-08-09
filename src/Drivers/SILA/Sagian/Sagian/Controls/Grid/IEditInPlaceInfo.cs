
// Type: Sagian.Controls.Grid.IEditInPlaceInfo




using System.Drawing;

namespace Sagian.Controls.Grid
{
  public interface IEditInPlaceInfo
  {
    EditCellFlags Reason { get; }

    Point MouseDownAt { get; }

    char KeyPressed { get; }
  }
}
