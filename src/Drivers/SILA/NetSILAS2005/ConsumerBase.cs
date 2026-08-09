using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000026 RID: 38
	public class ConsumerBase : LoadableModule
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00006AA8 File Offset: 0x00005AA8
		public Translation StartRunReply
		{
			get
			{
				return this._StartRunReply;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00006AB0 File Offset: 0x00005AB0
		public Translation EndRunReply
		{
			get
			{
				return this._EndRunReply;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00006AB8 File Offset: 0x00005AB8
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00006AC0 File Offset: 0x00005AC0
		public Translation RunConfigReply
		{
			get
			{
				return this._RunConfigReply;
			}
			set
			{
				this._RunConfigReply = value;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006ADC File Offset: 0x00005ADC
		public override void AfterRegistered()
		{
			base.AfterRegistered();
			KeeperData.LoadModuleData(base.Portal, "", this.Settings);
			//this._DialogHandler = new StandardDialogHandler(typeof(ConsumerDialogBase), typeof(RunConfigReply), this.RunConfigReply, base.Portal);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00006B30 File Offset: 0x00005B30
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00006B38 File Offset: 0x00005B38
		public BasicModuleSettings Settings
		{
			get
			{
				return this._Settings;
			}
			set
			{
				this._Settings = value;
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006B44 File Offset: 0x00005B44
		[SILASInput("Start Run", true)]
		public void StartRun(StartRun start)
		{
			try
			{
				this.DoStartRun(start);
				this.SendStartRunSuccess(start);
			}
			catch (Exception ex)
			{
				this.SendStartRunFailure(string.Format("Error in {0}: {1}", base.Portal.ModuleName, ex.Message), ex, start);
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006B98 File Offset: 0x00005B98
		public virtual void DoStartRun(StartRun start)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00006B9C File Offset: 0x00005B9C
		[SILASInput("End Run", true)]
		public void EndRun(EndRun end)
		{
			try
			{
				this.DoEndRun(end);
				this.SendEndRunSuccess(end);
			}
			catch (Exception ex)
			{
				this.SendEndRunFailure(string.Format("Error in {0}: {1}", base.Portal.ModuleName, ex.Message), ex, end);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006BF0 File Offset: 0x00005BF0
		public virtual void DoEndRun(EndRun end)
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00006BF2 File Offset: 0x00005BF2
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00006BFA File Offset: 0x00005BFA
		protected StandardDialogHandler DialogHandler
		{
			get
			{
				return this._DialogHandler;
			}
			set
			{
				this._DialogHandler = value;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006C03 File Offset: 0x00005C03
		[SILASInput("Run Config Dialog", true)]
		public void RunConfigDialog(RunConfigDialog dialogMessage)
		{
			this.DialogHandler.OnMessage(dialogMessage, this.Settings);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00006C18 File Offset: 0x00005C18
		protected virtual void SendStartRunFailure(string errorText, Exception dueTo, StartRun replyTo)
		{
			StartRunReply startRunReply = new StartRunReply();
			startRunReply.Success = false;
			startRunReply.ErrorReason = StartRunErrorReason.FatalError;
			startRunReply.ErrorText = errorText;
			startRunReply.StackTrace = new StructuredStackTrace(dueTo);
			startRunReply.RunParameters = replyTo.RunParameters;
			this.StartRunReply.SendReply(startRunReply, replyTo);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006C70 File Offset: 0x00005C70
		protected virtual void SendStartRunSuccess(StartRun replyTo)
		{
			StartRunReply startRunReply = new StartRunReply();
			startRunReply.Success = true;
			startRunReply.RunParameters = replyTo.RunParameters;
			this.StartRunReply.SendReply(startRunReply, replyTo);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00006CB0 File Offset: 0x00005CB0
		protected virtual void SendEndRunFailure(string errorText, Exception dueTo, EndRun replyTo)
		{
			EndRunReply endRunReply = new EndRunReply();
			endRunReply.Success = false;
			endRunReply.ErrorReason = EndRunErrorReason.FatalError;
			endRunReply.ErrorText = errorText;
			endRunReply.StackTrace = new StructuredStackTrace(dueTo);
			this.EndRunReply.SendReply(endRunReply, replyTo);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006CFC File Offset: 0x00005CFC
		protected virtual void SendEndRunSuccess(EndRun replyTo)
		{
			EndRunReply endRunReply = new EndRunReply();
			endRunReply.Success = true;
			this.EndRunReply.SendReply(endRunReply, replyTo);
		}

		// Token: 0x04000077 RID: 119
		private const string ERR_TOO_MANY_CONSUMER_DIALOGS = "This module has more than one class derived from ConsumerDialog;  override ConsumerBase.GetDialog to choose one.";

		// Token: 0x04000078 RID: 120
		[SILASOutput("Start Run Reply")]
		private Translation _StartRunReply;

		// Token: 0x04000079 RID: 121
		[SILASOutput("End Run Reply")]
		private Translation _EndRunReply;

		// Token: 0x0400007A RID: 122
		[SILASOutput("Run Config Reply")]
		private Translation _RunConfigReply;

		// Token: 0x0400007B RID: 123
		private BasicModuleSettings _Settings = new BasicModuleSettings();

		// Token: 0x0400007C RID: 124
		private StandardDialogHandler _DialogHandler;
	}
}
