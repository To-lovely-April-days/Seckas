
// Type: Sagian.Controls.Testing.ScalarInputForm




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class ScalarInputForm : Form
  {
    private Button btnOK;
    private Button btnCancel;
    private Label lblInfo;
    private ValidatingTextBox tbValue;
    private Button btnBrowse;
    private Panel pnlBrowse;
    private Panel pnlInfo;
    private Panel pnlInput;
    private Panel pnlButtons;
    private OpenFileDialog openFileDialog;
    private DialogButtonManager dialogButtonManager1;
    private ShellFolderBrowser shellFolderBrowser;
    private IContainer components;
    private ScalarInputType _InputType = ScalarInputType.String;
    private bool _ShowCancelButton = true;
    private bool _AllowEmptyString = false;

    public ScalarInputForm() => this.InitializeComponent();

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
      this.lblInfo = new Label();
      this.pnlButtons = new Panel();
      this.pnlInfo = new Panel();
      this.pnlInput = new Panel();
      this.tbValue = new ValidatingTextBox();
      this.pnlBrowse = new Panel();
      this.btnBrowse = new Button();
      this.openFileDialog = new OpenFileDialog();
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.shellFolderBrowser = new ShellFolderBrowser();
      this.pnlButtons.SuspendLayout();
      this.pnlInfo.SuspendLayout();
      this.pnlInput.SuspendLayout();
      this.pnlBrowse.SuspendLayout();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.SuspendLayout();
      this.btnOK.Location = new Point(128, 8);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new Size(80, 23);
      this.btnOK.TabIndex = 0;
      this.btnOK.Text = "OK";
      this.btnOK.Click += new EventHandler(this.btnOK_Click);
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(224, 8);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(80, 23);
      this.btnCancel.TabIndex = 1;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.lblInfo.Dock = DockStyle.Fill;
      this.lblInfo.Location = new Point(8, 8);
      this.lblInfo.Name = "lblInfo";
      this.lblInfo.Size = new Size(416, 48);
      this.lblInfo.TabIndex = 0;
      this.lblInfo.Text = "Enter a value:";
      this.pnlButtons.Controls.Add((Control) this.btnCancel);
      this.pnlButtons.Controls.Add((Control) this.btnOK);
      this.pnlButtons.Dock = DockStyle.Bottom;
      this.pnlButtons.Location = new Point(0, 93);
      this.pnlButtons.Name = "pnlButtons";
      this.pnlButtons.Size = new Size(432, 40);
      this.pnlButtons.TabIndex = 1;
      this.pnlInfo.Controls.Add((Control) this.lblInfo);
      this.pnlInfo.Dock = DockStyle.Top;
      this.pnlInfo.DockPadding.All = 8;
      this.pnlInfo.Location = new Point(0, 0);
      this.pnlInfo.Name = "pnlInfo";
      this.pnlInfo.Size = new Size(432, 64);
      this.pnlInfo.TabIndex = 2;
      this.pnlInput.Controls.Add((Control) this.tbValue);
      this.pnlInput.Controls.Add((Control) this.pnlBrowse);
      this.pnlInput.Dock = DockStyle.Fill;
      this.pnlInput.DockPadding.All = 4;
      this.pnlInput.Location = new Point(0, 64);
      this.pnlInput.Name = "pnlInput";
      this.pnlInput.Size = new Size(432, 29);
      this.pnlInput.TabIndex = 3;
      this.tbValue.BackColor = SystemColors.Window;
      this.tbValue.Dock = DockStyle.Fill;
      this.tbValue.ErrorBackColor = Color.LightCoral;
      this.tbValue.InputType = NumberStyles.Any;
      this.tbValue.Location = new Point(4, 4);
      this.tbValue.MaxValue = new Decimal(new int[4]
      {
        100,
        0,
        0,
        0
      });
      this.tbValue.MinValue = new Decimal(new int[4]);
      this.tbValue.Name = "tbValue";
      this.tbValue.Size = new Size(392, 21);
      this.tbValue.TabIndex = 0;
      this.tbValue.Text = "";
      this.tbValue.TextChanged += new EventHandler(this.tbValue_TextChanged);
      this.pnlBrowse.Controls.Add((Control) this.btnBrowse);
      this.pnlBrowse.Dock = DockStyle.Right;
      this.pnlBrowse.Location = new Point(396, 4);
      this.pnlBrowse.Name = "pnlBrowse";
      this.pnlBrowse.Size = new Size(32, 21);
      this.pnlBrowse.TabIndex = 1;
      this.btnBrowse.FlatStyle = FlatStyle.Flat;
      this.btnBrowse.Location = new Point(3, 0);
      this.btnBrowse.Name = "btnBrowse";
      this.btnBrowse.Size = new Size(24, 21);
      this.btnBrowse.TabIndex = 2;
      this.btnBrowse.Text = "...";
      this.btnBrowse.Click += new EventHandler(this.btnBrowse_Click);
      dialogButton1.Button = this.btnOK;
      dialogButton2.Button = this.btnCancel;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[2]
      {
        dialogButton1,
        dialogButton2
      });
      this.shellFolderBrowser.BrowseFlags = BrowseFlags.NewDialogStyle;
      this.shellFolderBrowser.Title = "Browse for Folder";
      this.AcceptButton = (IButtonControl) this.btnOK;
      this.AutoScaleBaseSize = new Size(5, 14);
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(432, 133);
      this.ControlBox = false;
      this.Controls.Add((Control) this.pnlInput);
      this.Controls.Add((Control) this.pnlInfo);
      this.Controls.Add((Control) this.pnlButtons);
      this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (ScalarInputForm);
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "Input Value";
      this.pnlButtons.ResumeLayout(false);
      this.pnlInfo.ResumeLayout(false);
      this.pnlInput.ResumeLayout(false);
      this.pnlBrowse.ResumeLayout(false);
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.ResumeLayout(false);
    }

    public ScalarInputType InputType
    {
      get => this._InputType;
      set => this._InputType = value;
    }

    public bool ShowCancelButton
    {
      get => this._ShowCancelButton;
      set => this._ShowCancelButton = value;
    }

    public bool AllowEmptyString
    {
      get => this._AllowEmptyString;
      set => this._AllowEmptyString = value;
    }

    public string InfoText
    {
      get => this.lblInfo.Text;
      set => this.lblInfo.Text = value;
    }

    public string Value
    {
      get => this.tbValue.Text;
      set => this.tbValue.Text = value;
    }

    protected override void OnLoad(EventArgs e)
    {
      base.OnLoad(e);
      this.Activate();
      this.pnlBrowse.Visible = this.InputType == ScalarInputType.Filename || this.InputType == ScalarInputType.Folder;
      this.btnCancel.Visible = this.ShowCancelButton;
      if (this.InputType == ScalarInputType.Integer)
      {
        this.tbValue.InputType = NumberStyles.Integer;
      }
      else
      {
        if (this.InputType != ScalarInputType.Number)
          return;
        this.tbValue.InputType = NumberStyles.Number;
      }
    }

    private void btnOK_Click(object sender, EventArgs e) => this.DialogResult = DialogResult.OK;

    private void btnCancel_Click(object sender, EventArgs e) => this.DialogResult = DialogResult.Cancel;

    private void tbValue_TextChanged(object sender, EventArgs e) => this.UpdateState();

    private void btnBrowse_Click(object sender, EventArgs e)
    {
      if (this.InputType == ScalarInputType.Folder)
      {
        if (!this.shellFolderBrowser.ShowDialog((IWin32Window) this))
          return;
        this.tbValue.Text = this.shellFolderBrowser.FolderPath;
      }
      else
      {
        if (this.openFileDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
          return;
        this.tbValue.Text = this.openFileDialog.FileName;
      }
    }

    private void UpdateState() => this.btnOK.Enabled = this.tbValue.Text.Trim() != string.Empty || this.AllowEmptyString;

    public static bool Show(ref string value, IWin32Window parent, string title, string infoText) => ScalarInputForm.Show(ref value, parent, title, infoText, ScalarInputType.String, true, false);

    public static bool Show(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText,
      ScalarInputType inputType)
    {
      return ScalarInputForm.Show(ref value, parent, title, infoText, inputType, true, false);
    }

    public static bool Show(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText,
      ScalarInputType inputType,
      bool showCancelButton)
    {
      return ScalarInputForm.Show(ref value, parent, title, infoText, inputType, showCancelButton, false);
    }

    public static bool Show(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText,
      ScalarInputType inputType,
      bool showCancelButton,
      bool allowEmptyString)
    {
      using (ScalarInputForm scalarInputForm = new ScalarInputForm())
      {
        scalarInputForm.Text = title;
        scalarInputForm.InfoText = infoText;
        scalarInputForm.InputType = inputType;
        scalarInputForm.ShowCancelButton = showCancelButton;
        scalarInputForm.AllowEmptyString = allowEmptyString;
        scalarInputForm.Value = value;
        if (scalarInputForm.ShowDialog(parent) != DialogResult.OK)
          return false;
        value = scalarInputForm.Value;
        return true;
      }
    }
  }
}
