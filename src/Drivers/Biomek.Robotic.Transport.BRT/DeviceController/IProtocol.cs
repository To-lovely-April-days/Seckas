 
using Sagian.Stable.Communications;

namespace Biomek.Robotic.Transport.BRT
{
  public interface IProtocol
  {
    IPort Port { get; set; }

    bool IsOpen { get; }

    void Open(PortCallback opened);

    void Close(PortCallback closed);
  }
}
