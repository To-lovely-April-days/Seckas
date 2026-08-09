
// Type: Sagian.Controls.Grid.GridViewCollection




using System.Collections;

namespace Sagian.Controls.Grid
{
  public class GridViewCollection : CollectionBase
  {
    public event GridViewEventHandler ViewAdded;

    public event GridViewEventHandler ViewRemoved;

    public GridView this[int index] => (GridView) this.List[index];

    public int Add(GridView view) => this.List.Add((object) view);

    public int IndexOf(GridView view) => this.List.IndexOf((object) view);

    public bool Contains(GridView view) => this.List.Contains((object) view);

    public void Remove(GridView view) => this.List.Remove((object) view);

    protected override void OnInsertComplete(int index, object value)
    {
      base.OnInsertComplete(index, value);
      if (this.ViewAdded == null)
        return;
      this.ViewAdded((object) this, new GridViewEventArgs((GridView) value));
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      base.OnRemoveComplete(index, value);
      if (this.ViewRemoved == null)
        return;
      this.ViewRemoved((object) this, new GridViewEventArgs((GridView) value));
    }

    protected override void OnClear()
    {
      base.OnClear();
      foreach (GridView view in (CollectionBase) this)
      {
        if (this.ViewRemoved != null)
          this.ViewRemoved((object) this, new GridViewEventArgs(view));
      }
    }
  }
}
