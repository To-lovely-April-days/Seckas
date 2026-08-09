
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.TestingFramework.Tests
{
  [TestSet.ConstructOnce]
  internal class FrameworkTests : TestSet
  {
    //protected ClassTester m_Tester;
    protected Hashtable m_TestResults;
    protected Hashtable m_TestResultsByDesc;

    protected void TestFailure(TestDescription Desc, Exception x)
    {
      this.m_TestResultsByDesc[(object) Desc.Description] = (object) new FrameworkTests.TestResultRec(true, Desc, x);
      if (Desc.TestedMethod == null)
        this.m_TestResults[(object) Desc.TestedType.Name] = (object) new FrameworkTests.TestResultRec(true, Desc, x);
      else
        this.m_TestResults[(object) Desc.TestedMethod.Name] = (object) new FrameworkTests.TestResultRec(true, Desc, x);
    }

    protected void TestSuccess(TestDescription Desc)
    {
      this.m_TestResultsByDesc[(object) Desc.Description] = (object) new FrameworkTests.TestResultRec(false, Desc, (Exception) null);
      this.m_TestResults[(object) Desc.TestedMethod.Name] = (object) new FrameworkTests.TestResultRec(false, Desc, (Exception) null);
    }

    protected internal override void SetupOnce()
    {
      this.m_TestResults = new Hashtable(100);
      this.m_TestResultsByDesc = new Hashtable(100);
      //this.m_Tester = new ClassTester(new TestSuccessDelegate(this.TestSuccess), new TestFailureDelegate(this.TestFailure));
      //this.m_Tester.RunTestsOnAssembly(Assembly.Load(nameof (FrameworkTests)), "", "", "", "NOTINCLUDED");
    }

    [Test(new object[] {"BadTest8"}, RV = false)]
    [Test(new object[] {"BadTest4"}, RV = false)]
    [Test(new object[] {"BadTest5"}, RV = false)]
    [Test(new object[] {"BadTest6"}, RV = false)]
    [Test(new object[] {"BadTest7"}, RV = false)]
    [Test(new object[] {"BadTest2"}, RV = false)]
    [Test(new object[] {"BadTest1"}, RV = false)]
    [Test(new object[] {"BadTest9"}, RV = false)]
    [Test(new object[] {"BadTest10"}, RV = false)]
    [Test(new object[] {"BadTest3"}, RV = false)]
    public bool TestRun(string sMethod) => this.m_TestResults[(object) sMethod] != null;

    [FrameworkTests.TestS("CheckType1")]
    [Test(new object[] {"TestAssertFalse1", true, ""})]
    [Test(new object[] {"TestAssertFalse2", true, "foo"})]
    [Test(new object[] {"TestFail1", true, ""})]
    [Test(new object[] {"TestFail2", true, "foop"})]
    [FrameworkTests.TestS("CheckSetup")]
    [FrameworkTests.TestS("CheckSetup2")]
    [FrameworkTests.TestS("CheckSetup3")]
    [FrameworkTests.TestS("CheckSetupCO")]
    [FrameworkTests.TestS("CheckSetupCO2")]
    [FrameworkTests.TestS("CheckSetupCO3")]
    [Test(new object[] {"TestWrongReturnType", true, ""})]
    [Test(new object[] {"TestWrongReturnType2", true, ""})]
    [Test(new object[] {"TestTooManyArgs1", true, "Parameter count mismatch"})]
    [Test(new object[] {"TestTooManyArgs2", true, "Parameter count mismatch"})]
    [Test(new object[] {"TestTooManyArgs3", true, "Parameter count mismatch"})]
    [FrameworkTests.TestS("TestRVBoolSuccess")]
    [FrameworkTests.TestS("TestRVIntSuccess")]
    [FrameworkTests.TestS("TestRVDoubleSuccess")]
    [FrameworkTests.TestS("TestRVStringSuccess")]
    [Test(new object[] {"TestRVBoolFail", true, ""})]
    [Test(new object[] {"TestRVIntFail", true, ""})]
    [Test(new object[] {"TestRVDoubleFail", true, ""})]
    [Test(new object[] {"TestRVStringFail", true, ""})]
    [FrameworkTests.TestS("SimpleException")]
    [FrameworkTests.TestS("SubstrException")]
    [FrameworkTests.TestS("SubstrException2")]
    [FrameworkTests.TestS("SubstrException3")]
    [FrameworkTests.TestS("SubstrException4")]
    [Test(new object[] {"SubstrExceptionFail", true, "message was \"foo\", expected \"bb\""})]
    [FrameworkTests.TestS("PrefixException")]
    [FrameworkTests.TestS("PrefixException2")]
    [Test(new object[] {"PrefixExceptionFail", true, "message was \"foo\", expected \"bb\""})]
    [Test(new object[] {"PrefixExceptionFail2", true, "message was \"foo\", expected \"oo\""})]
    [Test(new object[] {"PrefixExceptionFail3", true, "message was \"foo\", expected \"Fs\""})]
    [FrameworkTests.TestS("PostfixException")]
    [FrameworkTests.TestS("PostfixException2")]
    [Test(new object[] {"PostfixExceptionFail", true, "message was \"foo\", expected \"bb\""})]
    [Test(new object[] {"PostfixExceptionFail2", true, "message was \"foo\", expected \"Fo\""})]
    [Test(new object[] {"PostfixExceptionFail3", true, "message was \"foo\", expected \"os\""})]
    [FrameworkTests.TestS("ExactException")]
    [FrameworkTests.TestS("ExactException2")]
    [Test(new object[] {"ExactExceptionFail", true, "message was \"foo\", expected \"bb\""})]
    [Test(new object[] {"ExactExceptionFail2", true, "message was \"foo\", expected \"Fo\""})]
    [Test(new object[] {"ExactExceptionFail3", true, "message was \"foo\", expected \"os\""})]
    [FrameworkTests.TestS("ConsiderCaseSubstr")]
    [Test(new object[] {"ConsiderCaseSubstrFail", true, ""})]
    [FrameworkTests.TestS("ConsiderCaseExact")]
    [Test(new object[] {"ConsiderCaseExactFail", true, ""})]
    [FrameworkTests.TestS("ConsiderCasePostfix")]
    [Test(new object[] {"ConsiderCasePostfixFail", true, ""})]
    [FrameworkTests.TestS("ConsiderCasePrefix")]
    [Test(new object[] {"ConsiderCasePrefixFail", true, ""})]
    [FrameworkTests.TestS("EC123Int")]
    [FrameworkTests.TestS("EC123Str")]
    [Test(new object[] {"BadConstructorArgs", true, "The supplied constructor args do not resolve to any of the constructors for the class."})]
    [Test(new object[] {"BadConstructorArgs2", true, "The supplied constructor args do not resolve to any of the constructors for the class."})]
    [Test(new object[] {"BadConstructorArgs3", true, "There is no constructor without args available in the given class, and no TestDefaultConstructor attribute applied to the class."})]
    [FrameworkTests.TestS("TestDefaultConstruct")]
    [Test(new object[] {"TestDefaultConstructFail", true, "There is no constructor available which matches the arguments given by the TestDefaultConstructor attribute on this class."})]
    [Test(new object[] {"TestDefaultConstructFailNoArg", true, "There is no constructor available which matches the arguments given by the TestDefaultConstructor attribute on this class."})]
    [FrameworkTests.TestS("TestDefaultConstructNoFailNoArg")]
    [FrameworkTests.TestS("TestAutoConstruct")]
    [FrameworkTests.TestS("TestAutoConstructStatic")]
    [FrameworkTests.TestS("TestDefaultConstructStatic")]
    [FrameworkTests.TestS("PrivTrue")]
    [FrameworkTests.TestS("CheckType2")]
    [Test(new object[] {"CheckTypeFail", true, "The wrong exception type was thrown;  expected FrameworkTests.ExceptionType1, got FrameworkTests.ExceptionType2"})]
    [Test(new object[] {"SetupFailTest", true, "Setup failed"})]
    [Test(new object[] {"TestExceptionsFromSetupOnce", true, "SetupOnce failed"})]
    [Test(new object[] {"TeardownFailTest", true, "Teardown failed"})]
    [Test(new object[] {"TestExceptionsFromTeardownOnce", true, "TeardownOnce failed"})]
    [FrameworkTests.TestS("PrivVoid")]
    [FrameworkTests.TestS("ProtTrue")]
    [FrameworkTests.TestS("ProtVoid")]
    [FrameworkTests.TestS("PubTrue")]
    [FrameworkTests.TestS("PubVoid")]
    [FrameworkTests.TestS("NoArgs")]
    [FrameworkTests.TestS("OneInt")]
    [FrameworkTests.TestS("FiveInts")]
    [FrameworkTests.TestS("FiveDoubles")]
    [FrameworkTests.TestS("FiveStrings")]
    [FrameworkTests.TestS("TwoArrays")]
    [FrameworkTests.TestS("TestAssertTrue")]
    [FrameworkTests.TestS("TestNullArg")]
    public void Expect(string sMethod, bool bFailure, string sExceptionMessage)
    {
      FrameworkTests.TestResultRec testResult = (FrameworkTests.TestResultRec) this.m_TestResults[(object) sMethod];
      if (testResult == null)
        throw new Exception("Method was not tested: " + sMethod);
      if (!testResult.bTestFailed && bFailure)
        throw new Exception("Method " + sMethod + " did not fail as expected.");
      if (testResult.bTestFailed && !bFailure)
        throw new Exception(string.Format("Method failed unexpectedly: {0}", testResult.Exception == null ? (object) "Incorrect return value" : (object) testResult.Exception.Message));
      if (bFailure && sExceptionMessage != "" && (testResult.Exception == null || testResult.Exception.Message.ToLower().IndexOf(sExceptionMessage.ToLower()) < 0))
        throw new Exception(string.Format("Method {0} did not throw an exception with the right message.  Got \"{1}\", expected \"{2}\"", (object) sMethod, (object) testResult.Exception.Message, (object) sExceptionMessage));
    }

    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=1")]
    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=6")]
    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=7")]
    [Test(new object[] {"FrameworkTests.TestArgs.FiveStringsX(\"2\",\"3\",\"4\",\"5\",\"6\") - expecting Exception with the following string in the message text: \"foo\" (case-insensitive)", true, ""})]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=1")]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=2")]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=3")]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=4")]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=5")]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=6")]
    [FrameworkTests.TestS("FrameworkTests.OrderMatters.Counter()=7")]
    [FrameworkTests.TestS("FrameworkTests.TestArgs.FiveStrings(\"1\",\"2\",\"3\",\"4\",\"5\")")]
    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=2")]
    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=3")]
    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=4")]
    [FrameworkTests.TestS("FrameworkTests.OrderMattersInherited.Counter()=5")]
    [FrameworkTests.TestS("FrameworkTests.TestArgs.FiveStringsX(\"a\",\"2\",\"3\",\"4\",\"5\")")]
    [FrameworkTests.TestS("FrameworkTests.TestArgs.FiveStringsX(\"b\",\"2\",\"3\",\"4\",\"5\")")]
    [FrameworkTests.TestS("FrameworkTests.TestArgs.FiveStringsX(\"c\",\"2\",\"3\",\"4\",\"5\")")]
    [FrameworkTests.TestS("FrameworkTests.TestArgs.FiveStringsX(\"d\",\"2\",\"3\",\"4\",\"5\")")]
    public void MultiExpect(string sDescription, bool bFailure, string sExceptionMessage)
    {
      FrameworkTests.TestResultRec testResultRec = (FrameworkTests.TestResultRec) this.m_TestResultsByDesc[(object) sDescription];
      if (testResultRec == null)
        throw new Exception("Test was not run: " + sDescription);
      if (!testResultRec.bTestFailed && bFailure)
        throw new Exception("Test " + sDescription + " did not fail as expected.");
      if (testResultRec.bTestFailed && !bFailure)
        throw new Exception(string.Format("Test failed unexpectedly: {0}", testResultRec.Exception == null ? (object) "Incorrect return value" : (object) testResultRec.Exception.Message));
      if (bFailure && sExceptionMessage != "" && (testResultRec.Exception == null || testResultRec.Exception.Message.ToLower().IndexOf(sExceptionMessage.ToLower()) < 0))
        throw new Exception(string.Format("Test {0} did not throw an exception with the right message.  Got \"{1}\", expected \"{2}\"", (object) sDescription, (object) testResultRec.Exception.Message, (object) sExceptionMessage));
    }

    public void SkippingInherited() => TestSet.Assert(this.m_TestResultsByDesc[(object) "FrameworkTests.OrderMattersInheritedSkip.Counter()=1"] == null);

    protected class TestResultRec
    {
      public bool bTestFailed;
      public TestDescription Description;
      public Exception Exception;

      public TestResultRec(bool bTestFailed, TestDescription Description, Exception Exception)
      {
        this.bTestFailed = bTestFailed;
        this.Description = Description;
        this.Exception = Exception;
      }
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
    private class TestS : TestAttribute
    {
      public TestS(string s)
        : base((object) s, (object) false, (object) "")
      {
      }
    }
  }
}
