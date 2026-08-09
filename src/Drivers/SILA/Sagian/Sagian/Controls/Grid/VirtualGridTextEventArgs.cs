
// Type: Sagian.Controls.Grid.VirtualGridTextEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class VirtualGridTextEventArgs : EventArgs
  {
    private Cell _Cell;
    private string _Text = "";

    public Cell Cell => this._Cell;

    public string Text
    {
      get => this._Text;
      set => this._Text = value;
    }

    public VirtualGridTextEventArgs(Cell cell) => this._Cell = cell;

    public VirtualGridTextEventArgs(Cell cell, string text)
    {
      this._Cell = cell;
      this._Text = text;
    }
  }
}
