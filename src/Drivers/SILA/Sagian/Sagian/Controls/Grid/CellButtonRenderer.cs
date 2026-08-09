
// Type: Sagian.Controls.Grid.CellButtonRenderer




using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellButtonRenderer : CellRenderer
  {
    private CellButtonStyle _Style;
    private ThemedButtonRenderer ThemedRenderer;
    private bool CellPressedFromKeyboard = false;
    private Cell PressedCell = (Cell) null;
    private Cell HotCell = (Cell) null;

    public CellButtonStyle Style => this._Style;

    public CellButtonRenderer(CellButtonStyle style) => this._Style = style;

    public static CellButtonRenderer Flat => new CellButtonRenderer(CellButtonStyle.Flat);

    public static CellButtonRenderer Default => new CellButtonRenderer(CellButtonStyle.Normal);

    public static CellButtonRenderer System => new CellButtonRenderer(CellButtonStyle.System);

    protected override void OnAssignedOwner()
    {
      base.OnAssignedOwner();
      if (!ThemedControlRenderer.OperatingSystemSupportsThemes)
        return;
      this.ThemedRenderer = new ThemedButtonRenderer((Control) this.Owner);
    }

    public override void OnCellMouseEnter(Cell cell, Point p)
    {
      base.OnCellMouseEnter(cell, p);
      if (cell.Enabled && cell.Clickable)
        this.HotCell = cell;
      this.Owner.InvalidateCell(cell);
    }

    public override void OnCellMouseLeave(Cell cell)
    {
      base.OnCellMouseLeave(cell);
      this.HotCell = (Cell) null;
      this.Owner.InvalidateCell(cell);
    }

    public override bool OnCellMouseDown(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
      this.Owner.InvalidateCell(cell);
      base.OnCellMouseDown(cell, p, button, modifierKeys);
      if (!cell.Enabled || !cell.Clickable || button != MouseButtons.Left)
        return false;
      this.PressedCell = cell;
      return true;
    }

    public override void OnCellMouseUp(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
      this.Owner.InvalidateCell(cell);
      base.OnCellMouseUp(cell, p, button, modifierKeys);
      if (this.PressedCell == cell && button == MouseButtons.Left)
      {
        Size size = this.Owner.ActiveView.CellSize(cell);
        if (p.X >= 0 && p.Y >= 0 && p.X <= size.Width && p.Y <= size.Height)
          cell.EnsureCellExists().FireCellButtonClicked();
      }
      this.PressedCell = (Cell) null;
    }

    public override void OnCellKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      base.OnCellKeyDown(cell, keyCode, modifierKeys);
      if (keyCode != Keys.Space)
        return;
      this.PressedCell = cell;
      this.Owner.InvalidateCell(cell);
      this.CellPressedFromKeyboard = true;
    }

    public override void OnCellKeyUp(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      base.OnCellKeyUp(cell, keyCode, modifierKeys);
      if (keyCode != Keys.Space || !(this.PressedCell == cell))
        return;
      cell.EnsureCellExists().FireCellButtonClicked();
      this.PressedCell = (Cell) null;
      this.Owner.InvalidateCell(cell);
      this.CellPressedFromKeyboard = false;
    }

    public override void OnCellLostFocus(Cell cell)
    {
      base.OnCellLostFocus(cell);
      if (!this.CellPressedFromKeyboard)
        return;
      this.CellPressedFromKeyboard = false;
      this.PressedCell = (Cell) null;
      this.Owner.InvalidateCell(cell);
    }

    public override bool AllowInPlaceEdit(Cell cell) => false;

    public override bool CanPaste(Cell cell) => false;

    public override bool CanDelete(Cell cell) => false;

    public override bool CellAcceptsFocus(Cell cell, FocusChangeReason reason) => reason != FocusChangeReason.MouseClick;

    public override bool CellAcceptsSelectionAnchor(Cell cell) => true;

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }

    public override void RenderCellAppearance(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      base.RenderCellAppearance(view, cell, graphics, destination, hasFocus);
      ButtonState state = ButtonState.Normal;
      ThemedButtonRenderer.Style style = ThemedButtonRenderer.Style.Normal;
      switch (this.Style)
      {
        case CellButtonStyle.Normal:
          state = state;
          break;
        case CellButtonStyle.Flat:
          if (this.HotCell == cell)
          {
            state = state;
            break;
          }
          state |= ButtonState.Flat;
          break;
        case CellButtonStyle.System:
          state = state;
          break;
      }
      if (this.PressedCell == cell)
      {
        state |= ButtonState.Pushed;
        style = ThemedButtonRenderer.Style.Pressed;
      }
      else if (this.HotCell == cell)
        style = ThemedButtonRenderer.Style.Hot;
      if (!cell.Enabled)
      {
        state |= ButtonState.Inactive;
        style = ThemedButtonRenderer.Style.Disabled;
      }
      Rectangle rectangle = destination;
      rectangle.Inflate(-1, -1);
      if (this.Style == CellButtonStyle.System && this.ThemedRenderer != null && this.ThemedRenderer.ThemeIsOpen)
        this.ThemedRenderer.DrawButton(graphics, rectangle, style);
      else
        ControlPaint.DrawButton(graphics, rectangle, state);
    }

    protected override void DrawString(
      Cell cell,
      string text,
      Graphics graphics,
      Font font,
      Brush brush,
      Rectangle layoutRect,
      StringFormat format)
    {
      if (cell.Enabled)
        base.DrawString(cell, text, graphics, font, brush, layoutRect, format);
      else
        ControlPaint.DrawStringDisabled(graphics, text, font, cell.TextColor, (RectangleF) layoutRect, format);
    }

    public override void Dispose()
    {
      base.Dispose();
      if (this.ThemedRenderer == null)
        return;
      this.ThemedRenderer.Dispose();
      this.ThemedRenderer = (ThemedButtonRenderer) null;
    }
  }
}
