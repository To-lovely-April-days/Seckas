
// Type: Sagian.Controls.ModalErrorForm




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ModalErrorForm : Form
  {
    private TreeBase errorList;
    private ImageList imageList1;
    private Panel panel1;
    private DialogButtonManager dialogButtonManager1;
    private Button btnClose;
    private IContainer components;

    public ModalErrorForm() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      TreeColumn treeColumn1 = new TreeColumn();
      TreeColumn treeColumn2 = new TreeColumn();
      ResourceManager resourceManager = new ResourceManager(typeof (ModalErrorForm));
      DialogButton dialogButton = new DialogButton();
      this.btnClose = new Button();
      this.errorList = new TreeBase();
      this.imageList1 = new ImageList(this.components);
      this.panel1 = new Panel();
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.errorList.BeginInit();
      this.panel1.SuspendLayout();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.SuspendLayout();
      this.btnClose.Location = new Point(184, 8);
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new Size(136, 23);
      this.btnClose.TabIndex = 0;
      this.btnClose.Text = "OK";
      this.btnClose.Click += new EventHandler(this.btnClose_Click);
      this.errorList.AutoEdit = false;
      treeColumn1.Text = "";
      treeColumn1.Width = 18;
      treeColumn2.Text = "Description";
      treeColumn2.Width = 475;
      this.errorList.Columns.AddRange(new TreeColumn[2]
      {
        treeColumn1,
        treeColumn2
      });
      this.errorList.ColumnsVisible = true;
      this.errorList.Dock = DockStyle.Fill;
      this.errorList.FullRowSelect = true;
      this.errorList.HorizontalGridLines = true;
      this.errorList.Images = this.imageList1;
      this.errorList.Location = new Point(0, 0);
      this.errorList.Name = "errorList";
      this.errorList.NodeHeight = 20;
      this.errorList.ReadOnly = true;
      this.errorList.ShowButtons = false;
      this.errorList.ShowLines = false;
      this.errorList.Size = new Size(504, 189);
      this.errorList.TabIndex = 4;
      this.errorList.Text = "treeBase1";
      this.errorList.VerticalGridLines = true;
      this.imageList1.ImageSize = new Size(16, 16);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Magenta;
      this.panel1.Controls.Add((Control) this.btnClose);
      this.panel1.Dock = DockStyle.Bottom;
      this.panel1.Location = new Point(0, 189);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(504, 40);
      this.panel1.TabIndex = 5;
      dialogButton.Button = this.btnClose;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[1]
      {
        dialogButton
      });
      this.AcceptButton = (IButtonControl) this.btnClose;
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(504, 229);
      this.Controls.Add((Control) this.errorList);
      this.Controls.Add((Control) this.panel1);
      this.Icon = (Icon) resourceManager.GetObject("$this.Icon");
      this.Name = nameof (ModalErrorForm);
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "Errors";
      this.errorList.EndInit();
      this.panel1.ResumeLayout(false);
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.ResumeLayout(false);
    }

    public static void ShowModal(
      string text,
      IWin32Window parent,
      ValidationErrorCollection errors,
      bool onTop)
    {
      using (ModalErrorForm modalErrorForm = new ModalErrorForm())
      {
        modalErrorForm.Text = text;
        modalErrorForm.TopMost = onTop;
        foreach (ValidationError error in (CollectionBase) errors)
          modalErrorForm.errorList.Nodes.Add(new Node(modalErrorForm.errorList)
          {
            Items = {
              error.Description
            },
            ImageIndex = error.ErrorType != ValidationErrorType.Warning ? 0 : 1
          });
        int num = (int) modalErrorForm.ShowDialog(parent);
      }
    }

    private void btnClose_Click(object sender, EventArgs e) => this.DialogResult = DialogResult.OK;
  }
}
