 
using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Utilities
{
  [Owner("Nate Terpstra")]
  public class PixelEntry
  {
    private int _X;
    private int _Y;
    private Color _Color;

    private event PixelEntry.SetColorEventHandler _SetColor;

    internal PixelEntry(int x, int y, Color c, PixelEntry.SetColorEventHandler onSetColor)
    {
      this._X = x;
      this._Y = y;
      this._Color = c;
      this._SetColor = onSetColor;
    }

    public int X => this._X;

    public int Y => this._Y;

    public Color Color
    {
      get => this._Color;
      set
      {
        if (this._SetColor == null)
          throw new Exception("Bitmap was enumerated in a read-only mode.");
        if (!(value != this._Color))
          return;
        this._SetColor(value);
        this._Color = value;
      }
    }

    internal delegate void SetColorEventHandler(Color newColor);
  }
}
