
// Type: Sagian.Controls.Grid.CellMouseEventArgs




using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellMouseEventArgs : EventArgs
  {
    private Cell _Cell;
    private Point _Point;
    private MouseButtons _Button;
    private Keys _ModifierKeys;

    public Cell Cell => this._Cell;

    public Point Point => this._Point;

    public MouseButtons Button => this._Button;

    public Keys ModifierKeys => this._ModifierKeys;

    public CellMouseEventArgs(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
      this._Cell = cell;
      this._Point = p;
      this._Button = button;
      this._ModifierKeys = modifierKeys;
    }
  }
}
