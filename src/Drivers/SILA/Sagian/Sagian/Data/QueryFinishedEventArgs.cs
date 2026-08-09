 

using Sagian.TestingFramework;
using System;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class QueryFinishedEventArgs : EventArgs
  {
    private QueryFinishState _FinishState;
    private SqlQueryHandle _Handle;

    public QueryFinishedEventArgs(QueryFinishState finishState, SqlQueryHandle handle)
    {
      this._FinishState = finishState;
      this._Handle = handle;
    }

    public QueryFinishState FinishState => this._FinishState;

    public SqlQueryHandle Handle => this._Handle;
  }
}
