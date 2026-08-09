
// Type: Sagian.Controls.Grid.PropertyGridItemConverter




using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Sagian.Controls.Grid
{
  public class PropertyGridItemConverter : TypeConverter
  {
    public override PropertyDescriptorCollection GetProperties(
      ITypeDescriptorContext context,
      object value,
      Attribute[] attributes)
    {
      return TypeDescriptor.GetProperties(typeof (PropertyGridItem), attributes).Sort(new string[7]
      {
        "PropertyName",
        "ReadOnly",
        "DisplayName",
        "Increment",
        "MinimumValue",
        "MaximumValue",
        "Formatter"
      });
    }

    public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => destinationType == typeof (InstanceDescriptor) || base.CanConvertTo(context, destinationType);

    public override object ConvertTo(
      ITypeDescriptorContext context,
      CultureInfo culture,
      object value,
      Type destinationType)
    {
      return destinationType == typeof (InstanceDescriptor) ? (object) new InstanceDescriptor((MemberInfo) typeof (PropertyGridItem).GetConstructor(new Type[0]), (ICollection) new object[0], false) : base.ConvertTo(context, culture, value, destinationType);
    }
  }
}
