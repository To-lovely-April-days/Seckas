 
using System;
using System.Globalization;

namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public class BRTDeviceController : IBRTDeviceControl
  {
    private const string COMMAND_INITIALIZE = "INITIALIZE";
    public const string COMMAND_HOME = "HOME";
    private const string COMMAND_CANCEL_IMMEDIATE = "!";
    private const string COMMAND_MOTORS_DISABLE_BRAKE = "MOTORS_BRAKE";
    private const string COMMAND_MOTORS_DISABLE_NO_BRAKE = "MOTORS_NOBRAKE";
    private const string COMMAND_MOTORS_ENABLE = "MOTORS_ENABLE";
    private const string COMMAND_MOTOR_ENABLE = "MOTOR_ENABLE";
    private const string COMMAND_MOTOR_DISABLE = "MOTOR_DISABLE";
    private const string COMMAND_ABSOLUTE_MOVE = "ABSOLUTE_MOVE";
    private const string COMMAND_RELATIVE_MOVE = "RELATIVE_MOVE";
    private const string COMMAND_COORDINATED_MOVE = "CA_MOVE";
    private const string COMMAND_SET_AXIS_TORQUE_LEVEL = "SET_AXIS_TORQUE_LEVEL";
    private const string COMMAND_GRIP_PLATE = "GRIP_PLATE";
    private const string COMMAND_IS_HOMED = "IS_HOMED";
    private const string COMMAND_POSITION_QUERY = "POSITION_QUERY";
    private const string COMMAND_VERIFY_PLATE = "VERIFY_PLATE";
    private const string COMMAND_MOTOR_STATUS = "MOTOR_STATUS";
    private const string COMMAND_SET_AXIS_TRAVEL_LIMITS = "SET_AXIS_TRAVEL_LIMITS";
    private const string COMMAND_GET_AXIS_TRAVEL_LIMITS = "GET_AXIS_TRAVEL_LIMITS";
    private const string COMMAND_VERSION = "VERSION";
    private const int MS_PER_SEC = 1000;
    private const int TIMEOUT_TO_HOME_DEFAULT = 60000;
    private const int TIMEOUT_TO_CHECK_HOMED_DEFAULT = 2000;
    private const int TIMEOUT_TO_MOVE_ABS_DEFAULT = 500000;
    private const int TIMEOUT_TO_MOVE_REL_DEFAULT = 180000;
    private const int TIMEOUT_TO_GET_PLATE_DEFAULT = 60000;
    private const int TIMEOUT_TO_VERIFY_PLATE_DEFAULT = 3000;
    private const int TIMEOUT_PASSTHROUGH_DEFAULT = 180000;
    private const int GRIP_TORQUE_LEVEL_NORMAL = 4;
    public static readonly string RESPONSE_COMMAND_SUCCEEDED = "READY";
    public static readonly string RESPONSE_COMMAND_SUCCEEDED_WITH_VALUES = "READY,";
    public static readonly string RESPONSE_ABORT_SUCCEEDED = "ABORTED";
    public static readonly string RESPONSE_ERROR = "ERROR, ";
    public static readonly string RESPONSE_COM_TIMEOUT = "COM TIMEOUT";
    private readonly ComConnection comConnection = new ComConnection();
    private bool FirmwareSupportsIsHomed;

    public string LastResponse => this.comConnection.LastResponse;

    public bool IsOpen => this.comConnection.IsOpen;

    public bool Connect()
    {
      bool flag = true;
      try
      {
        this.comConnection.Connect();
        this.FirmwareSupportsIsHomed = FirmwareVersionChecker.IsVersionGreaterOrEqual(this.GetVersion(), FirmwareVersionChecker.VERSION_1_4_0);
      }
      catch (Exception ex)
      {
        this.FirmwareSupportsIsHomed = false;
        flag = false;
        this.comConnection.Disconnect();
      }
      return flag;
    }

    public void Disconnect() => this.comConnection.Disconnect();

    public string PortName
    {
      get => this.comConnection.PortName;
      set => this.comConnection.PortName = value;
    }

    public string PassThrough(string command) => this.comConnection.SendSynchronousCommand(command, 180000);

    public void ClearSerialOutput() => this.comConnection.ResetSerialOutput();

    public bool Initialize() => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand("INITIALIZE"));

    public void Home()
    {
      if (this.comConnection.SendSynchronousCommand("HOME", 60000).StartsWith("ERROR", true, (CultureInfo) null))
        throw new Exception("Home Failed");
    }

    public void Abort() => this.comConnection.SendImmediate("!");

    public bool MotorsEnable() => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand("MOTORS_ENABLE"));

    public bool MotorEnable(Axis axis) => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand(string.Format("{0} {1}", (object) "MOTOR_ENABLE", (object) (int) axis)));

    public bool MotorDisable(Axis axis) => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand(string.Format("{0} {1}", (object) "MOTOR_DISABLE", (object) (int) axis)));

    public bool MotorsDisable() => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand("MOTORS_BRAKE"));

    public bool MotorsDisableNoBrake() => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand("MOTORS_NOBRAKE"));

    public PhysicalPosition AbsoluteMove(Axis axis, int motorCounts, int speed) => this.ParsePositionInfo(this.comConnection.SendSynchronousCommand(string.Format("{0} {1} {2} {3}", (object) "ABSOLUTE_MOVE", (object) (int) axis, (object) motorCounts, (object) speed), 500000));

    public PhysicalPosition AbsoluteMove(Axis axis, double cmOrDeg, int speed) => this.AbsoluteMove(axis, BRTConvert.CM_TO_MC(axis, cmOrDeg), speed);

    public PhysicalPosition RelativeMove(
      Axis axis,
      int deltaMotorCounts,
      int speed)
    {
      return this.ParsePositionInfo(this.comConnection.SendSynchronousCommand(string.Format("{0} {1} {2} {3}", (object) "RELATIVE_MOVE", (object) (int) axis, (object) deltaMotorCounts, (object) speed), 180000));
    }

    public PhysicalPosition RelativeMove(Axis axis, double deltaCMorDeg, int speed) => this.RelativeMove(axis, BRTConvert.CM_TO_MC(axis, deltaCMorDeg), speed);

    public PhysicalPosition CoordinatedMove(
      int y,
      int z,
      int twist,
      int grip,
      int speed)
    {
      return this.ParsePositionInfo(this.comConnection.SendSynchronousCommand(string.Format("{0} {1} {2} {3} {4} {5}", (object) "CA_MOVE", (object) twist, (object) grip, (object) z, (object) y, (object) speed), 500000));
    }

    public PhysicalPosition CoordinatedMove(PhysicalPosition position, int speed) => this.CoordinatedMove(position.Y_MC, position.Z_MC, position.Twist_MC, position.Grip_MC, speed);

    public PhysicalPosition GripAndLift(int closeGripMC, int zMC, int speed)
    {
      string str = this.comConnection.SendSynchronousCommand(string.Format("{0} {1} {2} {3}", (object) "GRIP_PLATE", (object) closeGripMC, (object) zMC, (object) speed), 60000);
      if (!BRTDeviceController.DidCommandSucceed(str))
        throw new DeviceErrorException(str);
      return this.GetPosition();
    }

    public PhysicalPosition GripAndLift(double closeGripCM, double zCM, int speed) => this.GripAndLift(BRTConvert.CM_TO_MC(Axis.GRIP, closeGripCM), BRTConvert.CM_TO_MC(Axis.Z, zCM), speed);

    public PhysicalPosition PutPlate(int openGrip, int speed)
    {
      PhysicalPosition physicalPosition = this.AbsoluteMove(Axis.GRIP, openGrip, speed);
      string normal;
      if (!BRTDeviceController.DidCommandSucceed(normal = this.SetGripAxisTorqueLevelToNormal()))
        throw new Exception(normal);
      return physicalPosition;
    }

    public PhysicalPosition PutPlate(double openGripCM, int speed) => this.PutPlate(BRTConvert.CM_TO_MC(Axis.GRIP, openGripCM), speed);

    private string SetGripAxisTorqueLevelToNormal() => this.comConnection.SendSynchronousCommand(string.Format("{0} {1} {2}", (object) "SET_AXIS_TORQUE_LEVEL", (object) 1, (object) 4));

    public PhysicalPosition GetPosition()
    {
      string str = this.comConnection.SendSynchronousCommand("POSITION_QUERY");
      return !str.StartsWith(BRTDeviceController.RESPONSE_ERROR) ? this.ParsePositionInfo(str) : throw new DeviceErrorException(str);
    }

    public bool IsHomed()
    {
      bool flag = true;
      string command = "IS_HOMED";
      if (!this.FirmwareSupportsIsHomed && this.MotorsEnable())
        command = string.Format("{0} {1} {2} {3}", (object) "RELATIVE_MOVE", (object) 1, (object) 0, (object) 100);
      string message = this.comConnection.SendSynchronousCommand(command, 2000);
      if (message.StartsWith(BRTDeviceController.RESPONSE_ERROR))
      {
        if (!message.EndsWith("DEVICE NOT HOMED"))
          throw new DeviceException(message);
        flag = false;
      }
      return flag;
    }

    public bool VerifyPlate()
    {
      bool flag = true;
      string message = this.comConnection.SendSynchronousCommand("VERIFY_PLATE 1", 3000);
      if (message.StartsWith(BRTDeviceController.RESPONSE_ERROR))
      {
        if (!message.EndsWith("PLATE NOT FOUND AT SENSOR"))
          throw new DeviceErrorException(message);
        flag = false;
      }
      return flag;
    }

    public bool VerifyNoPlate()
    {
      bool flag = true;
      string message = this.comConnection.SendSynchronousCommand("VERIFY_PLATE 0", 3000);
      if (message.StartsWith(BRTDeviceController.RESPONSE_ERROR))
      {
        if (!message.EndsWith("PLATE FOUND AT SENSOR"))
          throw new DeviceErrorException(message);
        flag = false;
      }
      return flag;
    }

    public string GetVersion()
    {
      string str = this.comConnection.SendSynchronousCommand("VERSION");
      return str.Length >= 7 ? str.Substring(7) : throw new DeviceException("No Version Information.");
    }

    public MotorStatus GetMotorStatus(Axis axis)
    {
      MotorStatus motorStatus = MotorStatus.ENABLED;
      string str = this.comConnection.SendSynchronousCommand("MOTOR_STATUS " + (object) (int) axis).Remove(0, 7);
      if (str == "ENABLED")
        motorStatus = MotorStatus.ENABLED;
      else if (str == "LOCKED")
        motorStatus = MotorStatus.LOCKED;
      else if (str == "FREE")
        motorStatus = MotorStatus.FREE;
      return motorStatus;
    }

    public SingleAxisLimits GetAxisLimits(Axis axis)
    {
      SingleAxisLimits limitInfo = BRTDeviceController.ParseLimitInfo(this.comConnection.SendSynchronousCommand("GET_AXIS_TRAVEL_LIMITS " + (object) (int) axis));
      limitInfo.Axis = axis;
      return limitInfo;
    }

    public bool SetAxisLimits(Axis axis, SingleAxisLimits limits) => this.SetAxisLimits(axis, limits.Min_MC, limits.Max_MC);

    public bool SetAxisLimits(Axis axis, int min, int max) => BRTDeviceController.DidCommandSucceed(this.comConnection.SendSynchronousCommand("SET_AXIS_TRAVEL_LIMITS " + (object) (int) axis + " " + (object) max + " " + (object) min));

    public bool SetAxisLimits(Axis axis, double minCM, double maxCM) => this.SetAxisLimits(axis, BRTConvert.CM_TO_MC(axis, minCM), BRTConvert.CM_TO_MC(axis, maxCM));

    private static bool DidCommandSucceed(string response) => !response.StartsWith(BRTDeviceController.RESPONSE_ERROR) && response.StartsWith(BRTDeviceController.RESPONSE_COMMAND_SUCCEEDED);

    private PhysicalPosition ParsePositionInfo(string response)
    {
      PhysicalPosition positionInfo = new PhysicalPosition();
      string[] strArray = response.Split(new char[1]{ ' ' }, StringSplitOptions.RemoveEmptyEntries);
      if (strArray.Length == 5)
      {
        if (strArray[0] == BRTDeviceController.RESPONSE_COMMAND_SUCCEEDED_WITH_VALUES)
        {
          try
          {
            positionInfo.Twist_MC = int.Parse(strArray[1]);
            positionInfo.Grip_MC = int.Parse(strArray[2]);
            positionInfo.Z_MC = int.Parse(strArray[3]);
            positionInfo.Y_MC = int.Parse(strArray[4]);
          }
          catch (FormatException ex)
          {
            throw new DeviceErrorException("Device Error. Unexpected response: " + response + "\n" + ex.Message);
          }
          return positionInfo;
        }
      }
      if (strArray.Length > 0 && strArray[0].StartsWith(BRTDeviceController.RESPONSE_ABORT_SUCCEEDED))
        return this.GetPosition();
      if (strArray.Length > 0 && strArray[0].StartsWith(BRTDeviceController.RESPONSE_ERROR) && response.Contains("INVALID ARGUMENT"))
        throw new DeviceErrorException("Device Error. Tried to move outside of device limits.");
      throw new DeviceErrorException("Device Error. Unexpected response: " + response);
    }

    private static SingleAxisLimits ParseLimitInfo(string response)
    {
      SingleAxisLimits limitInfo = new SingleAxisLimits();
      string[] strArray = response.Split(new char[1]{ ' ' }, StringSplitOptions.RemoveEmptyEntries);
      if (strArray.Length == 3)
      {
        if (strArray[0] == BRTDeviceController.RESPONSE_COMMAND_SUCCEEDED_WITH_VALUES)
        {
          try
          {
            limitInfo.Max_MC = int.Parse(strArray[1]);
            limitInfo.Min_MC = int.Parse(strArray[2]);
          }
          catch (FormatException ex)
          {
            throw new DeviceErrorException("Device Error. Unexpected response: " + response + "\n" + ex.Message);
          }
          return limitInfo;
        }
      }
      throw new DeviceErrorException("Device Error. Unexpected response: " + response);
    }
  }
}
