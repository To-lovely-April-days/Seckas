 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class DeviceInterruptedException : DeviceException
  {
    public DeviceInterruptedException(string message)
      : base(message)
    {
    }

    public DeviceInterruptedException(string message, Exception inner)
      : base(message, inner)
    {
    }
  }
}
