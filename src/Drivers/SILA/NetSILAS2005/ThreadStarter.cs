using System;
using System.Threading;

namespace Sagian.SILAS2005
{
	// Token: 0x0200002D RID: 45
	internal class ThreadStarter
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x00007CE1 File Offset: 0x00006CE1
		//public ThreadStarter(MethodInvoker startup)
		//{
		//	this.Startup = startup;
		//}

		// Token: 0x060001B4 RID: 436 RVA: 0x00007CFC File Offset: 0x00006CFC
		public Thread StartThread()
		{
			Thread thread = new Thread(new ThreadStart(this.Run));
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
			this.WaitForStartWithError();
			return thread;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00007D36 File Offset: 0x00006D36
		private void WaitForStartWithError()
		{
			this.Started.WaitOne();
			if (this.Failure != null)
			{
				throw this.Failure;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00007D53 File Offset: 0x00006D53
		protected void Run()
		{
			this.Run(true);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007D5C File Offset: 0x00006D5C
		public void Run(bool runModalLoop)
		{
			try
			{
				//this.Startup();
			}
			catch (Exception failure)
			{
				this.Failure = failure;
				this.Started.Set();
				return;
			}
			this.Started.Set();
			if (runModalLoop)
			{
				//Application.Run();
			}
		}

		// Token: 0x04000095 RID: 149
		private ManualResetEvent Started = new ManualResetEvent(false);

		// Token: 0x04000096 RID: 150
		private Exception Failure;

		// Token: 0x04000097 RID: 151
		//protected MethodInvoker Startup;
	}
}
