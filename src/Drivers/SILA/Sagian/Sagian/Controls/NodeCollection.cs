
// Type: Sagian.Controls.NodeCollection




using System;
using System.Collections;

namespace Sagian.Controls
{
  [Sagian.TestingFramework.Owner("Nate Terpstra")]
  public class NodeCollection : IList, ICollection, IEnumerable
  {
    private Node _Owner;

    public NodeCollection(Node owner) => this._Owner = owner != null ? owner : throw new ArgumentNullException(nameof (owner), "Owner must be assigned.");

    public Node Owner => this._Owner;

    public int Count => this._Owner._ChildCount;

    public int TotalChildCount => this._Owner._TotalChildCount;

    public void AddRange(Node[] nodes)
    {
      foreach (Node node in nodes)
        this.Add(node);
    }

    public int Add(Node node)
    {
      if (node == null)
        throw new ArgumentNullException(nameof (node), "Node cannot be null.");
      Node lastChild = this._Owner.LastChild;
      if (lastChild == null)
      {
        this._Owner._FirstChild = node;
        node._Index = 0;
        node._PreviousSibling = (Node) null;
        node._NextSibling = (Node) null;
      }
      else
      {
        node._Index = lastChild.Index + 1;
        node._PreviousSibling = lastChild;
        lastChild._NextSibling = node;
        node._NextSibling = (Node) null;
      }
      node.SetParent(this._Owner);
      this._Owner._LastChild = node;
      ++this._Owner._ChildCount;
      this._Owner.AddToChildCount(node._TotalChildCount + 1);
      this._Owner.AddToExpVisibleChildHeight(node.Height + node.VisibleChildHeight);
      this._Owner.NodeAdded(node);
      return node._Index;
    }

    private void ValidateIndex(int index)
    {
      if (index < 0 || index >= this._Owner.ChildCount)
        throw new ArgumentOutOfRangeException(nameof (index), (object) index, string.Format("Index must be between 0 and {0}.", (object) (this._Owner.ChildCount - 1)));
    }

    public void Insert(int index, Node node)
    {
      if (node == null)
        throw new ArgumentNullException(nameof (node), "Node cannot be null.");
      ++this._Owner._ChildCount;
      try
      {
        this.ValidateIndex(index);
      }
      catch
      {
        --this._Owner._ChildCount;
        throw;
      }
      this._Owner.AddToChildCount(node._TotalChildCount + 1);
      this._Owner.AddToExpVisibleChildHeight(node.Height + node.VisibleChildHeight);
      Node node1 = (Node) null;
      Node node2 = this._Owner.FirstChild;
      for (int index1 = index; index1 > 0; --index1)
      {
        node1 = node2;
        node2 = node2.NextSibling;
      }
      if (node.Parent != null)
        node.Parent.Children.Remove(node);
      node.SetParent(this._Owner);
      node._PreviousSibling = node1;
      node._NextSibling = node2;
      if (node1 != null)
        node1._NextSibling = node;
      else
        this._Owner._FirstChild = node;
      if (node2 != null)
        node2._PreviousSibling = node;
      else
        this._Owner._LastChild = node;
      Node node3 = node;
      while (node3 != null)
      {
        node3._Index = index;
        node3 = node3._NextSibling;
        ++index;
      }
      this._Owner.NodeAdded(node);
    }

    public void Insert(Node node, IComparer comparer)
    {
      Node x = this._Owner.FirstChild;
      int index = 0;
      while (x != null && comparer.Compare((object) x, (object) node) < 0)
      {
        x = x._NextSibling;
        ++index;
      }
      this.Insert(index, node);
    }

    public Node this[int index]
    {
      get
      {
        this.ValidateIndex(index);
        Node node = this._Owner.FirstChild;
        for (; index > 0; --index)
          node = node.NextSibling;
        return node;
      }
      set
      {
        this.ValidateIndex(index);
        Node node = this._Owner.FirstChild;
        for (; index > 0; --index)
          node = node.NextSibling;
        if (value.Parent != null)
          value.Parent.Children.Remove(value);
        value.SetParent(this._Owner);
        value._PreviousSibling = node._PreviousSibling;
        value._NextSibling = node._NextSibling;
        value._Index = node._Index;
        this._Owner.AddToChildCount(value._TotalChildCount - node._TotalChildCount);
        this._Owner.AddToExpVisibleChildHeight(value.Height + value.VisibleChildHeight - (node.Height + node.VisibleChildHeight));
        if (index == 0)
          this._Owner._FirstChild = value;
        if (index == this._Owner.ChildCount - 1)
          this._Owner._LastChild = value;
        node._NextSibling = (Node) null;
        node._PreviousSibling = (Node) null;
        node.SetParent((Node) null);
        node._Index = -1;
      }
    }

    public int IndexOf(Node node) => node.Parent == this._Owner ? node._Index : -1;

    public void Remove(Node node)
    {
      if (node.Parent != this._Owner)
        return;
      Node previousSibling = node._PreviousSibling;
      Node nextSibling = node._NextSibling;
      if (this._Owner._FirstChild == node)
        this._Owner._FirstChild = nextSibling;
      if (this._Owner._LastChild == node)
        this._Owner._LastChild = previousSibling;
      node._PreviousSibling = (Node) null;
      node.SetParent((Node) null);
      node._NextSibling = (Node) null;
      node._Index = -1;
      --this._Owner._ChildCount;
      this._Owner.AddToChildCount(-node._ChildCount - 1);
      this._Owner.AddToExpVisibleChildHeight(-node.Height - node.VisibleChildHeight);
      if (previousSibling != null)
        previousSibling._NextSibling = nextSibling;
      if (nextSibling != null)
      {
        nextSibling._PreviousSibling = previousSibling;
        for (; nextSibling != null; nextSibling = nextSibling._NextSibling)
          --nextSibling._Index;
      }
      this._Owner.NodeRemoved(node);
    }

    public void RemoveAt(int index)
    {
      this.ValidateIndex(index);
      Node node = this._Owner._FirstChild;
      for (; index > 0; --index)
        node = node._NextSibling;
      this.Remove(node);
    }

    public void Clear()
    {
      if (this._Owner._ChildCount == 0)
        return;
      this._Owner.BeginClear();
      try
      {
        Node n = this._Owner._FirstChild;
        this._Owner._ChildCount = 0;
        this._Owner._TotalChildCount = 0;
        this._Owner.ExpandedVisibleChildHeight = 0;
        this._Owner._FirstChild = (Node) null;
        this._Owner._LastChild = (Node) null;
        Node nextSibling;
        for (; n != null; n = nextSibling)
        {
          nextSibling = n._NextSibling;
          n._NextSibling = (Node) null;
          n._PreviousSibling = (Node) null;
          n._Index = -1;
          this._Owner.NodeRemoved(n);
          n.Children.Clear();
          n.SetParent((Node) null);
        }
      }
      finally
      {
        this._Owner.EndClear();
      }
    }

    private void SortInternal(IComparer comparer, Queue childCollections)
    {
      if (this._Owner._ChildCount == 0)
        return;
      ArrayList arrayList = new ArrayList((ICollection) this);
      arrayList.Sort(comparer);
      Node node1 = (Node) null;
      int num = 0;
      foreach (Node node2 in arrayList)
      {
        if (node1 != null)
          node1._NextSibling = node2;
        else
          this._Owner._FirstChild = node2;
        if (childCollections != null && node2._ChildCount > 0)
          childCollections.Enqueue((object) node2.Children);
        node2._Index = num++;
        node2._PreviousSibling = node1;
        node1 = node2;
      }
      if (node1 != null)
        node1._NextSibling = (Node) null;
      this._Owner._LastChild = node1;
      this._Owner.InvalidateNodes();
    }

    public void Sort(IComparer comparer, bool sortDescendants)
    {
      if (this._Owner._ChildCount == 0)
        return;
      if (!sortDescendants)
      {
        this.SortInternal(comparer, (Queue) null);
      }
      else
      {
        Queue childCollections = new Queue();
        childCollections.Enqueue((object) this);
        while (childCollections.Count > 0)
          ((NodeCollection) childCollections.Dequeue()).SortInternal(comparer, childCollections);
      }
    }

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) new NodeCollection.NodeCollectionEnumerator(this._Owner);

    bool IList.IsFixedSize => false;

    bool IList.IsReadOnly => false;

    int IList.Add(object value) => this.Add(this.ValidateNode(value));

    void IList.Insert(int index, object value) => this.Insert(index, this.ValidateNode(value));

    public int IndexOf(object value) => !(value is Node node) ? -1 : this.IndexOf(node);

    void IList.Remove(object value)
    {
      if (!(value is Node node))
        return;
      this.Remove(node);
    }

    bool IList.Contains(object value) => value is Node node && node.Parent == this._Owner;

    private Node ValidateNode(object value) => value is Node node ? node : throw new ArgumentException("Only objects of type Node are allowed in this list.", nameof (value));

    object IList.this[int index]
    {
      get => (object) this[index];
      set => this[index] = this.ValidateNode(value);
    }

    void ICollection.CopyTo(Array array, int index)
    {
      if (index + this._Owner._ChildCount > array.Length)
        throw new ArgumentException("The array does not contain enough elements to store the Nodes.", nameof (array));
      for (Node node = this._Owner.FirstChild; node != null; node = node._NextSibling)
      {
        array.SetValue((object) node, index);
        ++index;
      }
    }

    bool ICollection.IsSynchronized => false;

    object ICollection.SyncRoot => (object) null;

    private class NodeCollectionEnumerator : IEnumerator
    {
      private Node Parent;
      private bool isReset;
      private Node _Current;

      public NodeCollectionEnumerator(Node parent)
      {
        this.Parent = parent;
        this.Reset();
      }

      public object Current => (object) this._Current;

      public bool MoveNext()
      {
        if (this.isReset)
        {
          this._Current = this.Parent.FirstChild;
          this.isReset = false;
        }
        else if (this._Current != null)
          this._Current = this._Current.NextSibling;
        return this._Current != null;
      }

      public void Reset()
      {
        this._Current = (Node) null;
        this.isReset = true;
      }
    }
  }
}
