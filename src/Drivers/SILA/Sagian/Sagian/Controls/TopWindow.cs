
// Type: Sagian.Controls.TopWindow




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class TopWindow : IWin32Window
  {
    [ThreadStatic]
    private static ArrayList Windows;
    private IntPtr _Handle;

    private static bool WindowEnum(IntPtr hwnd, int lParam)
    {
      if (NativeMethods.IsWindowVisible(hwnd))
      {
        NativeMethods.WINDOWINFO info = new NativeMethods.WINDOWINFO();
        NativeMethods.GetWindowInfo(hwnd, ref info);
        bool flag1 = (info.dwExStyle & 8) != 0;
        bool flag2 = (info.dwExStyle & 134217728) != 0;
        bool flag3 = (info.dwExStyle & 128) != 0;
        if (NativeMethods.IsWindowEnabled(hwnd) && !flag1 && !flag2 && !flag3)
          TopWindow.Windows.Add((object) hwnd);
      }
      return true;
    }

    public static IntPtr FindTopWindow()
    {
      TopWindow.Windows = new ArrayList();
      try
      {
        NativeMethods.EnumThreadWindows(NativeMethods.GetCurrentThreadId(), new NativeMethods.EnumWindowsProc(TopWindow.WindowEnum), 0);
        IntPtr window = NativeMethods.GetWindow(NativeMethods.GetForegroundWindow(), 0);
        while (!TopWindow.Windows.Contains((object) window))
        {
          window = NativeMethods.GetWindow(window, 2);
          if (!(window != IntPtr.Zero))
            return IntPtr.Zero;
        }
        return window;
      }
      finally
      {
        TopWindow.Windows = (ArrayList) null;
      }
    }

    IntPtr IWin32Window.Handle => this._Handle;

    public TopWindow() => this._Handle = TopWindow.FindTopWindow();
  }
}
