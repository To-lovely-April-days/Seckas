
// Type: Sagian.Controls.Grid.VirtualCell




namespace Sagian.Controls.Grid
{
  public class VirtualCell : Cell
  {
    protected internal VirtualCell(GridCore core, int row, int column)
      : base(core, row, column)
    {
    }

    protected VirtualGridCore VirtualCore => (VirtualGridCore) this.Core;

    public override string Text
    {
      get => this.VirtualCore.GetCellText((Cell) this);
      set => this.VirtualCore.SetCellText((Cell) this, value);
    }

    public override string FormattedText => this.TextFormatter.Format(this.Text);

    public override object Value
    {
      get => this.VirtualCore.GetCellValue((Cell) this);
      set => this.VirtualCore.SetCellValue((Cell) this, value);
    }
  }
}
