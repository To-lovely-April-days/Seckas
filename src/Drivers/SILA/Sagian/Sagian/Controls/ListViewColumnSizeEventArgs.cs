
// Type: Sagian.Controls.ListViewColumnSizeEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ListViewColumnSizeEventArgs : EventArgs
  {
    public readonly int ColumnIndex;
    public readonly int ClientWidth;
    public double PercentWidth;
    public int ColumnWidth;
    public bool UsePercent;

    public ListViewColumnSizeEventArgs(int width, int colIndex, double percent, int currentWidth)
    {
      this.ColumnIndex = colIndex;
      this.PercentWidth = percent;
      this.ColumnWidth = currentWidth;
      this.ClientWidth = width;
      this.UsePercent = true;
    }
  }
}
