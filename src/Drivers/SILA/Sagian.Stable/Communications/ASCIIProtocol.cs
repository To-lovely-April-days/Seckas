// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.ASCIIProtocol
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System.Text;

namespace Sagian.Stable.Communications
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
