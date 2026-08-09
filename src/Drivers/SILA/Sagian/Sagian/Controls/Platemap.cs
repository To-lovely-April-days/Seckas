
// Type: Sagian.Controls.Platemap




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Serializable]
  public class Platemap : IEnumerable
  {
    private BitArray _wells;
    private int _cols;
    private int _rows;
    private int _updateCount = 0;

    public Platemap()
      : this(8, 12)
    {
    }

    public Platemap(int rows, int cols)
    {
      if (rows < 0)
        throw new ArgumentOutOfRangeException(nameof (rows), (object) rows, "Row count cannot be negative.");
      if (cols < 0)
        throw new ArgumentOutOfRangeException(nameof (cols), (object) rows, "Column count cannot be negative.");
      this._rows = rows;
      this._cols = cols;
      this._wells = new BitArray(this._rows * this._cols);
    }

    public Platemap(Platemap platemap)
      : this(platemap.Rows, platemap.Columns)
    {
      this._wells = new BitArray(platemap._wells);
    }

    public void Copy(Platemap platemap)
    {
      Platemap.ValidateSizes(this, platemap);
      Platemap platemap1 = new Platemap(this);
      this._wells = new BitArray(platemap._wells);
      Platemap platemap2 = platemap1 ^ this;
      this.OnChanged();
    }

    public bool ContentsEqual(Platemap platemap)
    {
      if (platemap._wells == null || this._wells == null || platemap._rows != this._rows || platemap._cols != this._cols)
        return false;
      int index = 0;
      foreach (bool well in this._wells)
      {
        if (platemap._wells[index] != well)
          return false;
        ++index;
      }
      return true;
    }

    public bool ValidRegion(ref Rectangle wellRegion)
    {
      if (wellRegion.Width < 0)
      {
        int num = -wellRegion.Width;
        wellRegion.X = wellRegion.Right;
        wellRegion.Width = num;
      }
      if (wellRegion.Height < 0)
      {
        int num = -wellRegion.Height;
        wellRegion.Y = wellRegion.Bottom;
        wellRegion.Height = num;
      }
      return wellRegion.Left >= 0 && wellRegion.Right < this._cols && wellRegion.Top >= 0 && wellRegion.Bottom < this._rows;
    }

    public bool WellsSelected(Rectangle wellRegion)
    {
      if (!this.ValidRegion(ref wellRegion))
        return false;
      for (int top = wellRegion.Top; top <= wellRegion.Bottom; ++top)
      {
        for (int left = wellRegion.Left; left <= wellRegion.Right; ++left)
        {
          if (!this[top, left])
            return false;
        }
      }
      return true;
    }

    public bool WellsSelected(Platemap platemap)
    {
      if (platemap._wells == null || this._wells == null || platemap._rows != this._rows || platemap._cols != this._cols)
        return false;
      int index = 0;
      foreach (bool well in platemap._wells)
      {
        if (well && !this._wells[index])
          return false;
        ++index;
      }
      return true;
    }

    public void BeginUpdate() => ++this._updateCount;

    public void EndUpdate()
    {
      if (this._updateCount <= 0)
        return;
      --this._updateCount;
    }

    public bool Updating => this._updateCount > 0;

    public override string ToString()
    {
      if (this.IsEmpty)
        return "Empty";
      if (this.IsFull)
        return "Full";
      ArrayList arrayList = new ArrayList();
      for (int index = 0; index < this._rows; ++index)
      {
        if (this.RowSelected(index))
        {
          arrayList.Add((object) ("Row " + PlateCoordinate.RowLabel(index)));
        }
        else
        {
          int column = -1;
          for (int Col = 0; Col < this._cols; ++Col)
          {
            if (this[index, Col])
            {
              if (column < 0)
                column = Col;
            }
            else if (column >= 0)
            {
              if (Col - 1 > column)
                arrayList.Add((object) string.Format("{0}-{1}", (object) PlateCoordinate.WellToLabel(index, column), (object) PlateCoordinate.WellToLabel(index, Col - 1)));
              else
                arrayList.Add((object) PlateCoordinate.WellToLabel(index, column));
              column = -1;
            }
          }
          if (column >= 0)
          {
            if (this._cols - 1 > column)
              arrayList.Add((object) string.Format("{0}-{1}", (object) PlateCoordinate.WellToLabel(index, column), (object) PlateCoordinate.WellToLabel(index, this._cols - 1)));
            else
              arrayList.Add((object) PlateCoordinate.WellToLabel(index, column));
          }
        }
      }
      return string.Join(",", (string[]) arrayList.ToArray(typeof (string)));
    }

    public bool Select(Rectangle wellRegion, bool selected)
    {
      if (!this.ValidRegion(ref wellRegion))
        return false;
      for (int top = wellRegion.Top; top <= wellRegion.Bottom; ++top)
      {
        for (int left = wellRegion.Left; left <= wellRegion.Right; ++left)
          this[top, left] = selected;
      }
      return true;
    }

    public bool SelectRow(int row, bool selected)
    {
      if (row < 0 || row >= this._rows)
        return false;
      for (int Col = 0; Col < this._cols; ++Col)
        this[row, Col] = selected;
      return true;
    }

    public bool SelectColumn(int column, bool selected)
    {
      if (column < 0 || column >= this._cols)
        return false;
      for (int Row = 0; Row < this._rows; ++Row)
        this[Row, column] = selected;
      return true;
    }

    public void SelectAll(bool selected)
    {
      if (this.Updating)
      {
        this._wells.SetAll(selected);
      }
      else
      {
        if (selected)
        {
          Platemap platemap1 = !this;
        }
        else
        {
          Platemap platemap2 = new Platemap(this);
        }
        this._wells.SetAll(selected);
        this.OnChanged();
      }
    }

    public void Clear() => this.SelectAll(false);

    public bool IsEmpty
    {
      get
      {
        foreach (bool well in this._wells)
        {
          if (well)
            return false;
        }
        return true;
      }
    }

    public bool IsFull
    {
      get
      {
        foreach (bool well in this._wells)
        {
          if (!well)
            return false;
        }
        return true;
      }
    }

    public bool ColumnSelected(int column) => column >= 0 && column < this._cols && this.WellsSelected(this.SafeWellRegion(0, column, this._rows - 1, column));

    public bool RowSelected(int row) => row >= 0 && row < this._rows && this.WellsSelected(this.SafeWellRegion(row, 0, row, this._cols - 1));

    public Rectangle SafeWellRegion(int startRow, int startCol, int endRow, int endCol)
    {
      if (endRow < 0)
        endRow = 0;
      if (endCol < 0)
        endCol = 0;
      if (startRow < 0)
      {
        startRow = 0;
        endRow = this._rows - 1;
      }
      if (startCol < 0)
      {
        startCol = 0;
        endCol = this._cols - 1;
      }
      if (startCol > endCol)
      {
        int num = startCol;
        startCol = endCol;
        endCol = num;
      }
      if (startRow > endRow)
      {
        int num = startRow;
        startRow = endRow;
        endRow = num;
      }
      startRow = Math.Min(startRow, this._rows - 1);
      endRow = Math.Min(endRow, this._rows - 1);
      startCol = Math.Min(startCol, this._cols - 1);
      endCol = Math.Min(endCol, this._cols - 1);
      return new Rectangle(startCol, startRow, endCol - startCol, endRow - startRow);
    }

    public IEnumerator GetEnumerator() => this.SelectedWells.GetEnumerator();

    public static bool LabelToWell(string label, out int row, out int col) => PlateCoordinate.LabelToWell(label, out row, out col);

    public int LabelToIndex(string label) => PlateCoordinate.LabelToIndex(label, this._cols);

    public string WellToLabel(int row, int col)
    {
      this.Validate(row, col);
      return PlateCoordinate.WellToLabel(row, col);
    }

    public string IndexToLabel(int index) => PlateCoordinate.IndexToLabel(index, this.Columns);

    public bool IndexToWell(int index, out int row, out int col) => PlateCoordinate.IndexToWell(index, this._rows, this._cols, out row, out col);

    internal void Validate(int row, int col)
    {
      if (row < 0 || row >= this._rows)
        throw new ArgumentException(string.Format("row must be between 0 and {0}", (object) (this._rows - 1)), nameof (row));
      if (col < 0 || col >= this._cols)
        throw new ArgumentException(string.Format("col must be between 0 and {0}", (object) (this._cols - 1)), nameof (col));
    }

    internal static void ValidateSizes(Platemap p1, Platemap p2)
    {
      if (p1.Rows != p2.Rows || p1.Columns != p2.Columns)
        throw new ArgumentException(string.Format("Platemaps must be in the same format to combine. ({0}x{1}) != ({2},{3})", (object) p1.Rows, (object) p2.Rows, (object) p1.Columns, (object) p2.Columns));
    }

    protected void OnChanged()
    {
      if (this.Updating || this.Changed == null)
        return;
      this.Changed((object) this, EventArgs.Empty);
    }

    public static Platemap operator &(Platemap p1, Platemap p2)
    {
      Platemap.ValidateSizes(p1, p2);
      Platemap platemap = new Platemap(p1);
      platemap._wells.And(p2._wells);
      return platemap;
    }

    public static Platemap operator |(Platemap p1, Platemap p2)
    {
      Platemap.ValidateSizes(p1, p2);
      Platemap platemap = new Platemap(p1);
      platemap._wells.Or(p2._wells);
      return platemap;
    }

    public static Platemap operator ^(Platemap p1, Platemap p2)
    {
      Platemap.ValidateSizes(p1, p2);
      Platemap platemap = new Platemap(p1);
      platemap._wells.Xor(p2._wells);
      return platemap;
    }

    public static Platemap operator !(Platemap p1)
    {
      Platemap platemap = new Platemap(p1);
      platemap._wells.Not();
      return platemap;
    }

    public bool this[int Index]
    {
      get => this._wells[Index];
      set
      {
        if (value == this._wells[Index])
          return;
        this._wells[Index] = value;
        this.OnChanged();
      }
    }

    public bool this[int Row, int Col]
    {
      get
      {
        this.Validate(Row, Col);
        return this._wells[Row * this._cols + Col];
      }
      set
      {
        this.Validate(Row, Col);
        this[Row * this._cols + Col] = value;
      }
    }

    public bool this[PlateCoordinate coord]
    {
      get => this[coord.Row, coord.Column];
      set => this[coord.Row, coord.Column] = value;
    }

    public int Columns => this._cols;

    public int Rows => this._rows;

    public int Count
    {
      get
      {
        int count = 0;
        foreach (bool well in this._wells)
        {
          if (well)
            ++count;
        }
        return count;
      }
    }

    public PlateCoordinate[] SelectedWells
    {
      get
      {
        PlateCoordinate[] selectedWells = new PlateCoordinate[this.Count];
        int index1 = 0;
        for (int index2 = 0; index2 < this._rows * this._cols; ++index2)
        {
          if (this._wells[index2])
          {
            selectedWells[index1] = new PlateCoordinate(index2 / this._cols, index2 % this._cols);
            ++index1;
          }
        }
        return selectedWells;
      }
    }

    [field: NonSerialized]
    public event EventHandler Changed;
  }
}
