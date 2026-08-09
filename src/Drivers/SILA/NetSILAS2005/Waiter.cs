using System;
using System.Timers;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Sagian.SILAS2005
{
	// Token: 0x02000040 RID: 64
	public class Waiter
	{
		// Token: 0x06000229 RID: 553 RVA: 0x00008F96 File Offset: 0x00007F96
		public Waiter()
		{
			this._dispatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00008FB4 File Offset: 0x00007FB4
		public void Wait(int timeInMsec)
		{
			if (timeInMsec <= 0)
			{
				throw new ArgumentException("The wait time specified must be greater than zero.", "timeInMsec");
			}
			bool flag = false;
			this.Wait(false, timeInMsec, ref flag);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00008FE1 File Offset: 0x00007FE1
		public void Wait(int maxTimeInMsec, ref bool endWaitWhenTrue)
		{
			this.Wait(true, maxTimeInMsec, ref endWaitWhenTrue);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00008FEC File Offset: 0x00007FEC
		private void ThrowWaitFail()
		{
			if (this.WaitFailure != null)
			{
				Exception waitFailure = this.WaitFailure;
				this.WaitFailure = null;
				throw waitFailure;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00009014 File Offset: 0x00008014
		private void Wait(bool failOnTimeout, int maxTimeInMsec, ref bool endWaitWhenTrue)
		{
			lock (this)
			{
				if (this.Waiting)
				{
					throw new InvalidOperationException("Only one wait can be active at a time.");
				}
				this.ThrowWaitFail();
			}
			using (System.Timers.Timer timer = new System.Timers.Timer())
			{
				if (maxTimeInMsec > 0)
				{
					timer.Interval = (double)maxTimeInMsec;
					timer.Elapsed += this.Timer_Tick;
					timer.Enabled = true;
				}
				lock (this)
				{
					//this.ForPostingFailures.CreateControl();
					this.WaitShouldEndWithSuccess = false;
					this.WaitFailure = null;
					this.WaitTimedOut = false;
					this._Waiting = true;
					//goto IL_8D;
				}
				try
				{
					for (;;)
					{
						IL_8D:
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
						}
						lock (this)
						{
							this.ThrowWaitFail();
							if (endWaitWhenTrue)
							{
								break;
							}
							if (this.WaitShouldEndWithSuccess)
							{
								break;
							}
							if (this.WaitTimedOut)
							{
								if (failOnTimeout)
								{
									throw new WaitTimeoutException("Timed out waiting.");
								}
								break;
							}
						}
					}
				}
				finally
				{
					lock (this)
					{
						this._Waiting = false;
					}
				}
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000919C File Offset: 0x0000819C
		private void Timer_Tick(object sender, ElapsedEventArgs e)
		{
			((System.Timers.Timer)sender).Enabled = false;
			lock (this)
			{
				if (this._Waiting)
				{
					this.WaitTimedOut = true;
				}
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000091E8 File Offset: 0x000081E8
		public void SuccessfulEndWait()
		{
			lock (this)
			{
				if (this._Waiting)
				{
					this.WaitShouldEndWithSuccess = true;
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00009228 File Offset: 0x00008228
		public void FailWait(Exception toBeThrown)
		{
			lock (this)
			{
				//if (this.ForPostingFailures.Created)
				//{
				//	//this.ForPostingFailures.BeginInvoke(new MethodInvoker(this.EmptyCall), new object[0]);
				//}
				this.WaitFailure = toBeThrown;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00009288 File Offset: 0x00008288
		public void CancelFail()
		{
			lock (this)
			{
				this.WaitFailure = null;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000092C0 File Offset: 0x000082C0
		private void EmptyCall()
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000233 RID: 563 RVA: 0x000092C4 File Offset: 0x000082C4
		public bool Waiting
		{
			get
			{
				bool waiting;
				lock (this)
				{
					waiting = this._Waiting;
				}
				return waiting;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000092FC File Offset: 0x000082FC
		public void DoEvents()
		{
			DispatcherFrame dispatcherFrame = new DispatcherFrame();
			DispatcherOperation dispatcherOperation = this._dispatcher.BeginInvoke(DispatcherPriority.Background, Waiter._exitFrameCallback, dispatcherFrame);
			Dispatcher.PushFrame(dispatcherFrame);
			if (dispatcherOperation.Status != DispatcherOperationStatus.Completed)
			{
				dispatcherOperation.Abort();
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00009338 File Offset: 0x00008338
		private static object ExitFrame(object state)
		{
			DispatcherFrame dispatcherFrame = state as DispatcherFrame;
			dispatcherFrame.Continue = false;
			return null;
		}

		// Token: 0x040000B7 RID: 183
		private static DispatcherOperationCallback _exitFrameCallback = new DispatcherOperationCallback(Waiter.ExitFrame);

		// Token: 0x040000B8 RID: 184
		private Dispatcher _dispatcher;

		// Token: 0x040000B9 RID: 185
		//private Control ForPostingFailures = new Control();

		// Token: 0x040000BA RID: 186
		private bool WaitTimedOut;

		// Token: 0x040000BB RID: 187
		private bool WaitShouldEndWithSuccess;

		// Token: 0x040000BC RID: 188
		private Exception WaitFailure;

		// Token: 0x040000BD RID: 189
		private bool _Waiting;
	}
}
