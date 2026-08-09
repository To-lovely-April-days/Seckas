 

using System;
using System.Collections;

namespace Sagian.QueueEngine
{
  public class EdgeList : CollectionBase
  {
    public int Add(Edge edge) => !this.InnerList.Contains((object) edge) ? this.InnerList.Add((object) edge) : throw new Exception(string.Format("edge {0} is already in the graph", (object) edge));

    public void Remove(Edge edge)
    {
      if (!this.InnerList.Contains((object) edge))
        throw new Exception(string.Format("edge {0} is not in the graph", (object) edge));
      this.InnerList.Remove((object) edge);
    }

    public Edge this[int index] => (Edge) this.InnerList[index];
  }
}
