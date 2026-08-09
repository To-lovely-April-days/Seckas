 

using Sagian.TestingFramework;
using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Sagian.IO
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class CommaSeparatedValuesFile
  {
    private ArrayList Rows = new ArrayList();
    private Hashtable Headers = new Hashtable();
    private char _SeparatorCharacter = ',';
    private bool _CaseSensitiveHeaders = false;

    public char SeparatorCharacter
    {
      get => this._SeparatorCharacter;
      set => this._SeparatorCharacter = value;
    }

    public bool CaseSensitiveHeaders
    {
      get => this._CaseSensitiveHeaders;
      set
      {
        this._CaseSensitiveHeaders = value;
        this.RebuildHeaderCache();
      }
    }

    public CSVRow this[int row]
    {
      get
      {
        this.AddRowsToFill(row);
        return (CSVRow) this.Rows[row];
      }
      set
      {
        if (row < this.Rows.Count)
          ((CSVRow) this.Rows[row]).SetOwner((CommaSeparatedValuesFile) null);
        this.AddRowsToFill(row - 1);
        if (row == this.Rows.Count)
          this.Rows.Add((object) value);
        else
          this.Rows[row] = (object) value;
        value.SetOwner(this);
      }
    }

    public string this[int row, int col]
    {
      get => this[row][col];
      set => this[row][col] = value;
    }

    public string this[int row, string colName]
    {
      get
      {
        int columnFromHeader = this.GetColumnFromHeader(colName);
        return columnFromHeader >= 0 ? this[row, columnFromHeader] : string.Empty;
      }
      set
      {
        int col = this.GetColumnFromHeader(colName);
        if (col < 0)
          col = this.AddColumn(colName);
        this[row, col] = value;
      }
    }

    public int RowCount => this.Rows.Count;

    public int NonEmptyCellCount
    {
      get
      {
        int nonEmptyCellCount = 0;
        foreach (CSVRow row in this.Rows)
          nonEmptyCellCount += row.NonEmptyCount;
        return nonEmptyCellCount;
      }
    }

    public void AddRow(CSVRow row) => this.Rows.Add((object) row);

    public int AddColumn(string name)
    {
      int num1 = 0;
      foreach (int num2 in (IEnumerable) this.Headers.Values)
        num1 = Math.Max(num1, num2 + 1);
      this[0, num1] = name;
      return num1;
    }

    public int GetColumnFromHeader(string header) => this.Headers.ContainsKey((object) this.CaseSensitizeHeader(header)) ? (int) this.Headers[(object) this.CaseSensitizeHeader(header)] : -1;

    public void SaveToFile(string filename)
    {
      using (StreamWriter writer = new StreamWriter(filename))
        this.Save((TextWriter) writer);
    }

    public void Save(TextWriter writer)
    {
      foreach (CSVRow row in this.Rows)
      {
        int num = 0;
        foreach (string cell in (CollectionBase) row)
        {
          if (num != 0)
            writer.Write(this.SeparatorCharacter);
          writer.Write(this.Quotize(cell));
          ++num;
        }
        writer.WriteLine();
      }
    }

    public static CommaSeparatedValuesFile LoadFromFile(string filename)
    {
      using (StreamReader reader = new StreamReader(filename))
        return CommaSeparatedValuesFile.Load((TextReader) reader);
    }

    public static CommaSeparatedValuesFile Load(string csvText)
    {
      using (StringReader reader = new StringReader(csvText))
        return CommaSeparatedValuesFile.Load((TextReader) reader);
    }

    public static CommaSeparatedValuesFile Load(TextReader reader)
    {
      CommaSeparatedValuesFile separatedValuesFile = new CommaSeparatedValuesFile();
      separatedValuesFile.Parse(reader.ReadToEnd());
      return separatedValuesFile;
    }

    private string Quotize(string cell)
    {
      if (cell.IndexOfAny(new char[4]
      {
        '\r',
        '\n',
        this.SeparatorCharacter,
        '"'
      }) < 0)
        return cell;
      StringBuilder stringBuilder = new StringBuilder("\"");
      foreach (char ch in cell)
      {
        if (ch == '"')
          stringBuilder.Append("\"\"");
        else
          stringBuilder.Append(ch);
      }
      stringBuilder.Append("\"");
      return stringBuilder.ToString();
    }

    public override bool Equals(object obj) => obj is CommaSeparatedValuesFile ? this.Equals((CommaSeparatedValuesFile) obj, true) : base.Equals(obj);

    public bool Equals(CommaSeparatedValuesFile csv, bool caseSensitive)
    {
      if (csv.RowCount != this.RowCount)
        return false;
      for (int row = 0; row < this.RowCount; ++row)
      {
        int num = Math.Max(this[row].Count, csv[row].Count);
        for (int col = 0; col < num; ++col)
        {
          if (string.Compare(this[row, col], csv[row, col], !caseSensitive) != 0)
            return false;
        }
      }
      return true;
    }

    public override int GetHashCode() => base.GetHashCode();

    private void AddRowsToFill(int index)
    {
      while (index >= this.Rows.Count)
        this.Rows.Add((object) new CSVRow(this));
    }

    internal void OnCellChanged(CSVRow row, int column)
    {
      if (row != this[0])
        return;
      this.Headers[(object) this.CaseSensitizeHeader(row[column])] = (object) column;
    }

    private string CaseSensitizeHeader(string h) => !this.CaseSensitiveHeaders ? h.ToLower() : h;

    private void RebuildHeaderCache()
    {
      this.Headers.Clear();
      for (int col = 0; col < this[0].Count; ++col)
        this.Headers[(object) this.CaseSensitizeHeader(this[0, col])] = (object) col;
    }

    internal void Parse(string text) => this.Parse(text, this.SeparatorCharacter);

    internal void Parse(string text, char delimiter)
    {
      char ch = '"';
      if ((int) delimiter == (int) ch)
        throw new ArgumentException("The CSV delimiter cannot be a double quote", nameof (delimiter));
      StringBuilder stringBuilder = new StringBuilder("");
      bool flag = false;
      CSVRow row = new CSVRow(this);
      this.AddRow(row);
      int index1 = 0;
      for (int index2 = 0; index2 < text.Length; ++index2)
      {
        if ((int) text[index2] == (int) ch)
        {
          if (flag)
          {
            if (index2 < text.Length - 1)
            {
              if ((int) text[index2 + 1] == (int) ch)
              {
                stringBuilder.Append(text[index2]);
                ++index2;
              }
              else
                flag = false;
            }
            else
              flag = false;
          }
          else
            flag = true;
        }
        else if (flag)
          stringBuilder.Append(text[index2]);
        else if (text[index2] != '\r')
        {
          if (text[index2] == '\n')
          {
            row.Add(stringBuilder.ToString());
            row = new CSVRow(this);
            this.AddRow(row);
            stringBuilder.Length = 0;
            ++index1;
          }
          else if ((int) text[index2] == (int) delimiter)
          {
            row.Add(stringBuilder.ToString());
            stringBuilder.Length = 0;
          }
          else
            stringBuilder.Append(text[index2]);
        }
      }
      if (stringBuilder.Length > 0)
        row.Add(stringBuilder.ToString());
      if (row.Count != 0)
        return;
      this.Rows.RemoveAt(index1);
    }

    private class Testing : TestSet
    {
      protected static CommaSeparatedValuesFile WriteAndReadBack(
        CommaSeparatedValuesFile csv)
      {
        StringBuilder sb = new StringBuilder();
        using (StringWriter writer = new StringWriter(sb))
          csv.Save((TextWriter) writer);
        using (StringReader reader = new StringReader(sb.ToString()))
          return CommaSeparatedValuesFile.Load((TextReader) reader);
      }

      protected static void TestReadWriteInvariant(CommaSeparatedValuesFile csv)
      {
        CommaSeparatedValuesFile csv1 = CommaSeparatedValuesFile.Testing.WriteAndReadBack(csv);
        if (!csv.Equals(csv1, true))
          throw new Exception("Parsed results do not match original values");
      }

      protected static CommaSeparatedValuesFile RunTest(string csvString)
      {
        CommaSeparatedValuesFile csv = CommaSeparatedValuesFile.Load(csvString);
        CommaSeparatedValuesFile.Testing.TestReadWriteInvariant(csv);
        return csv;
      }

      public void Test1()
      {
        CommaSeparatedValuesFile separatedValuesFile = CommaSeparatedValuesFile.Testing.RunTest("a,b,c\r\nA,B,C\r\n1,2,3\r\n");
        TestSet.Assert(separatedValuesFile[0, 0] == "a");
        TestSet.Assert(separatedValuesFile[0, 1] == "b");
        TestSet.Assert(separatedValuesFile[0, 2] == "c");
        TestSet.Assert(separatedValuesFile[1, 0] == "A");
        TestSet.Assert(separatedValuesFile[1, 1] == "B");
        TestSet.Assert(separatedValuesFile[1, 2] == "C");
        TestSet.Assert(separatedValuesFile[2, 0] == "1");
        TestSet.Assert(separatedValuesFile[2, 1] == "2");
        TestSet.Assert(separatedValuesFile[2, 2] == "3");
      }

      public void Test2()
      {
        CommaSeparatedValuesFile separatedValuesFile = CommaSeparatedValuesFile.Testing.RunTest("\"foo,bar\",\"\"\"foo,bar\"\"\"\r\n\"1,2,3\",\"\"\"\"\"\"\"\"\"\"\"\"");
        TestSet.Assert(separatedValuesFile[0, 0] == "foo,bar");
        TestSet.Assert(separatedValuesFile[0, 1] == "\"foo,bar\"");
        TestSet.Assert(separatedValuesFile[1, 0] == "1,2,3");
        TestSet.Assert(separatedValuesFile[1, 1] == "\"\"\"\"\"");
      }

      public void Test3() => TestSet.Assert(CommaSeparatedValuesFile.Testing.RunTest(",,,,,a\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\nb,,,,,text\r\n")[9, 5] == "text");

      public void Test4()
      {
        CommaSeparatedValuesFile separatedValuesFile = CommaSeparatedValuesFile.Testing.RunTest("\"this cell has\nmultiple lines\nof text\",this cell has one line of text\r\nthis cell has 1 line of text");
        TestSet.Assert(separatedValuesFile[0, 0] == "this cell has\nmultiple lines\nof text");
        TestSet.Assert(separatedValuesFile[0, 1] == "this cell has one line of text");
        TestSet.Assert(separatedValuesFile[1, 0] == "this cell has 1 line of text");
      }
    }
  }
}
