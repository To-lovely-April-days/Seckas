 
using System;

namespace Biomek.Robotic.Transport.BRT
{
  public class RawASCIIEventArgs : EventArgs
  {
    private string _Data;

    public string Data => this._Data;

    public RawASCIIEventArgs(string data) => this._Data = data;
  }
}
