
// Type: Sagian.Controls.Grid.GridColumnInfoCollection




using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class GridColumnInfoCollection : CollectionBase
  {
    private GridCore Core;
    private bool _PropogateEvents = false;
    private int UpdateCount = 0;

    public GridColumnInfoCollection(GridCore core) => this.Core = core;

    internal bool PropogateEvents
    {
      get => this._PropogateEvents;
      set => this._PropogateEvents = value;
    }

    public event EventHandler ColumnUpdateFinished;

    public event ColumnWidthChangedEventHandler ColumnWidthChanged;

    public event ColumnWidthChangingEventHandler ColumnWidthChanging;

    public event GridIndexEventHandler SelectionChanged;

    public event GridIndexCancelEventHandler SelectionChanging;

    public event GridIndexEventHandler VisibleChanged;

    public GridColumnInfo this[int index] => (GridColumnInfo) this.List[index];

    public GridColumnInfo LastColumn => this[this.Count - 1];

    public void EnsureCount(int numberOfColumns)
    {
      while (this.Count < numberOfColumns)
        this.List.Add((object) new GridColumnInfo(this.Core, this.Count));
      while (this.Count > numberOfColumns)
        this.List.RemoveAt(this.Count - 1);
      this.ResetIndeces();
      this.RecalculateOffsets();
    }

    internal void Add(GridColumnInfo c) => this.List.Add((object) c);

    internal void Remove(GridColumnInfo c) => this.List.Remove((object) c);

    public bool Updating => this.UpdateCount > 0;

    internal void BeginUpdate() => ++this.UpdateCount;

    internal void EndUpdate()
    {
      --this.UpdateCount;
      if (this.UpdateCount != 0)
        return;
      this.ResetIndeces();
      this.RecalculateOffsets();
      if (this.ColumnUpdateFinished == null)
        return;
      this.ColumnUpdateFinished((object) this, EventArgs.Empty);
    }

    public void RecalculateOffsets()
    {
      if (this.Updating)
        return;
      int x = 0;
      for (int index = 0; index < this.Count; ++index)
      {
        this[index].SetXOffset(x);
        x += this[index].Width;
      }
    }

    public int FindColumnIndexAtX(int x)
    {
      int num = this.InnerList.BinarySearch((object) x, (IComparer) new GridColumnInfoCollection.ColumnLocationComparer());
      return num >= 0 ? num : -1;
    }

    private void ResetIndeces()
    {
      if (this.Updating)
        return;
      for (int index = 0; index < this.Count; ++index)
        this[index].SetIndex(index);
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    protected new void RemoveAt(int index) => base.RemoveAt(index);

    [EditorBrowsable(EditorBrowsableState.Never)]
    protected new void Clear() => base.Clear();

    protected override void OnInsertComplete(int index, object value)
    {
      base.OnInsertComplete(index, value);
      if (!this.PropogateEvents)
        return;
      this.HookEvents((GridColumnInfo) value);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      base.OnRemoveComplete(index, value);
      if (!this.PropogateEvents)
        return;
      this.UnhookEvents((GridColumnInfo) value);
    }

    protected virtual void HookEvents(GridColumnInfo info)
    {
      info.WidthChanged += new ColumnWidthChangedEventHandler(this.OnChildWidthChanged);
      info.WidthChanging += new ColumnWidthChangingEventHandler(this.OnChildWidthChanging);
      info.SelectionChanged += new GridIndexEventHandler(this.OnChildSelectionChanged);
      info.SelectionChanging += new GridIndexCancelEventHandler(this.OnChildSelectionChanging);
      info.VisibleChanged += new GridIndexEventHandler(this.OnVisibleChanged);
    }

    protected virtual void UnhookEvents(GridColumnInfo info)
    {
      info.WidthChanged -= new ColumnWidthChangedEventHandler(this.OnChildWidthChanged);
      info.WidthChanging -= new ColumnWidthChangingEventHandler(this.OnChildWidthChanging);
      info.SelectionChanged -= new GridIndexEventHandler(this.OnChildSelectionChanged);
      info.SelectionChanging -= new GridIndexCancelEventHandler(this.OnChildSelectionChanging);
      info.VisibleChanged -= new GridIndexEventHandler(this.OnVisibleChanged);
    }

    protected virtual void OnChildWidthChanged(object sender, ColumnWidthChangedEventArgs e)
    {
      this.RecalculateOffsets();
      if (this.ColumnWidthChanged == null)
        return;
      this.ColumnWidthChanged((object) this, e);
    }

    protected virtual void OnChildWidthChanging(object sender, ColumnWidthChangingEventArgs e)
    {
      if (this.ColumnWidthChanging == null)
        return;
      this.ColumnWidthChanging((object) this, e);
    }

    protected virtual void OnChildSelectionChanged(object sender, GridIndexEventArgs e)
    {
      if (this.SelectionChanged == null)
        return;
      this.SelectionChanged((object) this, e);
    }

    protected virtual void OnChildSelectionChanging(object sender, GridIndexCancelEventArgs e)
    {
      if (this.SelectionChanging == null)
        return;
      this.SelectionChanging((object) this, e);
    }

    protected virtual void OnVisibleChanged(object sender, GridIndexEventArgs e)
    {
      this.RecalculateOffsets();
      if (this.VisibleChanged == null)
        return;
      this.VisibleChanged((object) this, e);
    }

    private class ColumnLocationComparer : IComparer
    {
      public int Compare(object obj1, object obj2)
      {
        if (!(obj1 is int num1))
          num1 = (int) obj2;
        int num2 = num1;
        GridColumnInfo gridColumnInfo = obj1 is GridColumnInfo ? (GridColumnInfo) obj1 : (GridColumnInfo) obj2;
        if (gridColumnInfo.XOffset <= num2 && num2 <= gridColumnInfo.XOffset + gridColumnInfo.Width)
          return 0;
        return num2 < gridColumnInfo.XOffset ? (!(obj1 is int) ? 1 : -1) : (!(obj1 is int) ? -1 : 1);
      }
    }
  }
}
