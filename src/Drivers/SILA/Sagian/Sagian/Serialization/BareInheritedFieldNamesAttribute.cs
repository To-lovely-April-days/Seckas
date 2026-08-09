 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
  public class BareInheritedFieldNamesAttribute : Attribute
  {
  }
}
