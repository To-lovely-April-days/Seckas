// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.IPort
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

namespace Sagian.Stable.Communications
{
  public interface IPort
  {
    void Open(PortCallback opened);

    void Close(PortCallback closed);

    bool IsOpen { get; }

    double TimeToOutputBufferEmpty { get; }

    void SendByte(byte b);

    void SendBytes(byte[] data, uint len);

    event PortEventHandler Received;

    event PortEventHandler Sent;
  }
}
