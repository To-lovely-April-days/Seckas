 
using Sagian.Stable.Communications;

namespace Biomek.Robotic.Transport.BRT
{
  public class RawBinaryProtocol : IProtocol
  {
    public static readonly string PROTOCOL_NOT_OPEN_EXCEPTION_MESSAGE = "The protocol is not open.  Make sure to wait for the Opened event before sending.";
    protected IPort _Port;
    protected bool _IsOpen;

    public IPort Port
    {
      get => this._Port;
      set => this._Port = value;
    }

    public bool IsOpen => this._IsOpen && this._Port.IsOpen;

    public RawBinaryProtocol(IPort port)
    {
      this._Port = port;
      this._Port.Received += new PortEventHandler(this.Port_Received);
    }

    private void Port_Received(object sender, PortEventArgs e) => this.ReceiveByte(e.Data);

    public void Open(PortCallback opened) => this.Close((PortCallback) (ignored => this._Port.Open((PortCallback) (error =>
    {
      if (error == null)
        this._IsOpen = true;
      opened(error);
    }))));

    public void Close(PortCallback closed) => this._Port.Close(closed);

    public void SendBytes(byte[] data)
    {
      if (!this.IsOpen)
        throw new PortException(RawBinaryProtocol.PROTOCOL_NOT_OPEN_EXCEPTION_MESSAGE);
      this._Port.SendBytes(data, (uint) data.Length);
    }

    protected virtual void ReceiveByte(byte b)
    {
    }
  }
}
