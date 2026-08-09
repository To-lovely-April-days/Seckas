
// Type: Sagian.Controls.ModalHelper




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class ModalHelper
  {
    private bool Disabled;
    private ArrayList DisabledWindows = new ArrayList();
    private ArrayList HiddenWindows = new ArrayList();
    private Form ActiveWindow;
    private bool _HideTopMostWindows;

    public bool HideTopMostWindows
    {
      get => this._HideTopMostWindows;
      set => this._HideTopMostWindows = value;
    }

    private bool WindowEnum(IntPtr hwnd, int lParam)
    {
      if (NativeMethods.IsWindowVisible(hwnd))
      {
        this.DisabledWindows.Add((object) hwnd);
        if (this._HideTopMostWindows)
        {
          NativeMethods.WINDOWINFO info = new NativeMethods.WINDOWINFO();
          NativeMethods.GetWindowInfo(hwnd, ref info);
          if ((info.dwExStyle & 8) != 0)
            this.HiddenWindows.Add((object) hwnd);
        }
      }
      return true;
    }

    public void DisableThreadWindows()
    {
      this.Disabled = !this.Disabled ? true : throw new Exception("This ModalHelper has already disabled windows;  create a new ModalHelper for nested disabling of windows.");
      NativeMethods.EnumThreadWindows(NativeMethods.GetCurrentThreadId(), new NativeMethods.EnumWindowsProc(this.WindowEnum), 0);
      IntPtr activeWindow = NativeMethods.GetActiveWindow();
      if (activeWindow != IntPtr.Zero)
      {
        Control control = Control.FromHandle(activeWindow);
        if (control is Form)
          this.ActiveWindow = (Form) control;
      }
      foreach (IntPtr disabledWindow in this.DisabledWindows)
        NativeMethods.EnableWindow(disabledWindow, false);
      foreach (IntPtr hiddenWindow in this.HiddenWindows)
        NativeMethods.ShowWindow(hiddenWindow, 0);
    }

    public void EnableThreadWindows()
    {
      this.Disabled = this.Disabled ? false : throw new Exception("You must call Disable before calling EnableThreadWindows on the ModalHelper.");
      foreach (IntPtr disabledWindow in this.DisabledWindows)
        NativeMethods.EnableWindow(disabledWindow, true);
      this.DisabledWindows.Clear();
      foreach (IntPtr hiddenWindow in this.HiddenWindows)
        NativeMethods.ShowWindow(hiddenWindow, 8);
      this.HiddenWindows.Clear();
      if (this.ActiveWindow == null)
        return;
      this.ActiveWindow.BringToFront();
      this.ActiveWindow.Activate();
      this.ActiveWindow = (Form) null;
    }

    public void RunMessageLoop(TimeToEndModalLoopHandler timeToQuit)
    {
      while (!timeToQuit())
      {
        NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 1279);
        Application.DoEvents();
      }
    }
  }
}
