
using Sagian.TestingFramework;
using System;
using System.Timers;

namespace Sagian.Communications
{
    [Owner("Chris Payne")]
    public class BinaryProtocol : TransportProtocolBase
    {
        private const int TIMER_INTERVAL = 1000;
        protected Timer _Timer;
        protected IPort _Port;
        protected bool _IsOpen;

        private void PortReceived(object sender, PortEventArgs e) => this.DoSerialReceive(e.Data);

        private void PortOpened(object sender, EventArgs e)
        {
            this.OutputReset();
            this._Timer.Enabled = true;
            this._IsOpen = true;
            this.DoOpened();
        }

        private void PortClosed(object sender, EventArgs e)
        {
            this._Timer.Enabled = false;
            this._IsOpen = false;
            this.DoClosed();
        }

        protected virtual void DoSerialReceive(byte b) => this.SerialReceive(b);

        protected override void SerialSend(byte b) => this._Port.SendByte(b);

        protected override long ClockTime() => DateTime.Now.Ticks / 10000000L;

        protected override long MaxTimeout() => 1;

        protected override int MaxRetryCount() => 59;

        protected override long TimeToSerialEmpty() => (long)this._Port.TimeToOutputBufferEmpty;

        protected override long InitialTimeout() => 1;

        private void TimerEventProcessor(object myObject, EventArgs myEventArgs) => this.ProcessTimeout();

        public BinaryProtocol(IPort port)
        {
            this._Timer = new Timer();
            this._Timer.Interval = 1000;
            this._Timer.Enabled = false;
            this._Timer.Elapsed += this.TimerEventProcessor;
            this._Timer.Start();

            //this._Timer.Tick += new EventHandler(this.TimerEventProcessor);
            this._Port = port;
            this._Port.Received += new PortEventHandler(this.PortReceived);
            this._Port.Opened += new EventHandler(this.PortOpened);
            this._Port.Closed += new EventHandler(this.PortClosed);
        }

        public IPort Port
        {
            get => this._Port;
            set => this._Port = value;
        }

        public void Open()
        {
            if (this.IsOpen)
                this.Close();
            this._Port.Open();
        }

        public void Close()
        {
            this._Timer.Enabled = false;
            this._IsOpen = false;
            this._Port.Close();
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

        public event EventHandler Opened;

        protected virtual void OnOpened()
        {
            if (this.Opened == null)
                return;
            this.Opened((object)this, EventArgs.Empty);
        }

        protected internal void DoOpened() => this.OnOpened();

        public event EventHandler Closed;

        protected virtual void OnClosed()
        {
            if (this.Closed == null)
                return;
            this.Closed((object)this, EventArgs.Empty);
        }

        protected internal void DoClosed() => this.OnClosed();
    }
}
