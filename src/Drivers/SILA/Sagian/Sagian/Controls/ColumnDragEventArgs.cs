
// Type: Sagian.Controls.ColumnDragEventArgs




using Sagian.TestingFramework;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ColumnDragEventArgs : CancelEventArgs
  {
    private int _Column;

    public int Column => this._Column;

    public ColumnDragEventArgs(int column) => this._Column = column;
  }
}
