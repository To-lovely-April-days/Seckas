 

using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization.MapVec
{
  [Tested(true)]
  public class FormatterException : Exception
  {
    public FormatterException(string m)
      : base(m)
    {
    }
  }
}
