// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.BinaryProtocol
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Timers;
//using System.Windows.Forms;

namespace Sagian.Stable.Communications
{
  [Owner("Chris Payne")]
  public class BinaryProtocol : TransportProtocolBase
  {
    private const int TIMER_INTERVAL = 1000;
    protected Timer _Timer;
    protected IPort _Port;
    protected bool _IsOpen;

    private void PortReceived(object sender, PortEventArgs e) => this.DoSerialReceive(e.Data);

    protected virtual void DoSerialReceive(byte b) => this.SerialReceive(b);

    protected override void SerialSend(byte b) => this._Port.SendByte(b);

    protected override long ClockTime() => DateTime.Now.Ticks / 10000000L;

    protected override long MaxTimeout() => 1;

    protected override int MaxRetryCount() => 59;

    protected override long TimeToSerialEmpty() => (long) this._Port.TimeToOutputBufferEmpty;

    protected override long InitialTimeout() => 1;

    private void TimerEventProcessor(object myObject, EventArgs myEventArgs) => this.ProcessTimeout();

    public BinaryProtocol(IPort port)
    {
      this._Timer = new Timer();
      this._Timer.Interval = 1000;
      this._Timer.Enabled = false;
            this._Timer.Start();
            this._Timer.Elapsed += this.TimerEventProcessor;

      //this._Timer.Tick += new EventHandler(this.TimerEventProcessor);
      this._Port = port;
      this._Port.Received += new PortEventHandler(this.PortReceived);
    }

    public IPort Port
    {
      get => this._Port;
      set => this._Port = value;
    }

    public void Open(PortCallback opened) => 

            this.Close(
                (PortCallback)
                (ignored => 
                this._Port.Open((PortCallback) 
                (error =>
    {
      if (error == null)
      {
        this.OutputReset();
        this._Timer.Enabled = true;
        this._IsOpen = true;
      }
      opened(error);
    }))));

    public void Close(PortCallback closed)
    {
      this._Timer.Enabled = false;
      this._IsOpen = false;
      this._Port.Close(closed);
    }

    public bool IsOpen => this._IsOpen && this._Port.IsOpen;

    public virtual void Send(byte[] data)
    {
      if (!this.IsOpen)
        throw new PortException("The protocol is not open.  Make sure to wait for the Opened event before sending.");
      this.OutputCommit(new TransportProtocolBase.Message(data.Length)
      {
        Data = data
      });
    }

    public void ResetOutput() => this.OutputReset();
  }
}
