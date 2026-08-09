 

using Sagian.TestingFramework;
using System.Text;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  public class ASCIIProtocol : BinaryProtocol
  {
    private Encoding Encoder;

    protected override void OnPacketReceived(PacketEventArgs e)
    {
      base.OnPacketReceived(e);
      this.DoASCIIPacketReceived(this.Encoder.GetString(e.Data, 0, e.Length));
    }

    public ASCIIProtocol(IPort port)
      : base(port)
    {
      this.Encoder = (Encoding) new ASCIIEncoding();
    }

    public virtual void Send(string data) => this.Send(this.Encoder.GetBytes(data));

    public event ASCIIPacketEventHandler ASCIIPacketReceived;

    protected virtual void OnASCIIPacketReceived(ASCIIPacketEventArgs e)
    {
      if (this.ASCIIPacketReceived == null)
        return;
      this.ASCIIPacketReceived((object) this, e);
    }

    protected internal void DoASCIIPacketReceived(string data) => this.OnASCIIPacketReceived(new ASCIIPacketEventArgs(data));
  }
}
