
using System;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
  public class DoNotRunInheritedTestsAttribute : Attribute
  {
  }
}
