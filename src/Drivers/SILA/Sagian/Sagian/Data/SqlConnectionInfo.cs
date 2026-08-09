 
using Sagian.Serialization;
using Sagian.TestingFramework;
using System;
using System.Data.SqlClient;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class SqlConnectionInfo
  {
    [DefaultTo("")]
    private string _Server = "";
    [DefaultTo("")]
    private string _Database = "";
    [DefaultTo("")]
    private string _CustomConnectionString = "";

    public SqlConnectionInfo(string server, string database)
    {
      this._Server = server;
      this._Database = database;
    }

    public SqlConnectionInfo(string customConnectionString) => this._CustomConnectionString = customConnectionString;

    public string Server
    {
      get => this._Server;
      set => this._Server = value;
    }

    public string Database
    {
      get => this._Database;
      set => this._Database = value;
    }

    public string CustomConnectionString
    {
      get => this._CustomConnectionString;
      set => this._CustomConnectionString = value;
    }

    public override bool Equals(object obj)
    {
      if (!(obj is SqlConnectionInfo))
        return base.Equals(obj);
      SqlConnectionInfo sqlConnectionInfo = (SqlConnectionInfo) obj;
      return string.Compare(this._Server, sqlConnectionInfo._Server, true) == 0 && string.Compare(this._Database, sqlConnectionInfo._Database, true) == 0;
    }

    public override int GetHashCode() => (this._Server + "." + this._Database).ToLower().GetHashCode();

    public override string ToString() => this._Server + "." + this._Database;

    public virtual string BuildConnnectionString(string appName) => this.CustomConnectionString != "" && this.CustomConnectionString != null ? this.CustomConnectionString : SqlUtilities.BuildConnectionString(this._Server, this._Database, appName);

    public virtual SqlConnection OpenConnectionObject(string appName)
    {
      SqlConnection sqlConnection = new SqlConnection(this.BuildConnnectionString(appName));
      sqlConnection.Open();
      return sqlConnection;
    }

    public SqlConnection OpenConnectionObject() => this.OpenConnectionObject(SqlUtilities.DefaultApplicationName);
  }
}
