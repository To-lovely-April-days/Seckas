using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using System; 

namespace PeakRobotics.KX2.Driver
{
	public class KX2OperationalData
	{
		public DateTime Time { get; set; }

		public JointLocation ExpectedLocation { get; set; }

		public string ExpectedLocationName { get; set; }

		public JointLocation ActualLocation { get; set; }

		public byte GripperForcePercent { get; set; }

		public double MotorCurrentAxis1Amps { get; set; }

		public double MotorCurrentAxis2Amps { get; set; }

		public double MotorCurrentAxis3Amps { get; set; }

		public double MotorCurrentAxis4Amps { get; set; }

		public string CurrentSequence { get; set; }

		public string ErrorMessage { get; set; }

		public string UserNote { get; set; }

		public KX2OperationalData()
		{
			this.Time = Clock.Get().Now;
		}
	}
}
