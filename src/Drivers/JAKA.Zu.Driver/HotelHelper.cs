using System;
using BioFoundry.ApplicationManager.Robots;
using jk;
using static jkType.JKTYPE;
using static NPOI.SS.Formula.Functions.Countif;

namespace JAKA.Zu.Driver
{
    internal class HotelHelper
    {
        public static void GetThreeHotelLocations(int shelfNumber, HotelDefinition selectedHotel, JointLocation topTeachPoint, JointLocation bottomTeachPoint, JointLocation retractTeachPoint, int robotHandler,
           out JointLocation retracted, out JointLocation lifted, out JointLocation grabbing)
        {
            lifted = new JointLocation();
            grabbing = new JointLocation();
            retracted = new JointLocation();

            double num6 = 0.0;
            num6 = (selectedHotel.HotelCapacity > 1) ? ((shelfNumber - 1.0) / (selectedHotel.HotelCapacity - 1.0)) : 0.0;
          
            JointValue joint_pos = new JointValue(); 

            CartesianPose t = new CartesianPose();
            joint_pos.jVal = new double[] { topTeachPoint.Joint1, topTeachPoint.Joint2, topTeachPoint.Joint3, topTeachPoint.Joint4, topTeachPoint.Joint5, topTeachPoint.Joint6 };
            jakaAPI.kine_forward(ref robotHandler, ref joint_pos, ref t);

            CartesianPose b = new CartesianPose();
            joint_pos.jVal = new double[] { bottomTeachPoint.Joint1, bottomTeachPoint.Joint2, bottomTeachPoint.Joint3, bottomTeachPoint.Joint4, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6 };
            jakaAPI.kine_forward(ref robotHandler, ref joint_pos, ref b);

            CartesianPose cartesian_pose_Lifted = b;
            cartesian_pose_Lifted.tran.z = (t.tran.z - b.tran.z) * num6 + b.tran.z + selectedHotel.LiftHeightInMM;
            JointValue liftedJointValue = new JointValue();
            int res = jakaAPI.kine_inverse(ref robotHandler, ref joint_pos, ref cartesian_pose_Lifted, ref liftedJointValue); 
            lifted = new JointLocation("Lifted Point", -1, liftedJointValue.jVal[0], liftedJointValue.jVal[1], liftedJointValue.jVal[2], liftedJointValue.jVal[3], liftedJointValue.jVal[4], liftedJointValue.jVal[5]);

            CartesianPose cartesian_pose_Grabbing = b;
            cartesian_pose_Grabbing.tran.z = (t.tran.z - b.tran.z) * num6 + b.tran.z;
            JointValue grabbingJointValue = new JointValue();
            res = jakaAPI.kine_inverse(ref robotHandler, ref joint_pos, ref cartesian_pose_Grabbing, ref grabbingJointValue); 
            grabbing = new JointLocation("Grabbing Point", -1, grabbingJointValue.jVal[0], grabbingJointValue.jVal[1], grabbingJointValue.jVal[2], grabbingJointValue.jVal[3], grabbingJointValue.jVal[4], grabbingJointValue.jVal[5]);


            JointValue retracted_pos = new JointValue();
            CartesianPose cartesian_pose = new CartesianPose();

            retracted_pos.jVal = new double[] { retractTeachPoint.Joint1, retractTeachPoint.Joint2, retractTeachPoint.Joint3, retractTeachPoint.Joint4, retractTeachPoint.Joint5, retractTeachPoint.Joint6 };
            jakaAPI.kine_forward(ref robotHandler, ref retracted_pos, ref cartesian_pose);

            
            cartesian_pose.tran.z = (t.tran.z - b.tran.z) * num6 + b.tran.z + selectedHotel.LiftHeightInMM;

            JointValue retractedJointValue = new JointValue();
            res = jakaAPI.kine_inverse(ref robotHandler, ref retracted_pos, ref cartesian_pose, ref retractedJointValue);

            retracted = new JointLocation("Retracted Point", -1, retractedJointValue.jVal[0], retractedJointValue.jVal[1], retractedJointValue.jVal[2], retractedJointValue.jVal[3], retractedJointValue.jVal[4], retractedJointValue.jVal[5]);
        }
    }
}
