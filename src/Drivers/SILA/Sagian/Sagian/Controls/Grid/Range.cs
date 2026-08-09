
// Type: Sagian.Controls.Grid.Range




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public struct Range : IEnumerable
  {
    private int _Row;
    private int _Column;
    private int _RowCount;
    private int _ColumnCount;
    public static readonly Range Empty = new Range(0, 0, 0, 0);

    public int Row => this._Row;

    public int Column => this._Column;

    public int RowCount => this._RowCount;

    public int ColumnCount => this._ColumnCount;

    public Range(int row, int column, int rowCount, int columnCount)
    {
      if (row < 0)
        throw new ArgumentOutOfRangeException(nameof (row));
      if (column < 0)
        throw new ArgumentOutOfRangeException(nameof (column));
      if (rowCount < 0)
        throw new ArgumentOutOfRangeException(nameof (rowCount));
      if (columnCount < 0)
        throw new ArgumentOutOfRangeException(nameof (columnCount));
      this._Row = row;
      this._Column = column;
      this._RowCount = rowCount;
      this._ColumnCount = columnCount;
    }

    public Range(CellCoordinates coords, GridSize size)
      : this(coords.Row, coords.Column, size.Rows, size.Columns)
    {
    }

    public Range(int row, int column, GridSize size)
      : this(row, column, size.Rows, size.Columns)
    {
    }

    public Range(CellCoordinates coords, int rowCount, int columnCount)
      : this(coords.Row, coords.Column, rowCount, columnCount)
    {
    }

    public static Range FromTLBR(int firstRow, int firstColumn, int lastRow, int lastColumn) => new Range(firstRow, firstColumn, lastRow - firstRow + 1, lastColumn - firstColumn + 1);

    public static Range FromTwoPoints(int p1Row, int p1Column, int p2Row, int p2Column) => new Range(Math.Min(p1Row, p2Row), Math.Min(p1Column, p2Column), Math.Abs(p1Row - p2Row) + 1, Math.Abs(p1Column - p2Column) + 1);

    public int NumberOfCells => this.RowCount * this.ColumnCount;

    public int LastRow => this.Row + this.RowCount - 1;

    public int LastColumn => this.Column + this.ColumnCount - 1;

    public GridSize Size => new GridSize(this.RowCount, this.ColumnCount);

    public Rectangle ToRectangle() => new Rectangle(this.Column, this.Row, this.ColumnCount, this.RowCount);

    public bool Contains(int row, int col) => row >= this.Row && row < this.Row + this.RowCount && col >= this.Column && col < this.Column + this.ColumnCount;

    public bool Contains(Range subRange) => subRange.Row >= this.Row && subRange.LastRow <= this.LastRow && subRange.Column >= this.Column && subRange.LastColumn <= this.LastColumn;

    public bool IntersectsWith(Range range) => this.ToRectangle().IntersectsWith(range.ToRectangle());

    public override string ToString() => string.Format("[Row={0},Column={1}; RowCount={2},ColumnCount={3}]", (object) this.Row, (object) this.Column, (object) this.RowCount, (object) this.ColumnCount);

    public override bool Equals(object obj) => obj is Range range && this.Row == range.Row && this.Column == range.Column && this.RowCount == range.RowCount && this.ColumnCount == range.ColumnCount;

    public override int GetHashCode() => this.ToRectangle().GetHashCode();

    public static bool operator ==(Range r1, Range r2) => r1.Equals((object) r2);

    public static bool operator !=(Range r1, Range r2) => !r1.Equals((object) r2);

    public IEnumerator GetEnumerator() => (IEnumerator) new Range.CellCoordinateEnumerator(this);

    private class CellCoordinateEnumerator : IEnumerator
    {
      private Range _Owner;
      private int _Row = 0;
      private int _Column = -1;

      public CellCoordinateEnumerator(Range owner) => this._Owner = owner;

      public void Reset()
      {
        this._Row = 0;
        this._Column = -1;
      }

      public object Current => (object) new CellCoordinates(this._Row + this._Owner.Row, this._Column + this._Owner.Column);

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

    private class Tester : TestSet
    {
      public void TestIntersection()
      {
        Range range1 = new Range(0, 0, 5, 10);
        Range range2 = new Range(1, 1, 2, 2);
        TestSet.Assert(range1.IntersectsWith(range2));
        TestSet.Assert(range2.IntersectsWith(range1));
        TestSet.Assert(range1.Contains(range2));
        TestSet.Assert(!range2.Contains(range1));
        range1 = new Range(1, 1, 10, 10);
        range2 = new Range(1, 1, 10, 10);
        TestSet.Assert(range1.IntersectsWith(range2));
        TestSet.Assert(range2.IntersectsWith(range1));
        TestSet.Assert(range1.Contains(range2));
        TestSet.Assert(range2.Contains(range1));
        range1 = new Range(1, 1, 10, 10);
        range2 = new Range(10, 10, 1, 1);
        TestSet.Assert(range1.IntersectsWith(range2));
        TestSet.Assert(range2.IntersectsWith(range1));
        TestSet.Assert(range1.Contains(range2));
        TestSet.Assert(!range2.Contains(range1));
        range1 = new Range(1, 1, 10, 10);
        range2 = new Range(10, 10, 2, 1);
        TestSet.Assert(range1.IntersectsWith(range2));
        TestSet.Assert(range2.IntersectsWith(range1));
        TestSet.Assert(!range1.Contains(range2));
        TestSet.Assert(!range2.Contains(range1));
      }
    }
  }
}
