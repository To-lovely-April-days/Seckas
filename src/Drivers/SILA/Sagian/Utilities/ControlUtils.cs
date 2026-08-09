 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Utilities
{
  [Owner("Nate Terpstra")]
  public class ControlUtils
  {
    public static Bitmap GrabControl(Control control)
    {
      Bitmap bitmap = new Bitmap(control.Width, control.Height, PixelFormat.Format24bppRgb);
      using (Graphics graphics = Graphics.FromImage((Image) bitmap))
      {
        IntPtr hdc = graphics.GetHdc();
        try
        {
          Sagian.Controls.NativeMethods.SendMessage(control.Handle, 791, (int) hdc, 63);
        }
        finally
        {
          graphics.ReleaseHdc(hdc);
        }
      }
      return bitmap;
    }

    public static Bitmap GrabControlClientArea(Control control)
    {
      Point screen = control.PointToScreen(new Point(0, 0));
      Point point;
      ref Point local = ref point;
      Point location = control.Location;
      int x = location.X - screen.X;
      location = control.Location;
      int y = location.Y - screen.Y;
      local = new Point(x, y);
      Size clientSize = control.ClientSize;
      int width = clientSize.Width;
      clientSize = control.ClientSize;
      int height = clientSize.Height;
      Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppRgb);
      using (Graphics graphics = Graphics.FromImage((Image) bitmap))
      {
        IntPtr hdc = graphics.GetHdc();
        try
        {
          Sagian.Controls.NativeMethods.OffsetViewportOrgEx(hdc, point.X, point.Y, IntPtr.Zero);
          Sagian.Controls.NativeMethods.SendMessage(control.Handle, 791, (int) hdc, 60);
        }
        finally
        {
          graphics.ReleaseHdc(hdc);
        }
      }
      return bitmap;
    }

    public static void DrawBorder3D(Graphics g, Rectangle r, Color backColor, bool raised)
    {
      --r.Width;
      --r.Height;
      using (Pen pen1 = new Pen(ControlPaint.Dark(backColor)))
      {
        using (Pen pen2 = new Pen(ControlPaint.LightLight(backColor)))
        {
          if (raised)
          {
            g.DrawLines(pen2, new Point[3]
            {
              new Point(r.Left, r.Bottom),
              new Point(r.Left, r.Top),
              new Point(r.Right, r.Top)
            });
            g.DrawLines(pen1, new Point[3]
            {
              new Point(r.Left, r.Bottom),
              new Point(r.Right, r.Bottom),
              new Point(r.Right, r.Top)
            });
          }
          else
          {
            g.DrawLines(pen1, new Point[3]
            {
              new Point(r.Left, r.Bottom),
              new Point(r.Left, r.Top),
              new Point(r.Right, r.Top)
            });
            g.DrawLines(pen2, new Point[3]
            {
              new Point(r.Left, r.Bottom),
              new Point(r.Right, r.Bottom),
              new Point(r.Right, r.Top)
            });
          }
        }
      }
    }

    public static void MapToChild(ref Control c, ref Point p)
    {
      Control childAtPoint = c.GetChildAtPoint(p);
      if (childAtPoint == null)
        return;
      p = childAtPoint.PointToClient(c.PointToScreen(p));
      c = childAtPoint;
    }

    public static void VisitAllChildren(Control parent, VisitControlHandler onVisit)
    {
      Queue queue = new Queue((ICollection) parent.Controls);
      while (queue.Count > 0)
      {
        Control control1 = (Control) queue.Dequeue();
        onVisit(control1);
        Control.ControlCollection controls = control1.Controls;
        if (controls.Count > 0)
        {
          foreach (Control control2 in controls)
            queue.Enqueue((object) control2);
        }
      }
    }

    public static void DrawImageMask(
      Graphics g,
      ImageList images,
      int imageIndex,
      int x,
      int y,
      Color maskColor)
    {
      IntPtr icon = Sagian.Controls.NativeMethods.ImageList_GetIcon(images.Handle, imageIndex, 16U);
      try
      {
        ColorMap colorMap = new ColorMap();
        using (ImageAttributes imageAttr = new ImageAttributes())
        {
          colorMap.OldColor = Color.Black;
          colorMap.NewColor = maskColor;
          imageAttr.SetRemapTable(new ColorMap[1]
          {
            colorMap
          });
          Bitmap bitmap = Bitmap.FromHicon(icon);
          bitmap.MakeTransparent(Color.White);
          using (bitmap)
            g.DrawImage((Image) bitmap, new Rectangle(x, y, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, imageAttr);
        }
      }
      finally
      {
        Sagian.Controls.NativeMethods.DeleteObject(icon);
      }
    }

    public static void MakeImageMonochrome(
      Bitmap image,
      Color monochromeColor,
      MonochromeMode mode,
      int cutoff)
    {
      if (image.PixelFormat != PixelFormat.Format32bppArgb)
        throw new ArgumentException("Image must be in 32-bit ARGB format.", nameof (image));
      BitmapData bitmapdata = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadWrite, image.PixelFormat);
      try
      {
        int stride = bitmapdata.Stride;
        IntPtr ptr = bitmapdata.Scan0;
        Sagian.Controls.NativeMethods.RGBQUAD structure1 = new Sagian.Controls.NativeMethods.RGBQUAD();
        structure1.red = monochromeColor.R;
        structure1.green = monochromeColor.G;
        structure1.blue = monochromeColor.B;
        structure1.alpha = monochromeColor.A;
        Sagian.Controls.NativeMethods.RGBQUAD structure2 = new Sagian.Controls.NativeMethods.RGBQUAD();
        structure2.red = structure2.green = structure2.blue = structure2.alpha = (byte) 0;
        for (int index1 = 0; index1 < image.Height; ++index1)
        {
          IntPtr num = ptr;
          for (int index2 = 0; index2 < image.Width; ++index2)
          {
            Sagian.Controls.NativeMethods.RGBQUAD structure3 = (Sagian.Controls.NativeMethods.RGBQUAD) Marshal.PtrToStructure(ptr, typeof (Sagian.Controls.NativeMethods.RGBQUAD));
            if (structure3.alpha > (byte) 0)
            {
              if ((mode != MonochromeMode.Simple ? ((int) Math.Max(Math.Max(structure3.red, structure3.green), structure3.blue) + (int) Math.Min(Math.Min(structure3.red, structure3.green), structure3.blue)) / 2 : ((int) structure3.red + (int) structure3.green + (int) structure3.blue) / 3) < cutoff)
                Marshal.StructureToPtr((object) structure1, ptr, false);
              else
                Marshal.StructureToPtr((object) structure2, ptr, false);
            }
            ptr = (IntPtr) ((int) ptr + Marshal.SizeOf((object) structure3));
          }
          ptr = (IntPtr) ((int) num + stride);
        }
      }
      finally
      {
        image.UnlockBits(bitmapdata);
      }
    }

    public static void DrawImageMonochrome(
      Graphics g,
      ImageList images,
      int imageIndex,
      int x,
      int y,
      Color monochromeColor,
      MonochromeMode mode,
      int cutoff)
    {
      Bitmap image = (Bitmap) images.Images[imageIndex];
      ControlUtils.MakeImageMonochrome(image, monochromeColor, mode, cutoff);
      using (image)
        g.DrawImageUnscaled((Image) image, x, y);
    }
  }
}
