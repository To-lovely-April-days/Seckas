 
using Sagian.TestingFramework;
using System;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  public class PortException : Exception
  {
    public PortException(string message)
      : base(message)
    {
    }
  }
}
