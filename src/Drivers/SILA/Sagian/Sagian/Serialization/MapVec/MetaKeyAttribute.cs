 
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Serialization.MapVec
{
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum, AllowMultiple = true, Inherited = true)]
  [Tested]
  public class MetaKeyAttribute : Attribute
  {
    [ThreadStatic]
    private static Hashtable _TypeToMetaKeyAttributes;
    private Type _CameFromType;
    private static Hashtable TypeNameToAdditionalAttributes = new Hashtable();

    private static Hashtable TypeToMetaKeyAttributes
    {
      get
      {
        if (MetaKeyAttribute._TypeToMetaKeyAttributes == null)
          MetaKeyAttribute._TypeToMetaKeyAttributes = new Hashtable();
        return MetaKeyAttribute._TypeToMetaKeyAttributes;
      }
    }

    public Type CameFromType => this._CameFromType;

    protected virtual void WriteMetaKeys(WriteMetaKeyHandler writer, Type type)
    {
    }

    protected virtual int MetaKeyCount => 0;

    private static void AddUniqueByType(ArrayList addTo, Attribute toAdd)
    {
      Type type = toAdd.GetType();
      foreach (object obj in addTo)
      {
        if (obj.GetType() == type)
          return;
      }
      addTo.Add((object) toAdd);
    }

    public static ICollection AdditionalTypes => MetaKeyAttribute.TypeNameToAdditionalAttributes.Keys;

    public static void PredefineMetaKeys(string type, MetaKeyAttribute[] atts) => MetaKeyAttribute.TypeNameToAdditionalAttributes[(object) type] = (object) atts;

    private static MetaKeyAttribute[] GetCustomAttributes(Type type)
    {
      MetaKeyAttribute[] additionalAttribute = (MetaKeyAttribute[]) MetaKeyAttribute.TypeNameToAdditionalAttributes[(object) (type.FullName + ", " + type.Assembly.GetName().Name)];
      if (additionalAttribute == null)
        return (MetaKeyAttribute[]) type.GetCustomAttributes(typeof (MetaKeyAttribute), false);
      MetaKeyAttribute[] customAttributes1 = (MetaKeyAttribute[]) type.GetCustomAttributes(typeof (MetaKeyAttribute), false);
      MetaKeyAttribute[] customAttributes2 = new MetaKeyAttribute[customAttributes1.Length + additionalAttribute.Length];
      customAttributes1.CopyTo((Array) customAttributes2, 0);
      additionalAttribute.CopyTo((Array) customAttributes2, customAttributes1.Length);
      return customAttributes2;
    }

    public static ArrayList GetAttributes(Type type) => MetaKeyAttribute.GetAttributes(type, true);

    public static ArrayList GetAttributes(Type type, bool includeInherited)
    {
      ArrayList addTo;
      if (includeInherited && MetaKeyAttribute.TypeToMetaKeyAttributes.Contains((object) type))
      {
        addTo = (ArrayList) MetaKeyAttribute.TypeToMetaKeyAttributes[(object) type];
      }
      else
      {
        addTo = new ArrayList();
        for (Type type1 = type; type1 != typeof (object); type1 = type1.BaseType)
        {
          foreach (MetaKeyAttribute customAttribute in MetaKeyAttribute.GetCustomAttributes(type1))
          {
            customAttribute._CameFromType = type1;
            MetaKeyAttribute.AddUniqueByType(addTo, (Attribute) customAttribute);
          }
          if (!includeInherited)
            return addTo;
        }
        MetaKeyAttribute.TypeToMetaKeyAttributes[(object) type] = (object) addTo;
      }
      return addTo;
    }

    public static int GetMetaKeyCount(Type type)
    {
      if (type == null)
        return 0;
      ArrayList attributes = MetaKeyAttribute.GetAttributes(type);
      int metaKeyCount = 0;
      for (int index = 0; index < attributes.Count; ++index)
        metaKeyCount += ((MetaKeyAttribute) attributes[index]).MetaKeyCount;
      return metaKeyCount;
    }

    public static void WriteOutMetaKeys(WriteMetaKeyHandler writer, Type type)
    {
      if (type == null)
        return;
      ArrayList attributes = MetaKeyAttribute.GetAttributes(type);
      for (int index = 0; index < attributes.Count; ++index)
        ((MetaKeyAttribute) attributes[index]).WriteMetaKeys(writer, type);
    }
  }
}
