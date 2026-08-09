
// Type: Sagian.Controls.DialogButtonConverter




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  internal class DialogButtonConverter : TypeConverter
  {
    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => destinationType == typeof (InstanceDescriptor) || base.CanConvertTo(context, destinationType);

    public override object ConvertTo(
      ITypeDescriptorContext context,
      CultureInfo culture,
      object value,
      Type destinationType)
    {
      if (destinationType == typeof (InstanceDescriptor))
      {
        ConstructorInfo constructor = typeof (DialogButton).GetConstructor(new Type[0]);
        try
        {
          return (object) new InstanceDescriptor((MemberInfo) constructor, (ICollection) new object[0], false);
        }
        catch (Exception ex)
        {
          int num = (int) MessageBox.Show(ex.ToString());
        }
      }
      return base.ConvertTo(context, culture, value, destinationType);
    }
  }
}
