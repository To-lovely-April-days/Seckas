using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Robots;
using System; 

namespace Hitbot.Zarm.Driver
{
	internal class StackHelper
	{
		public static void GetTwoStackLocations(int plateNumber, StackDefinition selectedStack, JointLocation topTeachPoint, JointLocation bottomTeachPoint, double liftHeight, LabwareDefinition labwareDefinition, out JointLocation lifted, out JointLocation grabbing)
		{
			_ = topTeachPoint.Joint2;
			lifted = new JointLocation();
			grabbing = new JointLocation();
			double joint = bottomTeachPoint.Joint2;
			double num = (labwareDefinition.IsLidded ? labwareDefinition.LiddedStackHeight : labwareDefinition.StackHeightInMm);
			double joint2 = (double)(plateNumber - 1) * num + joint;
			double num2 = topTeachPoint.Joint1 - bottomTeachPoint.Joint1;
			double num3 = topTeachPoint.Joint3 - bottomTeachPoint.Joint3;
			double num4 = topTeachPoint.Joint4 - bottomTeachPoint.Joint4;
			double num5 = 0.0;
			double stackCapacity = GetStackCapacity(selectedStack.StackHeightInMM, labwareDefinition.HeightInMm, num);
			num5 = ((stackCapacity > 1.0) ? (((double)plateNumber - 1.0) / (stackCapacity - 1.0)) : 0.0);
			double joint3 = bottomTeachPoint.Joint1 + num5 * num2;
			double joint4 = bottomTeachPoint.Joint3 + num5 * num3;
			double joint5 = bottomTeachPoint.Joint4 + num5 * num4;
			double joint6 = bottomTeachPoint.Joint2 - selectedStack.TeachPlateGripHeightInMM + selectedStack.StackHeightInMM + selectedStack.LiftHeightInMM;
			lifted = new JointLocation("Lifted Point", -1, topTeachPoint.Joint1, joint6, topTeachPoint.Joint3, topTeachPoint.Joint4, topTeachPoint.Joint5, topTeachPoint.Joint6);
			grabbing = new JointLocation("Grabbing Point", -1, joint3, joint2, joint4, joint5, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6);
		}

		public static double GetStackCapacity(double stackHeightInMm, double plateHeightInMm, double plateStackHeightInMm)
		{
			return Math.Floor((stackHeightInMm - plateHeightInMm) / plateStackHeightInMm + 1.0);
		}
	}
}
