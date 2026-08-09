
// Type: Sagian.Controls.AlphaImageCollection




using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Sagian.TestingFramework.Owner("Chris Frolik")]
  [Serializable]
  public class AlphaImageCollection : CollectionBase, ICustomTypeDescriptor
  {
    private bool ShouldDisposeImages = true;
    [NonSerialized]
    private AlphaImageList Owner;

    public AlphaImageCollection(AlphaImageList owner) => this.Owner = owner;

    public AlphaImage this[int index] => (AlphaImage) this.List[index];

    public AlphaImage this[string name]
    {
      get
      {
        foreach (AlphaImage alphaImage in (IEnumerable) this.List)
        {
          if (string.Compare(alphaImage.Name, name, true) == 0)
            return alphaImage;
        }
        return (AlphaImage) null;
      }
    }

    public int Add(AlphaImage img) => this.List.Add((object) img);

    public void AddRange(AlphaImage[] all) => this.InnerList.AddRange((ICollection) all);

    public void AddRange(AlphaImageCollection all) => this.InnerList.AddRange((ICollection) all);

    public bool Contains(AlphaImage img) => this.List.Contains((object) img);

    public void ClearWithoutDispose()
    {
      this.ShouldDisposeImages = false;
      try
      {
        this.Clear();
      }
      finally
      {
        this.ShouldDisposeImages = true;
      }
    }

    protected override void OnInsert(int index, object value)
    {
      this.Owner.OnImageAdded((AlphaImage) value);
      base.OnInsert(index, value);
    }

    protected override void OnClear()
    {
      if (this.ShouldDisposeImages)
      {
        foreach (AlphaImage alphaImage in (CollectionBase) this)
          alphaImage?.Dispose();
      }
      base.OnClear();
    }

    protected override void OnRemove(int index, object value)
    {
      ((AlphaImage) value).Dispose();
      base.OnRemove(index, value);
    }

    protected override void OnValidate(object value)
    {
      if (!(value is AlphaImage))
        throw new Exception("Only objects derived from AlphaImage are allowed in the AlphaImageCollection");
      base.OnValidate(value);
    }

    public string GetClassName() => TypeDescriptor.GetClassName((object) this, true);

    public AttributeCollection GetAttributes() => TypeDescriptor.GetAttributes((object) this, true);

    public string GetComponentName() => TypeDescriptor.GetComponentName((object) this, true);

    public TypeConverter GetConverter() => TypeDescriptor.GetConverter((object) this, true);

    public EventDescriptor GetDefaultEvent() => TypeDescriptor.GetDefaultEvent((object) this, true);

    public PropertyDescriptor GetDefaultProperty() => TypeDescriptor.GetDefaultProperty((object) this, true);

    public object GetEditor(Type editorBaseType) => TypeDescriptor.GetEditor((object) this, editorBaseType, true);

    public EventDescriptorCollection GetEvents(Attribute[] attributes) => TypeDescriptor.GetEvents((object) this, attributes, true);

    public EventDescriptorCollection GetEvents() => TypeDescriptor.GetEvents((object) this, true);

    public object GetPropertyOwner(PropertyDescriptor pd) => (object) this;

    public PropertyDescriptorCollection GetProperties(
      Attribute[] attributes)
    {
      return this.GetProperties();
    }

    public PropertyDescriptorCollection GetProperties()
    {
      PropertyDescriptorCollection properties = new PropertyDescriptorCollection((PropertyDescriptor[]) null);
      for (int idx = 0; idx < this.List.Count; ++idx)
        properties.Add((PropertyDescriptor) new AlphaImageCollectionPropertyDescriptor(this, idx));
      return properties;
    }
  }
}
