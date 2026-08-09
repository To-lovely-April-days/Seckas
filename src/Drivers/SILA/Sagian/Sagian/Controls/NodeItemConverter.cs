
// Type: Sagian.Controls.NodeItemConverter




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeItemConverter : TypeConverter
  {
    public override PropertyDescriptorCollection GetProperties(
      ITypeDescriptorContext context,
      object value,
      Attribute[] attributes)
    {
      return TypeDescriptor.GetProperties(typeof (NodeItem), attributes).Sort();
    }

    public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => destinationType == typeof (InstanceDescriptor) || base.CanConvertTo(context, destinationType);

    public override object ConvertTo(
      ITypeDescriptorContext context,
      CultureInfo culture,
      object value,
      Type destinationType)
    {
      return destinationType == typeof (InstanceDescriptor) ? (object) new InstanceDescriptor((MemberInfo) typeof (NodeItem).GetConstructor(new Type[0]), (ICollection) new object[0], false) : base.ConvertTo(context, culture, value, destinationType);
    }
  }
}
