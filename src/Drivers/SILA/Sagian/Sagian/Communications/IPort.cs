 
using System;

namespace Sagian.Communications
{
  public interface IPort
  {
    void Open();

    void Close();

    bool IsOpen { get; }

    double TimeToOutputBufferEmpty { get; }

    void SendByte(byte b);

    void SendBytes(byte[] data, uint len);

    event EventHandler Opened;

    event EventHandler Closed;

    event PortEventHandler Received;

    event PortEventHandler Sent;
  }
}
