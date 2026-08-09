
// Type: Sagian.Controls.Grid.CellCollection2D




using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  public class CellCollection2D : ICollection, IEnumerable
  {
    private Cell[,] _Array;
    public static readonly CellCollection2D Empty = new CellCollection2D(0, 0);
    private int _RowCount;
    private int _ColumnCount;

    public CellCollection2D(int rows, int columns)
    {
      this._Array = new Cell[rows, columns];
      this._RowCount = rows;
      this._ColumnCount = columns;
    }

    public CellCollection2D(GridSize size)
      : this(size.Rows, size.Columns)
    {
    }

    public Cell this[int row, int column]
    {
      get
      {
        this.ValidateCoordinates(row, column);
        return this._Array[row, column];
      }
      set
      {
        this.ValidateCoordinates(row, column);
        this._Array[row, column] = value;
      }
    }

    public int RowCount => this._RowCount;

    public int ColumnCount => this._ColumnCount;

    public CellCollection2D GetSubset(Range range)
    {
      this.ValidateCoordinates(range.Row, range.Column);
      this.ValidateCoordinates(range.LastRow, range.LastColumn);
      CellCollection2D subset = new CellCollection2D(range.Size);
      for (int row = 0; row < range.RowCount; ++row)
      {
        for (int column = 0; column < range.RowCount; ++column)
          subset[row, column] = this[row + range.Row, column + range.Column];
      }
      return subset;
    }

    public bool IsSynchronized => this._Array.IsSynchronized;

    public int Count => this._RowCount * this._ColumnCount;

    public void CopyTo(Array array, int index)
    {
      for (int row = 0; row < this.RowCount; ++row)
      {
        for (int column = 0; column < this.ColumnCount; ++column)
        {
          array.SetValue((object) this[row, column], index);
          ++index;
        }
      }
    }

    protected void ValidateCoordinates(int row, int column)
    {
      if (row < 0 || row >= this.RowCount)
        throw new ArgumentOutOfRangeException(nameof (row));
      if (column < 0 || column >= this.ColumnCount)
        throw new ArgumentOutOfRangeException(nameof (column));
    }

    public object SyncRoot => this._Array.SyncRoot;

    public IEnumerator GetEnumerator() => (IEnumerator) new CellCollection2D.CellCollection2DEnumerator(this);

    public class CellCollection2DEnumerator : IEnumerator
    {
      private CellCollection2D _Owner;
      private int _Row = 0;
      private int _Column = -1;

      public CellCollection2DEnumerator(CellCollection2D owner) => this._Owner = owner;

      public void Reset()
      {
        this._Row = 0;
        this._Column = -1;
      }

      public object Current => (object) this._Owner[this._Row, this._Column];

      public bool MoveNext()
      {
        ++this._Column;
        if (this._Column >= this._Owner.ColumnCount)
        {
          ++this._Row;
          this._Column = 0;
        }
        return this._Row < this._Owner.RowCount && this._Column < this._Owner.ColumnCount;
      }
    }
  }
}
