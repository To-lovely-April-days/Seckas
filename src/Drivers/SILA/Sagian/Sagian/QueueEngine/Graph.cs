 
using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Utilities;

namespace Sagian.QueueEngine
{
  public class Graph
  {
    private Node _Last = (Node) null;
    private Node _First = (Node) null;

    public NodeList Nodes
    {
      get
      {
        NodeList nodes = new NodeList();
        for (Node node = this._First; node != null; node = node.Next)
          nodes.Add(node);
        return nodes;
      }
    }

    public NodeList Frontier
    {
      get
      {
        NodeList frontier = new NodeList();
        for (Node node = this._First; node != null; node = node.Next)
        {
          if (node.IsFrontierNode)
            frontier.Add(node);
        }
        return frontier;
      }
    }

    public void AddNode(Node node)
    {
      node.Add(this, this._Last);
      this._Last = node;
      if (this._First != null)
        return;
      this._First = node;
    }

    public void AddEdge(Edge edge)
    {
      Node from = edge.From;
      Node to = edge.To;
      if (from.Graph != this)
        throw new Exception(string.Format("from node of {0} is not in this graph", (object) edge));
      if (to.Graph != this)
        throw new Exception(string.Format("to node of {0} is not in this graph", (object) edge));
      from.AddOutEdge(edge);
      to.AddInEdge(edge);
    }

    internal Node Last
    {
      get => this._Last;
      set => this._Last = value;
    }

    internal Node First
    {
      get => this._First;
      set => this._First = value;
    }

    public Image RenderDot()
    {
      StringBuilder stringBuilder = new StringBuilder();
      int num = 0;
      foreach (Node node in (CollectionBase) this.Nodes)
      {
        ++num;
        node.Name = string.Format("Node{0}", (object) num);
      }
      NodeList frontier = this.Frontier;
      stringBuilder.Append("digraph GraphObject {\n");
      stringBuilder.Append("  node [fontname=Verdana, fontsize=10, style=filled, shape=box];\n");
      stringBuilder.Append("  edge [fontname=Verdana, fontsize=10];\n");
      foreach (Node node in (CollectionBase) this.Nodes)
      {
        string str = "lightgrey";
        if (frontier.Contains(node))
          str = "blue";
        stringBuilder.AppendFormat("  {0} [label={1}], color={2}];\n", (object) node.Name, (object) node.Name, (object) str);
        foreach (Edge outEdge in (CollectionBase) node.OutEdges)
          stringBuilder.AppendFormat("  {0} -> {1};\n", (object) outEdge.From.Name, (object) outEdge.To.Name);
      }
      stringBuilder.Append("}\n");
      return DotGraph.Render(stringBuilder.ToString());
    }
  }
}
