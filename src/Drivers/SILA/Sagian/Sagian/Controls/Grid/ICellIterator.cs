
// Type: Sagian.Controls.Grid.ICellIterator




namespace Sagian.Controls.Grid
{
  public interface ICellIterator
  {
    void Reset();

    Cell Current { get; }

    bool MoveNext();

    bool JumpToNextRealCell();
  }
}
