
using System;

namespace Sagian.TestingFramework
{
  [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
  [Tested(true, Exempt = true)]
  public class TestOwnerAttribute : OwnerAttribute
  {
    public TestOwnerAttribute(string name)
      : base(name)
    {
    }
  }
}
