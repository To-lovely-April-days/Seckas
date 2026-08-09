
// Type: Sagian.Controls.Testing.FileCheckEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class FileCheckEventArgs
  {
    public readonly string Filename;

    public FileCheckEventArgs(string filename) => this.Filename = filename;
  }
}
