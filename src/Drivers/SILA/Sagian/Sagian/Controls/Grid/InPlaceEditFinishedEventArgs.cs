
// Type: Sagian.Controls.Grid.InPlaceEditFinishedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class InPlaceEditFinishedEventArgs : EventArgs
  {
    private bool _AcceptChanges;

    public bool AcceptChanges => this._AcceptChanges;

    public InPlaceEditFinishedEventArgs(bool acceptChanges) => this._AcceptChanges = acceptChanges;
  }
}
