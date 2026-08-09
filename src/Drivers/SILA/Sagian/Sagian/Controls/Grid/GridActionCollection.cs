
// Type: Sagian.Controls.Grid.GridActionCollection




using System.Collections;

namespace Sagian.Controls.Grid
{
  public class GridActionCollection : CollectionBase
  {
    public GridAction this[int index]
    {
      get => (GridAction) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(GridAction action) => this.List.Add((object) action);

    public void AddRange(params GridAction[] actions)
    {
      foreach (GridAction action in actions)
        this.Add(action);
    }

    public void AddRange(GridActionCollection c)
    {
      foreach (GridAction action in (CollectionBase) c)
        this.Add(action);
    }

    public void Remove(GridAction action) => this.List.Remove((object) action);
  }
}
