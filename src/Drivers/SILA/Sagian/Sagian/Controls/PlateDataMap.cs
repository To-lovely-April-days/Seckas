
// Type: Sagian.Controls.PlateDataMap




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PlateDataMap
  {
    private Hashtable _wellData;
    private int _rows = 8;
    private int _cols = 12;

    public PlateDataMap() => this._wellData = new Hashtable();

    public PlateDataMap(int rows, int columns)
      : this()
    {
      this._rows = rows;
      this._cols = columns;
    }

    public void Fill(object value)
    {
      for (int row = 0; row < this._rows; ++row)
      {
        for (int column = 0; column < this._cols; ++column)
          this[row, column] = value;
      }
    }

    public Platemap EmptyWells => !this.FilledWells;

    public Platemap FilledWells
    {
      get
      {
        Platemap filledWells = new Platemap(this._rows, this._cols);
        for (int index1 = 0; index1 < this._rows; ++index1)
        {
          for (int index2 = 0; index2 < this._cols; ++index2)
            filledWells[index1, index2] = this.ContainsCell(index1, index2);
        }
        return filledWells;
      }
    }

    public object this[int row, int column]
    {
      get => this._wellData[(object) PlateCoordinate.WellToLabel(row, column)];
      set => this._wellData[(object) PlateCoordinate.WellToLabel(row, column)] = value;
    }

    public object this[string key] => this._wellData[(object) key];

    public bool ContainsCell(int row, int column) => this._wellData.ContainsKey((object) PlateCoordinate.WellToLabel(row, column));

    public bool ContainsValue(object value) => this._wellData.ContainsValue(value);

    public int Rows => this._rows;

    public int Columns => this._cols;

    public ICollection Keys => this._wellData.Keys;

    public ICollection Values => this._wellData.Values;

    public void Clear() => this._wellData.Clear();
  }
}
