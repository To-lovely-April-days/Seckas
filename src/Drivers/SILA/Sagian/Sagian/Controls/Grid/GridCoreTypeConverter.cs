
// Type: Sagian.Controls.Grid.GridCoreTypeConverter




using System;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  internal class GridCoreTypeConverter : TypeConverter
  {
    public override PropertyDescriptorCollection GetProperties(
      ITypeDescriptorContext context,
      object value,
      Attribute[] attributes)
    {
      return TypeDescriptor.GetProperties(typeof (GridCore), attributes).Sort();
    }

    public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;
  }
}
