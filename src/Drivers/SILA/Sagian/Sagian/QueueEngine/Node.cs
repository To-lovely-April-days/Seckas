 

using System;

namespace Sagian.QueueEngine
{
  public class Node
  {
    private string _Name;
    private EdgeList _InEdges;
    private EdgeList _OutEdges;
    private Graph _Graph;
    private Node _Next;
    private Node _Prev;

    public Node()
      : this("")
    {
    }

    public Node(string name)
    {
      this._Name = name;
      this._InEdges = new EdgeList();
      this._OutEdges = new EdgeList();
    }

    public string Name
    {
      get => this._Name;
      set => this._Name = value;
    }

    public bool IsFrontierNode => this._InEdges.Count == 0;

    public EdgeList InEdges => this._InEdges;

    public EdgeList OutEdges => this._OutEdges;

    public void Remove()
    {
      if (this._Graph == null)
        throw new Exception(string.Format("node {0} is not in a graph", (object) this));
      while (this._InEdges.Count > 0)
        this._InEdges[0].Remove();
      while (this._OutEdges.Count > 0)
        this._OutEdges[0].Remove();
      if (this._Prev == null)
        this._Graph.First = this._Next;
      else
        this._Prev.Next = this._Next;
      if (this._Next != null)
        this._Next.Prev = this._Prev;
      if (this._Next == null)
        this._Graph.Last = this._Prev;
      else
        this._Next.Prev = this._Prev;
      if (this._Prev != null)
        this._Prev.Next = this._Next;
      this._Graph = (Graph) null;
      this._Prev = (Node) null;
      this._Next = (Node) null;
    }

    internal void Add(Graph graph, Node prev)
    {
      if (this._Graph != null)
        throw new Exception(string.Format("node {0} is already in graph {1}", (object) this, (object) this._Graph));
      if (this._InEdges.Count > 0 || this._OutEdges.Count > 0)
        throw new Exception(string.Format("node {0} has an edge", (object) prev));
      this._Graph = graph;
      this._Next = (Node) null;
      this._Prev = prev;
      if (prev == null)
        return;
      prev.Next = this;
    }

    internal Graph Graph => this._Graph;

    internal Node Next
    {
      get => this._Next;
      set => this._Next = value;
    }

    internal Node Prev
    {
      get => this._Prev;
      set => this._Prev = value;
    }

    internal void AddInEdge(Edge edge) => this._InEdges.Add(edge);

    internal void AddOutEdge(Edge edge) => this._OutEdges.Add(edge);

    internal void RemoveInEdge(Edge edge) => this._InEdges.Remove(edge);

    internal void RemoveOutEdge(Edge edge) => this._OutEdges.Remove(edge);
  }
}
