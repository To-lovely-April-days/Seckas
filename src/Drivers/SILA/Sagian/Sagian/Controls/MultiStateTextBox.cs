
// Type: Sagian.Controls.MultiStateTextBox




using Sagian.TestingFramework;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class MultiStateTextBox : UserControlBase
  {
    private TextBox textBox1;
    private Button btnChange;
    private Container components = (Container) null;
    private PopupComboBox _Popup;
    private StringCollection _Items = new StringCollection();
    private int _MaxPopupHeight = 200;
    private bool _ReadOnly = false;
    private Color _NormalBackColor = SystemColors.Window;
    private Color _NormalForeColor = SystemColors.ControlText;
    private Color _MultiForeColor = Color.Black;
    private Color _MultiBackColor = Color.LightGray;
    private MultiStateType _StateType = MultiStateType.Normal;

    public MultiStateTextBox()
    {
      this.InitializeComponent();
      this._Popup = new PopupComboBox();
      this._Popup.ShowApplyButton = true;
      this._Popup.ApplyClicked += new EventHandler(this.OnApplyClicked);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this._Popup.Dispose();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.textBox1 = new TextBox();
      this.btnChange = new Button();
      this.SuspendLayout();
      this.textBox1.Dock = DockStyle.Fill;
      this.textBox1.Location = new Point(0, 0);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new Size(160, 20);
      this.textBox1.TabIndex = 0;
      this.textBox1.Text = "";
      this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
      this.textBox1.Layout += new LayoutEventHandler(this.textBox1_Layout);
      this.btnChange.Dock = DockStyle.Right;
      this.btnChange.FlatStyle = FlatStyle.Popup;
      this.btnChange.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.btnChange.Location = new Point(160, 0);
      this.btnChange.Name = "btnChange";
      this.btnChange.Size = new Size(24, 24);
      this.btnChange.TabIndex = 1;
      this.btnChange.Text = "...";
      this.btnChange.Click += new EventHandler(this.btnChange_Click);
      this.Controls.Add((Control) this.textBox1);
      this.Controls.Add((Control) this.btnChange);
      this.Name = nameof (MultiStateTextBox);
      this.Size = new Size(184, 24);
      this.ResumeLayout(false);
    }

    [Browsable(true)]
    public override string Text
    {
      get => this.textBox1.Text;
      set => this.textBox1.Text = value;
    }

    public StringCollection Items
    {
      get => this._Items;
      set
      {
        this._Items = value;
        this.UpdatePopupListItems();
      }
    }

    [DefaultValue(false)]
    public bool Multiline
    {
      get => this.textBox1.Multiline;
      set
      {
        this.textBox1.Multiline = value;
        this._Popup.Multiline = value;
      }
    }

    public new BorderStyle BorderStyle
    {
      get => this.textBox1.BorderStyle;
      set => this.textBox1.BorderStyle = value;
    }

    [DefaultValue(200)]
    public int MaxPopupHeight
    {
      get => this._MaxPopupHeight;
      set
      {
        this._MaxPopupHeight = value;
        this._Popup.Height = Math.Min(value, this._Popup.CalculateDesiredHeight());
      }
    }

    public TimeSpan AnimationDuration
    {
      get => this._Popup.AnimationDuration;
      set => this._Popup.AnimationDuration = value;
    }

    [DefaultValue(false)]
    public bool ReadOnly
    {
      get => this._ReadOnly;
      set
      {
        this._ReadOnly = value;
        this._Popup.Height = Math.Min(this.MaxPopupHeight, this._Popup.CalculateDesiredHeight());
        this.UpdateUI();
      }
    }

    [Browsable(true)]
    public new event EventHandler TextChanged
    {
      add => base.TextChanged += value;
      remove => base.TextChanged -= value;
    }

    [Browsable(false)]
    public override Color ForeColor
    {
      get => base.ForeColor;
      set => base.ForeColor = value;
    }

    [Browsable(false)]
    public override Color BackColor
    {
      get => base.BackColor;
      set => base.BackColor = value;
    }

    public Color NormalBackColor
    {
      get => this._NormalBackColor;
      set
      {
        this._NormalBackColor = value;
        this.UpdateUI();
      }
    }

    protected bool ShouldSerializeNormalBackColor() => this._NormalBackColor != SystemColors.Window;

    public Color NormalForeColor
    {
      get => this._NormalForeColor;
      set
      {
        this._NormalForeColor = value;
        this.UpdateUI();
      }
    }

    protected bool ShouldSerializeNormalForeColor() => this._NormalForeColor != SystemColors.ControlText;

    public Color ButtonForeColor
    {
      get => this.btnChange.ForeColor;
      set => this.btnChange.ForeColor = value;
    }

    public Color ButtonBackColor
    {
      get => this.btnChange.BackColor;
      set => this.btnChange.BackColor = value;
    }

    public Color MultiForeColor
    {
      get => this._MultiForeColor;
      set
      {
        this._MultiForeColor = value;
        this.UpdateUI();
      }
    }

    protected bool ShouldSerializeMultiForeColor() => this._MultiForeColor != Color.Black;

    public Color MultiBackColor
    {
      get => this._MultiBackColor;
      set
      {
        this._MultiBackColor = value;
        this.UpdateUI();
      }
    }

    protected bool ShouldSerializeMultiBackColor() => this._MultiBackColor != Color.LightGray;

    [DefaultValue(MultiStateType.Normal)]
    public MultiStateType StateType
    {
      get => this._StateType;
      set
      {
        this._StateType = value;
        this.UpdateUI();
      }
    }

    private void HidePopup() => this._Popup.Hide(true);

    private void ShowPopup()
    {
      this.UpdatePopupListItems();
      this._Popup.Height = Math.Min(this.MaxPopupHeight, this._Popup.CalculateDesiredHeight());
      this._Popup.Width = this.Width;
      this._Popup.Show((Control) this, true);
    }

    private void UpdatePopupListItems()
    {
      int selectedIndex = this._Popup.SelectedIndex;
      this._Popup.ListBox.Items.Clear();
      foreach (object obj in this._Items)
        this._Popup.ListBox.Items.Add(obj);
      if (selectedIndex >= this._Items.Count)
        return;
      this._Popup.SelectedIndex = selectedIndex;
    }

    public void Populate(StringCollection vals)
    {
      this.Text = string.Empty;
      this.Items.Clear();
      foreach (string val in vals)
      {
        if (!this.Items.Contains(val))
          this.Items.Add(val);
      }
      this.StateType = this.Items.Count > 1 ? MultiStateType.Multi : MultiStateType.Normal;
      if (this.Items.Count != 1)
        return;
      this.Text = this.Items[0];
    }

    protected override void OnLoad(EventArgs e)
    {
      base.OnLoad(e);
      this.UpdateUI();
    }

    private void UpdateUI()
    {
      if (this.StateType == MultiStateType.Normal)
      {
        this.textBox1.ForeColor = this.NormalForeColor;
        this.textBox1.BackColor = this.NormalBackColor;
        this.textBox1.ReadOnly = this._ReadOnly;
        this.btnChange.Visible = false;
      }
      else
      {
        this.textBox1.ForeColor = this.MultiForeColor;
        this.textBox1.BackColor = this.MultiBackColor;
        this.textBox1.Text = "(multiple values)";
        this.textBox1.ReadOnly = true;
        this.btnChange.Visible = true;
      }
      this._Popup.ReadOnly = this.ReadOnly;
    }

    private void textBox1_Layout(object sender, LayoutEventArgs e) => this.Height = this.textBox1.Height;

    private void btnChange_Click(object sender, EventArgs e)
    {
      if (this._Popup.Visible)
        this.HidePopup();
      else
        this.ShowPopup();
    }

    private void OnApplyClicked(object sender, EventArgs e)
    {
      this.StateType = MultiStateType.Normal;
      this.Text = this._Popup.Text;
    }

    private void textBox1_TextChanged(object sender, EventArgs e) => this.OnTextChanged(e);
  }
}
