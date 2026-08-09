using System;

namespace BioHandler.QC40Centrifuge.Driver
{ 

    public class CycleStatusUpdateEventArgument : EventArgs
	{
		public double PercentCompleteZeroTo100 { get; private set; }

		public CycleStatusUpdateEventArgument(double percentCompleteZeroTo100)
		{
			PercentCompleteZeroTo100 = percentCompleteZeroTo100;
		}
	}
}
