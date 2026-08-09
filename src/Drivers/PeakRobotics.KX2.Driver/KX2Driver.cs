using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Base.Common;
using CsvHelper;
using KX2RobotControlNamespace;
using PeakRobotics.KX2.Driver.ViewModels;

namespace PeakRobotics.KX2.Driver
{
    public class KX2Driver : RobotBase
    {
        private KX2RobotControl Robot;

        private TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60.0);

        private TimeSpan PnematicGripperCloseOpenTime = TimeSpan.FromSeconds(1.0);

        private bool? GripperState;

        private bool InFreeMode;

        private bool CheckForPlate = true;

        private bool RobotIsOnRail;

        private Action<string> TraceLog;

        public KX2AdvancedSettings AdvancedSettings = new KX2AdvancedSettings();

        private string CANDevice = string.Empty;

        public List<KX2OperationalData> OperationalData;

        private ProgramManager ProgramManagerPrivate;

        private LabwareManager LabwareManager;

        public static List<string> AllAxes = new List<string> { "Z", "Shoulder", "Elbow", "Wrist", "Rail", "Tool X", "Tool Y", "Tool Z", "Tool Theta" };

        private bool PnematicGripperPrivate;

        private bool StepForward;

        private JointLocation ExpectedLocation;

        public string CurrentSequenceName;

        private object _saveLock = new object();

        public override bool StopIsRequested
        {
            get
            {
                return base.StopIsRequested;
            }
            set
            {
                base.StopIsRequested = value;
            }
        }

        public override bool PauseHasBeenRequested
        {
            get
            {
                return base.PauseHasBeenRequested;
            }
            set
            {
                base.PauseHasBeenRequested = value;
            }
        }

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public TeachPendantViewModel ViewModel { get; set; }

        public bool PnematicGripper
        {
            get
            {
                return PnematicGripperPrivate;
            }
            set
            {
                if (PnematicGripperPrivate != value)
                {
                    PnematicGripperPrivate = value;
                    Log("KX2 Pneumatic Gripper set to " + value);
                }
            }
        }

        private KX2Instrument Parent { get; set; }

        public KX2Driver(Action<string> traceLog, KX2Instrument parent)
        {
            TraceLog = traceLog;
            Parent = parent;
            base.PlateTransferStyle = PlateTransferStyle.GetPlateThenPutPlate;
            base.Stacks = new Stacks();
            base.Hotels = new Hotels();
            base.Axes = new ObservableCollection<string>(AllAxes);
            base.Commands = new ObservableCollection<RobotCommand>(GetCommands());
            base.TeachPendantPages.Add(new ConfigureStacksViewModel(this));
            base.TeachPendantPages.Add(new ConfigureHotelsViewModel(this));
            base.TeachPendantPages.Add(new LocationEditorViewModel(this));
            base.TeachPendantPages.Add(new KX2MotionProfileTabViewModel(this));
            base.TeachPendantPages.Add(new AdvancedTabPageViewModel(this));
            base.AllowCartesian = false;
            base.HasBeenInitialized = false;
            LabwareManager = BootStrapper.GetInstance<LabwareManager>();
        }

        public List<string> GetAvailableCANDevices()
        {
            KX2RobotControl kX2RobotControl = new KX2RobotControl();
            byte[] DeviceCode = new byte[0];
            string[] DeviceDescription = new string[0];
            short availableCANDevices = kX2RobotControl.GetAvailableCANDevices(ref DeviceCode, ref DeviceDescription);
            if (availableCANDevices != 0)
            {
                throw new InvalidOperationException($"Error reading available CAN devices: {availableCANDevices} - {kX2RobotControl.GetErrorCode(availableCANDevices)}");
            }
            return DeviceDescription.ToList();
        }

        public void ConnectUsingSerialNumber(string specifiedSerialNumber)
        {
            int num = int.Parse(specifiedSerialNumber);
            string ReturnedData = "VALUE";
            bool flag = false;
            if (CANDevice == string.Empty)
            {
                List<string> availableCANDevices = GetAvailableCANDevices();
                if (!Robot.IsInitialized() && availableCANDevices.Count == 0)
                {
                    throw new InvalidOperationException("No KX2 Robots are connected to the host computer.");
                }
                foreach (string item in availableCANDevices)
                {
                    Robot.SetCANDevice(item);
                    if (!Robot.IsInitialized())
                    {
                        short num2 = Robot.Initialize(HomeGripper: false);
                        if (num2 != 0)
                        {
                            throw new InvalidOperationException("Could not initialize KX2 Robot: Error code " + num2 + " - " + Robot.GetErrorCode(num2));
                        }
                    }
                    short num3 = Robot.MotorSendCommand(Robot.GetShoulderAxisNumber(), "UI", 24, string.Empty, ValFloat: false, ref ReturnedData);
                    if (num3 != 0)
                    {
                        throw new InvalidOperationException($"Error validating serial number: {num3} - {Robot.GetErrorCode(num3)}");
                    }
                    if (int.Parse(ReturnedData) == num)
                    {
                        CANDevice = item;
                        flag = true;
                        break;
                    }
                    Robot.ShutDown();
                }
            }
            else
            {
                Robot.SetCANDevice(CANDevice);
                short num4 = Robot.Initialize(HomeGripper: false);
                if (num4 != 0)
                {
                    throw new InvalidOperationException("Could not initialize KX2 Robot: Error code " + num4 + " - " + Robot.GetErrorCode(num4));
                }
                flag = true;
            }
            if (!flag)
            {
                throw new InvalidOperationException("Could not establish connection with KX2 robot with serial number " + specifiedSerialNumber + ". Please check that the robot is powered on and connected.");
            }
            Robot.SetRobotSerialNumber(num.ToString());
        }

        public void ClearCANDevice()
        {
            CANDevice = string.Empty;
        }

        public override void Initialize()
        {
            try
            {
                StopIsRequested = false;
                if (Robot == null)
                {
                    Robot = new KX2RobotControl();
                }
                ConnectUsingSerialNumber(Parent.RobotSerialNumber);
                while (base.Locations.Count < 99)
                {
                    base.Locations.Add(new JointLocation((base.Locations.Count + 1).ToString(), base.Locations.Count + 2, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0));
                }
                AdvancedSettings.PropertyChanged += AdvancedSettings_PropertyChanged;
                base.Initialize();
                base.HasBeenInitialized = true;
                InFreeMode = false;
                Robot.SetSaveMoveDataOnShutDown(Enable: false);
                if (DateTime.Now > AdvancedSettings.LastSettingsSaveTime + new TimeSpan(14, 0, 0, 0, 0))
                {
                    Robot.SaveMoveDataToDrives();
                    AdvancedSettings.LastSettingsSaveTime = DateTime.Now;
                    Log(base.Name + " saved motor drive settings to the registry.");
                }
                EnsureCollaborativeSettings();
                RobotIsOnRail = Robot.IsRobotOnRail();
                bool Status = false;
                Robot.MotorGetHomedStatus(Robot.GetServoGripperAxisNumber(), ref Status);
                if (!Status)
                {
                    MessageBox.Show("Gripper needs to be homed. Please remove tray from grips if present, then press OK", "", MessageBoxButton.OK);
                    Home();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error initializing KX2 Robot: " + ex.Message);
            }
        }

        private void AdvancedSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "UseWarningAlarm" && Robot != null)
            {
                Robot.SetWarningBeforeMove(AdvancedSettings.UseWarningAlarm);
            }
        }

        public void EnsureCollaborativeSettings()
        {
            string ReturnedData = string.Empty;
            short num = Robot.MotorSendCommand(Robot.GetShoulderAxisNumber(), "PL", 1, "3.5", ValFloat: true, ref ReturnedData);
            if (num != 0)
            {
                throw new InvalidOperationException($"Error setting peak amplitude for collaboration: {num} - {Robot.GetErrorCode(num)}");
            }
            short num2 = Robot.MotorSendCommand(Robot.GetShoulderAxisNumber(), "CL", 1, "3", ValFloat: true, ref ReturnedData);
            if (num2 != 0)
            {
                throw new InvalidOperationException($"Error setting continuous amplitude for collaboration: {num2} - {Robot.GetErrorCode(num2)}");
            }
        }

        public bool IsRobotControlInitialized()
        {
            if (Robot != null)
            {
                return Robot.IsInitialized();
            }
            return false;
        }

        private void VerifyGripperState(GripMode gripMode)
        {
            try
            {
                if (GripperState.HasValue)
                {
                    if (!GripperState.Value)
                    {
                        CloseGripper(gripMode, checkForPlate: false);
                    }
                    if (GripperState.Value)
                    {
                        OpenGripper(gripMode);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error verifying gripper state: " + ex.Message);
            }
        }

        public bool IsPlateInGripper(GripMode gripMode)
        {
            try
            {
                if (Robot == null)
                {
                    throw new InvalidOperationException("KX2 Robot Arm has not been initialized.");
                }
                if (!Robot.IsInitialized())
                {
                    Initialize();
                    VerifyGripperState(gripMode);
                }
                byte MaxForcePercent = byte.MaxValue;
                short num = Robot.ServoGripperQueryGrippingForce(ref MaxForcePercent);
                if (num != 0)
                {
                    throw new Exception($"Gripper force check returned unexpected value: {num}");
                }
                return MaxForcePercent > 19;
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking for the presence of a plate in the gripper: " + ex.Message);
            }
        }

        public void IgnorePlateSensor(bool ignore)
        {
            if (ignore)
            {
                CheckForPlate = false;
            }
            else
            {
                CheckForPlate = true;
            }
        }

        public override void Home(params Location[] homeLocation)
        {
            try
            {
                short num = Robot.HomeMotor(Robot.GetServoGripperAxisNumber());
                if (num != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot Gripper motor " + num + " - " + Robot.GetErrorCode(num));
                }
                InFreeMode = false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error homing KX2 gripper: " + ex.Message);
            }
        }

        public void HomeGripper()
        {
            try
            {
                short num = Robot.HomeMotor(Robot.GetServoGripperAxisNumber());
                if (num != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot Gripper motor " + num + " - " + Robot.GetErrorCode(num));
                }
                InFreeMode = false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error homing KX2 gripper: " + ex.Message);
            }
        }

        public void HomeAllAxes()
        {
            try
            {
                short num = Robot.HomeMotor(Robot.GetShoulderAxisNumber());
                Thread.Sleep(1000);
                Log("Shoulder Homed");
                short num2 = Robot.HomeMotor(Robot.GetZAxisNumber());
                Thread.Sleep(1000);
                Log("Z Axis Homed");
                short num3 = Robot.HomeMotor(Robot.GetElbowAxisNumber());
                Thread.Sleep(1000);
                Log("Elbow Homed");
                short num4 = Robot.HomeMotor(Robot.GetWristAxisNumber());
                Thread.Sleep(1000);
                Log("Wrist Homed");
                short num5 = Robot.HomeMotor(Robot.GetServoGripperAxisNumber());
                Thread.Sleep(1000);
                Log("Servo Gripper Homed");
                if (num != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot on Shoulder Joint. Error code " + num + " - " + Robot.GetErrorCode(num));
                }
                if (num2 != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot on Z Joint. Error code " + num2 + " - " + Robot.GetErrorCode(num2));
                }
                if (num3 != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot on Elbow Joint. Error code " + num3 + " - " + Robot.GetErrorCode(num3));
                }
                if (num4 != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot on Wrist Joint. Error code " + num4 + " - " + Robot.GetErrorCode(num4));
                }
                if (num5 != 0)
                {
                    throw new InvalidOperationException("Error homing KX2 Robot Gripper motor " + num5 + " - " + Robot.GetErrorCode(num5));
                }
                InFreeMode = false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error homing KX2 axes: " + ex.Message);
            }
        }

        public override void ReTeach(Location teachPoint, LabwareGripOffset offset)
        {
            ResetIdleCounter();
            _ = InFreeMode;
            if (teachPoint is JointLocation)
            {
                JointLocation currentJointLocation = GetCurrentJointLocation();
                JointLocation obj = teachPoint as JointLocation;
                obj.Joint1 = currentJointLocation.Joint1;
                obj.Joint2 = currentJointLocation.Joint2 - offset.Z;
                obj.Joint3 = currentJointLocation.Joint3;
                obj.Joint4 = currentJointLocation.Joint4;
                obj.Joint5 = currentJointLocation.Joint5;
                obj.Joint6 = currentJointLocation.Joint6;
                return;
            }
            throw new InvalidOperationException("KX2 Robot Teach Failed: Location must be a joint location.");
        }

        public void ToggleTeachButton(bool buttonOn)
        {
            Robot.TeachButtonEnable(buttonOn, AutoTeachWindow: false);
            Robot.TeachButtonPressed -= OnTeachButtonPressed;
            Robot.TeachButtonPressed += OnTeachButtonPressed;
        }

        private void OnTeachButtonPressed(bool enabled, bool autoTeachWindow)
        {
            OnTeachButtonPressed(enabled);
        }

        private void OnTeachButtonPressed(bool enabled)
        {
            if (enabled)
            {
                BootStrapCache.MessagingService.Publish(new RemoteRobotTeachMessage(this));
            }
        }

        public override void OpenGripper(GripMode gripMode)
        {
            try
            {
                double openPosition = 25.0;
                switch (gripMode)
                {
                    case GripMode.Portrait:
                        openPosition = base.GripperInfo.PortraitOpenPosition;
                        break;
                    case GripMode.Landscape:
                        openPosition = base.GripperInfo.LandscapeOpenPosition;
                        break;
                }
                OpenGripper(50.0, openPosition);
            }
            catch (Exception ex)
            {
                throw new Exception("Error opening the gripper: " + ex.Message);
            }
        }

        public void OpenGripper(double velocity, double openPosition, bool waitForDone = true, bool sendEventWhenMoveDone = false)
        {
            GripMode gripMode = GripMode.Portrait;
            if (openPosition == base.GripperInfo.LandscapeOpenPosition)
            {
                gripMode = GripMode.Landscape;
            }
            if (!Robot.IsInitialized())
            {
                Initialize();
                VerifyGripperState(gripMode);
            }
            if (Robot == null)
            {
                throw new InvalidOperationException("KX2 Arm has not been initialized.");
            }
            if (!StopIsRequested)
            {
                int CalculatedMoveTimeMsec = 0;
                byte Index = 0;
                RecordOperationalData("Before open");
                Robot.ServoGripperOpen(openPosition, velocity, waitForDone, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, ref Index);
                GripperState = true;
            }
        }

        public override void CloseGripper(GripMode gripMode, bool checkForPlate)
        {
            try
            {
                double closedPosition = 0.0;
                bool isPlateInGripper = false;
                switch (gripMode)
                {
                    case GripMode.Portrait:
                        closedPosition = base.GripperInfo.PortraitClosedPosition;
                        break;
                    case GripMode.Landscape:
                        closedPosition = base.GripperInfo.LandscapeClosedPosition;
                        break;
                }
                CloseGripper(50.0, closedPosition, out isPlateInGripper);
                if (checkForPlate && !isPlateInGripper && !StopIsRequested)
                {
                    throw new InvalidOperationException("KX2 failed to grab plate.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error closing the gripper: " + ex.Message);
            }
        }

        public void CloseGripper(double velocity, double closedPosition, out bool isPlateInGripper)
        {
            GripMode gripMode = GripMode.Portrait;
            if (closedPosition == base.GripperInfo.LandscapeOpenPosition)
            {
                gripMode = GripMode.Landscape;
            }
            if (!Robot.IsInitialized())
            {
                Initialize();
                VerifyGripperState(gripMode);
            }
            if (Robot == null)
            {
                throw new InvalidOperationException("KX2 Arm has not been initialized.");
            }
            if (!StopIsRequested)
            {
                short num = Robot.ServoGripperClose(closedPosition, velocity);
                isPlateInGripper = num == 0;
                if (isPlateInGripper)
                {
                    RecordOperationalData("After close");
                }
                else
                {
                    RecordOperationalData("After close", Robot.GetErrorCode(num));
                }
                GripperState = false;
            }
            else
            {
                isPlateInGripper = false;
            }
        }

        public override JointLocation GetCurrentJointLocation()
        {
            double Position = 0.0;
            double Position2 = 0.0;
            double Position3 = 0.0;
            double Position4 = 0.0;
            double Position5 = 0.0;
            if (!StopIsRequested)
            {
                Robot.MotorGetCurrentPosition(1, ref Position);
                Robot.MotorGetCurrentPosition(2, ref Position2);
                Robot.MotorGetCurrentPosition(3, ref Position3);
                Robot.MotorGetCurrentPosition(4, ref Position4);
                if (RobotIsOnRail)
                {
                    Robot.MotorGetCurrentPosition(5, ref Position5);
                }
            }
            JointLocation jointLocation = new JointLocation();
            jointLocation.Joint1 = Position;
            jointLocation.Joint2 = Position2;
            jointLocation.Joint3 = Position3;
            jointLocation.Joint4 = Position4;
            if (RobotIsOnRail)
            {
                jointLocation.Joint5 = Position5;
            }
            else
            {
                jointLocation.Joint5 = 0.0;
            }
            jointLocation.Joint6 = 0.0;
            return jointLocation;
        }

        public bool CompareCurrentLocationWithBioFoundryLocation(JointLocation BioFoundryLoc)
        {
            JointLocation currentJointLocation = GetCurrentJointLocation();
            if (Math.Abs(BioFoundryLoc.Joint1) - 1.0 > Math.Abs(currentJointLocation.Joint1) || Math.Abs(BioFoundryLoc.Joint1) + 1.0 < Math.Abs(currentJointLocation.Joint1))
            {
                return false;
            }
            if (Math.Abs(BioFoundryLoc.Joint2) - 1.0 > Math.Abs(currentJointLocation.Joint2) || Math.Abs(BioFoundryLoc.Joint2) + 1.0 < Math.Abs(currentJointLocation.Joint2))
            {
                return false;
            }
            if (Math.Abs(BioFoundryLoc.Joint3) - 1.0 > Math.Abs(currentJointLocation.Joint3) || Math.Abs(BioFoundryLoc.Joint3) + 1.0 < Math.Abs(currentJointLocation.Joint3))
            {
                return false;
            }
            if (Math.Abs(BioFoundryLoc.Joint4) - 1.0 > Math.Abs(currentJointLocation.Joint4) || Math.Abs(BioFoundryLoc.Joint4) + 1.0 < Math.Abs(currentJointLocation.Joint4))
            {
                return false;
            }
            if (RobotIsOnRail && (Math.Abs(BioFoundryLoc.Joint5) - 1.0 > Math.Abs(currentJointLocation.Joint5) || Math.Abs(BioFoundryLoc.Joint5) + 1.0 < Math.Abs(currentJointLocation.Joint5)))
            {
                return false;
            }
            return true;
        }

        public override void ToggleFreeMode(bool freeMode)
        {
            short num = 4;
            if (RobotIsOnRail)
            {
                num = 5;
            }
            try
            {
                if (freeMode)
                {
                    ToggleTeachButton(buttonOn: true);
                    for (short num2 = 1; num2 <= num; num2 = (short)(num2 + 1))
                    {
                        Robot.MotorEnable(num2, EnableState: false);
                        SetIndicatorLightOrange();
                    }
                    InFreeMode = true;
                }
                else
                {
                    ToggleTeachButton(buttonOn: false);
                    for (short num3 = 1; num3 <= num; num3 = (short)(num3 + 1))
                    {
                        Robot.MotorEnable(num3, EnableState: true);
                        SetIndicatorLightBlue();
                    }
                    InFreeMode = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error entering or exiting free mode: " + ex.Message);
            }
        }

        public void SetIndicatorLightBlue()
        {
            Robot.SetOutput(Robot.GetIndicatorLightGreenAxis(), Robot.GetIndicatorLightGreenOutput(), State: false);
            Robot.SetOutput(Robot.GetIndicatorLightRedAxis(), Robot.GetIndicatorLightRedOutput(), State: false);
        }

        public void SetIndicatorLightOrange()
        {
            Robot.SetOutput(Robot.GetIndicatorLightGreenAxis(), Robot.GetIndicatorLightGreenOutput(), State: true);
            Robot.SetOutput(Robot.GetIndicatorLightRedAxis(), Robot.GetIndicatorLightRedOutput(), State: true);
        }

        public override void Jog(string Axis, double distance, MotionProfile motionProfile)
        {
            short num = 0;
            int CalculatedMoveTimeMsec = 0;
            short num2 = 0;
            switch (Axis)
            {
                case "Shoulder":
                    num = 1;
                    break;
                case "Z":
                    num = 2;
                    break;
                case "Elbow":
                    num = 3;
                    break;
                case "Wrist":
                    num = 4;
                    break;
                case "Rail":
                    if (RobotIsOnRail)
                    {
                        num = 5;
                        break;
                    }
                    goto default;
                default:
                    if (Axis == "Rail" && !RobotIsOnRail)
                    {
                        return;
                    }
                    break;
            }
            ResetIdleCounter();
            if (num != 0)
            {
                byte Index = 0;
                num2 = Robot.MoveRelativeSingleAxis(num, distance, motionProfile.Velocity, motionProfile.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, ref Index);
            }
            else
            {
                double[] array = new double[5];
                if (Axis == "Tool X")
                {
                    num = 5;
                    array[0] = distance;
                }
                if (Axis == "Tool Y")
                {
                    num = 6;
                    array[1] = distance;
                }
                if (Axis == "Tool Z")
                {
                    num = 6;
                    array[2] = distance;
                }
                if (Axis == "Tool Theta")
                {
                    num = 6;
                    array[3] = distance;
                }
                if (num == 0)
                {
                    throw new InvalidOperationException("An unknown Axis was specified to Jog");
                }
                byte Index2 = 0;
                num2 = Robot.MoveRelativeCartesian(array, motionProfile.Velocity, motionProfile.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, 1, 0.0, 0.0, MoveToLimit: false, ref Index2);
            }
            if (num2 != 0)
            {
                throw new InvalidOperationException("Could not Jog: Error code " + num2 + " - " + Robot.GetErrorCode(num2));
            }
        }

        public override void Goto(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition)
        {
            MotionProfileParameters motionProfileParameters = new MotionProfileParameters(motionProfile, motionProfile.Straight, blend: false);
            GotoWithMotionProfileParameters(teachPoint, motionProfileParameters, labwareDefinition);
        }

        public void GotoWithWait(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition)
        {
            try
            {
                MotionProfile motionProfile2 = new MotionProfileParameters(motionProfile, motionProfile.Straight, blend: false);
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("KX2 Arm can only use Joint Locations but received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { 0.0, jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5 };
                int CalculatedMoveTimeMsec = 0;
                if (!StopIsRequested)
                {
                    if (motionProfile.Straight)
                    {
                        Robot.SetMovePathMode(KX2RobotControl.eMovePathMode.Linear);
                    }
                    else
                    {
                        Robot.SetMovePathMode(KX2RobotControl.eMovePathMode.Joint);
                    }
                    byte Index = 0;
                    short num = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfile2.Velocity, motionProfile2.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: true, ref Index);
                    WaitForEndOfMotion(CalculatedMoveTimeMsec);
                    if (num != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + num + " - " + Robot.GetErrorCode(num));
                    }
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception("Error executing GotoNoBlend Command: " + ex.Message);
            }
        }

        public void GotoBlend(Location teachPoint, LabwareDefinition labwareDefinition)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("KX2 Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { 0.0, jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5 };
                if (!StopIsRequested)
                {
                    Robot.SetMovePathMode(KX2RobotControl.eMovePathMode.Joint);
                    bool waitUntilDone = false;
                    int CalculatedMoveTimeMsec = 0;
                    byte Index = 0;
                    short num = Robot.MoveAbsoluteAllAxes(cmdPos, 20.0, 10.0, waitUntilDone, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, ref Index);
                    if (num != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + num + " - " + Robot.GetErrorCode(num));
                    }
                    Log("Hard-coded blended move to: " + teachPoint.Name);
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception("Error executing Move With Motion Profile Parameters command: " + ex.Message);
            }
        }

        public void GotoStraight(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition)
        {
            try
            {
                MotionProfile motionProfile2 = new MotionProfileParameters(motionProfile, motionProfile.Straight, blend: false);
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("KX2 Arm can only use Joint Locations but received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { 0.0, jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5 };
                int CalculatedMoveTimeMsec = 0;
                if (!StopIsRequested)
                {
                    Robot.SetMovePathMode(KX2RobotControl.eMovePathMode.Linear);
                    byte Index = 0;
                    short num = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfile2.Velocity, motionProfile2.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, ref Index);
                    if (num != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + num + " - " + Robot.GetErrorCode(num));
                    }
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception("Error executing GotoStraight Command: " + ex.Message);
            }
        }

        public void MoveToSafe()
        {
            throw new NotImplementedException("Move to Safe has not yet been implemented.");
        }

        public override void GotoApproaching(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double approachHeight)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("KX2 Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = new JointLocation();
                jointLocation2.Joint1 = jointLocation.Joint1;
                jointLocation2.Joint2 = jointLocation.Joint2 + approachHeight;
                jointLocation2.Joint3 = jointLocation.Joint3;
                jointLocation2.Joint4 = jointLocation.Joint4;
                jointLocation2.Joint5 = jointLocation.Joint5;
                jointLocation2.Joint6 = jointLocation.Joint6;
                jointLocation2.Name = jointLocation.Name;
                MotionProfileParameters motionProfileParameters = new MotionProfileParameters(motionProfile, straight: false, blend: false);
                GotoWithMotionProfileParameters(jointLocation2, motionProfileParameters, labwareDefinition);
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception("Error executing GotoApproaching Command: " + ex.Message);
            }
        }

        public override void GotoWithMotionProfileParameters(Location teachPoint, MotionProfileParameters motionProfileParams, LabwareDefinition labwareDefinition)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("KX2 Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { 0.0, jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5 };
                bool waitUntilDone = ((!motionProfileParams.Blend) ? true : false);
                if (!StopIsRequested)
                {
                    if (motionProfileParams.Straight || motionProfileParams.IsStraight)
                    {
                        Robot.SetMovePathMode(KX2RobotControl.eMovePathMode.Linear);
                    }
                    else
                    {
                        Robot.SetMovePathMode(KX2RobotControl.eMovePathMode.Joint);
                    }
                    int CalculatedMoveTimeMsec = 0;
                    byte Index = 0;
                    short num = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfileParams.Velocity, motionProfileParams.Acceleration, waitUntilDone, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, ref Index);
                    if (num != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + num + " - " + Robot.GetErrorCode(num));
                    }
                    Log("Move to: " + teachPoint.Name + "[ Straight = " + motionProfileParams.Straight + " | Blended = " + motionProfileParams.Blend + " ]");
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception("Error executing Move With Motion Profile Parameters command: " + ex.Message);
            }
        }

        public void GotoWithVelocity(Location teachPoint, double velocity, LabwareDefinition labwareDefinition)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("KX2 Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { 0.0, jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5 };
                if (!StopIsRequested)
                {
                    int CalculatedMoveTimeMsec = 0;
                    byte Index = 0;
                    short num = Robot.MoveAbsoluteAllAxes(cmdPos, velocity, 100.0, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, ref Index);
                    if (num != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + num + " - " + Robot.GetErrorCode(num));
                    }
                    Log("'Goto With Velocity' command: the arm moved to " + teachPoint.Name + " with velocity: " + velocity);
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception("Error executing GotoWithVelocity Command: " + ex.Message);
            }
        }

        public override void PickPlate(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double liftHeight, GripMode gripMode, string waitForInstrument)
        {
            try
            {
                if (teachPoint is JointLocation)
                {
                    MotionProfileParameters motionProfileParameters = new MotionProfileParameters(motionProfile, straight: false, blend: false);
                    motionProfileParameters.Velocity = motionProfile.Velocity;
                    motionProfileParameters.Acceleration = motionProfile.Acceleration;
                    JointLocation jointLocation = teachPoint as JointLocation;
                    _ = labwareDefinition.GripOffset;
                    OpenGripper(gripMode);
                    JointLocation jointLocation2 = jointLocation.Clone();
                    jointLocation2.Joint2 += liftHeight;
                    Goto(jointLocation2, motionProfileParameters, labwareDefinition);
                    if (!string.IsNullOrWhiteSpace(waitForInstrument))
                    {
                        Instrument instrument = ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == waitForInstrument);
                        if (instrument != null)
                        {
                            while (instrument.Status != 0)
                            {
                                if (instrument.Status == InstrumentStatus.Error)
                                {
                                    throw new InvalidOperationException(instrument.Name + " has thrown an error while the KX2 Arm was waiting for it.");
                                }
                                Thread.Sleep(250);
                            }
                        }
                    }
                    GotoWithWait(jointLocation, motionProfileParameters, labwareDefinition);
                    try
                    {
                        ExpectedLocation = jointLocation;
                        CloseGripper(gripMode, CheckForPlate);
                    }
                    catch (Exception)
                    {
                        OpenGripper(gripMode);
                        GotoWithWait(jointLocation2, motionProfileParameters, labwareDefinition);
                        throw;
                    }
                    GotoWithWait(jointLocation2, motionProfileParameters, labwareDefinition);
                    Log("Plate picked from " + jointLocation.Name);
                    return;
                }
                throw new NotImplementedException("Cartesian locations are not currently programmed for Pick and Place operations.");
            }
            catch (Exception ex2)
            {
                RecordOperationalData("Failure - Attempt to pick up plate", ex2.Message);
                throw new Exception("Error executing PickPlate Command: " + ex2.Message);
            }
        }

        public override void PlacePlate(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double liftHeight, GripMode gripMode, string waitForInstrument)
        {
            try
            {
                if (teachPoint is JointLocation)
                {
                    MotionProfileParameters motionProfileParameters = new MotionProfileParameters(motionProfile, straight: false, blend: false);
                    motionProfileParameters.Velocity = motionProfile.Velocity;
                    motionProfileParameters.Acceleration = motionProfile.Acceleration;
                    JointLocation jointLocation = teachPoint as JointLocation;
                    _ = labwareDefinition.GripOffset;
                    JointLocation jointLocation2 = jointLocation.Clone();
                    jointLocation2.Joint2 += liftHeight;
                    Goto(jointLocation2, motionProfileParameters, labwareDefinition);
                    if (!string.IsNullOrWhiteSpace(waitForInstrument))
                    {
                        Instrument instrument = ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == waitForInstrument);
                        if (instrument != null)
                        {
                            while (instrument.Status != 0)
                            {
                                if (instrument.Status == InstrumentStatus.Error)
                                {
                                    throw new InvalidOperationException(instrument.Name + " has thrown an error while the KX2 Arm was waiting for it.");
                                }
                                Thread.Sleep(250);
                            }
                        }
                    }
                    GotoWithWait(jointLocation, motionProfileParameters, labwareDefinition);
                    ExpectedLocation = jointLocation;
                    OpenGripper(gripMode);
                    GotoWithWait(jointLocation2, motionProfileParameters, labwareDefinition);
                    Log("Plate placed on " + jointLocation.Name);
                    return;
                }
                throw new NotImplementedException("Cartesian locations are not currently programmed for Pick and Place operations.");
            }
            catch (Exception ex)
            {
                RecordOperationalData("Failure - attempt to place plate", ex.Message);
                throw new Exception("Error executing PlacePlate Command: " + ex.Message);
            }
        }

        public override void GetFromStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
            StepForward = false;
            GripMode selectedGripMode = stack.SelectedGripMode;
            double heightInMm = labwareDefinition.HeightInMm;
            double stackHeightInMm = labwareDefinition.StackHeightInMm;
            double stackCapacity = StackHelper.GetStackCapacity(stack.StackHeightInMM, heightInMm, stackHeightInMm);
            if (position < 1 || (double)position > stackCapacity)
            {
                throw new InvalidOperationException("KX2 Arm cannot get from stack: Plate number " + position + " was selected. The plate must be between 1 and the stack capacity of " + stackCapacity);
            }
            double liftHeightInMM = stack.LiftHeightInMM;
            JointLocation topTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.TopTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation jointLocation = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.BottomTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation lifted = new JointLocation();
            JointLocation grabbing = new JointLocation();
            JointLocation jointLocation2 = null;
            if (useSafePoint)
            {
                jointLocation2 = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.WayPoint && l is JointLocation).FirstOrDefault();
            }
            _ = labwareDefinition.GripOffset;
            if (useSafePoint && jointLocation2 == null)
            {
                throw new InvalidOperationException("KX2 Arm - Get from stack failed: Use Safe Point was marked but the way point was not found.");
            }
            if (useSafePoint)
            {
                Goto(jointLocation2, profile, labwareDefinition);
            }
            CheckForInadequateHeight(jointLocation, stack);
            StackHelper.GetTwoStackLocations(position, stack, topTeachPoint, jointLocation, liftHeightInMM, labwareDefinition, out lifted, out grabbing);
            if (lifted == null || grabbing == null)
            {
                throw new InvalidOperationException("KX2 Arm - Get from stack failed, as one of the locations did not parse correctly.");
            }
            GotoWithWait(lifted, profile, labwareDefinition);
            ExpectedLocation = lifted;
            OpenGripper(selectedGripMode);
            GotoWithWait(grabbing, profile, labwareDefinition);
            try
            {
                ExpectedLocation = grabbing;
                CloseGripper(selectedGripMode, CheckForPlate);
            }
            catch (Exception)
            {
                OpenGripper(selectedGripMode);
                GotoWithWait(lifted, profile, labwareDefinition);
                if (useSafePoint)
                {
                    Goto(jointLocation2, profile, labwareDefinition);
                }
                throw;
            }
            GotoWithWait(lifted, profile, labwareDefinition);
            if (useSafePoint)
            {
                Goto(jointLocation2, profile, labwareDefinition);
            }
            Log("Plate retrieved from stack: " + stack.Name + ". Position: " + position);
        }

        public override void PutInStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
            StepForward = false;
            GripMode selectedGripMode = stack.SelectedGripMode;
            double heightInMm = labwareDefinition.HeightInMm;
            double stackHeightInMm = labwareDefinition.StackHeightInMm;
            double stackCapacity = StackHelper.GetStackCapacity(stack.StackHeightInMM, heightInMm, stackHeightInMm);
            if (position < 1 || (double)position > stackCapacity)
            {
                throw new InvalidOperationException("KX2 Arm cannot get from stack: Plate number " + position + " was selected. The plate must be between 1 and the stack capacity of " + stackCapacity);
            }
            double liftHeightInMM = stack.LiftHeightInMM;
            JointLocation topTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.TopTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation jointLocation = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.BottomTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation lifted = new JointLocation();
            JointLocation grabbing = new JointLocation();
            JointLocation jointLocation2 = null;
            if (useSafePoint)
            {
                jointLocation2 = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.WayPoint && l is JointLocation).FirstOrDefault();
            }
            _ = labwareDefinition.GripOffset;
            if (useSafePoint && jointLocation2 == null)
            {
                throw new InvalidOperationException("KX2 Arm - Get from stack failed: Use Way Point was marked but the way point was not found.");
            }
            if (useSafePoint)
            {
                Goto(jointLocation2, profile, labwareDefinition);
            }
            CheckForInadequateHeight(jointLocation, stack);
            StackHelper.GetTwoStackLocations(position, stack, topTeachPoint, jointLocation, liftHeightInMM, labwareDefinition, out lifted, out grabbing);
            if (lifted == null || grabbing == null)
            {
                throw new InvalidOperationException("KX2 Arm - Get from stack failed, as one of the locations did not parse correctly.");
            }
            GotoWithWait(lifted, profile, labwareDefinition);
            GotoWithWait(grabbing, profile, labwareDefinition);
            ExpectedLocation = grabbing;
            OpenGripper(selectedGripMode);
            if (OperationalData != null && OperationalData.Count > 0)
            {
                OperationalData.Last().CurrentSequence = $"Put In Stack - Position {position}";
            }
            GotoWithWait(lifted, profile, labwareDefinition);
            if (useSafePoint)
            {
                Goto(jointLocation2, profile, labwareDefinition);
            }
            Log("Plate placed in stack: " + stack.Name + ". Position: " + position);
        }

        private void CheckForInadequateHeight(JointLocation bottomteachPoint, StackDefinition selectedStack)
        {
            double num = bottomteachPoint.Joint2 - selectedStack.TeachPlateGripHeightInMM + selectedStack.StackHeightInMM + selectedStack.LiftHeightInMM;
            if (GetCurrentJointLocation().Joint2 < num - 1.0)
            {
                throw new InvalidOperationException("KX2 Arm - Stack operation failed as the arm is not high enough to clear the top of the stack");
            }
        }

        public override void GetFromHotel(HotelDefinition hotel, int shelfNumber, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
            StepForward = false;
            GripMode mode = GripMode.Portrait;
            if (hotel.SelectedGripMode == GripMode.Landscape)
            {
                mode = GripMode.Landscape;
            }
            if (shelfNumber < 1 || shelfNumber > hotel.HotelCapacity)
            {
                throw new InvalidOperationException("KX2 Arm cannot get from hotel: Shelf number " + shelfNumber + " was selected. The shelf must be between 1 and the hotel capacity of " + hotel.HotelCapacity);
            }
            JointLocation topTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.TopTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation bottomTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.BottomTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation jointLocation = null;
            if (useSafePoint)
            {
                jointLocation = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.WayPoint && l is JointLocation).FirstOrDefault();
            }
            JointLocation retractTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.RetractTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation lifted = new JointLocation();
            JointLocation grabbing = new JointLocation();
            JointLocation retracted = new JointLocation();
            HotelHelper.GetThreeHotelLocations(shelfNumber, hotel, topTeachPoint, bottomTeachPoint, retractTeachPoint, out retracted, out lifted, out grabbing);
            if (retracted == null || lifted == null || grabbing == null || (useSafePoint && jointLocation == null))
            {
                throw new InvalidOperationException("KX2 Arm - Get from hotel failed, as one of the locations did not parse correctly.");
            }
            OpenGripper(mode);
            if (OperationalData != null && OperationalData.Count > 0)
            {
                OperationalData.Last().CurrentSequence = $"Get From Hotel - Shelf {shelfNumber}";
            }
            if (useSafePoint)
            {
                Goto(jointLocation, profile, labwareDefinition);
            }
            GotoWithWait(retracted, profile, labwareDefinition);
            GotoStraight(lifted, profile, labwareDefinition);
            GotoWithWait(grabbing, profile, labwareDefinition);
            try
            {
                ExpectedLocation = grabbing;
                CloseGripper(mode, CheckForPlate);
                if (OperationalData != null && OperationalData.Count > 0)
                {
                    OperationalData.Last().CurrentSequence = $"Get From Hotel - Shelf {shelfNumber}";
                    OperationalData.Last().ExpectedLocationName = $"Hotel Shelf {shelfNumber} Nest";
                }
            }
            catch (Exception ex)
            {
                OpenGripper(mode);
                if (OperationalData != null && OperationalData.Count > 0)
                {
                    OperationalData.Last().CurrentSequence = $"Get From Hotel - Shelf {shelfNumber}";
                    OperationalData.Last().ErrorMessage = ex.Message;
                }
                GotoStraight(lifted, profile, labwareDefinition);
                GotoWithWait(retracted, profile, labwareDefinition);
                if (useSafePoint)
                {
                    Goto(jointLocation, profile, labwareDefinition);
                }
                throw;
            }
            GotoWithWait(lifted, profile, labwareDefinition);
            GotoStraight(retracted, profile, labwareDefinition);
            if (useSafePoint)
            {
                Goto(jointLocation, profile, labwareDefinition);
            }
            Log("Plate retrieved from Hotel: " + hotel.Name + ". Shelf: " + shelfNumber);
        }

        public override void PutInHotel(HotelDefinition hotel, int shelfNumber, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
            StepForward = false;
            GripMode mode = GripMode.Portrait;
            if (hotel.SelectedGripMode == GripMode.Landscape)
            {
                mode = GripMode.Landscape;
            }
            if (shelfNumber < 1 || shelfNumber > hotel.HotelCapacity)
            {
                throw new InvalidOperationException("KX2 Arm cannot put in hotel: Shelf number " + shelfNumber + " was selected. The shelf must be between 1 and the hotel capacity of " + hotel.HotelCapacity);
            }
            JointLocation topTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.TopTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation bottomTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.BottomTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation jointLocation = null;
            if (useSafePoint)
            {
                jointLocation = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.WayPoint && l is JointLocation).FirstOrDefault();
            }
            JointLocation retractTeachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == hotel.RetractTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation lifted = new JointLocation();
            JointLocation grabbing = new JointLocation();
            JointLocation retracted = new JointLocation();
            HotelHelper.GetThreeHotelLocations(shelfNumber, hotel, topTeachPoint, bottomTeachPoint, retractTeachPoint, out retracted, out lifted, out grabbing);
            if (retracted == null || lifted == null || grabbing == null || (useSafePoint && jointLocation == null))
            {
                throw new InvalidOperationException("KX2 Arm - Put in hotel failed, as one of the locations did not parse correctly.");
            }
            if (useSafePoint)
            {
                Goto(jointLocation, profile, labwareDefinition);
            }
            GotoWithWait(retracted, profile, labwareDefinition);
            GotoStraight(lifted, profile, labwareDefinition);
            GotoWithWait(grabbing, profile, labwareDefinition);
            ExpectedLocation = grabbing;
            OpenGripper(mode);
            if (OperationalData != null && OperationalData.Count > 0)
            {
                OperationalData.Last().CurrentSequence = $"Put In Hotel - Shelf {shelfNumber}";
                OperationalData.Last().ExpectedLocationName = $"Hotel Shelf {shelfNumber}";
            }
            GotoWithWait(lifted, profile, labwareDefinition);
            GotoStraight(retracted, profile, labwareDefinition);
            if (useSafePoint)
            {
                Goto(jointLocation, profile, labwareDefinition);
            }
            Log("Plate placed in Hotel: " + hotel.Name + ". Shelf: " + shelfNumber);
        }

        public int CountPlatesInStack(StackDefinition stack, MotionProfile motionProfile, LabwareDefinition currentLabware, double searchVelocity, bool pickup)
        {
            GripMode gripMode = GripMode.Portrait;
            if (stack.SelectedGripMode == GripMode.Landscape)
            {
                gripMode = GripMode.Landscape;
            }
            if (Robot == null)
            {
                throw new InvalidOperationException("KX2 Arm has not been initialized.");
            }
            if (!Robot.IsInitialized())
            {
                Initialize();
                VerifyGripperState(gripMode);
            }
            Math.Floor((stack.StackHeightInMM - currentLabware.HeightInMm) / currentLabware.StackHeightInMm);
            JointLocation teachPoint = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.WayPoint && l is JointLocation).FirstOrDefault();
            JointLocation jointLocation = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.TopTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation jointLocation2 = (JointLocation)base.Locations.Where((Location l) => l.Name == stack.BottomTeachPoint && l is JointLocation).FirstOrDefault();
            JointLocation teachPoint2 = new JointLocation("lifted", 1, jointLocation.Joint1, jointLocation.Joint2 + stack.LiftHeightInMM, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6);
            GotoWithWait(teachPoint, motionProfile, currentLabware);
            GotoWithWait(teachPoint2, motionProfile, currentLabware);
            OpenGripper(gripMode);
            Robot.ConfigureInputLogic(Robot.GetGripperSensorAxis(), Robot.GetGripperSensorInput(), LogicHigh: false, eInputLogic.EnableForwardOnly);
            GotoWithVelocity(jointLocation2, searchVelocity, currentLabware);
            Robot.ConfigureInputLogic(Robot.GetGripperSensorAxis(), Robot.GetGripperSensorInput(), LogicHigh: false, eInputLogic.GeneralPurpose);
            JointLocation currentJointLocation = GetCurrentJointLocation();
            int num = ((!(currentJointLocation.Joint2 < jointLocation2.Joint2 + 1.0) || !(currentJointLocation.Joint2 > jointLocation2.Joint2 - 1.0)) ? (Convert.ToInt32(Math.Round((currentJointLocation.Joint2 - jointLocation2.Joint2 - stack.SensorOffsetFromGripInMM) / currentLabware.StackHeightInMm)) + 1) : (IsPlateInGripper(gripMode) ? 1 : 0));
            if (pickup)
            {
                JointLocation lifted = new JointLocation();
                JointLocation grabbing = new JointLocation();
                StackHelper.GetTwoStackLocations(num, stack, jointLocation, jointLocation2, stack.LiftHeightInMM, currentLabware, out lifted, out grabbing);
                GotoWithWait(grabbing, motionProfile, currentLabware);
                CloseGripper(gripMode, checkForPlate: true);
            }
            GotoWithWait(teachPoint2, motionProfile, currentLabware);
            if (pickup)
            {
                CloseGripper(GripMode.Portrait, checkForPlate: true);
            }
            GotoWithWait(teachPoint, motionProfile, currentLabware);
            Log("Number of plates in " + stack.Name + " = " + num);
            return num;
        }

        public void WaitForEndOfMotion(int expectedMoveTime)
        {
            try
            {
                if (StopIsRequested)
                {
                    return;
                }
                short num = Robot.MotorWaitForMoveDone(1, expectedMoveTime);
                if (num != 0)
                {
                    throw new InvalidOperationException($"Issue waiting for axis 1. Error code {num}.");
                }
                short num2 = Robot.MotorWaitForMoveDone(2, expectedMoveTime);
                if (num2 != 0)
                {
                    throw new InvalidOperationException($"Issue waiting for axis 2. Error code {num2}.");
                }
                short num3 = Robot.MotorWaitForMoveDone(3, expectedMoveTime);
                if (num3 != 0)
                {
                    throw new InvalidOperationException($"Issue waiting for axis 3. Error code {num3}.");
                }
                short num4 = Robot.MotorWaitForMoveDone(4, expectedMoveTime);
                if (num4 != 0)
                {
                    throw new InvalidOperationException($"Issue waiting for axis 4. Error code {num4}.");
                }
                if (RobotIsOnRail)
                {
                    short num5 = Robot.MotorWaitForMoveDone(5, expectedMoveTime);
                    if (num5 != 0)
                    {
                        throw new InvalidOperationException($"Issue waiting for axis 5. Error code {num5}.");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error waiting for End Of Motion: " + ex.Message);
            }
        }

        private void WaitIfPaused(bool ignorePaused)
        {
            if (ignorePaused || (PauseHasBeenRequested && StepForward))
            {
                StepForward = false;
                return;
            }
            while (PauseHasBeenRequested)
            {
                Thread.Sleep(1000);
            }
        }

        public void Cleanup()
        {
            GripperState = null;
            if (Robot != null)
            {
                try
                {
                    SaveOperationalData();
                    Robot.ShutDown(DisableMotors: false);
                }
                finally
                {
                    Robot = null;
                }
            }
        }

        public void ResetIdleCounter()
        {
            if (Robot != null)
            {
                Robot.WarningIdleStartTimeUpdate();
            }
        }

        public static IEnumerable<RobotCommand> GetCommands()
        {
            return new ObservableCollection<RobotCommand>
            {
                new PickPlateCommand(),
                new PlacePlateCommand(),
                new GetFromHotelCommand(),
                new PutInHotelCommand(),
                new MoveCommand(),
                new OpenGripperCommand(),
                new CloseGripperCommand(),
                new GetFromStackCommand(),
                new PutInStackCommand()
            };
        }

        public void RecordOperationalData(string userNote = "", string errorMessage = "")
        {
            if (AdvancedSettings.SaveOperationalData)
            {
                if (OperationalData == null)
                {
                    OperationalData = new List<KX2OperationalData>();
                }
                KX2OperationalData kX2OperationalData = new KX2OperationalData();
                byte MaxForcePercent = byte.MaxValue;
                string ReturnedData = "VALUE";
                kX2OperationalData.ActualLocation = GetCurrentJointLocation();
                if (ExpectedLocation != null)
                {
                    kX2OperationalData.ExpectedLocation = ExpectedLocation;
                    kX2OperationalData.ExpectedLocationName = ExpectedLocation.Name;
                }
                kX2OperationalData.CurrentSequence = CurrentSequenceName;
                if (!StopIsRequested)
                {
                    Robot.MotorSendCommand(1, "IQ", 1, string.Empty, ValFloat: true, ref ReturnedData);
                    kX2OperationalData.MotorCurrentAxis1Amps = double.Parse(ReturnedData);
                    Robot.MotorSendCommand(2, "IQ", 1, string.Empty, ValFloat: true, ref ReturnedData);
                    kX2OperationalData.MotorCurrentAxis2Amps = double.Parse(ReturnedData);
                    Robot.MotorSendCommand(3, "IQ", 1, string.Empty, ValFloat: true, ref ReturnedData);
                    kX2OperationalData.MotorCurrentAxis3Amps = double.Parse(ReturnedData);
                    Robot.MotorSendCommand(4, "IQ", 1, string.Empty, ValFloat: true, ref ReturnedData);
                    kX2OperationalData.MotorCurrentAxis4Amps = double.Parse(ReturnedData);
                    Robot.ServoGripperQueryGrippingForce(ref MaxForcePercent);
                    kX2OperationalData.GripperForcePercent = MaxForcePercent;
                }
                kX2OperationalData.UserNote = userNote;
                kX2OperationalData.ErrorMessage = errorMessage;
                OperationalData.Add(kX2OperationalData);
                ExpectedLocation = null;
                if (OperationalData.Count > 100)
                {
                    SaveOperationalData();
                }
            }
        }

        public void SaveOperationalData()
        {
            if (!AdvancedSettings.SaveOperationalData)
            {
                return;
            }
            lock (_saveLock)
            {
                if (OperationalData == null || OperationalData.Count <= 0)
                {
                    return;
                }
                string text = "C:\\ProgramData\\BioSero\\Green Button Go 2020\\KX2 Operational Data";
                string path = base.Name + " Operational Data " + DateTime.Now.ToString("MM-dd-yy hh-mm-ss") + ".csv";
                string path2 = Path.Combine(text, path);
                if (!Directory.Exists(text))
                {
                    Directory.CreateDirectory(text);
                }
                if (File.Exists(path2))
                {
                    return;
                }
                using FileStream stream = new FileStream(path2, FileMode.CreateNew, FileAccess.Write);
                using StreamWriter writer = new StreamWriter(stream);
                using CsvWriter csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csvWriter.Configuration.Delimiter = ",";
                csvWriter.WriteField("Time");
                csvWriter.WriteField("Sequence Name");
                csvWriter.WriteField("Expected Location Name");
                csvWriter.WriteField("Expected Location");
                csvWriter.WriteField("Actual Location");
                csvWriter.WriteField("Gripper Force (%)");
                csvWriter.WriteField("Motor Current (A) (axis 1,2,3,4)");
                csvWriter.WriteField("Error Message");
                csvWriter.WriteField("Note(s)");
                csvWriter.NextRecord();
                foreach (KX2OperationalData operationalDatum in OperationalData)
                {
                    csvWriter.WriteField(operationalDatum.Time.ToString("MM-dd-yy hh-mm-ss"));
                    csvWriter.WriteField(operationalDatum.CurrentSequence);
                    csvWriter.WriteField(operationalDatum.ExpectedLocationName);
                    if (operationalDatum.ExpectedLocation != null)
                    {
                        csvWriter.WriteField($"{operationalDatum.ExpectedLocation.Joint1}, {operationalDatum.ExpectedLocation.Joint2}, {operationalDatum.ExpectedLocation.Joint3}, {operationalDatum.ExpectedLocation.Joint4}");
                    }
                    else
                    {
                        csvWriter.WriteField("N/A - Likely previous sequence's safe point");
                    }
                    csvWriter.WriteField($"{operationalDatum.ActualLocation.Joint1}, {operationalDatum.ActualLocation.Joint2}, {operationalDatum.ActualLocation.Joint3}, {operationalDatum.ActualLocation.Joint4}");
                    csvWriter.WriteField(operationalDatum.GripperForcePercent);
                    csvWriter.WriteField($"{operationalDatum.MotorCurrentAxis1Amps}, {operationalDatum.MotorCurrentAxis2Amps}, {operationalDatum.MotorCurrentAxis3Amps}, {operationalDatum.MotorCurrentAxis4Amps}");
                    csvWriter.WriteField(operationalDatum.ErrorMessage);
                    csvWriter.WriteField(operationalDatum.UserNote);
                    csvWriter.NextRecord();
                }
                csvWriter.Flush();
                OperationalData.Clear();
            }
        }

        public string[] GetSequences()
        {
            return GetSequences(null);
        }

        public string[] GetSequences(string fileName)
        {
            string[] ScriptName = null;
            short num = Robot.ScriptsGetNames(fileName, ref ScriptName);
            if (num != 0)
            {
                throw new InvalidOperationException("Error running Get Sequences List command: Error code " + num + " - " + Robot.GetErrorCode(num));
            }
            return ScriptName;
        }

        public void RunSequence(string sequenceName, bool waitForCompletionOfScript)
        {
            RunSequence(null, sequenceName, waitForCompletionOfScript);
        }

        public void RunSequence(string filePath, string sequenceName, bool waitForCompletionOfScript)
        {
            if (Robot == null)
            {
                throw new InvalidOperationException("KX2 arm has not been initialized.");
            }
            if (!Robot.IsInitialized())
            {
                Initialize();
            }
            short num = Robot.ScriptRun(filePath, sequenceName, waitForCompletionOfScript);
            if (num != 0)
            {
                throw new InvalidOperationException("Error running sequence: Error code " + num + " - " + Robot.GetErrorCode(num));
            }
        }

        public void SetScriptValue(string variableName, string value)
        {
            SetScriptValue(null, variableName, value);
        }

        public void SetScriptValue(string fileName, string variableName, string value)
        {
            short num = Robot.ScriptVariableSetValue(fileName, variableName, value);
            if (num != 0)
            {
                throw new InvalidOperationException("Error running Set Script Value command: Error code " + num + " - " + Robot.GetErrorCode(num));
            }
        }

        public string GetScriptValue(string variableName)
        {
            return GetScriptValue(null, variableName);
        }

        public string GetScriptValue(string fileName, string variableName)
        {
            string Value = "";
            short num = Robot.ScriptVariableGetValue(fileName, variableName, ref Value);
            if (num != 0)
            {
                throw new InvalidOperationException("Error running Get Script Value command: Error code " + num + " - " + Robot.GetErrorCode(num));
            }
            return Value;
        }

        public string[] GetScriptVariableNames()
        {
            return GetScriptVariableNames(null);
        }

        public string[] GetScriptVariableNames(string fileName)
        {
            string[] Names = null;
            int num = Robot.ScriptVariablesGetNames(fileName, ref Names);
            if (num != 0)
            {
                throw new InvalidOperationException("Error running Get Variable Names command: Error code " + num + " - " + Robot.GetErrorCode((short)num));
            }
            return Names;
        }

        public void Pause(bool isPaused)
        {
        }

        public void Stop()
        {
            StopIsRequested = true;
        }

        public void Log(string message)
        {
            if (TraceLog != null)
            {
                TraceLog(message);
            }
        }

        public string ScanBarcode()
        {
            string Barcode = "";
            short num = Robot.BarcodeRead(WaitUntilDone: true, KX2RobotControl.eBCRReadMode.SingleRead, KX2RobotControl.eBCRReadTime.FiveSeconds, ref Barcode);
            if (num != 0)
            {
                throw new InvalidOperationException("Error running Scan Barcode command: Error code " + num + " - " + Robot.GetErrorCode(num));
            }
            return Barcode;
        }
    }
}
