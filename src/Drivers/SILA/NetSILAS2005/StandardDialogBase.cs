using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000002 RID: 2
	public partial class StandardDialogBase
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public StandardDialogBase()
		{
			base.Activated += this.StandardDialogBase_Activated;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020F1 File Offset: 0x000010F1
		protected override void OnClosed(EventArgs e)
		{
			if (!this.DialogEnvironment.WasDialogCompleted)
			{
				this.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(null));
			}
			base.OnClosed(e);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002119 File Offset: 0x00001119
		public DialogEnvironment DialogEnvironment
		{
			get
			{
				return this._DialogEnvironment;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002121 File Offset: 0x00001121
		protected internal void Configure(DialogEnvironment environment)
		{
			this._DialogEnvironment = environment;
			this.Configure();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002130 File Offset: 0x00001130
		protected virtual void Configure()
		{
			this.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(new DialogReplyMessage()));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002148 File Offset: 0x00001148
		protected void StandardDialogBase_Activated(object sender, EventArgs e)
		{
			if (this.FirstTime)
			{
				this.FirstTime = false;
				base.BringToFront();
				base.Activate();
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002165 File Offset: 0x00001165
		protected virtual CommandExecutor GetNewCommandExecutor(Command cmd)
		{
			return new CommandExecutor(this._DialogEnvironment.Portal, cmd);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000217C File Offset: 0x0000117C
		protected CommandReply ExecuteQueryCommand(Command cmd, bool showDialog)
		{
			CommandExecutor newCommandExecutor = this.GetNewCommandExecutor(cmd);
			CommandReply commandReply = newCommandExecutor.Execute(showDialog, false);
			this.AfterExecuteQueryCommand(cmd, showDialog, commandReply);
			return commandReply;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021A4 File Offset: 0x000011A4
		protected virtual void AfterExecuteQueryCommand(Command cmd, bool showDialog, CommandReply cr)
		{
		}

		// Token: 0x04000001 RID: 1
		private DialogEnvironment _DialogEnvironment;

		// Token: 0x04000002 RID: 2
		private bool FirstTime = true;
	}
}
