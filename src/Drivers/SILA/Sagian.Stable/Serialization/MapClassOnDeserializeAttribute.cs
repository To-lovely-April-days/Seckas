// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MapClassOnDeserializeAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
  public class MapClassOnDeserializeAttribute : Attribute
  {
    internal string FromClass;
    internal string ToClass;
    internal string ToAssembly;

    public MapClassOnDeserializeAttribute(string fromClass, string toClass)
      : this(fromClass, toClass, "")
    {
    }

    public MapClassOnDeserializeAttribute(string fromClass, string toClass, string toAssembly)
    {
      this.ToClass = toClass;
      this.ToAssembly = toAssembly;
      this.FromClass = fromClass;
    }
  }
}
