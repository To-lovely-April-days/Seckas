
 
using Sagian.TestingFramework;
using System;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Threading;
using Utilities;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class DatabaseEnumerator : IDisposable
  {
    private SyncWindow syncWin;
    private StringCollection _DatabaseNames;
    private bool _IsRunning = false;
    private string _ApplicationName;

    public event DatabaseEnumeratorEventHandler DatabaseFound;

    public event DatabaseEnumeratorErrorEventHandler Error;

    public event DatabaseEnumeratorFinishedEventHandler Finished;

    public event AcceptDatabaseEventHandler AcceptDatabase;

    public DatabaseEnumerator()
      : this(SqlUtilities.DefaultApplicationName)
    {
    }

    public DatabaseEnumerator(string applicationName)
    {
      this.syncWin = new SyncWindow();
      this._DatabaseNames = new StringCollection();
      this._ApplicationName = applicationName;
    }

    public void Dispose()
    {
      if (this.syncWin == null)
        return;
      this.syncWin.Dispose();
      this.syncWin = (SyncWindow) null;
    }

    public StringCollection DatabaseNames => this._DatabaseNames;

    public bool IsRunning => this._IsRunning;

    protected virtual void OnDatabaseFound(DatabaseEnumeratorEventArgs args)
    {
      if (this.DatabaseFound == null)
        return;
      if (this.syncWin.InvokeRequired)
        this.syncWin.BeginInvoke((Delegate) this.DatabaseFound, (object) this, (object) args);
      else
        this.DatabaseFound((object) this, args);
    }

    protected virtual void OnError(DatabaseEnumeratorErrorEventArgs args)
    {
      if (this.Error == null)
        return;
      if (this.syncWin.InvokeRequired)
        this.syncWin.BeginInvoke((Delegate) this.Error, (object) this, (object) args);
      else
        this.Error((object) this, args);
    }

    protected virtual void OnFinished(DatabaseEnumeratorFinishedEventArgs args)
    {
      if (this.Finished == null)
        return;
      if (this.syncWin.InvokeRequired)
        this.syncWin.BeginInvoke((Delegate) this.Finished, (object) this, (object) args);
      else
        this.Finished((object) this, args);
    }

    protected virtual void OnAcceptDatabase(AcceptDatabaseEventArgs args)
    {
      if (this.AcceptDatabase == null)
        return;
      if (this.syncWin.InvokeRequired)
        this.syncWin.Invoke((Delegate) this.AcceptDatabase, (object) this, (object) args);
      else
        this.AcceptDatabase((object) this, args);
    }

    public void Clear()
    {
      this.syncWin.Reset();
      this._DatabaseNames.Clear();
    }

    public void RunAsynchronously(string serverName)
    {
      this._IsRunning = true;
      ThreadPool.QueueUserWorkItem(new WaitCallback(this.RunInternal), (object) serverName);
    }

    public void Run(string serverName) => this.RunInternal((object) serverName);

    private void RunInternal(object obj)
    {
      string serverName = (string) obj;
      this._DatabaseNames.Clear();
      try
      {
        SqlConnection sqlConnection = new SqlConnection(SqlUtilities.BuildConnectionString(serverName, "master", this._ApplicationName));
        sqlConnection.Open();
        try
        {
          StringCollection stringCollection = new StringCollection();
          SqlDataReader sqlDataReader = new SqlCommand("exec sp_helpdb", sqlConnection).ExecuteReader();
          try
          {
            while (sqlDataReader.Read())
            {
              string str = (string) sqlDataReader["name"];
              stringCollection.Add(str);
            }
          }
          finally
          {
            sqlDataReader.Close();
          }
          foreach (string dbName in stringCollection)
          {
            AcceptDatabaseEventArgs args = new AcceptDatabaseEventArgs(sqlConnection, serverName, dbName);
            this.OnAcceptDatabase(args);
            if (args.Accept)
            {
              this._DatabaseNames.Add(dbName);
              this.OnDatabaseFound(new DatabaseEnumeratorEventArgs(serverName, dbName));
            }
          }
        }
        finally
        {
          sqlConnection.Close();
        }
        this.OnFinished(new DatabaseEnumeratorFinishedEventArgs(true));
      }
      catch (Exception ex)
      {
        this.OnError(new DatabaseEnumeratorErrorEventArgs(ex));
        this.OnFinished(new DatabaseEnumeratorFinishedEventArgs(false));
      }
      finally
      {
        this._IsRunning = false;
      }
    }
  }
}
