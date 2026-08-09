 
using Sagian.SILAS2005;
using Sagian.Stable.Communications;
using System;

namespace Biomek.Robotic.Transport.BRT
{
  public class DeviceController
  {
    private IProtocol _Protocol;
    private SerialPort _Port = new SerialPort();
    private Waiter _Waiter = new Waiter();
    private bool _DeviceConnected;
    private bool _DeviceDisconnected;

    public static string ModeString(int baud, int dataBits, int stopBits, char parity) => string.Format("{0},{1},{2},{3}", (object) baud, (object) parity, (object) dataBits, (object) stopBits);

    protected IProtocol Protocol
    {
      get => this._Protocol;
      set => this._Protocol = value;
    }

    protected SerialPort Port
    {
      get => this._Port;
      set => this._Port = value;
    }

    public string PortName
    {
      get => this._Port.PortName;
      set => this._Port.PortName = value;
    }

    public string PortMode
    {
      get => this._Port.Mode;
      set => this._Port.Mode = value;
    }

    public bool IsOpen => this._Protocol.IsOpen;

    protected Waiter Waiter => this._Waiter;

    public DeviceController()
      : this("", "")
    {
    }

    public DeviceController(string portName, string portMode)
    {
      this.PortName = portName;
      this.PortMode = portMode;
    }

    public event DeviceController.DeviceResponseHandler OnDeviceResponse;

    protected virtual void DoDeviceResponse(object sender, EventArgs args)
    {
      if (this.OnDeviceResponse == null)
        return;
      this.OnDeviceResponse(args);
    }

    public void Connect()
    {
      if (this.IsOpen)
        return;
      this._DeviceConnected = false;
      this.OpenPort(new PortCallback(this.OnOpen));
      this.Waiter.Wait(5000, ref this._DeviceConnected);
    }

    private void OpenPort(PortCallback opened)
    {
      if (this.PortName == "")
        throw new Exception("Port name not defined");
      if (this.PortMode == "")
        throw new Exception("Port mode not defined");
      this._Protocol.Open(opened);
    }

    private void OnOpen(string error)
    {
      if (error == null)
      {
        this._DeviceConnected = true;
        this.Waiter.SuccessfulEndWait();
      }
      else
        this.Waiter.FailWait(new Exception("Failed to Open COM Port"));
    }

    public void Disconnect()
    {
      if (!this.IsOpen)
        return;
      this._DeviceDisconnected = false;
      this.ClosePort(new PortCallback(this.OnClosed));
      this.Waiter.Wait(5000, ref this._DeviceDisconnected);
    }

    private void ClosePort(PortCallback closed) => this._Protocol.Close(closed);

    private void OnClosed(string error)
    {
      if (error == null)
      {
        this._DeviceDisconnected = true;
        this.Waiter.SuccessfulEndWait();
      }
      else
        this.Waiter.FailWait(new Exception("Failed to Close COM Port"));
    }

    public delegate void DeviceResponseHandler(EventArgs args);
  }
}
