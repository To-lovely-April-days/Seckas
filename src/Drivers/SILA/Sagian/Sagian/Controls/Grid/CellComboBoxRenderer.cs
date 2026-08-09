
// Type: Sagian.Controls.Grid.CellComboBoxRenderer




using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellComboBoxRenderer : CellTextBoxRenderer
  {
    public const int DropDownButtonWidth = 24;
    private bool CanEditInPlace;
    private bool AutoComplete;
    private CellButtonStyle Style;
    private ThemedComboBoxRenderer ThemedRenderer;
    private CellChoiceList _ChoiceList;
    private bool _CanDeleteText = false;
    private static PopupComboBox _Popup;
    private static int PopupRefCount = 0;
    private static string LastRecordedText = "";
    private static Cell HotCell = (Cell) null;
    private static Cell PressedCell = (Cell) null;
    private static Cell PoppedCell = (Cell) null;
    private static CellComboBoxData ActiveData = (CellComboBoxData) null;
    private static bool PopupVisibleAtMouseDown = false;

    public CellChoiceList ChocieList => this._ChoiceList;

    public bool CanDeleteText
    {
      get => this._CanDeleteText;
      set => this._CanDeleteText = value;
    }

    public CellComboBoxRenderer(
      CellChoiceList choiceList,
      bool allowEditInPlace,
      bool autoComplete,
      CellButtonStyle style,
      bool canDelete)
    {
      this._ChoiceList = choiceList;
      this._CanDeleteText = canDelete;
      this.AutoComplete = autoComplete;
      this.CanEditInPlace = allowEditInPlace;
      this.Style = style;
    }

    public CellComboBoxRenderer(
      CellChoiceList choiceList,
      bool allowEditInPlace,
      bool autoComplete,
      CellButtonStyle style)
      : this(choiceList, allowEditInPlace, autoComplete, style, false)
    {
    }

    protected static PopupComboBox Popup
    {
      get
      {
        if (CellComboBoxRenderer._Popup == null)
          CellComboBoxRenderer._Popup = new PopupComboBox();
        return CellComboBoxRenderer._Popup;
      }
    }

    public static CellComboBoxRenderer Default => new CellComboBoxRenderer(new CellChoiceList(), true, true, CellButtonStyle.Normal);

    public static CellComboBoxRenderer NormalDropDownList => new CellComboBoxRenderer(new CellChoiceList(), false, true, CellButtonStyle.Normal);

    public static CellComboBoxRenderer NormalCombo => new CellComboBoxRenderer(new CellChoiceList(), true, true, CellButtonStyle.Normal);

    public static CellComboBoxRenderer SystemDropDownList => new CellComboBoxRenderer(new CellChoiceList(), false, true, CellButtonStyle.System);

    public static CellComboBoxRenderer SystemCombo => new CellComboBoxRenderer(new CellChoiceList(), true, true, CellButtonStyle.System);

    protected override void OnAssignedOwner()
    {
      base.OnAssignedOwner();
      if (ThemedControlRenderer.OperatingSystemSupportsThemes)
        this.ThemedRenderer = new ThemedComboBoxRenderer((Control) this.Owner);
      CellComboBoxRenderer.Popup.ItemClick += new EventHandler(this.HandlePopupItemClick);
      CellComboBoxRenderer.Popup.VisibleChanged += new EventHandler(this.HandlePopupVisibleChanged);
      CellComboBoxRenderer.Popup.SelectedIndexChanged += new EventHandler(this.HandlePopupSelectedIndexChanged);
      this.Owner.PrimaryWindowScrolled += new EventHandler(this.Owner_PrimaryWindowScrolled);
      ++CellComboBoxRenderer.PopupRefCount;
    }

    public override CellRendererData CreateCellData(Cell cell) => (CellRendererData) new CellComboBoxData(cell)
    {
      Items = this.ChocieList
    };

    protected override void HookEvents(Control control)
    {
      base.HookEvents(control);
      control.KeyUp += new KeyEventHandler(this.TextBoxKeyUp);
      control.KeyDown += new KeyEventHandler(this.TextBoxKeyDown);
    }

    protected override void UnhookEvents(Control control)
    {
      base.UnhookEvents(control);
      control.KeyUp -= new KeyEventHandler(this.TextBoxKeyUp);
      control.KeyDown -= new KeyEventHandler(this.TextBoxKeyDown);
    }

    public override bool ChildControlHasFocus() => base.ChildControlHasFocus() || this.EditingCell != (Cell) null && CellComboBoxRenderer.Popup.ContainsFocus;

    public override void PasteText(Cell cell, string text)
    {
      if (this.CanEditInPlace)
      {
        cell.Text = text;
      }
      else
      {
        if (!(cell.RendererData is CellComboBoxData rendererData) || !rendererData.Items.Contains(text))
          return;
        rendererData.SelectedIndex = rendererData.Items.IndexOf(text);
      }
    }

    public static bool PopupIsShowing => CellComboBoxRenderer.Popup.Visible;

    protected void ShowPopup(Cell cell)
    {
      CellComboBoxRenderer.HidePopup();
      CellComboBoxRenderer.PoppedCell = cell;
      Point offset = this.Owner.ActiveView.RelativeUpperLeftOfCell(cell);
      Size size = this.Owner.ActiveView.CellSize(cell);
      offset = new Point(offset.X, offset.Y + size.Height);
      CellComboBoxRenderer.ActiveData = (CellComboBoxData) this.GetOrCreateCellData(cell);
      CellComboBoxRenderer.Popup.Font = cell.Font;
      CellComboBoxRenderer.Popup.Items.Clear();
      foreach (object obj in (StringCollection) CellComboBoxRenderer.ActiveData.Items)
        CellComboBoxRenderer.Popup.Items.Add(obj);
      CellComboBoxRenderer.Popup.ShowTextBoxArea = false;
      CellComboBoxRenderer.Popup.ItemHeight = cell.Font.Height;
      CellComboBoxRenderer.Popup.Height = Math.Max(Math.Min(CellComboBoxRenderer.Popup.CalculateDesiredHeight(), 200), CellComboBoxRenderer.Popup.ItemHeight);
      CellComboBoxRenderer.Popup.Width = size.Width;
      CellComboBoxRenderer.Popup.HideOnItemClick = true;
      CellComboBoxRenderer.Popup.HideOnParentMoved = true;
      CellComboBoxRenderer.Popup.HideOnParentResized = true;
      CellComboBoxRenderer.Popup.HideOnFocusChanged = true;
      CellComboBoxRenderer.Popup.HideOnParentMouseDown = true;
      CellComboBoxRenderer.Popup.HoverSelect = true;
      CellComboBoxRenderer.Popup.SelectedIndex = CellComboBoxRenderer.ActiveData.SelectedIndex;
      CellComboBoxRenderer.Popup.ReadOnly = cell.ReadOnly;
      CellComboBoxRenderer.Popup.Show((Control) this.Owner.ActiveView.Window, offset, false, CellComboBoxRenderer.Popup.SufficientSpaceToDropDown((Control) this.Owner.ActiveView.Window, offset));
      if (CellComboBoxRenderer.ActiveData == null)
        return;
      CellComboBoxRenderer.ActiveData.Changed += new EventHandler(this.HandleActiveDataChanged);
    }

    protected static void HidePopup()
    {
      CellComboBoxRenderer.PoppedCell = (Cell) null;
      if (CellComboBoxRenderer._Popup == null || !CellComboBoxRenderer._Popup.Visible)
        return;
      CellComboBoxRenderer.Popup.Hide(false);
    }

    private void HandleActiveDataChanged(object sender, EventArgs e)
    {
      if (CellComboBoxRenderer.ActiveData == null)
        return;
      if (CellComboBoxRenderer.Popup.SelectedIndex != CellComboBoxRenderer.ActiveData.SelectedIndex)
        CellComboBoxRenderer.Popup.SelectedIndex = CellComboBoxRenderer.ActiveData.SelectedIndex;
      if (CellComboBoxRenderer.Popup.SelectedIndex < 0 || this.TextBox == null || this.TextBox.IsDisposed || !this.TextBox.Visible || this.TextBox.ReadOnly)
        return;
      this.TextBox.Text = CellComboBoxRenderer.ActiveData.SelectedValue;
      this.TextBox.SelectionStart = this.TextBox.Text.Length;
    }

    private void HandlePopupItemClick(object sender, EventArgs e)
    {
      if (CellComboBoxRenderer.ActiveData == null || CellComboBoxRenderer.ActiveData.Cell.ReadOnly)
        return;
      CellComboBoxRenderer.ActiveData.SelectedIndex = CellComboBoxRenderer.Popup.SelectedIndex;
    }

    private void HandlePopupVisibleChanged(object sender, EventArgs e)
    {
      if (CellComboBoxRenderer.Popup.Visible || CellComboBoxRenderer.ActiveData == null)
        return;
      CellComboBoxRenderer.ActiveData.Changed -= new EventHandler(this.HandleActiveDataChanged);
      CellComboBoxRenderer.ActiveData = (CellComboBoxData) null;
    }

    protected override void OnControlTextChanged(string newText)
    {
      base.OnControlTextChanged(newText);
      if (CellComboBoxRenderer.ActiveData == null || CellComboBoxRenderer.ActiveData.Cell.ReadOnly)
        return;
      CellComboBoxRenderer.ActiveData.SelectedValue = newText;
    }

    private void HandlePopupSelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void Owner_PrimaryWindowScrolled(object sender, EventArgs e) => CellComboBoxRenderer.HidePopup();

    private static string ObjectToString(object obj) => obj.ToString();

    private void PerformAutoComplete(Keys key)
    {
      switch (key & Keys.KeyCode)
      {
        case Keys.Back:
          break;
        case Keys.Tab:
          break;
        case Keys.ShiftKey:
          break;
        case Keys.ControlKey:
          break;
        case Keys.Capital:
          break;
        case Keys.Left:
          break;
        case Keys.Up:
          break;
        case Keys.Right:
          break;
        case Keys.Down:
          break;
        case Keys.Delete:
          break;
        case Keys.Alt:
          break;
        default:
          CellComboBoxData cellData = (CellComboBoxData) this.GetOrCreateCellData(this.EditingCell);
          string text = this.TextBox.Text;
          int stringStartingWith = ComboAutoCompleter.FindStringStartingWith((IList) cellData.Items, new ComboAutoCompleter.ObjectToStringFunction(CellComboBoxRenderer.ObjectToString), text, cellData.Items.CaseSensitive, false);
          if (stringStartingWith == -1)
            break;
          string str1 = cellData.Items[stringStartingWith];
          string str2 = str1.Substring(text.Length);
          if (!(this.TextBox.Text != str1))
            break;
          this.TextBox.Text = str1;
          this.TextBox.SelectionStart = text.Length;
          this.TextBox.SelectionLength = str2.Length;
          break;
      }
    }

    protected override void UpdateControlProperties(Control ctrl, Cell cell)
    {
      base.UpdateControlProperties(ctrl, cell);
      ((RichTextBox) ctrl).ScrollBars = RichTextBoxScrollBars.None;
    }

    public override void OnBeginInPlaceEdit(Cell cell, string initialText, IEditInPlaceInfo info)
    {
      CellComboBoxRenderer.LastRecordedText = initialText;
      base.OnBeginInPlaceEdit(cell, initialText, info);
    }

    protected bool PointIsOnButton(Cell cell, Point p)
    {
      if (!this.AllowDropDown(cell))
        return false;
      Size size = this.Owner.ActiveView.CellSize(cell);
      return p.X >= size.Width - 24 && p.X <= size.Width && p.Y >= 0 && p.Y <= size.Height;
    }

    public override bool InterceptKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      if (CellComboBoxRenderer.PopupIsShowing)
      {
        switch (keyCode)
        {
          case Keys.Space:
          case Keys.F4:
            return true;
          case Keys.Up:
          case Keys.Down:
            return !cell.ReadOnly;
        }
      }
      else
      {
        switch (keyCode)
        {
          case Keys.Up:
          case Keys.Down:
            if (GridInputHandler.AltKeyPressed(modifierKeys))
              return true;
            break;
        }
      }
      return base.InterceptKeyDown(cell, keyCode, modifierKeys);
    }

    public override void OnCellKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      if (CellComboBoxRenderer.PopupIsShowing && cell == CellComboBoxRenderer.PoppedCell)
      {
        CellComboBoxData cellData = (CellComboBoxData) this.GetOrCreateCellData(cell);
        switch (keyCode)
        {
          case Keys.Return:
            if (!cell.ReadOnly)
              cellData.SelectedIndex = CellComboBoxRenderer.Popup.SelectedIndex;
            CellComboBoxRenderer.HidePopup();
            break;
          case Keys.Escape:
            CellComboBoxRenderer.HidePopup();
            break;
          case Keys.Up:
            if (!GridInputHandler.AltKeyPressed(modifierKeys) && !cell.ReadOnly)
            {
              CellComboBoxRenderer.Popup.SelectedIndex = Math.Max(CellComboBoxRenderer.Popup.SelectedIndex - 1, 0);
              if (cell != this.EditingCell)
              {
                cellData.SelectedIndex = CellComboBoxRenderer.Popup.SelectedIndex;
                break;
              }
              this.TextBox.Text = CellComboBoxRenderer.Popup.Text;
              break;
            }
            break;
          case Keys.Down:
            if (!GridInputHandler.AltKeyPressed(modifierKeys) && !cell.ReadOnly)
            {
              CellComboBoxRenderer.Popup.SelectedIndex = Math.Min(CellComboBoxRenderer.Popup.SelectedIndex + 1, cellData.Items.Count - 1);
              if (cell != this.EditingCell)
              {
                cellData.SelectedIndex = CellComboBoxRenderer.Popup.SelectedIndex;
                break;
              }
              this.TextBox.Text = CellComboBoxRenderer.Popup.Text;
              break;
            }
            break;
        }
      }
      switch (keyCode)
      {
        case Keys.Space:
          if (!CellComboBoxRenderer.PopupIsShowing && this.AllowDropDown(cell))
          {
            this.ShowPopup(cell);
            break;
          }
          CellComboBoxRenderer.HidePopup();
          break;
        case Keys.Up:
        case Keys.Down:
          if (GridInputHandler.AltKeyPressed(modifierKeys))
          {
            if (!CellComboBoxRenderer.PopupIsShowing && this.AllowDropDown(cell))
            {
              this.ShowPopup(cell);
              return;
            }
            CellComboBoxRenderer.HidePopup();
            return;
          }
          break;
        case Keys.Delete:
          if (this.CanDelete(cell))
          {
            cell.Text = "";
            break;
          }
          break;
        case Keys.F4:
          if (!GridInputHandler.AltKeyPressed(modifierKeys))
          {
            if (!CellComboBoxRenderer.PopupIsShowing && this.AllowDropDown(cell))
            {
              this.ShowPopup(cell);
              return;
            }
            CellComboBoxRenderer.HidePopup();
            return;
          }
          break;
      }
      base.OnCellKeyDown(cell, keyCode, modifierKeys);
    }

    public override bool OnCellMouseDown(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
      CellComboBoxRenderer.PopupVisibleAtMouseDown = CellComboBoxRenderer.PopupIsShowing;
      base.OnCellMouseDown(cell, p, button, modifierKeys);
      if (this.CanEditInPlace && !this.PointIsOnButton(cell, p) || !cell.Enabled || !cell.Clickable || button != MouseButtons.Left || !this.AllowDropDown(cell))
        return false;
      this.Owner.InvalidateCell(cell);
      CellComboBoxRenderer.PressedCell = cell;
      return true;
    }

    public override void OnCellMouseUp(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
      base.OnCellMouseUp(cell, p, button, modifierKeys);
      this.Owner.InvalidateCell(cell);
      if (CellComboBoxRenderer.PressedCell == cell && button == MouseButtons.Left)
      {
        if (!CellComboBoxRenderer.PopupIsShowing && !CellComboBoxRenderer.PopupVisibleAtMouseDown || CellComboBoxRenderer.PoppedCell != cell)
          this.ShowPopup(cell);
        else
          CellComboBoxRenderer.HidePopup();
      }
      CellComboBoxRenderer.PressedCell = (Cell) null;
    }

    public override void OnCellMouseMove(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys,
      bool capturedFocus)
    {
      base.OnCellMouseMove(cell, p, button, modifierKeys, capturedFocus);
      if ((!this.CanEditInPlace || this.PointIsOnButton(cell, p)) && cell.Enabled && cell.Clickable && button == MouseButtons.None)
      {
        if (CellComboBoxRenderer.HotCell != cell)
          this.Owner.InvalidateCell(cell);
        CellComboBoxRenderer.HotCell = cell;
      }
      else
      {
        if (CellComboBoxRenderer.HotCell != (Cell) null)
          this.Owner.InvalidateCell(CellComboBoxRenderer.HotCell);
        CellComboBoxRenderer.HotCell = (Cell) null;
      }
    }

    public override void OnCellMouseLeave(Cell cell)
    {
      base.OnCellMouseLeave(cell);
      CellComboBoxRenderer.HotCell = (Cell) null;
      this.Owner.InvalidateCell(cell);
    }

    public override void OnCellLostFocus(Cell cell)
    {
      base.OnCellLostFocus(cell);
      CellComboBoxRenderer.Popup.Hide(true);
    }

    private void TextBoxKeyUp(object sender, KeyEventArgs e)
    {
      if (CellComboBoxRenderer.LastRecordedText != this.TextBox.Text)
        this.PerformAutoComplete(e.KeyCode);
      e.Handled = true;
    }

    private void TextBoxKeyDown(object sender, KeyEventArgs e) => CellComboBoxRenderer.LastRecordedText = this.TextBox.Text;

    public override bool AllowInPlaceEdit(Cell cell) => this.CanEditInPlace && cell.Enabled;

    public override bool CanDelete(Cell cell) => (this.CanEditInPlace || this.CanDeleteText) && base.CanDelete(cell);

    public override bool CanPaste(Cell cell) => base.CanPaste(cell);

    public override Rectangle GetCellEditArea(Cell cell, Size size) => this.AllowDropDown(cell) ? new Rectangle(0, 0, size.Width - 24, size.Height) : base.GetCellEditArea(cell, size);

    public virtual bool AllowDropDown(Cell cell) => !cell.ReadOnly;

    public override int GetOptimalCellWidth(Cell cell) => this.AllowDropDown(cell) ? base.GetOptimalCellWidth(cell) + 24 : base.GetOptimalCellWidth(cell);

    protected override void UpdateControlMargins(Cell cell, Point cellLocation, Size cellSize)
    {
      base.UpdateControlMargins(cell, cellLocation, cellSize);
      if (!this.AllowDropDown(cell))
        return;
      this.RightControlMargin = 24;
    }

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }

    public override Size GetWeakSideMargin(Cell cell)
    {
      Size weakSideMargin = base.GetWeakSideMargin(cell);
      return !this.AllowDropDown(cell) || cell.HorizontalAlignment == CellHorizontalAlignment.Right ? weakSideMargin : new Size(weakSideMargin.Width + 24, weakSideMargin.Height);
    }

    public override Size GetTextMargin(Cell cell)
    {
      Size textMargin = base.GetTextMargin(cell);
      return !this.AllowDropDown(cell) || cell.HorizontalAlignment != CellHorizontalAlignment.Right ? textMargin : new Size(textMargin.Width + 24, textMargin.Height);
    }

    public override void RenderCellExtras(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      base.RenderCellExtras(view, cell, graphics, destination, hasFocus);
      Rectangle rectangle = new Rectangle(destination.X + destination.Width - 24, destination.Y, 24, destination.Height);
      if (!this.AllowDropDown(cell))
        return;
      if (this.ThemedRenderer != null && this.Style == CellButtonStyle.System && this.ThemedRenderer.ThemeIsOpen)
      {
        ThemedComboBoxRenderer.DropDownState dropDownState = ThemedComboBoxRenderer.DropDownState.Normal;
        if (!cell.Enabled || !cell.Clickable)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Disabled;
        else if (CellComboBoxRenderer.PressedCell == cell)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Pressed;
        else if (CellComboBoxRenderer.HotCell == cell)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Hot;
        this.ThemedRenderer.DrawDropDownButton(graphics, dropDownState, rectangle);
      }
      else
      {
        ButtonState state = ButtonState.Normal;
        if (!cell.Enabled || !cell.Clickable)
          state = ButtonState.Inactive;
        if (CellComboBoxRenderer.PressedCell == cell)
          state = ButtonState.Pushed;
        if (this.Style == CellButtonStyle.Flat && CellComboBoxRenderer.HotCell != cell)
          ControlPaint.DrawComboButton(graphics, rectangle, ButtonState.Flat | state);
        else
          ControlPaint.DrawComboButton(graphics, rectangle, state);
      }
    }

    public override void Dispose()
    {
      base.Dispose();
      if (this.ThemedRenderer != null)
      {
        this.ThemedRenderer.Dispose();
        this.ThemedRenderer = (ThemedComboBoxRenderer) null;
      }
      if (this.Owner == null)
        return;
      CellComboBoxRenderer.Popup.ItemClick -= new EventHandler(this.HandlePopupItemClick);
      CellComboBoxRenderer.Popup.VisibleChanged -= new EventHandler(this.HandlePopupVisibleChanged);
      CellComboBoxRenderer.Popup.SelectedIndexChanged -= new EventHandler(this.HandlePopupSelectedIndexChanged);
      this.Owner.PrimaryWindowScrolled -= new EventHandler(this.Owner_PrimaryWindowScrolled);
      --CellComboBoxRenderer.PopupRefCount;
      if (CellComboBoxRenderer.PopupRefCount != 0)
        return;
      CellComboBoxRenderer._Popup.Dispose();
      CellComboBoxRenderer._Popup = (PopupComboBox) null;
    }
  }
}
