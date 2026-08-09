
// Type: Sagian.Controls.AlphaImageEventArgs




using System;

namespace Sagian.Controls
{
  public class AlphaImageEventArgs : EventArgs
  {
    private AlphaImage _Image;

    public AlphaImage Image => this._Image;

    public AlphaImageEventArgs(AlphaImage img) => this._Image = img;
  }
}
