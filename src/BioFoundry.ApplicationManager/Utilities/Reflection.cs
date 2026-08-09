using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class Reflection
    {
        public static void SetPropertyIfExists<T>(this object target, string propertyName, T value)
        {
            PropertyInfo propertyInfo = target.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == propertyName);
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(target, value, null);
            }
        }

        public static void UnhookAllEvents(object obj)
        {
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Type type = obj.GetType();
            EventInfo[] events = type.GetEvents(bindingAttr);
            if (events == null || events.Length == 0)
            {
                return;
            }

            FieldInfo[] fields = type.GetFields(bindingAttr);
            EventInfo[] array = events;
            foreach (EventInfo eventInfo in array)
            {
                FieldInfo[] array2 = fields;
                foreach (FieldInfo fieldInfo in array2)
                {
                    if (!(eventInfo.Name == fieldInfo.Name))
                    {
                        continue;
                    }

                    MulticastDelegate multicastDelegate = fieldInfo.GetValue(obj) as MulticastDelegate;
                    if ((object)multicastDelegate != null)
                    {
                        Delegate[] invocationList = multicastDelegate.GetInvocationList();
                        foreach (Delegate @delegate in invocationList)
                        {
                            eventInfo.GetRemoveMethod().Invoke(obj, new object[1] { @delegate });
                        }
                    }
                }
            }
        }

        public static List<ReflectedObject> GetChildrenWithCustomAttribute(object source, params Type[] attributes)
        {
            return OnGetChildrenWithCustomAttribute(source, "", attributes);
        }

        private static List<ReflectedObject> OnGetChildrenWithCustomAttribute(object source, string path, params Type[] attributes)
        {
            List<ReflectedObject> list = new List<ReflectedObject>();
            PropertyInfo[] properties = source.GetType().GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                object attribute = null;
                object[] customAttributes = propertyInfo.GetCustomAttributes(inherit: true);
                bool flag = false;
                object[] array = customAttributes;
                foreach (object obj in array)
                {
                    foreach (Type type in attributes)
                    {
                        if (obj.GetType() == type)
                        {
                            attribute = obj;
                            flag = true;
                            break;
                        }
                    }

                    if (flag)
                    {
                        break;
                    }
                }

                if (flag)
                {
                    string text = path;
                    if (path.Length > 0)
                    {
                        text += ".";
                    }

                    text += propertyInfo.Name;
                    list.Add(new ReflectedObject
                    {
                        Name = propertyInfo.Name,
                        Parent = source,
                        Path = text,
                        Attribute = attribute
                    });
                }

                object obj2 = null;
                if (propertyInfo.GetIndexParameters().Length == 0)
                {
                    obj2 = propertyInfo.GetValue(source, null);
                }

                if (obj2 != null && source.GetType() != obj2.GetType())
                {
                    string text2 = "";
                    if (path.Length > 0)
                    {
                        text2 = ".";
                    }

                    list.AddRange(OnGetChildrenWithCustomAttribute(obj2, path + text2 + propertyInfo.Name, attributes));
                }
            }

            return list;
        }

        public static void CopyPublicProperties(object source, object destination, bool ignoreUnmatchedProperties)
        {
            if (source == null)
            {
                throw new ArgumentNullException("Source");
            }

            if (destination == null)
            {
                throw new ArgumentNullException("Destination");
            }

            PropertyInfo[] properties = source.GetType().GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (propertyInfo.CanRead && propertyInfo.CanWrite)
                {
                    if ((from property in destination.GetType().GetProperties()
                         where property.Name == propertyInfo.Name
                         select property).ToArray().Length != 0)
                    {
                        propertyInfo.SetValue(destination, propertyInfo.GetValue(source, null), null);
                    }
                    else if (!ignoreUnmatchedProperties)
                    {
                        throw new ArgumentException("Destination does not contain " + propertyInfo.Name + " property.");
                    }
                }
            }
        }
    }
}
