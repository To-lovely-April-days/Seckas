
// Type: Sagian.Controls.SingletonConnectEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class SingletonConnectEventArgs : EventArgs
  {
    private string[] _CommandLineArgs;

    public SingletonConnectEventArgs(string[] commandLineArgs) => this._CommandLineArgs = commandLineArgs;

    public string[] CommandLineArgs => this._CommandLineArgs;
  }
}
