using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.SILAS2005
{
	// Token: 0x02000014 RID: 20
	public partial class CommandProgressDialog 
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x00004C36 File Offset: 0x00003C36
		public CommandProgressDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004C44 File Offset: 0x00003C44
		public void Initialize(CommandExecutor executor)
		{
			this._Executor = executor;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00004E9D File Offset: 0x00003E9D
		protected CommandExecutor Executor
		{
			get
			{
				return this._Executor;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004EA5 File Offset: 0x00003EA5
		private void CommandProgressDialog_Load(object sender, EventArgs e)
		{
			this.OnLoad();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004EAD File Offset: 0x00003EAD
		protected virtual void OnLoad()
		{
			if (!base.DesignMode)
			{
				this.Executor.SendCommand();
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004EC2 File Offset: 0x00003EC2
		private void btnAbort_Click(object sender, EventArgs e)
		{
			this.DoAbort();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004ECA File Offset: 0x00003ECA
		public virtual void DoAbort()
		{
			this.Executor.RequestAbort();
			//base.DialogResult = DialogResult.None;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004EDE File Offset: 0x00003EDE
		protected internal virtual void EndDialog()
		{
			//base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004EE7 File Offset: 0x00003EE7
		protected internal virtual void UpdateProgress(string text, int percent)
		{
			this.lblProgress.Text = text;
			this.ProgressBar.Value = percent;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004F04 File Offset: 0x00003F04
		protected internal virtual void UserCannotAbort()
		{
			this.btnAbort.Visible = false;
			base.ClientSize = new Size(base.ClientSize.Width, this.btnAbort.Top);
		}

		// Token: 0x0400004D RID: 77
		private CommandExecutor _Executor;
	}
}
