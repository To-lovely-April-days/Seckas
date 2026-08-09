// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.FastFieldReflection
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Stable.Reflection
{
  public class FastFieldReflection
  {
    public static object GetValue(FieldInfo field, object o) => FormatterServices.GetObjectData(o, new MemberInfo[1]
    {
      (MemberInfo) field
    })[0];

    public static void SetValue(FieldInfo field, object o, object value) => FormatterServices.PopulateObjectMembers(o, new MemberInfo[1]
    {
      (MemberInfo) field
    }, new object[1]{ value });
  }
}
