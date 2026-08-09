 
using Sagian.TestingFramework;
using System;
using System.Data.SqlClient;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class QueryErrorEventArgs : EventArgs
  {
    private SqlException _Exception;

    public QueryErrorEventArgs(SqlException ex) => this._Exception = ex;

    public SqlException Exception => this._Exception;

    public string Message => this._Exception.Message;
  }
}
