

//using Sagian.Communications;
using Sagian.SILAS2005;
using Sagian.Stable.Communications;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
//using ASCIIProtocol = Sagian.Stable.Communications.ASCIIProtocol;
//using IPort = Sagian.Stable.Communications.IPort;
//using SerialPort = Sagian.Stable.Communications.SerialPort;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class ServoShuttleDeviceController
  {
    private const double CMS_PER_MC = 0.0023142791020597082;
    private const double MCS_PER_CM = 432.1;
    private const int DEFAULT_TIMEOUT = 1000;
    private const string COMMAND_ABORT = "CANCEL";
    private const string COMMAND_MOVE_SHUTTLE = "MOVE_SHUTTLE {0} {1} {2} {3} {4}";
    private const string COMMAND_VERSION = "VERSION";
    private const string COMMAND_GET_POSITION_COUNT = "GET_POS_COUNT";
    private const string COMMAND_SET_POSITION_COUNT = "SET_POS_COUNT {0}";
    private const string COMMAND_GET_POSITION = "GET_POSITION {0}";
    private const string COMMAND_SET_POSITION = "SET_POSITION {0} {1}";
    private const string COMMAND_HOME = "HOME";
    private const string COMMAND_IS_HOMED = "IS_HOMED";
    private const string COMMAND_INITIALIZE = "INITIALIZE";
    private const string COMMAND_POSITION_QUERY = "POSITION_QUERY";
    private const string COMMAND_ABSOLUTE_MOVE = "ABS_MOVE {0} {1}";
    private const string COMMAND_SET_BCR_INSTALLED = "SET_BCR_INSTALL {0}";
    private const string COMMAND_GET_BCR_INSTALLED = "GET_BCR_INSTALL";
    private const string COMMAND_GET_MAX_SPEED = "GET_MAX_SPEED";
    private const string COMMAND_SET_MAX_SPEED = "SET_MAX_SPEED {0}";
    private const string COMMAND_GET_LIMITS = "GET_LIMITS";
    private const string COMMAND_SET_LIMITS = "SET_LIMITS {0} {1}";
    private const string COMMAND_TURN_BARCODE_ON = "MICROSCAN <H>";
    private const string COMMAND_TURN_BARCODE_OFF = "MICROSCAN <I>";
    private const string COMMAND_READ_BARCODE = "NEW_RB";
    private const string COMMAND_GET_CACHED_BARCODE = "RCACHEDBC";
    private const string COMMAND_MOTORS_DISABLE = "MOTORS_DISABLE";
    private const string COMMAND_MOTORS_ENABLE = "MOTORS_ENABLE";
    public const int BCR_POSITION = 100;
    private Stable.Communications.ASCIIProtocol protocol;
    private SerialPort port;
    private Waiter waiter = new Waiter();
    private string response;
    private bool responseReceived;
    private bool openReceived;
    private bool closeReceived;
    private readonly Regex versionRegEx = new Regex("READY,(?<firmwareversion>.*)", RegexOptions.IgnoreCase);

    public void Open(string portName)
    {
      this.port = new SerialPort(portName, "38400, n, 8, 1");
      this.protocol = new ASCIIProtocol((IPort) this.port);
      this.protocol.ASCIIPacketReceived += new ASCIIPacketEventHandler(this.protocol_ASCIIPacketReceived);
      this.protocol.PacketTimedOut += new PacketEventHandler(this.protocol_PacketTimedOut);
      this.openReceived = false;
      this.protocol.Open(new PortCallback(this.OpenComplete));
      this.waiter.Wait(10000, ref this.openReceived);
    }

    private void OpenComplete(string error)
    {
      if (error == null)
      {
        this.openReceived = true;
        this.waiter.SuccessfulEndWait();
      }
      else
        this.waiter.FailWait(new Exception(error));
    }

    public void Close()
    {
      this.closeReceived = false;
      this.protocol.Close(new PortCallback(this.CloseComplete));
      this.waiter.Wait(1000, ref this.closeReceived);
    }

    private void CloseComplete(string error)
    {
      if (error == null)
      {
        this.closeReceived = true;
        this.waiter.SuccessfulEndWait();
      }
      else
        this.waiter.FailWait(new Exception(error));
    }

    private void SendStringAndWait(string command) => this.SendStringAndWait(command, 1000);

    private void SendStringAndWait(string command, int timeout)
    {
      this.response = "";
      this.responseReceived = false;
      this.protocol.Send(command);
      this.waiter.Wait(timeout, ref this.responseReceived);
      if (this.response.StartsWith("ERROR,"))
        throw new Exception(this.response.Substring(this.response.IndexOf(",") + 2));
      if (!this.response.StartsWith("READY"))
        throw new Exception("Unable to communicate with device at the configured COM port.");
    }

    private void protocol_PacketTimedOut(object sender, PacketEventArgs e) => this.waiter.FailWait(new Exception("Communication Timed Out"));

    private void protocol_ASCIIPacketReceived(object sender, ASCIIPacketEventArgs e)
    {
      this.response = e.Data;
      if (!this.waiter.Waiting)
        return;
      this.responseReceived = true;
      this.waiter.SuccessfulEndWait();
    }

    public void Abort()
    {
      if (this.waiter.Waiting)
        this.waiter.FailWait((Exception) new ServoShuttleDeviceController.CommandInterruptedException("Command Aborted!"));
      if (!this.protocol.IsOpen)
        this.Open(this.port.PortName);
      this.protocol.Send("CANCEL");
      this.protocol.ResetOutput();
      this.protocol.Close((PortCallback) null);
      this.protocol = new ASCIIProtocol((IPort) this.port);
    }

    public string MoveShuttle(
      int positionIndex,
      int velocityPercent,
      int accelerationPercent,
      bool readBarcode,
      int readBarcodeRetries)
    {
      string str = "";
      this.SendStringAndWait(string.Format("MOVE_SHUTTLE {0} {1} {2} {3} {4}", (object) positionIndex, (object) velocityPercent, (object) accelerationPercent, (object) (readBarcode ? 1 : 0), (object) readBarcodeRetries), 120000);
      if (this.response.StartsWith("READY, "))
        str = this.response.Substring(this.response.IndexOf(",") + 2);
      return str;
    }

    public string GetVersion()
    {
      this.SendStringAndWait("VERSION");
      Match match = this.versionRegEx.Match(this.response);
      if (match.Success && match.Groups["firmwareversion"] != null)
        return match.Groups["firmwareversion"].Value.Trim();
      throw new ApplicationException("Error: Unexpected firmware version response.");
    }

    public int GetPositionCount()
    {
      int result = 0;
      this.SendStringAndWait("GET_POS_COUNT");
      if (this.response.StartsWith("READY, Position Count:"))
        int.TryParse(this.response.Substring(this.response.IndexOf(":") + 2), out result);
      return result;
    }

    public void SetPositionCount(int count) => this.SendStringAndWait(string.Format("SET_POS_COUNT {0}", (object) count));

    public double GetPosition(int positionIndex)
    {
      double position = 0.0;
      this.SendStringAndWait(string.Format("GET_POSITION {0}", (object) positionIndex));
      if (this.response.StartsWith("READY, "))
      {
        int result;
        int.TryParse(this.response.Substring(this.response.IndexOf(",") + 2), out result);
        position = (double) result * 0.0023142791020597082;
      }
      return position;
    }

    public void SetPosition(int positionIndex, double value) => this.SendStringAndWait(string.Format("SET_POSITION {0} {1}", (object) positionIndex, (object) (value * 432.1)));

    public void Home() => this.SendStringAndWait("HOME", 60000);

    public bool IsHomed()
    {
      int result = 0;
      this.SendStringAndWait("IS_HOMED");
      if (this.response.StartsWith("READY, "))
        int.TryParse(this.response.Substring(this.response.IndexOf(",") + 1), out result);
      return result == 1;
    }

    public void Initialize() => this.SendStringAndWait("INITIALIZE", 10000);

    public double PositionQuery()
    {
      double num = 0.0;
      this.SendStringAndWait("POSITION_QUERY");
      if (this.response.StartsWith("READY, "))
      {
        int result;
        int.TryParse(this.response.Substring(this.response.IndexOf(",") + 2), out result);
        num = (double) result * 0.0023142791020597082;
      }
      return num;
    }

    public void AbsoluteMove(double position, int speed) => this.SendStringAndWait(string.Format("ABS_MOVE {0} {1}", (object) (int) (position * 432.1), (object) speed), 120000);

    public void SetBCRInstalled(bool isInstalled) => this.SendStringAndWait(string.Format("SET_BCR_INSTALL {0}", (object) (isInstalled ? 1 : 0)));

    public bool GetBCRInstalled()
    {
      int result = 0;
      this.SendStringAndWait("GET_BCR_INSTALL");
      if (this.response.StartsWith("READY, ") && !int.TryParse(this.response.Substring(this.response.IndexOf(",") + 2), out result))
        throw new Exception("Unexpected response to GET_BCR_INSTALL: " + this.response);
      return result == 1;
    }

    public double GetMaxSpeed()
    {
      double maxSpeed = 0.0;
      this.SendStringAndWait("GET_MAX_SPEED");
      int result;
      if (this.response.StartsWith("READY, ") && int.TryParse(this.response.Substring(this.response.IndexOf(",") + 2), out result))
        maxSpeed = (double) result * 0.0023142791020597082;
      return maxSpeed;
    }

    public void SetMaxSpeed(double maxSpeed) => this.SendStringAndWait(string.Format("SET_MAX_SPEED {0}", (object) (maxSpeed * 432.1)));

    public void GetLimits(out double min, out double max)
    {
      min = 0.0;
      max = 0.0;
      this.SendStringAndWait("GET_LIMITS");
      if (!this.response.StartsWith("READY, "))
        return;
      string[] strArray = this.response.Split(new char[1]
      {
        ' '
      }, 5, StringSplitOptions.RemoveEmptyEntries);
      if (strArray.Length < 5)
        return;
      int result;
      if (int.TryParse(strArray[2], out result))
        min = (double) result * 0.0023142791020597082;
      if (!int.TryParse(strArray[4], out result))
        return;
      max = (double) result * 0.0023142791020597082;
    }

    public void SetLimits(double min, double max) => this.SendStringAndWait(string.Format("SET_LIMITS {0} {1}", (object) min, (object) max));

    public void TurnBarcodeOn() => this.SendStringAndWait("MICROSCAN <H>");

    public void TurnBarcodeOff() => this.SendStringAndWait("MICROSCAN <I>");

    public string ReadBarcode()
    {
      string str = "";
      this.SendStringAndWait("NEW_RB", 60000);
      if (this.response.StartsWith("READY, "))
        str = this.response.Substring(this.response.IndexOf(",") + 2);
      return str;
    }

    public string GetCachedBarcode()
    {
      string cachedBarcode = "";
      this.SendStringAndWait("RCACHEDBC");
      if (this.response.StartsWith("READY, "))
        cachedBarcode = this.response.Substring(this.response.IndexOf(",") + 2);
      return cachedBarcode;
    }

    public void MotorsDisable() => this.SendStringAndWait("MOTORS_DISABLE");

    public void MotorsEnable() => this.SendStringAndWait("MOTORS_ENABLE");

    public List<double> GetPositions()
    {
      List<double> positions = new List<double>();
      for (int positionIndex = 0; positionIndex < this.GetPositionCount(); ++positionIndex)
        positions.Add(this.GetPosition(positionIndex));
      return positions;
    }

    public void SetPositions(List<double> positions)
    {
      this.SetPositionCount(positions.Count);
      for (int index = 0; index < positions.Count; ++index)
        this.SetPosition(index, positions[index]);
    }

    public double GetLength()
    {
      double max;
      this.GetLimits(out double _, out max);
      return Math.Round(max, 2);
    }

    public void SetBCRPosition(double position) => this.SetPosition(100, position);

    public double GetBCRPosition() => this.GetPosition(100);

    public class CommandInterruptedException : Exception
    {
      public CommandInterruptedException(string error)
        : base(error)
      {
      }
    }
  }
}
