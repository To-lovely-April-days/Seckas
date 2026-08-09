 

using Sagian.TestingFramework;
using System;
using System.Data;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class QueryDataEventArgs : EventArgs
  {
    private IDataRecord _Reader;
    private SqlQueryHandle _Handle;

    public QueryDataEventArgs(IDataRecord reader, SqlQueryHandle handle)
    {
      this._Reader = reader;
      this._Handle = handle;
    }

    public IDataRecord Reader => this._Reader;

    public SqlQueryHandle Handle => this._Handle;
  }
}
