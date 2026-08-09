using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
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
using BioFoundry.Controls.Languages;
using Hitbot.Zarm.Driver.ViewModels;
using JAKA.Zu.Driver;

namespace Hitbot.Zarm.Driver
{
	public class HitbotDriver : RobotBase
	{
		private HitbotRotbot Robot;

		private TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60.0); 
		private TimeSpan PnematicGripperCloseOpenTime = TimeSpan.FromSeconds(1.0);

		private bool? GripperState; 
		private bool InFreeMode; 
		private bool CheckForPlate = true; 
		private bool RobotIsOnRail;

		private Action<string> TraceLog;

		public HitbotAdvancedSettings AdvancedSettings = new HitbotAdvancedSettings(); 
        public List<HitbotOperationalData> OperationalData; 
		private ProgramManager ProgramManagerPrivate; 
		private LabwareManager LabwareManager;
       public static List<string> AllAxes = new List<string>
        {
            LanguageManager.Instance.GetLangValue("Shoulder"),
            LanguageManager.Instance.GetLangValue("Elbow"),
            LanguageManager.Instance.GetLangValue("Wrist"),
            LanguageManager.Instance.GetLangValue("Rotation"), 
        };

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
                if (base.PauseHasBeenRequested == value || this.Robot == null)   return; 
              
				base.PauseHasBeenRequested = value;
                this.Robot.Pause(value);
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
					Log("Hitbot Pneumatic Gripper set to " + value);
				}
			}
		}

		private HitbotInstrument Parent { get; set; }

		public HitbotDriver(Action<string> traceLog, HitbotInstrument parent)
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
			base.TeachPendantPages.Add(new Z2442MotionProfileTabViewModel(this));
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
                    Robot = new HitbotRotbot();
                }
                var res = Robot.Connect(Parent.RobotId,Parent.StopInputNo);
                if (res != 0)
                {
                    throw new Exception($"初始化慧灵机器人 (Id={Parent.RobotId} ) 失败 ！");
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
                throw new Exception("初始化慧灵机器人失败: " + ex.Message);
            }
        }
      
		public bool IsRobotControlInitialized()
		{
			if (Robot != null)
			{
				return Robot.Initialized;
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
				throw new Exception("Error verifying gripper state: " + ex.Message);
			}
		}

		public bool IsPlateInGripper(GripMode gripMode)
		{
			try
			{
				if (Robot == null)
				{
					throw new InvalidOperationException("Hitbot Robot Arm has not been initialized.");
				}
				if (!Robot.Initialized)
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

		public  void Home(int homeAxisNo)
		{
			try
			{
				int num = Robot.Home(homeAxisNo);
				if (num != 0)
				{
					throw new InvalidOperationException($"Error homing Hitbot Robot (Axis={homeAxisNo}) Gripper motor ");
				}
				InFreeMode = false;
			}
			catch (Exception ex)
			{
				throw new Exception("Error homing Hitbot gripper: " + ex.Message);
			}
		}
 
		public void HomeAllAxes()
		{
			//try
			//{
			//	short num = Robot.HomeMotor(Robot.GetShoulderAxisNumber());
			//	Thread.Sleep(1000);
			//	Log("Shoulder Homed");
			//	short num2 = Robot.HomeMotor(Robot.GetZAxisNumber());
			//	Thread.Sleep(1000);
			//	Log("Z Axis Homed");
			//	short num3 = Robot.HomeMotor(Robot.GetElbowAxisNumber());
			//	Thread.Sleep(1000);
			//	Log("Elbow Homed");
			//	short num4 = Robot.HomeMotor(Robot.GetWristAxisNumber());
			//	Thread.Sleep(1000);
			//	Log("Wrist Homed");
			//	short num5 = Robot.HomeMotor(Robot.GetServoGripperAxisNumber());
			//	Thread.Sleep(1000);
			//	Log("Servo Gripper Homed");
			//	if (num != 0)
			//	{
			//		throw new InvalidOperationException("Error homing Hitbot Robot on Shoulder Joint. Error code " + num + " - " + Robot.GetErrorCode(num));
			//	}
			//	if (num2 != 0)
			//	{
			//		throw new InvalidOperationException("Error homing Hitbot Robot on Z Joint. Error code " + num2 + " - " + Robot.GetErrorCode(num2));
			//	}
			//	if (num3 != 0)
			//	{
			//		throw new InvalidOperationException("Error homing Hitbot Robot on Elbow Joint. Error code " + num3 + " - " + Robot.GetErrorCode(num3));
			//	}
			//	if (num4 != 0)
			//	{
			//		throw new InvalidOperationException("Error homing Hitbot Robot on Wrist Joint. Error code " + num4 + " - " + Robot.GetErrorCode(num4));
			//	}
			//	if (num5 != 0)
			//	{
			//		throw new InvalidOperationException("Error homing Hitbot Robot Gripper motor " + num5 + " - " + Robot.GetErrorCode(num5));
			//	}
			//	InFreeMode = false;
			//}
			//catch (Exception ex)
			//{
			//	throw new Exception("Error homing Hitbot axes: " + ex.Message);
			//}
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
				obj.Joint2 = currentJointLocation.Joint2;// - offset.Z;  //xiao,2023-06-07
				obj.Joint3 = currentJointLocation.Joint3 - offset.Z;
                obj.Joint4 = currentJointLocation.Joint4;
				obj.Joint5 = currentJointLocation.Joint5;
				obj.Joint6 = currentJointLocation.Joint6;
				return;
			}
			throw new InvalidOperationException("Hitbot Robot Teach Failed: Location must be a joint location.");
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
                throw new Exception("Error opening the gripper: " + ex.Message);
            }
		}

		public void OpenGripper(double velocity, double force, double openPosition, bool waitForDone = true)
		{
			GripMode gripMode = GripMode.Portrait;
			if (openPosition == base.GripperInfo.LandscapeOpenPosition)
			{
				gripMode = GripMode.Landscape;
			}
			if (!Robot.Initialized)
			{
				Initialize();
				VerifyGripperState(gripMode);
			}
			if (Robot == null)
			{
				throw new InvalidOperationException("Hitbot Arm has not been initialized.");
			} 
            if (!StopIsRequested)
            {
                RecordOperationalData("Before open"); 
                Robot.ServoGripperOpen( velocity,  force,  openPosition, waitForDone);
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
                    throw new InvalidOperationException("Hitbot failed to grab plate.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error closing the gripper: " + ex.Message);
            }
        }

        public void CloseGripper(double velocity, double force, double closedPosition, out bool isPlateInGripper)
        {
            GripMode gripMode = GripMode.Portrait;
            if (closedPosition == base.GripperInfo.LandscapeOpenPosition)
            {
                gripMode = GripMode.Landscape;
            }
            if (!Robot.Initialized)
            {
                Initialize();
                VerifyGripperState(gripMode);
            }
            if (Robot == null)
            {
                throw new InvalidOperationException("Hitbot Arm has not been initialized.");
            }
            if (!StopIsRequested)
            {
                int num = Robot.ServoGripperClose((float)velocity, (float)force, (float)closedPosition, WaitUntilDone: true);

                isPlateInGripper = num == 0;
                if (isPlateInGripper)
                {
                    RecordOperationalData("After close, close sucessful");
                }
                else
                {
                    RecordOperationalData("After close, closed fail");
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
                Robot.MotorGetCurrentPosition(5, ref Position5); 
			}
			JointLocation jointLocation = new JointLocation();
			jointLocation.Joint1 = Position;
			jointLocation.Joint2 = Position2;
			jointLocation.Joint3 = Position3;
			jointLocation.Joint4 = Position4;
            jointLocation.Joint5 = Position5;
           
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
		}

		public void SetIndicatorLightOrange()
		{
		}
        public override void Jog(string Axis, double distance, MotionProfile motionProfile)
        {
            short axisIndex = -1;
            int CalculatedMoveTimeMsec = 0;
            int res = 0;

            if (Axis == LanguageManager.Instance.GetLangValue("Shoulder"))
            {
                axisIndex = 1;
            }
            else if (Axis == LanguageManager.Instance.GetLangValue("Elbow"))
            {
                axisIndex = 2;
            }
            else if (Axis == LanguageManager.Instance.GetLangValue("Wrist"))
            {
                axisIndex = 3;
            }
            else if (Axis == LanguageManager.Instance.GetLangValue("Rotation"))
            {
                axisIndex = 4;
            }
           
            else if (Axis == LanguageManager.Instance.GetLangValue("Rail"))
            {
                axisIndex = 7;
                if (Axis == "Rail" && !RobotIsOnRail)
                {
                    return;
                }
            }
            else
            {
                if (Axis == "Rail" && !RobotIsOnRail)
                {
                    return;
                }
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
                throw new InvalidOperationException($"Could not Jog");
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
                    throw new InvalidOperationException("Hitbot Arm can only use Joint Locations but received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint3 += gripOffset.Z;//  jointLocation2.Joint2 += gripOffset.Z;  //xiao,2023-06-07
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };

                int CalculatedMoveTimeMsec = 0;
                if (!StopIsRequested)
                { 
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfile2.Velocity, motionProfile2.Acceleration, true, ref CalculatedMoveTimeMsec, true);

                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + this.GetReturnType(res));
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
                    throw new InvalidOperationException("Hitbot Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint3 += gripOffset.Z;  // jointLocation2.Joint2 += gripOffset.Z;  //xiao,2023-06-07
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };
                if (!StopIsRequested)
                {
                    int CalculatedMoveTimeMsec = 0;
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, 20.0, 10.0, false, ref CalculatedMoveTimeMsec, false, false);
                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + this.GetReturnType(res));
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
                    throw new InvalidOperationException("Hitbot Arm can only use Joint Locations but received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint3 += gripOffset.Z; //jointLocation2.Joint2 += gripOffset.Z;   //xiao,2023-06-07
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };
                int CalculatedMoveTimeMsec = 0;
                if (!StopIsRequested)
                {
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, motionProfile2.Velocity, motionProfile2.Acceleration, WaitUntilDone: true, ref CalculatedMoveTimeMsec, SendEventWhenMoveDone: false, true);
                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + this.GetReturnType(res));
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
					throw new InvalidOperationException("Hitbot Arm can only use Joint Locations, and received a Cartesian Location.");
				}
				JointLocation jointLocation = teachPoint as JointLocation;
				JointLocation jointLocation2 = new JointLocation();
				jointLocation2.Joint1 = jointLocation.Joint1;
				jointLocation2.Joint2 = jointLocation.Joint2;// + approachHeight;  //xiao,2023-06-07
                jointLocation2.Joint3 = jointLocation.Joint3 + approachHeight; 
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
                    throw new InvalidOperationException("Hitbot Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                if (labwareDefinition != null)
                {
                    LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                    jointLocation2.Joint3 += gripOffset.Z; // jointLocation2.Joint2 += gripOffset.Z;  //xiao,2023-06-07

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
                        throw new InvalidOperationException($"Could not Move to {teachPoint.Name}: Error code {res}={this.GetReturnType(res)}");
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
                    throw new InvalidOperationException("Hitbot Arm can only use Joint Locations, and received a Cartesian Location.");
                }
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation jointLocation2 = jointLocation.Clone();
                LabwareGripOffset gripOffset = labwareDefinition.GripOffset;
                jointLocation2.Joint3 += gripOffset.Z;  //jointLocation2.Joint2 += gripOffset.Z; //xiao 2023-06-07
                double[] cmdPos = new double[6] { jointLocation.Joint1, jointLocation2.Joint2, jointLocation.Joint3, jointLocation.Joint4, jointLocation.Joint5, jointLocation.Joint6 };
                if (!StopIsRequested)
                {
                    int CalculatedMoveTimeMsec = 0;
                    int res = Robot.MoveAbsoluteAllAxes(cmdPos, velocity, 100.0, true, ref CalculatedMoveTimeMsec, false,false);
                    if (res != 0)
                    {
                        throw new InvalidOperationException("Could not Move to " + teachPoint.Name + ": Error code " + res + " - " + this.GetReturnType(res));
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

                     jointLocation2.Joint3 += liftHeight; 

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

                    jointLocation2.Joint3 += liftHeight; 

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
				throw new InvalidOperationException("Hitbot Arm cannot get from stack: Plate number " + position + " was selected. The plate must be between 1 and the stack capacity of " + stackCapacity);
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
				throw new InvalidOperationException("Hitbot Arm - Get from stack failed: Use Safe Point was marked but the way point was not found.");
			}
			if (useSafePoint)
			{
				Goto(jointLocation2, profile, labwareDefinition);
			}
			CheckForInadequateHeight(jointLocation, stack);
			StackHelper.GetTwoStackLocations(position, stack, topTeachPoint, jointLocation, liftHeightInMM, labwareDefinition, out lifted, out grabbing);
			if (lifted == null || grabbing == null)
			{
				throw new InvalidOperationException("Hitbot Arm - Get from stack failed, as one of the locations did not parse correctly.");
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
				throw new InvalidOperationException("Hitbot Arm cannot get from stack: Plate number " + position + " was selected. The plate must be between 1 and the stack capacity of " + stackCapacity);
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
				throw new InvalidOperationException("Hitbot Arm - Get from stack failed: Use Way Point was marked but the way point was not found.");
			}
			if (useSafePoint)
			{
				Goto(jointLocation2, profile, labwareDefinition);
			}
			CheckForInadequateHeight(jointLocation, stack);
			StackHelper.GetTwoStackLocations(position, stack, topTeachPoint, jointLocation, liftHeightInMM, labwareDefinition, out lifted, out grabbing);
			if (lifted == null || grabbing == null)
			{
				throw new InvalidOperationException("Hitbot Arm - Get from stack failed, as one of the locations did not parse correctly.");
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
           double num = bottomteachPoint.Joint3 - selectedStack.TeachPlateGripHeightInMM + selectedStack.StackHeightInMM + selectedStack.LiftHeightInMM;
			if (GetCurrentJointLocation().Joint3 < num - 1.0)
			{
				throw new InvalidOperationException("Hitbot Arm - Stack operation failed as the arm is not high enough to clear the top of the stack");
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
				throw new InvalidOperationException("Hitbot Arm cannot get from hotel: Shelf number " + shelfNumber + " was selected. The shelf must be between 1 and the hotel capacity of " + hotel.HotelCapacity);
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
				throw new InvalidOperationException("Hitbot Arm - Get from hotel failed, as one of the locations did not parse correctly.");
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
				throw new InvalidOperationException("Hitbot Arm cannot put in hotel: Shelf number " + shelfNumber + " was selected. The shelf must be between 1 and the hotel capacity of " + hotel.HotelCapacity);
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
				throw new InvalidOperationException("Hitbot Arm - Put in hotel failed, as one of the locations did not parse correctly.");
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
            if (!Robot.Initialized)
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
           GotoWithVelocity(jointLocation2, searchVelocity, currentLabware);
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
				bool isDone = Robot.RobotHandler.is_robot_goto_target();
				if (isDone==false)
				{
					throw new InvalidOperationException($"Issue waiting for axis .");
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
					//SaveOperationalData();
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
					OperationalData = new List<HitbotOperationalData>();
				}
				HitbotOperationalData htOperationalData = new HitbotOperationalData();
				byte MaxForcePercent = byte.MaxValue;
				string ReturnedData = "VALUE";
				htOperationalData.ActualLocation = GetCurrentJointLocation();
				if (ExpectedLocation != null)
				{
					htOperationalData.ExpectedLocation = ExpectedLocation;
					htOperationalData.ExpectedLocationName = ExpectedLocation.Name;
				}
				htOperationalData.CurrentSequence = CurrentSequenceName;
				if (!StopIsRequested)
				{
					//htOperationalData.MotorCurrentAxis1Amps = double.Parse(ReturnedData);
					//htOperationalData.MotorCurrentAxis2Amps = double.Parse(ReturnedData);
					//htOperationalData.MotorCurrentAxis3Amps = double.Parse(ReturnedData);
					//htOperationalData.MotorCurrentAxis4Amps = double.Parse(ReturnedData);
					htOperationalData.GripperForcePercent = MaxForcePercent;
				}
				htOperationalData.UserNote = userNote;
				htOperationalData.ErrorMessage = errorMessage;
				OperationalData.Add(htOperationalData);
				ExpectedLocation = null;
				if (OperationalData.Count > 100)
				{
					//SaveOperationalData();
				}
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
			//	throw new InvalidOperationException("Error running Get Sequences List command: Error code " + num + " - " + Robot.GetErrorCode(num));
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
				throw new InvalidOperationException("Hitbot arm has not been initialized.");
			}
			if (!Robot.Initialized)
			{
				Initialize();
			}
			//short num = Robot.ScriptRun(filePath, sequenceName, waitForCompletionOfScript);
			//if (num != 0)
			//{
			//	throw new InvalidOperationException("Error running sequence: Error code " + num + " - " + Robot.GetErrorCode(num));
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
			//	throw new InvalidOperationException("Error running Set Script Value command: Error code " + num + " - " + Robot.GetErrorCode(num));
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
			//	throw new InvalidOperationException("Error running Get Script Value command: Error code " + num + " - " + Robot.GetErrorCode(num));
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
			//	throw new InvalidOperationException("Error running Get Variable Names command: Error code " + num + " - " + Robot.GetErrorCode((short)num));
			//}
			return Names;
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
			//short num = Robot.BarcodeRead(WaitUntilDone: true, KX2RobotControl.eBCRReadMode.SingleRead, KX2RobotControl.eBCRReadTime.FiveSeconds, ref Barcode);
			//if (num != 0)
			//{
			//	throw new InvalidOperationException("Error running Scan Barcode command: Error code " + num + " - " + Robot.GetErrorCode(num));
			//}
			return Barcode;
		}

        private   string GetReturnType(int key)
        {
            return Enum.GetName(typeof(ReturnType), key);
        }

    }
}
