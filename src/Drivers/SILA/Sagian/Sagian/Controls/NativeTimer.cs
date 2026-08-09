
// Type: Sagian.Controls.NativeTimer




using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  public class NativeTimer : Component
  {
    private NativeTimer.TimerWindow _Window;
    private int _Interval = 1000;
    private bool _Enabled = false;

    public NativeTimer()
      : this((IContainer) null)
    {
    }

    public NativeTimer(IContainer container)
    {
      container?.Add((IComponent) this);
      this._Window = new NativeTimer.TimerWindow(this);
    }

    protected override void Dispose(bool disposing)
    {
      if (!disposing || !this._Window.HasHandle)
        return;
      this.Enabled = false;
      this._Window.DestroyHandle();
    }

    [DefaultValue(1000)]
    [Description("Gets or sets the time, in milliseconds, between timer ticks.")]
    public int Interval
    {
      get => this._Interval;
      set
      {
        if (value < 1)
          throw new ArgumentOutOfRangeException(nameof (value), (object) value, "Interval must be greater than zero");
        if (this._Interval == value)
          return;
        this._Interval = value;
        this.ResetTimer();
      }
    }

    [DefaultValue(false)]
    [Description("Gets or sets whether the timer is running.")]
    public bool Enabled
    {
      get => this._Enabled;
      set
      {
        if (this._Enabled == value)
          return;
        if (value)
          this.Start();
        else
          this.Stop();
      }
    }

    [Description("Occurs when the specified timer interval has elapsed and the timer is enabled.")]
    public event EventHandler Tick;

    protected virtual void OnTick(EventArgs e)
    {
      try
      {
        if (this.Tick == null)
          return;
        this.Tick((object) this, e);
      }
      catch (Exception ex)
      {
        Application.OnThreadException(ex);
      }
    }

    protected void ResetTimer()
    {
      if (!this.Enabled)
        return;
      this.Start();
    }

    public void Start()
    {
      if (!this._Window.HasHandle)
        throw new ObjectDisposedException(nameof (NativeTimer));
      if (NativeMethods.SetTimer(this._Window.Handle, 13, (uint) this.Interval, IntPtr.Zero) == 0)
        throw new Win32Exception(Marshal.GetLastWin32Error());
      this._Enabled = true;
    }

    public void Stop()
    {
      if (!this._Window.HasHandle)
        throw new ObjectDisposedException(nameof (NativeTimer));
      NativeMethods.KillTimer(this._Window.Handle, 13);
      this._Enabled = false;
    }

    private class TimerWindow : NativeWindow
    {
      public const int TimerID = 13;
      private NativeTimer _Owner;

      public TimerWindow(NativeTimer owner)
      {
        this._Owner = owner;
        this.CreateHandle(new CreateParams()
        {
          Style = 0,
          ExStyle = 0
        });
      }

      public bool HasHandle => this.Handle != IntPtr.Zero;

      protected override void WndProc(ref Message m)
      {
        if (m.Msg == 275 && m.WParam.ToInt32() == 13)
          this._Owner.OnTick(EventArgs.Empty);
        base.WndProc(ref m);
      }
    }
  }
}
