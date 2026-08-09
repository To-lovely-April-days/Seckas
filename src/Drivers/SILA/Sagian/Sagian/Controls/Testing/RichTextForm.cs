
// Type: Sagian.Controls.Testing.RichTextForm




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class RichTextForm : Form
  {
    private Panel panel1;
    private Panel panel2;
    private Button btnClose;
    private DialogButtonManager dialogButtonManager1;
    private RichTextBox richTextBox1;
    private IContainer components;

    public RichTextForm() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      DialogButton dialogButton = new DialogButton();
      ResourceManager resourceManager = new ResourceManager(typeof (RichTextForm));
      this.btnClose = new Button();
      this.panel1 = new Panel();
      this.richTextBox1 = new RichTextBox();
      this.panel2 = new Panel();
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.panel1.SuspendLayout();
      this.panel2.SuspendLayout();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.SuspendLayout();
      this.btnClose.DialogResult = DialogResult.OK;
      this.btnClose.Location = new Point(176, 9);
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new Size(120, 23);
      this.btnClose.TabIndex = 0;
      this.btnClose.Text = "Close";
      this.panel1.BackColor = SystemColors.Window;
      this.panel1.Controls.Add((Control) this.richTextBox1);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.DockPadding.All = 8;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(472, 310);
      this.panel1.TabIndex = 0;
      this.richTextBox1.BorderStyle = BorderStyle.None;
      this.richTextBox1.Dock = DockStyle.Fill;
      this.richTextBox1.Location = new Point(8, 8);
      this.richTextBox1.Name = "richTextBox1";
      this.richTextBox1.ReadOnly = true;
      this.richTextBox1.Size = new Size(456, 294);
      this.richTextBox1.TabIndex = 0;
      this.richTextBox1.Text = "";
      this.panel2.Controls.Add((Control) this.btnClose);
      this.panel2.Dock = DockStyle.Bottom;
      this.panel2.Location = new Point(0, 310);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(472, 40);
      this.panel2.TabIndex = 1;
      dialogButton.Button = this.btnClose;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[1]
      {
        dialogButton
      });
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(472, 350);
      this.Controls.Add((Control) this.panel1);
      this.Controls.Add((Control) this.panel2);
      this.Icon = (Icon) resourceManager.GetObject("$this.Icon");
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (RichTextForm);
      this.ShowInTaskbar = false;
      this.StartPosition = FormStartPosition.CenterParent;
      this.Text = nameof (RichTextForm);
      this.panel1.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.ResumeLayout(false);
    }

    public RichTextBox TextBox => this.richTextBox1;

    public static void ShowReadOnlyRTF(IWin32Window parent, string title, string rtf)
    {
      using (RichTextForm richTextForm = new RichTextForm())
      {
        richTextForm.Text = title;
        richTextForm.TextBox.ReadOnly = true;
        richTextForm.TextBox.Rtf = rtf;
        int num = (int) richTextForm.ShowDialog(parent);
      }
    }
  }
}
