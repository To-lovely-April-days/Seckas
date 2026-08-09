
// Type: Sagian.Controls.AlphaImageConverter




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Globalization;
using System.Reflection;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class AlphaImageConverter : TypeConverter
  {
    public override PropertyDescriptorCollection GetProperties(
      ITypeDescriptorContext context,
      object value,
      Attribute[] attributes)
    {
      return TypeDescriptor.GetProperties(typeof (Node), attributes).Sort(new string[3]
      {
        "Width",
        "Height",
        "Name"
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
      if (destinationType != typeof (InstanceDescriptor))
        return base.ConvertTo(context, culture, value, destinationType);
      return (object) new InstanceDescriptor((MemberInfo) typeof (AlphaImage).GetConstructor(new Type[1]
      {
        typeof (Image)
      }), (ICollection) new object[0], false);
    }
  }
}
