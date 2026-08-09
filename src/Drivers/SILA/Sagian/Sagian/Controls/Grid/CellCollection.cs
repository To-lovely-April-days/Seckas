
// Type: Sagian.Controls.Grid.CellCollection




using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  public class CellCollection : CollectionBase
  {
    public CellCollection()
    {
    }

    public CellCollection(params Cell[] data) => this.InnerList.AddRange((ICollection) data);

    public Cell this[int index]
    {
      get => (Cell) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(Cell cell) => this.List.Add((object) cell);

    public void Remove(Cell cell) => this.List.Remove((object) cell);

    public int IndexOf(Cell cell) => this.List.IndexOf((object) cell);

    public bool Contains(Cell cell) => this.List.Contains((object) cell);

    protected override void OnValidate(object value)
    {
      base.OnValidate(value);
      if ((object) (value as Cell) == null)
        throw new Exception("CellCollection can only contain objects of type Cell");
    }
  }
}
