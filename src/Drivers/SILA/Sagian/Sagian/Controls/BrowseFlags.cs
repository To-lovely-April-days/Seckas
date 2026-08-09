
// Type: Sagian.Controls.BrowseFlags




using System;

namespace Sagian.Controls
{
  [Flags]
  public enum BrowseFlags
  {
    None = 0,
    ReturnOnlyFSDirs = 1,
    DontGoBelowDomain = 2,
    ShowStatusText = 4,
    ReturnFSancestors = 8,
    EditBox = 16, // 0x00000010
    Validate = 32, // 0x00000020
    NewDialogStyle = 64, // 0x00000040
    BrowseIncludeURLs = 128, // 0x00000080
    AddUsageHint = 256, // 0x00000100
    NoNewFolderButton = 512, // 0x00000200
    BrowseForComputer = 4096, // 0x00001000
    BrowseForPrinter = 8192, // 0x00002000
    IncludeFiles = 16384, // 0x00004000
    ShowShareable = 32768, // 0x00008000
  }
}
