
// Type: Sagian.Controls.ThemedControlRenderer




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedControlRenderer : IDisposable
  {
    private ThemedControlRenderer.ThemeEventWindow EventWindow;
    private Control OwnerControl;
    private IntPtr ThemePtr = IntPtr.Zero;
    private ThemedControls Controls;

    public ThemedControlRenderer(Control owner, ThemedControls controls)
    {
      this.OwnerControl = owner;
      this.OwnerControl.HandleCreated += new EventHandler(this.OwnerControl_HandleCreated);
      this.OwnerControl.HandleDestroyed += new EventHandler(this.OwnerControl_HandleDestroyed);
      this.EventWindow = new ThemedControlRenderer.ThemeEventWindow();
      this.EventWindow.ThemeChanged += new EventHandler(this.EventWindow_ThemeChanged);
      this.Controls = controls;
      if (!owner.IsHandleCreated)
        return;
      this.OpenThemeData();
    }

    public static bool OperatingSystemSupportsThemes => Environment.OSVersion.Platform == PlatformID.Win32NT && Environment.OSVersion.Version.Major >= 5 && (Environment.OSVersion.Version.Major != 5 || Environment.OSVersion.Version.Minor >= 1);

    public static bool IsThemeActive => NativeMethods.IsThemeActive();

    public static bool IsAppThemed => NativeMethods.IsAppThemed();

    protected virtual bool OpenThemeData()
    {
      if (!ThemedControlRenderer.OperatingSystemSupportsThemes || !ThemedControlRenderer.IsThemeActive)
        return false;
      this.ThemePtr = NativeMethods.OpenThemeData(this.OwnerControl.Handle, ThemedControlRenderer.ThemedControlToString(this.Controls));
      return this.ThemePtr != IntPtr.Zero;
    }

    protected virtual void CloseThemeData()
    {
      if (!(this.ThemePtr != IntPtr.Zero))
        return;
      Marshal.ThrowExceptionForHR(NativeMethods.CloseThemeData(this.ThemePtr));
      this.ThemePtr = IntPtr.Zero;
    }

    public bool RefreshThemeHandle()
    {
      this.CloseThemeData();
      return this.OwnerControl.IsHandleCreated && this.OpenThemeData();
    }

    public bool ThemeIsOpen => ThemedControlRenderer.OperatingSystemSupportsThemes && ThemedControlRenderer.IsThemeActive && this.ThemePtr != IntPtr.Zero;

    public void DrawThemeBackground(
      Graphics g,
      ThemePartID partID,
      ThemeStateID stateID,
      Rectangle rectangle)
    {
      NativeMethods.RECT rect1 = NativeMethods.RECT.ToRect(rectangle);
      NativeMethods.RECT rect2 = NativeMethods.RECT.ToRect(Rectangle.Ceiling(g.VisibleClipBounds));
      IntPtr hdc = g.GetHdc();
      try
      {
        Marshal.ThrowExceptionForHR(NativeMethods.DrawThemeBackground(this.ThemePtr, hdc, partID.ID, stateID.ID, ref rect1, ref rect2));
      }
      finally
      {
        g.ReleaseHdc(hdc);
      }
    }

    public void DrawThemeText(
      Graphics g,
      ThemePartID partID,
      ThemeStateID stateID,
      string text,
      Rectangle bounds,
      uint formatFlags1,
      uint formatFlags2)
    {
      IntPtr hdc = g.GetHdc();
      try
      {
        NativeMethods.RECT rect = NativeMethods.RECT.ToRect(bounds);
        Marshal.ThrowExceptionForHR(NativeMethods.DrawThemeText(this.ThemePtr, hdc, partID.ID, stateID.ID, text, text.Length, formatFlags1, formatFlags2, ref rect));
      }
      finally
      {
        g.ReleaseHdc(hdc);
      }
    }

    public Size GetThemePartSize(
      Graphics g,
      ThemePartID partId,
      ThemeStateID stateId,
      ThemeSize sizeType)
    {
      IntPtr hdc = g.GetHdc();
      try
      {
        NativeMethods.SIZE psz;
        Marshal.ThrowExceptionForHR(NativeMethods.GetThemePartSize(this.ThemePtr, hdc, partId.ID, stateId.ID, IntPtr.Zero, (int) sizeType, out psz));
        return new Size(psz.cx, psz.cy);
      }
      finally
      {
        g.ReleaseHdc(hdc);
      }
    }

    public virtual void Dispose()
    {
      this.CloseThemeData();
      if (this.OwnerControl != null)
      {
        this.OwnerControl.HandleCreated -= new EventHandler(this.OwnerControl_HandleCreated);
        this.OwnerControl.HandleDestroyed -= new EventHandler(this.OwnerControl_HandleDestroyed);
        this.OwnerControl = (Control) null;
      }
      if (this.EventWindow == null)
        return;
      this.EventWindow.ThemeChanged -= new EventHandler(this.EventWindow_ThemeChanged);
      this.EventWindow.Dispose();
      this.EventWindow = (ThemedControlRenderer.ThemeEventWindow) null;
    }

    private void OwnerControl_HandleCreated(object sender, EventArgs e) => this.OpenThemeData();

    private void OwnerControl_HandleDestroyed(object sender, EventArgs e) => this.CloseThemeData();

    private void EventWindow_ThemeChanged(object sender, EventArgs e)
    {
      if (this.RefreshThemeHandle())
        this.OnThemeChanged(EventArgs.Empty);
      else
        this.OnThemeDisabled(EventArgs.Empty);
    }

    public event EventHandler ThemeChanged;

    protected virtual void OnThemeChanged(EventArgs e)
    {
      if (this.ThemeChanged == null)
        return;
      this.ThemeChanged((object) this, e);
    }

    public event EventHandler ThemeDisabled;

    protected virtual void OnThemeDisabled(EventArgs e)
    {
      if (this.ThemeDisabled == null)
        return;
      this.ThemeDisabled((object) this, e);
    }

    protected static void AppendThemeName(StringBuilder sb, string themeName)
    {
      if (sb.Length == 0)
        sb.Append(themeName);
      else
        sb.AppendFormat(";{0}", (object) themeName);
    }

    protected static bool ThemeUsed(ThemedControls themes, ThemedControls lookFor) => (themes & lookFor) != (ThemedControls) 0;

    protected static string ThemedControlToString(ThemedControls themes)
    {
      StringBuilder sb = new StringBuilder();
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Window))
        ThemedControlRenderer.AppendThemeName(sb, "WINDOW");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Clock))
        ThemedControlRenderer.AppendThemeName(sb, "CLOCK");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Button))
        ThemedControlRenderer.AppendThemeName(sb, "BUTTON");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Globals))
        ThemedControlRenderer.AppendThemeName(sb, "GLOBALS");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Rebar))
        ThemedControlRenderer.AppendThemeName(sb, "REBAR");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.RebarParts))
        ThemedControlRenderer.AppendThemeName(sb, "REBARPARTS");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Status))
        ThemedControlRenderer.AppendThemeName(sb, "STATUS");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.ListView))
        ThemedControlRenderer.AppendThemeName(sb, "LISTVIEW");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Menu))
        ThemedControlRenderer.AppendThemeName(sb, "MENU");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Header))
        ThemedControlRenderer.AppendThemeName(sb, "HEADER");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Progress))
        ThemedControlRenderer.AppendThemeName(sb, "PROGRESS");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Tab))
        ThemedControlRenderer.AppendThemeName(sb, "TAB");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.TrackBar))
        ThemedControlRenderer.AppendThemeName(sb, "TRACKBAR");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.TrayNotifyParts))
        ThemedControlRenderer.AppendThemeName(sb, "TRAYNOTIFYPARTS");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Toolbar))
        ThemedControlRenderer.AppendThemeName(sb, "TOOLBAR");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Tooltip))
        ThemedControlRenderer.AppendThemeName(sb, "TOOLTIP");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Treeview))
        ThemedControlRenderer.AppendThemeName(sb, "TREEVIEW");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Spin))
        ThemedControlRenderer.AppendThemeName(sb, "SPIN");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Scrollbar))
        ThemedControlRenderer.AppendThemeName(sb, "SCROLLBAR");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Edit))
        ThemedControlRenderer.AppendThemeName(sb, "EDIT");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.ComboBox))
        ThemedControlRenderer.AppendThemeName(sb, "COMBOBOX");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Taskbar))
        ThemedControlRenderer.AppendThemeName(sb, "TASKBAR");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Taskband))
        ThemedControlRenderer.AppendThemeName(sb, "TASKBAND");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.StartPanel))
        ThemedControlRenderer.AppendThemeName(sb, "STARTPANEL");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.ExplorerBar))
        ThemedControlRenderer.AppendThemeName(sb, "EXPLORERBAR");
      if (ThemedControlRenderer.ThemeUsed(themes, ThemedControls.Page))
        ThemedControlRenderer.AppendThemeName(sb, "PAGE");
      return sb.ToString();
    }

    protected class ThemeEventWindow : SyncWindow
    {
      public const int WM_THEMECHANGED = 794;

      public event EventHandler ThemeChanged;

      protected virtual void OnThemeChanged(EventArgs e)
      {
        if (this.ThemeChanged == null)
          return;
        this.ThemeChanged((object) this, e);
      }

      protected override void WndProc(ref Message m)
      {
        if (m.Msg == 794)
          this.OnThemeChanged(EventArgs.Empty);
        base.WndProc(ref m);
      }
    }
  }
}
