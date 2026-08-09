
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class ServoShuttleSettings : BasicModuleSettings
  {
    [StructuredMessage.KeyName("Configuration")]
    private Configuration _Configuration = new Configuration();

    public Configuration Configuration
    {
      get => this._Configuration;
      set => this._Configuration = value;
    }
  }
}
