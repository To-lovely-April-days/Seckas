 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Utilities
{
  [Owner("Nate Terpstra")]
  public class BitmapEnumerator : IEnumerable, IDisposable
  {
    private BitmapEnumerator.InternalBitmapEnumerator _Enum;

    public BitmapEnumerator(Bitmap bitmap, ImageLockMode mode)
    {
      if (bitmap == null)
        throw new ArgumentNullException(nameof (bitmap), "Bitmap must be provided for enumerator");
      this._Enum = BitmapComparer.IsBitmap32Bit(bitmap) ? new BitmapEnumerator.InternalBitmapEnumerator(bitmap, mode) : throw new ArgumentException("Bitmap must be in 32-bit format.", nameof (bitmap));
    }

    public IEnumerator GetEnumerator() => (IEnumerator) this._Enum;

    public void Dispose() => this._Enum.Reset();

    private class InternalBitmapEnumerator : IEnumerator
    {
      private Bitmap _Bitmap;
      private BitmapData _Data;
      private int x;
      private int y;
      private int start;
      private int bwidth;
      private int pwidth;
      private int p;
      private PixelEntry _Current;
      private PixelEntry.SetColorEventHandler _SetColor;
      private ImageLockMode _Mode;
      private bool hasAlpha;

      public InternalBitmapEnumerator(Bitmap bitmap, ImageLockMode mode)
      {
        this._Bitmap = bitmap;
        this._Mode = mode;
        this._SetColor = new PixelEntry.SetColorEventHandler(this.SetColor);
        this.pwidth = Marshal.SizeOf(typeof (Sagian.Controls.NativeMethods.RGBQUAD));
        this.hasAlpha = bitmap.PixelFormat != PixelFormat.Format32bppRgb;
        this.Reset();
      }

      public void Reset()
      {
        this.CloseBits();
        this._Current = (PixelEntry) null;
      }

      object IEnumerator.Current => (object) this._Current;

      bool IEnumerator.MoveNext()
      {
        if (this.GetBits())
        {
          this.x = 0;
          this.y = 0;
        }
        else
        {
          ++this.x;
          if (this.x >= this._Data.Width)
          {
            ++this.y;
            this.x = 0;
            if (this.y >= this._Data.Height)
            {
              this.CloseBits();
              return false;
            }
          }
        }
        this.p = this.start + this.y * this.bwidth + this.x * Marshal.SizeOf(typeof (Sagian.Controls.NativeMethods.RGBQUAD));
        switch (this._Mode)
        {
          case ImageLockMode.ReadOnly:
            this._Current = new PixelEntry(this.x, this.y, ((Sagian.Controls.NativeMethods.RGBQUAD) Marshal.PtrToStructure((IntPtr) this.p, typeof (Sagian.Controls.NativeMethods.RGBQUAD))).Color, (PixelEntry.SetColorEventHandler) null);
            break;
          case ImageLockMode.WriteOnly:
            this._Current = new PixelEntry(this.x, this.y, Color.Empty, this._SetColor);
            break;
          case ImageLockMode.ReadWrite:
            this._Current = new PixelEntry(this.x, this.y, ((Sagian.Controls.NativeMethods.RGBQUAD) Marshal.PtrToStructure((IntPtr) this.p, typeof (Sagian.Controls.NativeMethods.RGBQUAD))).Color, this._SetColor);
            break;
        }
        return true;
      }

      private bool GetBits()
      {
        if (this._Data != null)
          return false;
        try
        {
          this._Data = this._Bitmap.LockBits(new Rectangle(0, 0, this._Bitmap.Width, this._Bitmap.Height), this._Mode, this._Bitmap.PixelFormat);
        }
        catch (Exception ex)
        {
          throw new Exception("Unable to enumerate the bitmap: internal bitmap data is already locked.", ex);
        }
        this.bwidth = Math.Abs(this._Data.Stride);
        this.start = this._Data.Stride >= 0 ? (int) this._Data.Scan0 : (int) this._Data.Scan0 + this._Data.Stride * (this._Data.Height - 1);
        return true;
      }

      private void CloseBits()
      {
        if (this._Data == null)
          return;
        this._Bitmap.UnlockBits(this._Data);
        this._Data = (BitmapData) null;
      }

      private void SetColor(Color newColor) => Marshal.StructureToPtr((object) Sagian.Controls.NativeMethods.RGBQUAD.FromColor(newColor), (IntPtr) this.p, false);
    }

    internal class BitmapEnumeratorTestSet : TestSet
    {
      private Random _Rand;
      private Bitmap _TestBmp1;

      private Color ColorForPixel(int x, int y) => Color.FromArgb((x + y) % 256, x % 256, y % 256, (x + y) % 256);

      private Color RandColor() => Color.FromArgb(this._Rand.Next(256), this._Rand.Next(256), this._Rand.Next(256), this._Rand.Next(256));

      private Color RandColorNoAlpha() => Color.FromArgb(this._Rand.Next(256), this._Rand.Next(256), this._Rand.Next(256));

      protected internal override void Setup() => this._Rand = new Random(13);

      protected internal override void Teardown()
      {
      }

      protected internal override void SetupOnce()
      {
        this._TestBmp1 = new Bitmap(8, 8, PixelFormat.Format32bppArgb);
        for (int x = 0; x < 8; ++x)
        {
          for (int y = 0; y < 8; ++y)
            this._TestBmp1.SetPixel(x, y, this.ColorForPixel(x, y));
        }
      }

      protected internal override void TeardownOnce() => this._TestBmp1.Dispose();

      [TestException("Bitmap was enumerated in a read-only mode.")]
      public void TestReadOnly()
      {
        using (Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppRgb))
        {
          using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(bitmap, ImageLockMode.ReadOnly))
          {
            foreach (PixelEntry pixelEntry in bitmapEnumerator)
              pixelEntry.Color = Color.Black;
          }
        }
      }

      public void TestReadWrite()
      {
        Color color = this.RandColorNoAlpha();
        using (Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppRgb))
        {
          using (Graphics graphics = Graphics.FromImage((Image) bitmap))
            graphics.Clear(color);
          using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(bitmap, ImageLockMode.ReadWrite))
          {
            foreach (PixelEntry pixelEntry in bitmapEnumerator)
            {
              if (pixelEntry.Color != color)
                TestSet.Fail(string.Format("Pixel colors do not match for {0},{1}:\n{2} != \n{3}", (object) pixelEntry.X, (object) pixelEntry.Y, (object) pixelEntry.Color, (object) color));
              pixelEntry.Color = Color.Black;
            }
          }
        }
      }

      public void TestWriteOnly()
      {
        using (Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppRgb))
        {
          using (Graphics graphics = Graphics.FromImage((Image) bitmap))
            graphics.Clear(Color.Blue);
          using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(bitmap, ImageLockMode.WriteOnly))
          {
            foreach (PixelEntry pixelEntry in bitmapEnumerator)
            {
              if (pixelEntry.Color != Color.Empty)
                TestSet.Fail(string.Format("Pixel color not empty at {0},{1}:\n{2} != \n{3}", (object) pixelEntry.X, (object) pixelEntry.Y, (object) pixelEntry.Color, (object) Color.Empty));
              pixelEntry.Color = Color.Blue;
              if (pixelEntry.Color != Color.Blue)
                TestSet.Fail(string.Format("Pixel colors do not match after writing to {0},{1}:\n{2} != \n{3}", (object) pixelEntry.X, (object) pixelEntry.Y, (object) pixelEntry.Color, (object) Color.Blue));
            }
          }
        }
      }

      [TestException("Unable to enumerate the bitmap: internal bitmap data is already locked.")]
      public void TestAlreadyLocked()
      {
        using (Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppRgb))
        {
          BitmapData bitmapdata = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
          try
          {
            using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(bitmap, ImageLockMode.ReadOnly))
              bitmapEnumerator.GetEnumerator().MoveNext();
          }
          finally
          {
            bitmap.UnlockBits(bitmapdata);
          }
        }
      }

      public void TestAlreadyLockedNoNeed()
      {
        using (Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppRgb))
        {
          BitmapData bitmapdata = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
          try
          {
            new BitmapEnumerator(bitmap, ImageLockMode.ReadOnly)?.Dispose();
          }
          finally
          {
            bitmap.UnlockBits(bitmapdata);
          }
        }
      }

      public void TestBitmapTypes()
      {
        foreach (PixelFormat format in Enum.GetValues(typeof (PixelFormat)))
        {
          bool flag = false;
          try
          {
            using (Bitmap bitmap = new Bitmap(8, 8, format))
              new BitmapEnumerator(bitmap, ImageLockMode.ReadOnly)?.Dispose();
          }
          catch (Exception ex)
          {
            flag = true;
            if (format != PixelFormat.Format32bppArgb && format != PixelFormat.Format32bppPArgb)
            {
              if (format != PixelFormat.Format32bppRgb)
                goto label_12;
            }
            TestSet.Fail("Enumerator failed on 32-bit bitmaps!");
          }
label_12:
          if (!flag && format != PixelFormat.Format32bppArgb && format != PixelFormat.Format32bppPArgb && format != PixelFormat.Format32bppRgb)
            TestSet.Fail("Enumerator failed on non-32-bit bitmaps!");
        }
      }

      public void TestRandomBitmap()
      {
        using (Bitmap bitmap1 = new Bitmap(this._Rand.Next(100) + 1, this._Rand.Next(100) + 1, PixelFormat.Format32bppArgb))
        {
          using (Bitmap bitmap2 = new Bitmap(bitmap1.Width, bitmap1.Height, PixelFormat.Format32bppArgb))
          {
            using (BitmapEnumerator bitmapEnumerator1 = new BitmapEnumerator(bitmap1, ImageLockMode.ReadWrite))
            {
              using (BitmapEnumerator bitmapEnumerator2 = new BitmapEnumerator(bitmap2, ImageLockMode.WriteOnly))
              {
                IEnumerator enumerator = bitmapEnumerator2.GetEnumerator();
                foreach (PixelEntry pixelEntry in bitmapEnumerator1)
                {
                  pixelEntry.Color = this.RandColor();
                  enumerator.MoveNext();
                  ((PixelEntry) enumerator.Current).Color = pixelEntry.Color;
                }
              }
            }
            using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(bitmap2, ImageLockMode.ReadOnly))
            {
              foreach (PixelEntry pixelEntry in bitmapEnumerator)
              {
                if (pixelEntry.Color != bitmap1.GetPixel(pixelEntry.X, pixelEntry.Y))
                  TestSet.Fail(string.Format("Pixel colors do not match for {0},{1}:\n{2} != \n{3}", (object) pixelEntry.X, (object) pixelEntry.Y, (object) pixelEntry.Color, (object) bitmap1.GetPixel(pixelEntry.X, pixelEntry.Y)));
              }
            }
          }
        }
      }

      public void TestPixelMapping()
      {
        using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(this._TestBmp1, ImageLockMode.ReadOnly))
        {
          foreach (PixelEntry pixelEntry in bitmapEnumerator)
          {
            if (pixelEntry.Color != this.ColorForPixel(pixelEntry.X, pixelEntry.Y))
              TestSet.Fail(string.Format("Pixel colors do not match for {0},{1}:\n{2} != \n{3}", (object) pixelEntry.X, (object) pixelEntry.Y, (object) pixelEntry.Color, (object) this.ColorForPixel(pixelEntry.X, pixelEntry.Y)));
          }
        }
      }

      public void TestPixelWriteAndRead()
      {
        using (Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppArgb))
        {
          using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(bitmap, ImageLockMode.WriteOnly))
          {
            foreach (PixelEntry pixelEntry in bitmapEnumerator)
              pixelEntry.Color = this.ColorForPixel(pixelEntry.X, pixelEntry.Y);
          }
          for (int x = 0; x < 8; ++x)
          {
            for (int y = 0; y < 8; ++y)
            {
              if (bitmap.GetPixel(x, y) != this.ColorForPixel(x, y))
                TestSet.Fail(string.Format("Pixel colors do not match for {0},{1}: {2} != {3}", (object) x, (object) y, (object) bitmap.GetPixel(x, y), (object) this.ColorForPixel(x, y)));
            }
          }
        }
      }

      public void TestOrdering()
      {
        int num1 = 0;
        int num2 = 0;
        using (BitmapEnumerator bitmapEnumerator = new BitmapEnumerator(this._TestBmp1, ImageLockMode.ReadOnly))
        {
          foreach (PixelEntry pixelEntry in bitmapEnumerator)
          {
            if (pixelEntry.X < 0 || pixelEntry.X >= this._TestBmp1.Width)
              TestSet.Fail(string.Format("Invald x value: {0}", (object) pixelEntry.X));
            if (pixelEntry.Y < 0 || pixelEntry.Y >= this._TestBmp1.Width)
              TestSet.Fail(string.Format("Invald y value: {0}", (object) pixelEntry.Y));
            if (pixelEntry.X != num1)
              TestSet.Fail(string.Format("Expected x={0}, got x={1}", (object) num1, (object) pixelEntry.X));
            if (pixelEntry.Y != num2)
              TestSet.Fail(string.Format("Expected y={0}, got y={1}", (object) num2, (object) pixelEntry.Y));
            ++num1;
            if (num1 >= this._TestBmp1.Width)
            {
              num1 = 0;
              ++num2;
            }
          }
        }
      }
    }
  }
}
