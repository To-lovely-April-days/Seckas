 

using System;
using System.Collections;

namespace Sagian.QueueEngine
{
  public class NodeList : CollectionBase
  {
    public int Add(Node node) => !this.InnerList.Contains((object) node) ? this.InnerList.Add((object) node) : throw new Exception(string.Format("node {0} is already in the graph", (object) node));

    public void Insert(int index, Node node)
    {
      if (this.InnerList.Contains((object) node))
        throw new Exception(string.Format("node {0} is already in the graph", (object) node));
      this.InnerList.Insert(index, (object) node);
    }

    public void Remove(Node node)
    {
      if (!this.InnerList.Contains((object) node))
        throw new Exception(string.Format("node {0} is not in the graph", (object) node));
      this.InnerList.Remove((object) node);
    }

    public Node this[int index] => (Node) this.InnerList[index];

    public bool Contains(Node node) => this.InnerList.Contains((object) node);
  }
}
