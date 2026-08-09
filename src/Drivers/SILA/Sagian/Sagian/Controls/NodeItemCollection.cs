
// Type: Sagian.Controls.NodeItemCollection




using Sagian.TestingFramework;
using System.Collections;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeItemCollection : CollectionBase
  {
    private Node _Owner;

    public NodeItemCollection(Node owner) => this._Owner = owner;

    public NodeItem this[int index]
    {
      get => (NodeItem) this.InnerList[index];
      set => this.InnerList[index] = (object) value;
    }

    public void AddRange(NodeItem[] items)
    {
      foreach (NodeItem nodeItem in items)
        this.Add(nodeItem);
    }

    public int Add(NodeItem item)
    {
      int num = this.List.Add((object) item);
      item.SetOwner(this);
      this.Invalidate(item);
      return num;
    }

    public NodeItem Add(string text) => this.Add(text, -1);

    public NodeItem Add(string text, int imageIndex)
    {
      NodeItem nodeItem = new NodeItem(text, imageIndex);
      this.Add(nodeItem);
      return nodeItem;
    }

    public NodeItem Add(string text, Image image)
    {
      NodeItem nodeItem = new NodeItem(text, image);
      this.Add(nodeItem);
      return nodeItem;
    }

    public void Insert(int index, NodeItem item)
    {
      this.List.Insert(index, (object) item);
      item.SetOwner(this);
      this.Invalidate((NodeItem) null);
    }

    internal void Invalidate(NodeItem item)
    {
      if (this._Owner == null)
        return;
      if (item == null)
        this._Owner.Invalidate();
      else
        this._Owner.InvalidateColumn(this.InnerList.IndexOf((object) item) + 1);
    }

    internal void NodeItemTextChanged(NodeItem item)
    {
      int itemIndex = this.List.IndexOf((object) item);
      if (itemIndex < 0 || this._Owner == null)
        return;
      this._Owner.NodeItemTextChanged(itemIndex);
    }

    protected override void OnInsertComplete(int index, object value)
    {
      if (this._Owner != null)
        this._Owner.NodeItemAdded(index);
      base.OnInsertComplete(index, value);
    }

    public void CopyTo(NodeItemCollection items)
    {
      if (items == null)
        return;
      items.Clear();
      foreach (NodeItem inner in this.InnerList)
      {
        NodeItem nodeItem = new NodeItem();
        inner.CopyTo(nodeItem);
        items.Add(nodeItem);
      }
    }

    protected override void OnClearComplete() => this._Owner.Invalidate();
  }
}
