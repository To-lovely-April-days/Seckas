
// Type: Sagian.Controls.Grid.GenericDropDownRenderer




using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public abstract class GenericDropDownRenderer : CellControlRenderer
  {
    private Control _EditControl;
    private CellButtonStyle _Style;
    private Control _PopupControl;
    protected static PopupContainer Popup;
    protected static Cell HotCell = (Cell) null;
    protected static Cell PressedCell = (Cell) null;
    protected static Cell PoppedCell = (Cell) null;
    protected static bool PopupVisibleAtMouseDown = false;
    protected static int PopupRefCount = 0;
    private int _DropDownButtonWidth = 24;
    protected ThemedComboBoxRenderer ThemedRenderer;

    public GenericDropDownRenderer(
      Control editInPlaceControl,
      Control popupControl,
      CellButtonStyle style)
    {
      this._EditControl = editInPlaceControl;
      this._PopupControl = popupControl;
      this._Style = style;
    }

    public Control EditControl
    {
      get => this._EditControl;
      set => this._EditControl = value;
    }

    public CellButtonStyle Style => this._Style;

    public Control PopupControl
    {
      get => this._PopupControl;
      set => this._PopupControl = value;
    }

    public bool CanEditInPlace => this._EditControl != null;

    public int DropDownButtonWidth
    {
      get => this._DropDownButtonWidth;
      set
      {
        if (this._DropDownButtonWidth == value)
          return;
        this._DropDownButtonWidth = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public static bool PopupIsShowing => GenericDropDownRenderer.Popup != null && GenericDropDownRenderer.Popup.Visible;

    protected void ShowPopup(Cell cell)
    {
      GenericDropDownRenderer.HidePopup();
      GenericDropDownRenderer.PoppedCell = cell;
      this.UpdatePopup(cell);
      Point offset = this.Owner.ActiveView.RelativeUpperLeftOfCell(cell);
      Size size = this.Owner.ActiveView.CellSize(cell);
      offset = new Point(offset.X, offset.Y + size.Height);
      this.UpdatePopup(cell);
      GenericDropDownRenderer.Popup.Show((Control) this.Owner.ActiveView.Window, offset, false, GenericDropDownRenderer.Popup.SufficientSpaceToDropDown((Control) this.Owner.ActiveView.Window, offset));
      GenericDropDownRenderer.Popup.ClientSize = this.PopupControl.Size;
      this.OnPopupShown(cell);
    }

    protected static void HidePopup()
    {
      GenericDropDownRenderer.PoppedCell = (Cell) null;
      if (GenericDropDownRenderer.Popup == null || !GenericDropDownRenderer.Popup.Visible)
        return;
      GenericDropDownRenderer.Popup.Hide(false);
    }

    protected virtual void UpdatePopup(Cell cell)
    {
      if (GenericDropDownRenderer.Popup == null)
        this.CreatePopup();
      GenericDropDownRenderer.Popup.Font = cell.Font;
      GenericDropDownRenderer.Popup.Controls.Clear();
      this.PopupControl.Dock = DockStyle.None;
      GenericDropDownRenderer.Popup.Controls.Add(this.PopupControl);
      GenericDropDownRenderer.Popup.ClientSize = this.PopupControl.Size;
      GenericDropDownRenderer.Popup.HideOnParentResized = true;
      GenericDropDownRenderer.Popup.HideOnParentMoved = true;
      GenericDropDownRenderer.Popup.HideOnParentMouseDown = true;
      GenericDropDownRenderer.Popup.HideOnFocusChanged = true;
      this.PopupControl.Dock = DockStyle.Fill;
      this.PopupControl.Font = cell.Font;
      this.PopupControl.Enabled = !cell.ReadOnly;
    }

    protected void CreatePopup() => GenericDropDownRenderer.Popup = new PopupContainer();

    protected virtual void OnPopupShown(Cell cell)
    {
    }

    protected bool PointIsOnButton(Cell cell, Point p)
    {
      if (!this.AllowDropDown(cell))
        return false;
      Size size = this.Owner.ActiveView.CellSize(cell);
      return p.X >= size.Width - this.DropDownButtonWidth && p.X <= size.Width && p.Y >= 0 && p.Y <= size.Height;
    }

    public override bool InterceptKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      if (GenericDropDownRenderer.PopupIsShowing)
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
      if (GenericDropDownRenderer.PopupIsShowing && cell == GenericDropDownRenderer.PoppedCell)
      {
        switch (keyCode)
        {
          case Keys.Return:
            GenericDropDownRenderer.HidePopup();
            break;
          case Keys.Escape:
            GenericDropDownRenderer.HidePopup();
            break;
        }
      }
      switch (keyCode)
      {
        case Keys.Space:
          if (!GenericDropDownRenderer.PopupIsShowing && this.AllowDropDown(cell))
          {
            this.ShowPopup(cell);
            break;
          }
          GenericDropDownRenderer.HidePopup();
          break;
        case Keys.Up:
        case Keys.Down:
          if (GridInputHandler.AltKeyPressed(modifierKeys))
          {
            if (!GenericDropDownRenderer.PopupIsShowing && this.AllowDropDown(cell))
            {
              this.ShowPopup(cell);
              return;
            }
            GenericDropDownRenderer.HidePopup();
            return;
          }
          break;
        case Keys.F4:
          if (!GridInputHandler.AltKeyPressed(modifierKeys))
          {
            if (!GenericDropDownRenderer.PopupIsShowing && this.AllowDropDown(cell))
            {
              this.ShowPopup(cell);
              return;
            }
            GenericDropDownRenderer.HidePopup();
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
      GenericDropDownRenderer.PopupVisibleAtMouseDown = GenericDropDownRenderer.PopupIsShowing;
      base.OnCellMouseDown(cell, p, button, modifierKeys);
      if (this.CanEditInPlace && !this.PointIsOnButton(cell, p) || !cell.Enabled || !cell.Clickable || button != MouseButtons.Left || !this.AllowDropDown(cell))
        return false;
      this.Owner.InvalidateCell(cell);
      GenericDropDownRenderer.PressedCell = cell;
      return true;
    }

    public override void OnCellMouseUp(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
      base.OnCellMouseUp(cell, p, button, modifierKeys);
      this.Owner.InvalidateCell(cell);
      if (GenericDropDownRenderer.PressedCell == cell && button == MouseButtons.Left)
      {
        if (!GenericDropDownRenderer.PopupIsShowing && !GenericDropDownRenderer.PopupVisibleAtMouseDown || GenericDropDownRenderer.PoppedCell != cell)
          this.ShowPopup(cell);
        else
          GenericDropDownRenderer.HidePopup();
      }
      GenericDropDownRenderer.PressedCell = (Cell) null;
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
        if (GenericDropDownRenderer.HotCell != cell)
          this.Owner.InvalidateCell(cell);
        GenericDropDownRenderer.HotCell = cell;
      }
      else
      {
        if (GenericDropDownRenderer.HotCell != (Cell) null)
          this.Owner.InvalidateCell(GenericDropDownRenderer.HotCell);
        GenericDropDownRenderer.HotCell = (Cell) null;
      }
    }

    public override void OnCellMouseLeave(Cell cell)
    {
      base.OnCellMouseLeave(cell);
      GenericDropDownRenderer.HotCell = (Cell) null;
      this.Owner.InvalidateCell(cell);
    }

    public override void OnCellLostFocus(Cell cell)
    {
      base.OnCellLostFocus(cell);
      if (GenericDropDownRenderer.Popup == null)
        return;
      GenericDropDownRenderer.Popup.Hide(true);
    }

    public override bool AllowInPlaceEdit(Cell cell) => this.CanEditInPlace;

    protected override Control CreateControl() => this._EditControl;

    protected override void OnAssignedOwner()
    {
      base.OnAssignedOwner();
      if (ThemedControlRenderer.OperatingSystemSupportsThemes)
        this.ThemedRenderer = new ThemedComboBoxRenderer((Control) this.Owner);
      this.Owner.PrimaryWindowScrolled += new EventHandler(this.Owner_PrimaryWindowScrolled);
      if (GenericDropDownRenderer.Popup == null)
      {
        this.CreatePopup();
        GenericDropDownRenderer.Popup.HideFromMouseClick += new HidePopupEventHandler(this.Popup_HideFromMouseClick);
        GenericDropDownRenderer.Popup.VisibleChanged += new EventHandler(this.Popup_VisibleChanged);
      }
      ++GenericDropDownRenderer.PopupRefCount;
    }

    public override int GetOptimalCellWidth(Cell cell) => this.AllowDropDown(cell) ? base.GetOptimalCellWidth(cell) + this.DropDownButtonWidth : base.GetOptimalCellWidth(cell);

    public override Rectangle GetCellEditArea(Cell cell, Size size) => this.AllowDropDown(cell) ? new Rectangle(0, 0, size.Width - this.DropDownButtonWidth, size.Height) : base.GetCellEditArea(cell, size);

    protected override void UpdateControlMargins(Cell cell, Point cellLocation, Size cellSize)
    {
      base.UpdateControlMargins(cell, cellLocation, cellSize);
      if (!this.AllowDropDown(cell))
        return;
      this.RightControlMargin = this.DropDownButtonWidth;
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
      return !this.AllowDropDown(cell) || cell.HorizontalAlignment == CellHorizontalAlignment.Right ? weakSideMargin : new Size(weakSideMargin.Width + this.DropDownButtonWidth, weakSideMargin.Height);
    }

    public override Size GetTextMargin(Cell cell)
    {
      Size textMargin = base.GetTextMargin(cell);
      return !this.AllowDropDown(cell) || cell.HorizontalAlignment != CellHorizontalAlignment.Right ? textMargin : new Size(textMargin.Width + this.DropDownButtonWidth, textMargin.Height);
    }

    public virtual bool AllowDropDown(Cell cell) => true;

    public override void RenderCellExtras(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      base.RenderCellExtras(view, cell, graphics, destination, hasFocus);
      Rectangle rectangle = new Rectangle(destination.X + destination.Width - this.DropDownButtonWidth, destination.Y, this.DropDownButtonWidth, destination.Height);
      if (!this.AllowDropDown(cell))
        return;
      if (this.ThemedRenderer != null && this.Style == CellButtonStyle.System && this.ThemedRenderer.ThemeIsOpen)
      {
        ThemedComboBoxRenderer.DropDownState dropDownState = ThemedComboBoxRenderer.DropDownState.Normal;
        if (!cell.Enabled || !cell.Clickable)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Disabled;
        else if (GenericDropDownRenderer.PressedCell == cell)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Pressed;
        else if (GenericDropDownRenderer.HotCell == cell)
          dropDownState = ThemedComboBoxRenderer.DropDownState.Hot;
        this.ThemedRenderer.DrawDropDownButton(graphics, dropDownState, rectangle);
      }
      else
      {
        ButtonState state = ButtonState.Normal;
        if (!cell.Enabled || !cell.Clickable)
          state = ButtonState.Inactive;
        if (GenericDropDownRenderer.PressedCell == cell)
          state = ButtonState.Pushed;
        if (this.Style == CellButtonStyle.Flat && GenericDropDownRenderer.HotCell != cell)
          ControlPaint.DrawComboButton(graphics, rectangle, ButtonState.Flat | state);
        else
          ControlPaint.DrawComboButton(graphics, rectangle, state);
      }
    }

    public override bool ChildControlHasFocus() => base.ChildControlHasFocus() || this.EditingCell != (Cell) null && this.PopupControl.ContainsFocus;

    private void Owner_PrimaryWindowScrolled(object sender, EventArgs e) => GenericDropDownRenderer.HidePopup();

    private void Popup_HideFromMouseClick(object sender, HidePopupEventArgs e)
    {
      if (e.Control != this.Owner.ActiveView.Window || !(GenericDropDownRenderer.PoppedCell != (Cell) null))
        return;
      Point view = this.Owner.ActiveView.RelativizePointToView(this.Owner.ActiveView.Window.RelativizePointToParent(e.Point));
      if (!this.Owner.ActiveView.RelativeCellBounds(GenericDropDownRenderer.PoppedCell).Contains(view))
        return;
      e.AllowHide = false;
    }

    private void Popup_VisibleChanged(object sender, EventArgs e)
    {
    }

    public override void Dispose()
    {
      base.Dispose();
      if (GenericDropDownRenderer.Popup != null)
        GenericDropDownRenderer.Popup.Controls.Clear();
      if (this.PopupControl != null)
      {
        this.PopupControl.Dispose();
        this.PopupControl = (Control) null;
      }
      if (this.EditControl != null)
      {
        this.EditControl.Dispose();
        this.EditControl = (Control) null;
      }
      if (this.ThemedRenderer != null)
      {
        this.ThemedRenderer.Dispose();
        this.ThemedRenderer = (ThemedComboBoxRenderer) null;
      }
      if (this.Owner == null)
        return;
      this.Owner.PrimaryWindowScrolled -= new EventHandler(this.Owner_PrimaryWindowScrolled);
      --GenericDropDownRenderer.PopupRefCount;
      if (GenericDropDownRenderer.PopupRefCount != 0)
        return;
      GenericDropDownRenderer.Popup.Dispose();
      GenericDropDownRenderer.Popup = (PopupContainer) null;
    }
  }
}
