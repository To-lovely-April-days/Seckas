 

using Sagian.TestingFramework;
using System;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class QueryStartedEventArgs : EventArgs
  {
    private SqlQueryHandle _Handle;

    public QueryStartedEventArgs(SqlQueryHandle handle) => this._Handle = handle;

    public SqlQueryHandle Handle => this._Handle;
  }
}
