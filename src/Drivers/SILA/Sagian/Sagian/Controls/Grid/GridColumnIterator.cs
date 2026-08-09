
// Type: Sagian.Controls.Grid.GridColumnIterator




using Sagian.Collections;

namespace Sagian.Controls.Grid
{
  public class GridColumnIterator : ICellIterator
  {
    private GridCore Core;
    private SkipList List;
    private SkipListElement CurrentElement;
    private SkipListElement NextElement;
    private Cell Data;
    private int CurrentLocation;
    private int Start;
    private int End;
    private int ColumnIndex;

    internal GridColumnIterator(
      GridCore core,
      SkipList list,
      int columnIndex,
      int startRow,
      int endRow)
    {
      this.Core = core;
      this.List = list;
      this.ColumnIndex = columnIndex;
      this.Start = startRow;
      this.End = endRow;
      this.Reset();
    }

    internal void ChangeCurrentKey(int k)
    {
      if (this.CurrentElement == null)
        return;
      this.CurrentElement.Key = (object) k;
    }

    public void Reset()
    {
      this.CurrentLocation = this.Start - 1;
      this.NextElement = this.List.FindFirst((object) this.Start);
      this.CurrentElement = (SkipListElement) null;
      this.Data = this.Core.CreateCellWrapperWithoutCache(this.CurrentLocation, this.ColumnIndex);
    }

    protected CellInternals InternalDataForNextElement => this.NextElement == null ? (CellInternals) null : (CellInternals) this.NextElement.Value;

    public Cell Current => this.Data.ParentCell != (Cell) null ? this.Data.ParentCell : this.Data;

    public bool MoveNext()
    {
      ++this.CurrentLocation;
      if (this.InternalDataForNextElement != null && this.InternalDataForNextElement.Row == this.CurrentLocation)
      {
        this.CurrentElement = this.NextElement;
        this.Data.Reseat(this.InternalDataForNextElement);
        this.NextElement = this.NextElement.Next();
      }
      else
      {
        this.CurrentElement = (SkipListElement) null;
        this.Data.Reseat(this.CurrentLocation, this.ColumnIndex, true);
      }
      return this.CurrentLocation <= this.End;
    }

    public bool JumpToNextRealCell()
    {
      if (this.InternalDataForNextElement == null)
        return false;
      this.CurrentLocation = this.InternalDataForNextElement.Coordinates.Row;
      if (this.CurrentLocation > this.End)
        return false;
      this.Data.Reseat(this.InternalDataForNextElement);
      this.CurrentElement = this.NextElement;
      this.NextElement = this.NextElement.Next();
      return true;
    }
  }
}
