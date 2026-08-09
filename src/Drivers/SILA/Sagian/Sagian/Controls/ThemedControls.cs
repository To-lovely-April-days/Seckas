
// Type: Sagian.Controls.ThemedControls




using System;

namespace Sagian.Controls
{
  [Flags]
  public enum ThemedControls
  {
    Window = 1,
    Clock = 2,
    Button = 4,
    Globals = 8,
    Rebar = 16, // 0x00000010
    RebarParts = 32, // 0x00000020
    Status = 64, // 0x00000040
    ListView = 128, // 0x00000080
    Menu = 256, // 0x00000100
    Header = 512, // 0x00000200
    Progress = 1024, // 0x00000400
    Tab = 2048, // 0x00000800
    TrackBar = 4096, // 0x00001000
    TrayNotifyParts = 8192, // 0x00002000
    Toolbar = 16384, // 0x00004000
    Tooltip = 32768, // 0x00008000
    Treeview = 65536, // 0x00010000
    Spin = 131072, // 0x00020000
    Scrollbar = 262144, // 0x00040000
    Edit = 524288, // 0x00080000
    ComboBox = 1048576, // 0x00100000
    Taskbar = 2097152, // 0x00200000
    Taskband = 4194304, // 0x00400000
    StartPanel = 8388608, // 0x00800000
    ExplorerBar = 16777216, // 0x01000000
    Page = 33554432, // 0x02000000
  }
}
