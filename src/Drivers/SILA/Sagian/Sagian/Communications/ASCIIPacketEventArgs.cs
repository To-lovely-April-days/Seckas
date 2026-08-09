 

using Sagian.TestingFramework;
using System;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  public class ASCIIPacketEventArgs : EventArgs
  {
    public string Data;

    public ASCIIPacketEventArgs(string data) => this.Data = data;
  }
}
