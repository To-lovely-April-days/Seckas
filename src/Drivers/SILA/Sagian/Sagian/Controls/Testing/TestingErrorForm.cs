
// Type: Sagian.Controls.Testing.TestingErrorForm




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingErrorForm : Form
  {
    private Panel panel1;
    private Panel panel2;
    private Button btnClose;
    private TreeBase errorTree;
    private Container components = (Container) null;
    private TestingErrorCollection _Errors;

    public TestingErrorForm() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      ResourceManager resourceManager = new ResourceManager(typeof (TestingErrorForm));
      this.panel1 = new Panel();
      this.errorTree = new TreeBase();
      this.panel2 = new Panel();
      this.btnClose = new Button();
      this.panel1.SuspendLayout();
      this.errorTree.BeginInit();
      this.panel2.SuspendLayout();
      this.SuspendLayout();
      this.panel1.Controls.Add((Control) this.errorTree);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(578, 303);
      this.panel1.TabIndex = 0;
      this.errorTree.AutoEdit = false;
      this.errorTree.ColumnsVisible = false;
      this.errorTree.Dock = DockStyle.Fill;
      this.errorTree.FullRowSelect = true;
      this.errorTree.HorizontalGridLines = true;
      this.errorTree.Location = new Point(0, 0);
      this.errorTree.Name = "errorTree";
      this.errorTree.NodeHeight = 20;
      this.errorTree.ReadOnly = true;
      this.errorTree.ShowButtons = false;
      this.errorTree.ShowLines = false;
      this.errorTree.Size = new Size(578, 303);
      this.errorTree.TabIndex = 0;
      this.errorTree.Text = "treeBase1";
      this.errorTree.VariableNodeHeights = true;
      this.errorTree.NodeSelectionChanged += new NodeEventHandler(this.errorTree_NodeSelectionChanged);
      this.panel2.Controls.Add((Control) this.btnClose);
      this.panel2.Dock = DockStyle.Bottom;
      this.panel2.Location = new Point(0, 303);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(578, 40);
      this.panel2.TabIndex = 1;
      this.btnClose.Location = new Point(205, 8);
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new Size(168, 23);
      this.btnClose.TabIndex = 0;
      this.btnClose.Text = "Close";
      this.btnClose.Click += new EventHandler(this.btnClose_Click);
      this.AcceptButton = (IButtonControl) this.btnClose;
      this.AutoScaleBaseSize = new Size(6, 16);
      this.ClientSize = new Size(578, 343);
      this.Controls.Add((Control) this.panel1);
      this.Controls.Add((Control) this.panel2);
      this.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.FormBorderStyle = FormBorderStyle.FixedDialog;
      this.Icon = (Icon) resourceManager.GetObject("$this.Icon");
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (TestingErrorForm);
      this.ShowInTaskbar = false;
      this.StartPosition = FormStartPosition.CenterParent;
      this.Text = "Errors";
      this.panel1.ResumeLayout(false);
      this.errorTree.EndInit();
      this.panel2.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public TestingErrorCollection Errors
    {
      get => this._Errors;
      set => this._Errors = value;
    }

    public static TestingErrorForm Create(TestingErrorCollection errors)
    {
      TestingErrorForm testingErrorForm = new TestingErrorForm();
      testingErrorForm.Errors = errors;
      testingErrorForm.InitializeTree();
      return testingErrorForm;
    }

    public void InitializeTree()
    {
      this.errorTree.Nodes.Clear();
      foreach (TestingError error in (CollectionBase) this.Errors)
        this.errorTree.Nodes.Add(new Node(this.errorTree)
        {
          Text = error.ToString(),
          Tag = (object) error
        });
    }

    private void btnClose_Click(object sender, EventArgs e) => this.DialogResult = DialogResult.OK;

    private void errorTree_NodeSelectionChanged(object sender, NodeEventArgs e)
    {
      if (e.Node.Selected)
      {
        using (Graphics graphics = this.errorTree.CreateGraphics())
        {
          SizeF sizeF = graphics.MeasureString(e.Node.Text, this.errorTree.Font, this.errorTree.Width);
          e.Node.Height = Math.Max((int) Math.Ceiling((double) sizeF.Height), this.errorTree.NodeHeight);
        }
      }
      else
        e.Node.Height = this.errorTree.NodeHeight;
    }
  }
}
