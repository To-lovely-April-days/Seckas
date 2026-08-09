
using System;
using System.Reflection;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [Serializable]
  public class TestDescription
  {
    private string m_sDescription;
    private TestAttribute m_TestAttribute;
    private Type m_TestedType;
    private MethodInfo m_TestedMethod;

    public MethodInfo TestedMethod
    {
      get => this.m_TestedMethod;
      set => this.m_TestedMethod = value;
    }

    public Type TestedType
    {
      get => this.m_TestedType;
      set => this.m_TestedType = value;
    }

    public TestAttribute TestAttribute
    {
      get => this.m_TestAttribute;
      set => this.m_TestAttribute = value;
    }

    public string Description => this.m_sDescription;

    public TestDescription(
      string description,
      TestAttribute Test,
      Type TestedType,
      MethodInfo TestedMethod)
    {
      this.m_sDescription = description;
      this.m_TestAttribute = Test;
      this.m_TestedType = TestedType;
      this.m_TestedMethod = TestedMethod;
    }
  }
}
