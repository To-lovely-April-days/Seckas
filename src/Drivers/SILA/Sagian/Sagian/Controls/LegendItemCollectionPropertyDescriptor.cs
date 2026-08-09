
// Type: Sagian.Controls.LegendItemCollectionPropertyDescriptor




using Sagian.TestingFramework;
using System;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class LegendItemCollectionPropertyDescriptor : PropertyDescriptor
  {
    private LegendItemCollection collection = (LegendItemCollection) null;
    private int index = -1;

    public LegendItemCollectionPropertyDescriptor(LegendItemCollection coll, int idx)
      : base("#" + idx.ToString(), (Attribute[]) null)
    {
      this.collection = coll;
      this.index = idx;
    }

    public override AttributeCollection Attributes => new AttributeCollection((Attribute[]) null);

    public override bool CanResetValue(object component) => true;

    public override Type ComponentType => this.collection.GetType();

    public override string DisplayName => this.collection[this.index].Text;

    public override string Description => this.DisplayName;

    public override object GetValue(object component) => (object) this.collection[this.index];

    public override bool IsReadOnly => true;

    public override string Name => "#" + this.index.ToString();

    public override Type PropertyType => this.collection[this.index].GetType();

    public override void ResetValue(object component)
    {
    }

    public override bool ShouldSerializeValue(object component) => true;

    public override void SetValue(object component, object value)
    {
    }
  }
}
