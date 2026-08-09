 
using Sagian.Stable.Communications;
using System.Runtime.InteropServices;

namespace Biomek.Robotic.Transport.BRT
{
  public class ASCIISagianProtocol : ASCIIProtocol, IProtocol
  {
    public ASCIISagianProtocol(IPort port)
      : base(port)
    {
    }

    //IPort IProtocol.Port() => this.Port;

    //void IProtocol.set_Port([In] IPort obj0) => this.Port = obj0;

    //bool IProtocol.get_IsOpen() => this.IsOpen;

    void IProtocol.Open([In] PortCallback obj0) => this.Open(obj0);

    void IProtocol.Close([In] PortCallback obj0) => this.Close(obj0);
  }
}
