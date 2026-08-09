
// Type: Sagian.Controls.AlphaImageListStreamer




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class AlphaImageListStreamer
  {
    private AlphaImageCollection _Collection = (AlphaImageCollection) null;

    public AlphaImageCollection Collection
    {
      get => this._Collection;
      set => this._Collection = value;
    }

    public AlphaImageListStreamer(AlphaImageList ailist) => this.Collection = ailist.Images;

    public AlphaImageListStreamer()
    {
    }
  }
}
