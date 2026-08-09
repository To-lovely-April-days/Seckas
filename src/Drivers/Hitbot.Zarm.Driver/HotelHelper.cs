
using BioFoundry.ApplicationManager.Robots;

namespace Hitbot.Zarm.Driver
{
	internal class HotelHelper
	{ 
        public static void GetThreeHotelLocations(int shelfNumber, HotelDefinition selectedHotel, JointLocation topTeachPoint, JointLocation bottomTeachPoint, JointLocation retractTeachPoint,
          out JointLocation retracted, out JointLocation lifted, out JointLocation grabbing)
        {
            double jointTopZ = topTeachPoint.Joint3;
            lifted = new JointLocation();
            grabbing = new JointLocation();
            double jointBottomZ = bottomTeachPoint.Joint3;
            double eachShelfHeight = selectedHotel.HotelCapacity>1 ? (jointTopZ - jointBottomZ) / (selectedHotel.HotelCapacity - 1): 0.0;
            double curShelfZ = (shelfNumber - 1) * eachShelfHeight + jointBottomZ;
            double totalJoint1 = topTeachPoint.Joint1 - bottomTeachPoint.Joint1;
            double totalJoint2 = topTeachPoint.Joint2 - bottomTeachPoint.Joint2;
            double totalJoint4 = topTeachPoint.Joint4 - bottomTeachPoint.Joint4;
            double num6 = 0.0;
            num6 = (selectedHotel.HotelCapacity > 1) ? ((shelfNumber - 1.0) / (selectedHotel.HotelCapacity - 1.0)) : 0.0;
            double joint1 = bottomTeachPoint.Joint1 + num6 * totalJoint1;
            double joint2 = bottomTeachPoint.Joint2 + num6 * totalJoint2;
            double joint4 = bottomTeachPoint.Joint4 + num6 * totalJoint4;
            lifted = new JointLocation("Lifted Point", -1, joint1, joint2, curShelfZ + selectedHotel.LiftHeightInMM, joint4, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6);
            grabbing = new JointLocation("Grabbing Point", -1, joint1, joint2, curShelfZ, joint4, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6);
            retracted = new JointLocation();
            retracted = new JointLocation("Retracted Point", -1, retractTeachPoint.Joint1, retractTeachPoint.Joint2, curShelfZ + selectedHotel.LiftHeightInMM, retractTeachPoint.Joint4, retractTeachPoint.Joint5, retractTeachPoint.Joint6);
        }

    }
}
