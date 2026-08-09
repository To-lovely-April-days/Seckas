 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Utilities
{
  [Owner("Nate Terpstra")]
  public class Gradient
  {
    private ArrayList _colors;
    public static readonly Gradient GreyScale = new Gradient(new Color[2]
    {
      Color.Black,
      Color.White
    });
    public static readonly Gradient HeatMap = new Gradient(new Color[5]
    {
      Color.Blue,
      Color.Aqua,
      Color.Yellow,
      Color.Red,
      Color.Maroon
    });
    public static readonly Gradient Rain = new Gradient(new Color[5]
    {
      Color.Green,
      Color.Lime,
      Color.Yellow,
      Color.Red,
      Color.White
    });

    public Gradient() => this._colors = new ArrayList();

    public Gradient(Color[] colors) => this._colors = new ArrayList((ICollection) colors);

    public void Clear() => this._colors.Clear();

    public int Count => this._colors.Count;

    public int Add(Color c) => this._colors.Add((object) c);

    public void Insert(int index, Color c) => this._colors.Insert(index, (object) c);

    public void RemoveAt(int index) => this._colors.RemoveAt(index);

    public Color this[int index]
    {
      get => (Color) this._colors[index];
      set => this._colors[index] = (object) value;
    }

    public virtual Color this[double percent]
    {
      get
      {
        if (percent < 0.0 || percent > 1.0)
          throw new ArgumentException("Percent must be between 0 and 1.");
        int index1 = (int) Math.Floor(percent * (double) (this._colors.Count - 1));
        int index2 = index1 + 1;
        if (index2 >= this._colors.Count)
        {
          --index1;
          --index2;
        }
        Color color1 = this[index1];
        Color color2 = this[index2];
        percent -= (double) index1 * (1.0 / (double) (this._colors.Count - 1));
        percent *= (double) (this._colors.Count - 1);
        return Color.FromArgb((int) (byte) Math.Min((int) ((double) color1.A * (1.0 - percent)) + (int) ((double) color2.A * percent), (int) byte.MaxValue), (int) (byte) Math.Min((int) ((double) color1.R * (1.0 - percent)) + (int) ((double) color2.R * percent), (int) byte.MaxValue), (int) (byte) Math.Min((int) ((double) color1.G * (1.0 - percent)) + (int) ((double) color2.G * percent), (int) byte.MaxValue), (int) (byte) Math.Min((int) ((double) color1.B * (1.0 - percent)) + (int) ((double) color2.B * percent), (int) byte.MaxValue));
      }
    }

    public Brush AsVerticalBrush(int brushWidth)
    {
      Bitmap bitmap = new Bitmap(1, brushWidth, PixelFormat.Format24bppRgb);
      for (int y = 0; y < brushWidth; ++y)
        bitmap.SetPixel(0, y, this[(double) y / ((double) brushWidth - 1.0)]);
      return (Brush) new TextureBrush((Image) bitmap, WrapMode.TileFlipY);
    }

    public Brush AsHorizontalBrush(int brushWidth)
    {
      Bitmap bitmap = new Bitmap(brushWidth, 1, PixelFormat.Format24bppRgb);
      for (int x = 0; x < brushWidth; ++x)
        bitmap.SetPixel(x, 0, this[(double) x / ((double) brushWidth - 1.0)]);
      return (Brush) new TextureBrush((Image) bitmap, WrapMode.TileFlipX);
    }

    public Color[] AsColorArray(int count)
    {
      Color[] colorArray = new Color[count];
      for (int index = 0; index < count; ++index)
        colorArray[index] = this[(double) index / (double) (count - 1)];
      return colorArray;
    }

    //public NativeMethods.RGBTRIPLE[] AsRGBTripleArray(int count)
    //{
    //  NativeMethods.RGBTRIPLE[] rgbtripleArray = new NativeMethods.RGBTRIPLE[count];
    //  for (int index = 0; index < count; ++index)
    //    rgbtripleArray[index].Color = this[(double) index / (double) (count - 1)];
    //  return rgbtripleArray;
    //}
  }
}
