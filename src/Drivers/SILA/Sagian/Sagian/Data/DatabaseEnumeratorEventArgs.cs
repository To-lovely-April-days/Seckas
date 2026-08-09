 
using Sagian.TestingFramework;
using System;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class DatabaseEnumeratorEventArgs : EventArgs
  {
    private string _DatabaseName;
    private string _ServerName;

    public DatabaseEnumeratorEventArgs(string serverName, string dbName)
    {
      this._ServerName = serverName;
      this._DatabaseName = dbName;
    }

    public string DatabaseName => this._DatabaseName;

    public string ServerName => this._ServerName;
  }
}
