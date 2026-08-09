
using System;

namespace Sagian.TestingFramework
{
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
  public class TestDefaultConstructorAttribute : Attribute
  {
    public object[] m_Args;

    public TestDefaultConstructorAttribute(params object[] Args) => this.m_Args = Args;

    public TestDefaultConstructorAttribute() => this.m_Args = new object[0];
  }
}
