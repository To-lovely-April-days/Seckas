using System;
using System.Diagnostics;


namespace Sagian.SILAS2005
{
	// Token: 0x02000011 RID: 17
	public class CommandHandler : DeviceModulePart
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004657 File Offset: 0x00003657
		public Translation CommandReplyTrans
		{
			get
			{
				return this._CommandReplyTrans;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000465F File Offset: 0x0000365F
		public Translation DeviceErrorTrans
		{
			get
			{
				return this._DeviceErrorTrans;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004667 File Offset: 0x00003667
		public Translation TouchTrans
		{
			get
			{
				return this._TouchTrans;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000466F File Offset: 0x0000366F
		public Translation RunTouchTrans
		{
			get
			{
				return this._RunTouchTrans;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004677 File Offset: 0x00003677
		public Translation Status
		{
			get
			{
				return this._Status;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000467F File Offset: 0x0000367F
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00004687 File Offset: 0x00003687
		public Translation Data
		{
			get
			{
				return this._Data;
			}
			set
			{
				this._Data = value;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004690 File Offset: 0x00003690
		public CommandHandler()
		{
			//FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Application.ExecutablePath);
			//if (versionInfo != null)
			//{
			//	this._ModuleExecutableVersion = new Version(versionInfo.FileVersion);
			//	return;
			//}
			this._ModuleExecutableVersion = new Version();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000046EF File Offset: 0x000036EF
		protected override void AfterInitialize()
		{
			base.AfterInitialize();
			this.CommandDispatch.AddHandlers(this);
			this.LoadKeeperData();
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004709 File Offset: 0x00003709
		protected Version ModuleExecutableVersion
		{
			get
			{
				return this._ModuleExecutableVersion;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004714 File Offset: 0x00003714
		[SILASInput("Command", true)]
		public void CommandMessage(Command command)
		{
			CommandReply commandReply;
			try
			{
				commandReply = this.PerformCommand(command);
			}
			catch (Exception ex)
			{
				base.WriteIncident(Exceptions.FullStrackTrace(ex));
				commandReply = new CommandReply();
				commandReply.Success = false;
				commandReply.Error = DeviceError.NewFatalSoftwareFailure(ex.Message, command);
				commandReply.Error.StackTrace = new StructuredStackTrace(ex);
			}
			if (!commandReply.Success && commandReply.Error == null)
			{
				string errorText = string.Format("An unknown error occurred while processing the {0} command.", command.CommandName);
				commandReply.Error = DeviceError.NewFatalSoftwareFailure(errorText, command);
			}
			commandReply.Command = command;
			if (commandReply.Error != null)
			{
				commandReply.Error.DueToMsg = command;
			}
			if (commandReply.Error != null)
			{
				this.DeviceErrorTrans.SendReply(commandReply.Error, command);
			}
			this.CommandReplyTrans.SendReply(commandReply, command);
			if (!commandReply.Success)
			{
				this.UpdateStatusOnFailedCommand(commandReply.Error);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004814 File Offset: 0x00003814
		public bool CurrentlyExecutingACommand
		{
			get
			{
				return this._CurrentlyExecutingACommand;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000481C File Offset: 0x0000381C
		protected virtual void StartingCommand(Command command)
		{
			this._CurrentlyExecutingACommand = true;
			this.Waiter.CancelFail();
			this.SetupTraceSettings();
			this.UpdateStatusBeforeCommand(command);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004840 File Offset: 0x00003840
		protected virtual void SetupTraceSettings()
		{
			if (base.Settings.TraceSettings.ShowTraceWindow)
			{
				//TraceWindow.ShowTraceWindow(base.Portal.Incidents, base.Portal.ModuleName);
			}
			base.Portal.Incidents.WriteLinesAsDebugStrings = base.Settings.TraceSettings.TraceToDebugStrings;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000489A File Offset: 0x0000389A
		protected virtual void AfterCommand(Command command, CommandReply reply)
		{
			this._CurrentlyExecutingACommand = false;
			this.Waiter.CancelFail();
			this.UpdateStatusAfterCommand(command, reply);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000048B6 File Offset: 0x000038B6
		protected virtual void RejectCommandsWhenBusy()
		{
			if (this.CurrentlyExecutingACommand)
			{
				throw new Exception("The module is currently busy executing another command.");
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000048CC File Offset: 0x000038CC
		public virtual CommandReply PerformCommand(Command command)
		{
			this.RejectCommandsWhenBusy();
			this.StartingCommand(command);
			CommandReply commandReply = null;
			CommandReply result;
			try
			{
				commandReply = this.CommandDispatch.Dispatch(command);
				if (commandReply == null)
				{
					commandReply = new CommandReply();
				}
				if (commandReply.SuccessStringValue == null || commandReply.SuccessStringValue == "")
				{
					commandReply.Success = true;
				}
				result = commandReply;
			}
			finally
			{
				this.AfterCommand(command, commandReply);
			}
			return result;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004940 File Offset: 0x00003940
		[Command("Open", false)]
		private CommandReply OpenCommand(Command command)
		{
			return this.PerformOpenCommand(command);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004949 File Offset: 0x00003949
		public virtual CommandReply PerformOpenCommand(Command command)
		{
			return new CommandReply();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004950 File Offset: 0x00003950
		[Command("Close", false)]
		private CommandReply CloseCommand(Command command)
		{
			return this.PerformCloseCommand(command);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004959 File Offset: 0x00003959
		public virtual CommandReply PerformCloseCommand(Command command)
		{
			return new CommandReply();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004960 File Offset: 0x00003960
		[Command("Initialize", false)]
		private CommandReply InitializeCommand(Command command)
		{
			return this.PerformInitializeCommand(command);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00004969 File Offset: 0x00003969
		protected virtual bool UsesDefaultModuleInfoRunTouchMessage
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000496C File Offset: 0x0000396C
		public virtual CommandReply PerformInitializeCommand(Command command)
		{
			if (this.UsesDefaultModuleInfoRunTouchMessage)
			{
				this.BroadcastModuleInfoRunTouch(string.Format("v{0}", this.ModuleExecutableVersion));
			}
			return new CommandReply();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004991 File Offset: 0x00003991
		[Obsolete("This method is no longer used to dispatch a CommandReply after handling a Command message.", false)]
		public virtual void SendSuccessReply(CommandReply toSend, Command toReplyTo)
		{
			toSend.Success = true;
			toSend.Command = toReplyTo;
			this.CommandReplyTrans.SendReply(toSend, toReplyTo);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000049B8 File Offset: 0x000039B8
		[Obsolete("This method is no longer used to dispatch a CommandReply after handling a Command message.", false)]
		public virtual void SendFailedCommandReply(Exception x, Command replyTo)
		{
			base.WriteIncident(Exceptions.FullStrackTrace(x));
			CommandReply commandReply = new CommandReply();
			commandReply.Command = replyTo;
			commandReply.Success = false;
			commandReply.Error = new DeviceError();
			commandReply.Error.ErrorLevel = ErrorLevel.Fatal;
			commandReply.Error.ErrorType = ErrorType.SoftwareFailure;
			commandReply.Error.ErrorText = x.Message;
			commandReply.Error.TimeStamp = DateTime.Now;
			commandReply.Error.StackTrace = new StructuredStackTrace(x);
			commandReply.Error.DueToMsg = replyTo;
			this.DeviceErrorTrans.SendReply(commandReply.Error, replyTo);
			this.CommandReplyTrans.SendReply(commandReply, replyTo);
			this.UpdateStatusOnFailedCommand(commandReply.Error);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004A88 File Offset: 0x00003A88
		protected void BroadcastModuleInfoRunTouch(string moduleInfo)
		{
			this.BroadcastRunTouch(new RunTouch
			{
				TouchType = "Module Information",
				Properties = 
				{
					{
						string.Format("{0} Module", base.Portal.ModuleName),
						moduleInfo
					}
				}
			});
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004ACE File Offset: 0x00003ACE
		protected virtual void BroadcastRunTouch(RunTouch runTouch)
		{
			if (runTouch == null)
			{
				throw new ArgumentNullException("runTouch");
			}
			runTouch.TimeStamp = DateTime.Now;
			this.RunTouchTrans.SendTo(runTouch, "*");
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004AFF File Offset: 0x00003AFF
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00004B07 File Offset: 0x00003B07
		public Waiter Waiter
		{
			get
			{
				return this._Waiter;
			}
			set
			{
				this._Waiter = value;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004B10 File Offset: 0x00003B10
		public virtual void Sleep(int msec)
		{
			this.Waiter.Wait(msec);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004B1E File Offset: 0x00003B1E
		public virtual void Wait(int maxWaitTimeInMs, ref bool untilThisIsTrue)
		{
			this.Waiter.Wait(maxWaitTimeInMs, ref untilThisIsTrue);
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004B2D File Offset: 0x00003B2D
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00004B35 File Offset: 0x00003B35
		public Status CurrentStatus
		{
			get
			{
				return this._CurrentStatus;
			}
			set
			{
				this._CurrentStatus = value;
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004B3E File Offset: 0x00003B3E
		public virtual void SendStatus()
		{
			this.CurrentStatus.Update = true;
			this.Status.Send(this.CurrentStatus);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004B62 File Offset: 0x00003B62
		protected virtual void UpdateStatusBeforeCommand(Command command)
		{
			this.CurrentStatus.CurrentCommand = command;
			this.CurrentStatus.CurrentError = null;
			this.CurrentStatus.Busy = true;
			this.SendStatus();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004B8E File Offset: 0x00003B8E
		protected virtual void UpdateStatusAfterCommand(Command command, CommandReply reply)
		{
			this.CurrentStatus.CurrentCommand = null;
			this.CurrentStatus.Busy = false;
			this.SendStatus();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004BAE File Offset: 0x00003BAE
		protected virtual void UpdateStatusOnFailedCommand(DeviceError error)
		{
			this.CurrentStatus.CurrentError = error;
			this.SendStatus();
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004BC2 File Offset: 0x00003BC2
		protected bool ShouldSimulate
		{
			get
			{
				return !base.Settings.HardwarePresentSpecified || !base.Settings.HardwarePresent;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004BE1 File Offset: 0x00003BE1
		protected virtual bool HandleAborts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004BE4 File Offset: 0x00003BE4
		[SILASInput("Abort", true)]
		private void Abort()
		{
			this.AbortReceived();
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004BEC File Offset: 0x00003BEC
		protected virtual void AbortReceived()
		{
			if (this.CurrentlyExecutingACommand && this.HandleAborts)
			{
				this.Waiter.FailWait(new CommandAbortedException("Command aborted."));
			}
		}

		// Token: 0x0400003E RID: 62
		[SILASOutput("Command Reply")]
		private Translation _CommandReplyTrans;

		// Token: 0x0400003F RID: 63
		[SILASOutput("Device Error")]
		private Translation _DeviceErrorTrans;

		// Token: 0x04000040 RID: 64
		[SILASOutput("Touch")]
		private Translation _TouchTrans;

		// Token: 0x04000041 RID: 65
		[SILASOutput("Run Touch")]
		private Translation _RunTouchTrans;

		// Token: 0x04000042 RID: 66
		[SILASOutput("Status")]
		private Translation _Status;

		// Token: 0x04000043 RID: 67
		[SILASOutput("Data")]
		private Translation _Data;

		// Token: 0x04000044 RID: 68
		private CommandDispatch CommandDispatch = new CommandDispatch();

		// Token: 0x04000045 RID: 69
		private readonly Version _ModuleExecutableVersion;

		// Token: 0x04000046 RID: 70
		protected bool _CurrentlyExecutingACommand;

		// Token: 0x04000047 RID: 71
		private Waiter _Waiter = new Waiter();

		// Token: 0x04000048 RID: 72
		private Status _CurrentStatus = new Status();
	}
}
