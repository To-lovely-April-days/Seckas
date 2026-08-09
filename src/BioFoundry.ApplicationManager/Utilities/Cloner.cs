using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class Cloner
    {
        public static T CloneWithDataContractSerializer<T>(T source, IEnumerable<Type> knownTypes)
        {
            DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T), knownTypes);
            using MemoryStream memoryStream = new MemoryStream();
            dataContractSerializer.WriteObject(memoryStream, source);
            memoryStream.Seek(0L, SeekOrigin.Begin);
            return (T)dataContractSerializer.ReadObject(memoryStream);
        }

        public static T CloneWithDataContractSerializer<T>(T source)
        {
            DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T));
            using MemoryStream memoryStream = new MemoryStream();
            dataContractSerializer.WriteObject(memoryStream, source);
            memoryStream.Seek(0L, SeekOrigin.Begin);
            return (T)dataContractSerializer.ReadObject(memoryStream);
        }

        public static T CloneWithSerializer<T>(T source)
        {
            return Serializer.DeserializeFromXmlString<T>(Serializer.SerializeToXmlString(source));
        }

        public static T CloneWithSerializer<T>(T source, Type type)
        {
            return Serializer.DeserializeFromXmlString<T>(Serializer.SerializeToXmlString(source), type);
        }

        public static T CloneWithReflection<T>(T original)
        {
            T val = (T)Activator.CreateInstance(original.GetType());
            FieldInfo[] fields = original.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (FieldInfo fieldInfo in fields)
            {
                object value = fieldInfo.GetValue(original);
                if (fieldInfo.FieldType.Namespace != original.GetType().Namespace)
                {
                    fieldInfo.SetValue(val, value);
                }
                else if (value != null)
                {
                    fieldInfo.SetValue(val, CloneWithReflection(value));
                }
                else
                {
                    fieldInfo.SetValue(val, null);
                }
            }

            return val;
        }

        public static void SetAllPropertiesEqual(object target, object source)
        {
            FieldInfo[] fields = source.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (FieldInfo fieldInfo in fields)
            {
                object value = fieldInfo.GetValue(source);
                if (fieldInfo.FieldType.Namespace != source.GetType().Namespace)
                {
                    fieldInfo.SetValue(target, value);
                }
                else
                {
                    fieldInfo.SetValue(target, CloneWithReflection(value));
                }
            }
        }

        public static T1 CopyFrom<T1, T2>(this T1 obj, T2 otherObject) where T1 : class where T2 : class
        {
            PropertyInfo[] properties = otherObject.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
            PropertyInfo[] properties2 = obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);
            PropertyInfo[] array = properties;
            foreach (PropertyInfo property in array)
            {
                PropertyInfo propertyInfo = properties2.FirstOrDefault((PropertyInfo x) => x.Name == property.Name);
                if (propertyInfo != null && propertyInfo.CanWrite)
                {
                    propertyInfo.SetValue(obj, property.GetValue(otherObject, null), null);
                }
            }

            return obj;
        }

        public static T CloneFromParent<T>(object parent)
        {
            T val = (T)Activator.CreateInstance(typeof(T));
            FieldInfo[] fields = parent.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (FieldInfo fieldInfo in fields)
            {
                object value = fieldInfo.GetValue(parent);
                if (fieldInfo.FieldType.Namespace != parent.GetType().Namespace)
                {
                    fieldInfo.SetValue(val, value);
                }
                else
                {
                    fieldInfo.SetValue(val, CloneWithReflection(value));
                }
            }

            return val;
        }
    }
}
