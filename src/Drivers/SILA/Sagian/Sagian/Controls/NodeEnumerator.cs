
// Type: Sagian.Controls.NodeEnumerator




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  internal class NodeEnumerator : IEnumerator, ICollection, IEnumerable
  {
    private Node _Root;
    private Node _Current;
    private bool _VisibleOnly;

    public NodeEnumerator(Node root, bool visibleOnly)
    {
      this._Root = root;
      this._VisibleOnly = visibleOnly;
      this.Reset();
    }

    private Node GetNext(Node current)
    {
      if (current == null)
        return (Node) null;
      if ((!this._VisibleOnly || current.Expanded) && current.ChildCount > 0)
        return current.FirstChild;
      Node nextSibling;
      for (nextSibling = current.NextSibling; nextSibling == null && current != this._Root; nextSibling = current.NextSibling)
        current = current.Parent;
      return nextSibling;
    }

    public void Reset() => this._Current = this._Root;

    public object Current => (object) this._Current;

    public bool MoveNext()
    {
      this._Current = this.GetNext(this._Current);
      return this._Current != null;
    }

    public bool IsSynchronized => false;

    public int Count => this._VisibleOnly ? this._Root.VisibleChildCount : this._Root.TotalChildCount;

    public void CopyTo(Array array, int index)
    {
      for (Node next = this.GetNext(this._Root); next != null; next = this.GetNext(next))
      {
        array.SetValue((object) next, index);
        ++index;
      }
    }

    public object SyncRoot => (object) this._Root;

    public IEnumerator GetEnumerator() => (IEnumerator) this;
  }
}
