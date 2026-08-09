 

using Sagian.TestingFramework;
using System;
using System.Data.SqlClient;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class AcceptDatabaseEventArgs : DatabaseEnumeratorEventArgs
  {
    private SqlConnection _Conn;
    private bool _Accept = true;

    public AcceptDatabaseEventArgs(SqlConnection conn, string serverName, string dbName)
      : base(serverName, dbName)
    {
      this._Conn = conn;
    }

    public bool ContainsTable(string tableName)
    {
      string cmdText = string.Format("\r\nselect count(*)\r\nfrom [{0}].information_schema.tables\r\nwhere table_name = '{1}'\r\n", (object) this.DatabaseName, (object) tableName);
      try
      {
        using (SqlCommand sqlCommand = new SqlCommand(cmdText, this.Connection))
        {
          sqlCommand.CommandTimeout = 0;
          return Convert.ToInt32(sqlCommand.ExecuteScalar()) > 0;
        }
      }
      catch
      {
        return false;
      }
    }

    public SqlConnection Connection => this._Conn;

    public bool Accept
    {
      get => this._Accept;
      set => this._Accept = value;
    }
  }
}
