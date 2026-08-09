
// Type: Sagian.Controls.Testing.SaveFileEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class SaveFileEventArgs : EventArgs
  {
    public readonly string Filename;

    public SaveFileEventArgs(string filename) => this.Filename = filename;
  }
}
