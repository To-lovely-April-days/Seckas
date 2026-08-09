
// Type: Sagian.Controls.NodeList




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeList : CollectionBase
  {
    public NodeList()
    {
    }

    public NodeList(ICollection nodes) => this.AddRange(nodes);

    public NodeList(params Node[] nodes) => this.AddRange((ICollection) nodes);

    public Node this[int index]
    {
      get => (Node) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(Node node) => this.List.Add((object) node);

    public void AddRange(ICollection items) => this.InnerList.AddRange(items);

    public bool Contains(Node node) => this.InnerList.Contains((object) node);

    public int IndexOf(Node node) => this.InnerList.IndexOf((object) node);

    public void Remove(Node node) => this.List.Remove((object) node);

    public void Sort(IComparer comparer) => this.InnerList.Sort(comparer);

    public void SortByIndex() => this.Sort((IComparer) new NodeList.IndexComparer());

    protected override void OnValidate(object value)
    {
      if (!(value is Node))
        throw new Exception("NodeList may only contain Node objects");
      base.OnValidate(value);
    }

    public class IndexComparer : IComparer
    {
      public int Compare(object x, object y) => ((Node) x).Index.CompareTo((object) ((Node) y).Index);
    }
  }
}
