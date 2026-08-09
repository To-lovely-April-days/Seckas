
// Type: Sagian.Controls.Grid.GridSize




namespace Sagian.Controls.Grid
{
  public struct GridSize
  {
    private int _Rows;
    private int _Columns;

    public GridSize(int rows, int columns)
    {
      this._Rows = rows;
      this._Columns = columns;
    }

    public int Rows => this._Rows;

    public int Columns => this._Columns;

    public override bool Equals(object obj)
    {
      if (!(obj is GridSize gridSize) || gridSize.Rows != this.Rows)
        return false;
      gridSize = (GridSize) obj;
      return gridSize.Columns == this.Columns;
    }

    public override int GetHashCode() => this.Rows & (int) ushort.MaxValue | this.Columns << 16 & 2147418112;

    public override string ToString() => string.Format("{Rows={0},Columns={1})", (object) this.Rows, (object) this.Columns);
  }
}
