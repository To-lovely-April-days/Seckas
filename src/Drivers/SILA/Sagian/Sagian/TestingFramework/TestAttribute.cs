
using System;
using System.Reflection;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
  [Serializable]
  public class TestAttribute : Attribute, IComparable
  {
    protected object[] m_Args;
    protected object m_ReturnValue;
    protected bool m_bHasReturnValue = false;
    protected string m_sCategories = "";
    public object[] ConstructorArgs;
    public int Order;

    public int CompareTo(object obj) => this.Order - ((TestAttribute) obj).Order;

    public string Categories
    {
      get => this.m_sCategories;
      set => this.m_sCategories = value;
    }

    public string Cat
    {
      get => this.Categories;
      set => this.Categories = value;
    }

    public object ReturnValue
    {
      get => this.m_ReturnValue;
      set
      {
        this.m_bHasReturnValue = true;
        this.m_ReturnValue = value;
      }
    }

    public object RV
    {
      get => this.ReturnValue;
      set => this.ReturnValue = value;
    }

    public TestAttribute()
      : this(new object[0])
    {
    }

    public TestAttribute(params object[] Args)
    {
      if (Args == null)
        this.m_Args = new object[1];
      else
        this.m_Args = Args;
    }

    protected string ArgsToString(object[] Args)
    {
      string str1 = "";
      foreach (object Args1 in Args)
      {
        string str2;
        switch (Args1)
        {
          case string _:
            str2 = "\"" + Args1.ToString() + "\"";
            break;
          case Array _:
            str2 = "new object[] {" + this.ArgsToString((object[]) Args1) + "}";
            break;
          default:
            str2 = Convert.ToString(Args1);
            break;
        }
        str1 = !(str1 == "") ? str1 + "," + str2 : str2;
      }
      return str1;
    }

    public virtual string TestDescription(Type OnClass, MethodInfo OnMethod)
    {
      string str1 = !this.m_bHasReturnValue ? "" : "=" + this.m_ReturnValue;
      string str2 = string.Format("{0}.{1}({2}){3}", (object) OnClass.FullName, (object) OnMethod.Name, (object) this.ArgsToString(this.m_Args), (object) str1);
      string str3 = "";
      if (this.ConstructorArgs != null)
        str3 = string.Format(", constructor({0})", (object) this.ArgsToString(this.ConstructorArgs));
      return str2 + str3;
    }

    public virtual void CheckReturn(object ActualReturnValue, MethodInfo Method)
    {
      if (this.m_bHasReturnValue && !object.Equals(this.m_ReturnValue, ActualReturnValue))
        throw new Exception(string.Format("Expected {0}, got {1}", this.m_ReturnValue, ActualReturnValue));
    }

    public virtual void RunTest(object RunOn, MethodInfo Method) => this.CheckReturn(Method.Invoke(RunOn, this.m_Args), Method);

    public virtual object ConstructObject(Type OnClass, MethodInfo Method)
    {
      object obj = (this.ConstructorArgs == null ? ConstructorWrapper.BuildDefaultWrapper(OnClass) : ConstructorWrapper.BuildWrapperFromArgs(OnClass, this.ConstructorArgs)).Call();
      if (obj is TestSet)
        ((TestSet) obj).SetupOnce();
      return obj;
    }
  }
}
