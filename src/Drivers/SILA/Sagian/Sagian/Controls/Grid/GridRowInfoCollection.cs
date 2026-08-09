
// Type: Sagian.Controls.Grid.GridRowInfoCollection




using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class GridRowInfoCollection : CollectionBase
  {
    private GridCore Core;
    private bool _PropogateEvents = false;
    private int UpdateCount = 0;

    public GridRowInfoCollection(GridCore core) => this.Core = core;

    internal bool PropogateEvents
    {
      get => this._PropogateEvents;
      set => this._PropogateEvents = value;
    }

    public event EventHandler RowUpdateFinished;

    public event RowHeightChangedEventHandler RowHeightChanged;

    public event RowHeightChangingEventHandler RowHeightChanging;

    public event GridIndexEventHandler SelectionChanged;

    public event GridIndexCancelEventHandler SelectionChanging;

    public event GridIndexEventHandler VisibleChanged;

    public GridRowInfo this[int index] => (GridRowInfo) this.List[index];

    public GridRowInfo LastRow => this[this.Count - 1];

    public bool Updating => this.UpdateCount > 0;

    internal void BeginUpdate() => ++this.UpdateCount;

    internal void EndUpdate()
    {
      --this.UpdateCount;
      if (this.UpdateCount != 0)
        return;
      this.ResetIndeces();
      this.RecalculateOffsets();
      if (this.RowUpdateFinished == null)
        return;
      this.RowUpdateFinished((object) this, EventArgs.Empty);
    }

    internal void Add(GridRowInfo r) => this.List.Add((object) r);

    internal void Remove(GridRowInfo r) => this.List.Remove((object) r);

    public void EnsureCount(int numberOfRows)
    {
      while (this.Count < numberOfRows)
        this.List.Add((object) new GridRowInfo(this.Core, this.Count));
      while (this.Count > numberOfRows)
        this.List.RemoveAt(this.Count - 1);
      this.ResetIndeces();
      this.RecalculateOffsets();
    }

    public void RecalculateOffsets()
    {
      if (this.Updating)
        return;
      int y = 0;
      for (int index = 0; index < this.Count; ++index)
      {
        this[index].SetYOffset(y);
        y += this[index].Height;
      }
    }

    public int FindRowIndexAtY(int y)
    {
      int num = this.InnerList.BinarySearch((object) y, (IComparer) new GridRowInfoCollection.RowLocationComparer());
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
      this.HookEvents((GridRowInfo) value);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      base.OnRemoveComplete(index, value);
      if (!this.PropogateEvents)
        return;
      this.UnhookEvents((GridRowInfo) value);
    }

    protected virtual void HookEvents(GridRowInfo info) => info.Owner = this;

    protected virtual void UnhookEvents(GridRowInfo info) => info.Owner = (GridRowInfoCollection) null;

    protected internal void OnChildHeightChanged(object sender, RowHeightChangedEventArgs e)
    {
      this.RecalculateOffsets();
      if (this.RowHeightChanged == null)
        return;
      this.RowHeightChanged((object) this, e);
    }

    protected internal void OnChildHeightChanging(object sender, RowHeightChangingEventArgs e)
    {
      if (this.RowHeightChanging == null)
        return;
      this.RowHeightChanging((object) this, e);
    }

    protected internal void OnChildSelectionChanged(object sender, GridIndexEventArgs e)
    {
      if (this.SelectionChanged == null)
        return;
      this.SelectionChanged((object) this, e);
    }

    protected internal void OnChildSelectionChanging(object sender, GridIndexCancelEventArgs e)
    {
      if (this.SelectionChanging == null)
        return;
      this.SelectionChanging((object) this, e);
    }

    protected internal void OnVisibleChanged(object sender, GridIndexEventArgs e)
    {
      this.RecalculateOffsets();
      if (this.VisibleChanged == null)
        return;
      this.VisibleChanged((object) this, e);
    }

    private class RowLocationComparer : IComparer
    {
      public int Compare(object obj1, object obj2)
      {
        if (!(obj1 is int num1))
          num1 = (int) obj2;
        int num2 = num1;
        GridRowInfo gridRowInfo = obj1 is GridRowInfo ? (GridRowInfo) obj1 : (GridRowInfo) obj2;
        if (gridRowInfo.YOffset <= num2 && num2 <= gridRowInfo.YOffset + gridRowInfo.Height)
          return 0;
        return num2 < gridRowInfo.YOffset ? (!(obj1 is int) ? 1 : -1) : (!(obj1 is int) ? -1 : 1);
      }
    }
  }
}
