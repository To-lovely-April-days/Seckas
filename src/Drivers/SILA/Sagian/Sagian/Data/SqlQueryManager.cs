 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Utilities;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class SqlQueryManager : IDisposable
  {
    //private SyncWindow _SyncWin;
    private ArrayList _RunningQueries = new ArrayList();
    private Queue _QueryQueue = new Queue();
    private string _ApplicationName;

    public SqlQueryManager()
      : this(SqlUtilities.DefaultApplicationName)
    {
    }

    public SqlQueryManager(string appName)
    {
      //this._SyncWin = new SyncWindow();
      this._ApplicationName = appName;
    }

    public void Dispose()
    {
      this.QueryStarted = (QueryStartedEventHandler) null;
      this.QueryFailed = (QueryErrorEventHandler) null;
      this.QueryData = (QueryDataEventHandler) null;
      this.QueryFinished = (QueryFinishedEventHandler) null;
      //if (this._SyncWin == null)
      //  return;
      //this._SyncWin.Dispose();
      //this._SyncWin = (SyncWindow) null;
    }

    public bool IsRunning => this._RunningQueries.Count > 0;

    public string ApplicationName => this._ApplicationName;

    public event QueryStartedEventHandler QueryStarted;

    public event QueryErrorEventHandler QueryFailed;

    public event QueryDataEventHandler QueryData;

    public event QueryFinishedEventHandler QueryFinished;

    protected virtual void OnQueryStarted(SqlQueryHandle handle)
    {
      if (this.QueryStarted == null)
        return;
      //if (this._SyncWin.InvokeRequired)
      //  this._SyncWin.Invoke((Delegate) this.QueryStarted, (object) this, (object) new QueryStartedEventArgs(handle));
      //else
        this.QueryStarted((object) this, new QueryStartedEventArgs(handle));
    }

    protected virtual void OnQueryData(IDataRecord reader, SqlQueryHandle handle)
    {
      if (this.QueryData == null || handle.IsCancelling)
        return;
      //if (this._SyncWin.InvokeRequired)
      //  this._SyncWin.Invoke((Delegate) this.QueryData, (object) this, (object) new QueryDataEventArgs(reader, handle));
      //else
        this.QueryData((object) this, new QueryDataEventArgs(reader, handle));
    }

    protected virtual void OnQueryFailed(SqlException ex)
    {
      if (this.QueryFailed == null)
        return;
      //if (this._SyncWin.InvokeRequired)
      //  this._SyncWin.Invoke((Delegate) this.QueryFailed, (object) this, (object) new QueryErrorEventArgs(ex));
      //else
        this.QueryFailed((object) this, new QueryErrorEventArgs(ex));
    }

    protected virtual void OnQueryFinished(QueryFinishState finishState, SqlQueryHandle handle)
    {
      //if (this._SyncWin.InvokeRequired)
      //  this._SyncWin.Invoke((Delegate) new QueryFinishedEventHandler(this.HandleQueryFinished), (object) this, (object) new QueryFinishedEventArgs(finishState, handle));
      //else
        this.HandleQueryFinished((object) this, new QueryFinishedEventArgs(finishState, handle));
    }

    private void HandleQueryFinished(object sender, QueryFinishedEventArgs e)
    {
      this._RunningQueries.Remove((object) e.Handle);
      if (e.Handle != null && e.Handle.OwnsConnection && e.Handle.Conn != null && e.Handle.Conn.State != ConnectionState.Closed)
        e.Handle.Conn.Close();
      if (this.QueryFinished != null)
        this.QueryFinished(sender, e);
      if (this.IsRunning)
        return;
      this.RunNextQueryInQueue();
    }

    public SqlQueryHandle CreateQuery(SqlConnectionInfo connInfo, string sqlQuery) => new SqlQueryHandle(this.ApplicationName, connInfo, sqlQuery);

    public SqlQueryHandle CreateQuery(SqlConnection conn, string sqlQuery) => new SqlQueryHandle(conn, sqlQuery);

    public SqlQueryHandle CreateQuery(SqlCommand command) => new SqlQueryHandle(command);

    public QueryFinishState Run(SqlQueryHandle handle)
    {
      this.OnQueryStarted(handle);
      QueryFinishState finishState = QueryFinishState.Cancelled;
      try
      {
        SqlDataReader reader = handle.Command.ExecuteReader();
        try
        {
          while (reader.Read())
            this.OnQueryData((IDataRecord) reader, handle);
          finishState = QueryFinishState.Success;
        }
        finally
        {
          handle.Command = (SqlCommand) null;
          if (!reader.IsClosed)
            reader.Close();
        }
      }
      catch (SqlException ex)
      {
        if (ex.Message != "Operation cancelled by user.")
        {
          this.OnQueryFailed(ex);
          finishState = QueryFinishState.Failure;
        }
      }
      finally
      {
        this.OnQueryFinished(finishState, handle);
      }
      return finishState;
    }

    private void ThreadPoolCallback(object state)
    {
      int num = (int) this.Run((SqlQueryHandle) state);
    }

    public void RunAsynchronously(SqlQueryHandle handle)
    {
      this._RunningQueries.Add((object) handle);
      ThreadPool.QueueUserWorkItem(new WaitCallback(this.ThreadPoolCallback), (object) handle);
    }

    public void Enqueue(SqlQueryHandle handle)
    {
      this._QueryQueue.Enqueue((object) handle);
      if (this.IsRunning)
        return;
      this.RunNextQueryInQueue();
    }

    private void RunNextQueryInQueue()
    {
      if (this._QueryQueue.Count <= 0)
        return;
      this.RunAsynchronously((SqlQueryHandle) this._QueryQueue.Dequeue());
    }

    public void CancelAll()
    {
      foreach (SqlQueryHandle runningQuery in this._RunningQueries)
        runningQuery.Cancel();
    }
  }
}
