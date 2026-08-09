
// Type: Sagian.Controls.Testing.SendMailForm




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Web.Mail;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class SendMailForm : Form
  {
    private Label label1;
    private TextBox sendToAddress;
    private Label label2;
    private TextBox smtpServer;
    private Label label3;
    private Panel panel1;
    private Panel panel2;
    private DialogButtonManager dialogButtonManager1;
    private Button btnOK;
    private Button btnCancel;
    private ListBox attachments;
    private Panel panel3;
    private XPImageButton btnAdd;
    private XPImageButton btnRemove;
    private Label label4;
    private TextBox senderName;
    private OpenFileDialog openFileDialog;
    private Label label5;
    private TextBox comment;
    private TextBox senderEmail;
    private Label label6;
    private IContainer components;
    private string _XMLName = string.Empty;
    private string _XMLFile = string.Empty;
    private string _SendToAddress = string.Empty;

    public SendMailForm() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (SendMailForm));
      DialogButton dialogButton1 = new DialogButton();
      DialogButton dialogButton2 = new DialogButton();
      this.btnOK = new Button();
      this.btnCancel = new Button();
      this.label1 = new Label();
      this.sendToAddress = new TextBox();
      this.label2 = new Label();
      this.smtpServer = new TextBox();
      this.label3 = new Label();
      this.panel1 = new Panel();
      this.attachments = new ListBox();
      this.panel3 = new Panel();
      this.btnRemove = new XPImageButton();
      this.btnAdd = new XPImageButton();
      this.panel2 = new Panel();
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.label4 = new Label();
      this.senderName = new TextBox();
      this.openFileDialog = new OpenFileDialog();
      this.label5 = new Label();
      this.comment = new TextBox();
      this.senderEmail = new TextBox();
      this.label6 = new Label();
      this.panel1.SuspendLayout();
      this.panel3.SuspendLayout();
      this.panel2.SuspendLayout();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.SuspendLayout();
      this.btnOK.FlatStyle = FlatStyle.System;
      this.btnOK.Location = new Point(96, 16);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new Size(88, 23);
      this.btnOK.TabIndex = 0;
      this.btnOK.Text = "OK";
      this.btnOK.Click += new EventHandler(this.btnOK_Click);
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.FlatStyle = FlatStyle.System;
      this.btnCancel.Location = new Point(200, 16);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(88, 23);
      this.btnCancel.TabIndex = 1;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.label1.AutoSize = true;
      this.label1.Location = new Point(40, 8);
      this.label1.Name = "label1";
      this.label1.Size = new Size(50, 16);
      this.label1.TabIndex = 5;
      this.label1.Text = "Send To:";
      this.sendToAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.sendToAddress.Location = new Point(96, 4);
      this.sendToAddress.Name = "sendToAddress";
      this.sendToAddress.Size = new Size(304, 20);
      this.sendToAddress.TabIndex = 0;
      this.sendToAddress.Text = "";
      this.label2.AutoSize = true;
      this.label2.Location = new Point(16, 30);
      this.label2.Name = "label2";
      this.label2.Size = new Size(75, 16);
      this.label2.TabIndex = 6;
      this.label2.Text = "SMTP Server:";
      this.smtpServer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.smtpServer.Location = new Point(96, 28);
      this.smtpServer.Name = "smtpServer";
      this.smtpServer.Size = new Size(304, 20);
      this.smtpServer.TabIndex = 1;
      this.smtpServer.Text = "svindexchange.beckman.com";
      this.label3.BackColor = SystemColors.ControlDark;
      this.label3.Dock = DockStyle.Top;
      this.label3.ForeColor = SystemColors.ControlLightLight;
      this.label3.Location = new Point(0, 0);
      this.label3.Name = "label3";
      this.label3.Size = new Size(408, 19);
      this.label3.TabIndex = 0;
      this.label3.Text = "Additional Attachments";
      this.label3.TextAlign = ContentAlignment.MiddleLeft;
      this.panel1.Controls.Add((Control) this.attachments);
      this.panel1.Controls.Add((Control) this.panel3);
      this.panel1.Controls.Add((Control) this.label3);
      this.panel1.Dock = DockStyle.Bottom;
      this.panel1.Location = new Point(0, 230);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(408, 128);
      this.panel1.TabIndex = 5;
      this.attachments.Dock = DockStyle.Fill;
      this.attachments.Location = new Point(0, 19);
      this.attachments.Name = "attachments";
      this.attachments.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
      this.attachments.Size = new Size(304, 108);
      this.attachments.TabIndex = 1;
      this.panel3.Controls.Add((Control) this.btnRemove);
      this.panel3.Controls.Add((Control) this.btnAdd);
      this.panel3.Dock = DockStyle.Right;
      this.panel3.Location = new Point(304, 19);
      this.panel3.Name = "panel3";
      this.panel3.Size = new Size(104, 109);
      this.panel3.TabIndex = 2;
      this.btnRemove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnRemove.FlatStyle = FlatStyle.System;
      this.btnRemove.Image = (Image) resourceManager.GetObject("btnRemove.Image");
      this.btnRemove.ImageAlign = ContentAlignment.MiddleLeft;
      this.btnRemove.Location = new Point(8, 32);
      this.btnRemove.Name = "btnRemove";
      this.btnRemove.Size = new Size(88, 23);
      this.btnRemove.TabIndex = 1;
      this.btnRemove.Text = "Remove";
      this.btnRemove.Click += new EventHandler(this.btnRemove_Click);
      this.btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnAdd.FlatStyle = FlatStyle.System;
      this.btnAdd.Image = (Image) resourceManager.GetObject("btnAdd.Image");
      this.btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
      this.btnAdd.Location = new Point(8, 6);
      this.btnAdd.Name = "btnAdd";
      this.btnAdd.Size = new Size(89, 23);
      this.btnAdd.TabIndex = 0;
      this.btnAdd.Text = "Add";
      this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
      this.panel2.Controls.Add((Control) this.btnCancel);
      this.panel2.Controls.Add((Control) this.btnOK);
      this.panel2.Dock = DockStyle.Bottom;
      this.panel2.Location = new Point(0, 358);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(408, 48);
      this.panel2.TabIndex = 10;
      dialogButton1.Button = this.btnOK;
      dialogButton2.Button = this.btnCancel;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[2]
      {
        dialogButton1,
        dialogButton2
      });
      this.label4.AutoSize = true;
      this.label4.Location = new Point(27, 57);
      this.label4.Name = "label4";
      this.label4.Size = new Size(64, 16);
      this.label4.TabIndex = 7;
      this.label4.Text = "Your Name:";
      this.senderName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.senderName.Location = new Point(96, 54);
      this.senderName.Name = "senderName";
      this.senderName.Size = new Size(304, 20);
      this.senderName.TabIndex = 2;
      this.senderName.Text = "";
      this.openFileDialog.Filter = "All Files|*.*";
      this.label5.AutoSize = true;
      this.label5.Location = new Point(36, 108);
      this.label5.Name = "label5";
      this.label5.Size = new Size(56, 16);
      this.label5.TabIndex = 9;
      this.label5.Text = "Comment:";
      this.label5.TextAlign = ContentAlignment.MiddleRight;
      this.comment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.comment.Location = new Point(96, 104);
      this.comment.Multiline = true;
      this.comment.Name = "comment";
      this.comment.Size = new Size(304, 120);
      this.comment.TabIndex = 4;
      this.comment.Text = "";
      this.senderEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.senderEmail.Location = new Point(97, 79);
      this.senderEmail.Name = "senderEmail";
      this.senderEmail.Size = new Size(304, 20);
      this.senderEmail.TabIndex = 3;
      this.senderEmail.Text = "";
      this.label6.AutoSize = true;
      this.label6.Location = new Point(26, 82);
      this.label6.Name = "label6";
      this.label6.Size = new Size(66, 16);
      this.label6.TabIndex = 8;
      this.label6.Text = "Your E-mail:";
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(408, 406);
      this.Controls.Add((Control) this.senderEmail);
      this.Controls.Add((Control) this.label6);
      this.Controls.Add((Control) this.comment);
      this.Controls.Add((Control) this.label5);
      this.Controls.Add((Control) this.senderName);
      this.Controls.Add((Control) this.label4);
      this.Controls.Add((Control) this.smtpServer);
      this.Controls.Add((Control) this.label2);
      this.Controls.Add((Control) this.sendToAddress);
      this.Controls.Add((Control) this.label1);
      this.Controls.Add((Control) this.panel1);
      this.Controls.Add((Control) this.panel2);
      this.Icon = (Icon) resourceManager.GetObject("$this.Icon");
      this.Name = nameof (SendMailForm);
      this.Text = "Send E-Mail";
      this.Load += new EventHandler(this.SendMailForm_Load);
      this.panel1.ResumeLayout(false);
      this.panel3.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.ResumeLayout(false);
    }

    public string XMLName
    {
      get => this._XMLName;
      set => this._XMLName = value;
    }

    public string XMLFile
    {
      get => this._XMLFile;
      set => this._XMLFile = value;
    }

    public string SendToAddress
    {
      get => this._SendToAddress;
      set => this._SendToAddress = value;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
      if (this.openFileDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
        return;
      this.attachments.Items.Add((object) this.openFileDialog.FileName);
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
      while (this.attachments.SelectedIndices.Count > 0)
        this.attachments.Items.RemoveAt(this.attachments.SelectedIndices[0]);
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
      if (this.senderName.Text.Trim() == string.Empty)
        this.ShowError("You must enter your name.");
      else if (this.smtpServer.Text.Trim() == string.Empty)
        this.ShowError("You must enter an SMTP server.");
      else if (this.sendToAddress.Text.Trim() == string.Empty)
        this.ShowError("You must enter a Send To e-mail address.");
      else if (this.senderEmail.Text.Trim() == string.Empty)
      {
        this.ShowError("You must enter your e-mail address.");
      }
      else
      {
        if (!this.SendTheEmail())
          return;
        this.DialogResult = DialogResult.OK;
      }
    }

    private void ShowError(string error, params string[] args)
    {
      int num = (int) MessageBox.Show((IWin32Window) this, string.Format(error, (object[]) args), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.DialogResult = DialogResult.Cancel;
      this.Close();
    }

    private bool SendTheEmail()
    {
      MailMessage message = new MailMessage();
      message.From = string.Format("{0} <{1}>", (object) this.senderName.Text.Trim(), (object) this.senderEmail.Text.Trim());
      message.To = this.sendToAddress.Text.Trim();
      message.Subject = string.Format("[Test Plan Results] {0}", (object) this.XMLName);
      message.Priority = MailPriority.Normal;
      message.BodyFormat = MailFormat.Text;
      message.Body = this.comment.Text;
      if (this.XMLFile != string.Empty)
        message.Attachments.Add((object) new MailAttachment(this.XMLFile, MailEncoding.Base64));
      foreach (string filename in this.attachments.Items)
        message.Attachments.Add((object) new MailAttachment(filename, MailEncoding.Base64));
      SmtpMail.SmtpServer = this.smtpServer.Text.Trim();
      try
      {
        this.Enabled = false;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
          SmtpMail.Send(message);
        }
        finally
        {
          this.Enabled = true;
          Cursor.Current = Cursors.Default;
        }
        return true;
      }
      catch (Exception ex)
      {
        this.ShowError(ex.GetBaseException().Message + string.Format("\r\n\r\nYou may have to send the results manually; the file is located at {0}.", (object) this.XMLFile));
      }
      return false;
    }

    private void SendMailForm_Load(object sender, EventArgs e) => this.sendToAddress.Text = this.SendToAddress;
  }
}
