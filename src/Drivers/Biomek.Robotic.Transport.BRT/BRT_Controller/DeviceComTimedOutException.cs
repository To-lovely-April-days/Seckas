 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class DeviceComTimedOutException : DeviceException
  {
    public DeviceComTimedOutException(string message)
      : base(message)
    {
    }

    public DeviceComTimedOutException(string message, Exception inner)
      : base(message, inner)
    {
    }
  }
}
