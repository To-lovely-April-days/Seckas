
// Type: Sagian.Controls.Grid.RangeSet




using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class RangeSet : ICollection, IEnumerable
  {
    private Hashtable Table = new Hashtable();

    public void Add(Range range)
    {
      for (int row = range.Row; row <= range.LastRow; ++row)
      {
        for (int column = range.Column; column <= range.LastColumn; ++column)
          this.Table[(object) new CellCoordinates(row, column)] = (object) null;
      }
    }

    public void Remove(Range range)
    {
      for (int row = range.Row; row <= range.LastRow; ++row)
      {
        for (int column = range.Column; column <= range.LastColumn; ++column)
          this.Table.Remove((object) new CellCoordinates(row, column));
      }
    }

    public bool Contains(Range range)
    {
      for (int row = range.Row; row <= range.LastRow; ++row)
      {
        for (int column = range.Column; column <= range.LastColumn; ++column)
        {
          if (!this.Table.ContainsKey((object) new CellCoordinates(row, column)))
            return false;
        }
      }
      return true;
    }

    public void Add(int row, int column) => this.Add(new CellCoordinates(row, column));

    public void Add(CellCoordinates coord) => this.Table[(object) coord] = (object) null;

    public void Add(CellCoordinates[] coords)
    {
      foreach (CellCoordinates coord in coords)
        this.Add(coord);
    }

    public void Remove(int row, int column) => this.Remove(new CellCoordinates(row, column));

    public void Remove(CellCoordinates coord) => this.Table.Remove((object) coord);

    public void Remove(CellCoordinates[] coords)
    {
      foreach (CellCoordinates coord in coords)
        this.Remove(coord);
    }

    public bool Contains(int row, int column) => this.Contains(new CellCoordinates(row, column));

    public bool Contains(CellCoordinates coord) => this.Table.ContainsKey((object) coord);

    public IEnumerator GetEnumerator() => this.Table.Keys.GetEnumerator();

    public bool IsSynchronized => this.Table.IsSynchronized;

    public int Count => this.Table.Count;

    public void CopyTo(Array array, int index) => this.Table.Keys.CopyTo(array, index);

    public object SyncRoot => this.Table.SyncRoot;
  }
}
