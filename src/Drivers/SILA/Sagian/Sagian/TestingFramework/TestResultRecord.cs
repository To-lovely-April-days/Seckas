
using System;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [Serializable]
  public class TestResultRecord
  {
    public bool bSuccess;
    public string sTestDesc;
    public string sStackTrace;
    public string sExceptionText;

    public TestResultRecord(
      bool bSuccess,
      string sTestDesc,
      string sStackTrace,
      string sExceptionText)
    {
      this.bSuccess = bSuccess;
      this.sTestDesc = sTestDesc;
      this.sStackTrace = sStackTrace;
      this.sExceptionText = sExceptionText;
    }
  }
}
