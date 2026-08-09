 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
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
