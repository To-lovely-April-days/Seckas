
// Type: Sagian.Controls.Grid.GridActionBlockStack




using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  public class GridActionBlockStack : ICollection, IEnumerable
  {
    private Stack Stack = new Stack();

    public event EventHandler ItemAdded;

    public event EventHandler ItemRemoved;

    public event EventHandler ItemsCleared;

    protected virtual void OnItemAdded(EventArgs e)
    {
      if (this.ItemAdded == null)
        return;
      this.ItemAdded((object) this, e);
    }

    protected virtual void OnItemRemoved(EventArgs e)
    {
      if (this.ItemRemoved == null)
        return;
      this.ItemRemoved((object) this, e);
    }

    protected virtual void OnItemsCleared(EventArgs e)
    {
      if (this.ItemsCleared == null)
        return;
      this.ItemsCleared((object) this, e);
    }

    public void Clear()
    {
      if (this.Stack.Count <= 0)
        return;
      this.Stack.Clear();
      this.OnItemsCleared(EventArgs.Empty);
    }

    public void Push(GridActionBlock action)
    {
      this.Stack.Push((object) action);
      this.OnItemAdded(EventArgs.Empty);
    }

    public GridActionBlock Pop()
    {
      GridActionBlock gridActionBlock = (GridActionBlock) this.Stack.Pop();
      this.OnItemRemoved(EventArgs.Empty);
      return gridActionBlock;
    }

    public GridActionBlock Peek() => (GridActionBlock) this.Stack.Peek();

    public bool IsSynchronized => this.Stack.IsSynchronized;

    public int Count => this.Stack.Count;

    public void CopyTo(Array array, int index) => this.Stack.CopyTo(array, index);

    public object SyncRoot => this.Stack.SyncRoot;

    public IEnumerator GetEnumerator() => this.Stack.GetEnumerator();
  }
}
