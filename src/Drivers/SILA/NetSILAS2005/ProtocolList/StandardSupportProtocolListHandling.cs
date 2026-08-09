using System;
using System.Collections.Generic;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x0200009F RID: 159
	public class StandardSupportProtocolListHandling : ISupportProtocolListHandling, IRegisterLists, IProtocolListActionConfigUserAction
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0000CBFA File Offset: 0x0000BBFA
		public StandardSupportProtocolListHandling()
		{
			this._QueryCommandActions = new List<IQueryCommandAction>();
			this.QueryCommandActions.Clear();
			this._ExecutableProtocolActions = new List<IExecutableProtocolAction>();
			this.ExecutableProtocolActions.Clear();
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000CC2E File Offset: 0x0000BC2E
		protected SILASPortal Portal
		{
			get
			{
				return this._Portal;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0000CC36 File Offset: 0x0000BC36
		protected List<IQueryCommandAction> QueryCommandActions
		{
			get
			{
				return this._QueryCommandActions;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000CC3E File Offset: 0x0000BC3E
		protected List<IExecutableProtocolAction> ExecutableProtocolActions
		{
			get
			{
				return this._ExecutableProtocolActions;
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0000CC46 File Offset: 0x0000BC46
		void IProtocolListActionConfigUserAction.SetPortal(SILASPortal portal)
		{
			this._Portal = portal;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0000CC50 File Offset: 0x0000BC50
		void IProtocolListActionConfigUserAction.UpdateAllLists()
		{
			foreach (IExecutableProtocolAction executableProtocolAction in this.ExecutableProtocolActions)
			{
				executableProtocolAction.UpdateList();
			}
			foreach (IQueryCommandAction queryCommandAction in this.QueryCommandActions)
			{
				queryCommandAction.UpdateList();
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0000CCE4 File Offset: 0x0000BCE4
		void IProtocolListActionConfigUserAction.HookTimingEvents()
		{
			foreach (IExecutableProtocolAction executableProtocolAction in this.ExecutableProtocolActions)
			{
				executableProtocolAction.UIControl.NewProtocolSelected += this.UIControl_NewProtocolSelected;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000CD48 File Offset: 0x0000BD48
		void IProtocolListActionConfigUserAction.OKClickSuccess(ActionConfigReply reply)
		{
			foreach (IExecutableProtocolAction executableProtocolAction in this.ExecutableProtocolActions)
			{
				if (executableProtocolAction.CommandName == reply.Command.CommandName)
				{
					string currentProtocol = executableProtocolAction.UIControl.GetCurrentProtocol();
					TimeSpan newTimeEstimate = new TimeSpan(0, 0, 0, 0, reply.Command.Parameters.Time);
					executableProtocolAction.SetTimeEstimate(currentProtocol, newTimeEstimate);
					KeeperInfoChanged.SendKeeperInfoChanged(this.Portal, this.Portal.ModuleName, true);
					break;
				}
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0000CDF8 File Offset: 0x0000BDF8
		void IProtocolListActionConfigUserAction.SelectedCommandChanged(string newCommand)
		{
			foreach (IExecutableProtocolAction executableProtocolAction in this.ExecutableProtocolActions)
			{
				if (executableProtocolAction.CommandName == newCommand)
				{
					string currentProtocol = executableProtocolAction.UIControl.GetCurrentProtocol();
					TimeSpan timeEstimate = executableProtocolAction.GetTimeEstimate(currentProtocol);
					this.PerformTimeEstimateHandler(timeEstimate);
					break;
				}
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0000CE70 File Offset: 0x0000BE70
		void IProtocolListActionConfigUserAction.AfterExecuteQueryCommand(Command cmd, bool showDialog, CommandReply cr)
		{
			bool flag = false;
			foreach (IQueryCommandAction queryCommandAction in this.QueryCommandActions)
			{
				if (queryCommandAction.Go(cmd, showDialog, cr))
				{
					flag = true;
				}
			}
			if (flag)
			{
				KeeperInfoChanged.SendKeeperInfoChanged(this.Portal, this.Portal.ModuleName, true);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0000CEE8 File Offset: 0x0000BEE8
		void IProtocolListActionConfigUserAction.ExecuteCommandSuccess(CommandReply reply, TimeSpan newTime)
		{
			bool flag = false;
			foreach (IExecutableProtocolAction executableProtocolAction in this.ExecutableProtocolActions)
			{
				if (executableProtocolAction.CommandName == reply.Command.CommandName)
				{
					string currentProtocol = executableProtocolAction.UIControl.GetCurrentProtocol();
					if (executableProtocolAction.SetTimeEstimate(currentProtocol, newTime))
					{
						executableProtocolAction.UpdateList();
						flag = true;
					}
				}
			}
			if (flag)
			{
				KeeperInfoChanged.SendKeeperInfoChanged(this.Portal, this.Portal.ModuleName, true);
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0000CF88 File Offset: 0x0000BF88
		protected void PerformTimeEstimateHandler(TimeSpan newTimeEstimate)
		{
			if (this._TimeEstimateHandler != null)
			{
				this._TimeEstimateHandler(this, new UpdateTimeEstimateArgs(newTimeEstimate));
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060004A5 RID: 1189 RVA: 0x0000CFA4 File Offset: 0x0000BFA4
		// (remove) Token: 0x060004A6 RID: 1190 RVA: 0x0000CFBD File Offset: 0x0000BFBD
		event UpdateTimeEstimateHandler IProtocolListActionConfigUserAction.UpdateTimeEstimateHandler
		{
			add
			{
				this._TimeEstimateHandler = (UpdateTimeEstimateHandler)Delegate.Combine(this._TimeEstimateHandler, value);
			}
			remove
			{
				this._TimeEstimateHandler = (UpdateTimeEstimateHandler)Delegate.Remove(this._TimeEstimateHandler, value);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000CFD8 File Offset: 0x0000BFD8
		private void UIControl_NewProtocolSelected(object o, EventArgs e)
		{
			foreach (IExecutableProtocolAction executableProtocolAction in this.ExecutableProtocolActions)
			{
				if (executableProtocolAction.UIControl == o)
				{
					string currentProtocol = executableProtocolAction.UIControl.GetCurrentProtocol();
					TimeSpan timeEstimate = executableProtocolAction.GetTimeEstimate(currentProtocol);
					this.PerformTimeEstimateHandler(timeEstimate);
					break;
				}
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0000D04C File Offset: 0x0000C04C
		void IRegisterLists.RegisterExecutableList(IExecutableProtocolAction executeCommandAction)
		{
			this.ExecutableProtocolActions.Add(executeCommandAction);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000D05A File Offset: 0x0000C05A
		void IRegisterLists.RegisterQueryCommand(IQueryCommandAction queryCommandAction)
		{
			this.QueryCommandActions.Add(queryCommandAction);
		}

		// Token: 0x040001EC RID: 492
		private SILASPortal _Portal;

		// Token: 0x040001ED RID: 493
		private List<IQueryCommandAction> _QueryCommandActions;

		// Token: 0x040001EE RID: 494
		private List<IExecutableProtocolAction> _ExecutableProtocolActions;

		// Token: 0x040001EF RID: 495
		private UpdateTimeEstimateHandler _TimeEstimateHandler;
	}
}
