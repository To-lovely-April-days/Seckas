 
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class DeviceTimedOutException : DeviceException
  {
    public DeviceTimedOutException(string message)
      : base(message)
    {
    }

    public DeviceTimedOutException(string message, Exception inner)
      : base(message, inner)
    {
    }
  }
}
