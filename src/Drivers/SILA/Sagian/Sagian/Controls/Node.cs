
// Type: Sagian.Controls.Node




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [TypeConverter(typeof (NodeConverter))]
  public class Node
  {
    protected TreeBase _Tree;
    private Node _Parent;
    private NodeCollection _Children;
    private bool _SetHasChildren = false;
    private bool _HasChildren = false;
    private int _CaptionWidth = -1;
    private string _Text;
    private int _ImageIndex = -1;
    private Image _Image = (Image) null;
    private bool _Expanded;
    private bool _FocusingControl;
    private bool _Focused;
    protected internal bool UpdateTree = true;
    private int _Height = 0;
    private bool _Selected;
    private CheckState _CheckState = CheckState.Unchecked;
    private CheckStyle _CheckStyle;
    private object _Tag;
    internal Node _FirstChild = (Node) null;
    internal Node _LastChild = (Node) null;
    internal Node _NextSibling = (Node) null;
    internal Node _PreviousSibling = (Node) null;
    internal int _Index = -1;
    internal int _ChildCount = 0;
    internal int _TotalChildCount = 0;
    private NodeItemCollection _Items;
    private int _ExpandedVisibleChildHeight = 0;
    protected Control _HostedControl;
    private bool _ResizeControl = false;

    public event EventHandler VisibleChildHeightChanged;

    protected virtual void OnVisibleChildHeightChanged(EventArgs e)
    {
      if (this.VisibleChildHeightChanged == null)
        return;
      this.VisibleChildHeightChanged((object) this, e);
    }

    public TreeBase Tree => this._Tree;

    public Node(TreeBase tree)
    {
      this._Tree = tree;
      this._Items = new NodeItemCollection(this);
      this._Children = new NodeCollection(this);
    }

    public Node()
      : this((TreeBase) null)
    {
    }

    public void CopyTo(Node n)
    {
      n.Text = this.Text;
      n.ImageIndex = this.ImageIndex;
      n.CheckStyle = this.CheckStyle;
      n.CheckState = this.CheckState;
      n.Tag = this.Tag;
      this.Items.CopyTo(n.Items);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public Node Parent => this._Parent;

    protected internal void SetParent(Node parent)
    {
      this._Parent = parent;
      if (parent != null)
        this.SetTree(this.Parent._Tree);
      else
        this.SetTree((TreeBase) null);
    }

    protected internal void SetTree(TreeBase tree)
    {
      if (this._Tree == tree)
        return;
      this._Tree = tree;
      if (this._Tree != null && this._HostedControl != null)
      {
        this._HostedControl.TabIndex = this.OverallIndex;
        this._Tree.UpdateHostedControlColors(this, this._Tree.ContainsFocus);
      }
      foreach (Node child in (IEnumerable) this.Children)
        child.SetTree(tree);
      if (this._Tree == null)
        return;
      if (this._Selected)
      {
        this._Selected = false;
        this.Selected = true;
      }
      if (!this._Focused)
        return;
      this._Focused = false;
      tree.FocusedNode = this;
    }

    internal void NodeItemTextChanged(int itemIndex)
    {
      if (this._Tree == null)
        return;
      this._Tree.PerformNodeItemTextChanged(this, itemIndex);
    }

    internal void NodeItemAdded(int itemIndex)
    {
      if (this._Tree == null)
        return;
      this._Tree.PerformNodeItemAdded(this, itemIndex);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsFirst => this._Parent == null || this == this._Parent.FirstChild;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool IsLast => this._Parent == null || this == this._Parent.LastChild;

    [Category("Node")]
    [Description("The children of this node.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public NodeCollection Children => this._Children;

    public void ResetHasChildren() => this._SetHasChildren = false;

    public bool ShouldSerializeHasChildren() => this._SetHasChildren;

    [Description("Indicates if children exist for this node.")]
    [Category("Node")]
    public bool HasChildren
    {
      get => this._SetHasChildren ? this._HasChildren : this._Children.Count > 0;
      set
      {
        this._SetHasChildren = true;
        if (value == this._HasChildren)
          return;
        this._HasChildren = value;
        this.InvalidateColumn(0);
      }
    }

    public int CaptionWidth
    {
      get
      {
        if (this._CaptionWidth < 0)
        {
          if (this._Tree == null)
            return 0;
          this._CaptionWidth = this._Tree.NodeCaptionWidth(this);
        }
        return this._CaptionWidth;
      }
    }

    public void ClearCaptionWidth(bool updateChildren)
    {
      this._CaptionWidth = -1;
      if (!updateChildren)
        return;
      foreach (Node child in (IEnumerable) this._Children)
        child.ClearCaptionWidth(true);
    }

    [Category("Node")]
    [DefaultValue(null)]
    [Description("The text to display for this node.")]
    public string Text
    {
      get => this._Text;
      set
      {
        if (value == this._Text)
          return;
        if (this._Tree != null)
        {
          if (this._Tree.EditingNode == this)
            this._Tree.CancelEdit();
          this._Tree.PerformNodeTextChanging(this, ref value);
        }
        if (value == this._Text)
          return;
        this.ClearCaptionWidth(false);
        this.InvalidateColumn(0);
        this._Text = value;
        if (this._Tree != null)
          this._Tree.PerformNodeTextChanged(this);
        this.InvalidateColumn(0);
      }
    }

    [Description("The index into the tree's Images for the image to display.")]
    [DefaultValue(-1)]
    [Category("Node")]
    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        if (value == this._ImageIndex)
          return;
        this.InvalidateColumn(0);
        this._ImageIndex = value;
        this.InvalidateColumn(0);
      }
    }

    [DefaultValue(null)]
    [Description("The image that will be displayed for this node.  If you set this property to some non-null value, it will take precedence over the ImageList property.")]
    public Image Image
    {
      get
      {
        if (this._Image != null)
          return this._Image;
        return this.HasImageFromImageList ? this._Tree.Images.Images[this.ImageIndex] : (Image) null;
      }
      set
      {
        this.InvalidateColumn(0);
        this._Image = value;
        this.InvalidateColumn(0);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool HasImageFromImageList => this._Tree != null && this._Tree.Images != null && this._ImageIndex >= 0 && this._ImageIndex < this._Tree.Images.Images.Count;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool HasImage => this.HasImageFromImageList || this._Image != null;

    [Description("Toggles whether the node's children are visible.")]
    [Category("Node")]
    [DefaultValue(false)]
    public bool Expanded
    {
      get => this._Expanded;
      set
      {
        if (value == this._Expanded || this._Tree != null && !this._Tree.CanExpandChange(this))
          return;
        this._Expanded = value;
        this.OnExpandedChanged();
        if (this._Tree == null)
          return;
        this.UpdateParentVisibleChildHeight();
        this.InvalidateNodes();
        this._Tree.ExpandedChanged(this);
      }
    }

    public event EventHandler ExpandedChanged;

    protected virtual void OnExpandedChanged()
    {
      if (this.ExpandedChanged == null)
        return;
      this.ExpandedChanged((object) this, EventArgs.Empty);
    }

    private void UpdateParentVisibleChildHeight()
    {
      if (this._Parent == null)
        return;
      this._Parent.AddToExpVisibleChildHeight(this.Expanded ? this._ExpandedVisibleChildHeight : -this._ExpandedVisibleChildHeight);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    protected bool FocusingControl => this._FocusingControl;

    protected internal bool GiveControlFocus(bool force)
    {
      if (this._HostedControl == null || !force && !this._Tree.ContainsFocus || !this._HostedControl.CanFocus)
        return false;
      this._FocusingControl = true;
      try
      {
        this._HostedControl.GetNextControl((Control) null, true)?.Focus();
        return this._HostedControl.ContainsFocus;
      }
      finally
      {
        this._FocusingControl = false;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Focused
    {
      get => this._Focused;
      set
      {
        if (this._Tree == null || value == this._Focused)
          return;
        this._Focused = value;
        this.OnFocusedChanged();
        if (value)
        {
          this.GiveControlFocus(false);
          this._Tree.FocusedNode = this;
        }
        else if (this._Tree.FocusedNode == this)
        {
          if (this._HostedControl != null && this._Tree.ContainsFocus)
            this._Tree.Focus();
          this._Tree.FocusedNode = (Node) null;
        }
        if (this._Tree.FullRowSelect)
          this.Invalidate();
        else
          this.InvalidateColumn(0);
      }
    }

    public event EventHandler FocusedChanged;

    protected virtual void OnFocusedChanged()
    {
      if (this.FocusedChanged == null)
        return;
      this.FocusedChanged((object) this, EventArgs.Empty);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Height
    {
      get
      {
        if (this._Height != 0)
          return this._Height;
        return this._Tree != null ? this._Tree.NodeHeight : 18;
      }
      set
      {
        if (value == this._Height)
          return;
        int num = value != 0 ? value - this.Height : (this._Tree == null ? 18 - this.Height : this._Tree.NodeHeight - this.Height);
        this._Height = value;
        if (this.Parent != null)
          this.Parent.AddToExpVisibleChildHeight(num);
        if (this._Tree == null)
          return;
        if (this.UpdateTree)
          this._Tree.UpdateNodeHeight(this, num);
        this.InvalidateNodes();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool Selected
    {
      get => this._Selected;
      set
      {
        if (value == this._Selected || this._Tree != null && !this._Tree.CanSelectionChange(this))
          return;
        this._Selected = value;
        this.OnSelectedChanged();
        if (this._Tree == null)
          return;
        this._Tree.SelectedChanged(this);
        if (this._Tree.FullRowSelect)
          this.Invalidate();
        else
          this.InvalidateColumn(0);
      }
    }

    public event EventHandler SelectedChanged;

    protected virtual void OnSelectedChanged()
    {
      if (this.SelectedChanged == null)
        return;
      this.SelectedChanged((object) this, EventArgs.Empty);
    }

    [Description("The state of the check associated with this node.")]
    [DefaultValue(CheckState.Unchecked)]
    [Category("Node")]
    public CheckState CheckState
    {
      get => this._CheckState;
      set
      {
        if (this.Parent != null)
        {
          switch (this.Parent.CheckStyle)
          {
            case CheckStyle.None:
              value = CheckState.Unchecked;
              break;
            case CheckStyle.Simple:
              if (value == CheckState.Indeterminate)
                return;
              break;
            case CheckStyle.Radio:
              switch (value)
              {
                case CheckState.Checked:
                  this.Parent.UncheckOthers(this);
                  break;
                case CheckState.Indeterminate:
                  return;
              }
              break;
          }
        }
        if (value == this._CheckState || this._Tree != null && !this._Tree.CanCheckStateChange(this))
          return;
        this._CheckState = value;
        if (this._Tree == null)
          return;
        this._Tree.CheckStateChanged(this);
        if (this._Tree.Updating)
          return;
        this._Tree.Invalidate(this._Tree.NodeRectangle(this, NodeHitTest.Check));
      }
    }

    internal void UncheckOthers(Node checkedChild)
    {
      foreach (Node child in (IEnumerable) this.Children)
      {
        if (child != checkedChild)
          child.CheckState = CheckState.Unchecked;
      }
    }

    [Description("The style of checks visible for this node's children.")]
    [DefaultValue(CheckStyle.None)]
    [Category("Node")]
    public CheckStyle CheckStyle
    {
      get => this._CheckStyle;
      set
      {
        if (value == this._CheckStyle)
          return;
        this._CheckStyle = value;
        this.InvalidateNodes();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int Level
    {
      get
      {
        int level = 0;
        Node parent = this.Parent;
        while (parent != null)
        {
          parent = parent.Parent;
          ++level;
        }
        return level;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int VisibleIndex
    {
      get
      {
        int visibleIndex = -1;
        for (Node node = this; node.Parent != null; node = node.Parent)
        {
          visibleIndex += node._Index + 1;
          for (Node previousSibling = node.PreviousSibling; previousSibling != null; previousSibling = previousSibling.PreviousSibling)
            visibleIndex += previousSibling.VisibleChildCount;
        }
        return visibleIndex;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int OverallIndex
    {
      get
      {
        int overallIndex = -1;
        for (Node node = this; node.Parent != null; node = node.Parent)
        {
          overallIndex += node._Index + 1;
          for (Node previousSibling = node.PreviousSibling; previousSibling != null; previousSibling = previousSibling.PreviousSibling)
            overallIndex += previousSibling.TotalChildCount;
        }
        return overallIndex;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool HasCheck => this._Parent != null && this._Parent.CheckStyle != CheckStyle.None;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public Node FirstChild => this._FirstChild;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Node LastChild => this._LastChild;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Node NextSibling => this._NextSibling;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Node PreviousSibling => this._PreviousSibling;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int Index => this._Index;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int ChildCount => this._ChildCount;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TotalChildCount => this._TotalChildCount;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int VisibleChildCount
    {
      get
      {
        if (!this._Expanded)
          return 0;
        int childCount = this._ChildCount;
        for (Node node = this._FirstChild; node != null; node = node.NextSibling)
          childCount += node.VisibleChildCount;
        return childCount;
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public NodeItemCollection Items => this._Items;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool IsHot => this._Tree != null && this == this._Tree.CurrentHotNode;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int ExpandedVisibleChildHeight
    {
      get => this._ExpandedVisibleChildHeight;
      set
      {
        if (this._ExpandedVisibleChildHeight == value)
          return;
        this._ExpandedVisibleChildHeight = value;
        if (!this.Expanded)
          return;
        this.OnVisibleChildHeightChanged(EventArgs.Empty);
      }
    }

    public int VisibleChildHeight
    {
      get
      {
        if (!this.Expanded)
          return 0;
        return this._Tree == null || this._Tree.VariableNodeHeights ? this.ExpandedVisibleChildHeight : this.ChildCount * this._Tree.NodeHeight;
      }
    }

    public void Invalidate()
    {
      if (this._Tree == null || this._Tree.Updating)
        return;
      this._Tree.InvalidateNode(this);
    }

    public void InvalidateColumn(int column)
    {
      if (this._Tree == null || this._Tree.Updating)
        return;
      this._Tree.Invalidate(this._Tree.NodeRectangle(this, NodeHitTest.Item, column));
    }

    public void InvalidateNodes()
    {
      if (this._Tree == null || this._Tree.Updating)
        return;
      this._Tree.InvalidateFromNode(this);
    }

    internal void NodeRemoved(Node n)
    {
      if (this._Tree == null)
        return;
      this._Tree.PerformNodeRemoved(n);
      if (n.PreviousSibling == null)
        this._Tree.InvalidateFromNode(this);
      else
        this._Tree.InvalidateFromNode(n.PreviousSibling);
    }

    internal void NodeAdded(Node n)
    {
      if (this._Tree == null)
        return;
      this._Tree.PerformNodeAdded(n);
      if (n.PreviousSibling == null)
        this._Tree.InvalidateFromNode(this);
      else
        this._Tree.InvalidateFromNode(n.PreviousSibling);
    }

    internal void BeginClear()
    {
      if (this._Tree == null)
        return;
      this._Tree.BeginUpdate();
    }

    internal void EndClear()
    {
      if (this._Tree == null)
        return;
      this._Tree.EndUpdate();
    }

    internal void AddToChildCount(int delta)
    {
      this._TotalChildCount += delta;
      if (this._Parent == null)
        return;
      this._Parent.AddToChildCount(delta);
    }

    internal void AddToExpVisibleChildHeight(int height)
    {
      this.ExpandedVisibleChildHeight += height;
      if (this._Parent == null || !this.Expanded)
        return;
      this._Parent.AddToExpVisibleChildHeight(height);
    }

    public virtual void PaintNodeContents(NodePaintingTools npt)
    {
    }

    public virtual void HitNodeContents(MouseEventArgs e)
    {
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Control HostedControl
    {
      get => this._HostedControl;
      set
      {
        if (value == this._HostedControl)
          return;
        if (this.HostedControl != null)
          this.DetachFromControl();
        this._HostedControl = value;
        if (this._HostedControl == null)
          return;
        this.UpdateTree = false;
        try
        {
          this.Height = this._HostedControl.ClientSize.Height;
        }
        finally
        {
          this.UpdateTree = true;
        }
        if (this._Tree != null)
        {
          this._HostedControl.TabIndex = this.OverallIndex;
          this._Tree.UpdateHostedControlColors(this, this._Tree.ContainsFocus);
        }
        this.AttachToControl();
      }
    }

    [Description("Indicates whether the control should be resized to the width of the tree.")]
    [DefaultValue(false)]
    public bool ResizeControl
    {
      get => this._ResizeControl;
      set => this._ResizeControl = value;
    }

    [Obsolete("This method has been replaced with SetHostedControlBounds().", false)]
    public virtual void SetHostSize(Size size)
    {
    }

    protected virtual void AttachToControl()
    {
      this._HostedControl.Click += new EventHandler(this._HostedControl_Click);
      this._HostedControl.Resize += new EventHandler(this._HostedControl_Resize);
      this._HostedControl.GotFocus += new EventHandler(this._HostedControl_GotFocus);
      this._HostedControl.LostFocus += new EventHandler(this._HostedControl_LostFocus);
      this._HostedControl.Enter += new EventHandler(this._HostedControl_GotFocus);
      this._HostedControl.Leave += new EventHandler(this._HostedControl_LostFocus);
      if (this._Tree == null)
        return;
      this._Tree.PerformNodeControlAdded(this);
    }

    protected virtual void DetachFromControl()
    {
      this._HostedControl.Click -= new EventHandler(this._HostedControl_Click);
      this._HostedControl.Resize -= new EventHandler(this._HostedControl_Resize);
      this._HostedControl.GotFocus -= new EventHandler(this._HostedControl_GotFocus);
      this._HostedControl.LostFocus -= new EventHandler(this._HostedControl_LostFocus);
      this._HostedControl.Enter -= new EventHandler(this._HostedControl_GotFocus);
      this._HostedControl.Leave -= new EventHandler(this._HostedControl_LostFocus);
      if (this._Tree == null)
        return;
      this._Tree.PerformNodeControlRemoved(this);
    }

    private void _HostedControl_Click(object sender, EventArgs e)
    {
      if (this._Tree == null)
        return;
      this._Tree.SelectNode(this);
      this.Focused = true;
      if (this._Tree.ContainsFocus)
        return;
      this._Tree.Focus();
    }

    private void _HostedControl_Resize(object sender, EventArgs e) => this.Height = this._HostedControl.Height;

    private void _HostedControl_GotFocus(object sender, EventArgs e)
    {
      if (this._Tree == null)
        return;
      if (!this.FocusingControl && (!this.Focused || !this.Selected))
      {
        this._Tree.SelectNode(this);
        this.Focused = true;
      }
      this._Tree.UpdateHostedControlColors(this, this._Tree.ContainsFocus);
    }

    private void _HostedControl_LostFocus(object sender, EventArgs e)
    {
      if (this._Tree == null)
        return;
      this._Tree.UpdateHostedControlColors(this, this._Tree.ContainsFocus);
    }

    public void SetHostedControlBounds(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this.HostedControl == null)
        return;
      this.OnSetHostedControlBounds(x, y, width, height, specified);
    }

    protected virtual void OnSetHostedControlBounds(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this.ResizeControl)
        this.HostedControl.SetBounds(x, y, width, height, specified);
      else
        this.HostedControl.SetBounds(x, y, 0, 0, specified & BoundsSpecified.Location);
    }

    public void SetHostedControlColors(bool focused, Color backColor, Color foreColor)
    {
      if (this._HostedControl == null)
        return;
      this.OnSetHostedControlColors(focused, backColor, foreColor);
    }

    protected virtual void OnSetHostedControlColors(bool focused, Color backColor, Color foreColor)
    {
      this._HostedControl.BackColor = backColor;
      this._HostedControl.ForeColor = foreColor;
    }
  }
}
