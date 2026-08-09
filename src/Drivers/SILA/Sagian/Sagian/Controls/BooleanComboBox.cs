
// Type: Sagian.Controls.BooleanComboBox




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class BooleanComboBox : UserControlBase
  {
    private BorderPanel borderPanel;
    private Button btnChange;
    private Label selectedItemsLabel;
    private Container components = (Container) null;
    private PopupContainer PopupForm = new PopupContainer();
    private ColumnEditTree Tree = new ColumnEditTree();
    private CheckStyle _CheckStyle = CheckStyle.Simple;
    private int _MaxPopupHeight = 200;
    private bool _ShowBorder = true;
    private BooleanComboBoxItemCollection _Items = new BooleanComboBoxItemCollection();
    private int UpdateCount = 0;

    public BooleanComboBox()
    {
      this.InitializeComponent();
      this.InitializePopupForm();
      this.Items.SetOwner(this);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        if (this.PopupForm != null)
        {
          this.PopupForm.Dispose();
          this.PopupForm = (PopupContainer) null;
        }
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.borderPanel = new BorderPanel();
      this.selectedItemsLabel = new Label();
      this.btnChange = new Button();
      this.borderPanel.SuspendLayout();
      this.SuspendLayout();
      this.borderPanel.Border3DStyle = Border3DStyle.Flat;
      this.borderPanel.Controls.Add((Control) this.selectedItemsLabel);
      this.borderPanel.Dock = DockStyle.Fill;
      this.borderPanel.DockPadding.All = 1;
      this.borderPanel.Location = new Point(0, 0);
      this.borderPanel.Name = "borderPanel";
      this.borderPanel.Size = new Size(128, 32);
      this.borderPanel.TabIndex = 4;
      this.borderPanel.Text = "borderPanel1";
      this.selectedItemsLabel.Dock = DockStyle.Fill;
      this.selectedItemsLabel.Location = new Point(1, 1);
      this.selectedItemsLabel.Name = "selectedItemsLabel";
      this.selectedItemsLabel.Size = new Size(124, 28);
      this.selectedItemsLabel.TabIndex = 7;
      this.selectedItemsLabel.Text = "None";
      this.selectedItemsLabel.TextAlign = ContentAlignment.MiddleCenter;
      this.btnChange.Dock = DockStyle.Right;
      this.btnChange.FlatStyle = FlatStyle.Popup;
      this.btnChange.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.btnChange.Location = new Point(128, 0);
      this.btnChange.Name = "btnChange";
      this.btnChange.Size = new Size(24, 32);
      this.btnChange.TabIndex = 6;
      this.btnChange.Text = "...";
      this.btnChange.Click += new EventHandler(this.btnChange_Click);
      this.Controls.Add((Control) this.borderPanel);
      this.Controls.Add((Control) this.btnChange);
      this.Name = nameof (BooleanComboBox);
      this.Size = new Size(152, 32);
      this.borderPanel.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    [DefaultValue(Border3DStyle.Flat)]
    public Border3DStyle Border3DStyle
    {
      get => this.borderPanel.Border3DStyle;
      set => this.borderPanel.Border3DStyle = value;
    }

    [DefaultValue(CheckStyle.Simple)]
    public CheckStyle CheckStyle
    {
      get => this._CheckStyle;
      set
      {
        if (value == this._CheckStyle)
          return;
        this._CheckStyle = value;
        this.Tree.Nodes.Owner.CheckStyle = value;
      }
    }

    protected int PopupHeight => Math.Min(this.MaxPopupHeight, this.CalculateDesiredPopupHeight());

    [DefaultValue(200)]
    public int MaxPopupHeight
    {
      get => this._MaxPopupHeight;
      set
      {
        this._MaxPopupHeight = value;
        this.Tree.Height = value;
      }
    }

    public override string Text => this.selectedItemsLabel.Text;

    [DefaultValue(true)]
    public bool ShowBorder
    {
      get => this._ShowBorder;
      set
      {
        if (value == this._ShowBorder)
          return;
        if (value)
        {
          this.selectedItemsLabel.Parent = (Control) this.borderPanel;
          this.borderPanel.Visible = true;
          this.selectedItemsLabel.BringToFront();
        }
        else
        {
          this.selectedItemsLabel.Parent = (Control) this;
          this.borderPanel.Visible = false;
          this.selectedItemsLabel.BringToFront();
        }
        this._ShowBorder = value;
      }
    }

    public BooleanComboBoxItemCollection Items => this._Items;

    public BooleanComboBoxItemCollection CheckedItems
    {
      get
      {
        BooleanComboBoxItemCollection checkedItems = new BooleanComboBoxItemCollection();
        foreach (BooleanComboBoxItem booleanComboBoxItem in (CollectionBase) this.Items)
        {
          if (booleanComboBoxItem.Checked)
            checkedItems.Add(booleanComboBoxItem);
        }
        return checkedItems;
      }
    }

    protected bool Updating => this.UpdateCount > 0;

    protected void BeginUpdate() => ++this.UpdateCount;

    protected void EndUpdate() => --this.UpdateCount;

    private void InitializePopupForm()
    {
      this.Tree.AutoCheck = true;
      this.Tree.AutoEdit = false;
      this.Tree.ReadOnly = true;
      this.Tree.ShowButtons = false;
      this.Tree.ShowLines = false;
      this.Tree.AllowSelection = false;
      this.Tree.GridFocusColor = Color.Transparent;
      this.Tree.Nodes.Owner.CheckStyle = this.CheckStyle;
      this.Tree.Dock = DockStyle.Top;
      this.Tree.Height = this.PopupHeight;
      this.Tree.BorderStyle = BorderStyle.FixedSingle;
      this.Tree.NodeCheckStateChanged += new NodeEventHandler(this.Tree_NodeCheckStateChanged);
      this.Tree.NodeCheckStateChanging += new CancelNodeEventHandler(this.Tree_NodeCheckStateChanging);
      this.PopupForm.Controls.Add((Control) this.Tree);
    }

    private int CalculateDesiredPopupHeight() => this.Tree.Nodes.Count * this.Tree.NodeHeight + SystemInformation.HorizontalScrollBarHeight + 3;

    private void UpdateText()
    {
      if (!this.IsHandleCreated)
        return;
      using (Graphics graphics = this.CreateGraphics())
      {
        string str = "...";
        StringBuilder stringBuilder = new StringBuilder();
        bool flag = true;
        foreach (BooleanComboBoxItem booleanComboBoxItem in (CollectionBase) this.Items)
        {
          if (booleanComboBoxItem.Checked)
          {
            if (!flag)
              stringBuilder.Append(", ");
            stringBuilder.Append(booleanComboBoxItem.Text);
            flag = false;
            SizeF sizeF = graphics.MeasureString(stringBuilder.ToString(), this.Font, this.selectedItemsLabel.Width, StringFormat.GenericDefault);
            if ((double) sizeF.Width > (double) this.selectedItemsLabel.Width || (double) sizeF.Height > (double) this.selectedItemsLabel.Height)
            {
              stringBuilder = new StringBuilder(str);
              break;
            }
            str = string.Format("{0}, ...", (object) stringBuilder);
          }
        }
        if (flag)
          this.selectedItemsLabel.Text = "None";
        else
          this.selectedItemsLabel.Text = stringBuilder.ToString();
      }
    }

    private Node FindNode(BooleanComboBoxItem item)
    {
      foreach (Node node in (IEnumerable) this.Tree.Nodes)
      {
        if ((BooleanComboBoxItem) node.Tag == item)
          return node;
      }
      return (Node) null;
    }

    private void AddNode(BooleanComboBoxItem item)
    {
      Node node = new Node((TreeBase) this.Tree);
      this.UpdateNode(node, item);
      this.Tree.Nodes.Add(node);
    }

    private void UpdateNode(Node node, BooleanComboBoxItem item)
    {
      node.Text = item.Text;
      node.Tag = (object) item;
      node.CheckState = item.CheckState;
      node.Image = item.Image;
    }

    internal void Items_ItemRemoved(BooleanComboBoxItem item)
    {
      Node node = this.FindNode(item);
      if (node != null)
        this.Tree.Nodes.Remove(node);
      this.UpdateText();
    }

    internal void Items_ItemAdded(BooleanComboBoxItem item, int index)
    {
      Node node = new Node((TreeBase) this.Tree);
      this.UpdateNode(node, item);
      this.Tree.Nodes.Insert(index, node);
      this.UpdateText();
    }

    internal void Items_ItemChanged(BooleanComboBoxItem item)
    {
      Node node = this.FindNode(item);
      if (node != null)
        this.UpdateNode(node, item);
      this.UpdateText();
    }

    internal void Items_Cleared()
    {
      this.Tree.Nodes.Clear();
      this.UpdateText();
    }

    private void HidePopup() => this.PopupForm.Hide(true);

    private void ShowPopup()
    {
      this.Tree.Height = this.PopupHeight;
      this.PopupForm.Height = this.PopupHeight;
      this.PopupForm.Width = this.Width;
      this.PopupForm.Show((Control) this, true);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
      base.OnHandleCreated(e);
      this.UpdateText();
    }

    protected override void OnResize(EventArgs e)
    {
      base.OnResize(e);
      this.UpdateText();
    }

    private void btnChange_Click(object sender, EventArgs e)
    {
      if (this.PopupForm.Visible)
        this.HidePopup();
      else
        this.ShowPopup();
    }

    private void Tree_NodeCheckStateChanged(object sender, NodeEventArgs e)
    {
      if (this.Updating)
        return;
      this.BeginUpdate();
      try
      {
        BooleanComboBoxItem tag = (BooleanComboBoxItem) e.Node.Tag;
        tag.CheckState = e.Node.CheckState;
        this.OnItemCheckStateChanged(new BooleanComboBox.ItemEventArgs(tag));
      }
      finally
      {
        this.EndUpdate();
      }
    }

    private void Tree_NodeCheckStateChanging(object sender, CancelNodeEventArgs e)
    {
      if (this.Updating)
        return;
      this.BeginUpdate();
      try
      {
        BooleanComboBoxItem tag = (BooleanComboBoxItem) e.Node.Tag;
        BooleanComboBox.ItemCheckStateChangingEventArgs e1 = new BooleanComboBox.ItemCheckStateChangingEventArgs(tag);
        this.OnItemCheckStateChanging(e1);
        e.Cancel = e1.Cancel;
        if (!e1.Cancel)
          return;
        tag.CheckState = e.Node.CheckState;
      }
      finally
      {
        this.EndUpdate();
      }
    }

    public event BooleanComboBox.ItemEventHandler ItemCheckStateChanged;

    public event BooleanComboBox.ItemCheckStateChangingEventHandler ItemCheckStateChanging;

    protected virtual void OnItemCheckStateChanged(BooleanComboBox.ItemEventArgs e)
    {
      if (this.ItemCheckStateChanged == null)
        return;
      this.ItemCheckStateChanged((object) this, e);
    }

    protected virtual void OnItemCheckStateChanging(
      BooleanComboBox.ItemCheckStateChangingEventArgs e)
    {
      if (this.ItemCheckStateChanging == null)
        return;
      this.ItemCheckStateChanging((object) this, e);
    }

    public delegate void ItemEventHandler(object sender, BooleanComboBox.ItemEventArgs args);

    public class ItemEventArgs : EventArgs
    {
      private BooleanComboBoxItem _Item;

      public BooleanComboBoxItem Item => this._Item;

      public ItemEventArgs(BooleanComboBoxItem item) => this._Item = item;
    }

    public class ItemCancelEventArgs : BooleanComboBox.ItemEventArgs
    {
      private bool _Cancel = false;

      public bool Cancel
      {
        get => this._Cancel;
        set => this._Cancel = value;
      }

      public ItemCancelEventArgs(BooleanComboBoxItem item)
        : base(item)
      {
      }
    }

    public delegate void ItemCheckStateChangingEventHandler(
      object sender,
      BooleanComboBox.ItemCheckStateChangingEventArgs e);

    public class ItemCheckStateChangingEventArgs : BooleanComboBox.ItemCancelEventArgs
    {
      public ItemCheckStateChangingEventArgs(BooleanComboBoxItem item)
        : base(item)
      {
      }
    }
  }
}
