
// Type: Sagian.Controls.SizeEventArgs




using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class SizeEventArgs : EventArgs
  {
    private Size _Size;

    public Size Size
    {
      get => this._Size;
      set => this._Size = value;
    }

    public SizeEventArgs(Size defaultSize) => this._Size = defaultSize;
  }
}
