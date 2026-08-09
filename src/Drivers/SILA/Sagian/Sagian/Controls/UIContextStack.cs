
// Type: Sagian.Controls.UIContextStack




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class UIContextStack : ICollection, IEnumerable, ICloneable
  {
    private ArrayList list = new ArrayList();

    public UIContextStack()
    {
    }

    public UIContextStack(IUserInterfaceContext firstItem) => this.Push(firstItem);

    public IUserInterfaceContext this[int index] => (IUserInterfaceContext) this.list[index];

    public void Clear() => this.list.Clear();

    public void Push(IUserInterfaceContext ctx) => this.list.Add((object) ctx);

    public IUserInterfaceContext Pop()
    {
      if (this.IsEmpty)
        return (IUserInterfaceContext) null;
      IUserInterfaceContext top = this.Top;
      this.list.RemoveAt(this.list.Count - 1);
      return top;
    }

    public void Remove(IUserInterfaceContext ctx)
    {
      int index = this.list.IndexOf((object) ctx);
      if (index < 0)
        return;
      this.list.RemoveRange(index, this.list.Count - index);
    }

    public UIContextStack ShallowCopy() => new UIContextStack()
    {
      list = (ArrayList) this.list.Clone()
    };

    public IUserInterfaceContext Top => this.Count == 0 ? (IUserInterfaceContext) null : (IUserInterfaceContext) this.list[this.list.Count - 1];

    public bool IsEmpty => this.Count == 0;

    public IEnumerator GetEnumerator() => this.list.GetEnumerator();

    public bool IsSynchronized => this.list.IsSynchronized;

    public int Count => this.list.Count;

    public void CopyTo(Array array, int index) => this.list.CopyTo(array, index);

    public object SyncRoot => this.list.SyncRoot;

    public object Clone() => (object) this.ShallowCopy();
  }
}
