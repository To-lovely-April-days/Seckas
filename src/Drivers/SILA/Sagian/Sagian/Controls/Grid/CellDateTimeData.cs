
// Type: Sagian.Controls.Grid.CellDateTimeData




using System;

namespace Sagian.Controls.Grid
{
  public class CellDateTimeData : CellRendererData
  {
    private string _FormatString;

    public string FormatString
    {
      get => this._FormatString;
      set => this._FormatString = value;
    }

    public CellDateTimeData(Cell cell, string format)
      : base(cell)
    {
      this._FormatString = format;
    }

    public override void SetCellValue(Cell cell, object value)
    {
      if (value is DateTime dateTime)
        cell.Text = dateTime.ToString(this.FormatString);
      else
        base.SetCellValue(cell, value);
    }

    public override void OnCellTextChanged(Cell cell)
    {
      base.OnCellTextChanged(cell);
      try
      {
        if (cell.Text == string.Empty)
          cell.Value = (object) string.Empty;
        else
          cell.Value = (object) DateTime.Parse(cell.Text);
      }
      catch
      {
        if (!(cell.Text == string.Empty))
          return;
        cell.Value = (object) string.Empty;
      }
    }
  }
}
