
// Type: Sagian.Controls.Grid.IntegerCollection




using System.Collections;

namespace Sagian.Controls.Grid
{
  public class IntegerCollection : CollectionBase
  {
    public IntegerCollection()
    {
    }

    public IntegerCollection(params int[] values) => this.AddRange(values);

    public int this[int index]
    {
      get => (int) this.List[index];
      set => this.List[index] = (object) value;
    }

    public bool Contains(int x) => this.List.Contains((object) x);

    public void Add(int x) => this.List.Add((object) x);

    public void Remove(int x) => this.List.Remove((object) x);

    public int IndexOf(int x) => this.List.IndexOf((object) x);

    public void AddRange(params int[] values) => this.InnerList.AddRange((ICollection) values);
  }
}
