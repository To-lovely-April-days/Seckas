
// Type: Sagian.Controls.BitmapCache




using Sagian.TestingFramework;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class BitmapCache : Component
  {
    private BitmapHashtable _bitmaps;

    public BitmapCache()
      : this((IContainer) null)
    {
    }

    public BitmapCache(IContainer container)
    {
      container?.Add((IComponent) this);
      this._bitmaps = new BitmapHashtable();
    }

    protected override void Dispose(bool disposing)
    {
      if (!disposing)
        return;
      this._bitmaps.Dispose();
    }

    public BitmapHashtable Bitmaps => this._bitmaps;
  }
}
