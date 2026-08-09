using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class EnumHelper
    {
        public static string GetDescription(Enum enumObj)
        {
            FieldInfo field = enumObj.GetType().GetField(enumObj.ToString());
            if (field == null)
            {
                return enumObj.ToString();
            }

            DescriptionAttribute descriptionAttribute = field.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false).OfType<DescriptionAttribute>().FirstOrDefault();
            if (descriptionAttribute == null)
            {
                return enumObj.ToString();
            }

            return descriptionAttribute.Description;
        }

        public static T[] GetValues<T>()
        {
            Type typeFromHandle = typeof(T);
            if (!typeFromHandle.IsEnum)
            {
                throw new ArgumentException("Type '" + typeFromHandle.Name + "' is not an enum");
            }

            List<T> list = new List<T>();
            foreach (FieldInfo item in from field in typeFromHandle.GetFields()
                                       where field.IsLiteral
                                       select field)
            {
                object value = item.GetValue(typeFromHandle);
                list.Add((T)value);
            }

            return list.ToArray();
        }

        public static object[] GetValues(Type enumType)
        {
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("Type '" + enumType.Name + "' is not an enum");
            }

            List<object> list = new List<object>();
            foreach (FieldInfo item in from field in enumType.GetFields()
                                       where field.IsLiteral
                                       select field)
            {
                object value = item.GetValue(enumType);
                list.Add(value);
            }

            return list.ToArray();
        }

        /// <summary>
        /// 扩展方法--快速得到枚举
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="str"></param>
        /// <returns></returns>
        public static T ToEnum<T>(this string str)
        {
            return (T)Enum.Parse(typeof(T), str); 
        }

       
    }
}
