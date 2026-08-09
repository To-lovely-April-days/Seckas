
// Type: Sagian.Controls.Grid.GridAction




namespace Sagian.Controls.Grid
{
  public abstract class GridAction
  {
    public abstract void Undo(GridBase grid);

    public abstract void Redo(GridBase grid);
  }
}
