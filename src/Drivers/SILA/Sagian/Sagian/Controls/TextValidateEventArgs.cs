
// Type: Sagian.Controls.TextValidateEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class TextValidateEventArgs : EventArgs
  {
    private string _Text;
    private bool _AcceptChange = true;

    public string Text
    {
      get => this._Text;
      set => this._Text = value;
    }

    public bool AcceptChange
    {
      get => this._AcceptChange;
      set => this._AcceptChange = value;
    }

    public TextValidateEventArgs(string text) => this._Text = text;
  }
}
