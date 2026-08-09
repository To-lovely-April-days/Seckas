
// Type: Sagian.Controls.PlateCoordinate




using Sagian.TestingFramework;
using System;
using System.Text;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Serializable]
  public struct PlateCoordinate
  {
    private int _Row;
    private int _Column;
    public static readonly PlateCoordinate Empty = new PlateCoordinate(0, 0);

    public int Row
    {
      get => this._Row;
      set => this._Row = value;
    }

    public int Column
    {
      get => this._Column;
      set => this._Column = value;
    }

    public PlateCoordinate(int row, int column)
    {
      this._Row = row;
      this._Column = column;
    }

    public override string ToString() => PlateCoordinate.WellToLabel(this.Row, this.Column);

    public static PlateCoordinate Parse(string s)
    {
      int row;
      int column;
      if (PlateCoordinate.LabelToWell(s, out row, out column))
        return new PlateCoordinate(row, column);
      throw new ArgumentException(string.Format("Illegal PlateCoordinate format: '{0}'", (object) s), nameof (s));
    }

    public static bool LabelToWell(string label, out int row, out int column)
    {
      row = 0;
      column = 0;
      char ch = char.MinValue;
      bool flag = true;
      label = label.ToUpper();
      label.Trim();
      for (int index = 0; index < label.Length; ++index)
      {
        char c = label[index];
        if (flag && char.IsNumber(c))
          flag = false;
        if (flag)
        {
          if (!char.IsLetter(c) || ch != char.MinValue && (int) c != (int) ch)
            return false;
          if (ch == char.MinValue)
          {
            row = (int) c - 65;
            ch = c;
          }
          else
            row += 26;
        }
        else
        {
          if (!char.IsNumber(c))
            return false;
          column = column * 10 + (int) char.GetNumericValue(c);
        }
      }
      return true;
    }

    public static string RowLabel(int row)
    {
      StringBuilder stringBuilder = new StringBuilder();
      char ch = Convert.ToChar((int) Convert.ToInt16('A') + row % 26);
      for (int index = 0; index <= row / 26; ++index)
        stringBuilder.Append(ch);
      return stringBuilder.ToString();
    }

    public static string WellToLabel(int row, int column) => PlateCoordinate.WellToLabel(row, column, false);

    public static string WellToLabel(int row, int column, bool leadingZero)
    {
      StringBuilder stringBuilder = new StringBuilder();
      char ch = Convert.ToChar((int) Convert.ToInt16('A') + row % 26);
      for (int index = 0; index <= row / 26; ++index)
        stringBuilder.Append(ch);
      if (column < 9 && leadingZero)
        stringBuilder.Append('0');
      stringBuilder.Append(column + 1);
      return stringBuilder.ToString();
    }

    public static int LabelToIndex(string label, int columns)
    {
      int row;
      int column;
      return PlateCoordinate.LabelToWell(label, out row, out column) ? row * columns + column : -1;
    }

    public static string IndexToLabel(int index, int columns) => PlateCoordinate.WellToLabel(index / columns, index % columns);

    public static bool IndexToWell(int index, int rows, int columns, out int row, out int column)
    {
      if (index < 0 || index >= rows * columns)
      {
        row = -1;
        column = -1;
        return false;
      }
      row = index % columns;
      column = index - row * columns;
      return true;
    }

    public static int WellToIndex(int columns, int row, int column) => row * columns + column;
  }
}
