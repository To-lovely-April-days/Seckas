
namespace Sagian.TestingFramework.Tests
{
  internal class FirstUnordered : TestSet
  {
    public void Go()
    {
      TestSet.Assert(OrderTests.OnTest == 0);
      ++OrderTests.OnTest;
    }
  }
}
