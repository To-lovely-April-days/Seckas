
// Type: Sagian.Controls.Grid.GridSelectionChangedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class GridSelectionChangedEventArgs : EventArgs
  {
    private Range _NewSelection;
    private Range _OldSelection;

    public Range NewSelection => this._NewSelection;

    public Range OldSelection => this._OldSelection;

    public GridSelectionChangedEventArgs(Range oldSelection, Range newSelection)
    {
      this._NewSelection = newSelection;
      this._OldSelection = oldSelection;
    }
  }
}
