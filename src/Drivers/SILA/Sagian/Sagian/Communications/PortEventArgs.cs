 
using Sagian.TestingFramework;
using System;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  public class PortEventArgs : EventArgs
  {
    public byte Data;

    public PortEventArgs(byte data) => this.Data = data;
  }
}
