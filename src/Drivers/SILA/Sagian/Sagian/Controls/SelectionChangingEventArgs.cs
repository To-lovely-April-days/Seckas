
// Type: Sagian.Controls.SelectionChangingEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class SelectionChangingEventArgs : EventArgs
  {
    private int _RowStart;
    private int _RowEnd;
    private int _ColumnStart;
    private int _ColumnEnd;
    private Platemap _NewSelection;
    private SelectionMode _SelectionMode;

    public SelectionChangingEventArgs(
      int rowStart,
      int rowEnd,
      int columnStart,
      int columnEnd,
      Platemap newSelection,
      SelectionMode selectionMode)
    {
      this._RowStart = rowStart;
      this._RowEnd = rowEnd;
      this._ColumnStart = columnStart;
      this._ColumnEnd = columnEnd;
      this._NewSelection = newSelection;
      this._SelectionMode = selectionMode;
    }

    public int RowStart => this._RowStart;

    public int RowEnd => this._RowEnd;

    public int ColumnStart => this._ColumnStart;

    public int ColumnEnd => this._ColumnEnd;

    public Platemap NewSelection => this._NewSelection;

    public SelectionMode SelectionMode => this._SelectionMode;
  }
}
