using System;
using System.Windows.Interop;
using System.Windows.Threading;


namespace Sagian.SILAS2005
{
	// Token: 0x02000042 RID: 66
	internal class MessageLoopWithTimeout
	{
		// Token: 0x0600023B RID: 571 RVA: 0x00009367 File Offset: 0x00008367
		public MessageLoopWithTimeout()
		{
			this._dispatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000937A File Offset: 0x0000837A
		public void EndLoopWithTimeout()
		{
			this.TimedOut = true;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00009383 File Offset: 0x00008383
		public void EndLoopWithSuccess()
		{
			this.IsTimeToQuit = true;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000938C File Offset: 0x0000838C
		public static bool Run(TimeToEndModalLoopHandler timeToQuit, uint timeoutInMs)
		{
			return new MessageLoopWithTimeout().RunMessageLoop(timeToQuit, timeoutInMs);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000939A File Offset: 0x0000839A
		public static bool Run(uint timeoutInMs)
		{
			return new MessageLoopWithTimeout().RunMessageLoop(timeoutInMs);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000093A7 File Offset: 0x000083A7
		public bool RunMessageLoop()
		{
			return this.RunMessageLoop(null, 0U);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000093B1 File Offset: 0x000083B1
		public bool RunMessageLoop(uint timeoutInMs)
		{
			return this.RunMessageLoop(null, timeoutInMs);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000093BC File Offset: 0x000083BC
		public bool RunMessageLoop(TimeToEndModalLoopHandler timeToQuit, uint timeoutInMs)
		{
			bool result;
			//using (Timer timer = new Timer())
			//{
				if (timeoutInMs > 0U)
				{
					//timer.Interval = (int)timeoutInMs;
					//timer.Tick += this.Timer_Tick;
					//timer.Enabled = true;
				}
				this.TimedOut = false;
				this.IsTimeToQuit = false;
				while (!this.IsTimeToQuit && (timeToQuit == null || !timeToQuit()) && !this.TimedOut)
				{
					if (System.Windows.Application.Current == null)
					{
						//NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 1279);
						//System.Windows.Forms.Application.DoEvents();
					}
					else
					{
						ComponentDispatcher.RaiseIdle();
						//NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 1471);
						//System.Windows.Forms.Application.DoEvents();
						this.DoEvents();
					}
				}
				result = !this.TimedOut;
			//}
			return result;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000948C File Offset: 0x0000848C
		public void DoEvents()
		{
			DispatcherFrame dispatcherFrame = new DispatcherFrame();
			DispatcherOperation dispatcherOperation = this._dispatcher.BeginInvoke(DispatcherPriority.Background, MessageLoopWithTimeout._exitFrameCallback, dispatcherFrame);
			Dispatcher.PushFrame(dispatcherFrame);
			if (dispatcherOperation.Status != DispatcherOperationStatus.Completed)
			{
				dispatcherOperation.Abort();
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000094C8 File Offset: 0x000084C8
		private static object ExitFrame(object state)
		{
			DispatcherFrame dispatcherFrame = state as DispatcherFrame;
			dispatcherFrame.Continue = false;
			return null;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000094E4 File Offset: 0x000084E4
		private void Timer_Tick(object sender, EventArgs e)
		{
			//((Timer)sender).Enabled = false;
			this.TimedOut = true;
		}

		// Token: 0x040000BE RID: 190
		private static DispatcherOperationCallback _exitFrameCallback = new DispatcherOperationCallback(MessageLoopWithTimeout.ExitFrame);

		// Token: 0x040000BF RID: 191
		private Dispatcher _dispatcher;

		// Token: 0x040000C0 RID: 192
		private bool TimedOut;

		// Token: 0x040000C1 RID: 193
		private bool IsTimeToQuit;
	}
}
