 
namespace Utilities
{
  public enum DialogResultEx
  {
    None = 0,
    Apply = 1,
    OK = 2,
    Yes = 4,
    YesToAll = 8,
    No = 16, // 0x00000010
    NoToAll = 32, // 0x00000020
    Abort = 64, // 0x00000040
    Retry = 128, // 0x00000080
    Ignore = 256, // 0x00000100
    Cancel = 512, // 0x00000200
    Help = 1024, // 0x00000400
  }
}
