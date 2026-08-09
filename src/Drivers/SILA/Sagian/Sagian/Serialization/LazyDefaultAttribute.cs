 
using Sagian.TestingFramework;

namespace Sagian.Serialization
{
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class LazyDefaultAttribute : DefaultToAttribute
  {
    public LazyDefaultAttribute(object theValue)
      : base(theValue)
    {
      this.WriteOnlyIfNotDefault = true;
    }

    public LazyDefaultAttribute()
      : this((object) null)
    {
    }
  }
}
