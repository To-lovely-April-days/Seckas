  
using Sagian.TestingFramework;
using System;

namespace Sagian.DataStructures
{
  [Owner("Jason Parkhurst")]
  public class CannotSetReadonlyFieldOrPropertyException : Exception
  {
    public CannotSetReadonlyFieldOrPropertyException(string message)
      : base(message)
    {
    }
  }
}
