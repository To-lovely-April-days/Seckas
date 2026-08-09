// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.ReflectionUtils
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  internal class ReflectionUtils
  {
    private static readonly Type Object_Type = typeof (object);

    public static FieldInfo[] DeepGetFields(Type on, BindingFlags flags)
    {
      flags |= BindingFlags.DeclaredOnly;
      ArrayList arrayList = new ArrayList();
      for (; on != ReflectionUtils.Object_Type; on = on.BaseType)
        arrayList.AddRange((ICollection) on.GetFields(flags));
      FieldInfo[] fields = new FieldInfo[arrayList.Count];
      arrayList.CopyTo((Array) fields);
      return fields;
    }
  }
}
