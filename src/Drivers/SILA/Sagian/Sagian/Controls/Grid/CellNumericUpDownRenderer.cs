
// Type: Sagian.Controls.Grid.CellNumericUpDownRenderer




using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellNumericUpDownRenderer : CellTextBoxRenderer
  {
    public const int UpDownButtonWidth = 14;
    private ThemedSpinButtonRenderer ThemedRenderer;
    private CellButtonStyle Style;
    private Cell PressedCell;
    private Cell HotCell;
    private bool topPushed = false;
    private bool topHot = false;
    private int _NumberOfDecimalDigits = 0;
    private Decimal _Increment = 1M;
    private Decimal _MinimumValue = Decimal.MinValue;
    private Decimal _MaximumValue = Decimal.MaxValue;

    public static CellNumericUpDownRenderer Flat => new CellNumericUpDownRenderer(CellButtonStyle.Flat);

    public static CellNumericUpDownRenderer Default => new CellNumericUpDownRenderer(CellButtonStyle.Normal);

    public static CellNumericUpDownRenderer System => new CellNumericUpDownRenderer(CellButtonStyle.System);

    public CellNumericUpDownRenderer(CellButtonStyle style) => this.Style = style;

    public CellNumericUpDownRenderer(
      CellButtonStyle style,
      int numberOfDecimalDigits,
      Decimal increment)
    {
      this.Style = style;
      this._NumberOfDecimalDigits = numberOfDecimalDigits;
      this._Increment = increment;
    }

    public CellNumericUpDownRenderer(
      CellButtonStyle style,
      int numberOfDecimalDigits,
      Decimal increment,
      Decimal minimum,
      Decimal maximum)
    {
      this.Style = style;
      this._NumberOfDecimalDigits = numberOfDecimalDigits;
      this._Increment = increment;
      this._MinimumValue = minimum;
      this._MaximumValue = maximum;
    }

    public override void OnCellMouseLeave(Cell cell)
    {
      base.OnCellMouseLeave(cell);
      this.HotCell = (Cell) null;
      this.Owner.InvalidateCell(cell);
    }

    public override void OnCellMouseMove(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys,
      bool capturedFocus)
    {
      base.OnCellMouseMove(cell, p, button, modifierKeys, capturedFocus);
      if (!cell.Enabled || !cell.Clickable)
        return;
      if (this.PointOnTopButton(cell, p))
      {
        this.HotCell = cell;
        this.topHot = true;
        this.Owner.InvalidateCell(cell);
      }
      else
      {
        if (!this.PointOnBottomButton(cell, p))
          return;
        this.HotCell = cell;
        this.topHot = false;
        this.Owner.InvalidateCell(cell);
      }
    }

    public override bool OnCellMouseDown(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
      this.Owner.InvalidateCell(cell);
      base.OnCellMouseDown(cell, p, button, modifierKeys);
      if (cell.Enabled && cell.Clickable)
      {
        if (this.PointOnTopButton(cell, p))
        {
          this.topPushed = true;
          this.PressedCell = cell;
          return true;
        }
        if (this.PointOnBottomButton(cell, p))
        {
          this.topPushed = false;
          this.PressedCell = cell;
          return true;
        }
      }
      return false;
    }

    public override void OnCellMouseUp(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
      this.Owner.InvalidateCell(cell);
      base.OnCellMouseUp(cell, p, button, modifierKeys);
      if (this.PressedCell == cell)
      {
        if (this.PointOnTopButton(cell, p))
          this.OnTopButtonPressed(cell);
        else if (this.PointOnBottomButton(cell, p))
          this.OnBottomButtonPressed(cell);
      }
      this.PressedCell = (Cell) null;
    }

    public override void PasteText(Cell cell, string text)
    {
      if (!(cell.RendererData is CellNumericUpDownData rendererData))
        return;
      try
      {
        bool isNumber;
        Decimal num = rendererData.Parse(text, out isNumber);
        if (!isNumber || !(num >= rendererData.MinimumValue) || !(num <= rendererData.MaximumValue))
          return;
        rendererData.SetCellValue(cell, (object) num);
      }
      catch
      {
      }
    }

    public override int GetOptimalCellWidth(Cell cell) => base.GetOptimalCellWidth(cell) + 14;

    public override Rectangle GetCellEditArea(Cell cell, Size size) => new Rectangle(0, 0, size.Width - 14, size.Height);

    protected virtual void OnTopButtonPressed(Cell cell)
    {
      CellNumericUpDownData cellData = (CellNumericUpDownData) this.GetOrCreateCellData(cell);
      if (this.EditingCell == cell)
        this.TextBox.Text = cellData.Format(cellData.Bound(cellData.Parse(this.TextBox.Text) + cellData.Increment));
      else
        cellData.IncrementValue();
    }

    protected virtual void OnBottomButtonPressed(Cell cell)
    {
      CellNumericUpDownData cellData = (CellNumericUpDownData) this.GetOrCreateCellData(cell);
      if (this.EditingCell == cell)
        this.TextBox.Text = cellData.Format(cellData.Bound(cellData.Parse(this.TextBox.Text) - cellData.Increment));
      else
        cellData.DecrementValue();
    }

    public override CellRendererData CreateCellData(Cell cell) => (CellRendererData) new CellNumericUpDownData(cell)
    {
      Increment = this._Increment,
      NumberOfDecimalDigits = this._NumberOfDecimalDigits,
      MinimumValue = this._MinimumValue,
      MaximumValue = this._MaximumValue
    };

    protected override void PopulateCellValueFromControl(Cell cell, Control control)
    {
      bool isNumber;
      Decimal num = ((CellNumericUpDownData) this.GetOrCreateCellData(cell)).Parse(cell.FormattedText, out isNumber);
      if (!isNumber)
        return;
      cell.Value = (object) num;
    }

    protected override void OnAssignedOwner()
    {
      base.OnAssignedOwner();
      if (!ThemedControlRenderer.OperatingSystemSupportsThemes)
        return;
      this.ThemedRenderer = new ThemedSpinButtonRenderer((Control) this.Owner);
    }

    protected bool PointOnTopButton(Cell cell, Point p)
    {
      Size size = this.Owner.ActiveView.CellSize(cell);
      return new Rectangle(size.Width - 14, 2, 14, size.Height / 2 - 1).Contains(p);
    }

    protected bool PointOnBottomButton(Cell cell, Point p)
    {
      Size size = this.Owner.ActiveView.CellSize(cell);
      return new Rectangle(size.Width - 14, 2 + size.Height / 2, 14, size.Height / 2 - 1).Contains(p);
    }

    protected override void UpdateControlMargins(Cell cell, Point cellLocation, Size cellSize)
    {
      base.UpdateControlMargins(cell, cellLocation, cellSize);
      this.RightControlMargin = 14;
    }

    public override Size GetWeakSideMargin(Cell cell) => new Size(14, 0);

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }

    public override void RenderCellExtras(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      base.RenderCellExtras(view, cell, graphics, destination, hasFocus);
      ButtonState bs1;
      ThemedSpinButtonRenderer.Style themedStyle1;
      this.GetButtonStyle(cell, this.topPushed && cell == this.PressedCell, this.topHot && cell == this.HotCell, out bs1, out themedStyle1);
      ButtonState bs2;
      ThemedSpinButtonRenderer.Style themedStyle2;
      this.GetButtonStyle(cell, !this.topPushed && cell == this.PressedCell, !this.topHot && cell == this.HotCell, out bs2, out themedStyle2);
      Rectangle rectangle1 = new Rectangle(destination.Right - 14, destination.Y + 2, 14, destination.Height / 2 - 1);
      Rectangle rectangle2 = new Rectangle(destination.Right - 14, destination.Y + 2 + destination.Height / 2, 14, destination.Height / 2 - 1);
      if (this.Style == CellButtonStyle.System && this.ThemedRenderer != null && this.ThemedRenderer.ThemeIsOpen)
      {
        this.ThemedRenderer.DrawSpinButton(graphics, rectangle1, true, false, themedStyle1);
        this.ThemedRenderer.DrawSpinButton(graphics, rectangle2, false, false, themedStyle2);
      }
      else
      {
        ControlPaint.DrawScrollButton(graphics, rectangle1, ScrollButton.Up, bs1);
        ControlPaint.DrawScrollButton(graphics, rectangle2, ScrollButton.Down, bs2);
      }
    }

    protected void GetButtonStyle(
      Cell cell,
      bool pushed,
      bool hot,
      out ButtonState bs,
      out ThemedSpinButtonRenderer.Style themedStyle)
    {
      bs = ButtonState.Normal;
      themedStyle = ThemedSpinButtonRenderer.Style.Normal;
      switch (this.Style)
      {
        case CellButtonStyle.Normal:
          ref ButtonState local1 = ref bs;
          local1 = local1;
          break;
        case CellButtonStyle.Flat:
          if (hot)
          {
            ref ButtonState local2 = ref bs;
            local2 = local2;
            break;
          }
          bs |= ButtonState.Flat;
          break;
        case CellButtonStyle.System:
          ref ButtonState local3 = ref bs;
          local3 = local3;
          break;
      }
      if (pushed)
      {
        bs |= ButtonState.Pushed;
        themedStyle = ThemedSpinButtonRenderer.Style.Pressed;
      }
      else if (hot)
        themedStyle = ThemedSpinButtonRenderer.Style.Hot;
      if (cell.Enabled)
        return;
      bs |= ButtonState.Inactive;
      themedStyle = ThemedSpinButtonRenderer.Style.Disabled;
    }

    public override void Dispose()
    {
      base.Dispose();
      if (this.ThemedRenderer == null)
        return;
      this.ThemedRenderer.Dispose();
      this.ThemedRenderer = (ThemedSpinButtonRenderer) null;
    }
  }
}
