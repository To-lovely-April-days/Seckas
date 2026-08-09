using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using System; 

namespace JAKA.Zu.Driver
{
	public class JAKAOperationalData
	{
		public DateTime Time { get; set; }

		public JointLocation ExpectedLocation { get; set; }

		public string ExpectedLocationName { get; set; }

		public JointLocation ActualLocation { get; set; }

		/// <summary>
		///  这里的值表示的是位置值，不是力矩值，暂时这样用后续修改
		/// </summary>
		public float GripperForcePercent { get; set; }

		public double MotorCurrentAxis1Amps { get; set; }

		public double MotorCurrentAxis2Amps { get; set; }

		public double MotorCurrentAxis3Amps { get; set; }

		public double MotorCurrentAxis4Amps { get; set; }

		public string CurrentSequence { get; set; }

		public string ErrorMessage { get; set; }

		public string UserNote { get; set; }

		public JAKAOperationalData()
		{
			this.Time = Clock.Get().Now;
		}
	}
}
