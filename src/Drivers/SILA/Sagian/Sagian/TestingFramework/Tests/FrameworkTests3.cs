
using System.Collections;
using System.Reflection;

namespace Sagian.TestingFramework.Tests
{
  [TestSet.ConstructOnce]
  [DoNotRunInheritedTests]
  internal class FrameworkTests3 : FrameworkTests
  {
    protected internal override void SetupOnce()
    {
      this.m_TestResults = new Hashtable(100);
      this.m_TestResultsByDesc = new Hashtable(100);
      this.m_Tester = new ClassTester(new TestSuccessDelegate(((FrameworkTests) this).TestSuccess), new TestFailureDelegate(((FrameworkTests) this).TestFailure));
      this.m_Tester.RunTestsOnAssembly(Assembly.Load("FrameworkTests"), "", "", "included,notincluded", "");
    }

    [Test(new object[] {"GoodTest1"}, RV = true)]
    [Test(new object[] {"BadTest4"}, RV = true)]
    [Test(new object[] {"BadTest5"}, RV = true)]
    [Test(new object[] {"GoodTest2"}, RV = true)]
    [Test(new object[] {"GoodTest4"}, RV = true)]
    [Test(new object[] {"GoodTest3"}, RV = true)]
    [Test(new object[] {"BadTest3"}, RV = true)]
    [Test(new object[] {"BadTest7"}, RV = true)]
    [Test(new object[] {"GoodTest5"}, RV = true)]
    [Test(new object[] {"GoodTest6"}, RV = true)]
    [Test(new object[] {"GoodTest7"}, RV = true)]
    [Test(new object[] {"BadTest1"}, RV = true)]
    [Test(new object[] {"BadTest2"}, RV = true)]
    [Test(new object[] {"BadTest10"}, RV = true)]
    [Test(new object[] {"BadTest6"}, RV = true)]
    [Test(new object[] {"EC123Int"}, RV = false)]
    [Test(new object[] {"BadTest8"}, RV = true)]
    [Test(new object[] {"BadTest9"}, RV = true)]
    [Test(new object[] {"EC123Str"}, RV = false)]
    public bool TestRun3(string sMethod) => this.m_TestResults[(object) sMethod] != null;
  }
}
