
// Type: Sagian.Controls.ColumnEditTree




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ColumnEditTree : TreeBase
  {
    private IContainer components = (IContainer) null;
    private ArrayList ControlsToDispose = new ArrayList();
    private Hashtable CurrentColumnEdit = new Hashtable();
    private bool _HideControlsOnEnterKey = true;
    private bool _HideControlsOnEscapeKey = true;
    private int _FocusedColumnIndex = 0;
    private bool _AllowSelection = true;
    private bool _ManageChildControlText = true;
    private Color _GridFocusColor = Color.Yellow;

    public ColumnEditTree() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.DisposeHiddenControls();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.BeginInit();
      this.AutoEdit = false;
      this.NodeHeight = 20;
      this.ReadOnly = true;
      this.EndInit();
    }

    [DefaultValue(true)]
    public bool HideControlsOnEnterKey
    {
      get => this._HideControlsOnEnterKey;
      set => this._HideControlsOnEnterKey = value;
    }

    [DefaultValue(true)]
    public bool HideControlsOnEscapeKey
    {
      get => this._HideControlsOnEscapeKey;
      set => this._HideControlsOnEscapeKey = value;
    }

    public int FocusedColumnIndex
    {
      get => this._FocusedColumnIndex;
      set
      {
        if (this._FocusedColumnIndex == value)
          return;
        this._FocusedColumnIndex = value;
        this.CapFocusedColumnIndex();
        if (!this.IsHandleCreated)
          return;
        this.HideChildControls(NodeControlVisibilityChangeReason.Selection);
        this.Invalidate();
      }
    }

    [DefaultValue(true)]
    public bool AllowSelection
    {
      get => this._AllowSelection;
      set
      {
        if (this._AllowSelection == value)
          return;
        this._AllowSelection = value;
        if (value)
          return;
        this.ClearSelected();
      }
    }

    [DefaultValue(true)]
    public bool ManageChildControlText
    {
      get => this._ManageChildControlText;
      set => this._ManageChildControlText = value;
    }

    public Color GridFocusColor
    {
      get => this._GridFocusColor;
      set => this._GridFocusColor = value;
    }

    public event ColumnEditEventHandler ColumnEdit;

    public event NodeTextChangingEventHandler ChildControlTextChanging;

    public event NodeTextChangedEventHandler ChildControlTextChanged;

    public event NodeControlVisibilityChangedEventHandler NodeControlShown;

    public event NodeControlVisibilityChangingEventHandler NodeControlShowing;

    public event NodeControlVisibilityChangedEventHandler NodeControlHidden;

    public event NodeControlVisibilityChangingEventHandler NodeControlHiding;

    public event ColumnEditEventHandler AfterCreateChildControl;

    public event ColumnEditEventHandler BeforeDisposeChildControl;

    protected virtual void OnColumnEdit(ColumnEditEventArgs args)
    {
      if (this.ColumnEdit == null)
        return;
      this.ColumnEdit((object) this, args);
    }

    protected virtual void OnChildControlTextChanging(NodeTextChangingEventArgs args)
    {
      if (this.ChildControlTextChanging == null)
        return;
      this.ChildControlTextChanging((object) this, args);
    }

    protected virtual void OnChildControlTextChanged(NodeTextChangedEventArgs args)
    {
      if (this.ChildControlTextChanged == null)
        return;
      this.ChildControlTextChanged((object) this, args);
    }

    protected virtual void OnNodeControlShown(NodeControlVisibilityChangedEventArgs args)
    {
      this.Invalidate();
      if (this.NodeControlShown == null)
        return;
      this.NodeControlShown((object) this, args);
    }

    protected virtual void OnNodeControlShowing(NodeControlVisibilityChangingEventArgs args)
    {
      if (this.NodeControlShowing == null)
        return;
      this.NodeControlShowing((object) this, args);
    }

    protected virtual void OnNodeControlHidden(NodeControlVisibilityChangedEventArgs args)
    {
      this.Invalidate();
      if (this.NodeControlHidden == null)
        return;
      this.NodeControlHidden((object) this, args);
    }

    protected virtual void OnNodeControlHiding(NodeControlVisibilityChangingEventArgs args)
    {
      if (this.NodeControlHiding == null)
        return;
      this.NodeControlHiding((object) this, args);
    }

    protected virtual void OnAfterCreateChildControl(ColumnEditEventArgs args)
    {
      if (args.Control != null)
      {
        args.Control.TextChanged += new EventHandler(this.OnChildTextChanged);
        args.Control.KeyDown += new KeyEventHandler(this.OnChildKeyDown);
        args.Control.KeyPress += new KeyPressEventHandler(this.OnChildKeyPress);
      }
      if (this.AfterCreateChildControl == null)
        return;
      this.AfterCreateChildControl((object) this, args);
    }

    protected virtual void OnBeforeDisposeChildControl(ColumnEditEventArgs args)
    {
      if (args.Control != null)
      {
        args.Control.TextChanged -= new EventHandler(this.OnChildTextChanged);
        args.Control.KeyDown -= new KeyEventHandler(this.OnChildKeyDown);
        args.Control.KeyPress -= new KeyPressEventHandler(this.OnChildKeyPress);
      }
      if (this.BeforeDisposeChildControl == null)
        return;
      this.BeforeDisposeChildControl((object) this, args);
    }

    protected override void OnFocusedNodeChanged(NodeEventArgs e)
    {
      this.CapFocusedColumnIndex();
      base.OnFocusedNodeChanged(e);
    }

    protected override void OnFocusedNodeChanging(CancelNodeEventArgs e)
    {
      base.OnFocusedNodeChanging(e);
      if (this.FocusedNode == null)
        return;
      this.InvalidateFocusedNode();
    }

    protected override void OnNodeSelectionChanging(CancelNodeEventArgs e)
    {
      if (!this.AllowSelection && !e.Node.Selected)
        e.Cancel = true;
      base.OnNodeSelectionChanging(e);
    }

    protected override void PaintFocus(
      PaintNodeEventArgs e,
      SizeF size,
      Rectangle RowRect,
      Rectangle CaptionRect)
    {
      if (!this.AllowSelection)
        return;
      base.PaintFocus(e, size, RowRect, CaptionRect);
    }

    protected override void OnNodeExpandedChanged(NodeEventArgs e)
    {
      base.OnNodeExpandedChanged(e);
      this.UpdateControls();
    }

    protected override void OnNodeDeselected(NodeEventArgs e) => base.OnNodeDeselected(e);

    protected override void OnColumnResized(TreeColumnEventArgs e)
    {
      if (this.IsHandleCreated)
        this.UpdateControls();
      base.OnColumnResized(e);
    }

    protected override void OnScrollPositionChanged(EventArgs e)
    {
      if (this.IsHandleCreated)
        this.UpdateControls();
      base.OnScrollPositionChanged(e);
    }

    protected override void OnResize(EventArgs e)
    {
      if (this.IsHandleCreated)
        this.UpdateControls();
      base.OnResize(e);
    }

    protected override void OnNodeRemoved(NodeEventArgs e)
    {
      base.OnNodeRemoved(e);
      this.HideChildControlsAndRecurse(e.Node, NodeControlVisibilityChangeReason.NodeRemoved);
      this.Invalidate();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
      if (e.KeyCode == Keys.F2 && this.FocusedNode != null)
      {
        Control control = this.ShowChildControl(this.FocusedNode, this.FocusedColumnIndex);
        if (control != null)
        {
          control.Focus();
          control.Select();
        }
      }
      base.OnKeyDown(e);
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      if ((char.IsLetterOrDigit(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsSeparator(e.KeyChar) || char.IsPunctuation(e.KeyChar)) && this.FocusedNode != null)
      {
        Control control = this.ShowChildControl(this.FocusedNode, this.FocusedColumnIndex);
        if (control != null)
        {
          control.Focus();
          if (this.ManageChildControlText)
            control.Text = e.KeyChar.ToString();
          if (control is TextBoxBase)
            ((TextBoxBase) control).SelectionStart = 1;
          if (control is ComboBox && ((ComboBox) control).DropDownStyle != ComboBoxStyle.DropDownList)
            ((ComboBox) control).SelectionStart = 1;
        }
      }
      base.OnKeyPress(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      this.HideChildControls(NodeControlVisibilityChangeReason.Selection);
      base.OnMouseDown(e);
      Node hitNode;
      int columnIndex;
      switch (this.HitTest(e.X, e.Y, out hitNode, out columnIndex))
      {
        case NodeHitTest.Caption:
        case NodeHitTest.Item:
          if (this.FocusedNode != hitNode)
            break;
          this.FocusedColumnIndex = columnIndex;
          break;
      }
    }

    protected override void OnDoubleClick(EventArgs e)
    {
      this.HideChildControls(NodeControlVisibilityChangeReason.Selection);
      base.OnDoubleClick(e);
      Point client = this.PointToClient(Control.MousePosition);
      Node hitNode;
      int columnIndex;
      switch (this.HitTest(client.X, client.Y, out hitNode, out columnIndex))
      {
        case NodeHitTest.Caption:
        case NodeHitTest.Item:
          Control control = this.ShowChildControl(hitNode, columnIndex, NodeControlVisibilityChangeReason.Selection);
          if (control == null)
            break;
          control.Focus();
          control.Select();
          if (!(control is TextBox))
            break;
          ((TextBoxBase) control).SelectAll();
          break;
      }
    }

    protected override void OnNodeItemTextChanged(NodeItemEventArgs e)
    {
      Control visibleChildControl = this.GetVisibleChildControl(e.Node, e.ItemIndex + 1);
      if (visibleChildControl != null && this.ManageChildControlText)
        visibleChildControl.Text = e.Node.Items[e.ItemIndex].Text;
      base.OnNodeItemTextChanged(e);
    }

    protected override void OnNodeTextChanged(NodeEventArgs e)
    {
      Control visibleChildControl = this.GetVisibleChildControl(e.Node, 0);
      if (visibleChildControl != null && this.ManageChildControlText)
        visibleChildControl.Text = e.Node.Text;
      base.OnNodeTextChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      base.OnPaint(e);
      if (this.FocusedNode == null || this.ChildControlIsVisible(this.FocusedNode, this.FocusedColumnIndex))
        return;
      Rectangle rect = this.NodeRectangle(this.FocusedNode, NodeHitTest.Item, this.FocusedColumnIndex);
      using (Pen pen = new Pen(this.GridFocusColor, 3f))
        e.Graphics.DrawRectangle(pen, rect);
    }

    protected override Node HandleLeftArrowKey()
    {
      if (this.FocusedNode == null || this.FocusedNode.Items.Count == 0)
        return base.HandleLeftArrowKey();
      if (this.FocusedColumnIndex == 0)
        return base.HandleLeftArrowKey();
      --this.FocusedColumnIndex;
      return (Node) null;
    }

    protected override Node HandleRightArrowKey()
    {
      if (this.FocusedNode == null || this.FocusedNode.Items.Count == 0)
        return base.HandleRightArrowKey();
      if (this.FocusedColumnIndex == this.FocusedNode.Items.Count)
        return base.HandleRightArrowKey();
      ++this.FocusedColumnIndex;
      return (Node) null;
    }

    public Node FindNodeByControl(Control ctrl)
    {
      foreach (ColumnEditEventArgs columnEditEventArgs in (IEnumerable) this.CurrentColumnEdit.Values)
      {
        if (columnEditEventArgs.Control == ctrl)
          return columnEditEventArgs.Node;
      }
      return (Node) null;
    }

    public void RemoveSelectedNodes()
    {
      foreach (Node node in new ArrayList(this.SelectedNodes))
      {
        node.Selected = false;
        node.Parent.Children.Remove(node);
      }
    }

    public string GetColumnText(Node node, int colIndex)
    {
      if (colIndex == 0)
        return node.Text;
      return node.Items.Count < colIndex ? string.Empty : node.Items[colIndex - 1].Text;
    }

    public void SetColumnText(Node node, int colIndex, string text)
    {
      if (colIndex == 0)
        node.Text = text;
      else
        node.Items[colIndex - 1].Text = text;
    }

    public Control ShowChildControl(Node node, int columnIndex) => this.ShowChildControl(node, columnIndex, NodeControlVisibilityChangeReason.Programmatic);

    public Control ShowChildControl(
      Node node,
      int columnIndex,
      NodeControlVisibilityChangeReason reason)
    {
      if (node == null)
        throw new ArgumentNullException(nameof (node));
      this.DisposeHiddenControls();
      ColumnEditTree.GridLocation key = new ColumnEditTree.GridLocation(node, columnIndex);
      if (this.CurrentColumnEdit.ContainsKey((object) key))
        return ((ColumnEditEventArgs) this.CurrentColumnEdit[(object) key]).Control;
      if (columnIndex > node.Items.Count)
        return (Control) null;
      NodeControlVisibilityChangingEventArgs args1 = new NodeControlVisibilityChangingEventArgs(node, columnIndex, reason);
      this.OnNodeControlShowing(args1);
      if (args1.Cancel)
        return (Control) null;
      ColumnEditEventArgs args2 = new ColumnEditEventArgs(node, columnIndex);
      this.OnColumnEdit(args2);
      args2.CustomControl = this.CreateControl(args2);
      this.UpdateLocationAndWidth(args2);
      if (args2.CustomControl != null)
      {
        args2.CustomControl.Parent = (Control) this;
        args2.CustomControl.BringToFront();
      }
      this.OnAfterCreateChildControl(args2);
      this.CurrentColumnEdit[(object) key] = (object) args2;
      this.OnNodeControlShown(new NodeControlVisibilityChangedEventArgs(node, columnIndex, reason));
      return args2.Control;
    }

    public void HideChildControls() => this.HideChildControls(NodeControlVisibilityChangeReason.Programmatic);

    public void HideChildControls(NodeControlVisibilityChangeReason reason)
    {
      ArrayList arrayList = new ArrayList();
      foreach (ColumnEditTree.GridLocation key in (IEnumerable) this.CurrentColumnEdit.Keys)
        arrayList.Add((object) key);
      foreach (ColumnEditTree.GridLocation key in arrayList)
        this.HideChildControl((ColumnEditEventArgs) this.CurrentColumnEdit[(object) key], reason);
    }

    public void HideChildControls(Node node, NodeControlVisibilityChangeReason reason)
    {
      for (int columnIndex = 0; columnIndex < this.Columns.Count; ++columnIndex)
        this.HideChildControl(node, columnIndex, reason);
    }

    protected void HideChildControlsAndRecurse(Node node, NodeControlVisibilityChangeReason reason)
    {
      this.HideChildControls(node, reason);
      foreach (Node child in (IEnumerable) node.Children)
        this.HideChildControlsAndRecurse(child, reason);
    }

    public bool HideChildControl(Node node, int columnIndex) => this.HideChildControl(node, columnIndex, NodeControlVisibilityChangeReason.Programmatic);

    public bool HideChildControl(
      Node node,
      int columnIndex,
      NodeControlVisibilityChangeReason reason)
    {
      ColumnEditTree.GridLocation key = new ColumnEditTree.GridLocation(node, columnIndex);
      return this.CurrentColumnEdit.ContainsKey((object) key) && this.HideChildControl((ColumnEditEventArgs) this.CurrentColumnEdit[(object) key], reason);
    }

    private bool HideChildControl(
      ColumnEditEventArgs args,
      NodeControlVisibilityChangeReason reason)
    {
      NodeControlVisibilityChangingEventArgs args1 = new NodeControlVisibilityChangingEventArgs(args.Node, args.ColumnIndex, reason);
      this.OnNodeControlHiding(args1);
      if (args1.Cancel && reason != NodeControlVisibilityChangeReason.NodeRemoved)
        return false;
      if (args.CustomControl != null)
      {
        this.OnBeforeDisposeChildControl(args);
        args.Control.Visible = false;
        args.Control.Parent = (Control) null;
        this.ControlsToDispose.Add((object) args.Control);
      }
      this.CurrentColumnEdit.Remove((object) new ColumnEditTree.GridLocation(args.Node, args.ColumnIndex));
      this.OnNodeControlHidden(new NodeControlVisibilityChangedEventArgs(args.Node, args.ColumnIndex, reason));
      return true;
    }

    public Control GetVisibleChildControl(Node node, int columnIndex)
    {
      ColumnEditTree.GridLocation key = new ColumnEditTree.GridLocation(node, columnIndex);
      if (this.CurrentColumnEdit.ContainsKey((object) key))
      {
        ColumnEditEventArgs columnEditEventArgs = (ColumnEditEventArgs) this.CurrentColumnEdit[(object) key];
        if (columnEditEventArgs.Control != null && columnEditEventArgs.Control.Visible)
          return columnEditEventArgs.Control;
      }
      return (Control) null;
    }

    public bool ChildControlIsVisible(Node node, int columnIndex)
    {
      ColumnEditTree.GridLocation key = new ColumnEditTree.GridLocation(node, columnIndex);
      if (this.CurrentColumnEdit.ContainsKey((object) key))
      {
        ColumnEditEventArgs columnEditEventArgs = (ColumnEditEventArgs) this.CurrentColumnEdit[(object) key];
        if (columnEditEventArgs.Control != null && columnEditEventArgs.Control.Visible)
          return true;
      }
      return false;
    }

    private void DisposeHiddenControls()
    {
      foreach (Component component in this.ControlsToDispose)
        component.Dispose();
      this.ControlsToDispose.Clear();
    }

    private void CapFocusedColumnIndex()
    {
      if (this.FocusedNode == null)
        return;
      this.FocusedColumnIndex = Math.Min(this.FocusedColumnIndex, this.FocusedNode.Items.Count);
    }

    private void InvalidateFocusedNode()
    {
      if (this.FocusedNode == null)
        return;
      Rectangle rc = this.NodeRectangle(this.FocusedNode, NodeHitTest.Nowhere);
      rc.Inflate(3, 3);
      this.Invalidate(rc);
    }

    private void UpdateControls()
    {
      foreach (ColumnEditEventArgs args in (IEnumerable) this.CurrentColumnEdit.Values)
        this.UpdateLocationAndWidth(args);
    }

    private void UpdateLocationAndWidth(ColumnEditEventArgs args)
    {
      if (args.CustomControl == null)
        return;
      if (args.ColumnIndex == 0)
      {
        Rectangle rectangle1 = this.NodeRectangle(args.Node, NodeHitTest.Caption, args.ColumnIndex);
        Rectangle rectangle2 = this.NodeRectangle(args.Node, NodeHitTest.Item, args.ColumnIndex);
        args.CustomControl.Bounds = Rectangle.FromLTRB(rectangle1.Left, rectangle2.Top, rectangle2.Right, rectangle2.Bottom - 1);
      }
      else
      {
        Rectangle rectangle = this.NodeRectangle(args.Node, NodeHitTest.Item, args.ColumnIndex);
        args.CustomControl.Bounds = Rectangle.FromLTRB(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom - 1);
      }
    }

    protected virtual Control CreateControl(ColumnEditEventArgs args)
    {
      Control control = (Control) null;
      switch (args.ColumnEditType)
      {
        case ColumnEditType.None:
          control = (Control) null;
          break;
        case ColumnEditType.TextBox:
          ValidatingTextBox validatingTextBox = new ValidatingTextBox();
          validatingTextBox.MinValue = args.TextBoxMinValue;
          validatingTextBox.MaxValue = args.TextBoxMaxValue;
          validatingTextBox.InputType = args.TextBoxInputType;
          if (args.ValidateText != null)
            validatingTextBox.ValidateText += args.ValidateText;
          control = (Control) validatingTextBox;
          break;
        case ColumnEditType.ComboBox:
          ComboBox comboBox = new ComboBox();
          comboBox.Items.AddRange(args.ComboBoxItems);
          control = (Control) comboBox;
          break;
        case ColumnEditType.Custom:
          control = args.CustomControl;
          break;
      }
      if (control != null)
      {
        control.Tag = (object) args;
        control.Dock = DockStyle.None;
        if (this.ManageChildControlText)
          control.Text = this.GetColumnText(args.Node, args.ColumnIndex);
      }
      return control;
    }

    private void OnChildTextChanged(object sender, EventArgs e)
    {
      Control ctrl = (Control) sender;
      ColumnEditEventArgs tag = (ColumnEditEventArgs) ctrl.Tag;
      NodeTextChangingEventArgs args = new NodeTextChangingEventArgs(tag.Node, tag.ColumnIndex, ctrl.Text, tag.Node.Text, ctrl);
      this.OnChildControlTextChanging(args);
      if (args.Cancel)
        return;
      this.SetColumnText(tag.Node, tag.ColumnIndex, ctrl.Text);
      this.OnChildControlTextChanged(new NodeTextChangedEventArgs(tag.Node, tag.ColumnIndex, ctrl.Text, ctrl));
    }

    private void OnChildKeyDown(object sender, KeyEventArgs e)
    {
      ColumnEditEventArgs tag = (ColumnEditEventArgs) ((Control) sender).Tag;
      if (e.KeyCode == Keys.Return && this.HideControlsOnEnterKey)
        this.HideChildControl(tag.Node, tag.ColumnIndex, NodeControlVisibilityChangeReason.Enter);
      if (e.KeyCode == Keys.Escape && this.HideControlsOnEscapeKey)
        this.HideChildControl(tag.Node, tag.ColumnIndex, NodeControlVisibilityChangeReason.Escape);
      if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Escape)
      {
        this.Focus();
        this.Select();
      }
      if (e.KeyCode != Keys.Return || this.FocusedNode == null)
        return;
      Node n = this.NextVisible(this.FocusedNode);
      if (n == null)
        return;
      this.SelectNode(n);
      this.FocusedNode = n;
    }

    private void OnChildKeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar != '\r' && e.KeyChar != '\u001B' && e.KeyChar != '\r')
        return;
      e.Handled = true;
    }

    private class GridLocation
    {
      public Node Node;
      public int ColumnIndex;

      public GridLocation(Node node, int colIndex)
      {
        this.Node = node;
        this.ColumnIndex = colIndex;
      }

      public override bool Equals(object obj)
      {
        if (!(obj is ColumnEditTree.GridLocation))
          return base.Equals(obj);
        ColumnEditTree.GridLocation gridLocation = (ColumnEditTree.GridLocation) obj;
        return gridLocation.Node == this.Node && gridLocation.ColumnIndex == this.ColumnIndex;
      }

      public override int GetHashCode() => (this.Node.GetHashCode() + this.ColumnIndex) % int.MaxValue;
    }
  }
}
