 
using System;

namespace Utilities
{
  [Flags]
  public enum MessageBoxExButtons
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
    YesNo = No | Yes, // 0x00000014
    YesNoCancel = YesNo | Cancel, // 0x00000214
    OKCancel = Cancel | OK, // 0x00000202
    AbortRetryIgnore = Ignore | Retry | Abort, // 0x000001C0
  }
}
