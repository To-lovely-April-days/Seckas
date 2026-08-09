using System.Threading;
using System.Threading.Tasks;

namespace BioFoundry.Remote
{
	public class UIContext
	{
		private static TaskScheduler m_Current;

		public static TaskScheduler Current
		{
			get
			{
				return m_Current;
			}
			private set
			{
				m_Current = value;
			}
		}

		public static void Initialize()
		{
			if (Current == null)
			{
				if (SynchronizationContext.Current == null)
				{
					SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
				}
				Current = TaskScheduler.FromCurrentSynchronizationContext(); //这个调度器用的是UI线程调度器，会阻塞线程，无法并发
			}
		}
	}
}
