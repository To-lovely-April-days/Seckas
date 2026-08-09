 

using Sagian.TestingFramework;
using System;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class DatabaseEnumeratorFinishedEventArgs : EventArgs
  {
    private bool _Success;

    public DatabaseEnumeratorFinishedEventArgs(bool success) => this._Success = success;

    public bool Success => this._Success;
  }
}
