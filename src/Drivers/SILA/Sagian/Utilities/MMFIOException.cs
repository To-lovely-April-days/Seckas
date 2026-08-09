 
using Sagian.TestingFramework;
using System.IO;

namespace Utilities
{
  [Owner("Chris Frolik")]
  internal class MMFIOException : IOException
  {
    private int _Win32Error = 0;

    public int Win32ErrorCode => this._Win32Error;

    public override string Message
    {
      get
      {
        if (this.Win32ErrorCode == 0)
          return base.Message;
        return base.Message + " (" + (object) this.Win32ErrorCode + ")";
      }
    }

    public MMFIOException(int error) => this._Win32Error = error;

    public MMFIOException(string message)
      : base(message)
    {
    }
  }
}
