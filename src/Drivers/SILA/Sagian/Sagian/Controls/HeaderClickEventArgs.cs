
// Type: Sagian.Controls.HeaderClickEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class HeaderClickEventArgs : EventArgs
  {
    private int _Column;

    public HeaderClickEventArgs(int column) => this._Column = column;

    public int Column
    {
      get => this._Column;
      set => this._Column = value;
    }
  }
}
