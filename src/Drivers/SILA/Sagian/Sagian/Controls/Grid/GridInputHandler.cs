
// Type: Sagian.Controls.Grid.GridInputHandler




using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  public class GridInputHandler
  {
    private GridBase _Owner;
    private bool _NotifySelectionWhenKeyPressed = false;
    private bool _SeamlessArrowKeyIntegration = true;
    private GridMovement[] _EnterKeyBehavior = new GridMovement[2]
    {
      GridMovement.Down,
      GridMovement.Home
    };
    private bool _EnterKeySmartBehavior = true;
    private int _FirstColumnTabbedFrom = -1;
    private GridMovement _TabKeyBehavior = GridMovement.Right;
    private GridMovement _ShiftTabBehavior = GridMovement.Left;
    private TabToNextControl _TabToNextControl = TabToNextControl.OnEdge;
    private EditCellFlags _EditCellFlags = EditCellFlags.Default;
    private MouseButtons _MouseButtonsThatChangeActiveCell = MouseButtons.Left;
    private DragSelectBehavior _DragSelectBehavior = DragSelectBehavior.MoveSelectionAnchor;
    private CellClickEditBehavior _CellClickEditBehavior = CellClickEditBehavior.ClickThrough;
    private ArrayList RegisteredRenderers = new ArrayList();
    private Point _MouseDownAt;
    private Cell _PreviousClickedCell = (Cell) null;
    private Cell _ClickedCell = (Cell) null;
    private Cell _CapturedMouse = (Cell) null;
    private Cell _HoveredCell = (Cell) null;
    private MouseButtons _LastMouseButtonPressed = MouseButtons.None;
    private bool _GotMouseDown = false;

    [Browsable(false)]
    public virtual GridBase Owner => this._Owner;

    [Browsable(false)]
    public virtual GridCore Core => this.Owner.Core;

    [Description("If true, then the CellRenderer.OnSelectionKeyDown method will be called for each cell in the Selection range when a key is pressed.")]
    [DefaultValue(false)]
    public bool NotifySelectionWhenKeyPressed
    {
      get => this._NotifySelectionWhenKeyPressed;
      set => this._NotifySelectionWhenKeyPressed = value;
    }

    [Description("If true, then the arrow keys will change the focus if the cursor is at the beginning or end of a cell's text during an edit-in-place operation.")]
    [DefaultValue(true)]
    public bool SeamlessArrowKeyIntegration
    {
      get => this._SeamlessArrowKeyIntegration;
      set => this._SeamlessArrowKeyIntegration = value;
    }

    [Description("Where does the focus move when the user presses the enter key?  This property is ignored if EnterKeySmartBehavior is true.")]
    public GridMovement[] EnterKeyBehavior
    {
      get => this._EnterKeyBehavior;
      set => this._EnterKeyBehavior = value;
    }

    protected bool ShouldSerializeEnterKeyBehavior() => this._EnterKeyBehavior.Length != 2 || this._EnterKeyBehavior[0] != GridMovement.Down || this._EnterKeyBehavior[1] != GridMovement.Home;

    [Description("Does the Enter key behave in an Excel-like manner?")]
    [DefaultValue(true)]
    public bool EnterKeySmartBehavior
    {
      get => this._EnterKeySmartBehavior;
      set => this._EnterKeySmartBehavior = value;
    }

    protected int FirstColumnTabbedFrom
    {
      get => this._FirstColumnTabbedFrom;
      set => this._FirstColumnTabbedFrom = value;
    }

    [DefaultValue(GridMovement.Right)]
    [Description("Where does the focus move when the user presses the tab key?")]
    public GridMovement TabKeyBehavior
    {
      get => this._TabKeyBehavior;
      set => this._TabKeyBehavior = value;
    }

    [DefaultValue(GridMovement.Left)]
    [Description("Where does the focus move when the user Shift+Tab?")]
    public GridMovement ShiftTabBehavior
    {
      get => this._ShiftTabBehavior;
      set => this._ShiftTabBehavior = value;
    }

    [Description("Determines when the Grid control will give up focus if the user presses the Tab key.")]
    [DefaultValue(TabToNextControl.OnEdge)]
    public TabToNextControl TabToNextControl
    {
      get => this._TabToNextControl;
      set => this._TabToNextControl = value;
    }

    [Description("Determines what input actions will lead to an edit-in-place operation.")]
    [DefaultValue(EditCellFlags.Default)]
    public EditCellFlags EditCellFlags
    {
      get => this._EditCellFlags;
      set => this._EditCellFlags = value;
    }

    [DefaultValue(MouseButtons.Left)]
    [Description("Specifies which button clicks will cause the active cell (focus) to change.")]
    public MouseButtons MouseButtonsThatChangeActiveCell
    {
      get => this._MouseButtonsThatChangeActiveCell;
      set => this._MouseButtonsThatChangeActiveCell = value;
    }

    [Description("Determines what happens when the user clicks on a cell (non-header) and drags.")]
    [DefaultValue(DragSelectBehavior.MoveSelectionAnchor)]
    public DragSelectBehavior DragSelectBehavior
    {
      get => this._DragSelectBehavior;
      set => this._DragSelectBehavior = value;
    }

    [DefaultValue(CellClickEditBehavior.ClickThrough)]
    [Description("Specifies what happens when the user begins an edit-in-place operation by single- or double-clicking on a cell, assuming both the cell and the grid allow such a thing.  The default is CellClickEditBehavior.ClickThrough.")]
    public CellClickEditBehavior CellClickEditBehavior
    {
      get => this._CellClickEditBehavior;
      set => this._CellClickEditBehavior = value;
    }

    public static bool ShiftKeyPressed(Keys modifierKeys) => (modifierKeys & Keys.Shift) != Keys.None;

    public static bool AltKeyPressed(Keys modifierKeys) => (modifierKeys & Keys.Alt) != Keys.None;

    public static bool ControlKeyPressed(Keys modifierKeys) => (modifierKeys & Keys.Control) != Keys.None;

    public static bool ControlOrAltPressed(Keys modifierKeys) => (modifierKeys & (Keys.Control | Keys.Alt)) != Keys.None;

    public virtual bool ShouldTabOutsideOfGrid(Keys modifierKeys)
    {
      if (this.Core.ActiveCell == (Cell) null)
        return true;
      return this.TabToNextControl == TabToNextControl.OnEdge ? (GridInputHandler.ShiftKeyPressed(modifierKeys) ? GridInputHandler.ControlOrAltPressed(modifierKeys) || this.Core.ActiveCellIsOnEdge(this.ShiftTabBehavior, FocusChangeReason.Keyboard) : GridInputHandler.ControlOrAltPressed(modifierKeys) || this.Core.ActiveCellIsOnEdge(this.TabKeyBehavior, FocusChangeReason.Keyboard)) : this.TabToNextControl == TabToNextControl.Always || this.TabToNextControl != TabToNextControl.Never;
    }

    public virtual bool IsInputKey(Keys key, Keys modifierKeys)
    {
      switch (key & Keys.KeyCode)
      {
        case Keys.Tab:
          return !this.ShouldTabOutsideOfGrid(modifierKeys);
        case Keys.Return:
          return !GridInputHandler.ControlOrAltPressed(modifierKeys);
        case Keys.Escape:
        case Keys.F2:
          return !GridInputHandler.ControlOrAltPressed(modifierKeys);
        case Keys.End:
        case Keys.Home:
        case Keys.Left:
        case Keys.Up:
        case Keys.Right:
        case Keys.Down:
        case Keys.Delete:
          return true;
        default:
          return false;
      }
    }

    protected void PerformMoveFromKeyboard(
      Keys modifierKeys,
      GridMovement withControlKey,
      GridMovement withoutControlKey)
    {
      GridMovement gridMovement1 = GridInputHandler.ControlKeyPressed(modifierKeys) ? withControlKey : withoutControlKey;
      if (this.DragSelectBehavior == DragSelectBehavior.MoveFocus || !GridInputHandler.ShiftKeyPressed(modifierKeys))
      {
        this.Owner.Core.MoveFocus(gridMovement1, GridInputHandler.ShiftKeyPressed(modifierKeys), FocusChangeReason.Keyboard);
      }
      else
      {
        if (!(this.Core.ActiveCell != (Cell) null))
          return;
        CellCoordinates gridMovement2 = this.Core.CalculateGridMovement(this.Core.CellSelectionAnchor.Coordinates, gridMovement1);
        if (!this.Core.CoordinatesAreValid(gridMovement2))
          return;
        this.Core.MoveSelectionAnchorTo(this.Core.GetCell(gridMovement2), true);
      }
    }

    protected void PerformMoveFromKeyboard(Keys modifierKeys, Cell cell, bool tryAlternateCells)
    {
      if (this.DragSelectBehavior == DragSelectBehavior.MoveFocus || !GridInputHandler.ShiftKeyPressed(modifierKeys))
      {
        this.Owner.Core.MoveFocusTo(cell, tryAlternateCells, GridInputHandler.ShiftKeyPressed(modifierKeys), FocusChangeReason.Keyboard);
      }
      else
      {
        if (!(this.Core.ActiveCell != (Cell) null))
          return;
        this.Core.MoveSelectionAnchorTo(cell, true);
      }
    }

    public virtual void HandleDownArrowKey(Keys modifierKeys) => this.PerformMoveFromKeyboard(modifierKeys, GridMovement.Bottom, GridMovement.Down);

    public virtual void HandleUpArrowKey(Keys modifierKeys) => this.PerformMoveFromKeyboard(modifierKeys, GridMovement.Top, GridMovement.Up);

    public virtual void HandleLeftArrowKey(Keys modifierKeys) => this.PerformMoveFromKeyboard(modifierKeys, GridMovement.Home, GridMovement.Left);

    public virtual void HandleRightArrowKey(Keys modifierKeys) => this.PerformMoveFromKeyboard(modifierKeys, GridMovement.End, GridMovement.Right);

    public virtual void HandleHomeKey(Keys modifierKeys)
    {
      if (GridInputHandler.ControlKeyPressed(modifierKeys))
        this.PerformMoveFromKeyboard(modifierKeys, this.Core.GetCell(0, 0), true);
      else
        this.PerformMoveFromKeyboard(modifierKeys, GridMovement.Home, GridMovement.Home);
    }

    public virtual void HandleEndKey(Keys modifierKeys)
    {
      if (GridInputHandler.ControlKeyPressed(modifierKeys))
        this.PerformMoveFromKeyboard(modifierKeys, this.Core.GetCell(this.Core.RowCount - 1, this.Core.ColumnCount - 1), true);
      else
        this.PerformMoveFromKeyboard(modifierKeys, GridMovement.End, GridMovement.End);
    }

    public virtual void HandleEscapeKey(Keys modifierKeys) => this.Owner.EndInPlaceEdit(false);

    public virtual void HandleEnterKey(Keys modifierKeys)
    {
      if (!(this.Core.ActiveCell == (Cell) null) && this.Core.ActiveCell.AllowEnter)
        return;
      int columnTabbedFrom = this.FirstColumnTabbedFrom;
      this.Owner.EndInPlaceEdit(true);
      if (this.EnterKeySmartBehavior)
      {
        if (!this.Owner.Core.MoveFocus(GridMovement.Down, false, FocusChangeReason.Keyboard) || columnTabbedFrom < 0)
          return;
        this.Owner.Core.MoveFocusTo(this.Core.ActiveCell.Row, columnTabbedFrom, false, FocusChangeReason.Keyboard);
      }
      else
      {
        foreach (GridMovement moveTo in this.EnterKeyBehavior)
          this.Owner.Core.MoveFocus(moveTo, false, FocusChangeReason.Keyboard);
      }
    }

    public virtual void HandleTabKey(Keys modifierKeys)
    {
      int num = this.FirstColumnTabbedFrom;
      if (num == -1 && this.Core.ActiveCell != (Cell) null)
        num = this.Core.ActiveCell.Column;
      if (GridInputHandler.ShiftKeyPressed(modifierKeys))
        this.Owner.Core.MoveFocus(this.ShiftTabBehavior, false, FocusChangeReason.Keyboard);
      else
        this.Owner.Core.MoveFocus(this.TabKeyBehavior, false, FocusChangeReason.Keyboard);
      this.FirstColumnTabbedFrom = num;
    }

    public virtual void HandlePageDownKey(Keys modifierKeys)
    {
      if (this.Owner.ActiveView == null || !(this.Core.ActiveCell != (Cell) null))
        return;
      Cell cell = this.Core.CellSelectionAnchor == (Cell) null ? this.Core.ActiveCell : this.Core.CellSelectionAnchor;
      int row = Math.Min(cell.Row + this.Owner.ActiveView.PageHeightInCells, this.Core.Cells.RowCount - 1);
      this.PerformMoveFromKeyboard(modifierKeys, this.Core.GetCell(row, cell.Column), true);
    }

    public virtual void HandlePageUpKey(Keys modifierKeys)
    {
      if (this.Owner.ActiveView == null || !(this.Core.ActiveCell != (Cell) null))
        return;
      Cell cell = this.Core.CellSelectionAnchor == (Cell) null ? this.Core.ActiveCell : this.Core.CellSelectionAnchor;
      int row = Math.Max(cell.Row - this.Owner.ActiveView.PageHeightInCells, 0);
      this.PerformMoveFromKeyboard(modifierKeys, this.Core.GetCell(row, cell.Column), true);
    }

    public virtual void HandleF2Key(Keys modifierKeys)
    {
      if ((this.EditCellFlags & EditCellFlags.F2) == EditCellFlags.None || modifierKeys != Keys.None)
        return;
      this.Owner.StartInPlaceEdit((IEditInPlaceInfo) new EditInPlaceInfo(EditCellFlags.F2));
    }

    public virtual void HandleDeleteKey(Keys modifierKeys) => this.Core.DeleteSelectionText();

    public virtual void HandleCKey(Keys modifierKeys)
    {
      if (modifierKeys != Keys.Control)
        return;
      this.Owner.ClipboardManager.Copy();
    }

    public virtual void HandleVKey(Keys modifierKeys)
    {
      if (modifierKeys != Keys.Control)
        return;
      this.Owner.ClipboardManager.Paste();
    }

    public virtual void HandleXKey(Keys modifierKeys)
    {
      if (modifierKeys != Keys.Control || !(this.Core.Selection != Range.Empty))
        return;
      this.Owner.ClipboardManager.CopyRange(this.Core.Selection);
      this.Core.DeleteSelectionText();
    }

    public virtual bool OnKeyDown(Keys key, Keys modifierKeys)
    {
      this.OnKeyDown(new KeyEventArgs(key));
      bool flag = this.Core.ActiveCell != (Cell) null && this.Core.ActiveCell.Renderer.InterceptKeyDown(this.Core.ActiveCell, key, modifierKeys);
      if (this.Core.ActiveCell != (Cell) null)
        this.Core.ActiveCell.Renderer.OnCellKeyDown(this.Core.ActiveCell, key, modifierKeys);
      if (this.Core.ActiveCell == (Cell) null || !flag)
      {
        switch (key)
        {
          case Keys.Tab:
            this.HandleTabKey(modifierKeys);
            break;
          case Keys.Return:
            this.HandleEnterKey(modifierKeys);
            break;
          case Keys.Escape:
            this.HandleEscapeKey(modifierKeys);
            break;
          case Keys.Prior:
            this.HandlePageUpKey(modifierKeys);
            break;
          case Keys.Next:
            this.HandlePageDownKey(modifierKeys);
            break;
          case Keys.End:
            this.HandleEndKey(modifierKeys);
            break;
          case Keys.Home:
            this.HandleHomeKey(modifierKeys);
            break;
          case Keys.Left:
            this.HandleLeftArrowKey(modifierKeys);
            break;
          case Keys.Up:
            this.HandleUpArrowKey(modifierKeys);
            break;
          case Keys.Right:
            this.HandleRightArrowKey(modifierKeys);
            break;
          case Keys.Down:
            this.HandleDownArrowKey(modifierKeys);
            break;
          case Keys.Delete:
            this.HandleDeleteKey(modifierKeys);
            break;
          case Keys.C:
            this.HandleCKey(modifierKeys);
            break;
          case Keys.V:
            this.HandleVKey(modifierKeys);
            break;
          case Keys.X:
            this.HandleXKey(modifierKeys);
            break;
          case Keys.F2:
            this.HandleF2Key(modifierKeys);
            break;
        }
      }
      if (this.NotifySelectionWhenKeyPressed)
      {
        Range selection = this.Core.Selection;
        int row = selection.Row;
        while (true)
        {
          int num = row;
          selection = this.Core.Selection;
          int lastRow = selection.LastRow;
          if (num <= lastRow)
          {
            CellMatrix cells = this.Core.Cells;
            int rowIndex = row;
            selection = this.Core.Selection;
            int column = selection.Column;
            selection = this.Core.Selection;
            int lastColumn = selection.LastColumn;
            ICellIterator cellIterator = (ICellIterator) cells.IterateAcrossRow(rowIndex, column, lastColumn);
            while (cellIterator.MoveNext())
              cellIterator.Current.Renderer.OnSelectionKeyDown(cellIterator.Current, key, modifierKeys);
            ++row;
          }
          else
            break;
        }
      }
      return false;
    }

    public virtual bool OnKeyUp(Keys key, Keys modifierKeys)
    {
      this.OnKeyUp(new KeyEventArgs(key));
      if (this.Core.ActiveCell != (Cell) null && this.Core.ActiveCell.Renderer != null)
        this.Core.ActiveCell.Renderer.OnCellKeyUp(this.Core.ActiveCell, key, modifierKeys);
      return false;
    }

    protected virtual bool IsPrintableCharacter(char c) => char.IsLetterOrDigit(c) || char.IsPunctuation(c) || char.IsSymbol(c) || char.IsNumber(c);

    public virtual bool OnKeyPress(char keyChar, Keys modifierKeys)
    {
      this.OnKeyPress(new KeyPressEventArgs(keyChar));
      if (this.Core.ActiveCell != (Cell) null && this.Core.ActiveCell.Renderer != null)
        this.Core.ActiveCell.Renderer.OnCellKeyPress(this.Core.ActiveCell, keyChar, modifierKeys);
      if ((this.EditCellFlags & EditCellFlags.Typing) != EditCellFlags.None && this.IsPrintableCharacter(keyChar) && this.Core.ActiveCell != (Cell) null && !this.Core.ActiveCell.ReadOnly)
      {
        if (this.Owner.ActiveView != null && !this.Owner.ActiveView.ViewableCells.Contains(this.Core.ActiveCell.Row, this.Core.ActiveCell.Column))
          this.Owner.ActiveView = this.Owner.PrimaryView;
        if (this.Owner.ActiveView != null && !this.Owner.ActiveView.PerformingInPlaceEdit)
          this.Owner.StartInPlaceEdit(keyChar.ToString(), (IEditInPlaceInfo) new EditInPlaceInfo(EditCellFlags.Typing, keyChar));
      }
      return false;
    }

    [Browsable(false)]
    public Point MouseDownAt => this._MouseDownAt;

    [Browsable(false)]
    public Cell PreviousClickedCell => this._PreviousClickedCell;

    [Browsable(false)]
    public Cell ClickedCell => this._ClickedCell;

    [Browsable(false)]
    public Cell CapturedMouse => this._CapturedMouse;

    protected void SetCapturedMouse(Cell value) => this._CapturedMouse = value;

    [Browsable(false)]
    public Cell HoveredCell => this._HoveredCell;

    [Browsable(false)]
    public MouseButtons LastMouseButtonPressed => this._LastMouseButtonPressed;

    public virtual bool OnMouseDown(Point p, MouseButtons button, Keys modifierKeys)
    {
      if (button != MouseButtons.Middle)
        this._GotMouseDown = true;
      this._MouseDownAt = p;
      this._LastMouseButtonPressed = button;
      if (this.ActivateView(p))
      {
        this._PreviousClickedCell = this._ClickedCell;
        GridHitTestResults gridHitTestResults = this.Owner.ActiveView.HitTest(this.Owner.ActiveView.RelativizePointToView(p), 0);
        this._ClickedCell = gridHitTestResults.HitType != GridHitTestType.Cell ? (Cell) null : gridHitTestResults.HitCell;
        if (this._ClickedCell != (Cell) null)
        {
          Point p1 = this.Owner.ActiveView.OffsetInCell(this._ClickedCell, this.Owner.ActiveView.RelativizePointToView(p));
          this.OnCellMouseDown(new CellMouseEventArgs(this._ClickedCell, p1, button, modifierKeys));
          if (this._ClickedCell.Renderer.OnCellMouseDown(this._ClickedCell, p1, button, modifierKeys))
            this.SetCapturedMouse(this._ClickedCell);
        }
        if ((this.MouseButtonsThatChangeActiveCell & button) != MouseButtons.None)
        {
          if (this.DragSelectBehavior == DragSelectBehavior.MoveFocus)
          {
            if (this.ActivateCell(p, GridInputHandler.ShiftKeyPressed(modifierKeys), FocusChangeReason.MouseClick))
            {
              Point mouseDownAt = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, this.Owner.ActiveView.RelativizePointToView(p));
              if ((this.EditCellFlags & EditCellFlags.SingleClick) != EditCellFlags.None && this.Core.ActiveCell.Clickable && this.CanInitiateEditInPlace(gridHitTestResults.HitCell, p))
                this.Owner.StartInPlaceEdit((IEditInPlaceInfo) new EditInPlaceInfo(EditCellFlags.SingleClick, mouseDownAt));
            }
            else
              this.Owner.EndInPlaceEdit(true);
          }
          else if (this.DragSelectBehavior == DragSelectBehavior.MoveSelectionAnchor)
          {
            if (GridInputHandler.ShiftKeyPressed(modifierKeys))
            {
              if (this._ClickedCell != (Cell) null)
                this.Core.MoveSelectionAnchorTo(this._ClickedCell, true);
            }
            else
            {
              this.Core.CellSelectionAnchor = (Cell) null;
              if (this.ActivateCell(p, false, FocusChangeReason.MouseClick))
              {
                Point mouseDownAt = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, this.Owner.ActiveView.RelativizePointToView(p));
                if ((this.EditCellFlags & EditCellFlags.SingleClick) != EditCellFlags.None && this.Core.ActiveCell.Clickable && this.CanInitiateEditInPlace(gridHitTestResults.HitCell, p))
                  this.Owner.StartInPlaceEdit((IEditInPlaceInfo) new EditInPlaceInfo(EditCellFlags.SingleClick, mouseDownAt));
              }
              else
                this.Owner.EndInPlaceEdit(true);
            }
          }
        }
      }
      return false;
    }

    public virtual bool OnMouseUp(Point p, MouseButtons button, Keys modifierKeys)
    {
      if (this.Owner.ActiveView != null && this._GotMouseDown)
      {
        if (this.CapturedMouse != (Cell) null)
        {
          Point view = this.Owner.ActiveView.RelativizePointToView(p);
          Point p1 = this.Owner.ActiveView.OffsetInCell(this.CapturedMouse, view);
          this.OnCellMouseUp(new CellMouseEventArgs(this.CapturedMouse, p1, button, modifierKeys));
          this.CapturedMouse.Renderer.OnCellMouseUp(this.CapturedMouse, p1, button, modifierKeys);
          this.SetCapturedMouse((Cell) null);
          GridHitTestResults gridHitTestResults = this.Owner.ActiveView.HitTest(view, 0);
          if (gridHitTestResults.HitType == GridHitTestType.Cell)
          {
            Point p2 = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, view);
            if (this._HoveredCell != (Cell) null && this._HoveredCell.Coordinates != gridHitTestResults.HitCell.Coordinates)
            {
              if (this._HoveredCell != (Cell) null)
                this._HoveredCell.Renderer.OnCellMouseLeave(this._HoveredCell);
              this._HoveredCell = gridHitTestResults.HitCell;
              this._HoveredCell.Renderer.OnCellMouseEnter(this._HoveredCell, p2);
            }
          }
        }
        this._GotMouseDown = false;
      }
      return false;
    }

    public virtual bool OnMouseMove(Point p, MouseButtons button, Keys modifierKeys)
    {
      GridView viewAt = this.GetViewAt(p);
      if (viewAt != null)
      {
        Point view = viewAt.RelativizePointToView(p);
        if (this.CapturedMouse == (Cell) null)
        {
          GridHitTestResults gridHitTestResults = viewAt.HitTest(view, 0);
          if (gridHitTestResults.HitType == GridHitTestType.Cell)
          {
            Point p1 = viewAt.OffsetInCell(gridHitTestResults.HitCell, view);
            if (this._HoveredCell != gridHitTestResults.HitCell)
            {
              if (this._HoveredCell != (Cell) null)
                this._HoveredCell.Renderer.OnCellMouseLeave(this._HoveredCell);
              this._HoveredCell = gridHitTestResults.HitCell;
              this._HoveredCell.Renderer.OnCellMouseEnter(this._HoveredCell, p1);
            }
            this.OnCellMouseMove(new CellMouseEventArgs(gridHitTestResults.HitCell, p1, button, modifierKeys));
            gridHitTestResults.HitCell.Renderer.OnCellMouseMove(gridHitTestResults.HitCell, p1, button, modifierKeys, false);
          }
          else
          {
            if (this._HoveredCell != (Cell) null)
              this._HoveredCell.Renderer.OnCellMouseLeave(this._HoveredCell);
            this._HoveredCell = (Cell) null;
          }
        }
      }
      if (this.Owner.ActiveView != null && this.CapturedMouse != (Cell) null)
      {
        Point p2 = this.Owner.ActiveView.OffsetInCell(this.CapturedMouse, this.Owner.ActiveView.RelativizePointToView(p));
        this.OnCellMouseMove(new CellMouseEventArgs(this.CapturedMouse, p2, button, modifierKeys));
        this.CapturedMouse.Renderer.OnCellMouseMove(this.CapturedMouse, p2, button, modifierKeys, true);
      }
      if (this._GotMouseDown && this.Owner.ActiveView != null && (button & this.MouseButtonsThatChangeActiveCell) != MouseButtons.None && this.CapturedMouse == (Cell) null && this._ClickedCell != (Cell) null)
      {
        Point view = this.Owner.ActiveView.RelativizePointToView(p);
        Point point;
        ref Point local = ref point;
        int x1 = view.X;
        Point origin = this.Owner.ActiveView.Origin;
        int x2 = origin.X;
        int x3 = x1 + x2;
        int y1 = view.Y;
        origin = this.Owner.ActiveView.Origin;
        int y2 = origin.Y;
        int y3 = y1 + y2;
        local = new Point(x3, y3);
        if (this.DragSelectBehavior == DragSelectBehavior.MoveFocus)
        {
          if (!this.ActivateCell(p, true, FocusChangeReason.MouseDrag, out GridHitTestResults _) && this._ClickedCell != (Cell) null && this._ClickedCell.AcceptsFocus(FocusChangeReason.MouseDrag))
          {
            int rowIndexFromY = this.Owner.ActiveView.GetRowIndexFromY(point.Y);
            int columnIndexFromX = this.Owner.ActiveView.GetColumnIndexFromX(point.X);
            this.GetClosestCell(ref rowIndexFromY, ref columnIndexFromX, view);
            this.Core.MoveFocusTo(this.Core.GetCell(rowIndexFromY, columnIndexFromX), true, true, FocusChangeReason.MouseDrag);
          }
        }
        else if (this.DragSelectBehavior == DragSelectBehavior.MoveSelectionAnchor)
        {
          int rowIndexFromY = this.Owner.ActiveView.GetRowIndexFromY(point.Y);
          int columnIndexFromX = this.Owner.ActiveView.GetColumnIndexFromX(point.X);
          this.GetClosestCell(ref rowIndexFromY, ref columnIndexFromX, view);
          this.Core.MoveSelectionAnchorTo(this.Core.GetCell(rowIndexFromY, columnIndexFromX), true);
        }
      }
      return false;
    }

    private void GetClosestCell(ref int row, ref int col, Point relative)
    {
      if (row < 0)
        row = relative.Y >= 0 ? this.Core.RowCount - 1 : 0;
      if (col >= 0)
        return;
      if (relative.X < 0)
        col = 0;
      else
        col = this.Core.ColumnCount - 1;
    }

    public virtual bool OnClick(Point p, MouseButtons button, Keys modifierKeys)
    {
      if (this.Owner.ActiveView != null)
      {
        GridHitTestResults gridHitTestResults = this.Owner.ActiveView.HitTest(this.Owner.ActiveView.RelativizePointToView(p), 0);
        if ((button & this.MouseButtonsThatChangeActiveCell) != MouseButtons.None && gridHitTestResults.HitType == GridHitTestType.Cell && gridHitTestResults.HitCell == this._ClickedCell && gridHitTestResults.HitCell == this.Core.ActiveCell)
        {
          Point mouseDownAt = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, this.Owner.ActiveView.RelativizePointToView(p));
          if ((this.EditCellFlags & EditCellFlags.SingleClick) != EditCellFlags.None && gridHitTestResults.HitCell.Clickable && this.CanInitiateEditInPlace(gridHitTestResults.HitCell, p))
            this.Owner.StartInPlaceEdit((IEditInPlaceInfo) new EditInPlaceInfo(EditCellFlags.SingleClick, mouseDownAt));
        }
        if (gridHitTestResults.HitCell != (Cell) null && gridHitTestResults.HitCell == this._ClickedCell)
        {
          Point p1 = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, this.Owner.ActiveView.RelativizePointToView(p));
          this.OnCellClick(new CellMouseEventArgs(gridHitTestResults.HitCell, p1, button, modifierKeys));
          gridHitTestResults.HitCell.Renderer.OnCellClick(gridHitTestResults.HitCell, p1, button, modifierKeys, this._ClickedCell != this._PreviousClickedCell);
        }
      }
      return false;
    }

    public virtual bool OnDoubleClick(Point p, MouseButtons button, Keys modifierKeys)
    {
      if (this.Owner.ActiveView != null)
      {
        GridHitTestResults gridHitTestResults = this.Owner.ActiveView.HitTest(this.Owner.ActiveView.RelativizePointToView(p), 0);
        if ((button & this.MouseButtonsThatChangeActiveCell) != MouseButtons.None && gridHitTestResults.HitType == GridHitTestType.Cell && gridHitTestResults.HitCell == this._ClickedCell && gridHitTestResults.HitCell == this._PreviousClickedCell && gridHitTestResults.HitCell == this.Core.ActiveCell)
        {
          Point mouseDownAt = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, this.Owner.ActiveView.RelativizePointToView(p));
          if ((this.EditCellFlags & EditCellFlags.DoubleClick) != EditCellFlags.None && gridHitTestResults.HitCell.Clickable && this.CanInitiateEditInPlace(gridHitTestResults.HitCell, p))
            this.Owner.StartInPlaceEdit((IEditInPlaceInfo) new EditInPlaceInfo(EditCellFlags.DoubleClick, mouseDownAt));
        }
        if (gridHitTestResults.HitCell != (Cell) null && gridHitTestResults.HitCell == this._PreviousClickedCell && gridHitTestResults.HitCell == this._ClickedCell)
        {
          Point p1 = this.Owner.ActiveView.OffsetInCell(gridHitTestResults.HitCell, this.Owner.ActiveView.RelativizePointToView(p));
          this.OnCellDoubleClick(new CellMouseEventArgs(gridHitTestResults.HitCell, p1, button, modifierKeys));
          gridHitTestResults.HitCell.Renderer.OnCellDoubleClick(gridHitTestResults.HitCell, p1, button, modifierKeys);
        }
      }
      return false;
    }

    public event CellMouseEventHandler CellMouseDown;

    public event CellMouseEventHandler CellMouseMove;

    public event CellMouseEventHandler CellMouseUp;

    public event CellMouseEventHandler CellClick;

    public event CellMouseEventHandler CellDoubleClick;

    public event KeyEventHandler KeyDown;

    public event KeyEventHandler KeyUp;

    public event KeyPressEventHandler KeyPress;

    protected virtual void OnKeyDown(KeyEventArgs e)
    {
      if (this.KeyDown == null)
        return;
      this.KeyDown((object) this, e);
    }

    protected virtual void OnKeyUp(KeyEventArgs e)
    {
      if (this.KeyUp == null)
        return;
      this.KeyUp((object) this, e);
    }

    protected virtual void OnKeyPress(KeyPressEventArgs e)
    {
      if (this.KeyPress == null)
        return;
      this.KeyPress((object) this, e);
    }

    protected virtual void OnCellMouseDown(CellMouseEventArgs e)
    {
      if (this.CellMouseDown == null)
        return;
      this.CellMouseDown((object) this, e);
    }

    protected virtual void OnCellMouseMove(CellMouseEventArgs e)
    {
      if (this.CellMouseMove == null)
        return;
      this.CellMouseMove((object) this, e);
    }

    protected virtual void OnCellMouseUp(CellMouseEventArgs e)
    {
      if (this.CellMouseUp == null)
        return;
      this.CellMouseUp((object) this, e);
    }

    protected virtual void OnCellClick(CellMouseEventArgs e)
    {
      if (this.CellClick == null)
        return;
      this.CellClick((object) this, e);
    }

    protected virtual void OnCellDoubleClick(CellMouseEventArgs e)
    {
      if (this.CellDoubleClick == null)
        return;
      this.CellDoubleClick((object) this, e);
    }

    protected bool CanInitiateEditInPlace(Cell cell, Point p)
    {
      Point pt = this.Owner.ActiveView.OffsetInCell(cell, this.Owner.ActiveView.RelativizePointToView(p));
      Size size = this.Owner.ActiveView.CellSize(cell);
      return cell.Renderer.GetCellEditArea(cell, size).Contains(pt);
    }

    internal void SetOwner(GridBase owner)
    {
      if (this._Owner != null)
        this._Owner.Core.ActiveCellChanged -= new CellEventHandler(this.Core_ActiveCellChanged);
      this._Owner = owner;
      if (this._Owner == null)
        return;
      this._Owner.Core.ActiveCellChanged += new CellEventHandler(this.Core_ActiveCellChanged);
    }

    protected virtual bool ActivateView(Point p)
    {
      GridView viewAt = this.GetViewAt(p);
      if (viewAt == null)
        return false;
      this.Owner.ActiveView = viewAt;
      return true;
    }

    public GridView GetViewAt(Point p)
    {
      foreach (GridView view in (CollectionBase) this.Owner.Views)
      {
        if (view.Window != null && view.AbsoluteWindowBounds.Contains(p))
          return view;
      }
      return (GridView) null;
    }

    protected bool ActivateCell(Point p, bool obeySelectionAnchor, FocusChangeReason reason) => this.ActivateCell(p, obeySelectionAnchor, reason, out GridHitTestResults _);

    protected virtual bool ActivateCell(
      Point p,
      bool obeySelectionAnchor,
      FocusChangeReason reason,
      out GridHitTestResults hitTest)
    {
      hitTest = this.Owner.ActiveView.HitTest(this.Owner.ActiveView.RelativizePointToView(p), 0);
      return hitTest.HitCell != (Cell) null && this.Core.MoveFocusTo(hitTest.HitCell, obeySelectionAnchor, reason);
    }

    public void RegisterRenderer(CellRenderer renderer)
    {
      if (this.RegisteredRenderers.Contains((object) renderer))
        return;
      this.RegisteredRenderers.Add((object) renderer);
    }

    public void UnregisterRenderer(CellRenderer renderer) => this.RegisteredRenderers.Remove((object) renderer);

    public void ClearAndDisposeRenderers()
    {
      foreach (IDisposable registeredRenderer in this.RegisteredRenderers)
        registeredRenderer.Dispose();
      this.RegisteredRenderers.Clear();
    }

    private void Core_ActiveCellChanged(object sender, CellEventArgs e) => this.FirstColumnTabbedFrom = -1;
  }
}
