
// Type: Sagian.Controls.Grid.VirtualGridCore




namespace Sagian.Controls.Grid
{
  public class VirtualGridCore : GridCore
  {
    protected internal override Cell CreateCellWrapper(int row, int column) => (Cell) new VirtualCell((GridCore) this, row, column);

    protected internal override Cell CreateCellWrapper(CellInternals internals) => (Cell) new VirtualCell((GridCore) this, internals.Row, internals.Column);

    protected internal override Cell CreateCellWrapperWithoutCache(int row, int column) => (Cell) new VirtualCell((GridCore) this, row, column);

    public event VirtualGridTextEventHandler GetText;

    public event VirtualGridTextEventHandler SetText;

    public event VirtualGridValueEventHandler GetValue;

    public event VirtualGridValueEventHandler SetValue;

    public virtual string GetCellText(Cell cell)
    {
      VirtualGridTextEventArgs args = new VirtualGridTextEventArgs(cell);
      if (this.GetText != null)
        this.GetText((object) this, args);
      return args.Text;
    }

    public virtual void SetCellText(Cell cell, string text)
    {
      VirtualGridTextEventArgs args = new VirtualGridTextEventArgs(cell, text);
      if (this.SetText == null)
        return;
      this.SetText((object) this, args);
    }

    public virtual object GetCellValue(Cell cell)
    {
      VirtualGridValueEventArgs args = new VirtualGridValueEventArgs(cell);
      if (this.GetValue != null)
        this.GetValue((object) this, args);
      return args.Value;
    }

    public virtual void SetCellValue(Cell cell, object value)
    {
      VirtualGridValueEventArgs args = new VirtualGridValueEventArgs(cell, value);
      if (this.SetValue == null)
        return;
      this.SetValue((object) this, args);
    }
  }
}
