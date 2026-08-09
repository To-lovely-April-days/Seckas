
// Type: Sagian.Controls.Grid.GridSelectionChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class GridSelectionChangingEventArgs : GridSelectionChangedEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public GridSelectionChangingEventArgs(Range oldSelection, Range newSelection)
      : base(oldSelection, newSelection)
    {
    }
  }
}
