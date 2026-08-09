 
namespace Sagian.QueueEngine
{
  public class Edge
  {
    private Node _From;
    private Node _To;

    public Edge(Node from, Node to)
    {
      this._From = from;
      this._To = to;
    }

    public Node From => this._From;

    public Node To => this._To;

    public void Remove()
    {
      this._From.RemoveOutEdge(this);
      this._To.RemoveInEdge(this);
    }
  }
}
