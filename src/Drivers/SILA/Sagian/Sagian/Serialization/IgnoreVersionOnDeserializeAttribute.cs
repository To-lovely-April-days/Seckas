 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class IgnoreVersionOnDeserializeAttribute : Attribute
  {
  }
}
