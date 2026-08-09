
// Type: Sagian.Controls.ValidationErrorEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ValidationErrorEventArgs : EventArgs
  {
    private ValidationError _Error;

    public ValidationError Error => this._Error;

    public ValidationErrorEventArgs(ValidationError error) => this._Error = error;
  }
}
