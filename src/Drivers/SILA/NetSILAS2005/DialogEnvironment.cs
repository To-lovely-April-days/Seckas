using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000030 RID: 48
	public class DialogEnvironment
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00007EE5 File Offset: 0x00006EE5
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00007EED File Offset: 0x00006EED
		public SILASPortal Portal
		{
			get
			{
				return this._Portal;
			}
			set
			{
				this._Portal = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00007EF6 File Offset: 0x00006EF6
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00007EFE File Offset: 0x00006EFE
		protected DialogCompleteHandler DialogComplete
		{
			get
			{
				return this._DialogComplete;
			}
			set
			{
				this._DialogComplete = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00007F07 File Offset: 0x00006F07
		public bool WasDialogCompleted
		{
			get
			{
				return this._WasDialogCompleted;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007F0F File Offset: 0x00006F0F
		public void CompleteDialog(object sender, DialogCompleteArgs e)
		{
			if (this._DialogComplete != null)
			{
				this._DialogComplete(sender, e);
			}
			this._WasDialogCompleted = true;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007F2D File Offset: 0x00006F2D
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00007F35 File Offset: 0x00006F35
		public DialogMessage DialogMessage
		{
			get
			{
				return this._DialogMessage;
			}
			set
			{
				this._DialogMessage = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00007F3E File Offset: 0x00006F3E
		public BasicModuleSettings ModuleSettings
		{
			get
			{
				return this._ModuleSettings;
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007F46 File Offset: 0x00006F46
		public DialogEnvironment(SILASPortal portal, BasicModuleSettings moduleSettings, DialogCompleteHandler dialogComplete, DialogMessage dialogMessage)
		{
			this._Portal = portal;
			this._ModuleSettings = moduleSettings;
			this._DialogComplete = dialogComplete;
			this._DialogMessage = dialogMessage;
			this._WasDialogCompleted = false;
		}

		// Token: 0x0400009E RID: 158
		private SILASPortal _Portal;

		// Token: 0x0400009F RID: 159
		private DialogCompleteHandler _DialogComplete;

		// Token: 0x040000A0 RID: 160
		private bool _WasDialogCompleted;

		// Token: 0x040000A1 RID: 161
		private DialogMessage _DialogMessage;

		// Token: 0x040000A2 RID: 162
		private BasicModuleSettings _ModuleSettings;
	}
}
