 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class ClassDeletedAttribute : MapClassOnDeserializeAttribute
  {
    public ClassDeletedAttribute(string className)
      : base(className, typeof (DeletedClass).FullName, typeof (DeletedClass).Assembly.FullName)
    {
    }
  }
}
