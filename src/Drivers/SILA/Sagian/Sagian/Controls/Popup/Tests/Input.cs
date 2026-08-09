
// Type: Sagian.Controls.Popup.Tests.Input




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls.Popup.Tests
{
  [TestOwner("Nate Terpstra")]
  internal class Input
  {
    public const int MouseWheelTick = 120;

    public static void SimulateKeyDown(Keys keyData) => Input.SimulateKey(keyData, false);

    public static void SimulateKeyUp(Keys keyData) => Input.SimulateKey(keyData, true);

    public static void SimulateKeystroke(Keys keyData)
    {
      ArrayList arrayList = new ArrayList();
      if (Input.KeyHasModifier(keyData, Keys.Alt))
        arrayList.Add((object) Keys.Menu);
      if (Input.KeyHasModifier(keyData, Keys.Control))
        arrayList.Add((object) Keys.ControlKey);
      if (Input.KeyHasModifier(keyData, Keys.Shift))
        arrayList.Add((object) Keys.ShiftKey);
      Keys[] keysArray = new Keys[arrayList.Count + 1];
      int index;
      for (index = 0; index < arrayList.Count; ++index)
        keysArray[index] = (Keys) arrayList[index];
      keysArray[index] = keyData;
      Input.SimulateKeystrokeCombination(keysArray);
    }

    public static void SimulateKeystrokeSequence(params Keys[] keys)
    {
      foreach (Keys key in keys)
        Input.SimulateKeystroke(key);
    }

    public static bool KeyHasModifier(Keys keyData, Keys modifier) => (keyData & modifier) == modifier;

    public static Keys RemoveModifiers(Keys key) => key & ~(Keys.Shift | Keys.Control | Keys.Alt);

    public static bool IsExtendedKey(Keys key)
    {
      key = Input.RemoveModifiers(key);
      return (key < Keys.Space || key > Keys.F15 || key > Keys.Space && key <= Keys.Help) && key != Keys.Tab && key != Keys.Return && key != Keys.LineFeed;
    }

    private static Rectangle DesktopArea
    {
      get
      {
        Rectangle a = Rectangle.Empty;
        foreach (Screen allScreen in Screen.AllScreens)
          a = Rectangle.Union(a, allScreen.Bounds);
        return a;
      }
    }

    public static Input.MouseInput MouseMoveAbsolute(int x, int y)
    {
      Input.MouseInput mouseInput = new Input.MouseInput();
      mouseInput.type = Input.InputType.INPUT_MOUSE;
      Rectangle desktopArea = Input.DesktopArea;
      mouseInput.dx = (int) Math.Ceiling((double) (x * 65536) / (double) desktopArea.Width);
      mouseInput.dy = (int) Math.Ceiling((double) (y * 65536) / (double) desktopArea.Height);
      mouseInput.mouseData = 0;
      mouseInput.dwFlags = Input.MouseFlags.MOUSEEVENTF_MOVE | Input.MouseFlags.MOUSEEVENTF_VIRTUALDESK | Input.MouseFlags.MOUSEEVENTF_ABSOLUTE;
      mouseInput.time = 0;
      mouseInput.dwExtraInfo = IntPtr.Zero;
      return mouseInput;
    }

    public static Input.MouseInput MouseMoveAbsolute(Point pt) => Input.MouseMoveAbsolute(pt.X, pt.Y);

    public static Input.MouseInput MouseMove(int dx, int dy) => new Input.MouseInput()
    {
      type = Input.InputType.INPUT_MOUSE,
      dx = dx * 32,
      dy = dy * 32,
      mouseData = 0,
      dwFlags = Input.MouseFlags.MOUSEEVENTF_MOVE,
      time = 0,
      dwExtraInfo = IntPtr.Zero
    };

    public static Input.MouseInput MouseMove(Point delta) => Input.MouseMove(delta.X, delta.Y);

    public static Input.MouseInput MouseWheelMove(int wheel) => new Input.MouseInput()
    {
      type = Input.InputType.INPUT_MOUSE,
      dx = 0,
      dy = 0,
      mouseData = wheel,
      dwFlags = Input.MouseFlags.MOUSEEVENTF_WHEEL,
      time = 0,
      dwExtraInfo = IntPtr.Zero
    };

    public static Input.MouseInput MouseDown(MouseButtons buttons)
    {
      Input.MouseInput mouseInput = new Input.MouseInput();
      mouseInput.type = Input.InputType.INPUT_MOUSE;
      mouseInput.dx = 0;
      mouseInput.dy = 0;
      mouseInput.mouseData = 0;
      mouseInput.dwFlags = Input.MouseFlags.None;
      mouseInput.Flags(buttons, MouseButtons.Left, Input.MouseFlags.MOUSEEVENTF_LEFTDOWN);
      mouseInput.Flags(buttons, MouseButtons.Middle, Input.MouseFlags.MOUSEEVENTF_MIDDLEDOWN);
      mouseInput.Flags(buttons, MouseButtons.Right, Input.MouseFlags.MOUSEEVENTF_RIGHTDOWN);
      if (mouseInput.Flags(buttons, MouseButtons.XButton1, Input.MouseFlags.MOUSEEVENTF_XDOWN))
        mouseInput.mouseData |= 1;
      if (mouseInput.Flags(buttons, MouseButtons.XButton2, Input.MouseFlags.MOUSEEVENTF_XDOWN))
        mouseInput.mouseData |= 2;
      mouseInput.time = 0;
      mouseInput.dwExtraInfo = IntPtr.Zero;
      return mouseInput;
    }

    public static Input.MouseInput MouseUp(MouseButtons buttons)
    {
      Input.MouseInput mouseInput = new Input.MouseInput();
      mouseInput.type = Input.InputType.INPUT_MOUSE;
      mouseInput.dx = 0;
      mouseInput.dy = 0;
      mouseInput.mouseData = 0;
      mouseInput.dwFlags = Input.MouseFlags.None;
      mouseInput.Flags(buttons, MouseButtons.Left, Input.MouseFlags.MOUSEEVENTF_LEFTUP);
      mouseInput.Flags(buttons, MouseButtons.Middle, Input.MouseFlags.MOUSEEVENTF_MIDDLEUP);
      mouseInput.Flags(buttons, MouseButtons.Right, Input.MouseFlags.MOUSEEVENTF_RIGHTUP);
      if (mouseInput.Flags(buttons, MouseButtons.XButton1, Input.MouseFlags.MOUSEEVENTF_XUP))
        mouseInput.mouseData |= 1;
      if (mouseInput.Flags(buttons, MouseButtons.XButton2, Input.MouseFlags.MOUSEEVENTF_XUP))
        mouseInput.mouseData |= 2;
      mouseInput.time = 0;
      mouseInput.dwExtraInfo = IntPtr.Zero;
      return mouseInput;
    }

    public static void SimulateMouse(params Input.MouseInput[] mouse)
    {
      int[] pvParam1 = new int[3];
      Input.SystemParametersInfo(Input.SystemParameters.SPI_GETMOUSE, 0, pvParam1, 0);
      int pvParam2 = 0;
      Input.SystemParametersInfo(Input.SystemParameters.SPI_GETMOUSESPEED, 0, out pvParam2, 0);
      Input.SystemParametersInfo(Input.SystemParameters.SPI_SETMOUSE, 0, new int[3], 0);
      try
      {
        Input.SystemParametersInfo(Input.SystemParameters.SPI_SETMOUSESPEED, 0, 1, 0);
        try
        {
          Input.SendInput(mouse.Length, mouse, Marshal.SizeOf(typeof (Input.MouseInput)));
          Input.PumpMessages(IntPtr.Zero);
        }
        finally
        {
          Input.SystemParametersInfo(Input.SystemParameters.SPI_SETMOUSESPEED, 0, pvParam2, 0);
        }
      }
      finally
      {
        Input.SystemParametersInfo(Input.SystemParameters.SPI_SETMOUSE, 0, pvParam1, 0);
      }
    }

    private Input()
    {
    }

    private static void SimulateKeystrokeCombination(params Keys[] keys)
    {
      Input.KEYBDINPUT[] pInputs = new Input.KEYBDINPUT[keys.Length * 2];
      for (int index = 0; index < keys.Length; ++index)
        pInputs[index].Assign(keys[index], false);
      int index1 = keys.Length - 1;
      int length = keys.Length;
      while (index1 >= 0)
      {
        pInputs[length].Assign(keys[index1], true);
        --index1;
        ++length;
      }
      IntPtr activeWindow = Sagian.Controls.NativeMethods.GetActiveWindow();
      Input.SendInput(pInputs.Length, pInputs, Marshal.SizeOf(typeof (Input.KEYBDINPUT)));
      Input.PumpMessages(activeWindow);
    }

    private static void PumpMessages(IntPtr handle)
    {
      Sagian.Controls.NativeMethods.MSG lpMsg;
      while (Sagian.Controls.NativeMethods.PeekMessage(out lpMsg, handle, 0, 0, 81723395))
      {
        Sagian.Controls.NativeMethods.TranslateMessage(ref lpMsg);
        Sagian.Controls.NativeMethods.DispatchMessage(ref lpMsg);
      }
    }

    private static void SimulateKey(Keys keyData, bool keyUp)
    {
      Input.KEYBDINPUT[] pInputs = new Input.KEYBDINPUT[1];
      pInputs[0].Assign(keyData, keyUp);
      IntPtr activeWindow = Sagian.Controls.NativeMethods.GetActiveWindow();
      Input.SendInput(pInputs.Length, pInputs, Marshal.SizeOf(typeof (Input.KEYBDINPUT)));
      Input.PumpMessages(activeWindow);
    }

    [DllImport("user32.dll")]
    public static extern int SendInput(int nInputs, [MarshalAs(UnmanagedType.LPArray)] Input.MouseInput[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    public static extern int SendInput(int nInputs, [MarshalAs(UnmanagedType.LPArray)] Input.KEYBDINPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    public static extern int MapVirtualKey(int uCode, Input.VirtualKeyMapType uMapType);

    [DllImport("user32.dll")]
    public static extern bool SystemParametersInfo(
      Input.SystemParameters uiAction,
      int uiParam,
      int[] pvParam,
      int fWinIni);

    [DllImport("user32.dll")]
    public static extern bool SystemParametersInfo(
      Input.SystemParameters uiAction,
      int uiParam,
      out int pvParam,
      int fWinIni);

    [DllImport("user32.dll")]
    public static extern bool SystemParametersInfo(
      Input.SystemParameters uiAction,
      int uiParam,
      int pvParam,
      int fWinIni);

    public enum VirtualKeyMapType
    {
      TranslateVKey,
      TranslateScanNoSide,
      TranslateVKeyUnshifted,
      TranslateScanSide,
    }

    public enum InputType
    {
      INPUT_MOUSE,
      INPUT_KEYBOARD,
      INPUT_HARDWARE,
    }

    public struct MouseInput
    {
      public Input.InputType type;
      public int dx;
      public int dy;
      public int mouseData;
      public Input.MouseFlags dwFlags;
      public int time;
      public IntPtr dwExtraInfo;

      public bool Flags(MouseButtons button, MouseButtons mask, Input.MouseFlags flag)
      {
        if ((button & mask) == MouseButtons.None)
          return false;
        this.dwFlags |= flag;
        return true;
      }
    }

    [Flags]
    public enum MouseFlags
    {
      None = 0,
      MOUSEEVENTF_MOVE = 1,
      MOUSEEVENTF_LEFTDOWN = 2,
      MOUSEEVENTF_LEFTUP = 4,
      MOUSEEVENTF_RIGHTDOWN = 8,
      MOUSEEVENTF_RIGHTUP = 16, // 0x00000010
      MOUSEEVENTF_MIDDLEDOWN = 32, // 0x00000020
      MOUSEEVENTF_MIDDLEUP = 64, // 0x00000040
      MOUSEEVENTF_XDOWN = 128, // 0x00000080
      MOUSEEVENTF_XUP = 256, // 0x00000100
      MOUSEEVENTF_WHEEL = 2048, // 0x00000800
      MOUSEEVENTF_VIRTUALDESK = 16384, // 0x00004000
      MOUSEEVENTF_ABSOLUTE = 32768, // 0x00008000
    }

    public struct KEYBDINPUT
    {
      public Input.InputType type;
      public short wVk;
      public short wScan;
      public Input.KeybdFlags dwFlags;
      public int time;
      public IntPtr dwExtraInfo;
      public int Reserved1;
      public int Reserved2;

      public void Assign(Keys key, bool keyUp)
      {
        this.type = Input.InputType.INPUT_KEYBOARD;
        this.wVk = (short) Input.RemoveModifiers(key);
        this.wScan = (short) Input.MapVirtualKey((int) this.wVk, Input.VirtualKeyMapType.TranslateVKey);
        this.dwFlags = (Input.KeybdFlags) ((keyUp ? 2 : 0) | (Input.IsExtendedKey(key) ? 1 : 0));
      }
    }

    [Flags]
    public enum KeybdFlags
    {
      None = 0,
      KEYEVENTF_EXTENDEDKEY = 1,
      KEYEVENTF_KEYUP = 2,
      KEYEVENTF_UNICODE = 4,
      KEYEVENTF_SCANCODE = 8,
    }

    public enum SystemParameters
    {
      SPI_GETBEEP = 1,
      SPI_SETBEEP = 2,
      SPI_GETMOUSE = 3,
      SPI_SETMOUSE = 4,
      SPI_GETBORDER = 5,
      SPI_SETBORDER = 6,
      SPI_GETKEYBOARDSPEED = 10, // 0x0000000A
      SPI_SETKEYBOARDSPEED = 11, // 0x0000000B
      SPI_LANGDRIVER = 12, // 0x0000000C
      SPI_ICONHORIZONTALSPACING = 13, // 0x0000000D
      SPI_GETSCREENSAVETIMEOUT = 14, // 0x0000000E
      SPI_SETSCREENSAVETIMEOUT = 15, // 0x0000000F
      SPI_GETSCREENSAVEACTIVE = 16, // 0x00000010
      SPI_SETSCREENSAVEACTIVE = 17, // 0x00000011
      SPI_GETGRIDGRANULARITY = 18, // 0x00000012
      SPI_SETGRIDGRANULARITY = 19, // 0x00000013
      SPI_SETDESKWALLPAPER = 20, // 0x00000014
      SPI_SETDESKPATTERN = 21, // 0x00000015
      SPI_GETKEYBOARDDELAY = 22, // 0x00000016
      SPI_SETKEYBOARDDELAY = 23, // 0x00000017
      SPI_ICONVERTICALSPACING = 24, // 0x00000018
      SPI_GETICONTITLEWRAP = 25, // 0x00000019
      SPI_SETICONTITLEWRAP = 26, // 0x0000001A
      SPI_GETMENUDROPALIGNMENT = 27, // 0x0000001B
      SPI_SETMENUDROPALIGNMENT = 28, // 0x0000001C
      SPI_SETDOUBLECLKWIDTH = 29, // 0x0000001D
      SPI_SETDOUBLECLKHEIGHT = 30, // 0x0000001E
      SPI_GETICONTITLELOGFONT = 31, // 0x0000001F
      SPI_SETDOUBLECLICKTIME = 32, // 0x00000020
      SPI_SETMOUSEBUTTONSWAP = 33, // 0x00000021
      SPI_SETICONTITLELOGFONT = 34, // 0x00000022
      SPI_GETFASTTASKSWITCH = 35, // 0x00000023
      SPI_SETFASTTASKSWITCH = 36, // 0x00000024
      SPI_SETDRAGFULLWINDOWS = 37, // 0x00000025
      SPI_GETDRAGFULLWINDOWS = 38, // 0x00000026
      SPI_GETNONCLIENTMETRICS = 41, // 0x00000029
      SPI_SETNONCLIENTMETRICS = 42, // 0x0000002A
      SPI_GETMINIMIZEDMETRICS = 43, // 0x0000002B
      SPI_SETMINIMIZEDMETRICS = 44, // 0x0000002C
      SPI_GETICONMETRICS = 45, // 0x0000002D
      SPI_SETICONMETRICS = 46, // 0x0000002E
      SPI_SETWORKAREA = 47, // 0x0000002F
      SPI_GETWORKAREA = 48, // 0x00000030
      SPI_SETPENWINDOWS = 49, // 0x00000031
      SPI_GETFILTERKEYS = 50, // 0x00000032
      SPI_SETFILTERKEYS = 51, // 0x00000033
      SPI_GETTOGGLEKEYS = 52, // 0x00000034
      SPI_SETTOGGLEKEYS = 53, // 0x00000035
      SPI_GETMOUSEKEYS = 54, // 0x00000036
      SPI_SETMOUSEKEYS = 55, // 0x00000037
      SPI_GETSHOWSOUNDS = 56, // 0x00000038
      SPI_SETSHOWSOUNDS = 57, // 0x00000039
      SPI_GETSTICKYKEYS = 58, // 0x0000003A
      SPI_SETSTICKYKEYS = 59, // 0x0000003B
      SPI_GETACCESSTIMEOUT = 60, // 0x0000003C
      SPI_SETACCESSTIMEOUT = 61, // 0x0000003D
      SPI_GETSERIALKEYS = 62, // 0x0000003E
      SPI_SETSERIALKEYS = 63, // 0x0000003F
      SPI_GETSOUNDSENTRY = 64, // 0x00000040
      SPI_SETSOUNDSENTRY = 65, // 0x00000041
      SPI_GETHIGHCONTRAST = 66, // 0x00000042
      SPI_SETHIGHCONTRAST = 67, // 0x00000043
      SPI_GETKEYBOARDPREF = 68, // 0x00000044
      SPI_SETKEYBOARDPREF = 69, // 0x00000045
      SPI_GETSCREENREADER = 70, // 0x00000046
      SPI_SETSCREENREADER = 71, // 0x00000047
      SPI_GETANIMATION = 72, // 0x00000048
      SPI_SETANIMATION = 73, // 0x00000049
      SPI_GETFONTSMOOTHING = 74, // 0x0000004A
      SPI_SETFONTSMOOTHING = 75, // 0x0000004B
      SPI_SETDRAGWIDTH = 76, // 0x0000004C
      SPI_SETDRAGHEIGHT = 77, // 0x0000004D
      SPI_SETHANDHELD = 78, // 0x0000004E
      SPI_GETLOWPOWERTIMEOUT = 79, // 0x0000004F
      SPI_GETPOWEROFFTIMEOUT = 80, // 0x00000050
      SPI_SETLOWPOWERTIMEOUT = 81, // 0x00000051
      SPI_SETPOWEROFFTIMEOUT = 82, // 0x00000052
      SPI_GETLOWPOWERACTIVE = 83, // 0x00000053
      SPI_GETPOWEROFFACTIVE = 84, // 0x00000054
      SPI_SETLOWPOWERACTIVE = 85, // 0x00000055
      SPI_SETPOWEROFFACTIVE = 86, // 0x00000056
      SPI_SETCURSORS = 87, // 0x00000057
      SPI_SETICONS = 88, // 0x00000058
      SPI_GETDEFAULTINPUTLANG = 89, // 0x00000059
      SPI_SETDEFAULTINPUTLANG = 90, // 0x0000005A
      SPI_SETLANGTOGGLE = 91, // 0x0000005B
      SPI_GETWINDOWSEXTENSION = 92, // 0x0000005C
      SPI_SETMOUSETRAILS = 93, // 0x0000005D
      SPI_GETMOUSETRAILS = 94, // 0x0000005E
      SPI_GETSNAPTODEFBUTTON = 95, // 0x0000005F
      SPI_SETSNAPTODEFBUTTON = 96, // 0x00000060
      SPI_SCREENSAVERRUNNING = 97, // 0x00000061
      SPI_SETSCREENSAVERRUNNING = 97, // 0x00000061
      SPI_GETMOUSEHOVERWIDTH = 98, // 0x00000062
      SPI_SETMOUSEHOVERWIDTH = 99, // 0x00000063
      SPI_GETMOUSEHOVERHEIGHT = 100, // 0x00000064
      SPI_SETMOUSEHOVERHEIGHT = 101, // 0x00000065
      SPI_GETMOUSEHOVERTIME = 102, // 0x00000066
      SPI_SETMOUSEHOVERTIME = 103, // 0x00000067
      SPI_GETWHEELSCROLLLINES = 104, // 0x00000068
      SPI_SETWHEELSCROLLLINES = 105, // 0x00000069
      SPI_GETMENUSHOWDELAY = 106, // 0x0000006A
      SPI_SETMENUSHOWDELAY = 107, // 0x0000006B
      SPI_GETSHOWIMEUI = 110, // 0x0000006E
      SPI_SETSHOWIMEUI = 111, // 0x0000006F
      SPI_GETMOUSESPEED = 112, // 0x00000070
      SPI_SETMOUSESPEED = 113, // 0x00000071
      SPI_GETSCREENSAVERRUNNING = 114, // 0x00000072
      SPI_GETDESKWALLPAPER = 115, // 0x00000073
      SPI_GETACTIVEWINDOWTRACKING = 4096, // 0x00001000
      SPI_SETACTIVEWINDOWTRACKING = 4097, // 0x00001001
      SPI_GETMENUANIMATION = 4098, // 0x00001002
      SPI_SETMENUANIMATION = 4099, // 0x00001003
      SPI_GETCOMBOBOXANIMATION = 4100, // 0x00001004
      SPI_SETCOMBOBOXANIMATION = 4101, // 0x00001005
      SPI_GETLISTBOXSMOOTHSCROLLING = 4102, // 0x00001006
      SPI_SETLISTBOXSMOOTHSCROLLING = 4103, // 0x00001007
      SPI_GETGRADIENTCAPTIONS = 4104, // 0x00001008
      SPI_SETGRADIENTCAPTIONS = 4105, // 0x00001009
      SPI_GETKEYBOARDCUES = 4106, // 0x0000100A
      SPI_GETMENUUNDERLINES = 4106, // 0x0000100A
      SPI_SETKEYBOARDCUES = 4107, // 0x0000100B
      SPI_SETMENUUNDERLINES = 4107, // 0x0000100B
      SPI_GETACTIVEWNDTRKZORDER = 4108, // 0x0000100C
      SPI_SETACTIVEWNDTRKZORDER = 4109, // 0x0000100D
      SPI_GETHOTTRACKING = 4110, // 0x0000100E
      SPI_SETHOTTRACKING = 4111, // 0x0000100F
      SPI_GETMENUFADE = 4114, // 0x00001012
      SPI_SETMENUFADE = 4115, // 0x00001013
      SPI_GETSELECTIONFADE = 4116, // 0x00001014
      SPI_SETSELECTIONFADE = 4117, // 0x00001015
      SPI_GETTOOLTIPANIMATION = 4118, // 0x00001016
      SPI_SETTOOLTIPANIMATION = 4119, // 0x00001017
      SPI_GETTOOLTIPFADE = 4120, // 0x00001018
      SPI_SETTOOLTIPFADE = 4121, // 0x00001019
      SPI_GETCURSORSHADOW = 4122, // 0x0000101A
      SPI_SETCURSORSHADOW = 4123, // 0x0000101B
      SPI_GETMOUSESONAR = 4124, // 0x0000101C
      SPI_SETMOUSESONAR = 4125, // 0x0000101D
      SPI_GETMOUSECLICKLOCK = 4126, // 0x0000101E
      SPI_SETMOUSECLICKLOCK = 4127, // 0x0000101F
      SPI_GETMOUSEVANISH = 4128, // 0x00001020
      SPI_SETMOUSEVANISH = 4129, // 0x00001021
      SPI_GETFLATMENU = 4130, // 0x00001022
      SPI_SETFLATMENU = 4131, // 0x00001023
      SPI_GETDROPSHADOW = 4132, // 0x00001024
      SPI_SETDROPSHADOW = 4133, // 0x00001025
      SPI_GETBLOCKSENDINPUTRESETS = 4134, // 0x00001026
      SPI_SETBLOCKSENDINPUTRESETS = 4135, // 0x00001027
      SPI_GETUIEFFECTS = 4158, // 0x0000103E
      SPI_SETUIEFFECTS = 4159, // 0x0000103F
      SPI_GETFOREGROUNDLOCKTIMEOUT = 8192, // 0x00002000
      SPI_SETFOREGROUNDLOCKTIMEOUT = 8193, // 0x00002001
      SPI_GETACTIVEWNDTRKTIMEOUT = 8194, // 0x00002002
      SPI_SETACTIVEWNDTRKTIMEOUT = 8195, // 0x00002003
      SPI_GETFOREGROUNDFLASHCOUNT = 8196, // 0x00002004
      SPI_SETFOREGROUNDFLASHCOUNT = 8197, // 0x00002005
      SPI_GETCARETWIDTH = 8198, // 0x00002006
      SPI_SETCARETWIDTH = 8199, // 0x00002007
      SPI_GETMOUSECLICKLOCKTIME = 8200, // 0x00002008
      SPI_SETMOUSECLICKLOCKTIME = 8201, // 0x00002009
      SPI_GETFONTSMOOTHINGTYPE = 8202, // 0x0000200A
      SPI_SETFONTSMOOTHINGTYPE = 8203, // 0x0000200B
      SPI_GETFONTSMOOTHINGCONTRAST = 8204, // 0x0000200C
      SPI_SETFONTSMOOTHINGCONTRAST = 8205, // 0x0000200D
      SPI_GETFOCUSBORDERWIDTH = 8206, // 0x0000200E
      SPI_SETFOCUSBORDERWIDTH = 8207, // 0x0000200F
      SPI_GETFOCUSBORDERHEIGHT = 8208, // 0x00002010
      SPI_SETFOCUSBORDERHEIGHT = 8209, // 0x00002011
      SPI_GETFONTSMOOTHINGORIENTATION = 8210, // 0x00002012
      SPI_SETFONTSMOOTHINGORIENTATION = 8211, // 0x00002013
    }
  }
}
