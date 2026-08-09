 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class DeviceErrorException : DeviceException
  {
    public DeviceErrorException(string message)
      : base(message)
    {
    }

    public DeviceErrorException(string message, Exception inner)
      : base(message, inner)
    {
    }
  }
}
