
// Type: Sagian.Controls.FramedUserControl




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class FramedUserControl : ContainerControlBase
  {
    private Rectangle windowRect;

    protected override void OnPaint(PaintEventArgs e)
    {
      e.Graphics.Clear(this.BackColor);
      base.OnPaint(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
      e.Graphics.Clear(this.BackColor);
      base.OnPaintBackground(e);
    }

    protected Rectangle WindowRect
    {
      get
      {
        NativeMethods.RECT lpRect;
        NativeMethods.GetWindowRect(this.Handle, out lpRect);
        return lpRect.ToRectangle();
      }
    }

    protected virtual void AdjustClientRect(ref Rectangle R)
    {
    }

    public void FrameSizeChanged()
    {
      if (!this.IsHandleCreated)
        return;
      NativeMethods.SetWindowPos(this.Handle, (IntPtr) 0, 0, 0, 0, 0, 567U);
    }

    public void InvalidateFrame(bool UpdateNow)
    {
      if (!this.IsHandleCreated)
        return;
      uint flags = 1025;
      Rectangle rect = this.WindowRect;
      Point screen = this.PointToScreen(Point.Empty);
      screen.Offset(-rect.X, -rect.Y);
      rect.Offset(-rect.X, -rect.Y);
      using (Region region = new Region(rect))
      {
        using (Graphics graphics = this.CreateGraphics())
        {
          rect = this.ClientRectangle;
          rect.Offset(screen);
          region.Exclude(rect);
          if (UpdateNow)
            flags |= 256U;
          NativeMethods.RedrawWindow(this.Handle, IntPtr.Zero, region.GetHrgn(graphics), flags);
        }
      }
    }

    protected virtual void OnPaintFrame(PaintEventArgs e)
    {
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 131:
          base.WndProc(ref m);
          NativeMethods.NCCalcSizeParams lparam = (NativeMethods.NCCalcSizeParams) m.GetLParam(typeof (NativeMethods.NCCalcSizeParams));
          Rectangle rectangle = NativeMethods.RECT.ToRectangle(lparam.rgrc0);
          this.windowRect = rectangle;
          this.windowRect.Offset(-this.windowRect.Left, -this.windowRect.Top);
          this.AdjustClientRect(ref rectangle);
          lparam.rgrc0 = NativeMethods.RECT.ToRect(rectangle);
          Marshal.StructureToPtr((object) lparam, m.LParam, true);
          break;
        case 133:
          base.WndProc(ref m);
          IntPtr windowDc = NativeMethods.GetWindowDC(this.Handle);
          try
          {
            using (Graphics graphics = Graphics.FromHdc(windowDc))
            {
              Rectangle windowRect = this.WindowRect;
              windowRect.Offset(-windowRect.Left, -windowRect.Top);
              this.OnPaintFrame(new PaintEventArgs(graphics, windowRect));
              break;
            }
          }
          finally
          {
            NativeMethods.ReleaseDC(this.Handle, windowDc);
          }
        case 791:
          if (((int) m.LParam & 2) != 0)
          {
            using (Graphics graphics = Graphics.FromHdc(m.WParam))
            {
              Rectangle windowRect = this.WindowRect;
              windowRect.Offset(-windowRect.Left, -windowRect.Top);
              this.OnPaintFrame(new PaintEventArgs(graphics, windowRect));
            }
          }
          base.WndProc(ref m);
          break;
      }
      base.WndProc(ref m);
    }
  }
}
