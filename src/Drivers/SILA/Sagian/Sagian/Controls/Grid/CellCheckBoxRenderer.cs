
// Type: Sagian.Controls.Grid.CellCheckBoxRenderer




using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellCheckBoxRenderer : CellRenderer
  {
    public const int CheckBoxWidth = 14;
    public const int CheckBoxHeight = 14;
    private bool _TriState = false;

    public CellCheckBoxRenderer(bool triState) => this._TriState = triState;

    public static CellCheckBoxRenderer Default => CellCheckBoxRenderer.DualStateCheckBox;

    public static CellCheckBoxRenderer TriStateCheckBox => new CellCheckBoxRenderer(true);

    public static CellCheckBoxRenderer DualStateCheckBox => new CellCheckBoxRenderer(false);

    public bool TriState
    {
      get => this._TriState;
      set => this._TriState = value;
    }

    public override CellRendererData CreateCellData(Cell cell) => (CellRendererData) new CellCheckBoxData(cell);

    public override object GetDefaultCellValue() => (object) CheckState.Unchecked;

    public override bool AllowInPlaceEdit(Cell cell) => false;

    public override bool CanDelete(Cell cell) => false;

    public override bool CanPaste(Cell cell) => false;

    public override bool CellAcceptsFocus(Cell cell, FocusChangeReason reason) => true;

    public override bool CellAcceptsSelectionAnchor(Cell cell) => true;

    public override void OnSelectionKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      base.OnSelectionKeyDown(cell, keyCode, modifierKeys);
      if (keyCode != Keys.Space)
        return;
      CellCheckBoxData cellData = (CellCheckBoxData) this.GetOrCreateCellData(cell);
      if (cellData == null || cell.ReadOnly || !cell.Enabled)
        return;
      if ((modifierKeys & Keys.Shift) == Keys.None)
        cellData.CheckState = CheckState.Checked;
      else
        cellData.CheckState = CheckState.Unchecked;
    }

    public override void OnCellClick(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys,
      bool clickGaveFocus)
    {
      CellCheckBoxData cellData = (CellCheckBoxData) this.GetOrCreateCellData(cell);
      if (cellData == null || cell.ReadOnly || !cell.Enabled || !cell.Clickable)
        return;
      if (!clickGaveFocus || this.Owner.ActiveView == null)
      {
        cellData.CheckState = cellData.NextCheckState(this.TriState);
      }
      else
      {
        Size size = this.Owner.ActiveView.CellSize(cell);
        if (!new Rectangle(this.GetXOffset(cell, size), this.GetYOffset(cell, size), 14, 14).Contains(p))
          return;
        cellData.CheckState = cellData.NextCheckState(this.TriState);
      }
    }

    public override void OnCellKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      if (keyCode != Keys.Space)
        return;
      CellCheckBoxData cellData = (CellCheckBoxData) this.GetOrCreateCellData(cell);
      if (cellData == null || cell.ReadOnly || !cell.Enabled)
        return;
      cellData.CheckState = cellData.NextCheckState(this.TriState);
    }

    public override int GetOptimalCellWidth(Cell cell) => base.GetOptimalCellWidth(cell) + 14;

    public static CellCheckBoxData GetData(Cell cell) => cell.RendererData as CellCheckBoxData;

    public override Size GetTextMargin(Cell cell)
    {
      Size textMargin = base.GetTextMargin(cell);
      return new Size(textMargin.Width + 14 + 2, textMargin.Height);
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

    protected virtual int GetXOffset(Cell cell, Size size)
    {
      switch (cell.HorizontalAlignment)
      {
        case CellHorizontalAlignment.Left:
        case CellHorizontalAlignment.Center:
          return cell.TextMargin.Width;
        case CellHorizontalAlignment.Right:
          return size.Width - cell.TextMargin.Width - 14;
        default:
          return cell.TextMargin.Width;
      }
    }

    protected virtual int GetYOffset(Cell cell, Size size)
    {
      switch (cell.VerticalAlignment)
      {
        case CellVerticalAlignment.Top:
          return cell.TextMargin.Height;
        case CellVerticalAlignment.Center:
          return size.Height / 2 - 7;
        case CellVerticalAlignment.Bottom:
          return size.Height - cell.TextMargin.Height - 14;
        default:
          return cell.TextMargin.Height;
      }
    }

    public override void RenderCellExtras(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      base.RenderCellExtras(view, cell, graphics, destination, hasFocus);
      int x = destination.X + this.GetXOffset(cell, destination.Size);
      int y = destination.Y + this.GetYOffset(cell, destination.Size);
      CellCheckBoxData data = CellCheckBoxRenderer.GetData(cell);
      if (data == null)
        return;
      ControlPaint.DrawCheckBox(graphics, x, y, 14, 14, this.CheckStateToButtonState(data.CheckState) | (cell.Enabled ? ButtonState.Normal : ButtonState.Inactive));
    }

    public virtual ButtonState CheckStateToButtonState(CheckState cs)
    {
      ButtonState buttonState = ButtonState.Flat;
      if (cs == CheckState.Indeterminate && !this.TriState)
        cs = CheckState.Checked;
      switch (cs)
      {
        case CheckState.Checked:
          buttonState |= ButtonState.Checked;
          break;
        case CheckState.Indeterminate:
          buttonState |= ButtonState.Checked | ButtonState.Inactive;
          break;
      }
      return buttonState;
    }
  }
}
