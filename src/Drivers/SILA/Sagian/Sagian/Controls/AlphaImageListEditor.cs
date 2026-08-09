
// Type: Sagian.Controls.AlphaImageListEditor




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class AlphaImageListEditor : Form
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
    private ImageList imageList1;
    private Panel panel3;
    private PictureBox pictureBox1;
    private DialogButtonManager dialogButtonManager1;
    private ToolButton tbResize;
    private Panel panel4;
    private Button btnMoveUp;
    private Button btnMoveDown;
    private IContainer components;
    private IDesignerHost _Host;
    private AlphaImageList _AlphaImageList;

    public AlphaImageListEditor(AlphaImageList imagesToEdit, IDesignerHost host)
    {
      this.InitializeComponent();
      this._Host = host;
      this._AlphaImageList = imagesToEdit;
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
      ResourceManager resourceManager = new ResourceManager(typeof (AlphaImageListEditor));
      DialogButton dialogButton1 = new DialogButton();
      DialogButton dialogButton2 = new DialogButton();
      this.btnOK = new Button();
      this.btnCancel = new Button();
      this.tree = new TreeBase();
      this.imageList1 = new ImageList(this.components);
      this.panel1 = new Panel();
      this.propertyGrid1 = new PropertyGrid();
      this.splitter1 = new Splitter();
      this.panel2 = new Panel();
      this.tbResize = new ToolButton();
      this.tbClear = new ToolButton();
      this.tbRemove = new ToolButton();
      this.tbAdd = new ToolButton();
      this.panel3 = new Panel();
      this.pictureBox1 = new PictureBox();
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.panel4 = new Panel();
      this.btnMoveUp = new Button();
      this.btnMoveDown = new Button();
      this.tree.BeginInit();
      this.panel1.SuspendLayout();
      this.panel2.SuspendLayout();
      this.panel3.SuspendLayout();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.panel4.SuspendLayout();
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
      this.tree.Size = new Size(224, 181);
      this.tree.TabIndex = 0;
      this.tree.Text = "tree";
      this.tree.VariableNodeHeights = true;
      this.tree.NodeSelected += new NodeEventHandler(this.tree_NodeSelected);
      this.imageList1.ImageSize = new Size(16, 16);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Magenta;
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
      this.propertyGrid1.Location = new Point(0, 207);
      this.propertyGrid1.Name = "propertyGrid1";
      this.propertyGrid1.Size = new Size(432, 223);
      this.propertyGrid1.TabIndex = 3;
      this.propertyGrid1.Text = "properties";
      this.propertyGrid1.ViewBackColor = SystemColors.Window;
      this.propertyGrid1.ViewForeColor = SystemColors.WindowText;
      this.splitter1.Dock = DockStyle.Bottom;
      this.splitter1.Location = new Point(0, 204);
      this.splitter1.Name = "splitter1";
      this.splitter1.Size = new Size(432, 3);
      this.splitter1.TabIndex = 4;
      this.splitter1.TabStop = false;
      this.panel2.Controls.Add((Control) this.tbResize);
      this.panel2.Controls.Add((Control) this.tbClear);
      this.panel2.Controls.Add((Control) this.tbRemove);
      this.panel2.Controls.Add((Control) this.tbAdd);
      this.panel2.Dock = DockStyle.Top;
      this.panel2.Location = new Point(0, 0);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(432, 23);
      this.panel2.TabIndex = 5;
      this.tbResize.Dock = DockStyle.Left;
      this.tbResize.ImageAlign = ContentAlignment.MiddleLeft;
      this.tbResize.ImageIndex = 3;
      this.tbResize.ImageList = this.imageList1;
      this.tbResize.Location = new Point(165, 0);
      this.tbResize.Margin = 2;
      this.tbResize.MouseInControl = false;
      this.tbResize.Name = "tbResize";
      this.tbResize.Size = new Size(94, 23);
      this.tbResize.TabIndex = 3;
      this.tbResize.Text = "Resize Image";
      this.tbResize.TextAlign = ContentAlignment.MiddleLeft;
      this.tbResize.TextMargin = 16;
      this.tbResize.Click += new EventHandler(this.tbResize_Click);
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
      this.panel3.Controls.Add((Control) this.pictureBox1);
      this.panel3.Dock = DockStyle.Right;
      this.panel3.Location = new Point(256, 23);
      this.panel3.Name = "panel3";
      this.panel3.Size = new Size(176, 181);
      this.panel3.TabIndex = 6;
      this.pictureBox1.Dock = DockStyle.Fill;
      this.pictureBox1.Location = new Point(0, 0);
      this.pictureBox1.Name = "pictureBox1";
      this.pictureBox1.Size = new Size(176, 181);
      this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
      this.pictureBox1.TabIndex = 0;
      this.pictureBox1.TabStop = false;
      dialogButton1.Button = this.btnOK;
      dialogButton2.Button = this.btnCancel;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[2]
      {
        dialogButton1,
        dialogButton2
      });
      this.panel4.Controls.Add((Control) this.btnMoveDown);
      this.panel4.Controls.Add((Control) this.btnMoveUp);
      this.panel4.Dock = DockStyle.Right;
      this.panel4.Location = new Point(224, 23);
      this.panel4.Name = "panel4";
      this.panel4.Size = new Size(32, 181);
      this.panel4.TabIndex = 7;
      this.btnMoveUp.Dock = DockStyle.Top;
      this.btnMoveUp.Image = (Image) resourceManager.GetObject("btnMoveUp.Image");
      this.btnMoveUp.Location = new Point(0, 0);
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new Size(32, 48);
      this.btnMoveUp.TabIndex = 0;
      this.btnMoveUp.Click += new EventHandler(this.btnMoveUp_Click);
      this.btnMoveDown.Dock = DockStyle.Top;
      this.btnMoveDown.Image = (Image) resourceManager.GetObject("btnMoveDown.Image");
      this.btnMoveDown.Location = new Point(0, 48);
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new Size(32, 48);
      this.btnMoveDown.TabIndex = 1;
      this.btnMoveDown.Click += new EventHandler(this.btnMoveDown_Click);
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(432, 461);
      this.ControlBox = false;
      this.Controls.Add((Control) this.tree);
      this.Controls.Add((Control) this.panel4);
      this.Controls.Add((Control) this.panel3);
      this.Controls.Add((Control) this.splitter1);
      this.Controls.Add((Control) this.propertyGrid1);
      this.Controls.Add((Control) this.panel1);
      this.Controls.Add((Control) this.panel2);
      this.Font = new Font("Tahoma", 8f);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (AlphaImageListEditor);
      this.ShowInTaskbar = false;
      this.Text = "Alpha Image List Editor";
      this.Load += new EventHandler(this.AlphaImageListEditor_Load);
      this.tree.EndInit();
      this.panel1.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.panel3.ResumeLayout(false);
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.panel4.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    private void BuildTree()
    {
      foreach (AlphaImage image in (CollectionBase) this._AlphaImageList.Images)
        this.AddImage(image);
    }

    private void AddImage(AlphaImage img)
    {
      this._AlphaImageList.OnImageAdded(img);
      Node node = new Node(this.tree);
      node.Tag = (object) img;
      this.RefreshNode(node);
      this.tree.Nodes.Add(node);
    }

    private void RefreshNode(Node node)
    {
      if (node.Selected)
        this.pictureBox1.Image = (Image) null;
      AlphaImage tag = node.Tag as AlphaImage;
      if (node.Image != null)
        node.Image.Dispose();
      node.Image = (Image) tag.Image.Clone();
      node.Text = tag.ToString();
      node.Height = tag.Height;
      if (!node.Selected)
        return;
      this.pictureBox1.Image = node.Image;
    }

    private void RebuildImageList()
    {
      ArrayList arrayList = new ArrayList((ICollection) this._AlphaImageList.Images);
      this._AlphaImageList.Images.ClearWithoutDispose();
      foreach (Node node in (IEnumerable) this.tree.Nodes)
        this._AlphaImageList.Images.Add(node.Tag as AlphaImage);
      foreach (AlphaImage img in arrayList)
      {
        if (!this._AlphaImageList.Images.Contains(img))
          img.Dispose();
      }
    }

    private void DestroyNodes()
    {
      foreach (Node node in (IEnumerable) this.tree.Nodes)
        node.Image.Dispose();
      this.tree.Nodes.Clear();
    }

    private void btnOK_Click(object sender, EventArgs e) => this.RebuildImageList();

    private void btnCancel_Click(object sender, EventArgs e) => this.DestroyNodes();

    private void tree_NodeSelected(object sender, NodeEventArgs e)
    {
      if (e.Node.Selected)
      {
        this.propertyGrid1.SelectedObject = (object) (e.Node.Tag as AlphaImage);
        this.pictureBox1.Image = e.Node.Image;
      }
      else
      {
        this.propertyGrid1.SelectedObject = (object) null;
        this.pictureBox1.Image = (Image) null;
      }
    }

    private void tbAdd_Click(object sender, EventArgs e)
    {
      using (OpenFileDialog openFileDialog = new OpenFileDialog())
      {
        openFileDialog.Filter = string.Format("All image files ({0})|{0}|All files (*.*)|*.*", (object) "*bmp;*.jpg;*.gif;*.png;*.ico;*.emf;*.wmf");
        if (openFileDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
          return;
        try
        {
          this.AddImage(new AlphaImage(Image.FromFile(openFileDialog.FileName)));
        }
        catch (Exception ex)
        {
          int num = (int) MessageBox.Show((IWin32Window) this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        }
      }
    }

    private void tbRemove_Click(object sender, EventArgs e)
    {
      if (this.tree.SelectedNodeCount == 0)
        return;
      this.pictureBox1.Image = (Image) null;
      foreach (Node node in new ArrayList(this.tree.SelectedNodes))
      {
        if (node.Parent != null)
        {
          node.Parent.Children.Remove(node);
          node.Image.Dispose();
          node.Image = (Image) null;
        }
      }
      this.tree.Invalidate();
    }

    private void tbClear_Click(object sender, EventArgs e) => this.tree.Nodes.Clear();

    private void tbResize_Click(object sender, EventArgs e)
    {
      if (this.tree.SelectedNodeCount != 1)
        return;
      AlphaImage tag = (AlphaImage) this.tree.SelectedNode.Tag;
      using (AlphaImageListEditor.ChangeSizeForm changeSizeForm = new AlphaImageListEditor.ChangeSizeForm())
      {
        changeSizeForm.ImageSize = tag.Size;
        if (changeSizeForm.ShowDialog((IWin32Window) this) != DialogResult.OK)
          return;
        tag.Resize(changeSizeForm.ImageSize);
        this.RefreshNode(this.tree.SelectedNode);
      }
    }

    private void AlphaImageListEditor_Load(object sender, EventArgs e) => this.tbResize.Enabled = !this._AlphaImageList.EnforceImageSize;

    private void btnMoveUp_Click(object sender, EventArgs e)
    {
      ArrayList arrayList = new ArrayList(this.tree.SelectedNodes);
      this.tree.ClearSelected();
      this.tree.FocusedNode = (Node) null;
      foreach (Node node in arrayList)
        this.MoveNodeUp(node);
      foreach (Node node in arrayList)
        node.Selected = true;
    }

    private void btnMoveDown_Click(object sender, EventArgs e)
    {
      ArrayList arrayList = new ArrayList(this.tree.SelectedNodes);
      this.tree.ClearSelected();
      this.tree.FocusedNode = (Node) null;
      foreach (Node node in arrayList)
        this.MoveNodeDown(node);
      foreach (Node node in arrayList)
        node.Selected = true;
    }

    private void MoveNodeUp(Node node)
    {
      int index = this.tree.Nodes.IndexOf(node);
      if (index > 0)
      {
        this.tree.Nodes.RemoveAt(index);
        this.tree.Nodes.Insert(index - 1, node);
      }
      this.tree.Invalidate();
    }

    private void MoveNodeDown(Node node)
    {
      int index = this.tree.Nodes.IndexOf(node);
      if (index < this.tree.Nodes.Count - 1)
      {
        this.tree.Nodes.RemoveAt(index);
        this.tree.Nodes.Insert(index + 1, node);
      }
      this.tree.Invalidate();
    }

    public class ChangeSizeForm : Form
    {
      private Button btnOK;
      private Button btnCancel;
      private Label label1;
      private Label label2;
      private DialogButtonManager dialogButtonManager1;
      private ValidatingTextBox width;
      private ValidatingTextBox height;
      private IContainer components;

      public ChangeSizeForm()
      {
        this.InitializeComponent();
        this.width.UseMinAndMaxValue = true;
        this.height.UseMinAndMaxValue = true;
        this.width.MaxValue = Decimal.MaxValue;
        this.height.MaxValue = Decimal.MaxValue;
        this.width.MinValue = 1M;
        this.height.MinValue = 1M;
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
        DialogButton dialogButton1 = new DialogButton();
        DialogButton dialogButton2 = new DialogButton();
        this.btnOK = new Button();
        this.btnCancel = new Button();
        this.label1 = new Label();
        this.label2 = new Label();
        this.dialogButtonManager1 = new DialogButtonManager(this.components);
        this.width = new ValidatingTextBox();
        this.height = new ValidatingTextBox();
        ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
        this.SuspendLayout();
        this.btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnOK.DialogResult = DialogResult.OK;
        this.btnOK.Location = new Point(24, 55);
        this.btnOK.Name = "btnOK";
        this.btnOK.Size = new Size(64, 23);
        this.btnOK.TabIndex = 0;
        this.btnOK.Text = "OK";
        this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnCancel.DialogResult = DialogResult.Cancel;
        this.btnCancel.Location = new Point(104, 55);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(64, 23);
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Cancel";
        this.label1.AutoSize = true;
        this.label1.Location = new Point(15, 9);
        this.label1.Name = "label1";
        this.label1.Size = new Size(36, 16);
        this.label1.TabIndex = 2;
        this.label1.Text = "Width:";
        this.label2.AutoSize = true;
        this.label2.Location = new Point(12, 29);
        this.label2.Name = "label2";
        this.label2.Size = new Size(40, 16);
        this.label2.TabIndex = 3;
        this.label2.Text = "Height:";
        dialogButton1.Button = this.btnOK;
        dialogButton2.Button = this.btnCancel;
        this.dialogButtonManager1.Buttons.AddRange(new DialogButton[2]
        {
          dialogButton1,
          dialogButton2
        });
        this.width.InputType = NumberStyles.Integer;
        this.width.Location = new Point(55, 4);
        this.width.MaxValue = new Decimal(new int[4]
        {
          100,
          0,
          0,
          0
        });
        this.width.MinValue = new Decimal(new int[4]);
        this.width.Name = "width";
        this.width.Size = new Size(121, 20);
        this.width.TabIndex = 4;
        this.width.Text = "10";
        this.height.InputType = NumberStyles.Integer;
        this.height.Location = new Point(55, 26);
        this.height.MaxValue = new Decimal(new int[4]
        {
          100,
          0,
          0,
          0
        });
        this.height.MinValue = new Decimal(new int[4]);
        this.height.Name = "height";
        this.height.Size = new Size(121, 20);
        this.height.TabIndex = 5;
        this.height.Text = "10";
        this.AcceptButton = (IButtonControl) this.btnOK;
        this.AutoScaleBaseSize = new Size(5, 13);
        this.CancelButton = (IButtonControl) this.btnCancel;
        this.ClientSize = new Size(186, 82);
        this.ControlBox = false;
        this.Controls.Add((Control) this.height);
        this.Controls.Add((Control) this.width);
        this.Controls.Add((Control) this.label2);
        this.Controls.Add((Control) this.label1);
        this.Controls.Add((Control) this.btnCancel);
        this.Controls.Add((Control) this.btnOK);
        this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = nameof (ChangeSizeForm);
        this.ShowInTaskbar = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Change Image Size";
        ((ISupportInitialize) this.dialogButtonManager1).EndInit();
        this.ResumeLayout(false);
      }

      public Size ImageSize
      {
        get => new Size(this.width.GetIntegerValue(1), this.height.GetIntegerValue(1));
        set
        {
          this.width.Text = value.Width.ToString();
          this.height.Text = value.Height.ToString();
        }
      }
    }
  }
}
