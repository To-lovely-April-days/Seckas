
// Type: Sagian.Controls.PerPixelAlphaForm




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PerPixelAlphaForm : Form
  {
    private static bool _supportsLayered = OSFeature.Feature.GetVersionPresent(OSFeature.LayeredWindows) != (Version) null;
    private static bool _supportsNoActivate = Environment.OSVersion.Version.Major >= 5;
    private Bitmap _Bitmap;
    private bool _NonInteractive = false;
    private bool _CanActivate = false;

    public PerPixelAlphaForm()
    {
      this.ControlBox = false;
      this.Text = (string) null;
      this.TopLevel = true;
      this.FormBorderStyle = FormBorderStyle.None;
      this.ShowInTaskbar = false;
    }

    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams createParams = base.CreateParams;
        createParams.Style = 0;
        createParams.ClassStyle = 0;
        createParams.ExStyle = 0;
        if (this.TopMost)
          createParams.ExStyle = 8;
        if (!this.CanActivate && PerPixelAlphaForm._supportsNoActivate)
          createParams.ExStyle |= 134217728;
        if (PerPixelAlphaForm._supportsLayered)
          createParams.ExStyle |= 524288;
        return createParams;
      }
    }

    public Bitmap Bitmap
    {
      get => this._Bitmap;
      set
      {
        this._Bitmap = value;
        if (this._Bitmap != null)
          this.Size = this._Bitmap.Size;
        this.UpdateLayeredWindow(((Control) this).Location);
      }
    }

    public bool NonInteractive
    {
      get => this._NonInteractive;
      set
      {
        if (value == this._NonInteractive)
          return;
        this._NonInteractive = value;
        this.Enabled = !this._NonInteractive;
        this.SetStyle(ControlStyles.Selectable, !this._NonInteractive);
      }
    }

    public bool CanActivate
    {
      get => this._CanActivate;
      set
      {
        if (value == this._CanActivate)
          return;
        this._CanActivate = value;
        this.RecreateHandle();
      }
    }

    public void ShowNoActivate() => NativeMethods.ShowWindow(this.Handle, 4);

    public void UpdateBitmapAndLocation(Bitmap newBitmap, Point newLocation)
    {
      this._Bitmap = newBitmap;
      this.UpdateLayeredWindow(newLocation);
    }

    protected void UpdateLayeredWindow(Point newLocation)
    {
      if (this._Bitmap == null || !PerPixelAlphaForm._supportsLayered)
        return;
      IntPtr dc = NativeMethods.GetDC(IntPtr.Zero);
      try
      {
        IntPtr compatibleDc = NativeMethods.CreateCompatibleDC(dc);
        try
        {
          IntPtr hbitmap = this._Bitmap.GetHbitmap(Color.FromArgb(0));
          try
          {
            IntPtr hObject = NativeMethods.SelectObject(compatibleDc, hbitmap);
            try
            {
              NativeMethods.SIZE pSize;
              pSize.cx = this._Bitmap.Width;
              pSize.cy = this._Bitmap.Height;
              NativeMethods.POINT pptSrc;
              pptSrc.x = 0;
              pptSrc.y = 0;
              NativeMethods.BLENDFUNCTION pBlend = new NativeMethods.BLENDFUNCTION();
              pBlend.BlendOp = NativeMethods.AC_SRC_OVER;
              pBlend.BlendFlags = (byte) 0;
              pBlend.SourceConstantAlpha = byte.MaxValue;
              pBlend.AlphaFormat = NativeMethods.AC_SRC_ALPHA;
              NativeMethods.POINT pptDst = NativeMethods.POINT.FromPoint(newLocation);
              NativeMethods.UpdateLayeredWindow(this.Handle, dc, ref pptDst, ref pSize, compatibleDc, ref pptSrc, 0, ref pBlend, NativeMethods.ULW_ALPHA);
            }
            finally
            {
              NativeMethods.SelectObject(compatibleDc, hObject);
            }
          }
          finally
          {
            NativeMethods.DeleteObject(hbitmap);
          }
        }
        finally
        {
          NativeMethods.DeleteDC(compatibleDc);
        }
      }
      finally
      {
        NativeMethods.ReleaseDC(IntPtr.Zero, dc);
      }
    }

    protected override void WndProc(ref Message m)
    {
      if (this.DesignMode)
      {
        base.WndProc(ref m);
      }
      else
      {
        switch (m.Msg)
        {
          case 6:
            if (!this.CanActivate && ((int) m.WParam & (int) byte.MaxValue) != 0 && m.LParam != IntPtr.Zero)
            {
              NativeMethods.SetActiveWindow(m.LParam);
              break;
            }
            base.WndProc(ref m);
            break;
          case 33:
            if (!this.CanActivate)
            {
              m.Result = (IntPtr) 3;
              break;
            }
            base.WndProc(ref m);
            break;
          case 132:
            if (this.NonInteractive)
            {
              m.Result = (IntPtr) -1;
              break;
            }
            m.Result = (IntPtr) 1;
            break;
          default:
            base.WndProc(ref m);
            break;
        }
      }
    }
  }
}
