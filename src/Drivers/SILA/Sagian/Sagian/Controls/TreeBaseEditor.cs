
// Type: Sagian.Controls.TreeBaseEditor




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
  [Owner("Nate Terpstra")]
  public class TreeBaseEditor : Form
  {
    private Panel panel1;
    private Button btnOK;
    private Button btnCancel;
    private TreeBase tree;
    private PropertyGrid propertyGrid1;
    private Splitter splitter1;
    private Panel panel2;
    private Button tbAdd;
    private Button tbRemove;
    private Button tbClear;
    private ImageList imageList1;
    private IContainer components;
    private IDesignerHost _Host;
    private TreeBase _RealTree;

    public TreeBaseEditor(TreeBase treeToEdit, IDesignerHost host)
    {
      this.InitializeComponent();
      this._RealTree = treeToEdit;
      this.CopyTree(this._RealTree, this.tree);
      this._Host = host;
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
      ResourceManager resourceManager = new ResourceManager(typeof (TreeBaseEditor));
      this.tree = new TreeBase();
      this.panel1 = new Panel();
      this.btnCancel = new Button();
      this.btnOK = new Button();
      this.propertyGrid1 = new PropertyGrid();
      this.splitter1 = new Splitter();
      this.panel2 = new Panel();
      this.tbClear = new Button();
      this.imageList1 = new ImageList(this.components);
      this.tbRemove = new Button();
      this.tbAdd = new Button();
      this.tree.BeginInit();
      this.panel1.SuspendLayout();
      this.panel2.SuspendLayout();
      this.SuspendLayout();
      this.tree.Dock = DockStyle.Fill;
      this.tree.Location = new Point(0, 23);
      this.tree.Name = "tree";
      this.tree.Size = new Size(325, 138);
      this.tree.TabIndex = 0;
      this.tree.Text = "tree";
      this.tree.NodeSelected += new NodeEventHandler(this.tree_NodeSelected);
      this.panel1.Controls.AddRange(new Control[2]
      {
        (Control) this.btnCancel,
        (Control) this.btnOK
      });
      this.panel1.Dock = DockStyle.Bottom;
      this.panel1.Location = new Point(0, 387);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(325, 31);
      this.panel1.TabIndex = 2;
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(166, 5);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.TabIndex = 1;
      this.btnCancel.Text = "Cancel";
      this.btnOK.DialogResult = DialogResult.OK;
      this.btnOK.Location = new Point(84, 5);
      this.btnOK.Name = "btnOK";
      this.btnOK.TabIndex = 0;
      this.btnOK.Text = "OK";
      this.btnOK.Click += new EventHandler(this.btnOK_Click);
      this.propertyGrid1.CommandsVisibleIfAvailable = true;
      this.propertyGrid1.Dock = DockStyle.Bottom;
      this.propertyGrid1.LargeButtons = false;
      this.propertyGrid1.LineColor = SystemColors.ScrollBar;
      this.propertyGrid1.Location = new Point(0, 164);
      this.propertyGrid1.Name = "propertyGrid1";
      this.propertyGrid1.Size = new Size(325, 223);
      this.propertyGrid1.TabIndex = 3;
      this.propertyGrid1.Text = "properties";
      this.propertyGrid1.ViewBackColor = SystemColors.Window;
      this.propertyGrid1.ViewForeColor = SystemColors.WindowText;
      this.splitter1.Dock = DockStyle.Bottom;
      this.splitter1.Location = new Point(0, 161);
      this.splitter1.Name = "splitter1";
      this.splitter1.Size = new Size(325, 3);
      this.splitter1.TabIndex = 4;
      this.splitter1.TabStop = false;
      this.panel2.Controls.AddRange(new Control[3]
      {
        (Control) this.tbClear,
        (Control) this.tbRemove,
        (Control) this.tbAdd
      });
      this.panel2.Dock = DockStyle.Top;
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(325, 23);
      this.panel2.TabIndex = 5;
      this.tbClear.Dock = DockStyle.Left;
      this.tbClear.Image = (Image) resourceManager.GetObject("tbClear.Image");
      this.tbClear.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbClear.ImageIndex = 2;
      this.tbClear.ImageList = this.imageList1;
      this.tbClear.Location = new Point(114, 0);
      this.tbClear.Name = "tbClear";
      this.tbClear.Size = new Size(51, 23);
      this.tbClear.TabIndex = 2;
      this.tbClear.Text = "Clear";
      this.tbClear.TextAlign = ContentAlignment.MiddleLeft;
      this.tbClear.Click += new EventHandler(this.tbClear_Click);
      this.imageList1.ColorDepth = ColorDepth.Depth8Bit;
      this.imageList1.ImageSize = new Size(16, 16);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Magenta;
      this.tbRemove.Dock = DockStyle.Left;
      this.tbRemove.Image = (Image) resourceManager.GetObject("tbRemove.Image");
      this.tbRemove.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbRemove.ImageIndex = 1;
      this.tbRemove.ImageList = this.imageList1;
      this.tbRemove.Location = new Point(48, 0);
      this.tbRemove.Name = "tbRemove";
      this.tbRemove.Size = new Size(66, 23);
      this.tbRemove.TabIndex = 1;
      this.tbRemove.Text = "Remove";
      this.tbRemove.TextAlign = ContentAlignment.MiddleLeft;
      this.tbRemove.Click += new EventHandler(this.tbRemove_Click);
      this.tbAdd.Dock = DockStyle.Left;
      this.tbAdd.Image = (Image) resourceManager.GetObject("tbAdd.Image");
      this.tbAdd.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbAdd.ImageIndex = 0;
      this.tbAdd.ImageList = this.imageList1;
      this.tbAdd.Name = "tbAdd";
      this.tbAdd.Size = new Size(48, 23);
      this.tbAdd.TabIndex = 0;
      this.tbAdd.Text = "Add";
      this.tbAdd.TextAlign = ContentAlignment.MiddleLeft;
      this.tbAdd.Click += new EventHandler(this.tbAdd_Click);
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(325, 418);
      this.ControlBox = false;
      this.Controls.AddRange(new Control[5]
      {
        (Control) this.tree,
        (Control) this.splitter1,
        (Control) this.propertyGrid1,
        (Control) this.panel1,
        (Control) this.panel2
      });
      this.Font = new Font("Tahoma", 8f);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (TreeBaseEditor);
      this.ShowInTaskbar = false;
      this.Text = "Tree Node Editor";
      this.tree.EndInit();
      this.panel1.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    private void CopyNodes(NodeCollection fromNodes, NodeCollection toNodes)
    {
      toNodes.Clear();
      foreach (Node fromNode in (IEnumerable) fromNodes)
      {
        Node node = new Node();
        fromNode.CopyTo(node);
        toNodes.Add(node);
        this.CopyNodes(fromNode.Children, node.Children);
      }
    }

    private void CopyTree(TreeBase fromTree, TreeBase toTree)
    {
      toTree.BeginUpdate();
      try
      {
        toTree.Images = fromTree.Images;
        this.CopyNodes(fromTree.Nodes, toTree.Nodes);
      }
      finally
      {
        toTree.EndUpdate();
      }
    }

    private void btnOK_Click(object sender, EventArgs e) => this.CopyTree(this.tree, this._RealTree);

    private void tree_NodeSelected(object sender, NodeEventArgs e)
    {
      if (e.Node.Selected)
        this.propertyGrid1.SelectedObject = (object) e.Node;
      else
        this.propertyGrid1.SelectedObject = (object) null;
    }

    private void tbAdd_Click(object sender, EventArgs e)
    {
      NodeCollection nodeCollection;
      if (this.tree.FocusedNode == null)
      {
        nodeCollection = this.tree.Nodes;
      }
      else
      {
        this.tree.FocusedNode.Expanded = true;
        nodeCollection = this.tree.FocusedNode.Children;
      }
      Node node = new Node();
      node.Text = "New Node";
      nodeCollection.Add(node);
      this.tree.EditNode(node);
    }

    private void tbRemove_Click(object sender, EventArgs e)
    {
      if (this.tree.SelectedNodeCount == 0)
        return;
      foreach (Node node in new ArrayList(this.tree.SelectedNodes))
      {
        if (node.Parent != null)
          node.Parent.Children.Remove(node);
      }
    }

    private void tbClear_Click(object sender, EventArgs e) => this.tree.Nodes.Clear();
  }
}
