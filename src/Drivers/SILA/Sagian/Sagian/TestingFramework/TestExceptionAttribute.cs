
using System;
using System.Reflection;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
  [Serializable]
  public class TestExceptionAttribute : TestAttribute
  {
    protected string m_sMessage;
    public bool IgnoreCase = true;
    public MessageMatchType MatchType = MessageMatchType.Substring;
    public Type ExceptionType;

    public TestExceptionAttribute(string sMessage)
      : this(sMessage, new object[0])
    {
    }

    public TestExceptionAttribute(string sMessage, params object[] Args)
      : base(Args)
    {
      this.m_sMessage = sMessage;
    }

    public override string TestDescription(Type OnClass, MethodInfo OnMethod)
    {
      string str1 = this.ExceptionType == null ? "Exception" : this.ExceptionType.Name;
      switch (this.MatchType)
      {
        case MessageMatchType.Substring:
          str1 += " with the following string in the message text: ";
          break;
        case MessageMatchType.Exact:
          str1 += " with exact message text of ";
          break;
        case MessageMatchType.Prefix:
          str1 += " with message text prefixed by ";
          break;
        case MessageMatchType.Postfix:
          str1 += " with message text postfixed by ";
          break;
      }
      string str2 = str1 + "\"" + this.m_sMessage + "\"";
      string str3 = this.IgnoreCase ? str2 + " (case-insensitive)" : str2 + " (case-sensitive)";
      return string.Format("{0}.{1}({2}) - expecting {3}", (object) OnClass.FullName, (object) OnMethod.Name, (object) this.ArgsToString(this.m_Args), (object) str3);
    }

    public void CheckException(Exception xE)
    {
      if (this.ExceptionType != null && this.ExceptionType != ((object) xE).GetType())
        throw new Exception(string.Format("The wrong exception type was thrown;  expected {0}, got {1}", (object) this.ExceptionType, (object) ((object) xE).GetType()));
      string str;
      if (this.IgnoreCase)
      {
        this.m_sMessage = this.m_sMessage.ToLower();
        str = xE.Message.ToLower();
      }
      else
        str = xE.Message;
      bool flag;
      switch (this.MatchType)
      {
        case MessageMatchType.Substring:
          flag = str.IndexOf(this.m_sMessage) != -1;
          break;
        case MessageMatchType.Exact:
          flag = this.m_sMessage == str;
          break;
        case MessageMatchType.Prefix:
          flag = str.StartsWith(this.m_sMessage);
          break;
        case MessageMatchType.Postfix:
          flag = str.EndsWith(this.m_sMessage);
          break;
        default:
          return;
      }
      if (!flag)
        throw new Exception("Error message was \"" + xE.Message + "\", expected \"" + this.m_sMessage + "\" (" + this.MatchType.ToString() + ")");
    }

    public override void RunTest(object RunOn, MethodInfo Method)
    {
      try
      {
        base.RunTest(RunOn, Method);
      }
      catch (TargetInvocationException ex)
      {
        this.CheckException(ex.InnerException);
        return;
      }
      catch (Exception ex)
      {
        this.CheckException(ex);
        return;
      }
      throw new Exception("No exception was fired.");
    }
  }
}
