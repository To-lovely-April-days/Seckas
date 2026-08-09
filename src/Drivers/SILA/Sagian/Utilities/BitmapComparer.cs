 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;

namespace Utilities
{
  [Owner("Nate Terpstra")]
  public class BitmapComparer
  {
    public static bool IsBitmap32Bit(Bitmap bitmap) => bitmap.PixelFormat == PixelFormat.Format32bppArgb || bitmap.PixelFormat == PixelFormat.Format32bppPArgb || bitmap.PixelFormat == PixelFormat.Format32bppRgb;

    public static Bitmap To32Bit(Image source)
    {
      if (source is Bitmap && source.PixelFormat == PixelFormat.Format32bppArgb)
        return (Bitmap) source;
      Bitmap bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
      using (Graphics graphics = Graphics.FromImage((Image) bitmap))
        graphics.DrawImage(source, 0, 0);
      return bitmap;
    }

    public static bool SameImages(Bitmap bitmap1, Bitmap bitmap2) => BitmapComparer.SameImages(bitmap1, bitmap2, 0);

    public static bool SameImages(Bitmap bitmap1, Bitmap bitmap2, int tolerance)
    {
      if (bitmap1 == null || bitmap2 == null)
        return false;
      if (bitmap1 == bitmap2)
        return true;
      if (bitmap1.PixelFormat != bitmap2.PixelFormat)
        return false;
      if (!BitmapComparer.IsBitmap32Bit(bitmap1))
        throw new ArgumentException("PixelFormat must be 32-bit.", nameof (bitmap1));
      if (!BitmapComparer.IsBitmap32Bit(bitmap2))
        throw new ArgumentException("PixelFormat must be 32-bit.", nameof (bitmap2));
      int width = bitmap1.Width;
      int height = bitmap1.Height;
      if (bitmap2.Width != width || bitmap2.Height != height)
        return false;
      //using (BitmapEnumerator bitmapEnumerator1 = new BitmapEnumerator(bitmap1, ImageLockMode.ReadOnly))
      //{
      //  using (BitmapEnumerator bitmapEnumerator2 = new BitmapEnumerator(bitmap2, ImageLockMode.ReadOnly))
      //  {
      //    IEnumerator enumerator = bitmapEnumerator2.GetEnumerator();
      //    foreach (PixelEntry pixelEntry in bitmapEnumerator1)
      //    {
      //      if (!enumerator.MoveNext())
      //        throw new Exception("The bitmap internal data does not match.");
      //      if (tolerance == 0)
      //      {
      //        if (pixelEntry.Color != ((PixelEntry) enumerator.Current).Color)
      //          return false;
      //      }
      //      else
      //      {
      //        PixelEntry current = (PixelEntry) enumerator.Current;
      //        Color color = pixelEntry.Color;
      //        int r1 = (int) color.R;
      //        color = current.Color;
      //        int r2 = (int) color.R;
      //        if (Math.Abs(r1 - r2) <= tolerance)
      //        {
      //          color = pixelEntry.Color;
      //          int g1 = (int) color.G;
      //          color = current.Color;
      //          int g2 = (int) color.G;
      //          if (Math.Abs(g1 - g2) <= tolerance)
      //          {
      //            color = pixelEntry.Color;
      //            int b1 = (int) color.B;
      //            color = current.Color;
      //            int b2 = (int) color.B;
      //            if (Math.Abs(b1 - b2) <= tolerance)
      //            {
      //              color = pixelEntry.Color;
      //              int a1 = (int) color.A;
      //              color = current.Color;
      //              int a2 = (int) color.A;
      //              if (Math.Abs(a1 - a2) <= tolerance)
      //                continue;
      //            }
      //          }
      //        }
      //        return false;
      //      }
      //    }
      //  }
      //}
      return true;
    }

    public static bool SameImages(
      Bitmap bitmap1,
      Bitmap bitmap2,
      Color pixelsSame,
      Color pixelsDifferent,
      out Bitmap bitmapXORResult,
      out Bitmap bitmapMaskedResult)
    {
      bitmapXORResult = (Bitmap) null;
      bitmapMaskedResult = (Bitmap) null;
      if (bitmap1 == null || bitmap2 == null)
        return false;
      if (bitmap1 == bitmap2)
        return true;
      if (bitmap1.PixelFormat != bitmap2.PixelFormat)
        return false;
      if (!BitmapComparer.IsBitmap32Bit(bitmap1))
        throw new ArgumentException("PixelFormat must be 32-bit.", nameof (bitmap1));
      if (!BitmapComparer.IsBitmap32Bit(bitmap2))
        throw new ArgumentException("PixelFormat must be 32-bit.", nameof (bitmap2));
      int width = bitmap1.Width;
      int height = bitmap1.Height;
      if (bitmap2.Width != width || bitmap2.Height != height)
        return false;
      if (pixelsSame.ToArgb() == pixelsDifferent.ToArgb())
        throw new Exception("Arguments pixelsSame and pixelsDifferent must have different color values.");
      bitmapXORResult = new Bitmap(width, height, bitmap1.PixelFormat);
      bitmapMaskedResult = new Bitmap(width, height, bitmap1.PixelFormat);
      bool flag = true;
      //using (BitmapEnumerator bitmapEnumerator1 = new BitmapEnumerator(bitmap1, ImageLockMode.ReadOnly))
      //{
      //  using (BitmapEnumerator bitmapEnumerator2 = new BitmapEnumerator(bitmap2, ImageLockMode.ReadOnly))
      //  {
      //    using (BitmapEnumerator bitmapEnumerator3 = new BitmapEnumerator(bitmapXORResult, ImageLockMode.WriteOnly))
      //    {
      //      using (BitmapEnumerator bitmapEnumerator4 = new BitmapEnumerator(bitmapMaskedResult, ImageLockMode.WriteOnly))
      //      {
      //        IEnumerator enumerator1 = bitmapEnumerator2.GetEnumerator();
      //        IEnumerator enumerator2 = bitmapEnumerator3.GetEnumerator();
      //        IEnumerator enumerator3 = bitmapEnumerator4.GetEnumerator();
      //        foreach (PixelEntry pixelEntry1 in bitmapEnumerator1)
      //        {
      //          if (!enumerator1.MoveNext() || !enumerator2.MoveNext() || !enumerator3.MoveNext())
      //            throw new Exception("The bitmap internal data does not match.");
      //          PixelEntry current1 = (PixelEntry) enumerator1.Current;
      //          PixelEntry current2 = (PixelEntry) enumerator2.Current;
      //          PixelEntry current3 = (PixelEntry) enumerator3.Current;
      //          if (pixelEntry1.Color != current1.Color)
      //          {
      //            current3.Color = pixelsDifferent;
      //            PixelEntry pixelEntry2 = current2;
      //            Color color1 = pixelEntry1.Color;
      //            int r1 = (int) color1.R;
      //            color1 = current1.Color;
      //            int r2 = (int) color1.R;
      //            int red = r1 ^ r2;
      //            color1 = pixelEntry1.Color;
      //            int g1 = (int) color1.G;
      //            color1 = current1.Color;
      //            int g2 = (int) color1.G;
      //            int green = g1 ^ g2;
      //            color1 = pixelEntry1.Color;
      //            int b1 = (int) color1.B;
      //            color1 = current1.Color;
      //            int b2 = (int) color1.B;
      //            int blue = b1 ^ b2;
      //            Color color2 = Color.FromArgb(red, green, blue);
      //            pixelEntry2.Color = color2;
      //            flag = false;
      //          }
      //          else
      //          {
      //            current3.Color = pixelsSame;
      //            current2.Color = Color.Transparent;
      //          }
      //        }
      //      }
      //    }
      //  }
      //}
      return flag;
    }

    [Test]
    private static void TestCompareBitmaps()
    {
      Random random = new Random(13);
      using (Bitmap bitmap1 = new Bitmap(1, 1, PixelFormat.Format32bppArgb))
      {
        using (Bitmap bitmap2 = new Bitmap(1, 1, PixelFormat.Format32bppArgb))
        {
          Color color = Color.FromArgb(random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue));
          bitmap1.SetPixel(0, 0, color);
          bitmap2.SetPixel(0, 0, color);
          if (!BitmapComparer.SameImages(bitmap1, bitmap2))
            throw new Exception("SameImages returned false for identical bitmaps.");
          bitmap2.SetPixel(0, 0, Color.FromArgb((int) byte.MaxValue - (int) color.A, (int) color.R, (int) color.G, (int) color.B));
          if (BitmapComparer.SameImages(bitmap1, bitmap2))
            throw new Exception("SameImages returned true for bitmaps differing in alpha.");
          bitmap2.SetPixel(0, 0, Color.FromArgb((int) color.A, (int) byte.MaxValue - (int) color.R, (int) color.G, (int) color.B));
          if (BitmapComparer.SameImages(bitmap1, bitmap2))
            throw new Exception("SameImages returned true for bitmaps differing in red.");
          bitmap2.SetPixel(0, 0, Color.FromArgb((int) color.A, (int) color.R, (int) byte.MaxValue - (int) color.G, (int) color.B));
          if (BitmapComparer.SameImages(bitmap1, bitmap2))
            throw new Exception("SameImages returned true for bitmaps differing in green.");
          bitmap2.SetPixel(0, 0, Color.FromArgb((int) color.A, (int) color.R, (int) color.G, (int) byte.MaxValue - (int) color.B));
          if (BitmapComparer.SameImages(bitmap1, bitmap2))
            throw new Exception("SameImages returned true for bitmaps differing in blue.");
        }
      }
    }

    [Test]
    private static void TestCompareBitmaps2()
    {
      Random random = new Random(13);
      using (Bitmap bitmap1 = new Bitmap(2, 1, PixelFormat.Format32bppArgb))
      {
        using (Bitmap bitmap2 = new Bitmap(2, 1, PixelFormat.Format32bppArgb))
        {
          Color color = Color.FromArgb(random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue));
          Color pixelsSame = Color.FromArgb(random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue));
          Color pixelsDifferent = Color.FromArgb(random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue), random.Next((int) byte.MaxValue));
          bitmap1.SetPixel(0, 0, color);
          bitmap1.SetPixel(1, 0, color);
          bitmap2.SetPixel(0, 0, color);
          bitmap2.SetPixel(1, 0, color);
          Bitmap bitmapXORResult;
          Bitmap bitmapMaskedResult;
          bool flag1 = BitmapComparer.SameImages(bitmap1, bitmap2, pixelsSame, pixelsDifferent, out bitmapXORResult, out bitmapMaskedResult);
          try
          {
            if (!flag1)
              throw new Exception("SameImages returned false for identical bitmaps.");
            if (bitmapXORResult.GetPixel(0, 0).ToArgb() != Color.Transparent.ToArgb() || bitmapXORResult.GetPixel(1, 0).ToArgb() != Color.Transparent.ToArgb())
              throw new Exception(string.Format("SameImages XOR image incorrect.\n{0}\n{1}", (object) bitmapXORResult.GetPixel(0, 0), (object) bitmapXORResult.GetPixel(1, 0)));
            if (!(bitmapMaskedResult.GetPixel(0, 0) != pixelsSame))
            {
              if (!(bitmapMaskedResult.GetPixel(1, 0) != pixelsSame))
                goto label_11;
            }
            throw new Exception("SameImages Mask image incorrect.");
          }
          finally
          {
            bitmapXORResult.Dispose();
            bitmapMaskedResult.Dispose();
          }
label_11:
          bitmap2.SetPixel(1, 0, Color.FromArgb((int) color.A, (int) color.R ^ (int) byte.MaxValue, (int) color.G ^ (int) byte.MaxValue, (int) color.B ^ (int) byte.MaxValue));
          bool flag2 = BitmapComparer.SameImages(bitmap1, bitmap2, pixelsSame, pixelsDifferent, out bitmapXORResult, out bitmapMaskedResult);
          try
          {
            if (flag2)
              throw new Exception("SameImages returned true for differing bitmaps.");
            if (bitmapXORResult.GetPixel(0, 0).ToArgb() != Color.Transparent.ToArgb() || bitmapXORResult.GetPixel(1, 0).ToArgb() != -1)
              throw new Exception(string.Format("SameImages XOR image incorrect.\n{0}\n{1}", (object) bitmapXORResult.GetPixel(0, 0), (object) bitmapXORResult.GetPixel(1, 0)));
            if (bitmapMaskedResult.GetPixel(0, 0) != pixelsSame || bitmapMaskedResult.GetPixel(1, 0) != pixelsDifferent)
              throw new Exception("SameImages Mask image incorrect.");
          }
          finally
          {
            bitmapXORResult.Dispose();
            bitmapMaskedResult.Dispose();
          }
        }
      }
    }

    [Test]
    private static void TestCompareBitmaps3()
    {
      using (Bitmap bitmap = new Bitmap(1, 1, PixelFormat.Format32bppRgb))
      {
        Bitmap bitmapXORResult;
        Bitmap bitmapMaskedResult;
        if (BitmapComparer.SameImages((Bitmap) null, (Bitmap) null, Color.Empty, Color.Empty, out bitmapXORResult, out bitmapMaskedResult))
          throw new Exception("SameImages returned true with null args.");
        if (bitmapXORResult != null)
          throw new Exception("SameImages created an XOR bitmap with null args.");
        if (bitmapMaskedResult != null)
          throw new Exception("SameImages created a Mask bitmap with null args.");
        if (BitmapComparer.SameImages(bitmap, (Bitmap) null, Color.Empty, Color.Empty, out bitmapXORResult, out bitmapMaskedResult))
          throw new Exception("SameImages returned true with null args.");
        if (bitmapXORResult != null)
          throw new Exception("SameImages created an XOR bitmap with null args.");
        if (bitmapMaskedResult != null)
          throw new Exception("SameImages created a Mask bitmap with null args.");
        if (!BitmapComparer.SameImages(bitmap, bitmap, Color.Empty, Color.Empty, out bitmapXORResult, out bitmapMaskedResult))
          throw new Exception("SameImages returned false with same-ref bitmaps.");
        if (bitmapXORResult != null)
          throw new Exception("SameImages created an XOR bitmap with same-ref bitmaps.");
        if (bitmapMaskedResult != null)
          throw new Exception("SameImages created a Mask bitmap with same-ref bitmaps.");
        using (Bitmap bitmap2 = new Bitmap(1, 1, PixelFormat.Format32bppArgb))
        {
          if (BitmapComparer.SameImages(bitmap, bitmap2, Color.Empty, Color.Empty, out bitmapXORResult, out bitmapMaskedResult))
            throw new Exception("SameImages returned true with different format bitmaps.");
        }
        if (bitmapXORResult != null)
          throw new Exception("SameImages created an XOR bitmap with different format bitmaps.");
        if (bitmapMaskedResult != null)
          throw new Exception("SameImages created a Mask bitmap with different format bitmaps.");
        using (Bitmap bitmap2 = new Bitmap(1, 2, bitmap.PixelFormat))
        {
          if (BitmapComparer.SameImages(bitmap, bitmap2, Color.Empty, Color.Empty, out bitmapXORResult, out bitmapMaskedResult))
            throw new Exception("SameImages returned true with different size bitmaps.");
        }
        if (bitmapXORResult != null)
          throw new Exception("SameImages created an XOR bitmap with different size bitmaps.");
        if (bitmapMaskedResult != null)
          throw new Exception("SameImages created a Mask bitmap with different size bitmaps.");
      }
    }

    private static void TestCompareBitmapsInvalidBitmap1()
    {
      foreach (PixelFormat format in Enum.GetValues(typeof (PixelFormat)))
      {
        bool flag = false;
        try
        {
          using (Bitmap bitmap1 = new Bitmap(1, 1, format))
          {
            using (Bitmap bitmap2 = new Bitmap(1, 1, format))
              BitmapComparer.SameImages(bitmap1, bitmap2);
          }
        }
        catch (Exception ex)
        {
          flag = true;
          if (format != PixelFormat.Format32bppArgb && format != PixelFormat.Format32bppPArgb)
          {
            if (format != PixelFormat.Format32bppRgb)
              goto label_15;
          }
          throw new Exception("SameImages failed on 32-bit bitmaps!");
        }
label_15:
        if (!flag && format != PixelFormat.Format32bppArgb && format != PixelFormat.Format32bppPArgb && format != PixelFormat.Format32bppRgb)
          throw new Exception("SameImages failed on non-32-bit bitmaps!");
      }
    }
  }
}
