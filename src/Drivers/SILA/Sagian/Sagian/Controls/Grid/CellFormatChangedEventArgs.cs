
// Type: Sagian.Controls.Grid.CellFormatChangedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class CellFormatChangedEventArgs : EventArgs
  {
    private Cell _Cell;
    private CellFormat _Format;
    private string _Property;
    private object _NewValue;

    public Cell Cell
    {
      get => this._Cell;
      set => this._Cell = value;
    }

    public CellFormat Format => this._Format;

    public string Property => this._Property;

    public object NewValue => this._NewValue;

    public CellFormatChangedEventArgs(CellFormat format, string property, object newValue)
    {
      this._Format = format;
      this._Property = property;
      this._NewValue = newValue;
    }
  }
}
