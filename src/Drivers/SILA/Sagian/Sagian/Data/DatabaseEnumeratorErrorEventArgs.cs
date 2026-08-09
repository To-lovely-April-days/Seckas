 
using Sagian.TestingFramework;
using System;

namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class DatabaseEnumeratorErrorEventArgs : EventArgs
  {
    private Exception _Exception;

    public DatabaseEnumeratorErrorEventArgs(Exception ex) => this._Exception = ex;

    public Exception Exception => this._Exception;
  }
}
