using System;
using BioFoundry.ApplicationManager.Robots; 

namespace PeakRobotics.KX2.Driver
{
    internal class HotelHelper
    {
        public static void GetThreeHotelLocations(int shelfNumber, HotelDefinition selectedHotel, JointLocation topTeachPoint, JointLocation bottomTeachPoint, JointLocation retractTeachPoint, out JointLocation retracted, out JointLocation lifted, out JointLocation grabbing)
        {
            double joint = topTeachPoint.Joint2;
            lifted = new JointLocation();
            grabbing = new JointLocation();
            double joint2 = bottomTeachPoint.Joint2;
            double num = (joint - joint2) / (double)(selectedHotel.HotelCapacity - 1);
            double num2 = (double)(shelfNumber - 1) * num + joint2;
            double num3 = topTeachPoint.Joint1 - bottomTeachPoint.Joint1;
            double num4 = topTeachPoint.Joint3 - bottomTeachPoint.Joint3;
            double num5 = topTeachPoint.Joint4 - bottomTeachPoint.Joint4;
            double num6 = 0.0;
            num6 = ((selectedHotel.HotelCapacity > 1) ? (((double)shelfNumber - 1.0) / ((double)selectedHotel.HotelCapacity - 1.0)) : 0.0);
            double joint3 = bottomTeachPoint.Joint1 + num6 * num3;
            double joint4 = bottomTeachPoint.Joint3 + num6 * num4;
            double joint5 = bottomTeachPoint.Joint4 + num6 * num5;
            lifted = new JointLocation("Lifted Point", -1, joint3, num2 + selectedHotel.LiftHeightInMM, joint4, joint5, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6);
            grabbing = new JointLocation("Grabbing Point", -1, joint3, num2, joint4, joint5, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6);
            retracted = new JointLocation();
            retracted = new JointLocation("Retracted Point", -1, retractTeachPoint.Joint1, num2 + selectedHotel.LiftHeightInMM, retractTeachPoint.Joint3, retractTeachPoint.Joint4, retractTeachPoint.Joint5, retractTeachPoint.Joint6);
        }
    }
}
