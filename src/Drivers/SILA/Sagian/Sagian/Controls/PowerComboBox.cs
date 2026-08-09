
// Type: Sagian.Controls.PowerComboBox




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PowerComboBox : ControlBase
  {
    private ComboBoxItemCollection _Items;
    private int _ItemHeight;
    private bool _ItemHeightSet = false;
    private int _DropDownCount = 8;
    private ComboBoxItem _SelectedItem;
    private bool _HandleTab = true;
    private bool _AllowDelete = false;
    private bool _ShowButton = true;
    private ComboBoxItem _BeforeDropDownSelection;
    private PowerComboBox.DropDownForm _DropDown;
    private bool _ItemsValid = false;
    private int _TextUpdateCount = 0;
    private TextBox _TextBox;
    private PowerComboBox.TextBoxState _SavedState;
    private bool _TextBoxChanging;
    private bool _ValidatingItems;
    private int _Margin;
    private bool _UpdatingLayout = false;
    private int _UpdateCount = 0;
    private IComparer _ItemComparer;
    private bool _MouseInButton = false;
    private bool _ShowAll = false;
    private ThemedComboBoxRenderer _Renderer;
    private ThemedTextBoxRenderer _TextRenderer;

    public static bool IsThemed => OSFeature.Feature.IsPresent(OSFeature.Themes) && ThemedControlRenderer.OperatingSystemSupportsThemes && ThemedControlRenderer.IsThemeActive && ThemedControlRenderer.IsAppThemed;

    public PowerComboBox()
    {
      this._Items = new ComboBoxItemCollection(this);
      this._TextBox = new TextBox();
      this._TextBox.BorderStyle = BorderStyle.None;
      this._Margin = SystemInformation.Border3DSize.Height + 2;
      this._ItemHeight = this._TextBox.Height - 2;
      this.Height = this._TextBox.Height + this._Margin * 2;
      this._TextBox.Parent = (Control) this;
      this._TextBox.TextChanged += new EventHandler(this.OnEditTextChanged);
      this._TextBox.KeyDown += new KeyEventHandler(this.OnEditKeyDown);
      this._TextBox.KeyPress += new KeyPressEventHandler(this.OnEditKeyPress);
      this._TextBox.KeyUp += new KeyEventHandler(this.OnEditKeyUp);
      this._TextBox.MouseWheel += new MouseEventHandler(this.OnEditMouseWheel);
      this._TextBox.LostFocus += new EventHandler(this.OnEditLostFocus);
      this._TextBox.SizeChanged += new EventHandler(this.OnEditSizeChanged);
      this._SavedState = new PowerComboBox.TextBoxState(this);
      this.SetStyle(ControlStyles.ResizeRedraw, true);
      this.SetStyle(ControlStyles.FixedHeight, true);
      this.SetStyle(ControlStyles.Selectable, false);
      this.SetStyle(ControlStyles.StandardDoubleClick, false);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.DismissDropDown(true);
        this._TextBox.Dispose();
        if (this._Renderer != null)
          this._Renderer.Dispose();
        if (this._TextRenderer != null)
          this._TextRenderer.Dispose();
      }
      base.Dispose(disposing);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public ComboBoxItemCollection Items => this._Items;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public string ActualText => this._SavedState.IsAssigned ? this._SavedState.Text : this._TextBox.Text;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool IsDroppedDown
    {
      get => this._DropDown != null && this._DropDown.Visible;
      set
      {
        if (value == this.IsDroppedDown)
          return;
        if (value)
          this.DropDown();
        else
          this.DismissDropDown(true);
      }
    }

    public int ItemHeight
    {
      get => this._ItemHeight;
      set
      {
        if (value == this._ItemHeight)
          return;
        this._ItemHeightSet = value > 0;
        value = Math.Max(value, this._TextBox.Height - 2);
        this._ItemHeight = value;
        if (!this.IsDroppedDown)
          return;
        this._DropDown.AutoSize();
      }
    }

    protected bool ShouldSerializeItemHeight() => this._ItemHeightSet;

    protected void ResetItemHeight() => this.ItemHeight = 0;

    [DefaultValue(8)]
    public int DropDownCount
    {
      get => this._DropDownCount;
      set
      {
        value = Math.Max(1, value);
        if (value == this._DropDownCount)
          return;
        this._DropDownCount = value;
        if (!this.IsDroppedDown)
          return;
        this._DropDown.AutoSize();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public ComboBoxItem SelectedItem
    {
      get => this._SelectedItem;
      set
      {
        if (value == this._SelectedItem)
          return;
        this._SelectedItem = value;
        if (this.IsDroppedDown)
          this._DropDown.List.Highlighted = value;
        if (!this._TextBoxChanging)
        {
          this.BeginUpdateText();
          try
          {
            if (value == null)
            {
              this._SavedState.Pop();
            }
            else
            {
              this._SavedState.Push();
              this._TextBox.Text = this._SelectedItem.Text;
              this._TextBox.SelectAll();
            }
          }
          finally
          {
            this.EndUpdateText();
          }
        }
        if (this.IsDroppedDown)
          return;
        this.OnSelectedItemChanged();
      }
    }

    [DefaultValue(true)]
    public bool HandleTab
    {
      get => this._HandleTab;
      set => this._HandleTab = value;
    }

    [DefaultValue(false)]
    public bool AllowDelete
    {
      get => this._AllowDelete;
      set => this._AllowDelete = value;
    }

    [DefaultValue(true)]
    public bool ShowButton
    {
      get => this._ShowButton;
      set
      {
        if (value == this._ShowButton)
          return;
        this._ShowButton = value;
        this.PerformLayout();
        this.Invalidate();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int SelectionStart
    {
      get => this._TextBox.SelectionStart;
      set => this._TextBox.SelectionStart = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int SelectionLength
    {
      get => this._TextBox.SelectionLength;
      set => this._TextBox.SelectionLength = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SelectedText
    {
      get => this._TextBox.SelectedText;
      set => this._TextBox.SelectedText = value;
    }

    public void SelectAll() => this._TextBox.SelectAll();

    public void Copy() => this._TextBox.Copy();

    public void Paste() => this._TextBox.Paste();

    public void Cut() => this._TextBox.Cut();

    public bool DropDown()
    {
      if (this.IsDroppedDown)
        return true;
      if (this._DropDown != null)
      {
        PowerComboBox.DropDownForm dropDown = this._DropDown;
        try
        {
          this._DropDown = (PowerComboBox.DropDownForm) null;
          dropDown.DismissPopup();
        }
        finally
        {
          dropDown.Dispose();
        }
      }
      if (!this.IsHandleCreated || !this.Enabled || !this.Visible || this.Parent == null)
        return false;
      Form form = this.FindForm();
      if (form == null)
        return false;
      form.Activate();
      if (!this._TextBox.Focus())
        return false;
      this._BeforeDropDownSelection = this._SelectedItem;
      PowerComboBox.DropDownForm dropDownForm = new PowerComboBox.DropDownForm(this);
      dropDownForm.List.PopulateItems();
      if (dropDownForm.List.Count == 0)
      {
        dropDownForm.Dispose();
        return false;
      }
      this._DropDown = dropDownForm;
      if (this.OnDroppingDown())
        return false;
      this._DropDown.ShowPopup(this.FindForm());
      this.OnDroppedDown();
      return true;
    }

    public void DismissDropDown(bool cancel)
    {
      if (this._DropDown == null || this._DropDown.Visible && this.OnDismissingDropDown())
        return;
      PowerComboBox.DropDownForm dropDown = this._DropDown;
      try
      {
        this._DropDown = (PowerComboBox.DropDownForm) null;
        dropDown.ForceDismiss();
      }
      finally
      {
        dropDown.Dispose();
      }
      if (cancel)
      {
        this.SelectedItem = this._BeforeDropDownSelection;
      }
      else
      {
        if (this._SelectedItem != this._BeforeDropDownSelection)
          this.OnSelectedItemChanged();
        this.ShowAll = true;
      }
      this._SavedState.Clear();
      this.OnDismissedDropDown();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
      if (!this.Enabled)
        this.IsDroppedDown = false;
      base.OnEnabledChanged(e);
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
      if (!this.Visible)
        this.IsDroppedDown = false;
      base.OnVisibleChanged(e);
    }

    protected override void OnParentChanged(EventArgs e)
    {
      if (!this.Visible)
        this.IsDroppedDown = false;
      base.OnParentChanged(e);
    }

    internal PowerComboBox.DropDownForm GetDropDown() => this._DropDown;

    protected virtual void OnDroppedDown()
    {
      if (this.DroppedDown == null)
        return;
      this.DroppedDown((object) this, EventArgs.Empty);
    }

    public event EventHandler DroppedDown;

    protected virtual void OnDismissedDropDown()
    {
      if (this.DismissedDropDown == null)
        return;
      this.DismissedDropDown((object) this, EventArgs.Empty);
    }

    public event EventHandler DismissedDropDown;

    protected virtual void OnValidateItem(ComboBoxItem item)
    {
      if (this.ValidateItem != null)
        this.ValidateItem(new ComboBoxItemEventArgs(item));
      else
        item.Visible = this._ShowAll || item.Text.ToLower().IndexOf(this.ActualText.ToLower()) >= 0;
    }

    public event ComboBoxItemEventHandler ValidateItem;

    protected virtual void OnSelectedItemChanged()
    {
      if (this.SelectedItemChanged == null)
        return;
      this.SelectedItemChanged((object) this, EventArgs.Empty);
    }

    public event EventHandler SelectedItemChanged;

    protected virtual void OnItemHighlighted(ComboBoxItem item)
    {
      if (this.ItemHighlighted == null)
        return;
      this.ItemHighlighted(new ComboBoxItemEventArgs(item));
    }

    public event ComboBoxItemEventHandler ItemHighlighted;

    protected virtual bool OnDroppingDown()
    {
      if (this.DroppingDown == null)
        return false;
      CancelEventArgs e = new CancelEventArgs();
      this.DroppingDown((object) this, e);
      return e.Cancel;
    }

    public event CancelEventHandler DroppingDown;

    protected virtual bool OnDismissingDropDown()
    {
      if (this.DismissingDropDown == null)
        return false;
      CancelEventArgs e = new CancelEventArgs();
      this.DismissingDropDown((object) this, e);
      return e.Cancel;
    }

    public event CancelEventHandler DismissingDropDown;

    public void ValidateItems()
    {
      if (this._ItemsValid)
        return;
      this._ItemsValid = true;
      this._ValidatingItems = true;
      try
      {
        foreach (ComboBoxItem comboBoxItem in (IEnumerable) this._Items)
          this.OnValidateItem(comboBoxItem);
      }
      finally
      {
        this._ValidatingItems = false;
      }
    }

    private void BeginUpdateText() => ++this._TextUpdateCount;

    private void EndUpdateText()
    {
      if (this._TextUpdateCount <= 0)
        return;
      --this._TextUpdateCount;
    }

    private bool UpdatingText => this._TextUpdateCount > 0;

    private void OnEditTextChanged(object sender, EventArgs e)
    {
      this._TextBoxChanging = !this.UpdatingText;
      try
      {
        this.Text = this._TextBox.Text;
      }
      finally
      {
        this._TextBoxChanging = false;
      }
    }

    protected override void OnTextChanged(EventArgs e)
    {
      if (!this.UpdatingText)
      {
        this._SavedState.Clear();
        this.SelectedItem = this._Items[this.Text.ToLower()];
        this._ItemsValid = false;
        this.ShowAll = this.Text == "" || this._SelectedItem != null;
        if (this.IsDroppedDown || this._TextBox.Focused && this._TextBoxChanging)
        {
          if (!this.IsDroppedDown)
            this.IsDroppedDown = true;
          else if (!this._DropDown.AutoSize())
            this.IsDroppedDown = false;
        }
      }
      if (!this._TextBoxChanging)
        this._TextBox.Text = this.Text;
      base.OnTextChanged(e);
    }

    private void OnEditKeyDown(object sender, KeyEventArgs e)
    {
      switch (e.KeyCode)
      {
        case Keys.Tab:
          if (this.IsDroppedDown)
          {
            if (!this.HandleTab)
            {
              this.DismissDropDown(false);
              break;
            }
            if (Control.ModifierKeys == Keys.Shift)
              this._DropDown.List.DecrementHighlight(1, true);
            else
              this._DropDown.List.IncrementHighlight(1, true);
            e.Handled = true;
            break;
          }
          break;
        case Keys.Return:
          if (this.IsDroppedDown)
          {
            this.DismissDropDown(false);
            e.Handled = true;
            break;
          }
          break;
        case Keys.Escape:
          if (this.IsDroppedDown)
          {
            this.DismissDropDown(true);
            e.Handled = true;
            break;
          }
          break;
        case Keys.Prior:
          if (!this.IsDroppedDown)
          {
            this.IsDroppedDown = true;
            if (this.IsDroppedDown)
              this._DropDown.List.IncrementHighlight(0, false);
            else
              break;
          }
          else
            this._DropDown.List.DecrementHighlight(this._DropDownCount - 1, false);
          e.Handled = true;
          break;
        case Keys.Next:
          if (!this.IsDroppedDown)
          {
            this.IsDroppedDown = true;
            if (this.IsDroppedDown)
              this._DropDown.List.IncrementHighlight(0, false);
            else
              break;
          }
          else
            this._DropDown.List.IncrementHighlight(this._DropDownCount - 1, false);
          e.Handled = true;
          break;
        case Keys.Up:
          if (!this.IsDroppedDown)
          {
            this.IsDroppedDown = true;
            if (this.IsDroppedDown)
              this._DropDown.List.IncrementHighlight(0, false);
            else
              break;
          }
          else
            this._DropDown.List.DecrementHighlight(1, false);
          e.Handled = true;
          break;
        case Keys.Down:
          if (Control.ModifierKeys == Keys.Alt)
            this.IsDroppedDown = true;
          else if (!this.IsDroppedDown)
          {
            this.IsDroppedDown = true;
            if (this.IsDroppedDown)
              this._DropDown.List.IncrementHighlight(0, false);
            else
              break;
          }
          else
            this._DropDown.List.IncrementHighlight(1, false);
          e.Handled = true;
          break;
        case Keys.Delete:
          if (this.IsDroppedDown && this.AllowDelete)
          {
            ComboBoxItem highlighted = this._DropDown.List.Highlighted;
            if (highlighted != null)
            {
              this._Items.Remove(highlighted);
              if (this._TextBox.Text == highlighted.Text)
              {
                string text = highlighted.Text;
                if (this._TextBox.SelectionStart == text.Length - 1 || this._TextBox.SelectionStart == 0 && this._TextBox.SelectionLength == text.Length)
                  this._TextBox.Text = "";
              }
              e.Handled = true;
              break;
            }
            break;
          }
          break;
        case Keys.Down | Keys.Alt:
          this.IsDroppedDown = true;
          e.Handled = true;
          break;
      }
      this.OnKeyDown(e);
    }

    private void OnEditKeyUp(object sender, KeyEventArgs e)
    {
      switch (e.KeyCode)
      {
        case Keys.Tab:
        case Keys.Tab | Keys.Shift:
          e.Handled = this._HandleTab;
          break;
        case Keys.Return:
        case Keys.Escape:
        case Keys.Prior:
        case Keys.Next:
        case Keys.Up:
        case Keys.Down:
        case Keys.Down | Keys.Alt:
          e.Handled = true;
          break;
      }
      this.OnKeyUp(e);
    }

    private void OnEditKeyPress(object sender, KeyPressEventArgs e)
    {
      switch (e.KeyChar)
      {
        case '\t':
        case '\r':
        case '\u001B':
          e.Handled = true;
          break;
      }
      this.OnKeyPress(e);
    }

    protected override bool ProcessDialogKey(Keys keyData)
    {
      if (!this.IsDroppedDown)
        return base.ProcessDialogKey(keyData);
      switch (keyData)
      {
        case Keys.Tab:
          if (this._HandleTab)
          {
            this._DropDown.List.IncrementHighlight(1, true);
            return true;
          }
          this.DismissDropDown(false);
          return base.ProcessDialogKey(keyData);
        case Keys.Return:
          this.DismissDropDown(false);
          return true;
        case Keys.Escape:
          this.DismissDropDown(true);
          return true;
        case Keys.Tab | Keys.Shift:
          if (this._HandleTab)
          {
            this._DropDown.List.DecrementHighlight(1, true);
            return true;
          }
          this.DismissDropDown(false);
          return base.ProcessDialogKey(keyData);
        default:
          return base.ProcessDialogKey(keyData);
      }
    }

    private void OnEditMouseWheel(object sender, MouseEventArgs e)
    {
      if (!this.IsDroppedDown)
        return;
      this._DropDown.List.HandleMouseWheel(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
      this._TextBox.Focus();
      base.OnGotFocus(e);
    }

    public override bool Focused => this.ContainsFocus;

    private void OnEditLostFocus(object sender, EventArgs e) => this.DismissDropDown(true);

    protected override void SetBoundsCore(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      this.IsDroppedDown = false;
      base.SetBoundsCore(x, y, width, this._TextBox.Height + this._Margin * 2 - 1, specified);
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
      this._UpdatingLayout = true;
      try
      {
        this._TextBox.SetBounds(this._Margin, this._Margin, this.Width - 2 * this._Margin - (this._ShowButton ? SystemInformation.VerticalScrollBarWidth - 1 : 0), 0, BoundsSpecified.Location | BoundsSpecified.Width);
      }
      finally
      {
        this._UpdatingLayout = false;
      }
    }

    private void OnEditSizeChanged(object sender, EventArgs e)
    {
      if (this._UpdatingLayout)
        return;
      this.SetBounds(0, 0, 0, this._TextBox.Height + this._Margin * 2 - 1, BoundsSpecified.Height);
    }

    protected override void OnFontChanged(EventArgs e)
    {
      this.SetBounds(0, 0, 0, this._TextBox.Height + this._Margin * 2 - 1, BoundsSpecified.Height);
      base.OnFontChanged(e);
    }

    public void InvalidateItem(ComboBoxItem item)
    {
      if (!this.IsDroppedDown || this.IsUpdating)
        return;
      this._DropDown.List.InvalidateItem(item);
    }

    internal void ItemVisibleChanged(ComboBoxItem item)
    {
      if (!this.IsDroppedDown || this._ValidatingItems || this.IsUpdating)
        return;
      this._DropDown.List.PopulateItems();
    }

    internal void OnItemsChanged()
    {
      this._ItemsValid = false;
      if (this.IsUpdating)
        return;
      if (this.ItemsChanged != null)
        this.ItemsChanged((object) this, EventArgs.Empty);
      if (!this.IsDroppedDown)
        return;
      this.ValidateItems();
      this._DropDown.AutoSize();
    }

    public event EventHandler ItemsChanged;

    public void BeginUpdate() => ++this._UpdateCount;

    public void EndUpdate()
    {
      if (this._UpdateCount == 0 || --this._UpdateCount != 0 || this._ItemsValid)
        return;
      this.OnItemsChanged();
    }

    public bool IsUpdating => this._UpdateCount > 0;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public IComparer ItemComparer
    {
      get => this._ItemComparer;
      set => this._ItemComparer = value;
    }

    protected Rectangle ButtonRectangle
    {
      get
      {
        if (!this._ShowButton)
          return Rectangle.Empty;
        Size border3Dsize;
        int num1;
        if (!PowerComboBox.IsThemed)
        {
          border3Dsize = SystemInformation.Border3DSize;
          num1 = border3Dsize.Width;
        }
        else
          num1 = 1;
        int num2 = num1;
        int num3;
        if (!PowerComboBox.IsThemed)
        {
          border3Dsize = SystemInformation.Border3DSize;
          num3 = border3Dsize.Height;
        }
        else
          num3 = 1;
        int y = num3;
        return new Rectangle(this.Width - SystemInformation.VerticalScrollBarWidth - num2, y, SystemInformation.VerticalScrollBarWidth, this.Height - y * 2);
      }
    }

    protected bool MouseInButton
    {
      get => this._MouseInButton;
      set
      {
        value &= this._ShowButton;
        if (value == this._MouseInButton)
          return;
        this._MouseInButton = value;
        this.Invalidate(this.ButtonRectangle);
      }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      this.MouseInButton = this.ButtonRectangle.Contains(this.PointToClient(Control.MousePosition));
      base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
      this.MouseInButton = false;
      base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      if (e.Button == MouseButtons.Left && this._MouseInButton)
      {
        if (!this.IsDroppedDown)
        {
          this.ShowAll = true;
          this.IsDroppedDown = true;
        }
        else
          this.IsDroppedDown = false;
        this.Invalidate(this.ButtonRectangle);
      }
      base.OnMouseDown(e);
      this.Capture = false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      if (e.Button == MouseButtons.Left && this._MouseInButton)
        this.Invalidate(this.ButtonRectangle);
      base.OnMouseUp(e);
    }

    protected bool ShowAll
    {
      get => this._ShowAll;
      set
      {
        if (value == this._ShowAll)
          return;
        this._ShowAll = value;
        this._ItemsValid = false;
      }
    }

    protected override void OnClick(EventArgs e)
    {
      this._TextBox.Focus();
      base.OnClick(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
      if (PowerComboBox.IsThemed)
      {
        if (this._Renderer == null)
          this._Renderer = new ThemedComboBoxRenderer((Control) this);
        if (this._TextRenderer == null)
          this._TextRenderer = new ThemedTextBoxRenderer((Control) this);
        ThemedComboBoxRenderer.DropDownState dropDownState = ThemedComboBoxRenderer.DropDownState.Normal;
        if (!this.Enabled)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Disabled;
        else if (this.MouseInButton)
        {
          if (!this.IsDroppedDown)
            dropDownState = ThemedComboBoxRenderer.DropDownState.Hot;
          else if (Control.MouseButtons == MouseButtons.Left)
            dropDownState = ThemedComboBoxRenderer.DropDownState.Pressed;
        }
        this._TextRenderer.DrawTextBoxBackground(e.Graphics, this.ClientRectangle, this.Enabled);
        if (!this.Enabled)
        {
          Rectangle clientRectangle = this.ClientRectangle;
          clientRectangle.Inflate(-1, -1);
          clientRectangle.Width -= SystemInformation.VerticalScrollBarWidth;
          e.Graphics.FillRectangle(SystemBrushes.Control, clientRectangle);
        }
        if (!this._ShowButton)
          return;
        this._Renderer.DrawDropDownButton(e.Graphics, dropDownState, this.ButtonRectangle);
      }
      else
      {
        FrameControlState uState = FrameControlState.DFCS_CAPTIONMIN;
        if (!this.Enabled)
          uState |= FrameControlState.DFCS_INACTIVE;
        else if (this.MouseInButton)
        {
          if (Control.MouseButtons == MouseButtons.Left)
            uState |= FrameControlState.DFCS_PUSHED;
          else if (!this.IsDroppedDown)
            uState |= FrameControlState.DFCS_HOT;
        }
        ControlPaint.DrawBorder3D(e.Graphics, 0, 0, this.Width, this.Height, Border3DStyle.Sunken);
        if (this._ShowButton)
        {
          IntPtr hdc = e.Graphics.GetHdc();
          try
          {
            NativeMethods.RECT lprc = NativeMethods.RECT.FromRectangle(this.ButtonRectangle);
            NativeMethods.DrawFrameControl(hdc, ref lprc, FrameControlType.DFC_SCROLL, uState);
          }
          finally
          {
            e.Graphics.ReleaseHdc(hdc);
          }
        }
        Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
        ref Rectangle local = ref rect;
        Size border3Dsize = SystemInformation.Border3DSize;
        int width = -border3Dsize.Width;
        border3Dsize = SystemInformation.Border3DSize;
        int height = -border3Dsize.Height;
        local.Inflate(width, height);
        if (this._ShowButton)
          rect.Width -= this.ButtonRectangle.Width;
        if (!this.Enabled)
          e.Graphics.FillRectangle(SystemBrushes.Control, rect);
        else
          e.Graphics.FillRectangle(SystemBrushes.Window, rect);
      }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
    }

    protected override void WndProc(ref Message m)
    {
      if (m.Msg == 794)
        this.Invalidate();
      base.WndProc(ref m);
    }

    internal class DropDownForm : PopupForm
    {
      private PowerComboBox _Owner;
      private PowerComboBox.DropDownList _List;
      private ThemedTextBoxRenderer _Renderer;
      private bool _Forced = false;

      public DropDownForm(PowerComboBox owner)
      {
        this._Owner = owner;
        this._List = new PowerComboBox.DropDownList(this._Owner);
        this._List.Parent = (Control) this;
        this._List.Dock = DockStyle.Fill;
        this.StartPosition = FormStartPosition.Manual;
      }

      public PowerComboBox Owner => this._Owner;

      public PowerComboBox.DropDownList List => this._List;

      public override Rectangle DisplayRectangle
      {
        get
        {
          Rectangle displayRectangle = base.DisplayRectangle;
          displayRectangle.Inflate(-1, -1);
          return displayRectangle;
        }
      }

      protected override void OnPaintBackground(PaintEventArgs e)
      {
        if (PowerComboBox.IsThemed)
        {
          if (this._Renderer == null)
            this._Renderer = new ThemedTextBoxRenderer((Control) this);
          this._Renderer.DrawTextBoxBackground(e.Graphics, new Rectangle(0, 0, this.Width, this.Height), true);
        }
        else
          ControlPaint.DrawBorder(e.Graphics, new Rectangle(0, 0, this.Width, this.Height), this.ForeColor, ButtonBorderStyle.Solid);
      }

      protected override void OnPaint(PaintEventArgs e)
      {
      }

      public bool AutoSize()
      {
        this._List.PopulateItems();
        int count = this._List.Count;
        if (count == 0)
        {
          this._Owner.DismissDropDown(true);
          return false;
        }
        Point screen = this._Owner.PointToScreen(new Point(0, 0));
        int val1 = Math.Min(this._Owner.DropDownCount, count) * this._Owner.ItemHeight + 2;
        if (this._Owner.DropDownCount < count)
          this._List.AutoScrollMinSize = new Size(0, count * this._Owner.ItemHeight);
        else
          this._List.AutoScrollMinSize = Size.Empty;
        Rectangle workingArea = Screen.FromControl((Control) this._Owner).WorkingArea;
        int val2_1 = screen.Y - workingArea.Top;
        int val2_2 = workingArea.Bottom - screen.Y - this._Owner.Height;
        if (val2_1 > val2_2 && val1 > val2_2)
        {
          int height = Math.Min(val1, val2_1);
          this.SetBounds(screen.X, screen.Y - height, this._Owner.Width, height);
        }
        else
        {
          int height = Math.Min(val1, val2_2);
          this.SetBounds(screen.X, screen.Y + this._Owner.Height, this._Owner.Width, height);
        }
        this._List.Invalidate();
        this.Invalidate();
        return this._List.Count > 0;
      }

      protected override void OnShowPopup() => this.AutoSize();

      protected override void OnDismissPopup() => this._Owner.DismissDropDown(true);

      public void ForceDismiss()
      {
        this._Forced = true;
        try
        {
          this.DismissPopup();
        }
        finally
        {
          this._Forced = false;
        }
      }

      protected override bool CanDismissPopup() => this._Forced || !this._Owner.OnDismissingDropDown();
    }

    internal class DropDownList : ContainerControl
    {
      private PowerComboBox _Owner;
      private ToolTipManager _Tooltips;
      private Timer _ScrollTimer;
      private ComboBoxItem _Highlighted;
      private ArrayList _Items = new ArrayList();
      private bool _UpdatingHighlight = false;
      private Hashtable _LongItems = new Hashtable();
      private Point _LastMouse;
      private bool _ScrollDown;
      private bool _ScrollContinue;

      public DropDownList(PowerComboBox owner)
      {
        this._Owner = owner;
        this._Tooltips = new ToolTipManager();
        this._Tooltips.ToolTip += new ToolTipEventHandler(this.OnGetTooltip);
        this._Tooltips.Font = this._Owner.Font;
        this._Tooltips.SetToolTip((Control) this, "*");
        this._Tooltips.ShowAlways = true;
        this._Tooltips.ReshowDelay = 0;
        this._Highlighted = this._Owner.SelectedItem;
        this._ScrollTimer = new Timer();
        this._ScrollTimer.Interval = 80;
        this._ScrollTimer.Enabled = false;
        this._ScrollTimer.Tick += new EventHandler(this.OnScrollTimer);
        this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
      }

      protected override void Dispose(bool disposing)
      {
        if (!disposing)
          return;
        this._Tooltips.Dispose();
        this._ScrollTimer.Dispose();
      }

      public ComboBoxItem Highlighted
      {
        get => this._Highlighted;
        set => this.SetHighlighted(value, true);
      }

      private void SetHighlighted(ComboBoxItem value, bool scrollInView)
      {
        if (value == this._Highlighted)
          return;
        this.InvalidateItem(this._Highlighted);
        this._Highlighted = value;
        if (scrollInView)
        {
          if (this._Highlighted == null)
            this.AutoScrollPosition = Point.Empty;
          else
            this.ScrollInView(this._Highlighted);
        }
        this.InvalidateItem(this._Highlighted);
        this._Owner.OnItemHighlighted(this._Highlighted);
      }

      public void IncrementHighlight(int delta, bool canWrap)
      {
        if (this._Items.Count == 0)
          return;
        delta = Math.Max(0, delta);
        int index = this._Highlighted == null ? 0 : this.IndexOf(this._Highlighted) + delta;
        if (index >= this._Items.Count)
        {
          if (!canWrap)
            this._Owner.SelectedItem = this[this.Count - 1];
          else
            this._Owner.SelectedItem = (ComboBoxItem) null;
        }
        else
          this._Owner.SelectedItem = this[index];
      }

      public void DecrementHighlight(int delta, bool canWrap)
      {
        if (this._Items.Count == 0)
          return;
        delta = Math.Max(0, delta);
        int index = this._Highlighted == null ? (canWrap ? this.Count - 1 : -1) : this.IndexOf(this._Highlighted) - delta;
        if (index < 0)
        {
          if (!canWrap || index == -1)
            this._Owner.SelectedItem = (ComboBoxItem) null;
          else
            this._Owner.SelectedItem = this[this.Count - 1];
        }
        else
          this._Owner.SelectedItem = this[index];
      }

      public int Count => this._Items.Count;

      public ComboBoxItem this[int index] => (ComboBoxItem) this._Items[index];

      public void PopulateItems()
      {
        this._Items.Clear();
        this._Owner.ValidateItems();
        foreach (ComboBoxItem comboBoxItem in (IEnumerable) this._Owner.Items)
        {
          if (comboBoxItem.Visible)
            this._Items.Add((object) comboBoxItem);
        }
        if (this._Owner.ItemComparer != null)
          this._Items.Sort(this._Owner.ItemComparer);
        else
          this._Items.Sort();
        this.AutoScrollMinSize = new Size(0, this._Items.Count * this._Owner.ItemHeight);
        this.Invalidate();
      }

      protected override void OnMouseMove(MouseEventArgs e)
      {
        if (this.ClientRectangle.Contains(e.X, e.Y))
        {
          this.SetHighlighted(this.ItemFromPoint(e.X, e.Y), false);
          this._ScrollTimer.Enabled = false;
        }
        else
        {
          this.SetHighlighted(this._Owner.SelectedItem, false);
          this._ScrollTimer.Enabled = true;
        }
        base.OnMouseMove(e);
      }

      protected override void OnMouseLeave(EventArgs e)
      {
        this._ScrollTimer.Enabled = true;
        this.SetHighlighted(this._Owner.SelectedItem, false);
        base.OnMouseLeave(e);
      }

      public void ScrollInView(ComboBoxItem item)
      {
        if (this._UpdatingHighlight)
          return;
        Rectangle rectangle = this.ItemRectangle(item);
        if (rectangle.Y < 0)
        {
          this.AutoScrollPosition = new Point(0, rectangle.Y - this.AutoScrollPosition.Y);
          this.Invalidate();
        }
        else
        {
          if (rectangle.Bottom <= this.Height)
            return;
          this.AutoScrollPosition = new Point(0, rectangle.Bottom - this.Height - this.AutoScrollPosition.Y);
          this.Invalidate();
        }
      }

      protected override void OnHandleCreated(EventArgs e)
      {
        if (this._Highlighted != null)
          this.ScrollInView(this._Highlighted);
        base.OnHandleCreated(e);
      }

      protected override void OnMouseDown(MouseEventArgs e)
      {
        if (!this.ClientRectangle.Contains(this.PointToClient(Control.MousePosition)))
          this._Owner.DismissDropDown(true);
        base.OnMouseDown(e);
      }

      protected override void OnMouseUp(MouseEventArgs e)
      {
        ComboBoxItem highlighted = this._Highlighted;
        if (e.Button == MouseButtons.Left && highlighted != null)
        {
          this._Owner.DismissDropDown(false);
          this._Owner.SelectedItem = highlighted;
        }
        base.OnMouseUp(e);
      }

      internal void HandleMouseWheel(MouseEventArgs e) => this.ScrollBy((int) Math.Round((double) (-e.Delta * SystemInformation.MouseWheelScrollLines * this._Owner.ItemHeight) / 120.0));

      public void ScrollBy(int delta)
      {
        this.InternalScrollBy(delta);
        Point client = this.PointToClient(Control.MousePosition);
        this.SetHighlighted(this.ItemFromPoint(client.X, client.Y), false);
      }

      private void InternalScrollBy(int delta) => this.InternalScrollTo(delta - this.AutoScrollPosition.Y);

      public void ScrollTo(int position)
      {
        this.InternalScrollTo(position);
        Point client = this.PointToClient(Control.MousePosition);
        this.SetHighlighted(this.ItemFromPoint(client.X, client.Y), false);
      }

      private void InternalScrollTo(int position) => this.AutoScrollPosition = new Point(0, (int) (Math.Round((double) position / (double) this._Owner.ItemHeight) * (double) this._Owner.ItemHeight));

      protected override void OnPaintBackground(PaintEventArgs e)
      {
      }

      protected override void OnPaint(PaintEventArgs e)
      {
        int itemHeight = this._Owner.ItemHeight;
        Rectangle rect = new Rectangle(0, 0, this.ClientSize.Width, itemHeight);
        Rectangle layoutRectangle = rect;
        layoutRectangle.Inflate(-2, -2);
        rect.Offset(this.AutoScrollPosition);
        layoutRectangle.Offset(this.AutoScrollPosition);
        using (StringFormat format = new StringFormat(StringFormat.GenericTypographic))
        {
          format.Alignment = StringAlignment.Near;
          format.LineAlignment = StringAlignment.Center;
          format.Trimming = StringTrimming.EllipsisCharacter;
          int num = this.IndexOf(this._Highlighted);
          for (int index = 0; index < this._Items.Count; ++index)
          {
            if (rect.IntersectsWith(e.ClipRectangle))
            {
              ComboBoxItem key = (ComboBoxItem) this._Items[index];
              if ((double) e.Graphics.MeasureString(key.Text, this._Owner.Font).Width >= (double) (layoutRectangle.Width - 1))
                this._LongItems[(object) key] = (object) null;
              else
                this._LongItems.Remove((object) key);
              if (index == num)
              {
                e.Graphics.FillRectangle(SystemBrushes.Highlight, rect);
                e.Graphics.DrawString(key.Text, this._Owner.Font, SystemBrushes.HighlightText, (RectangleF) layoutRectangle, format);
              }
              else
              {
                e.Graphics.FillRectangle(SystemBrushes.Window, rect);
                e.Graphics.DrawString(key.Text, this._Owner.Font, SystemBrushes.WindowText, (RectangleF) layoutRectangle, format);
              }
            }
            rect.Offset(0, itemHeight);
            layoutRectangle.Offset(0, itemHeight);
          }
        }
      }

      public int IndexOf(ComboBoxItem item)
      {
        int num = this._Items.IndexOf((object) item);
        return num >= 0 || item == null ? num : this._Items.IndexOf((object) this._Owner.Items[item.Text]);
      }

      public Rectangle ItemRectangle(ComboBoxItem item)
      {
        int num = this.IndexOf(item);
        return num < 0 ? Rectangle.Empty : new Rectangle(0, this.AutoScrollPosition.Y + num * this._Owner.ItemHeight, this.ClientSize.Width, this._Owner.ItemHeight);
      }

      public ComboBoxItem ItemFromPoint(int x, int y)
      {
        if (x < 0 || x > this.ClientSize.Width)
          return (ComboBoxItem) null;
        int index = (y - this.AutoScrollPosition.Y) / this._Owner.ItemHeight;
        return index < 0 || index >= this._Items.Count ? (ComboBoxItem) null : (ComboBoxItem) this._Items[index];
      }

      public void InvalidateItem(ComboBoxItem item)
      {
        if (!this.IsHandleCreated || item == null)
          return;
        this.Invalidate(this.ItemRectangle(item));
      }

      protected override void WndProc(ref Message m)
      {
        if (m.Msg != 277)
        {
          base.WndProc(ref m);
        }
        else
        {
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              this.InternalScrollBy(-this._Owner.ItemHeight);
              break;
            case 1:
              this.InternalScrollBy(this._Owner.ItemHeight);
              break;
            case 2:
              this.InternalScrollBy(-this._Owner.ItemHeight * (this._Owner.DropDownCount - 1));
              break;
            case 3:
              this.InternalScrollBy(this._Owner.ItemHeight * (this._Owner.DropDownCount - 1));
              break;
            case 5:
              NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
              lpsi.fMask = 16U;
              NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
              this.InternalScrollTo(lpsi.nTrackPos);
              break;
          }
          m.Result = IntPtr.Zero;
        }
      }

      private void OnGetTooltip(object sender, ToolTipEventArgs e)
      {
        ComboBoxItem highlighted = this._Highlighted;
        if (highlighted == null || !this._LongItems.ContainsKey((object) highlighted))
        {
          e.ToolTip = "";
        }
        else
        {
          e.ToolTip = highlighted.Text;
          e.Bounds = this.ItemRectangle(highlighted);
          e.Location = e.Bounds.Location;
          e.ShowAtCursor = false;
        }
      }

      private void OnScrollTimer(object sender, EventArgs e)
      {
        if (!this.IsHandleCreated || Control.MouseButtons != MouseButtons.Left)
          return;
        Point mousePosition = Control.MousePosition;
        bool flag1 = Math.Abs(mousePosition.Y - this._LastMouse.Y) < 3;
        bool flag2 = this._ScrollContinue && flag1;
        bool flag3 = mousePosition.Y > this._LastMouse.Y;
        this._LastMouse = mousePosition;
        if (!flag2)
        {
          Point client = this.PointToClient(mousePosition);
          if (client.Y < 0)
          {
            flag2 = !flag3 && !flag1;
            this._ScrollDown = false;
          }
          else if (client.Y > this.Height)
          {
            flag2 = flag3 && !flag1;
            this._ScrollDown = true;
          }
        }
        this._ScrollContinue = flag2;
        if (!flag2)
          return;
        this.InternalScrollBy(this._ScrollDown ? this._Owner.ItemHeight : -this._Owner.ItemHeight);
      }
    }

    private class TextBoxState
    {
      private PowerComboBox _Owner;
      private string _Text;
      private int _SelectionStart;
      private int _SelectionLength;

      public TextBoxState(PowerComboBox owner)
      {
        this._Owner = owner;
        this.Clear();
      }

      public bool IsAssigned => this._Text != null && this._SelectionStart >= 0 && this._SelectionLength >= 0;

      public void Push()
      {
        if (this.IsAssigned)
          return;
        this._Text = this._Owner._TextBox.Text;
        this._SelectionStart = this._Owner._TextBox.SelectionStart;
        this._SelectionLength = this._Owner._TextBox.SelectionLength;
      }

      public void Pop()
      {
        if (!this.IsAssigned)
          return;
        this._Owner.BeginUpdateText();
        try
        {
          this._Owner._TextBox.Text = this._Text;
          this._Owner._TextBox.SelectionStart = this._SelectionStart;
          this._Owner._TextBox.SelectionLength = this._SelectionLength;
        }
        finally
        {
          this._Owner.EndUpdateText();
        }
        this.Clear();
      }

      public void Clear()
      {
        this._Text = (string) null;
        this._SelectionLength = -1;
        this._SelectionStart = -1;
      }

      public string Text => this._Text;

      public int SelectionStart => this._SelectionStart;

      public int SelectionLength => this._SelectionLength;
    }
  }
}
