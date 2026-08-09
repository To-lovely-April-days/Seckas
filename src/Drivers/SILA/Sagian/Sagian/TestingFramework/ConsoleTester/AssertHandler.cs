
using System;
using System.Diagnostics;
using System.Text;

namespace Sagian.TestingFramework.ConsoleTester
{
  internal class AssertHandler : TraceListener
  {
    public override void Fail(string str)
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append("---- DEBUG ASSERTION FAILED ----\n");
      stringBuilder.Append("---- Assert Short Message ----\n");
      stringBuilder.Append(str + "\n");
      stringBuilder.Append((object) new StackTrace());
      throw new Exception(stringBuilder.ToString());
    }

    public override void Fail(string str1, string str2)
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append("---- DEBUG ASSERTION FAILED ----\n");
      stringBuilder.Append("---- Assert Short Message ----\n");
      stringBuilder.Append(str1 + "\n");
      stringBuilder.Append("---- Assert Long Message ----\n");
      stringBuilder.Append(str2 + "\n");
      stringBuilder.Append((object) new StackTrace());
      throw new Exception(stringBuilder.ToString());
    }

    public override void Write(string str) => Debugger.Log(0, "", str);

    public override void WriteLine(string str) => Debugger.Log(0, "", str + "\r\n");
  }
}
