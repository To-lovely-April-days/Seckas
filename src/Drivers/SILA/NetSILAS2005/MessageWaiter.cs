using System;

namespace Sagian.SILAS2005
{
	// Token: 0x020000C2 RID: 194
	internal class MessageWaiter
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x0000F058 File Offset: 0x0000E058
		private MessageWaiter()
		{
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0000F060 File Offset: 0x0000E060
		public static SILASMessage Wait(Translation waitOn, uint timeoutInMs)
		{
			MessageWaiter messageWaiter = new MessageWaiter();
			MessageEventHandler value = new MessageEventHandler(messageWaiter.OnReceive);
			waitOn.OnReceive += value;
			try
			{
				messageWaiter.RunMessageLoop(new TimeToEndModalLoopHandler(messageWaiter.HaveResult), timeoutInMs);
			}
			finally
			{
				waitOn.OnReceive -= value;
			}
			return messageWaiter.Result;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0000F0BC File Offset: 0x0000E0BC
		private bool RunMessageLoop(TimeToEndModalLoopHandler timeToQuit, uint timeoutInMs)
		{
			return MessageLoopWithTimeout.Run(timeToQuit, timeoutInMs);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0000F0C5 File Offset: 0x0000E0C5
		private void OnReceive(object sender, MessageEventArgs args)
		{
			this.Result = args.Message;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0000F0D3 File Offset: 0x0000E0D3
		private bool HaveResult()
		{
			return this.Result != null;
		}

		// Token: 0x04000232 RID: 562
		private SILASMessage Result;
	}
}
