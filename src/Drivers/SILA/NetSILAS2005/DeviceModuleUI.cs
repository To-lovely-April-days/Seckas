using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200002F RID: 47
	public class DeviceModuleUI : DeviceModulePart
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00007E12 File Offset: 0x00006E12
		public Translation ActionConfigReplyTrans
		{
			get
			{
				return this._ActionConfigReplyTrans;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00007E1A File Offset: 0x00006E1A
		public Translation ConfigurationDialogReplyTrans
		{
			get
			{
				return this._ConfigurationDialogReplyTrans;
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007E24 File Offset: 0x00006E24
		protected override void AfterInitialize()
		{
			base.AfterInitialize();
			//this.ActionConfigDialogHandler = new StandardDialogHandler(typeof(ActionConfigDialogBase), typeof(ActionConfigReply), this.ActionConfigReplyTrans, base.Portal);
			//this.ConfigurationDialogHandler = new StandardDialogHandler(typeof(ConfigurationDialogBase), typeof(ConfigurationDialogReply), this.ConfigurationDialogReplyTrans, base.Portal);
			this.LoadKeeperData();
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00007E93 File Offset: 0x00006E93
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00007E9B File Offset: 0x00006E9B
		protected StandardDialogHandler ActionConfigDialogHandler
		{
			get
			{
				return this._ActionConfigDialogHandler;
			}
			set
			{
				this._ActionConfigDialogHandler = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00007EA4 File Offset: 0x00006EA4
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00007EAC File Offset: 0x00006EAC
		protected StandardDialogHandler ConfigurationDialogHandler
		{
			get
			{
				return this._ConfigurationDialogHandler;
			}
			set
			{
				this._ConfigurationDialogHandler = value;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007EB5 File Offset: 0x00006EB5
		[SILASInput("Action Config", true)]
		public void ActionConfigDialog(ActionConfig dialogMessage)
		{
			this.ActionConfigDialogHandler.OnMessage(dialogMessage, base.Settings);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007EC9 File Offset: 0x00006EC9
		[SILASInput("Configuration Dialog", true)]
		public void ConfigurationDialogDialog(ConfigurationDialog dialogMessage)
		{
			this.ConfigurationDialogHandler.OnMessage(dialogMessage, base.Settings);
		}

		// Token: 0x0400009A RID: 154
		[SILASOutput("Action Config Reply")]
		private Translation _ActionConfigReplyTrans;

		// Token: 0x0400009B RID: 155
		[SILASOutput("Configuration Dialog Reply")]
		private Translation _ConfigurationDialogReplyTrans;

		// Token: 0x0400009C RID: 156
		private StandardDialogHandler _ActionConfigDialogHandler;

		// Token: 0x0400009D RID: 157
		private StandardDialogHandler _ConfigurationDialogHandler;
	}
}
