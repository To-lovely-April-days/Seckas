
using Biomek.Robotic.Transport.BRT;
using Sagian.SILAS2005;
using Sagian.Stable.Communications;
using System;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  internal class ComConnection : DeviceController
  {
    private const int DEFAULT_TIMEOUT = 2000;
    private string _Response = "";
    private string _LastCommand = "";
    private string _LastResponse = "";
    private static readonly string PORT_MODE = DeviceController.ModeString(38400, 8, 1, 'n');

    public string LastResponse => this._LastResponse;

    private ASCIISagianProtocol Protocol
    {
      get => (ASCIISagianProtocol) base.Protocol;
      set => this.Protocol = (ASCIISagianProtocol)(IProtocol) value;
    }

    public ComConnection()
      : this("")
    {
    }

    public ComConnection(string portName)
      : base(portName, ComConnection.PORT_MODE)
    {
      this.Protocol = new ASCIISagianProtocol((IPort) this.Port);
      this.Protocol.ASCIIPacketReceived += new ASCIIPacketEventHandler(this.Protocol_ASCIIPacketReceived);
      this.Protocol.PacketTimedOut += new PacketEventHandler(this.Protocol_PacketTimedOut);
    }

    public void ResetSerialOutput() => this.Protocol.ResetOutput();

    private void CheckPortOpen()
    {
      if (!this.IsOpen)
        throw new DeviceException(string.Format("Com Port: \"{0}\" is not open.", (object) this.Port.PortName));
    }

    public string SendSynchronousCommand(string command, int timeOut)
    {
      string str = "";
      this.CheckPortOpen();
      if (command != "")
      {
        this.ClearSynchronousResponse();
        str = this.SendAndWaitForResponse(command, timeOut);
      }
      return str;
    }

    public string SendSynchronousCommand(string command) => this.SendSynchronousCommand(command, 2000);

    public string SendSynchronousCommandImmediate(string command, int timeOut)
    {
      string str = "";
      this.CheckPortOpen();
      if (command != "")
      {
        this.ClearSynchronousResponse();
        if (this.Waiter.Waiting)
          this.Waiter.SuccessfulEndWait();
        str = !(this._LastCommand == "HOME") ? this.SendAndWaitForResponse(command, timeOut) : this.AbortHomeCommand(command, timeOut);
      }
      return str;
    }

    public string SendSynchronousCommandImmediate(string command) => this.SendSynchronousCommandImmediate(command, 2000);

    private string SendAndWaitForResponse(string command, int timeOut)
    {
      if (this.Waiter.Waiting)
        throw new DeviceException("Device Controller is busy executing last command: \"" + this._LastCommand + "\"");
      this._LastCommand = command;
      this.Protocol.Send(command);
      this.WaitForResponse(timeOut);
      return this._Response;
    }

    public void SendImmediate(string command)
    {
      if (this.Waiter.Waiting)
        this.Waiter.FailWait((Exception) new DeviceInterruptedException("Command Aborted"));
      this.Protocol.Send(command);
    }

    private void WaitForResponse(int timeOut)
    {
      try
      {
        bool endWaitWhenTrue = false;
        this.Waiter.Wait(timeOut, ref endWaitWhenTrue);
      }
      catch (WaitTimeoutException ex)
      {
        string message = string.Format("BRT Device command: \"{0}\" timed out", (object) this._LastCommand);
        this.ResetSerialOutput();
        throw new DeviceTimedOutException(message, (Exception) ex);
      }
      catch (DeviceInterruptedException ex)
      {
      }
    }

    private string AbortHomeCommand(string command, int timeOut)
    {
      this.Protocol.Send(command);
      this.WaitForResponse(timeOut);
      if (this._Response.StartsWith(BRTDeviceController.RESPONSE_ERROR))
        this.WaitForResponse(timeOut);
      return this._Response;
    }

    private void ClearSynchronousResponse() => this._Response = "";

    private void Protocol_ASCIIPacketReceived(object sender, ASCIIPacketEventArgs e)
    {
      this._Response = e.Data;
      this.Waiter.SuccessfulEndWait();
      this._LastResponse = this._Response;
    }

    private void Protocol_PacketTimedOut(object sender, PacketEventArgs e) => this.Waiter.FailWait((Exception) new DeviceComTimedOutException("BRT Device Communications timed out: " + this._LastCommand));
  }
}
