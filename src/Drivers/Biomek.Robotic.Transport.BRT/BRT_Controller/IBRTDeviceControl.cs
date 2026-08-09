 
namespace Sagian.IntegratedSolutions2005.Modules.BRT.Controller
{
  public interface IBRTDeviceControl
  {
    bool Connect();

    void Disconnect();

    bool IsOpen { get; }

    string PortName { get; set; }

    string LastResponse { get; }

    string PassThrough(string command);

    void ClearSerialOutput();

    bool Initialize();

    void Home();

    void Abort();

    bool MotorsEnable();

    bool MotorEnable(Axis axis);

    bool MotorDisable(Axis axis);

    bool MotorsDisableNoBrake();

    bool MotorsDisable();

    PhysicalPosition AbsoluteMove(Axis axis, int motorCounts, int speed);

    PhysicalPosition AbsoluteMove(Axis axis, double cmOrDeg, int speed);

    PhysicalPosition RelativeMove(Axis axis, int deltaMotorCounts, int speed);

    PhysicalPosition RelativeMove(Axis axis, double deltaCmOrDeg, int speed);

    PhysicalPosition CoordinatedMove(
      int y,
      int z,
      int twist,
      int grip,
      int speed);

    PhysicalPosition CoordinatedMove(PhysicalPosition position, int speed);

    PhysicalPosition GripAndLift(int closeGripMC, int zMC, int speed);

    PhysicalPosition GripAndLift(double closeGripCM, double zCM, int speed);

    PhysicalPosition PutPlate(int openGrip, int speed);

    PhysicalPosition PutPlate(double openGrip, int speed);

    PhysicalPosition GetPosition();

    bool IsHomed();

    bool VerifyPlate();

    bool VerifyNoPlate();

    string GetVersion();

    MotorStatus GetMotorStatus(Axis axis);

    SingleAxisLimits GetAxisLimits(Axis axis);

    bool SetAxisLimits(Axis axis, SingleAxisLimits limits);

    bool SetAxisLimits(Axis axis, int min, int max);

    bool SetAxisLimits(Axis axis, double min, double max);
  }
}
