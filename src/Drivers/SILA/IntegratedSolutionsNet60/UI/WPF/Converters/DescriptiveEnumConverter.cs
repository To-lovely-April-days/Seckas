using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IntegratedSolutionsNet60.UI.WPF.Converters
{
    public class DescriptiveEnumConverter : TypeConverter, IValueConverter
    {
        public Type EnumType
        {
            get
            {
                return this.enumType;
            }
            set
            {
                Debug.WriteLine("Setting EnumType: " + value.ToString());
                if (!value.IsSubclassOf(typeof(Enum)))
                {
                    throw new ArgumentException("EnumType supplied to DescriptiveEnumConverter must be an Enum");
                }
                if (this.enumConverter == null || value != this.enumType)
                {
                    this.enumConverter = new EnumConverter(value);
                }
                this.enumType = value;
            }
        }


        public DescriptiveEnumConverter()
        {
        }


        public DescriptiveEnumConverter(Type givenType)
        {
            this.EnumType = givenType;
        }


        public Dictionary<int, string> GetEnumStrings(Type convertType)
        {
            Dictionary<int, string> dictionary = null;
            Dictionary<int, string> result;
            if (this.EnumType == null)
            {
                result = new Dictionary<int, string>();
            }
            else if (DescriptiveEnumConverter.cachedEnums.ContainsKey(this.EnumType))
            {
                result = DescriptiveEnumConverter.cachedEnums[this.EnumType];
            }
            else
            {
                if (DescriptiveEnumConverter.cachedSupplementals.ContainsKey(this.EnumType))
                {
                    dictionary = DescriptiveEnumConverter.cachedSupplementals[this.EnumType];
                }
                Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
                int[] array = (int[])Enum.GetValues(this.EnumType);
                foreach (int num in array)
                {
                    string name = Enum.GetName(this.EnumType, num);
                    string value;
                    if (dictionary != null && dictionary.ContainsKey(num))
                    {
                        value = dictionary[num];
                    }
                    else
                    {
                        FieldInfo field = this.EnumType.GetField(name);
                        DescriptionAttribute[] array3 = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);
                        value = ((array3.Length > 0) ? array3[0].Description : name);
                    }
                    dictionary2.Add(num, value);
                }
                DescriptiveEnumConverter.cachedEnums[this.EnumType] = dictionary2;
                result = dictionary2;
            }
            return result;
        }


        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return sourceType == typeof(string) || (this.enumConverter != null && this.enumConverter.CanConvertFrom(context, sourceType));
        }


        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            object result;
            if (value is string)
            {
                Type type = value.GetType();
                Dictionary<int, string> enumStrings = this.GetEnumStrings(type);
                if (enumStrings.ContainsValue((string)value))
                {
                    IEnumerable<int> source = from d in enumStrings
                                              where d.Value == (string)value
                                              select d.Key;
                    int[] array = source.ToArray<int>();
                    if (array.Length <= 0)
                    {
                        throw new ArgumentException(string.Concat(new string[]
                        {
                            "Cannot convert from [",
                            value.ToString(),
                            "] to a value in the ",
                            this.EnumType.Name,
                            " enumeration."
                        }));
                    }
                    result = Enum.ToObject(this.EnumType, array[0]);
                }
                else
                {
                    result = this.enumConverter.ConvertFrom(context, culture, value);
                }
            }
            else
            {
                result = this.enumConverter.ConvertFrom(context, culture, value);
            }
            return result;
        }


        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            Type type = value.GetType();
            Dictionary<int, string> enumStrings = this.GetEnumStrings(destinationType);
            object result;
            if (destinationType == typeof(string))
            {
                if (value is int || value.GetType() == this.EnumType)
                {
                    if (enumStrings.ContainsKey((int)value))
                    {
                        result = enumStrings[(int)value];
                    }
                    else
                    {
                        result = "Unknown";
                    }
                }
                else
                {
                    result = this.enumConverter.ConvertTo(context, culture, value, destinationType);
                }
            }
            else
            {
                result = this.enumConverter.ConvertTo(context, culture, value, destinationType);
            }
            return result;
        }


        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter.GetType() == typeof(DataSourceProvider) || parameter.GetType().IsSubclassOf(typeof(DataSourceProvider)))
            {
                parameter = (parameter as DataSourceProvider).Data;
            }
            if (parameter != null && (parameter.GetType() == typeof(Dictionary<int, string>) || parameter.GetType().IsSubclassOf(typeof(Dictionary<int, string>))))
            {
                DescriptiveEnumConverter.cachedSupplementals[this.EnumType] = (Dictionary<int, string>)parameter;
            }
            return this.ConvertTo(null, culture, value, targetType);
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter.GetType() == typeof(DataSourceProvider) || parameter.GetType().IsSubclassOf(typeof(DataSourceProvider)))
            {
                parameter = (parameter as DataSourceProvider).Data;
            }
            if (parameter != null && (parameter.GetType() == typeof(Dictionary<int, string>) || parameter.GetType().IsSubclassOf(typeof(Dictionary<int, string>))))
            {
                DescriptiveEnumConverter.cachedSupplementals[this.EnumType] = (Dictionary<int, string>)parameter;
            }
            return this.ConvertFrom(null, culture, value);
        }


        protected static Dictionary<Type, Dictionary<int, string>> cachedEnums = new Dictionary<Type, Dictionary<int, string>>();


        protected static Dictionary<Type, Dictionary<int, string>> cachedSupplementals = new Dictionary<Type, Dictionary<int, string>>();


        protected EnumConverter enumConverter;


        protected Type enumType;
    }
}
