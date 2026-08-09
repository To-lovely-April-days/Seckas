
// Type: Sagian.Controls.LegendItemCollection




using System;
using System.Collections;

namespace Sagian.Controls
{
  [Sagian.TestingFramework.Owner("Chris Frolik")]
  public class LegendItemCollection : CollectionBase
  {
    private LegendControl _Owner;

    public LegendControl Owner => this._Owner;

    public LegendItemCollection(LegendControl owner) => this._Owner = owner;

    public LegendItem this[int index]
    {
      get => (LegendItem) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(LegendItem item) => this.List.Add((object) item);

    public void AddRange(LegendItem[] items)
    {
      foreach (LegendItem legendItem in items)
        this.Add(legendItem);
    }

    public void Remove(LegendItem item) => this.List.Remove((object) item);

    public int IndexOf(LegendItem item) => this.List.IndexOf((object) item);

    public bool Contains(LegendItem item) => this.List.Contains((object) item);

    protected override void OnInsertComplete(int index, object value)
    {
      ((LegendItem) value).SetOwner(this.Owner);
      if (this.Owner != null)
        this.Owner.Invalidate();
      base.OnInsertComplete(index, value);
    }

    protected override void OnValidate(object value)
    {
      if (!(value is LegendItem))
        throw new ArgumentException("LegendItemCollection can only contain objects of type LegendItem", nameof (value));
      base.OnValidate(value);
    }
  }
}
