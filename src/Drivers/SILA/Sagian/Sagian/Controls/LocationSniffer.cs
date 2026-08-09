
// Type: Sagian.Controls.LocationSniffer




using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class LocationSniffer : NativeWindow
  {
    private Control _ControlToSniff;

    public event EventHandler LocationChanged;

    public event EventHandler Activated;

    public event EventHandler Deactivated;

    public LocationSniffer(Control toSniff) => this.ControlToSniff = toSniff;

    public Control ControlToSniff
    {
      get => this._ControlToSniff;
      set
      {
        if (value == this._ControlToSniff)
          return;
        this.ReleaseControl();
        this._ControlToSniff = value;
        this.AssignControl();
      }
    }

    private void AssignControl()
    {
      if (this._ControlToSniff == null)
        return;
      if (this._ControlToSniff.IsHandleCreated)
        this.AssignHandle(this._ControlToSniff.Handle);
      this._ControlToSniff.HandleDestroyed += new EventHandler(this.ControlHandleDestroyed);
      this._ControlToSniff.HandleCreated += new EventHandler(this.ControlHandleCreated);
    }

    private void ReleaseControl()
    {
      if (this._ControlToSniff == null)
        return;
      this.ReleaseHandle();
      this._ControlToSniff.HandleDestroyed -= new EventHandler(this.ControlHandleDestroyed);
      this._ControlToSniff.HandleCreated -= new EventHandler(this.ControlHandleCreated);
    }

    private void ControlHandleCreated(object sender, EventArgs e) => this.AssignHandle(this._ControlToSniff.Handle);

    private void ControlHandleDestroyed(object sender, EventArgs e) => this.ReleaseHandle();

    protected override void WndProc(ref Message m)
    {
      base.WndProc(ref m);
      if (this._ControlToSniff == null)
        return;
      try
      {
        switch (m.Msg)
        {
          case 3:
          case 5:
          case 24:
          case 71:
            if (this.LocationChanged == null)
              break;
            this.LocationChanged((object) this._ControlToSniff, EventArgs.Empty);
            break;
          case 28:
            if (m.WParam != IntPtr.Zero)
            {
              if (this.Activated == null)
                break;
              this.Activated((object) this._ControlToSniff, EventArgs.Empty);
              break;
            }
            if (this.Deactivated == null)
              break;
            this.Deactivated((object) this._ControlToSniff, EventArgs.Empty);
            break;
        }
      }
      catch
      {
      }
    }
  }
}
