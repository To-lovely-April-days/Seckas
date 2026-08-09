  
using Sagian.TestingFramework;
using System; 

namespace Utilities
{
  [Owner("Nate Terpstra")]
  public class ModalMessageLoop
  {
    private bool _Break = false;
    private bool _InLoop = false;

    //public void Execute()
    //{
    //  if (this._InLoop)
    //    throw new Exception("Cannot execute a modal loop while already executing.");
    //  this._Break = false;
    //  this._InLoop = true;
    //  try
    //  {
    //    while (!this._Break)
    //    {
    //      NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 1279);
    //      Application.DoEvents();
    //    }
    //  }
    //  finally
    //  {
    //    this._InLoop = false;
    //  }
    //}

    public void Break() => this._Break = true;
  }
}
