
// Type: Sagian.Controls.PopupForm




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PopupForm : Form
  {
    private PopupForm.DeactivateEater _Eater;
    private bool _EnteredMenuLoop = false;
    private bool _Dismissing = false;

    public PopupForm()
    {
      base.FormBorderStyle = FormBorderStyle.None;
      base.ControlBox = false;
      base.ShowInTaskbar = false;
      base.MinimizeBox = false;
      base.MaximizeBox = false;
      base.TopMost = false;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
        this.DismissPopup();
      base.Dispose(disposing);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new FormBorderStyle FormBorderStyle
    {
      get => FormBorderStyle.None;
      set
      {
      }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new bool ControlBox
    {
      get => false;
      set
      {
      }
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new bool MinimizeBox
    {
      get => false;
      set
      {
      }
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new bool MaximizeBox
    {
      get => false;
      set
      {
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public new bool ShowInTaskbar
    {
      get => false;
      set
      {
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public new bool TopMost
    {
      get => false;
      set
      {
      }
    }

    protected bool IsTopMost
    {
      get => this.TopMost;
      set => this.TopMost = value;
    }

    protected virtual void OnShowPopup()
    {
    }

    public void ShowPopup() => this.ShowPopup(NativeMethods.GetAncestor(NativeMethods.GetActiveWindow(), 2));

    public void ShowPopup(Form ownerForm)
    {
      if (ownerForm == null)
        return;
      this.ShowPopup(ownerForm.Handle);
    }

    private void ShowPopup(IntPtr hwndActive)
    {
      this.OnShowPopup();
      this._Eater = new PopupForm.DeactivateEater(this, hwndActive);
      this._EnteredMenuLoop = this.TopMost;
      if (this._EnteredMenuLoop)
        NativeMethods.PostMessage(hwndActive, 529, 0, 0);
      NativeMethods.ShowWindow(this.Handle, 4);
    }

    protected virtual bool CanDismissPopup() => true;

    protected virtual void OnDismissPopup()
    {
    }

    public bool DismissPopup()
    {
      try
      {
        if (!this.Visible || this._Dismissing)
          return true;
        this._Dismissing = true;
        try
        {
          if (!this.CanDismissPopup())
            return false;
          this.Hide();
          if (this._Eater != null)
          {
            IntPtr handle = this._Eater.Handle;
            this._Eater.Dismiss();
            NativeMethods.SetActiveWindow(handle);
            if (this._EnteredMenuLoop)
              NativeMethods.SendMessage(handle, 530, 0, 0);
            this._EnteredMenuLoop = false;
          }
          this.OnDismissPopup();
          return true;
        }
        finally
        {
          this._Dismissing = false;
        }
      }
      catch
      {
        return false;
      }
    }

    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams createParams = base.CreateParams;
        if (Tip.SupportsShadows)
          createParams.ClassStyle |= 131072;
        return createParams;
      }
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 33:
          m.Result = (IntPtr) 3;
          break;
        case 36:
          PopupForm.MINMAXINFO lparam = (PopupForm.MINMAXINFO) m.GetLParam(typeof (PopupForm.MINMAXINFO));
          lparam.ptMinTrackSize.x = 0;
          lparam.ptMinTrackSize.y = 0;
          Marshal.StructureToPtr((object) lparam, m.LParam, false);
          break;
        default:
          base.WndProc(ref m);
          break;
      }
    }

    private class DeactivateEater : NativeWindow
    {
      private PopupForm _PopupForm;

      public DeactivateEater(PopupForm popupForm, IntPtr handle)
      {
        this._PopupForm = popupForm;
        IntPtr ancestor = NativeMethods.GetAncestor(handle, 2);
        if (!NativeMethods.IsWindow(ancestor))
          return;
        try
        {
          this.AssignHandle(ancestor);
        }
        catch
        {
        }
      }

      public void Dismiss() => this.ReleaseHandle();

      protected override void WndProc(ref Message m)
      {
        switch (m.Msg)
        {
          case 6:
            if (((int) m.WParam & (int) ushort.MaxValue) == 0)
              this._PopupForm.DismissPopup();
            base.WndProc(ref m);
            break;
          case 28:
          case 161:
          case 164:
          case 167:
          case 256:
          case 513:
          case 516:
          case 519:
          case 523:
            this._PopupForm.DismissPopup();
            base.WndProc(ref m);
            break;
          case 134:
            if (m.WParam == IntPtr.Zero && this._PopupForm.IsHandleCreated && m.LParam == this._PopupForm.Handle)
            {
              m.Result = IntPtr.Zero;
              break;
            }
            if (!this._PopupForm.DismissPopup() && this._PopupForm.TopMost)
            {
              m.Result = IntPtr.Zero;
              break;
            }
            base.WndProc(ref m);
            break;
          default:
            base.WndProc(ref m);
            break;
        }
      }
    }

    private struct MINMAXINFO
    {
      public NativeMethods.POINT ptReserved;
      public NativeMethods.POINT ptMaxSize;
      public NativeMethods.POINT ptMaxPosition;
      public NativeMethods.POINT ptMinTrackSize;
      public NativeMethods.POINT ptMaxTrackSize;

      public MINMAXINFO(Size minSize)
        : this()
      {
        this.ptReserved.x = 0;
        this.ptReserved.y = 0;
        this.ptMaxSize.x = 0;
        this.ptMaxSize.y = 0;
        this.ptMaxPosition.x = 0;
        this.ptMaxPosition.y = 0;
        this.ptMinTrackSize.x = minSize.Width;
        this.ptMinTrackSize.y = minSize.Height;
        this.ptMaxTrackSize.x = 0;
        this.ptMaxTrackSize.y = 0;
      }
    }
  }
}
