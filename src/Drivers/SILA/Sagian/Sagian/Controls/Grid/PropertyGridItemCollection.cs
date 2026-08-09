
// Type: Sagian.Controls.Grid.PropertyGridItemCollection




using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (CollectionConverter))]
  [Serializable]
  public class PropertyGridItemCollection : CollectionBase
  {
    [NonSerialized]
    private PropertyGridDataManager Owner;

    public PropertyGridItemCollection(PropertyGridDataManager owner) => this.Owner = owner;

    public PropertyGridItem this[int index]
    {
      get => (PropertyGridItem) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(PropertyGridItem item) => this.List.Add((object) item);

    public void Remove(PropertyGridItem item) => this.List.Remove((object) item);

    protected override void OnClear()
    {
      base.OnClear();
      foreach (PropertyGridItem propertyGridItem in (CollectionBase) this)
        propertyGridItem.Changed -= new EventHandler(this.ChildChanged);
    }

    protected override void OnClearComplete()
    {
      base.OnClearComplete();
      if (this.Owner == null)
        return;
      this.Owner.PropertyCollectionChanged();
    }

    protected override void OnInsertComplete(int index, object value)
    {
      base.OnInsertComplete(index, value);
      if (this.Owner != null)
        this.Owner.PropertyCollectionChanged();
      if (value == null)
        return;
      ((PropertyGridItem) value).Changed += new EventHandler(this.ChildChanged);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      base.OnRemoveComplete(index, value);
      if (this.Owner != null)
        this.Owner.PropertyCollectionChanged();
      if (value == null)
        return;
      ((PropertyGridItem) value).Changed -= new EventHandler(this.ChildChanged);
    }

    protected override void OnSetComplete(int index, object oldValue, object newValue)
    {
      base.OnSetComplete(index, oldValue, newValue);
      if (this.Owner != null)
        this.Owner.PropertyCollectionChanged();
      if (oldValue != null)
        ((PropertyGridItem) oldValue).Changed -= new EventHandler(this.ChildChanged);
      if (newValue == null)
        return;
      ((PropertyGridItem) newValue).Changed += new EventHandler(this.ChildChanged);
    }

    private void ChildChanged(object sender, EventArgs e)
    {
      if (this.Owner == null)
        return;
      this.Owner.PropertyCollectionChanged();
    }
  }
}
