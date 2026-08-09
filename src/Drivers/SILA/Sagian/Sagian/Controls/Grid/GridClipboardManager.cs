
// Type: Sagian.Controls.Grid.GridClipboardManager




using System;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class GridClipboardManager
  {
    private GridCore _Core;

    public GridCore Core => this._Core;

    public event GridClipboardCancelEventHandler BeforePaste;

    public event GridClipboardEventHandler PasteAccepted;

    public event GridClipboardEventHandler AfterPaste;

    public event GridClipboardCancelEventHandler BeforeCopy;

    public event GridClipboardEventHandler AfterCopy;

    protected virtual void OnBeforePaste(GridClipboardCancelEventArgs e)
    {
      if (this.BeforePaste == null)
        return;
      this.BeforePaste((object) this, e);
    }

    protected virtual void OnBeforeCopy(GridClipboardCancelEventArgs e)
    {
      if (this.BeforeCopy == null)
        return;
      this.BeforeCopy((object) this, e);
    }

    protected virtual void OnAfterPaste(GridClipboardEventArgs e)
    {
      if (this.AfterPaste == null)
        return;
      this.AfterPaste((object) this, e);
    }

    protected virtual void OnAfterCopy(GridClipboardEventArgs e)
    {
      if (this.AfterCopy == null)
        return;
      this.AfterCopy((object) this, e);
    }

    protected virtual void OnPasteAccepted(GridClipboardEventArgs e)
    {
      if (this.PasteAccepted == null)
        return;
      this.PasteAccepted((object) this, e);
    }

    public GridClipboardManager(GridCore grid) => this._Core = grid;

    public virtual void CopyRange(Range range)
    {
      DataObject data = new DataObject();
      if (!this.CopyRangeToText(range, data))
        return;
      this.PushDataToClipboard(data);
    }

    public virtual void Paste(Cell startCell, Range selection)
    {
      IDataObject dataObject = Clipboard.GetDataObject();
      this.PasteText(startCell, selection, dataObject);
    }

    public void Copy()
    {
      if (!(this.Core.Selection != Range.Empty))
        return;
      this.CopyRange(this.Core.Selection);
    }

    public void Paste()
    {
      if (!(this.Core.ActiveCell != (Cell) null))
        return;
      this.Paste(this.Core.ActiveCell, this.Core.Selection);
    }

    protected virtual void PushDataToClipboard(DataObject data) => Clipboard.SetDataObject((object) data, true);

    protected virtual bool CopyRangeToText(Range range, DataObject data)
    {
      GridClipboardManager.TextMatrix data1 = GridClipboardManager.TextMatrix.FromRange(this.Core, range);
      GridClipboardCancelEventArgs e = new GridClipboardCancelEventArgs(data1, this.Core.Cells[range.Row, range.Column]);
      this.OnBeforeCopy(e);
      if (e.Cancel)
        return false;
      data.SetData(DataFormats.Text, (object) data1.ToTabDelimited());
      this.OnAfterCopy((GridClipboardEventArgs) e);
      return true;
    }

    protected virtual void PasteText(Cell startCell, Range selection, IDataObject data)
    {
      if (data == null || !data.GetDataPresent(DataFormats.Text))
        return;
      GridClipboardManager.TextMatrix textMatrix = GridClipboardManager.TextMatrix.Parse(data.GetData(DataFormats.Text) as string);
      GridClipboardCancelEventArgs e = new GridClipboardCancelEventArgs(textMatrix, startCell);
      this.OnBeforePaste(e);
      if (e.Cancel)
        return;
      this.OnPasteAccepted((GridClipboardEventArgs) e);
      if (textMatrix.Columns == 1 && textMatrix.Rows == 1 || startCell == (Cell) null)
        this.PasteSingleValue(textMatrix[0, 0], selection, startCell);
      else
        this.PasteMatrix(textMatrix, startCell);
      this.OnAfterPaste((GridClipboardEventArgs) e);
    }

    private bool ColumnIsVisible(int c) => c >= 0 && c < this.Core.Columns.Count && this.Core.Columns[c].Visible;

    private bool RowIsVisible(int r) => r >= 0 && r < this.Core.Rows.Count && this.Core.Rows[r].Visible;

    private void PasteMatrix(GridClipboardManager.TextMatrix matrix, Cell startCell)
    {
      int row1 = startCell.Row;
      for (int row2 = 0; row2 < matrix.Rows && row1 < this.Core.RowCount; ++row1)
      {
        if (this.RowIsVisible(row1))
        {
          int column1 = startCell.Column;
          for (int column2 = 0; column2 < matrix.Columns && column1 < this.Core.ColumnCount; ++column1)
          {
            if (this.ColumnIsVisible(column1))
            {
              if (this.Core.CoordinatesAreValid(row1, column1))
                this.PasteIntoCell(matrix[row2, column2], this.Core.Cells[row1, column1]);
              ++column2;
            }
          }
          ++row2;
        }
      }
    }

    private void PasteSingleValue(string value, Range selection, Cell startCell)
    {
      if (startCell != (Cell) null)
        this.PasteIntoCell(value, startCell);
      foreach (CellCoordinates coords in selection)
      {
        if (this.Core.CoordinatesAreValid(coords))
          this.PasteIntoCell(value, this.Core.Cells[coords]);
      }
    }

    private void PasteIntoCell(string text, Cell cell)
    {
      if (!cell.Renderer.CanPaste(cell))
        return;
      cell.Renderer.PasteText(cell, text);
    }

    public class TextMatrix
    {
      private int _Rows;
      private int _Columns;
      private string[,] _Text;

      public TextMatrix(int rows, int columns)
      {
        this._Rows = rows;
        this._Columns = columns;
        this._Text = new string[rows, columns];
      }

      public static int CountVisibleRows(GridCore grid, Range range)
      {
        int num = 0;
        for (int index = 0; index < range.RowCount; ++index)
        {
          if (grid.Rows[range.Row + index].Visible)
            ++num;
        }
        return num;
      }

      public static int CountVisibleColumns(GridCore grid, Range range)
      {
        int num = 0;
        for (int index = 0; index < range.ColumnCount; ++index)
        {
          if (grid.Columns[range.Column + index].Visible)
            ++num;
        }
        return num;
      }

      public static GridClipboardManager.TextMatrix FromRange(
        GridCore grid,
        Range range)
      {
        GridClipboardManager.TextMatrix textMatrix = new GridClipboardManager.TextMatrix(GridClipboardManager.TextMatrix.CountVisibleRows(grid, range), GridClipboardManager.TextMatrix.CountVisibleColumns(grid, range));
        int row1 = range.Row;
        for (int row2 = 0; row2 < textMatrix.Rows && row1 < grid.RowCount; ++row1)
        {
          if (grid.Rows[row1].Visible)
          {
            int column1 = range.Column;
            for (int column2 = 0; column2 < textMatrix.Columns && column1 < grid.ColumnCount; ++column1)
            {
              if (grid.Columns[column1].Visible)
              {
                textMatrix[row2, column2] = grid.Cells[row1, column1].Text.TrimEnd();
                ++column2;
              }
            }
            ++row2;
          }
        }
        return textMatrix;
      }

      public static GridClipboardManager.TextMatrix Parse(string buffer)
      {
        buffer = buffer.Replace("\r", "");
        if (buffer.EndsWith("\n"))
          buffer = buffer.Substring(0, buffer.Length - 1);
        string[] strArray1 = buffer.Split('\n');
        if (strArray1.Length == 0)
          return new GridClipboardManager.TextMatrix(0, 0);
        int length = strArray1.Length;
        int columns = GridClipboardManager.TextMatrix.CountChars(strArray1[0], '\t') + 1;
        GridClipboardManager.TextMatrix textMatrix = new GridClipboardManager.TextMatrix(length, columns);
        for (int row = 0; row < length; ++row)
        {
          string[] strArray2 = strArray1[row].Split('\t');
          for (int column = 0; column < columns; ++column)
            textMatrix[row, column] = column >= strArray2.Length ? "" : strArray2[column];
        }
        return textMatrix;
      }

      private static int CountChars(string s, char c)
      {
        int num1 = 0;
        foreach (int num2 in s)
        {
          if (num2 == (int) c)
            ++num1;
        }
        return num1;
      }

      public int Rows => this._Rows;

      public int Columns => this._Columns;

      public string this[int row, int column]
      {
        get => this._Text[row, column];
        set => this._Text[row, column] = value;
      }

      public string ToTabDelimited()
      {
        StringBuilder stringBuilder = new StringBuilder();
        for (int row = 0; row < this.Rows; ++row)
        {
          for (int column = 0; column < this.Columns; ++column)
          {
            stringBuilder.Append(this[row, column]);
            if (column != this.Columns - 1)
              stringBuilder.Append('\t');
          }
          if (row != this.Rows - 1)
            stringBuilder.Append(Environment.NewLine);
        }
        return stringBuilder.ToString();
      }
    }
  }
}
