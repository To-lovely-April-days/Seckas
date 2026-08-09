
// Type: Sagian.Controls.DragDropTree




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class DragDropTree : TreeBase
  {
    private IContainer components = (IContainer) null;
    private DragImageManager dragImageManager1;
    private Brush _DragHighlightBrush = SystemBrushes.Highlight;
    private Node _DragHighlightedNode = (Node) null;
    private Node _DrawLineNode = (Node) null;
    private NodeDropType _DrawLineType = NodeDropType.Above;
    private IComparer _NodeSorter = (IComparer) new NodeComparer();
    private bool _AutoSort = false;
    private bool _AllowDropUnder = true;
    private bool _AllowDropBetween = false;
    private bool _ShowDropBetweenLine = true;
    private NodeDataEventArgs _DraggingNodes;

    public DragDropTree() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        if (!this.dragImageManager1.IsDisposed)
          this.dragImageManager1.Dispose();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      this.dragImageManager1 = new DragImageManager(this.components);
      this.BeginInit();
      this.dragImageManager1.AutoDragEnd += new AutoDragEventHandler(this.dragImageManager1_AutoDragEnd);
      this.dragImageManager1.AutoDragBegin += new AutoDragEventHandler(this.dragImageManager1_AutoDragBegin);
      this.AllowDrop = true;
      this.dragImageManager1.SetEnableAutoDrag((Control) this, true);
      this.EndInit();
    }

    public event NodeDraggingEventHandler BeforeNodesDragged;

    public event NodeDragEventHandler AfterNodesDragged;

    public event NodeDroppingEventHandler BeforeNodesDropped;

    public event NodeDropEventHandler AfterNodesDropped;

    public event NodeDataEventHandler GetDragData;

    public event NodeDataEventHandler ReleaseDragData;

    protected virtual void OnBeforeNodesDragged(NodeDraggingEventArgs e)
    {
      if (this.BeforeNodesDragged == null)
        return;
      this.BeforeNodesDragged((object) this, e);
    }

    protected virtual void OnAfterNodesDragged(NodeDragEventArgs e)
    {
      if (this.AfterNodesDragged == null)
        return;
      this.AfterNodesDragged((object) this, e);
    }

    protected virtual void OnBeforeNodesDropped(NodeDroppingEventArgs e)
    {
      if (this.BeforeNodesDropped == null)
        return;
      this.BeforeNodesDropped((object) this, e);
    }

    protected virtual void OnAfterNodesDropped(NodeDropEventArgs e)
    {
      if (this.AfterNodesDropped == null)
        return;
      this.AfterNodesDropped((object) this, e);
    }

    protected virtual void OnGetDragData(NodeDataEventArgs e)
    {
      if (this.GetDragData == null)
        return;
      this.GetDragData((object) this, e);
    }

    protected virtual void OnReleaseDragData(NodeDataEventArgs e)
    {
      if (this.ReleaseDragData == null)
        return;
      this.ReleaseDragData((object) this, e);
    }

    public Brush DragHighlightBrush => this._DragHighlightBrush;

    protected Node DragHighlightedNode
    {
      get => this._DragHighlightedNode;
      set
      {
        if (this._DragHighlightedNode == value)
          return;
        this._DragHighlightedNode = value;
        this.Invalidate();
      }
    }

    protected Node DrawLineNode
    {
      get => this._DrawLineNode;
      set
      {
        if (this._DrawLineNode == value)
          return;
        this._DrawLineNode = value;
        this.Invalidate();
      }
    }

    protected NodeDropType DrawLineType
    {
      get => this._DrawLineType;
      set
      {
        if (this._DrawLineType == value)
          return;
        this._DrawLineType = value;
        this.Invalidate();
      }
    }

    public IComparer NodeSorter
    {
      get => this._NodeSorter;
      set => this._NodeSorter = value;
    }

    public bool AutoSort
    {
      get => this._AutoSort;
      set => this._AutoSort = value;
    }

    [DefaultValue(true)]
    public bool AllowDropUnder
    {
      get => this._AllowDropUnder;
      set => this._AllowDropUnder = value;
    }

    [DefaultValue(false)]
    public bool AllowDropBetween
    {
      get => this._AllowDropBetween;
      set => this._AllowDropBetween = value;
    }

    [DefaultValue(true)]
    public bool ShowDropBetweenLine
    {
      get => this._ShowDropBetweenLine;
      set => this._ShowDropBetweenLine = value;
    }

    private DragImageManager DragManager => this.dragImageManager1;

    protected NodeList SelectedNodesSortedByIndex
    {
      get
      {
        NodeList nodesSortedByIndex = new NodeList(this.SelectedNodes);
        nodesSortedByIndex.SortByIndex();
        return nodesSortedByIndex;
      }
    }

    public void SetSelectedNodes(NodeList nodes)
    {
      if (nodes.Count == 1)
      {
        this.SelectNode(nodes[0]);
      }
      else
      {
        this.ClearSelected();
        foreach (Node node in (CollectionBase) nodes)
          node.Selected = true;
      }
    }

    public virtual Image MakeDragImage(NodeList nodes)
    {
      if (nodes.Count == 0)
        return (Image) null;
      Rectangle dragImageBounds1 = this.GetDragImageBounds(nodes);
      Bitmap bitmap = new Bitmap(dragImageBounds1.Width, dragImageBounds1.Height);
      using (Graphics g = Graphics.FromImage((Image) bitmap))
      {
        g.TranslateTransform((float) -dragImageBounds1.X, (float) -dragImageBounds1.Y);
        g.Clear(Color.Transparent);
        foreach (Node node in (CollectionBase) nodes)
        {
          Rectangle dragImageBounds2 = this.GetDragImageBounds(node);
          Point origin = new Point(dragImageBounds2.X, dragImageBounds2.Y);
          Point location = dragImageBounds2.Location;
          this.OnPaintNode((PaintNodeEventArgs) new DragDropTree.PaintDragImageEventArgs(g, dragImageBounds1, origin, node, Pens.Transparent, location));
        }
      }
      return (Image) bitmap;
    }

    public void MoveNodeAbove(Node node, Node sibling) => this.MoveNodeUpOrDown(node, sibling, 0);

    public void MoveNodeBelow(Node node, Node sibling) => this.MoveNodeUpOrDown(node, sibling, 1);

    public void MoveNodeToBottom(Node node)
    {
      if (this.Nodes.Count == 0)
        this.MoveNodeUnder(node, this.Nodes.Owner);
      else
        this.MoveNodeBelow(node, this.Nodes[this.Nodes.Count - 1]);
    }

    public void SelectAll()
    {
      foreach (Node node in (IEnumerable) this.Nodes)
        this.SelectAll(node);
    }

    protected void SelectAll(Node node)
    {
      node.Selected = true;
      this.SelectChildren(node);
    }

    public void SelectChildren(Node node)
    {
      foreach (Node child in (IEnumerable) node.Children)
        this.SelectAll(child);
    }

    public void HideDragImage() => this.dragImageManager1.HideDragImage();

    protected bool CanDragNodes(NodeList nodes)
    {
      NodeDraggingEventArgs e = new NodeDraggingEventArgs(nodes);
      this.OnBeforeNodesDragged(e);
      return !e.Cancel;
    }

    protected bool CanDropNodes(NodeList nodes, Node dropOnNode, NodeDropType dropType)
    {
      NodeDroppingEventArgs e = new NodeDroppingEventArgs(nodes, dropOnNode, dropType);
      this.OnBeforeNodesDropped(e);
      return !e.Cancel;
    }

    protected Rectangle GetDragImageBounds(Node node) => Rectangle.Union(Rectangle.Union(this.NodeRectangle(node, NodeHitTest.Caption), this.NodeRectangle(node, NodeHitTest.Icon)), this.NodeRectangle(node, NodeHitTest.PlusMinus));

    protected Rectangle GetDragImageBounds(NodeList nodes)
    {
      Rectangle a = Rectangle.Empty;
      foreach (Node node in (CollectionBase) nodes)
      {
        Rectangle dragImageBounds = this.GetDragImageBounds(node);
        a = !a.IsEmpty ? Rectangle.Union(a, dragImageBounds) : dragImageBounds;
      }
      return a;
    }

    protected Point GetHotSpot(NodeList nodes, Point mouse)
    {
      Rectangle dragImageBounds = this.GetDragImageBounds(nodes);
      return new Point(mouse.X - dragImageBounds.X, mouse.Y - dragImageBounds.Y);
    }

    protected static bool IsInUpperPortion(Rectangle rect, Point p, double fraction)
    {
      int num = rect.Y + (int) ((double) rect.Height * fraction);
      return p.Y >= rect.Y && p.Y <= num;
    }

    protected static bool IsInLowerPortion(Rectangle rect, Point p, double fraction)
    {
      int num = rect.Y + rect.Height - (int) ((double) rect.Height * fraction);
      return p.Y >= num && p.Y <= rect.Y + rect.Height;
    }

    protected bool CanDropNodes(
      NodeList nodes,
      DragEventArgs e,
      out Node dropNode,
      out NodeDropType dropType)
    {
      Point client = this.PointToClient(new Point(e.X, e.Y));
      Node hitNode;
      int columnIndex;
      NodeHitTest area = this.HitTest(client.X, client.Y, out hitNode, out columnIndex);
      if (hitNode != null)
      {
        if (this.AllowDropBetween)
        {
          double fraction = this.AllowDropUnder ? 0.3 : 0.5;
          Rectangle rect = this.NodeRectangle(hitNode, area, columnIndex);
          if (DragDropTree.IsInUpperPortion(rect, client, fraction))
          {
            dropNode = hitNode;
            dropType = NodeDropType.Above;
            return this.CanDropNodes(nodes, hitNode, dropType);
          }
          if (DragDropTree.IsInLowerPortion(rect, client, fraction))
          {
            dropNode = hitNode;
            dropType = NodeDropType.Below;
            return this.CanDropNodes(nodes, hitNode, dropType);
          }
        }
        if (this.AllowDropUnder)
        {
          dropNode = hitNode;
          dropType = NodeDropType.Under;
          return this.CanDropNodes(nodes, hitNode, dropType);
        }
      }
      else if (area == NodeHitTest.Nowhere && this.AllowDropBetween)
      {
        if (this.Nodes.Count == 0)
        {
          dropNode = (Node) null;
          dropType = NodeDropType.Under;
          return this.CanDropNodes(nodes, this.Nodes.Owner, NodeDropType.Under);
        }
        dropNode = this.Nodes[this.Nodes.Count - 1];
        dropType = NodeDropType.Below;
        return this.CanDropNodes(nodes, dropNode, NodeDropType.Below);
      }
      dropNode = (Node) null;
      dropType = NodeDropType.Under;
      return false;
    }

    protected Node MoveNode(Node node, Node droppedOn, NodeDropType dropType)
    {
      if (droppedOn == null)
      {
        this.MoveNodeUnder(node, this.Nodes.Owner);
        return node;
      }
      switch (dropType)
      {
        case NodeDropType.Above:
          this.MoveNodeAbove(node, droppedOn);
          return droppedOn;
        case NodeDropType.Below:
          this.MoveNodeBelow(node, droppedOn);
          return node;
        case NodeDropType.Under:
          this.MoveNodeUnder(node, droppedOn);
          return droppedOn;
        default:
          return (Node) null;
      }
    }

    protected void MoveNodeUpOrDown(Node node, Node sibling, int offset)
    {
      if (node == sibling)
        return;
      node.Focused = false;
      node.Selected = false;
      if (node.Parent != null)
        node.Parent.Children.Remove(node);
      if (this.AutoSort)
      {
        sibling.Parent.Children.Insert(node, this.NodeSorter);
      }
      else
      {
        int index = sibling.Index + offset;
        sibling.Parent.Children.Insert(index, node);
      }
      node.Focused = true;
      node.Selected = true;
    }

    protected void MoveNodeUnder(Node node, Node parent)
    {
      if (this.NodeIsDescendentOf(parent, node) || node == parent)
        return;
      node.Focused = false;
      node.Selected = false;
      if (node.Parent != null)
        node.Parent.Children.Remove(node);
      if (this.AutoSort)
        parent.Children.Insert(node, this.NodeSorter);
      else
        parent.Children.Add(node);
      node.Focused = true;
      node.Selected = true;
      parent.Expanded = true;
    }

    protected bool NodeIsDescendentOf(Node n1, Node n2)
    {
      foreach (Node child in (IEnumerable) n2.Children)
      {
        if (child == n1 || this.NodeIsDescendentOf(n1, child))
          return true;
      }
      return false;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      NodeHitTest nodeHitTest = this.HitTest(e.X, e.Y, out Node _, out int _);
      DragImageManager dragImageManager1 = this.dragImageManager1;
      int num;
      if (e.Button == MouseButtons.Left)
      {
        switch (nodeHitTest)
        {
          case NodeHitTest.Icon:
          case NodeHitTest.Caption:
            num = 1;
            break;
          case NodeHitTest.Item:
            num = this.FullRowSelect ? 1 : 0;
            break;
          default:
            num = 0;
            break;
        }
      }
      else
        num = 0;
      dragImageManager1.SetEnableAutoDrag((Control) this, num != 0);
      base.OnMouseDown(e);
    }

    private void dragImageManager1_AutoDragBegin(object sender, AutoDragEventArgs e)
    {
      if (this.SelectedNodeCount == 0)
        return;
      NodeList nodesSortedByIndex = this.SelectedNodesSortedByIndex;
      if (!this.CanDragNodes(nodesSortedByIndex))
        return;
      this._DraggingNodes = new NodeDataEventArgs(nodesSortedByIndex, DragDropEffects.Move);
      this.OnGetDragData(this._DraggingNodes);
      e.Data = this._DraggingNodes.Data;
      e.DragImage = this.MakeDragImage(nodesSortedByIndex);
      e.AllowedEffects = this._DraggingNodes.Effects;
      e.HotSpot = this.GetHotSpot(nodesSortedByIndex, new Point(e.X, e.Y));
      this.OnAfterNodesDragged(new NodeDragEventArgs(nodesSortedByIndex));
    }

    private void dragImageManager1_AutoDragEnd(object sender, AutoDragEventArgs e)
    {
      this.DragHighlightedNode = (Node) null;
      this.DrawLineNode = (Node) null;
      this.OnReleaseDragData(this._DraggingNodes);
      this._DraggingNodes = (NodeDataEventArgs) null;
    }

    protected override void OnDragDrop(DragEventArgs e)
    {
      this.DragHighlightedNode = (Node) null;
      this.DrawLineNode = (Node) null;
      if (e.Data.GetDataPresent(typeof (NodeList)))
      {
        NodeList data = (NodeList) e.Data.GetData(typeof (NodeList));
        Node dropNode;
        NodeDropType dropType;
        if (this.CanDropNodes(data, e, out dropNode, out dropType))
        {
          this.DoNodesDropped(data, dropNode, dropType);
          this.OnAfterNodesDropped(new NodeDropEventArgs(data, dropNode, dropType));
        }
      }
      base.OnDragDrop(e);
    }

    protected virtual void DoNodesDropped(NodeList nodes, Node dropNode, NodeDropType dropType)
    {
      foreach (Node node in (CollectionBase) nodes)
        dropNode = this.MoveNode(node, dropNode, dropType);
    }

    protected override void OnDragEnter(DragEventArgs e) => base.OnDragEnter(e);

    protected override void OnDragLeave(EventArgs e)
    {
      this.DragHighlightedNode = (Node) null;
      this.DrawLineNode = (Node) null;
      base.OnDragLeave(e);
    }

    protected override void OnDragOver(DragEventArgs e)
    {
      Node node1 = (Node) null;
      Node node2 = (Node) null;
      e.Effect = DragDropEffects.None;
      Node dropNode;
      NodeDropType dropType;
      if (e.Data.GetDataPresent(typeof (NodeList)) && this.CanDropNodes((NodeList) e.Data.GetData(typeof (NodeList)), e, out dropNode, out dropType))
      {
        if (dropType == NodeDropType.Under)
        {
          node1 = dropNode;
        }
        else
        {
          node2 = dropNode;
          this.DrawLineType = dropType;
        }
        e.Effect = DragDropEffects.Move;
      }
      this.DragHighlightedNode = node1;
      this.DrawLineNode = node2;
      base.OnDragOver(e);
    }

    protected override void OnNodeRowBrush(NodeBrushEventArgs e)
    {
      if (e.Node == this.DragHighlightedNode)
        e.Brush = this.DragHighlightBrush;
      base.OnNodeRowBrush(e);
    }

    protected override void OnNodeBackBrush(NodeBrushEventArgs e)
    {
      if (e.Node == this.DragHighlightedNode)
        e.Brush = this.DragHighlightBrush;
      base.OnNodeBackBrush(e);
    }

    protected override void PaintBackground(
      PaintNodeEventArgs e,
      Rectangle RowRect,
      int firstColMaxX,
      Brush back,
      Brush row)
    {
      if (e is DragDropTree.PaintDragImageEventArgs)
        return;
      base.PaintBackground(e, RowRect, firstColMaxX, back, row);
    }

    protected override void PaintCheck(PaintNodeEventArgs e, int maxX)
    {
      if (e is DragDropTree.PaintDragImageEventArgs)
        return;
      base.PaintCheck(e, maxX);
    }

    protected override void PaintFocus(
      PaintNodeEventArgs e,
      SizeF size,
      Rectangle RowRect,
      Rectangle CaptionRect)
    {
      if (e is DragDropTree.PaintDragImageEventArgs)
        return;
      base.PaintFocus(e, size, RowRect, CaptionRect);
    }

    protected override void PaintLines(PaintNodeEventArgs e, int maxX)
    {
      if (e is DragDropTree.PaintDragImageEventArgs)
        return;
      base.PaintLines(e, maxX);
    }

    protected override void PaintPlusMinus(PaintNodeEventArgs e, int maxX)
    {
      if (e is DragDropTree.PaintDragImageEventArgs)
        return;
      base.PaintPlusMinus(e, maxX);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      if (e is DragDropTree.PaintDragImageEventArgs)
        return;
      base.OnPaint(e);
      if (this.DrawLineNode == null || !this.ShowDropBetweenLine)
        return;
      this.DrawBarLine(e);
    }

    protected virtual void DrawBarLine(PaintEventArgs e)
    {
      Rectangle rectangle = this.NodeRectangle(this.DrawLineNode, NodeHitTest.Nowhere);
      if (rectangle.IsEmpty)
        return;
      if (this.DrawLineType == NodeDropType.Above)
      {
        int y = rectangle.Y;
        if (!e.ClipRectangle.Contains(0, y))
          return;
        this.DrawBarLine(e.Graphics, y);
      }
      else
      {
        if (this.DrawLineType != NodeDropType.Below)
          return;
        int y = rectangle.Y + rectangle.Height;
        if (!e.ClipRectangle.Contains(0, y))
          return;
        this.DrawBarLine(e.Graphics, y);
      }
    }

    protected void DrawBarLine(Graphics g, int y)
    {
      int x1 = 0;
      int width = this.Width;
      using (Pen pen = new Pen((Brush) new SolidBrush(Color.Blue), 2f))
        g.DrawLine(pen, x1, y, width, y);
    }

    private class PaintDragImageEventArgs : PaintNodeEventArgs
    {
      public PaintDragImageEventArgs(
        Graphics g,
        Rectangle clipRectangle,
        Point origin,
        Node node,
        Pen linesPen,
        Point originInTree)
        : base(g, clipRectangle, origin, node, linesPen, originInTree)
      {
      }
    }
  }
}
