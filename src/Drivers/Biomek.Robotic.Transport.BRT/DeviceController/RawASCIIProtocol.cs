 
using Sagian.Stable.Communications;
using System.Text;

namespace Biomek.Robotic.Transport.BRT
{
  public class RawASCIIProtocol : RawBinaryProtocol
  {
    private const string CR_LF = "\r\n";
    protected Encoding Encoder = (Encoding) new ASCIIEncoding();
    protected string receiveBuffer = "";
    private string _SendPreamble = "";
    private string _ReceivePreamble = "";
    private string _SendPostamble = "\r\n";
    private string _ReceivePostamble = "\r\n";

    public string SendPreamble
    {
      get => this._SendPreamble;
      set => this._SendPreamble = value;
    }

    public string ReceivePreamble
    {
      get => this._ReceivePreamble;
      set => this._ReceivePreamble = value;
    }

    public string SendPostamble
    {
      get => this._SendPostamble;
      set => this._SendPostamble = value;
    }

    public string ReceivePostamble
    {
      get => this._ReceivePostamble;
      set => this._ReceivePostamble = value;
    }

    public RawASCIIProtocol(IPort port)
      : base(port)
    {
    }

    public void Send(string data)
    {
      data = this.SendPreamble + data + this.SendPostamble;
      this.SendBytes(this.Encoder.GetBytes(data));
    }

    protected override void ReceiveByte(byte b)
    {
      this.receiveBuffer += ((char) b).ToString();
      if (!this.receiveBuffer.EndsWith(this.ReceivePostamble))
        return;
      this.OnRawASCIIReceived(new RawASCIIEventArgs(this.receiveBuffer));
      this.receiveBuffer = "";
    }

    public event RawASCIIEventHandler RawASCIIReceived;

    protected void OnRawASCIIReceived(RawASCIIEventArgs args)
    {
      string str = args.Data.Remove(0, this.ReceivePreamble.Length);
      RawASCIIEventArgs e = new RawASCIIEventArgs(str.Remove(str.Length - this.ReceivePostamble.Length));
      if (this.RawASCIIReceived == null)
        return;
      this.RawASCIIReceived((object) this, e);
    }
  }
}
