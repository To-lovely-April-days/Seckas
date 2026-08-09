
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class ServoShuttleDeviceModuleUI : DeviceModuleUI
  {
    protected override void AfterInitialize()
    {
      this.Settings = (BasicModuleSettings) new ServoShuttleSettings();
      base.AfterInitialize();
    }
  }
}
