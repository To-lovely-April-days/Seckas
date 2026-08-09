
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class WriteOnlyAttribute : Attribute
  {
  }
}
