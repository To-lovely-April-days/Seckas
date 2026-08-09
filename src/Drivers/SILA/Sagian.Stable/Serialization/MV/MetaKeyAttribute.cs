// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.MetaKeyAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using System;
using System.Collections.Generic;

namespace Sagian.Stable.Serialization.MV
{
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum, AllowMultiple = true, Inherited = true)]
  public class MetaKeyAttribute : Attribute
  {
    [ThreadStatic]
    private static LazyCache<Type, List<MetaKeyAttribute>> TypeToMetaKeyAttributes;
    private Type _CameFromType;

    public Type CameFromType => this._CameFromType;

    protected virtual void WriteMetaKeys(WriteMetaKeyHandler writer, Type type)
    {
    }

    protected virtual int MetaKeyCount => 0;

    private static void AddUniqueByType<T>(List<T> addTo, T toAdd)
    {
      Type type = toAdd.GetType();
      foreach (T obj in addTo)
      {
        if (((object) obj).GetType() == type)
          return;
      }
      addTo.Add(toAdd);
    }

    private static MetaKeyAttribute[] GetCustomAttributes(Type type) => (MetaKeyAttribute[]) type.GetCustomAttributes(typeof (MetaKeyAttribute), false);

    private static List<MetaKeyAttribute> GetAttributes(Type type) => MetaKeyAttribute.TypeToMetaKeyAttributes.Get<Type>(type, type, (LazyCache<Type, List<MetaKeyAttribute>>.CreateProc<List<MetaKeyAttribute>, Type>) (t =>
    {
      List<MetaKeyAttribute> addTo = new List<MetaKeyAttribute>();
      for (Type type1 = t; type1 != typeof (object); type1 = type1.BaseType)
      {
        foreach (MetaKeyAttribute customAttribute in MetaKeyAttribute.GetCustomAttributes(type1))
        {
          customAttribute._CameFromType = type1;
          MetaKeyAttribute.AddUniqueByType<MetaKeyAttribute>(addTo, customAttribute);
        }
      }
      return addTo;
    }));

    public static int GetMetaKeyCount(Type type)
    {
      if (type == null)
        return 0;
      int metaKeyCount = 0;
      foreach (MetaKeyAttribute attribute in MetaKeyAttribute.GetAttributes(type))
        metaKeyCount += attribute.MetaKeyCount;
      return metaKeyCount;
    }

    public static void WriteOutMetaKeys(WriteMetaKeyHandler writer, Type type)
    {
      if (type == null)
        return;
      foreach (MetaKeyAttribute attribute in MetaKeyAttribute.GetAttributes(type))
        attribute.WriteMetaKeys(writer, type);
    }
  }
}
