using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using CsvHelper;
using HandyControl.Tools.Extension;
using JAKA.Zu.Driver.Common;
using JAKA.Zu.Driver.ViewModels;
using jk;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static jkType.JKTYPE;

namespace JAKA.Zu.Driver
{

    public class JAKADriver : RobotBase
    {
        private JAKARobot Robot;
        private Action<string> TraceLog;
      //  public static List<string> AllAxes = new List<string> { "Shoulder", "Elbow", "Wrist", "Tool X", "Tool Y", "Tool Z", "Rail" };  //{ "Z", "Shoulder", "Elbow", "Wrist", "Rail", "Tool X", "Tool Y", "Tool Z", "Tool Theta" };
        public static List<string> AllAxes = new List<string> { "X轴", "Y轴", "Z轴", "X轴旋转", "Y轴旋转", "Z轴旋转" };  //{ "Z", "Shoulder", "Elbow", "Wrist", "Rail", "Tool X", "Tool Y", "Tool Z", "Tool Theta" };

        private TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60.0);
        private TimeSpan PnematicGripperCloseOpenTime = TimeSpan.FromSeconds(1.0);

        private bool? GripperState;
        private bool InFreeMode;
        private bool CheckForPlate = true;
        private bool RobotIsOnRail;
        private bool PnematicGripperPrivate;
        private bool StepForward;

        public JAKAAdvancedSettings AdvancedSettings = new JAKAAdvancedSettings();
        public List<JAKAOperationalData> OperationalData;
        private ProgramManager ProgramManagerPrivate;
        private LabwareManager LabwareManager;
        private JointLocation ExpectedLocation;

        public string CurrentSequenceName;
        private string CANDevice = string.Empty;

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
                    Log("JAKA Pneumatic Gripper set to " + value);
                }
            }
        }

        private JAKAInstrument Parent { get; set; }

        public JAKADriver(Action<string> traceLog, JAKAInstrument parent)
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
            base.TeachPendantPages.Add(new JAKAMotionProfileTabViewModel(this));
            base.TeachPendantPages.Add(new AdvancedTabPageViewModel(this));
            base.AllowCartesian = false;
            base.HasBeenInitialized = false;
            LabwareManager = BootStrapper.GetInstance<LabwareManager>();
        }
        public override void Initialize()
        {
            try
            {
                StopIsRequested = false;
                if (Robot == null)
                {
                    Robot = new JAKARobot();
                }
                var res = Robot.Connect(Parent.IPAddress);
                if (res < 0)
                {
                    throw new Exception($"  JAKA Robot<{Parent.IPAddress}> is not connected to the host computer");
                }
                while (base.Locations.Count < 99)
                {
                    base.Locations.Add(new JointLocation((base.Locations.Count + 1).ToString(), base.Locations.Count + 2, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0));
                }

                HasBeenInitialized = true;
                InFreeMode = false;

                RobotIsOnRail = Robot.RobotOnRail;


            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error initializing JAKA Robot:") + ex.Message);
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
            return;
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
                throw new Exception(LanguageManager.Instance.GetLangValue("Error verifying gripper state:") + ex.Message);
            }
        }

        public bool IsPlateInGripper(GripMode gripMode)
        {
            try
            {
                if (Robot == null)
                {
                    throw new InvalidOperationException("JAKA Robot Arm has not been initialized.");
                }
                if (!Robot.IsInitialized())
                {
                    Initialize();
                    VerifyGripperState(gripMode);
                }
                float curGripPos = 0f;

                bool isInPlate = Robot.GripperQueryGrippingPostion(ref curGripPos);
                if (isInPlate == false)
                {
                    throw new Exception($"Plate was not in Gripper");
                }
                return isInPlate;


            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error checking for the presence of a plate in the gripper:") + ex.Message);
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
                if (homeLocation != null && homeLocation.Length == 1)
                {
                    Goto(homeLocation[0], new MotionProfile { Velocity = 20 }, null);
                }

                //int waitMs = 100;
                //var vel = 20;
                //foreach (var location in homeLocation)
                //{
                //    if (!(location is JointLocation))
                //    {
                //        throw new InvalidOperationException("JAKA Arm can only use Joint Locations but received a Cartesian Location.");
                //    }
                //    JointLocation jointLocation = location as JointLocation;

                //    int CalculatedMoveTimeMsec = 0;
                //    int num1 = Robot.MoveSingleAxis(0, jointLocation.Joint1, vel,0,   true, ref CalculatedMoveTimeMsec, false); 
                //    Thread.Sleep(waitMs);
                //    Log("Shoulder Homed");

                //    int num2= Robot.MoveSingleAxis(1, jointLocation.Joint2, 20, 0, true, ref CalculatedMoveTimeMsec, false);
                //    Thread.Sleep(waitMs);
                //    Log("Elbow Homed");

                //    int num3 = Robot.MoveSingleAxis(2, jointLocation.Joint3, vel, 0, true, ref CalculatedMoveTimeMsec, false);
                //    Thread.Sleep(waitMs);
                //    Log("Wrist Homed");

                //    int num4 = Robot.MoveSingleAxis(3, jointLocation.Joint4, vel, 0, true, ref CalculatedMoveTimeMsec, false);
                //    Thread.Sleep(waitMs);
                //    Log("Tool X Homed");

                //    int num5 = Robot.MoveSingleAxis(4, jointLocation.Joint5, vel, 0, true, ref CalculatedMoveTimeMsec, false);
                //    Thread.Sleep(waitMs);
                //    Log("Tool Y Homed");

                //    int num6 = Robot.MoveSingleAxis(5, jointLocation.Joint6, vel, 0, true, ref CalculatedMoveTimeMsec, false);
                //    Thread.Sleep(waitMs);
                //    Log("Tool Z Homed"); 


                //    if (num1 != 0)
                //    {
                //        throw new InvalidOperationException("Error homing JAKA Robot on Shoulder Joint. Error code " + num1 + " - " + CommonHelper.GetReturnType(num1));
                //    }

                //    if (num2 != 0)
                //    {
                //        throw new InvalidOperationException("Error homing JAKA Robot on Shoulder Joint. Error code " + num2 + " - " + CommonHelper.GetReturnType(num2));
                //    }

                //    if (num3 != 0)
                //    {
                //        throw new InvalidOperationException("Error homing JAKA Robot on Elbow Joint. Error code " + num3 + " - " + CommonHelper.GetReturnType(num3));
                //    }
                //    if (num4 != 0)
                //    {
                //        throw new InvalidOperationException("Error homing JAKA Robot on Tool X Joint. Error code " + num4 + " - " + CommonHelper.GetReturnType(num4));
                //    }
                //    if (num5 != 0)
                //    {
                //        throw new InvalidOperationException("Error homing JAKA Robot on Tool Y motor " + num5 + " - " + CommonHelper.GetReturnType(num5));
                //    }

                //    if (num6 != 0)
                //    {
                //        throw new InvalidOperationException("Error homing JAKA Robot on Tool Z motor " + num6 + " - " + CommonHelper.GetReturnType(num6));
                //    }
                //    InFreeMode = false;


                //}

            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error homing JAKA axes:") + ex.Message);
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
            throw new InvalidOperationException("JAKA Robot Teach Failed: Location must be a joint location.");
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
                double openPosition = 10;
                switch (gripMode)
                {
                    case GripMode.Portrait:
                        openPosition = base.GripperInfo.PortraitOpenPosition;
                        break;
                    case GripMode.Landscape:
                        openPosition = base.GripperInfo.LandscapeOpenPosition;
                        break;
                }
                OpenGripper(255, 255, openPosition);
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error opening the gripper:") + ex.Message);
            }
        }

        public void OpenGripper(double velocity, double force, double openPosition, bool waitForDone = true)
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
                throw new InvalidOperationException("JAKA Arm has not been initialized.");
            }
            if (!StopIsRequested)
            {
                RecordOperationalData("Before open");
                //Debug.WriteLine($"0,open grip {openPosition}");
                Robot.ServoGripperOpen((float)velocity, (float)force, (float)openPosition, waitForDone);
                GripperState = true;
            }
        }

        public override void CloseGripper(GripMode gripMode, bool checkForPlate)
        {
            try
            {
                double closedPosition = 255.0;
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
                CloseGripper(255, 255, closedPosition, out isPlateInGripper);
                if (checkForPlate && !isPlateInGripper && !StopIsRequested)
                {
                    throw new InvalidOperationException("JAKA failed to grab plate.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error closing the gripper:") + ex.Message);
            }
        }

        public void CloseGripper(double velocity, double force, double closedPosition, out bool isPlateInGripper)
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
                throw new InvalidOperationException("JAKA Arm has not been initialized.");
            }
            if (!StopIsRequested)
            {
                int num = Robot.ServoGripperClose((float)velocity, (float)force, (float)closedPosition, WaitUntilDone: true);

                isPlateInGripper = num == 0;
                if (isPlateInGripper)
                {
                    RecordOperationalData("After close");
                }
                else
                {
                    RecordOperationalData("After close", CommonHelper.GetReturnType(num));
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
            double[] Position = new double[6];
            double RailPostion = 0;
            if (!StopIsRequested)
            {
                Robot.MotorGetAllJointPosition(ref Position);
                if (RobotIsOnRail)
                {
                    Robot.MotorGetCurrentPosition(6, ref RailPostion);
                }
            }
            JointLocation jointLocation = new JointLocation();
            jointLocation.Joint1 = Position[0];
            jointLocation.Joint2 = Position[1];
            jointLocation.Joint3 = Position[2];
            jointLocation.Joint4 = Position[3];
            jointLocation.Joint5 = Position[4];
            jointLocation.Joint6 = Position[5];
            if (RobotIsOnRail)
            {
                jointLocation.Joint7 = RailPostion;
            }
            else
            {
                jointLocation.Joint7 = 0.0;
            }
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
            if (freeMode)
            {
                if (Robot.RobotDrag(freeMode) == 0)
                {
                    SetIndicatorLightOrange();
                    InFreeMode = true;
                }
            }
            else
            {
                if (Robot.RobotDrag(freeMode) == 0)
                {
                    SetIndicatorLightBlue();
                    InFreeMode = false;
                }
            }
        }

        public void SetIndicatorLightBlue()
        {
            Robot.SetOutput(Robot.IndicatorLightBlueOutput, true);
            Robot.SetOutput(Robot.IndicatorLightRedOutput, false);
            Robot.SetOutput(Robot.IndicatorLightGreenOutput, false);
        }

        public void SetIndicatorLightOrange()
        {
        }

        public override void Jog(string Axis, double distance, MotionProfile motionProfile)
        {
            short axisIndex = -1;
            int CalculatedMoveTimeMsec = 0;
            int res = 0;

            if(Axis == LanguageManager.Instance.GetLangValue("Shoulder"))
            {
                Axis = "Shoulder";
            }
            if (Axis == LanguageManager.Instance.GetLangValue("Elbow"))
            {
                Axis = "Elbow";
            }
            if (Axis == LanguageManager.Instance.GetLangValue("Wrist"))
            {
                Axis = "Wrist";
            }
            if (Axis == LanguageManager.Instance.GetLangValue("Tool X"))
            {
                Axis = "Tool X";
            }
            if (Axis == LanguageManager.Instance.GetLangValue("Tool Y"))
            {
                Axis = "Tool Y";
            }
            if (Axis == LanguageManager.Instance.GetLangValue("Tool Z"))
            {
                Axis = "Tool Z";
            }

            switch (Axis)
            {
                case "X轴":
                case "Shoulder":
                    axisIndex = 0;
                    break;
                case "Y轴":
                case "Elbow":
                    axisIndex = 1;
                    break;
                case "Z轴":
                case "Wrist":
                    axisIndex = 2;
                    break;
                case "X轴旋转":
                case "Tool X":
                    axisIndex = 3;
                    break;
                case "Y轴旋转":
                case "Tool Y":
                    axisIndex = 4;
                    break;
                case "Z轴旋转":
                case "Tool Z":
                    axisIndex = 5;
                    break;
                case "Tool Theta":
                    axisIndex = 6;
                    break;
                case "Rail":
                    if (RobotIsOnRail)
                    {
                        axisIndex = 7;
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
            if (axisIndex == -1)
            {
                throw new InvalidOperationException("An unknown Axis was specified to Jog");
            }
            if (axisIndex >= 0)
            {
                res = Robot.MoveSingleAxis(axisIndex, distance, motionProfile.Velocity, motionProfile.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, true);
            }

            if (res != 0)
            {
                throw new InvalidOperationException($"Could not Jog: Error code {res}={CommonHelper.GetReturnType(res)}");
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
                    throw new InvalidOperationException("JAKA Arm can only use Joint Locations but received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };

                int CalculatedMoveTimeMsec = 0;
                if (!StopIsRequested)
                {
                    byte Index = 0;
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfile2.Velocity, motionProfile2.Acceleration, true, ref CalculatedMoveTimeMsec, true);

                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + CommonHelper.GetReturnType(res));
                    }
                }


            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing GotoNoBlend Command:") + ex.Message);
            }
        }

        public void GotoBlend(Location teachPoint, LabwareDefinition labwareDefinition)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("JAKA Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };
                if (!StopIsRequested)
                {
                    int CalculatedMoveTimeMsec = 0;
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, 20.0, 10.0, false, ref CalculatedMoveTimeMsec, false, false);
                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + CommonHelper.GetReturnType(res));
                    }
                    Log("Hard-coded blended move to: " + teachPoint.Name);
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing Move With Motion Profile Parameters command:") + ex.Message);
            }
        }

        public void GotoStraight(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition)
        {
            try
            {
                MotionProfile motionProfile2 = new MotionProfileParameters(motionProfile, motionProfile.Straight, blend: false);
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("JAKA Arm can only use Joint Locations but received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };
                int CalculatedMoveTimeMsec = 0;
                if (!StopIsRequested)
                {
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfile2.Velocity, motionProfile2.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, true);
                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + CommonHelper.GetReturnType(res));
                    }
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing GotoStraight Command:") + ex.Message);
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
                    throw new InvalidOperationException("JAKA Arm can only use Joint Locations, and received a Cartesian Location.");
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
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing GotoApproaching Command:") + ex.Message);
            }
        }

        public override void GotoWithMotionProfileParameters(Location teachPoint, MotionProfileParameters motionProfileParams, LabwareDefinition labwareDefinition)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("JAKA Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                if (labwareDefinition != null)
                {
                    LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                    jointLocation2.Joint2 += gripOffset.Z;
                }

                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };


                bool waitUntilDone = (!motionProfileParams.Blend) ? true : false;
                if (!StopIsRequested)
                {
                    bool islean = false;
                    if (motionProfileParams.Straight || motionProfileParams.IsStraight)
                    {
                        islean = true;
                    }
                    else
                    {
                        islean = false;
                    }

                    int CalculatedMoveTimeMsec = 0;
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfileParams.Velocity, motionProfileParams.Acceleration, waitUntilDone, ref CalculatedMoveTimeMsec, false, islean);
                    if (res != 0)
                    {
                        throw new InvalidOperationException($"Could not Move to {teachPoint.Name}: Error code {res}={CommonHelper.GetReturnType(res)}");
                    }
                    Log("Move to: " + teachPoint.Name + "[ Straight = " + motionProfileParams.Straight + " | Blended = " + motionProfileParams.Blend + " ]");
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing Move With Motion Profile Parameters command:") + ex.Message);
            }
        }

        public void GotoWithVelocity(Location teachPoint, double velocity, LabwareDefinition labwareDefinition)
        {
            try
            {
                if (!(teachPoint is JointLocation))
                {
                    throw new InvalidOperationException("JAKA Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint2 += gripOffset.Z;
                double[] cmdPos = new double[6] { 0.0, jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5 };
                if (!StopIsRequested)
                {
                    int CalculatedMoveTimeMsec = 0;
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, velocity, 100.0, true, ref CalculatedMoveTimeMsec, false);
                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + CommonHelper.GetReturnType(res));
                    }
                    Log("'Goto With Velocity' command: the arm moved to " + teachPoint.Name + " with velocity: " + velocity);
                }
            }
            catch (Exception ex)
            {
                RecordOperationalData("Crash", ex.Message);
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing GotoWithVelocity Command:") + ex.Message);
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
                     
                    jointLocation2= CalJointLocation(jointLocation2, liftHeight);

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
                                    throw new InvalidOperationException(instrument.Name + " has thrown an error while the JAKA Arm was waiting for it.");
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
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing PickPlate Command:") + ex2.Message);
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

                   // jointLocation2.Joint2 += liftHeight;
                    jointLocation2= CalJointLocation(jointLocation2, liftHeight);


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
                                    throw new InvalidOperationException(instrument.Name + " has thrown an error while the JAKA Arm was waiting for it.");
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
                throw new Exception(LanguageManager.Instance.GetLangValue("Error executing PlacePlate Command:") + ex.Message);
            }
        }

        public override void GetFromStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
            GripMode selectedGripMode = stack.SelectedGripMode;
            StepForward = false;
            double heightInMm = labwareDefinition.HeightInMm;
            double stackHeightInMm = labwareDefinition.StackHeightInMm;
            double stackCapacity = StackHelper.GetStackCapacity(stack.StackHeightInMM, heightInMm, stackHeightInMm);
            if (position < 1 || (double)position > stackCapacity)
            {
                throw new InvalidOperationException("JAKA Arm cannot get from stack: Plate number " + position + " was selected. The plate must be between 1 and the stack capacity of " + stackCapacity);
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
                throw new InvalidOperationException("JAKA Arm - Get from stack failed: Use Safe Point was marked but the way point was not found.");
            }
            if (useSafePoint)
            {
                Goto(jointLocation2, profile, labwareDefinition);
            }
            CheckForInadequateHeight(jointLocation, stack);
            StackHelper.GetTwoStackLocations(position, stack, topTeachPoint, jointLocation, liftHeightInMM, labwareDefinition, out lifted, out grabbing);
            if (lifted == null || grabbing == null)
            {
                throw new InvalidOperationException("JAKA Arm - Get from stack failed, as one of the locations did not parse correctly.");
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
                throw new InvalidOperationException("JAKA Arm cannot get from stack: Plate number " + position + " was selected. The plate must be between 1 and the stack capacity of " + stackCapacity);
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
                throw new InvalidOperationException("JAKA Arm - Get from stack failed: Use Way Point was marked but the way point was not found.");
            }
            if (useSafePoint)
            {
                Goto(jointLocation2, profile, labwareDefinition);
            }
            CheckForInadequateHeight(jointLocation, stack);
            StackHelper.GetTwoStackLocations(position, stack, topTeachPoint, jointLocation, liftHeightInMM, labwareDefinition, out lifted, out grabbing);
            if (lifted == null || grabbing == null)
            {
                throw new InvalidOperationException("JAKA Arm - Get from stack failed, as one of the locations did not parse correctly.");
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
                throw new InvalidOperationException("JAKA Arm - Stack operation failed as the arm is not high enough to clear the top of the stack");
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
                throw new InvalidOperationException("JAKA Arm cannot get from hotel: Shelf number " + shelfNumber + " was selected. The shelf must be between 1 and the hotel capacity of " + hotel.HotelCapacity);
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
            HotelHelper.GetThreeHotelLocations(shelfNumber, hotel, topTeachPoint, bottomTeachPoint, retractTeachPoint, Robot.RobotHandler, out retracted, out lifted, out grabbing);
            if (retracted == null || lifted == null || grabbing == null || (useSafePoint && jointLocation == null))
            {
                throw new InvalidOperationException("JAKA Arm - Get from hotel failed, as one of the locations did not parse correctly.");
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
                throw new InvalidOperationException("JAKA Arm cannot put in hotel: Shelf number " + shelfNumber + " was selected. The shelf must be between 1 and the hotel capacity of " + hotel.HotelCapacity);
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
            HotelHelper.GetThreeHotelLocations(shelfNumber, hotel, topTeachPoint, bottomTeachPoint, retractTeachPoint, Robot.RobotHandler, out retracted, out lifted, out grabbing);
            if (retracted == null || lifted == null || grabbing == null || (useSafePoint && jointLocation == null))
            {
                throw new InvalidOperationException("JAKA Arm - Put in hotel failed, as one of the locations did not parse correctly.");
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
                throw new InvalidOperationException("JAKA Arm has not been initialized.");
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
            //   Robot.ConfigureInputLogic(Robot.GetGripperSensorAxis(), Robot.GetGripperSensorInput(), LogicHigh: false, eInputLogic.EnableForwardOnly);
            GotoWithVelocity(jointLocation2, searchVelocity, currentLabware);
            //   Robot.ConfigureInputLogic(Robot.GetGripperSensorAxis(), Robot.GetGripperSensorInput(), LogicHigh: false, eInputLogic.GeneralPurpose);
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
                  //  SaveOperationalData();
                    Robot.ShutDown(DisableMotors: false);
                }
                finally
                {
                   // Robot = null;
                }
            }
        }

        public void ResetIdleCounter()
        {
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
                    OperationalData = new List<JAKAOperationalData>();
                }
                JAKAOperationalData jAKAOperationalData = new JAKAOperationalData();
                float MaxForcePercent = 0f;
                string ReturnedData = "VALUE";
                jAKAOperationalData.ActualLocation = GetCurrentJointLocation();
                if (ExpectedLocation != null)
                {
                    jAKAOperationalData.ExpectedLocation = ExpectedLocation;
                    jAKAOperationalData.ExpectedLocationName = ExpectedLocation.Name;
                }
                jAKAOperationalData.CurrentSequence = CurrentSequenceName;
                if (!StopIsRequested)
                {
                    Robot.GripperQueryGrippingPostion(ref MaxForcePercent);
                    jAKAOperationalData.GripperForcePercent = MaxForcePercent;
                }
                jAKAOperationalData.UserNote = userNote;
                jAKAOperationalData.ErrorMessage = errorMessage;
                OperationalData.Add(jAKAOperationalData);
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
                string text = "C:\\BioHandler\\BioFoundryApp\\JAKA Operational Data";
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
                foreach (JAKAOperationalData operationalDatum in OperationalData)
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
            //short num = Robot.ScriptsGetNames(fileName, ref ScriptName);
            //if (num != 0)
            //{
            //    throw new InvalidOperationException("Error running Get Sequences List command: Error code " + num + " - " +CommonHelper.GetReturnType(num));
            //}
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
                throw new InvalidOperationException("JAKA arm has not been initialized.");
            }
            if (!Robot.IsInitialized())
            {
                Initialize();
            }
            //short num = Robot.ScriptRun(filePath, sequenceName, waitForCompletionOfScript);
            //if (num != 0)
            //{
            //    throw new InvalidOperationException("Error running sequence: Error code " + num + " - " +CommonHelper.GetReturnType(num));
            //}
        }

        public void SetScriptValue(string variableName, string value)
        {
            SetScriptValue(null, variableName, value);
        }

        public void SetScriptValue(string fileName, string variableName, string value)
        {
            //short num = Robot.ScriptVariableSetValue(fileName, variableName, value);
            //if (num != 0)
            //{
            //    throw new InvalidOperationException("Error running Set Script Value command: Error code " + num + " - " +CommonHelper.GetReturnType(num));
            //}
        }

        public string GetScriptValue(string variableName)
        {
            return GetScriptValue(null, variableName);
        }

        public string GetScriptValue(string fileName, string variableName)
        {
            string Value = "";
            //short num = Robot.ScriptVariableGetValue(fileName, variableName, ref Value);
            //if (num != 0)
            //{
            //    throw new InvalidOperationException("Error running Get Script Value command: Error code " + num + " - " +CommonHelper.GetReturnType(num));
            //}
            return Value;
        }

        public string[] GetScriptVariableNames()
        {
            return GetScriptVariableNames(null);
        }

        public string[] GetScriptVariableNames(string fileName)
        {
            string[] Names = null;
            //int num = Robot.ScriptVariablesGetNames(fileName, ref Names);
            //if (num != 0)
            //{
            //    throw new InvalidOperationException("Error running Get Variable Names command: Error code " + num + " - " +CommonHelper.GetReturnType((short)num));
            //}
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
            //short num = Robot.BarcodeRead(WaitUntilDone: true, JAKARobotControl.eBCRReadMode.SingleRead, JAKARobotControl.eBCRReadTime.FiveSeconds, ref Barcode);
            //if (num != 0)
            //{
            //    throw new InvalidOperationException("Error running Scan Barcode command: Error code " + num + " - " +CommonHelper.GetReturnType(num));
            //}
            return Barcode;
        }

        private bool CalJointLocation1(JointLocation jLocation, double liftHeight)
        {
            try
            {
                JointValue joint_pos = new JointValue();
                CartesianPose cartesian_pose = new CartesianPose();

                joint_pos.jVal = new double[] { jLocation.Joint1, jLocation.Joint2, jLocation.Joint3, jLocation.Joint4, jLocation.Joint5, jLocation.Joint6 };

                var handler = Robot.RobotHandler;
                jakaAPI.kine_forward(ref handler, ref joint_pos, ref cartesian_pose);    //求正解得到机器人当前笛卡尔空间坐标
                cartesian_pose.tran.z = cartesian_pose.tran.z + liftHeight;  // 当前笛卡尔空间坐标 Z方向加上 LiftHeightInMM 得到 耗材在板架的提升高度

                JointValue liftedJointValue = new JointValue();
                int res = jakaAPI.kine_inverse(ref handler, ref joint_pos, ref cartesian_pose, ref liftedJointValue); //求逆解， 把笛卡尔空间坐标 转换成 关节角坐标

                jLocation.Joint1 = liftedJointValue.jVal[0];
                jLocation.Joint2 = liftedJointValue.jVal[1];
                jLocation.Joint3 = liftedJointValue.jVal[2];
                jLocation.Joint4 = liftedJointValue.jVal[3];
                jLocation.Joint5 = liftedJointValue.jVal[4];
                jLocation.Joint6 = liftedJointValue.jVal[5];

                // JointLocation lifted = new JointLocation(); 
                // lifted = new JointLocation(jLocation.Name, jLocation.Index, liftedJointValue.jVal[0], liftedJointValue.jVal[1], liftedJointValue.jVal[2], liftedJointValue.jVal[3], liftedJointValue.jVal[4], liftedJointValue.jVal[5]);


            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }


        private JointLocation CalJointLocation(JointLocation jLocation, double liftHeight)
        {
            try
            {
                //Debug.WriteLine($"jLocation:{jLocation.Joint1},{jLocation.Joint2},{jLocation.Joint3},{jLocation.Joint4},{jLocation.Joint5},{jLocation.Joint6}"  );
                JointValue joint_pos = new JointValue();
                CartesianPose cartesian_pose = new CartesianPose();

                joint_pos.jVal = new double[] { jLocation.Joint1, jLocation.Joint2, jLocation.Joint3, jLocation.Joint4, jLocation.Joint5, jLocation.Joint6 };

                var handler = Robot.RobotHandler;
                jakaAPI.kine_forward(ref handler, ref joint_pos, ref cartesian_pose);
                 
                cartesian_pose.tran.z = cartesian_pose.tran.z + liftHeight;  // 当前笛卡尔空间坐标 Z方向加上 LiftHeightInMM 得到 耗材在板架的提升高度

                 
                JointValue liftedJointValue = new JointValue();
                int res = jakaAPI.kine_inverse(ref handler, ref joint_pos, ref cartesian_pose, ref liftedJointValue); //求逆解， 把笛卡尔空间坐标 转换成 关节角坐标


                JointLocation lifted = new JointLocation(jLocation.Name, jLocation.Index, liftedJointValue.jVal[0], liftedJointValue.jVal[1], liftedJointValue.jVal[2], liftedJointValue.jVal[3], liftedJointValue.jVal[4], liftedJointValue.jVal[5]);
                //Debug.WriteLine($"lifted:{lifted.Joint1},{lifted.Joint2},{lifted.Joint3},{lifted.Joint4},{lifted.Joint5},{lifted.Joint6}");

                return lifted;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
             
        }
    }
}
