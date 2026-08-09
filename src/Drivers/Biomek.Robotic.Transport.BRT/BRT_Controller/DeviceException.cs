 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class DeviceException : Exception
  {
    public DeviceException(string message)
      : base(message)
    {
    }

    public DeviceException(string message, Exception inner)
      : base(message, inner)
    {
    }
  }
}
