 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  [Tested(false, RolledInto = typeof (VersionableObjectSupport))]
  public class ReadOnlyAttribute : DefaultToAttribute
  {
    public ReadOnlyAttribute(object theValue)
      : base(theValue)
    {
    }

    public ReadOnlyAttribute()
      : base((object) null)
    {
    }
  }
}
