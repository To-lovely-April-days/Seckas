
// Type: Sagian.Controls.Grid.RangeList




using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class RangeList : CollectionBase
  {
    public Range this[int index]
    {
      get => (Range) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(Range range) => this.List.Add((object) range);

    public void Remove(Range range) => this.List.Remove((object) range);

    public bool Contains(Range range) => this.List.Contains((object) range);

    public int IndexOf(Range range) => this.List.IndexOf((object) range);
  }
}
