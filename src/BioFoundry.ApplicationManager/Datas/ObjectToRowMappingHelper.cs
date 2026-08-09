using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public static class ObjectToRowMappingHelper
    {
        private static Dictionary<Type, Func<string, object>> ConvertersFromString = new Dictionary<Type, Func<string, object>>
        {
            {
                typeof(bool),
                delegate(string s)
                {
                    if (string.IsNullOrEmpty(s))
                    {
                        return false;
                    }
                    if (s == "1")
                    {
                        return true;
                    }
                    return (s == "0") ? ((object)false) : ((object)bool.Parse(s));
                }
            },
            {
                typeof(byte),
                (string s) => byte.Parse(s)
            },
            {
                typeof(int),
                (string s) => int.Parse(s)
            },
            {
                typeof(long),
                (string s) => long.Parse(s)
            },
            {
                typeof(float),
                (string s) => float.Parse(s)
            },
            {
                typeof(double),
                (string s) => double.Parse(s)
            },
            {
                typeof(decimal),
                (string s) => decimal.Parse(s)
            },
            {
                typeof(char),
                (string s) => char.Parse(s)
            },
            {
                typeof(string),
                (string s) => s
            },
            {
                typeof(DateTime),
                (string s) => string.IsNullOrEmpty(s) ? null : ((object)DateTime.ParseExact(s, Clock.Get().DateTimeFormat, null))
            },
            {
                typeof(TimeSpan),
                (string s) => TimeSpan.Parse(s)
            }
        };

        private static Dictionary<Type, Func<object, string>> ConvertersToString = new Dictionary<Type, Func<object, string>>
        {
            {
                typeof(bool),
                (object o) => o.ToString()
            },
            {
                typeof(byte),
                (object o) => o.ToString()
            },
            {
                typeof(int),
                (object o) => o.ToString()
            },
            {
                typeof(long),
                (object o) => o.ToString()
            },
            {
                typeof(float),
                (object o) => o.ToString()
            },
            {
                typeof(double),
                (object o) => o.ToString()
            },
            {
                typeof(decimal),
                (object o) => o.ToString()
            },
            {
                typeof(char),
                (object o) => o.ToString()
            },
            {
                typeof(string),
                (object o) => o.ToString()
            },
            {
                typeof(DateTime),
                (object o) => ((DateTime)o).ToString("yyy-MM-dd HH:mm:ss")
            },
            {
                typeof(TimeSpan),
                (object o) => o.ToString()
            }
        };

        public static string[] GetColumnNames(Type type)
        {
            return (from p in type.GetProperties()
                    where IsValid(p)
                    select GetName(p)).ToArray();
        }

        public static string GetColumnName(Type type, string propertyName)
        {
            return GetName(type.GetProperty(propertyName));
        }

        public static bool IsValid(Type type, string propertyName)
        {
            return IsValid(type.GetProperty(propertyName));
        }

        public static bool IsValid(PropertyInfo info)
        {
            if (info.GetCustomAttributes(inherit: true).Any((object a) => a is DataTableIgnoreAttribute))
            {
                return false;
            }
            if (ConvertersFromString.Keys.Any((Type k) => info.PropertyType == k))
            {
                return true;
            }
            return false;
        }

        public static string GetColumnValue(object obj, string columnName)
        {
            PropertyInfo propertyInfo = (from p in obj.GetType().GetProperties()
                                         where GetName(p) == columnName
                                         select p).FirstOrDefault();
            if (propertyInfo == null)
            {
                throw new InvalidOperationException("The column name " + columnName + " could not be associated with any properties on the object of type " + obj.GetType().ToString());
            }
            object value = propertyInfo.GetValue(obj, null);
            if (value == null)
            {
                return null;
            }
            if (value is DateTime)
            {
                return ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss");
            }
            return value.ToString();
        }

        public static string GetProperyValue(object obj, string properyName)
        {
            Type propertyType = obj.GetType().GetProperty(properyName).PropertyType;
            return ConvertersToString[propertyType](obj.GetType().GetProperty(properyName).GetValue(obj, null));
        }

        public static void SetValue(object obj, string columnName, string value)
        {
            PropertyInfo propertyInfo = (from p in obj.GetType().GetProperties()
                                         where GetName(p) == columnName
                                         select p).FirstOrDefault();
            if (!(propertyInfo == null))
            {
                if (!ConvertersFromString.Keys.Any((Type k) => k == propertyInfo.PropertyType))
                {
                    throw new InvalidOperationException("Can not convert " + value + " to  property type " + propertyInfo.PropertyType.ToString() + " on object of type " + obj.GetType().ToString() + ".");
                }
                propertyInfo.SetValue(obj, ConvertersFromString[propertyInfo.PropertyType](value), null);
            }
        }

        private static string GetName(PropertyInfo info)
        {
            object obj = info.GetCustomAttributes(inherit: true).FirstOrDefault((object a) => a is ColumnNameAttribute);
            if (obj != null)
            {
                return (obj as ColumnNameAttribute).Name;
            }
            return info.Name;
        }

        public static void SyncCollection<T>(ObservableCollection<T> collection) where T : DataTableRowBase
        {
            collection.CollectionChanged += collection_CollectionChanged;
        }

        private static void collection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (DataTableRowBase item in e.NewItems.Cast<DataTableRowBase>())
                {
                    _ = item;
                }
            }
            else
            {
                if (e.Action != NotifyCollectionChangedAction.Remove)
                {
                    return;
                }
                foreach (DataTableRowBase item2 in e.OldItems.Cast<DataTableRowBase>())
                {
                    _ = item2;
                }
            }
        }
    }
}
