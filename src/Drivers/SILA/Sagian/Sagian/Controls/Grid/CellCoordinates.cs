
// Type: Sagian.Controls.Grid.CellCoordinates




namespace Sagian.Controls.Grid
{
  public struct CellCoordinates
  {
    private int _Row;
    private int _Column;

    public CellCoordinates(int r, int c)
    {
      this._Row = r;
      this._Column = c;
    }

    public override bool Equals(object obj)
    {
      if (!(obj is CellCoordinates cellCoordinates) || cellCoordinates.Row != this.Row)
        return false;
      cellCoordinates = (CellCoordinates) obj;
      return cellCoordinates.Column == this.Column;
    }

    public override int GetHashCode() => this.Row & (int) ushort.MaxValue | this.Column << 16 & 2147418112;

    public override string ToString() => string.Format("(Row={0},Column={1})", (object) this.Row, (object) this.Column);

    public static bool operator ==(CellCoordinates coords1, CellCoordinates coords2) => coords1.Equals((object) coords2);

    public static bool operator !=(CellCoordinates coords1, CellCoordinates coords2) => !coords1.Equals((object) coords2);

    public int Row => this._Row;

    public int Column => this._Column;
  }
}
