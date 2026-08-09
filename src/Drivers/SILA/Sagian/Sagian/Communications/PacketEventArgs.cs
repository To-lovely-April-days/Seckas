 

using Sagian.TestingFramework;
using System;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  public class PacketEventArgs : EventArgs
  {
    public byte[] Data;
    public int Length;

    public PacketEventArgs(byte[] data, int length)
    {
      this.Data = data;
      this.Length = length;
    }
  }
}
