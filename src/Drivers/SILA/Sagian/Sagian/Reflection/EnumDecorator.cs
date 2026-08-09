 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace Sagian.Reflection
{
  [Owner("Jason Parkhurst")]
  public class EnumDecorator
  {
    [ThreadStatic]
    private static Hashtable _TypeToValueMap;

    private static Hashtable TypeToValueMap
    {
      get
      {
        if (EnumDecorator._TypeToValueMap == null)
          EnumDecorator._TypeToValueMap = new Hashtable();
        return EnumDecorator._TypeToValueMap;
      }
    }

    private static IDictionary MakeValueMap(Type type)
    {
      IDictionary dictionary1 = (IDictionary) new Hashtable();
      foreach (FieldInfo field in type.GetFields(BindingFlags.Static | BindingFlags.Public))
      {
        IDictionary dictionary2 = (IDictionary) new HybridDictionary(true);
        foreach (EnumDecorationAttribute customAttribute in (EnumDecorationAttribute[]) field.GetCustomAttributes(typeof (EnumDecorationAttribute), true))
          dictionary2[(object) customAttribute.Key] = customAttribute.Value;
        dictionary1[field.GetValue((object) null)] = (object) dictionary2;
      }
      return dictionary1;
    }

    private static IDictionary GetValueMap(Type type)
    {
      if (!(EnumDecorator.TypeToValueMap[(object) type] is IDictionary valueMap))
      {
        valueMap = EnumDecorator.MakeValueMap(type);
        EnumDecorator.TypeToValueMap[(object) type] = (object) valueMap;
      }
      return valueMap;
    }

    public static object GetDecoration(Enum val, string key)
    {
      Type type = val.GetType();
      if (!(EnumDecorator.GetValueMap(type)[(object) val] is IDictionary dictionary))
        throw new Exception(string.Format("An instance of the {0} enum has an invalid value: {1}", (object) type.FullName, (object) val));
      return dictionary[(object) key];
    }

    public static object DecorationToValue(Type enumType, string key, object value)
    {
      foreach (DictionaryEntry dictionaryEntry in EnumDecorator.GetValueMap(enumType))
      {
        IDictionary dictionary = dictionaryEntry.Value as IDictionary;
        object obj = dictionary[(object) key];
        if ((!(value is string) || !(obj is string) ? object.Equals(obj, value) : string.Compare((string) value, (string) obj, true) == 0) && dictionary.Contains((object) key))
          return dictionaryEntry.Key;
      }
      return (object) null;
    }
  }
}
