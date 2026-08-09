 
using System;

namespace Sagian.QueueEngine
{
  public class RuntimeErrorEventArgs : EventArgs
  {
    public IError Error;

    public RuntimeErrorEventArgs(IError error) => this.Error = error;
  }
}
