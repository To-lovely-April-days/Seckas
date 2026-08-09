 

using Sagian.TestingFramework;
using System.Data;
using System.Data.SqlClient;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class SqlQueryHandle
  {
    private SqlCommand _Command;
    private SqlConnection _Conn;
    private bool _IsCancelling = false;
    private bool _OwnsConnection = false;
    private object _Tag;

    internal SqlQueryHandle(string appName, SqlConnectionInfo connInfo, string sql)
    {
      this._OwnsConnection = true;
      this._Conn = connInfo.OpenConnectionObject(appName);
      this._Command = new SqlCommand(sql, this._Conn);
      this._Command.CommandTimeout = 0;
    }

    internal SqlQueryHandle(SqlConnection conn, string sql)
    {
      this._Conn = conn;
      this._Command = new SqlCommand(sql, this._Conn);
      this._Command.CommandTimeout = 0;
    }

    internal SqlQueryHandle(SqlCommand command)
    {
      this._Conn = command.Connection;
      this._Command = command;
    }

    public void Cancel()
    {
      this._IsCancelling = true;
      if (this._Command == null || this._Command.Connection.State == ConnectionState.Closed)
        return;
      this._Command.Cancel();
    }

    public bool IsCancelling => this._IsCancelling;

    public bool OwnsConnection => this._OwnsConnection;

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    internal SqlCommand Command
    {
      get => this._Command;
      set => this._Command = value;
    }

    internal SqlConnection Conn => this._Conn;
  }
}
