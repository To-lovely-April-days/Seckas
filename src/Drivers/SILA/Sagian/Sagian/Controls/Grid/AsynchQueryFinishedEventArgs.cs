
// Type: Sagian.Controls.Grid.AsynchQueryFinishedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class AsynchQueryFinishedEventArgs : EventArgs
  {
    private bool _Success;

    public bool Success => this._Success;

    public AsynchQueryFinishedEventArgs(bool success) => this._Success = success;
  }
}
