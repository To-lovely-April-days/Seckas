
// Type: Sagian.Controls.AlphaImage




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class AlphaImage : IDisposable
  {
    private Image _Image;
    private string _Name = string.Empty;

    public Image Image => this._Image;

    public string Name
    {
      get => this._Name;
      set => this._Name = value;
    }

    public int Width => this.Image.Width;

    public int Height => this.Image.Height;

    public Size Size => this.Image.Size;

    [Browsable(false)]
    public bool IsDisposed => this._Image == null;

    public AlphaImage(Image img) => this._Image = img;

    public AlphaImage(Image img, string name)
    {
      this._Image = img;
      this._Name = name;
    }

    public void ConvertToBitmap()
    {
      if (this._Image is Bitmap)
        return;
      Bitmap bitmap = new Bitmap(this._Image);
      this._Image.Dispose();
      this._Image = (Image) bitmap;
    }

    public override string ToString() => string.Format("{0} (Size: {1}x{2})", (object) this._Image.ToString(), (object) this.Width, (object) this.Height);

    public void Resize(Size newSize)
    {
      if (!(newSize != this.Size))
        return;
      Image image = this._Image;
      this._Image = (Image) new Bitmap(image, newSize);
      image.Dispose();
    }

    public void Dispose()
    {
      if (this._Image == null)
        return;
      this._Image.Dispose();
      this._Image = (Image) null;
    }
  }
}
