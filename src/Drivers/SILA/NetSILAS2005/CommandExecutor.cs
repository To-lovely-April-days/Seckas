using System;
using System.Timers;

namespace Sagian.SILAS2005
{
	// Token: 0x0200000E RID: 14
	public class CommandExecutor
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003D6E File Offset: 0x00002D6E
		public SILASPortal Portal
		{
			get
			{
				return this._Portal;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003D76 File Offset: 0x00002D76
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00003D7E File Offset: 0x00002D7E
		public Command Command
		{
			get
			{
				return this._Command;
			}
			set
			{
				this._Command = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003D87 File Offset: 0x00002D87
		//public Form ShownFrom
		//{
		//	get
		//	{
		//		return this._ShownFrom;
		//	}
		//}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003D8F File Offset: 0x00002D8F
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00003D97 File Offset: 0x00002D97
		//public CommandProgressDialog ProgressDialog
		//{
		//	get
		//	{
		//		return this._ProgressDialog;
		//	}
		//	set
		//	{
		//		this._ProgressDialog = value;
		//	}
		//}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003DA0 File Offset: 0x00002DA0
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00003DA8 File Offset: 0x00002DA8
		protected Translation CommandToSelfTrans
		{
			get
			{
				return this._CommandToSelf;
			}
			set
			{
				this._CommandToSelf = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003DB1 File Offset: 0x00002DB1
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00003DB9 File Offset: 0x00002DB9
		protected Translation AbortTrans
		{
			get
			{
				return this._Abort;
			}
			set
			{
				this._Abort = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003DC2 File Offset: 0x00002DC2
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00003DCA File Offset: 0x00002DCA
		protected CommandReply Reply
		{
			get
			{
				return this._Reply;
			}
			set
			{
				this._Reply = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003DD3 File Offset: 0x00002DD3
		public TimeSpan ActualCommandTime
		{
			get
			{
				if (this.CommandEnded > this.CommandStarted)
				{
					return this.CommandEnded - this.CommandStarted;
				}
				return TimeSpan.FromSeconds(1.0);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003E08 File Offset: 0x00002E08
		public CommandExecutor(SILASPortal portal, Command command)
		{
			this._Portal = portal;
			this._Command = command;
			//this._ShownFrom = shownFrom;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003E30 File Offset: 0x00002E30
		protected virtual Timer MakeUpdateTimer()
		{
			return new Timer
			{
				Interval = 300
			};
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003E4F File Offset: 0x00002E4F
		protected virtual TimeSpan GetExpectedCommandLength()
		{
			if (this.Command.Parameters.Time <= 0)
			{
				return TimeSpan.FromMinutes(1.0);
			}
			return TimeSpan.FromMilliseconds((double)this.Command.Parameters.Time);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00003E8C File Offset: 0x00002E8C
		protected virtual bool UserCanAbortCommand
		{
			get
			{
				foreach (object obj in DeviceModule.GetActiveParts())
				{
					if (obj != null && SILASInputAttribute.TranslationRequestedBy(obj.GetType(), "Abort"))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003EF4 File Offset: 0x00002EF4
		public virtual CommandReply Execute(bool showProgressDialog, bool allowAbort)
		{
			TranslationBinder translationBinder = new TranslationBinder();
			translationBinder.Bind(this, this.Portal);
			CommandReply reply;
			try
			{
				//using (this._ProgressDialog = this.GetProgressDialog())
				//{
					using (this.UpdateTimer = new Timer())
					{
						this.CommandStarted = DateTime.Now;
						this.ExpectedCommandLength = this.GetExpectedCommandLength();
						//this.UpdateTimer.Tick += this.UpdateTimer_Tick;
						if (!this.UserCanAbortCommand || !allowAbort)
						{
							//this.ProgressDialog.UserCannotAbort();
						}
						this.UpdateProgress();
						if (showProgressDialog)
						{
							//this._ProgressDialog.ShowDialog(this.ShownFrom);
						}
						else
						{
							ModalHelper modalHelper = new ModalHelper();
							modalHelper.DisableThreadWindows();
							try
							{
								this._Reply = null;
								this.SendCommand();
								modalHelper.RunMessageLoop(new TimeToEndModalLoopHandler(this.StopWaiting));
							}
							finally
							{
								modalHelper.EnableThreadWindows();
							}
						}
						this.CommandEnded = DateTime.Now;
						reply = this.Reply;
					}
				//}
			}
			finally
			{
				translationBinder.Unbind();
			}
			return reply;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004038 File Offset: 0x00003038
		protected virtual bool StopWaiting()
		{
			return this.Reply != null;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004046 File Offset: 0x00003046
		[SILASInput("Command Reply From Self", true)]
		protected virtual void OnCommandReply(CommandReply reply)
		{
			this._Reply = reply;
			this.UpdateTimer.Enabled = false;
			//this.ProgressDialog.EndDialog();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004068 File Offset: 0x00003068
		//protected virtual CommandProgressDialog GetProgressDialog()
		//{
		//	Type type = ReflectionHelpers.FindClassInEntryAssembly(typeof(CommandProgressDialog), typeof(CommandProgressDialog), "override GetProgressDialog on the CommandExecutor to pick one.");
		//	CommandProgressDialog commandProgressDialog = (CommandProgressDialog)Activator.CreateInstance(type);
		//	commandProgressDialog.Initialize(this);
		//	return commandProgressDialog;
		//}

		// Token: 0x0600008E RID: 142 RVA: 0x000040A8 File Offset: 0x000030A8
		protected internal virtual void SendCommand()
		{
			this.CommandToSelfTrans.Send(this.Command);
			this.UpdateTimer.Enabled = true;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000040CC File Offset: 0x000030CC
		protected internal virtual void RequestAbort()
		{
			this.AbortTrans.Send(new Abort());
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000040E3 File Offset: 0x000030E3
		protected static bool NeedAnS(int seconds)
		{
			return seconds != 1;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000040EC File Offset: 0x000030EC
		private void UpdateTimer_Tick(object sender, EventArgs e)
		{
			this.UpdateProgress();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000040F4 File Offset: 0x000030F4
		protected virtual void UpdateProgress()
		{
			//if (this.ProgressDialog != null)
			//{
			//	TimeSpan t = DateTime.Now - this.CommandStarted;
			//	int num;
			//	int num2;
			//	if (t <= TimeSpan.Zero)
			//	{
			//		num = 0;
			//		num2 = 0;
			//	}
			//	else
			//	{
			//		num = (int)Math.Round(t.TotalSeconds);
			//		if (this.ExpectedCommandLength.TotalSeconds < 1.0)
			//		{
			//			num2 = 100;
			//		}
			//		else
			//		{
			//			num2 = (int)Math.Round(100.0 * t.TotalSeconds / this.ExpectedCommandLength.TotalSeconds);
			//		}
			//		if (num2 < 0)
			//		{
			//			num2 = 0;
			//		}
			//		else if (num2 > 100)
			//		{
			//			num2 = 100;
			//		}
			//	}
			//	this.ProgressDialog.UpdateProgress(string.Format("The command has been executing for {0} second{1}.", num, CommandExecutor.NeedAnS(num) ? "s" : ""), num2);
			//}
		}

		// Token: 0x04000029 RID: 41
		protected const string TIME_SO_FAR_FORMAT = "The command has been executing for {0} second{1}.";

		// Token: 0x0400002A RID: 42
		protected SILASPortal _Portal;

		// Token: 0x0400002B RID: 43
		private Command _Command;

		// Token: 0x0400002C RID: 44
		//protected Form _ShownFrom;

		// Token: 0x0400002D RID: 45
		//private CommandProgressDialog _ProgressDialog;

		// Token: 0x0400002E RID: 46
		[SILASOutput("Command To Self")]
		private Translation _CommandToSelf;

		// Token: 0x0400002F RID: 47
		[SILASOutput("Abort")]
		private Translation _Abort;

		// Token: 0x04000030 RID: 48
		private CommandReply _Reply;

		// Token: 0x04000031 RID: 49
		protected Timer UpdateTimer;

		// Token: 0x04000032 RID: 50
		protected DateTime CommandStarted;

		// Token: 0x04000033 RID: 51
		protected DateTime CommandEnded = DateTime.Now;

		// Token: 0x04000034 RID: 52
		protected TimeSpan ExpectedCommandLength;
	}
}
