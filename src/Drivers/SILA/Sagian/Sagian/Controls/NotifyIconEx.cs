
// Type: Sagian.Controls.NotifyIconEx




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [DefaultEvent("Click")]
  public class NotifyIconEx : Component
  {
    protected static uint nextID = 0;
    protected static int WM_TASKBARCREATED = NativeMethods.RegisterWindowMessage("TaskbarCreated");
    private Container components = (Container) null;
    private Icon _icon = (Icon) null;
    private ContextMenu _contextMenu = (ContextMenu) null;
    private string _text = (string) null;
    private bool _visible = false;
    private uint _id = NotifyIconEx.GetNextID();
    private bool iconAdded = false;
    private NotifyIconEx.NotifyIconExNativeWindow window;
    private bool doubleClick = false;
    private int TaskbarRestart;

    protected static uint GetNextID()
    {
      uint nextId = NotifyIconEx.nextID;
      ++NotifyIconEx.nextID;
      return nextId;
    }

    public NotifyIconEx(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
      this.InitializeMembers();
    }

    public NotifyIconEx()
    {
      this.InitializeComponent();
      this.InitializeMembers();
    }

    protected override void Dispose(bool disposing)
    {
      if (!disposing)
        return;
      this.Visible = false;
      this.window.DestroyHandle();
    }

    private void InitializeComponent() => this.components = new Container();

    protected virtual void InitializeMembers() => this.window = new NotifyIconEx.NotifyIconExNativeWindow(this);

    [DefaultValue(null)]
    [Category("Appearance")]
    public Icon Icon
    {
      get => this._icon;
      set
      {
        if (value == this._icon)
          return;
        this._icon = value;
        if (!this.iconAdded)
          return;
        this.UpdateIcon(true);
      }
    }

    [DefaultValue(null)]
    [Category("Appearance")]
    public ContextMenu ContextMenu
    {
      get => this._contextMenu;
      set => this._contextMenu = value;
    }

    [DefaultValue(null)]
    [Category("Appearance")]
    public string Text
    {
      get => this._text;
      set
      {
        if (!(value != this._text))
          return;
        this._text = value;
        if (!this.iconAdded)
          return;
        this.UpdateIcon(true);
      }
    }

    [DefaultValue(false)]
    [Category("Appearance")]
    public bool Visible
    {
      get => this._visible;
      set
      {
        if (value == this._visible)
          return;
        this._visible = value;
        this.UpdateIcon(this._visible);
      }
    }

    [Browsable(false)]
    public IntPtr Handle
    {
      get
      {
        if (this.window.Handle == IntPtr.Zero)
          this.window.CreateHandle(new CreateParams()
          {
            Parent = IntPtr.Zero
          });
        return this.window.Handle;
      }
    }

    [Browsable(false)]
    public uint ID => this._id;

    public event EventHandler Click;

    public event EventHandler DoubleClick;

    public event MouseEventHandler MouseDown;

    public event MouseEventHandler MouseMove;

    public event MouseEventHandler MouseUp;

    public event EventHandler BalloonShow;

    public event EventHandler BalloonHide;

    public event EventHandler BalloonTimeout;

    public event EventHandler BalloonClick;

    public void HideBalloonTip()
    {
      if (this.DesignMode)
        return;
      NativeMethods.KillTimer(this.Handle, 1);
      NativeMethods.NOTIFYICONDATA lpdata = new NativeMethods.NOTIFYICONDATA(this.Handle, this._id);
      NativeMethods.NotifyIconMessage dwMessage = NativeMethods.NotifyIconMessage.Modify;
      lpdata.uFlags = NativeMethods.NotifyIconFlags.Info;
      NativeMethods.Shell_NotifyIcon(dwMessage, ref lpdata);
    }

    public void ShowBalloonTip(
      string title,
      string tip,
      NotifyBalloonIcon icon,
      uint timeoutMs,
      bool noSound)
    {
      if (this.DesignMode)
        return;
      if (timeoutMs > 30000U)
        throw new ArgumentException("Timeout must be less than or equal to 30 seconds.", "timeoutMS");
      NativeMethods.NOTIFYICONDATA lpdata = new NativeMethods.NOTIFYICONDATA(this.Handle, this._id);
      NativeMethods.NotifyIconMessage dwMessage = NativeMethods.NotifyIconMessage.Modify;
      lpdata.uFlags = NativeMethods.NotifyIconFlags.Info;
      if (!this.iconAdded)
        this.Visible = true;
      lpdata.szInfo = tip;
      lpdata.szInfoTitle = title;
      lpdata.dwInfoFlags = (int) (icon | (noSound ? (NotifyBalloonIcon) 16 : NotifyBalloonIcon.None));
      lpdata.uTimeout = timeoutMs;
      this.HideBalloonTip();
      NativeMethods.Shell_NotifyIcon(dwMessage, ref lpdata);
      NativeMethods.SetTimer(this.Handle, 1, timeoutMs, IntPtr.Zero);
    }

    protected virtual void OnClick(EventArgs e)
    {
      if (this.Click == null)
        return;
      this.Click((object) this, e);
    }

    protected virtual void OnDoubleClick(EventArgs e)
    {
      if (this.DoubleClick == null)
        return;
      this.DoubleClick((object) this, e);
    }

    protected virtual void OnMouseDown(MouseEventArgs e)
    {
      if (this.MouseDown == null)
        return;
      this.MouseDown((object) this, e);
    }

    protected virtual void OnMouseMove(MouseEventArgs e)
    {
      if (this.MouseMove == null)
        return;
      this.MouseMove((object) this, e);
    }

    protected virtual void OnMouseUp(MouseEventArgs e)
    {
      if (this.MouseUp == null)
        return;
      this.MouseUp((object) this, e);
    }

    protected virtual void OnBalloonShow(EventArgs e)
    {
      if (this.BalloonShow == null)
        return;
      this.BalloonShow((object) this, e);
    }

    protected virtual void OnBalloonHide(EventArgs e)
    {
      if (this.BalloonHide == null)
        return;
      this.BalloonHide((object) this, e);
    }

    protected virtual void OnBalloonTimeout(EventArgs e)
    {
      if (this.BalloonTimeout == null)
        return;
      this.BalloonTimeout((object) this, e);
    }

    protected virtual void OnBalloonClick(EventArgs e)
    {
      if (this.BalloonClick == null)
        return;
      this.BalloonClick((object) this, e);
    }

    protected void UpdateIcon(bool showIconInTray)
    {
      if (this.DesignMode || !showIconInTray && !this.iconAdded)
        return;
      NativeMethods.NOTIFYICONDATA lpdata = new NativeMethods.NOTIFYICONDATA(this.Handle, this._id);
      NativeMethods.NotifyIconMessage dwMessage = NativeMethods.NotifyIconMessage.Modify;
      if (!showIconInTray && this.iconAdded)
      {
        dwMessage = NativeMethods.NotifyIconMessage.Delete;
        this.iconAdded = false;
      }
      else
      {
        if (showIconInTray && !this.iconAdded)
        {
          dwMessage = NativeMethods.NotifyIconMessage.Add;
          this.iconAdded = true;
        }
        lpdata.uFlags = NativeMethods.NotifyIconFlags.Message | NativeMethods.NotifyIconFlags.Icon | NativeMethods.NotifyIconFlags.Tip;
        if (this.Icon != null)
          lpdata.hIcon = this.Icon.Handle;
        lpdata.szTip = this.Text;
        lpdata.uCallbackMessage = 1024U;
      }
      NativeMethods.Shell_NotifyIcon(dwMessage, ref lpdata);
      if (!showIconInTray || !this.iconAdded)
        return;
      lpdata.uTimeout = 3U;
      NativeMethods.Shell_NotifyIcon(NativeMethods.NotifyIconMessage.SetVersion, ref lpdata);
    }

    protected internal void ShowContextMenu()
    {
      if (this.ContextMenu == null || this.DesignMode)
        return;
      Point position = Cursor.Position;
      NativeMethods.SetForegroundWindow(this.Handle);
      NativeMethods.TrackPopupMenuEx(this.ContextMenu.Handle, 64, position.X, position.Y, this.Handle, IntPtr.Zero);
    }

    private void WmMouseDown(MouseButtons button, int clicks)
    {
      if (clicks == 2)
      {
        this.doubleClick = true;
        this.OnDoubleClick(EventArgs.Empty);
      }
      this.OnMouseDown(new MouseEventArgs(button, clicks, 0, 0, 0));
    }

    private void WmMouseUp(MouseButtons button)
    {
      this.OnMouseUp(new MouseEventArgs(button, 0, 0, 0, 0));
      if (!this.doubleClick)
        this.OnClick(EventArgs.Empty);
      else
        this.doubleClick = false;
    }

    private void WmMouseMove() => this.OnMouseMove(new MouseEventArgs(Control.MouseButtons, 0, 0, 0, 0));

    [DllImport("user32.dll")]
    private static extern int GetMenuItemID(IntPtr hMenu, int nPos);

    private void ClickMenuItem(IntPtr handle, Menu.MenuItemCollection items, int id)
    {
      foreach (MenuItem menuItem in items)
      {
        if (NotifyIconEx.GetMenuItemID(handle, menuItem.Index) == id)
        {
          menuItem.PerformClick();
          break;
        }
        if (menuItem.MenuItems.Count > 0)
          this.ClickMenuItem(menuItem.Handle, menuItem.MenuItems, id);
      }
    }

    protected virtual void WndProc(ref Message m)
    {
      if (this.iconAdded && m.Msg == NotifyIconEx.WM_TASKBARCREATED)
      {
        this.iconAdded = false;
        this.UpdateIcon(this._visible);
      }
      else
      {
        switch (m.Msg)
        {
          case 1:
            this.TaskbarRestart = NativeMethods.RegisterWindowMessage("TaskbarCreated");
            break;
          case 273:
            this.ClickMenuItem(this.ContextMenu.Handle, this.ContextMenu.MenuItems, (int) m.WParam);
            break;
          case 275:
            this.HideBalloonTip();
            this.OnBalloonTimeout(EventArgs.Empty);
            NativeMethods.KillTimer(this.Handle, 1);
            break;
          case 1024:
            switch ((int) m.LParam)
            {
              case 123:
                this.ShowContextMenu();
                return;
              case 512:
                this.WmMouseMove();
                return;
              case 513:
                this.WmMouseDown(MouseButtons.Left, 1);
                return;
              case 514:
                this.WmMouseUp(MouseButtons.Left);
                return;
              case 515:
                this.WmMouseDown(MouseButtons.Left, 2);
                return;
              case 516:
                this.WmMouseDown(MouseButtons.Right, 1);
                return;
              case 517:
                this.WmMouseUp(MouseButtons.Right);
                return;
              case 518:
                this.WmMouseDown(MouseButtons.Right, 2);
                return;
              case 519:
                this.WmMouseDown(MouseButtons.Middle, 1);
                return;
              case 520:
                this.WmMouseUp(MouseButtons.Middle);
                return;
              case 521:
                this.WmMouseDown(MouseButtons.Middle, 2);
                return;
              case 1026:
                this.OnBalloonShow(EventArgs.Empty);
                return;
              case 1027:
                this.OnBalloonHide(EventArgs.Empty);
                return;
              case 1028:
                this.OnBalloonTimeout(EventArgs.Empty);
                return;
              case 1029:
                this.OnBalloonClick(EventArgs.Empty);
                return;
              default:
                return;
            }
          default:
            if (m.Msg != this.TaskbarRestart || !this.Visible)
              break;
            this.iconAdded = false;
            this.UpdateIcon(true);
            break;
        }
      }
    }

    private class NotifyIconExNativeWindow : NativeWindow
    {
      private NotifyIconEx _notifyIcon;

      public NotifyIconExNativeWindow(NotifyIconEx notifyIcon) => this._notifyIcon = notifyIcon;

      protected override void WndProc(ref Message m)
      {
        this._notifyIcon.WndProc(ref m);
        base.WndProc(ref m);
      }
    }
  }
}
