 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Serialization
{
  [Tested(false)]
  [Owner("Jason Parkhurst")]
  public class ReflectionUtils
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

    public static void ShallowCopyFields(object from, object to)
    {
      foreach (FieldInfo field in ReflectionUtils.DeepGetFields(from.GetType(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        field.SetValue(to, field.GetValue(from));
    }
  }
}
