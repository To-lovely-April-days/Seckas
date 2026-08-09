// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.EnumDecorator
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Sagian.Stable.Reflection
{
  [Owner("Jason Parkhurst")]
  public static class EnumDecorator
  {
    [ThreadStatic]
    private static LazyCache<Type, Dictionary<object, EnumDecorator.StrObjMap>> TypeToValueMap;

    private static Dictionary<object, EnumDecorator.StrObjMap> MakeValueMap(
      Type type)
    {
      Dictionary<object, EnumDecorator.StrObjMap> dictionary = new Dictionary<object, EnumDecorator.StrObjMap>();
      foreach (FieldInfo field in type.GetFields(BindingFlags.Static | BindingFlags.Public))
      {
        EnumDecorator.StrObjMap strObjMap = new EnumDecorator.StrObjMap();
        foreach (EnumDecorationAttribute customAttribute in (EnumDecorationAttribute[]) field.GetCustomAttributes(typeof (EnumDecorationAttribute), true))
          strObjMap[customAttribute.Key] = customAttribute.Value;
        dictionary[field.GetValue((object) null)] = strObjMap;
      }
      return dictionary;
    }

    private static Dictionary<object, EnumDecorator.StrObjMap> GetValueMap(
      Type type)
    {
      return EnumDecorator.TypeToValueMap.Get<Type>(type, type, (LazyCache<Type, Dictionary<object, EnumDecorator.StrObjMap>>.CreateProc<Dictionary<object, EnumDecorator.StrObjMap>, Type>) (t => EnumDecorator.MakeValueMap(t)));
    }

    public static object GetDecoration(Enum val, string key)
    {
      Type type = val.GetType();
      EnumDecorator.StrObjMap strObjMap;
      if (!EnumDecorator.GetValueMap(type).TryGetValue((object) val, out strObjMap))
        throw new ArgumentException(string.Format("An instance of the {0} enum has an invalid value: {1}", (object) type.FullName, (object) val));
      object obj;
      return !strObjMap.TryGetValue(key, out obj) ? (object) null : obj;
    }

    public static object DecorationToValue(Type enumType, string key, object value)
    {
      foreach (KeyValuePair<object, EnumDecorator.StrObjMap> keyValuePair in EnumDecorator.GetValueMap(enumType))
      {
        EnumDecorator.StrObjMap strObjMap = keyValuePair.Value;
        object obj;
        if (!strObjMap.TryGetValue(key, out obj))
          obj = (object) null;
        if ((!(value is string) || !(obj is string) ? object.Equals(obj, value) : string.Compare((string) value, (string) obj, true, CultureInfo.InvariantCulture) == 0) && strObjMap.ContainsKey(key))
          return keyValuePair.Key;
      }
      return (object) null;
    }

    private class StrObjMap : Dictionary<string, object>
    {
      public StrObjMap()
        : base((IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase)
      {
      }
    }
  }
}
