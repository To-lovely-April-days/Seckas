
// Type: Sagian.Controls.ShellFolderBrowser




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ShellFolderBrowser : Component
  {
    private const int WM_USER = 1024;
    private const int BFFM_SETSTATUSTEXTA = 1124;
    private const int BFFM_SETSTATUSTEXTW = 1128;
    private const int BFFM_ENABLEOK = 1125;
    private const int BFFM_SETSELECTIONA = 1126;
    private const int BFFM_SETSELECTIONW = 1127;
    private const int BFFM_SETOKTEXT = 1129;
    private const int BFFM_SETEXPANDED = 1130;
    private const int BFFM_INITIALIZED = 1;
    private const int BFFM_SELCHANGED = 2;
    private const int BFFM_VALIDATEFAILEDA = 3;
    private const int BFFM_VALIDATEFAILEDW = 4;
    private const int BFFM_IUNKNOWN = 5;
    private string title;
    private IntPtr pidlReturned = IntPtr.Zero;
    private IntPtr handle;
    private string displayName;
    private BrowseFlags flags;

    [Description("String that is displayed above the tree view control in the dialog box. This string can be used to specify instructions to the user.")]
    public string Title
    {
      get => this.title;
      set
      {
        if (this.handle != IntPtr.Zero)
          throw new InvalidOperationException();
        this.title = value;
      }
    }

    [Description("The display name of the folder selected by the user")]
    public string FolderDisplayName => this.displayName;

    public string FolderPath
    {
      get
      {
        if (this.pidlReturned == IntPtr.Zero)
          return string.Empty;
        StringBuilder pszPath = new StringBuilder(260);
        ShellFolderBrowser.UnManagedMethods.SHGetPathFromIDList(this.pidlReturned, pszPath);
        return pszPath.ToString();
      }
    }

    public BrowseFlags BrowseFlags
    {
      get => this.flags;
      set => this.flags = value;
    }

    private bool ShowDialogInternal(ref ShellFolderBrowser.BrowseInfo bi)
    {
      bi.title = this.title;
      bi.displayname = new string(char.MinValue, 260);
      bi.callback = new ShellFolderBrowser.BrowseCallBackProc(this.CallBack);
      bi.flags = (int) this.flags;
      if (this.pidlReturned != IntPtr.Zero)
        ShellFolderBrowser.UnManagedMethods.SHMemFree(this.pidlReturned);
      bool flag = (this.pidlReturned = ShellFolderBrowser.UnManagedMethods.SHBrowseForFolder(ref bi)) != IntPtr.Zero;
      if (flag)
        this.displayName = bi.displayname;
      this.handle = IntPtr.Zero;
      return flag;
    }

    public bool ShowDialog(IWin32Window owner)
    {
      if (this.handle != IntPtr.Zero)
        throw new InvalidOperationException();
      ShellFolderBrowser.BrowseInfo bi = new ShellFolderBrowser.BrowseInfo();
      if (owner != null)
        bi.hwndOwner = owner.Handle;
      return this.ShowDialogInternal(ref bi);
    }

    public bool ShowDialog() => this.ShowDialog((IWin32Window) Form.ActiveForm);

    public void SetStatusText(string text)
    {
      if (this.handle == IntPtr.Zero)
        throw new InvalidOperationException();
      int msg = Environment.OSVersion.Platform == PlatformID.Win32NT ? 1128 : 1124;
      IntPtr hglobalAuto = Marshal.StringToHGlobalAuto(text);
      ShellFolderBrowser.UnManagedMethods.SendMessage(this.handle, msg, IntPtr.Zero, hglobalAuto);
      Marshal.FreeHGlobal(hglobalAuto);
    }

    public void EnableOkButton(bool bEnable)
    {
      if (this.handle == IntPtr.Zero)
        throw new InvalidOperationException();
      IntPtr lp = bEnable ? new IntPtr(1) : IntPtr.Zero;
      ShellFolderBrowser.UnManagedMethods.SendMessage(this.handle, 1125, IntPtr.Zero, lp);
    }

    public void SetSelection(string newsel)
    {
      if (this.handle == IntPtr.Zero)
        throw new InvalidOperationException();
      int msg = Environment.OSVersion.Platform == PlatformID.Win32NT ? 1126 : 1127;
      IntPtr hglobalAuto = Marshal.StringToHGlobalAuto(newsel);
      ShellFolderBrowser.UnManagedMethods.SendMessage(this.handle, msg, new IntPtr(1), hglobalAuto);
      Marshal.FreeHGlobal(hglobalAuto);
    }

    public void SetOkButtonText(string text)
    {
      if (this.handle == IntPtr.Zero)
        throw new InvalidOperationException();
      IntPtr hglobalUni = Marshal.StringToHGlobalUni(text);
      ShellFolderBrowser.UnManagedMethods.SendMessage(this.handle, 1129, new IntPtr(1), hglobalUni);
      Marshal.FreeHGlobal(hglobalUni);
    }

    public void SetExpanded(string path)
    {
      IntPtr hglobalUni = Marshal.StringToHGlobalUni(path);
      ShellFolderBrowser.UnManagedMethods.SendMessage(this.handle, 1130, new IntPtr(1), hglobalUni);
      Marshal.FreeHGlobal(hglobalUni);
    }

    public event EventHandler Initialized;

    public event FolderSelChangedEventHandler SelChanged;

    public event IUnknownObtainedEventHandler IUnknownObtained;

    public event ValidateFailedEventHandler ValidateFailed;

    private int CallBack(IntPtr hwnd, int msg, IntPtr lp, IntPtr lpData)
    {
      int num = 0;
      switch (msg)
      {
        case 1:
          this.handle = hwnd;
          if (this.Initialized != null)
          {
            this.Initialized((object) this, (EventArgs) null);
            break;
          }
          break;
        case 2:
          if (this.SelChanged != null)
          {
            this.SelChanged((object) this, new FolderSelChangedEventArgs(lp));
            break;
          }
          break;
        case 3:
          if (this.ValidateFailed != null)
          {
            ValidateFailedEventArgs args = new ValidateFailedEventArgs(Marshal.PtrToStringAnsi(lpData));
            this.ValidateFailed((object) this, args);
            num = args.DismissDialog ? 0 : 1;
            break;
          }
          break;
        case 4:
          if (this.ValidateFailed != null)
          {
            ValidateFailedEventArgs args = new ValidateFailedEventArgs(Marshal.PtrToStringUni(lpData));
            this.ValidateFailed((object) this, args);
            num = args.DismissDialog ? 0 : 1;
            break;
          }
          break;
        case 5:
          if (this.IUnknownObtained != null)
          {
            this.IUnknownObtained((object) this, new IUnknownObtainedEventArgs(Marshal.GetObjectForIUnknown(lp)));
            break;
          }
          break;
      }
      return num;
    }

    protected override void Dispose(bool disposing)
    {
      if (!(this.pidlReturned != IntPtr.Zero))
        return;
      ShellFolderBrowser.UnManagedMethods.SHMemFree(this.pidlReturned);
      this.pidlReturned = IntPtr.Zero;
    }

    internal delegate int BrowseCallBackProc(IntPtr hwnd, int msg, IntPtr lp, IntPtr wp);

    internal struct BrowseInfo
    {
      public IntPtr hwndOwner;
      public IntPtr pidlRoot;
      [MarshalAs(UnmanagedType.LPTStr)]
      public string displayname;
      [MarshalAs(UnmanagedType.LPTStr)]
      public string title;
      public int flags;
      [MarshalAs(UnmanagedType.FunctionPtr)]
      public ShellFolderBrowser.BrowseCallBackProc callback;
      public IntPtr lparam;
    }

    [Guid("00000002-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    internal interface IMalloc
    {
      [MethodImpl(MethodImplOptions.PreserveSig)]
      IntPtr Alloc(IntPtr cb);

      [MethodImpl(MethodImplOptions.PreserveSig)]
      IntPtr Realloc(IntPtr pv, IntPtr cb);

      [MethodImpl(MethodImplOptions.PreserveSig)]
      void Free(IntPtr pv);

      [MethodImpl(MethodImplOptions.PreserveSig)]
      IntPtr GetSize(IntPtr pv);

      [MethodImpl(MethodImplOptions.PreserveSig)]
      int DidAlloc(IntPtr pv);

      [MethodImpl(MethodImplOptions.PreserveSig)]
      void HeapMinimize();
    }

    internal class UnManagedMethods
    {
      [DllImport("Shell32.dll", CharSet = CharSet.Auto)]
      internal static extern IntPtr SHBrowseForFolder(ref ShellFolderBrowser.BrowseInfo bi);

      [DllImport("Shell32.dll", CharSet = CharSet.Auto)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool SHGetPathFromIDList(IntPtr pidl, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder pszPath);

      [DllImport("User32.Dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool SendMessage(IntPtr hwnd, int msg, IntPtr wp, IntPtr lp);

      [DllImport("Shell32.dll")]
      internal static extern int SHGetMalloc([MarshalAs(UnmanagedType.IUnknown)] out object shmalloc);

      internal static void SHMemFree(IntPtr ptr)
      {
        object shmalloc = (object) null;
        if (ShellFolderBrowser.UnManagedMethods.SHGetMalloc(out shmalloc) != 0)
          return;
        ((ShellFolderBrowser.IMalloc) shmalloc).Free(ptr);
      }
    }
  }
}
