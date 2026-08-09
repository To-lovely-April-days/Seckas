
// Type: Sagian.Controls.PopupComboBox




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class PopupComboBox : PopupContainer
  {
    private ListBoxForPopup listBox1;
    private Panel panelBottom;
    private Button btnApply;
    private TextBox textBox1;
    private Panel panel1;
    private Panel textBoxPanel;
    private Panel dividerPanel;
    private IContainer components = (IContainer) null;
    private bool _HideOnItemDoubleClick = false;
    private bool _HideOnItemClick = false;
    private bool _ShowTextBoxArea = true;
    private bool _ReadOnly = false;

    public PopupComboBox()
    {
      this.InitializeComponent();
      this.BackColor = this.listBox1.BackColor;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.listBox1 = new ListBoxForPopup();
      this.panelBottom = new Panel();
      this.textBoxPanel = new Panel();
      this.textBox1 = new TextBox();
      this.btnApply = new Button();
      this.panel1 = new Panel();
      this.dividerPanel = new Panel();
      this.panelBottom.SuspendLayout();
      this.textBoxPanel.SuspendLayout();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      this.listBox1.BorderStyle = BorderStyle.None;
      this.listBox1.CausesValidation = false;
      this.listBox1.Dock = DockStyle.Bottom;
      this.listBox1.IntegralHeight = false;
      this.listBox1.Location = new Point(0, -1);
      this.listBox1.Name = "listBox1";
      this.listBox1.Size = new Size(190, 22);
      this.listBox1.TabIndex = 0;
      this.listBox1.KeyDown += new KeyEventHandler(this.listBox1_KeyDown);
      this.listBox1.MouseDown += new MouseEventHandler(this.listBox1_MouseDown);
      this.listBox1.DoubleClick += new EventHandler(this.listBox1_DoubleClick);
      this.listBox1.SelectedIndexChanged += new EventHandler(this.listBox1_SelectedIndexChanged);
      this.listBox1.MouseUp += new MouseEventHandler(this.listBox1_MouseUp);
      this.panelBottom.Controls.Add((Control) this.textBoxPanel);
      this.panelBottom.Controls.Add((Control) this.btnApply);
      this.panelBottom.Dock = DockStyle.Bottom;
      this.panelBottom.Location = new Point(0, 22);
      this.panelBottom.Name = "panelBottom";
      this.panelBottom.Size = new Size(190, 24);
      this.panelBottom.TabIndex = 1;
      this.textBoxPanel.BackColor = SystemColors.Window;
      this.textBoxPanel.Controls.Add((Control) this.textBox1);
      this.textBoxPanel.Dock = DockStyle.Fill;
      this.textBoxPanel.DockPadding.All = 3;
      this.textBoxPanel.Location = new Point(0, 0);
      this.textBoxPanel.Name = "textBoxPanel";
      this.textBoxPanel.Size = new Size(142, 24);
      this.textBoxPanel.TabIndex = 0;
      this.textBox1.BorderStyle = BorderStyle.None;
      this.textBox1.Dock = DockStyle.Fill;
      this.textBox1.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.textBox1.Location = new Point(3, 3);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new Size(136, 14);
      this.textBox1.TabIndex = 0;
      this.textBox1.Text = "";
      this.textBox1.KeyDown += new KeyEventHandler(this.textBox1_KeyDown);
      this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
      this.btnApply.Dock = DockStyle.Right;
      this.btnApply.FlatStyle = FlatStyle.Popup;
      this.btnApply.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.btnApply.Location = new Point(142, 0);
      this.btnApply.Name = "btnApply";
      this.btnApply.Size = new Size(48, 24);
      this.btnApply.TabIndex = 1;
      this.btnApply.Text = "Apply";
      this.btnApply.Visible = false;
      this.btnApply.Click += new EventHandler(this.btnApply_Click);
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.listBox1);
      this.panel1.Controls.Add((Control) this.dividerPanel);
      this.panel1.Controls.Add((Control) this.panelBottom);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(192, 48);
      this.panel1.TabIndex = 2;
      this.dividerPanel.BorderStyle = BorderStyle.FixedSingle;
      this.dividerPanel.Dock = DockStyle.Bottom;
      this.dividerPanel.Location = new Point(0, 21);
      this.dividerPanel.Name = "dividerPanel";
      this.dividerPanel.Size = new Size(190, 1);
      this.dividerPanel.TabIndex = 2;
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(192, 48);
      this.Controls.Add((Control) this.panel1);
      this.Name = nameof (PopupComboBox);
      this.panelBottom.ResumeLayout(false);
      this.textBoxPanel.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    public event EventHandler ApplyClicked;

    public event EventHandler SelectedIndexChanged;

    public event EventHandler TextBoxTextChanged;

    public event EventHandler ItemDoubleClick;

    public event EventHandler ItemClick;

    public event KeyEventHandler ListBoxKeyDown;

    protected virtual void OnListBoxKeyDown(KeyEventArgs e)
    {
      if (this.ListBoxKeyDown == null)
        return;
      this.ListBoxKeyDown((object) this, e);
    }

    protected virtual void OnItemClick(EventArgs e)
    {
      if (this.ItemClick == null)
        return;
      this.ItemClick((object) this, e);
    }

    protected virtual void OnApplyClicked(EventArgs e)
    {
      if (this.ApplyClicked == null)
        return;
      this.ApplyClicked((object) this, e);
    }

    protected virtual void OnSelectedIndexChanged(EventArgs e)
    {
      if (this.SelectedIndexChanged == null)
        return;
      this.SelectedIndexChanged((object) this, e);
    }

    protected virtual void OnTextBoxTextChanged(EventArgs e)
    {
      if (this.TextBoxTextChanged == null)
        return;
      this.TextBoxTextChanged((object) this, e);
    }

    protected virtual void OnItemDoubleClick(EventArgs e)
    {
      if (this.ItemDoubleClick == null)
        return;
      this.ItemDoubleClick((object) this, e);
    }

    public override string Text
    {
      get => this.textBox1 == null ? base.Text : this.textBox1.Text;
      set
      {
        if (this.textBox1 == null)
        {
          base.Text = value;
        }
        else
        {
          if (!(value != this.textBox1.Text))
            return;
          this.textBox1.Text = value;
          this.OnTextBoxTextChanged(EventArgs.Empty);
        }
      }
    }

    public int ItemHeight
    {
      get => this.listBox1.ItemHeight;
      set => this.listBox1.ItemHeight = value;
    }

    [DefaultValue(false)]
    public bool HoverSelect
    {
      get => this.listBox1.HoverSelect;
      set => this.listBox1.HoverSelect = value;
    }

    [DefaultValue(false)]
    public bool HideOnItemDoubleClick
    {
      get => this._HideOnItemDoubleClick;
      set => this._HideOnItemDoubleClick = value;
    }

    [DefaultValue(false)]
    public bool HideOnItemClick
    {
      get => this._HideOnItemClick;
      set => this._HideOnItemClick = value;
    }

    [DefaultValue(false)]
    public bool ShowApplyButton
    {
      get => this.btnApply.Visible;
      set => this.btnApply.Visible = value;
    }

    [DefaultValue(true)]
    public bool ShowTextBoxArea
    {
      get => this._ShowTextBoxArea;
      set
      {
        this._ShowTextBoxArea = value;
        this.panelBottom.Visible = value;
        this.dividerPanel.Visible = value;
      }
    }

    public ListBox ListBox => (ListBox) this.listBox1;

    public ListBox.ObjectCollection Items => this.listBox1.Items;

    public bool Multiline
    {
      get => this.textBox1.Multiline;
      set
      {
        this.textBox1.Multiline = value;
        if (value)
        {
          this.textBoxPanel.DockPadding.All = 0;
          this.textBox1.ScrollBars = ScrollBars.Both;
        }
        else
        {
          this.textBoxPanel.DockPadding.All = 3;
          this.textBox1.ScrollBars = ScrollBars.None;
        }
        this.SetBottomPanelHeight();
      }
    }

    [DefaultValue(true)]
    public bool AllowTextEntry
    {
      get => this.textBox1.ReadOnly;
      set => this.textBox1.ReadOnly = value;
    }

    public int SelectedIndex
    {
      get => this.ReadOnly ? -1 : this.listBox1.SelectedIndex;
      set
      {
        if (this.ReadOnly)
          return;
        this.listBox1.SelectedIndex = value;
      }
    }

    [DefaultValue(false)]
    public bool ReadOnly
    {
      get => this._ReadOnly;
      set
      {
        this._ReadOnly = value;
        if (this.ShowTextBoxArea)
        {
          this.panelBottom.Visible = !value;
          this.dividerPanel.Visible = !value;
        }
        if (value)
        {
          this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.None;
          this.listBox1.BackColor = SystemColors.Control;
        }
        else
        {
          this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.One;
          this.listBox1.BackColor = SystemColors.Window;
        }
      }
    }

    public int CalculateDesiredHeight() => this.ReadOnly || !this.ShowTextBoxArea ? this.CalculateListBoxHeight() : this.CalculateListBoxHeight() + this.dividerPanel.Height + this.panelBottom.Height;

    private int CalculateListBoxHeight() => this.listBox1.ItemHeight * this.listBox1.Items.Count + 2;

    protected override void OnPopupFinished(EventArgs e)
    {
      this.listBox1.Dock = DockStyle.Fill;
      base.OnPopupFinished(e);
    }

    protected override void OnPopupStarted(EventArgs e)
    {
      this.listBox1.Dock = DockStyle.Bottom;
      base.OnPopupStarted(e);
    }

    private void SetBottomPanelHeight()
    {
      if (this.textBox1.Multiline)
        this.panelBottom.Height = this.textBox1.Font.Height * 2 + 1;
      else
        this.panelBottom.Height = this.textBox1.Height + this.textBoxPanel.DockPadding.Bottom + this.textBoxPanel.DockPadding.Top;
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
      if (this.panelBottom != null && this.textBox1 != null)
        this.SetBottomPanelHeight();
      if (this.listBox1 != null)
        this.listBox1.Height = this.CalculateListBoxHeight();
      base.OnLayout(levent);
    }

    protected override void OnFontChanged(EventArgs e)
    {
      base.OnFontChanged(e);
      this.listBox1.Font = this.Font;
      this.textBox1.Font = this.Font;
      this.btnApply.Font = this.Font;
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
      this.OnTextBoxTextChanged(e);
      this.SelectedIndex = this.IndexOfCIS(this.Text);
    }

    private void btnApply_Click(object sender, EventArgs e)
    {
      this.HideWithPreviousAnimation();
      this.OnApplyClicked(EventArgs.Empty);
    }

    private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (this.listBox1.SelectedIndex >= 0)
      {
        this.Text = this.listBox1.SelectedItem.ToString();
        this.textBox1.SelectionLength = 0;
        this.textBox1.SelectionStart = this.Text.Length;
      }
      this.OnSelectedIndexChanged(e);
    }

    private void listBox1_DoubleClick(object sender, EventArgs e)
    {
      if (this.listBox1.SelectedIndex < 0)
        return;
      this.OnItemDoubleClick(e);
      if (!this.HideOnItemDoubleClick)
        return;
      this.HideWithPreviousAnimation();
    }

    private void listBox1_MouseDown(object sender, MouseEventArgs e)
    {
    }

    private void listBox1_MouseUp(object sender, MouseEventArgs e)
    {
      if (this.listBox1.SelectedIndex < 0)
        return;
      this.OnItemClick(EventArgs.Empty);
      if (!this.HideOnItemClick)
        return;
      this.HideWithPreviousAnimation();
    }

    private void textBox1_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.btnApply_Click(sender, EventArgs.Empty);
    }

    private void listBox1_KeyDown(object sender, KeyEventArgs e) => this.OnListBoxKeyDown(e);

    private int IndexOfCIS(string s)
    {
      for (int index = 0; index < this.listBox1.Items.Count; ++index)
      {
        if (string.Compare(this.listBox1.Items[index].ToString(), s, true) == 0)
          return index;
      }
      return -1;
    }
  }
}
