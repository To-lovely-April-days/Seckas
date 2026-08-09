
// Type: Sagian.Controls.Grid.GridHitTestResults




namespace Sagian.Controls.Grid
{
  public class GridHitTestResults
  {
    private Cell _HitCell;
    private GridHitTestType _HitType = GridHitTestType.Nowhere;
    private Cell _BetweenCell1;
    private Cell _BetweenCell2;
    public static readonly GridHitTestResults Nowhere = new GridHitTestResults(GridHitTestType.Nowhere);

    public GridHitTestResults()
      : this(GridHitTestType.Nowhere, (Cell) null, (Cell) null, (Cell) null)
    {
    }

    public GridHitTestResults(GridHitTestType type)
      : this(type, (Cell) null, (Cell) null, (Cell) null)
    {
    }

    public GridHitTestResults(GridHitTestType type, Cell hitCell)
      : this(type, hitCell, (Cell) null, (Cell) null)
    {
    }

    public GridHitTestResults(GridHitTestType type, Cell betweenCell1, Cell betweenCell2)
      : this(type, (Cell) null, betweenCell1, betweenCell2)
    {
    }

    protected GridHitTestResults(
      GridHitTestType type,
      Cell hitCell,
      Cell betweenCell1,
      Cell betweenCell2)
    {
      this._HitType = type;
      this._HitCell = hitCell;
      this._BetweenCell1 = betweenCell1;
      this._BetweenCell2 = betweenCell2;
    }

    public Cell HitCell => this._HitCell;

    public GridHitTestType HitType => this._HitType;

    public Cell BetweenCell1 => this._BetweenCell1;

    public Cell BetweenCell2 => this._BetweenCell2;
  }
}
