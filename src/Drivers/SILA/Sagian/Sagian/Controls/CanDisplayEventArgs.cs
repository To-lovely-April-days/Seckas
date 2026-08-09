
// Type: Sagian.Controls.CanDisplayEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class CanDisplayEventArgs : EventArgs
  {
    private bool _CanDisplay = true;
    private bool _IsVisible = true;
    private string _Reason;

    public bool CanDisplay
    {
      get => this._CanDisplay;
      set => this._CanDisplay = value;
    }

    public bool IsVisible
    {
      get => this._IsVisible;
      set => this._IsVisible = value;
    }

    public string Reason
    {
      get => this._Reason;
      set => this._Reason = value;
    }
  }
}
