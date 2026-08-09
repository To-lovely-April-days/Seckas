
// Type: Sagian.Controls.Grid.SqlQueryGridDataManager




using Sagian.Data;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Sagian.Controls.Grid
{
  public class SqlQueryGridDataManager : GridDataManagerBase
  {
    private string _Sql = "";
    protected string[] ColumnNames = new string[0];
    protected ArrayList Data = new ArrayList();
    protected SqlQueryManager QueryManager = new SqlQueryManager();

    public SqlQueryGridDataManager()
      : this((IContainer) null)
    {
    }

    public SqlQueryGridDataManager(IContainer container)
      : base(container)
    {
      this.HookEvents();
    }

    public string Sql
    {
      get => this._Sql;
      set => this._Sql = value;
    }

    [Browsable(false)]
    public VirtualGridCore VirtualCore => (VirtualGridCore) this.Owner.Core;

    protected override void Dispose(bool disposing)
    {
      base.Dispose(disposing);
      if (!disposing || this.QueryManager == null)
        return;
      this.QueryManager.Dispose();
      this.QueryManager = (SqlQueryManager) null;
    }

    protected override void OnOwnerChanged()
    {
      if (!(this.Owner is VirtualGridControl))
        throw new ArgumentException("The SqlQueryGridDataManager may only be used with a VirtualGridControl");
      base.OnOwnerChanged();
      this.Owner.Core.DefaultTemplate.Format.ReadOnly = true;
      this.VirtualCore.GetText += new VirtualGridTextEventHandler(this.OnGetText);
      this.VirtualCore.GetValue += new VirtualGridValueEventHandler(this.OnGetValue);
    }

    protected override void UpdateGridState()
    {
      this.Owner.Core.HasColumnHeader = true;
      this.Owner.Core.HasRowHeader = true;
      this.Owner.Core.RowCount = this.Data.Count + this.FirstDataRow;
      this.Owner.Core.ColumnCount = this.ColumnNames.Length + this.FirstDataColumn;
      this.Owner.InvalidateAllViews();
    }

    public event AsynchQueryFinishedEventHandler QueryFinished;

    public event AsynchQueryErrorEventHandler QueryError;

    public event EventHandler GridRefreshed;

    protected int FirstDataRow => !this.Owner.Core.HasColumnHeader ? 0 : 1;

    protected int FirstDataColumn => !this.Owner.Core.HasRowHeader ? 0 : 1;

    protected virtual void HookEvents()
    {
      this.QueryManager.QueryData += new QueryDataEventHandler(this.QueryManager_QueryData);
      this.QueryManager.QueryFinished += new QueryFinishedEventHandler(this.QueryManager_QueryFinished);
      this.QueryManager.QueryFailed += new QueryErrorEventHandler(this.QueryManager_QueryFailed);
      this.QueryManager.QueryStarted += new QueryStartedEventHandler(this.QueryManager_QueryStarted);
    }

    private void QueryManager_QueryStarted(object sender, QueryStartedEventArgs e)
    {
      this.Owner.Core.ClearSelection();
      this.Data = new ArrayList();
      this.ColumnNames = new string[0];
    }

    private void QueryManager_QueryData(object sender, QueryDataEventArgs e)
    {
      if (this.ColumnNames.Length == 0)
      {
        this.ColumnNames = new string[e.Reader.FieldCount];
        for (int i = 0; i < e.Reader.FieldCount; ++i)
          this.ColumnNames[i] = e.Reader.GetName(i);
      }
      object[] objArray = new object[e.Reader.FieldCount];
      for (int i = 0; i < e.Reader.FieldCount; ++i)
        objArray[i] = e.Reader[i];
      this.Data.Add((object) objArray);
      int tag = (int) e.Handle.Tag;
      if (tag <= 0 || this.Data.Count % tag != 0)
        return;
      this.DoUpdates();
      this.OnGridRefreshed(EventArgs.Empty);
    }

    private void QueryManager_QueryFinished(object sender, QueryFinishedEventArgs e)
    {
      if (e.FinishState == QueryFinishState.Success)
        this.DoUpdates();
      this.OnQueryFinished(new AsynchQueryFinishedEventArgs(e.FinishState == QueryFinishState.Success));
    }

    private void QueryManager_QueryFailed(object sender, QueryErrorEventArgs e) => this.OnQueryError(new AsynchQueryErrorEventArgs((Exception) e.Exception));

    protected virtual void OnQueryFinished(AsynchQueryFinishedEventArgs e)
    {
      if (this.QueryFinished == null)
        return;
      this.QueryFinished((object) this, e);
    }

    protected virtual void OnQueryError(AsynchQueryErrorEventArgs e)
    {
      if (this.QueryError == null)
        return;
      this.QueryError((object) this, e);
    }

    protected virtual void OnGridRefreshed(EventArgs e)
    {
      if (this.GridRefreshed == null)
        return;
      this.GridRefreshed((object) this, e);
    }

    public virtual void RefreshQueryAsynch(SqlConnectionInfo conn, int refrehFrequency)
    {
      SqlQueryHandle query;
      try
      {
        query = this.QueryManager.CreateQuery(conn, this.Sql);
        query.Tag = (object) refrehFrequency;
      }
      catch (SqlException ex)
      {
        this.OnQueryError(new AsynchQueryErrorEventArgs((Exception) ex));
        this.OnQueryFinished(new AsynchQueryFinishedEventArgs(false));
        return;
      }
      this.QueryManager.Enqueue(query);
    }

    public virtual void RefreshQueryAsynch(SqlConnection conn, int refrehFrequency)
    {
      SqlQueryHandle query = this.QueryManager.CreateQuery(conn, this.Sql);
      query.Tag = (object) refrehFrequency;
      this.QueryManager.Enqueue(query);
    }

    public virtual void RefreshQuery(SqlConnectionInfo conn)
    {
      int num = (int) this.QueryManager.Run(this.QueryManager.CreateQuery(conn, this.Sql));
    }

    public virtual void RefreshQuery(SqlConnection conn)
    {
      int num = (int) this.QueryManager.Run(this.QueryManager.CreateQuery(conn, this.Sql));
    }

    public void CancelRunningQueries() => this.QueryManager.CancelAll();

    private void OnGetText(object sender, VirtualGridTextEventArgs args)
    {
      if (args.Cell.Row - this.FirstDataRow >= this.Data.Count || args.Cell.Column - this.FirstDataColumn >= this.ColumnNames.Length)
        return;
      if (this.Owner.Core.HasColumnHeader && args.Cell.Row == 0)
      {
        if (args.Cell.Column == 0 && this.Owner.Core.HasRowHeader)
          return;
        args.Text = this.ColumnNames[args.Cell.Column - this.FirstDataColumn];
      }
      else if (this.Owner.Core.HasRowHeader && args.Cell.Column == 0)
      {
        if (args.Cell.Row == 0 && this.Owner.Core.HasColumnHeader)
          return;
        args.Text = args.Cell.Row.ToString();
      }
      else
        args.Text = ((object[]) this.Data[args.Cell.Row - this.FirstDataRow])[args.Cell.Column - this.FirstDataColumn].ToString();
    }

    private void OnGetValue(object sender, VirtualGridValueEventArgs args)
    {
      if (args.Cell.Row > this.Data.Count || args.Cell.Column > this.ColumnNames.Length || args.Cell.Row < this.FirstDataRow || args.Cell.Column < this.FirstDataColumn)
        return;
      args.Value = ((object[]) this.Data[args.Cell.Row - 1])[args.Cell.Column - 1];
    }
  }
}
