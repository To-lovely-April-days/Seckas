// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.PrivateActivator
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Collections.Generic;
using System.Reflection;

namespace Sagian.Stable.Reflection
{
  [Owner("Jason Parkhurst")]
  public static class PrivateActivator
  {
    private static object LockObj = new object();
    private static Dictionary<Type, ConstructorInfo> ConstructorsByType = new Dictionary<Type, ConstructorInfo>();

    public static object CreateInstance(Type objectType)
    {
      lock (PrivateActivator.LockObj)
      {
        ConstructorInfo constructor;
        if (!PrivateActivator.ConstructorsByType.TryGetValue(objectType, out constructor))
        {
          constructor = objectType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, new Type[0], (ParameterModifier[]) null);
          PrivateActivator.ConstructorsByType[objectType] = constructor != null ? constructor : throw new ArgumentException(string.Format("Class {0} has no constructors without arguments.", (object) objectType.FullName));
        }
        return constructor.Invoke(new object[0]);
      }
    }
  }
}
