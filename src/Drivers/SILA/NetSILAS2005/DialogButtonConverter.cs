using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Windows;

namespace Sagian.SILAS2005
{
	// Token: 0x02000038 RID: 56
	internal class DialogButtonConverter : TypeConverter
	{
		// Token: 0x06000208 RID: 520 RVA: 0x00008944 File Offset: 0x00007944
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00008960 File Offset: 0x00007960
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(DialogButton).GetConstructor(new Type[0]);
				try
				{
					return new InstanceDescriptor(constructor, new object[0], false);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
