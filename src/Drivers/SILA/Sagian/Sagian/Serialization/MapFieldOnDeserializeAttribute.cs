 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class MapFieldOnDeserializeAttribute : Attribute
  {
    internal string From;
    internal string To;

    public MapFieldOnDeserializeAttribute(string from, string to)
    {
      this.From = from;
      this.To = to;
    }
  }
}
