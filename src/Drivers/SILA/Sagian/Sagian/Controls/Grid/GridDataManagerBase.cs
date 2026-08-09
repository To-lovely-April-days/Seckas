
// Type: Sagian.Controls.Grid.GridDataManagerBase




using System;
using System.ComponentModel;
using System.Reflection;

namespace Sagian.Controls.Grid
{
  public abstract class GridDataManagerBase : Component
  {
    private GridBase _Owner;
    private int _UpdateCount = 0;

    public GridDataManagerBase()
      : this((IContainer) null)
    {
    }

    public GridDataManagerBase(IContainer container) => container?.Add((IComponent) this);

    public GridBase Owner
    {
      get => this._Owner;
      set
      {
        if (this._Owner == value)
          return;
        if (this._Owner != null)
          this.UnhookGridEvents(this._Owner);
        this._Owner = value;
        if (this._Owner == null)
          return;
        this.HookGridEvents(this._Owner);
        this.OnOwnerChanged();
      }
    }

    [Browsable(false)]
    public bool Updating => this._UpdateCount > 0;

    public void BeginUpdate() => ++this._UpdateCount;

    public void EndUpdate(bool update)
    {
      --this._UpdateCount;
      if (this._UpdateCount != 0 || !update)
        return;
      this.DoUpdates();
    }

    public void DoUpdates()
    {
      if (this.Updating)
        return;
      this.BeginUpdate();
      try
      {
        this.UpdateGridState();
      }
      finally
      {
        this.EndUpdate(false);
      }
    }

    protected abstract void UpdateGridState();

    protected virtual void OnCellTextChanged(Cell cell, string oldValue)
    {
    }

    protected virtual void OnCellValueChanged(Cell cell, object oldValue)
    {
    }

    protected virtual void OnRowInserted(int index)
    {
    }

    protected virtual void OnRowRemoved(int index)
    {
    }

    protected virtual void OnColumnInserted(int index)
    {
    }

    protected virtual void OnColumnRemoved(int index)
    {
    }

    protected virtual void OnSizeChanged(int rows, int columns)
    {
    }

    protected virtual void OnGridLoad()
    {
    }

    protected virtual void HookGridEvents(GridBase grid)
    {
      grid.Core.CellTextChanged += new CellTextEventHandler(this.HandleCellTextChanged);
      grid.Core.CellValueChanged += new CellValueEventHandler(this.HandleCellValueChanged);
      grid.Core.RowInserted += new GridIndexEventHandler(this.HandleRowInserted);
      grid.Core.RowRemoved += new GridIndexEventHandler(this.HandleRowRemoved);
      grid.Core.ColumnInserted += new GridIndexEventHandler(this.HandleColumnInserted);
      grid.Core.ColumnRemoved += new GridIndexEventHandler(this.HandleColumnRemoved);
      grid.Core.SizeChanged += new GridSizeChangedEventHandler(this.HandleSizeChanged);
      grid.Load += new EventHandler(this.HandleGridLoad);
    }

    protected virtual void UnhookGridEvents(GridBase grid)
    {
      grid.Core.CellTextChanged -= new CellTextEventHandler(this.HandleCellTextChanged);
      grid.Core.CellValueChanged -= new CellValueEventHandler(this.HandleCellValueChanged);
      grid.Core.RowInserted -= new GridIndexEventHandler(this.HandleRowInserted);
      grid.Core.RowRemoved -= new GridIndexEventHandler(this.HandleRowRemoved);
      grid.Core.ColumnInserted -= new GridIndexEventHandler(this.HandleColumnInserted);
      grid.Core.ColumnRemoved -= new GridIndexEventHandler(this.HandleColumnRemoved);
      grid.Core.SizeChanged -= new GridSizeChangedEventHandler(this.HandleSizeChanged);
      grid.Load -= new EventHandler(this.HandleGridLoad);
    }

    protected virtual void OnOwnerChanged()
    {
    }

    public static object GetPropertyOrField(object obj, string propertyName)
    {
      PropertyInfo propertyInfo = obj != null ? obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : throw new ArgumentNullException(nameof (obj));
      if (propertyInfo != null)
        return propertyInfo.GetValue(obj, (object[]) null);
      return obj.GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(obj);
    }

    public static void SetPropertyOrField(object obj, string propertyName, object value)
    {
      PropertyInfo propertyInfo = obj != null ? obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : throw new ArgumentNullException(nameof (obj));
      if (propertyInfo != null)
        propertyInfo.SetValue(obj, value, (object[]) null);
      else
        obj.GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(obj, value);
    }

    public static Type GetTypeOf(object obj, string propertyOrFieldName)
    {
      PropertyInfo propertyInfo = obj != null ? obj.GetType().GetProperty(propertyOrFieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : throw new ArgumentNullException(nameof (obj));
      if (propertyInfo != null)
        return propertyInfo.PropertyType;
      return obj.GetType().GetField(propertyOrFieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.FieldType;
    }

    public static bool CanSetPropertyOrField(object obj, string propertyName)
    {
      PropertyInfo propertyInfo = obj != null ? obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : throw new ArgumentNullException(nameof (obj));
      if (propertyInfo != null)
        return propertyInfo.CanWrite;
      FieldInfo field = obj.GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      return field != null && !field.IsInitOnly;
    }

    private void HandleCellTextChanged(object sender, CellTextEventArgs e) => this.OnCellTextChanged(e.Cell, e.OldText);

    private void HandleRowInserted(object sender, GridIndexEventArgs e) => this.OnRowInserted(e.Index);

    private void HandleRowRemoved(object sender, GridIndexEventArgs e) => this.OnRowRemoved(e.Index);

    private void HandleColumnInserted(object sender, GridIndexEventArgs e) => this.OnColumnInserted(e.Index);

    private void HandleColumnRemoved(object sender, GridIndexEventArgs e) => this.OnColumnRemoved(e.Index);

    private void HandleSizeChanged(object sender, GridSizeChangedEventArgs e) => this.OnSizeChanged(e.Rows, e.Columns);

    private void HandleCellValueChanged(object sender, CellValueEventArgs e) => this.OnCellValueChanged(e.Cell, e.OldValue);

    private void HandleGridLoad(object sender, EventArgs e) => this.OnGridLoad();

    protected override void Dispose(bool disposing)
    {
      base.Dispose(disposing);
      if (!disposing)
        return;
      this.Owner = (GridBase) null;
    }
  }
}
