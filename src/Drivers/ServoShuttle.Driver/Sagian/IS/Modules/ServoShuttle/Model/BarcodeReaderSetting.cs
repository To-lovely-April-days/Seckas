

using IntegratedSolutionsNet60.UI.WPF.Converters;
using System.ComponentModel;

namespace Sagian.IS.Modules.ServoShuttle.Model
{
  [TypeConverter(typeof (DescriptiveEnumConverter))]
  public enum BarcodeReaderSetting
  {
    [Description("Never")] Never,
    [Description("When passing reader")] PassingReader,
    [Description("Always")] Always,
  }
}
