// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.ClassDeletedAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;

namespace Sagian.Stable.Serialization
{
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
  [Owner("Jason Parkhurst")]
  public class ClassDeletedAttribute : MapClassOnDeserializeAttribute
  {
    public ClassDeletedAttribute(string className)
      : base(className, typeof (DeletedClass).FullName, typeof (DeletedClass).Assembly.FullName)
    {
    }
  }
}
