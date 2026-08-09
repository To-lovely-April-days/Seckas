using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows; 

namespace TestTcpIpPort.Driver
{
    public class HiGDriver
	{
		 

		private Action<string> TraceLog;

		private double PercentCompleteZeroTo100Private;

		private bool StopHasBeenRequested;

		public double PercentCompleteZeroTo100
		{
			get
			{
				return PercentCompleteZeroTo100Private;
			}
			set
			{
				if (PercentCompleteZeroTo100Private != value)
				{
					PercentCompleteZeroTo100Private = value;
					OnCycleStatusUpdate(value);
				}
			}
		}

		public string SoftwarePath { get; set; }

		public event EventHandler<CycleStatusUpdateEventArgument> CycleStatusUpdate;

		public HiGDriver(Action<string> traceLog)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			TraceLog = traceLog;
			 
		}

		public void Home()
		{
			PercentCompleteZeroTo100 = -1.0;
			CheckStatusBeforeCommand();
		 
		}

		public void AutoHome()
		{
            PercentCompleteZeroTo100 = -1.0;
            CheckStatusBeforeCommand();

            
		}

		public void Spin(double gs, double accelleration, double decelleration, TimeSpan duration)
		{
			PercentCompleteZeroTo100 = 0.0;
			CheckStatusBeforeCommand();
            //(HiG.GetEstimatedCycleTime(gs, accelleration, decelleration, duration.TotalSeconds)
            TimeSpan cycleTime = TimeSpan.FromSeconds(30);
			Log("Estimated HiG cycle time is " + cycleTime.ToString());
			DateTime startTime = DateTime.Now;
			Task.Factory.StartNew(delegate
			{
				Thread.Sleep(1000);
				while (true)
				{
					PercentCompleteZeroTo100 = Math.Min((DateTime.Now - startTime).TotalSeconds / cycleTime.TotalSeconds * 100.0, 100.0);
					PercentCompleteZeroTo100 = Math.Max(0.0, PercentCompleteZeroTo100);
					Thread.Sleep(2000);
					if (StopHasBeenRequested)
					{
						break;
					}
					//if (!HiG.get_Spinning())
					//{
					//	Thread.Sleep(2000);
					//	break;
					//}
				}
			}).ContinueWith(delegate(Task t)
			{
				if (t.IsFaulted)
				{
				   t.Exception.Handle((Exception e) => true);
				}
			});
            Thread.Sleep(1000*20);
            //HiG.Spin(gs, accelleration, decelleration, duration.TotalSeconds);

        }

	 
	 

		private void CheckStatusBeforeCommand()
		{
			 
		}

		 
	 
		public void Log(string message)
		{
			if (TraceLog != null)
			{
				TraceLog(message);
			}
		}

		protected virtual void OnCycleStatusUpdate(double percentCompleteZeroTo100)
		{
			if (this.CycleStatusUpdate != null)
			{
				this.CycleStatusUpdate(this, new CycleStatusUpdateEventArgument(percentCompleteZeroTo100));
			}
		}

	 
	}
}
