
// Type: Sagian.Controls.LegendControlEditor




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class LegendControlEditor : Form
  {
    public const string KnownImageTypes = "*bmp;*.jpg;*.gif;*.png;*.ico;*.emf;*.wmf";
    private Panel panel1;
    private Button btnOK;
    private Button btnCancel;
    private TreeBase tree;
    private PropertyGrid propertyGrid1;
    private Splitter splitter1;
    private Panel panel2;
    private ToolButton tbAdd;
    private ToolButton tbRemove;
    private ToolButton tbClear;
    private DialogButtonManager dialogButtonManager1;
    private ImageList imageList1;
    private IContainer components;
    private IDesignerHost _Host;
    private LegendControl _LegendControl;

    public LegendControlEditor(LegendControl legendControl, IDesignerHost host)
    {
      this.InitializeComponent();
      this._Host = host;
      this._LegendControl = legendControl;
      this.BuildTree();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (LegendControlEditor));
      DialogButton dialogButton1 = new DialogButton();
      DialogButton dialogButton2 = new DialogButton();
      this.btnOK = new Button();
      this.btnCancel = new Button();
      this.tree = new TreeBase();
      this.panel1 = new Panel();
      this.propertyGrid1 = new PropertyGrid();
      this.splitter1 = new Splitter();
      this.panel2 = new Panel();
      this.tbClear = new ToolButton();
      this.imageList1 = new ImageList(this.components);
      this.tbRemove = new ToolButton();
      this.tbAdd = new ToolButton();
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.tree.BeginInit();
      this.panel1.SuspendLayout();
      this.panel2.SuspendLayout();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.SuspendLayout();
      this.btnOK.DialogResult = DialogResult.OK;
      this.btnOK.Location = new Point(136, 5);
      this.btnOK.Name = "btnOK";
      this.btnOK.TabIndex = 0;
      this.btnOK.Text = "OK";
      this.btnOK.Click += new EventHandler(this.btnOK_Click);
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(219, 5);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.TabIndex = 1;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.tree.AllowDragSelect = false;
      this.tree.AutoEdit = false;
      this.tree.ColumnsVisible = false;
      this.tree.Dock = DockStyle.Fill;
      this.tree.FullRowSelect = true;
      this.tree.Location = new Point(0, 23);
      this.tree.Name = "tree";
      this.tree.ReadOnly = true;
      this.tree.ShowButtons = false;
      this.tree.ShowLines = false;
      this.tree.Size = new Size(432, 116);
      this.tree.TabIndex = 0;
      this.tree.Text = "tree";
      this.tree.VariableNodeHeights = true;
      this.tree.NodeSelected += new NodeEventHandler(this.tree_NodeSelected);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnOK);
      this.panel1.Dock = DockStyle.Bottom;
      this.panel1.Location = new Point(0, 430);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(432, 31);
      this.panel1.TabIndex = 2;
      this.propertyGrid1.CommandsVisibleIfAvailable = true;
      this.propertyGrid1.Dock = DockStyle.Bottom;
      this.propertyGrid1.LargeButtons = false;
      this.propertyGrid1.LineColor = SystemColors.ScrollBar;
      this.propertyGrid1.Location = new Point(0, 142);
      this.propertyGrid1.Name = "propertyGrid1";
      this.propertyGrid1.Size = new Size(432, 288);
      this.propertyGrid1.TabIndex = 3;
      this.propertyGrid1.Text = "properties";
      this.propertyGrid1.ViewBackColor = SystemColors.Window;
      this.propertyGrid1.ViewForeColor = SystemColors.WindowText;
      this.propertyGrid1.PropertyValueChanged += new PropertyValueChangedEventHandler(this.propertyGrid1_PropertyValueChanged);
      this.splitter1.Dock = DockStyle.Bottom;
      this.splitter1.Location = new Point(0, 139);
      this.splitter1.Name = "splitter1";
      this.splitter1.Size = new Size(432, 3);
      this.splitter1.TabIndex = 4;
      this.splitter1.TabStop = false;
      this.panel2.Controls.Add((Control) this.tbClear);
      this.panel2.Controls.Add((Control) this.tbRemove);
      this.panel2.Controls.Add((Control) this.tbAdd);
      this.panel2.Dock = DockStyle.Top;
      this.panel2.Location = new Point(0, 0);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(432, 23);
      this.panel2.TabIndex = 5;
      this.tbClear.Dock = DockStyle.Left;
      this.tbClear.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbClear.ImageIndex = 2;
      this.tbClear.ImageList = this.imageList1;
      this.tbClear.Location = new Point(114, 0);
      this.tbClear.Margin = 2;
      this.tbClear.MouseInControl = false;
      this.tbClear.Name = "tbClear";
      this.tbClear.Size = new Size(51, 23);
      this.tbClear.TabIndex = 2;
      this.tbClear.Text = "Clear";
      this.tbClear.TextAlign = ContentAlignment.MiddleLeft;
      this.tbClear.TextMargin = 16;
      this.tbClear.Click += new EventHandler(this.tbClear_Click);
      this.imageList1.ImageSize = new Size(16, 16);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Magenta;
      this.tbRemove.Dock = DockStyle.Left;
      this.tbRemove.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbRemove.ImageIndex = 1;
      this.tbRemove.ImageList = this.imageList1;
      this.tbRemove.Location = new Point(48, 0);
      this.tbRemove.Margin = 2;
      this.tbRemove.MouseInControl = false;
      this.tbRemove.Name = "tbRemove";
      this.tbRemove.Size = new Size(66, 23);
      this.tbRemove.TabIndex = 1;
      this.tbRemove.Text = "Remove";
      this.tbRemove.TextAlign = ContentAlignment.MiddleLeft;
      this.tbRemove.TextMargin = 16;
      this.tbRemove.Click += new EventHandler(this.tbRemove_Click);
      this.tbAdd.Dock = DockStyle.Left;
      this.tbAdd.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbAdd.ImageIndex = 0;
      this.tbAdd.ImageList = this.imageList1;
      this.tbAdd.Location = new Point(0, 0);
      this.tbAdd.Margin = 2;
      this.tbAdd.MouseInControl = false;
      this.tbAdd.Name = "tbAdd";
      this.tbAdd.Size = new Size(48, 23);
      this.tbAdd.TabIndex = 0;
      this.tbAdd.Text = "Add";
      this.tbAdd.TextAlign = ContentAlignment.MiddleLeft;
      this.tbAdd.TextMargin = 16;
      this.tbAdd.Click += new EventHandler(this.tbAdd_Click);
      dialogButton1.Button = this.btnOK;
      dialogButton2.Button = this.btnCancel;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[2]
      {
        dialogButton1,
        dialogButton2
      });
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(432, 461);
      this.ControlBox = false;
      this.Controls.Add((Control) this.tree);
      this.Controls.Add((Control) this.splitter1);
      this.Controls.Add((Control) this.propertyGrid1);
      this.Controls.Add((Control) this.panel1);
      this.Controls.Add((Control) this.panel2);
      this.Font = new Font("Tahoma", 8f);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (LegendControlEditor);
      this.ShowInTaskbar = false;
      this.Text = "Legend Item Editor";
      this.tree.EndInit();
      this.panel1.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.ResumeLayout(false);
    }

    private void BuildTree()
    {
      foreach (LegendItem legendItem in (CollectionBase) this._LegendControl.Items)
        this.AddItem(legendItem);
    }

    private void AddItem(LegendItem item)
    {
      Node node = new Node(this.tree);
      node.Tag = (object) item;
      this.RefreshNode(node);
      this.tree.Nodes.Add(node);
    }

    private void RefreshNode(Node node)
    {
      LegendItem tag = node.Tag as LegendItem;
      node.Text = tag.Text;
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
      this._LegendControl.Items.Clear();
      foreach (Node node in (IEnumerable) this.tree.Nodes)
        this._LegendControl.Items.Add(node.Tag as LegendItem);
      this._LegendControl.Invalidate();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
    }

    private void tree_NodeSelected(object sender, NodeEventArgs e)
    {
      if (e.Node.Selected)
        this.propertyGrid1.SelectedObject = (object) (e.Node.Tag as LegendItem);
      else
        this.propertyGrid1.SelectedObject = (object) null;
    }

    private void tbAdd_Click(object sender, EventArgs e) => this.AddItem(new LegendItem(this._LegendControl)
    {
      Text = "New Item"
    });

    private void tbRemove_Click(object sender, EventArgs e)
    {
      if (this.tree.SelectedNodeCount == 0)
        return;
      foreach (Node node in new ArrayList(this.tree.SelectedNodes))
      {
        if (node.Parent != null)
          node.Parent.Children.Remove(node);
      }
      this.tree.Invalidate();
    }

    private void tbClear_Click(object sender, EventArgs e) => this.tree.Nodes.Clear();

    private void propertyGrid1_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
    {
      if (this.tree.SelectedNodeCount != 1)
        return;
      this.RefreshNode(this.tree.SelectedNode);
    }
  }
}
