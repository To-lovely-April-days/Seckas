
// Type: Sagian.Controls.Grid.CellSpanTable




using System.Collections;

namespace Sagian.Controls.Grid
{
  public class CellSpanTable
  {
    private GridCore Core;
    private Hashtable SubsumedTable = new Hashtable();
    private Hashtable ParentTable = new Hashtable();

    public CellSpanTable(GridCore grid) => this.Core = grid;

    public void Subsume(Cell parent, Cell child)
    {
      this.SubsumedTable[(object) child] = (object) parent;
      if (this.ParentTable.ContainsKey((object) parent))
        ((CellCollection) this.ParentTable[(object) parent]).Add(child);
      else
        this.ParentTable[(object) parent] = (object) new CellCollection(new Cell[1]
        {
          child
        });
    }

    public void Remove(Cell child)
    {
      if (!this.SubsumedTable.ContainsKey((object) child))
        return;
      Cell key = (Cell) this.SubsumedTable[(object) child];
      this.SubsumedTable.Remove((object) child);
      if (!this.ParentTable.ContainsKey((object) key))
        return;
      CellCollection cellCollection = (CellCollection) this.ParentTable[(object) key];
      cellCollection.Remove(child);
      if (cellCollection.Count != 0)
        return;
      this.ParentTable.Remove((object) key);
    }

    public bool ContainsChild(Cell child) => this.SubsumedTable.ContainsKey((object) child);

    public bool ContainsParent(Cell parent) => this.ParentTable.ContainsKey((object) parent);

    public Cell Parent(Cell child) => this.SubsumedTable.ContainsKey((object) child) ? (Cell) this.SubsumedTable[(object) child] : child;

    public CellCollection Children(Cell parent) => this.ParentTable.ContainsKey((object) parent) ? (CellCollection) this.ParentTable[(object) parent] : (CellCollection) null;

    public IEnumerable GetSubsumedCells() => (IEnumerable) this.SubsumedTable.Keys;

    public IEnumerable GetParentCells() => (IEnumerable) this.ParentTable.Keys;
  }
}
