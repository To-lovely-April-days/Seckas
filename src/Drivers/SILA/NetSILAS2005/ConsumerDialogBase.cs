using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.SILAS2005
{
	// Token: 0x02000027 RID: 39
	public partial class ConsumerDialogBase : StandardDialogBase
	{
		// Token: 0x06000172 RID: 370 RVA: 0x00006D30 File Offset: 0x00005D30
		public ConsumerDialogBase()
		{
			this.InitializeComponent();
			this.OKCancelManager = new DialogButtonManager();
			((ISupportInitialize)this.OKCancelManager).BeginInit();
			this.OKCancelManager.Buttons.Add(this.btnOK);
			this.OKCancelManager.Buttons.Add(this.btnCancel);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000704A File Offset: 0x0000604A
		protected virtual void SetLocation(RunConfigDialog runConfig)
		{
			DialogLocationHelper.SetFormLocation(this, runConfig.Location, runConfig.UpperLeft);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000705E File Offset: 0x0000605E
		protected virtual void LoadSettings(RunConfigDialog runConfig)
		{
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007060 File Offset: 0x00006060
		protected virtual RunConfigReply SaveSettings()
		{
			return new RunConfigReply();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007067 File Offset: 0x00006067
		protected override void Configure()
		{
			this.Configure((RunConfigDialog)base.DialogEnvironment.DialogMessage);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000707F File Offset: 0x0000607F
		public virtual void Configure(RunConfigDialog runConfig)
		{
			this.SetLocation(runConfig);
			this.LoadSettings(runConfig);
			base.Show();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00007095 File Offset: 0x00006095
		private void ConsumerDialog_Load(object sender, EventArgs e)
		{
			((ISupportInitialize)this.OKCancelManager).EndInit();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000070A2 File Offset: 0x000060A2
		private void btnOK_Click(object sender, EventArgs e)
		{
			this.OKClick();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000070AC File Offset: 0x000060AC
		protected virtual void OKClick()
		{
			RunConfigReply reply;
			try
			{
				reply = this.SaveSettings();
			}
			catch (Exception x)
			{
				this.ShowSaveError(x);
				return;
			}
			base.Hide();
			base.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(reply));
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000070F4 File Offset: 0x000060F4
		protected virtual void ShowSaveError(Exception x)
		{
			MessageBox.Show(this, x.Message, base.DialogEnvironment.Portal.ModuleName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			UISettingException ex = x.GetBaseException() as UISettingException;
			if (ex != null && ex.ControlWithBadValue != null && ex.ControlWithBadValue.CanFocus)
			{
				ex.ControlWithBadValue.Focus();
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007151 File Offset: 0x00006151
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.CancelClick();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007159 File Offset: 0x00006159
		protected virtual void CancelClick()
		{
			base.Hide();
			base.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(null));
		}

		// Token: 0x04000082 RID: 130
		protected DialogButtonManager OKCancelManager;
	}
}
