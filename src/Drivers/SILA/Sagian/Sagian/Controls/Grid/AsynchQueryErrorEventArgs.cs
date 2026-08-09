
// Type: Sagian.Controls.Grid.AsynchQueryErrorEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class AsynchQueryErrorEventArgs : EventArgs
  {
    private Exception _Exception;

    public Exception Exception => this._Exception;

    public AsynchQueryErrorEventArgs(Exception ex) => this._Exception = ex;
  }
}
