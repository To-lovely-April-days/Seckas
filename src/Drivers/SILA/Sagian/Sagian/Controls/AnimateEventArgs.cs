
// Type: Sagian.Controls.AnimateEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class AnimateEventArgs : EventArgs
  {
    private bool _Active;

    public AnimateEventArgs(bool active) => this._Active = active;

    public bool Active
    {
      get => this._Active;
      set => this._Active = value;
    }
  }
}
