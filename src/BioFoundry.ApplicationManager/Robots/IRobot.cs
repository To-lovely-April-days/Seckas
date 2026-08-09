using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.Base.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    public interface IRobot : INotifyPropertyChanged
    {
        string Name { get; set; }

        double MasterVelocityScale { get; set; }

        GripperInfo GripperInfo { get; }

        ObservableCollection<string> Axes { get; }

        ObservableCollection<Location> TeachPoints { get; }

        ObservableCollection<Sequence> Sequences { get; }

        ObservableCollection<RobotCommand> Commands { get; }

        ObservableCollection<string> Grippers { get; set; }

        string SelectedGripper { get; set; }

        PlateTransferStyle PlateTransferStyle { get; }

        bool HasBeenInitialized { get; }

        bool StopIsRequested { get; set; }

        bool PauseHasBeenRequested { get; set; }

        ObservableCollection<Location> Locations { get; }

        LabwareDefinition CurrentLabware { get; set; }

        Stacks Stacks { get; }

        Hotels Hotels { get; }

        ObservableCollection<MotionProfile> MotionProfiles { get; set; }

       
        ObservableCollection<ITeachPendantPage> TeachPendantPages { get; }

        void Jog(string Axis, double distance, MotionProfile motionProfile);

        void StartJog(string Axis, double velocityAsPercent);

        void EndJog(string Axis);

        void CloseGripper(GripMode mode, bool checkForPlate = false);

        void OpenGripper(GripMode mode);

        void Initialize();

        void ToggleFreeMode(bool InFreeMode);

        void Teach(string name, LabwareGripOffset offset);

        void ReTeach(Location teachPoint, LabwareGripOffset offset);

        void Goto(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition);

        void GotoApproaching(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double approachHeight);

        void GotoWithMotionProfileParameters(Location teachPoint, MotionProfileParameters motionProfileParameters, LabwareDefinition labwareDefinition);

        void PickPlate(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double liftHeight, GripMode gripMode, string waitForInstrument);

        void PlacePlate(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double liftHeight, GripMode gripMode, string waitForInstrument);

        JointLocation GetCurrentJointLocation();

        void GetFromHotel(HotelDefinition hotel, int shelfNumber, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused);

        void PutInHotel(HotelDefinition hotel, int shelfNumber, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused);

        void GetFromStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused);

        void PutInStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused);

        void Home( params Location[] homePoint  );

        MotionProfile LookupProfile(string profileName);

        string GetCurrentLocationText();
    }
}
