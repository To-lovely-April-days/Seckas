using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Robots;
using System; 

namespace PeakRobotics.KX2.Driver
{
	internal class StackHelper
	{
		public static void GetTwoStackLocations(int plateNumber, StackDefinition selectedStack, JointLocation topTeachPoint, JointLocation bottomTeachPoint, double liftHeight, LabwareDefinition labwareDefinition, out JointLocation lifted, out JointLocation grabbing)
		{
			double joint = topTeachPoint.Joint2;
			lifted = new JointLocation();
			grabbing = new JointLocation();
			double joint2 = bottomTeachPoint.Joint2;
			double num = labwareDefinition.IsLidded ? labwareDefinition.LiddedStackHeight : labwareDefinition.StackHeightInMm;
			double num2 = (double)(plateNumber - 1) * num + joint2;
			double num3 = topTeachPoint.Joint1 - bottomTeachPoint.Joint1;
			double num4 = topTeachPoint.Joint3 - bottomTeachPoint.Joint3;
			double num5 = topTeachPoint.Joint4 - bottomTeachPoint.Joint4;
			double stackCapacity = StackHelper.GetStackCapacity(selectedStack.StackHeightInMM, labwareDefinition.HeightInMm, num);
			double num6 = (stackCapacity > 1.0) ? (((double)plateNumber - 1.0) / (stackCapacity - 1.0)) : 0.0;
			double num7 = bottomTeachPoint.Joint1 + num6 * num3;
			double num8 = bottomTeachPoint.Joint3 + num6 * num4;
			double num9 = bottomTeachPoint.Joint4 + num6 * num5;
			double num10 = bottomTeachPoint.Joint2 - selectedStack.TeachPlateGripHeightInMM + selectedStack.StackHeightInMM + selectedStack.LiftHeightInMM;
			lifted = new JointLocation("Lifted Point", -1, topTeachPoint.Joint1, num10, topTeachPoint.Joint3, topTeachPoint.Joint4, topTeachPoint.Joint5, topTeachPoint.Joint6, 50.0, true);
			grabbing = new JointLocation("Grabbing Point", -1, num7, num2, num8, num9, bottomTeachPoint.Joint5, bottomTeachPoint.Joint6, 50.0, true);
		}

		public static double GetStackCapacity(double stackHeightInMm, double plateHeightInMm, double plateStackHeightInMm)
		{
			return Math.Floor((stackHeightInMm - plateHeightInMm) / plateStackHeightInMm + 1.0);
		}
	}
}
