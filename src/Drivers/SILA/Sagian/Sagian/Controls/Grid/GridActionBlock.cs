
// Type: Sagian.Controls.Grid.GridActionBlock




using System.Collections;

namespace Sagian.Controls.Grid
{
  public class GridActionBlock
  {
    private GridActionCollection _Actions = new GridActionCollection();

    public GridActionBlock()
    {
    }

    public GridActionBlock(params GridAction[] actions) => this.Actions.AddRange(actions);

    public GridActionCollection Actions => this._Actions;

    public void UndoAll(GridBase grid)
    {
      for (int index = this.Actions.Count - 1; index >= 0; --index)
        this.Actions[index].Undo(grid);
    }

    public void RedoAll(GridBase grid)
    {
      foreach (GridAction action in (CollectionBase) this.Actions)
        action.Redo(grid);
    }
  }
}
