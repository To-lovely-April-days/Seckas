using System;
using System.Threading;
using System.Windows;

namespace Sagian.SILAS2005
{
	// Token: 0x02000010 RID: 16
	public abstract class DeviceModulePart
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000044F2 File Offset: 0x000034F2
		protected SILASPortal Portal
		{
			get
			{
				return this._Portal;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000044FA File Offset: 0x000034FA
		public void Initialize(SILASPortal portal)
		{
			//Application.ThreadException += this.HandleApplicationThreadException;
			this._Portal = new SILASPortal(portal);
			TranslationBinder.PermanentBind(this, this._Portal);
			this.AfterInitialize();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000452C File Offset: 0x0000352C
		protected virtual void AfterInitialize()
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000452E File Offset: 0x0000352E
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00004536 File Offset: 0x00003536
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000453F File Offset: 0x0000353F
		public Translation KeeperInfoChangedReplyTrans
		{
			get
			{
				return this._KeeperInfoChangedReplyTrans;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004548 File Offset: 0x00003548
		[SILASInput("Keeper Info Changed", true)]
		private void KeeperInfoChanged(SILASMessage kic)
		{
			try
			{
				this.LoadKeeperData();
			}
			finally
			{
				this.KeeperInfoChangedReplyTrans.SendReply(new SILASMessage(), kic);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004580 File Offset: 0x00003580
		protected virtual void LoadKeeperData()
		{
			KeeperData.LoadModuleData(this.Portal, "", this.Settings);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004598 File Offset: 0x00003598
		public void TraceLine(string text)
		{
			this.Portal.Incidents.WriteLine(text);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000045AB File Offset: 0x000035AB
		public void TraceLine(string text, params object[] formatParams)
		{
			this.Portal.Incidents.WriteLine(text, formatParams);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000045BF File Offset: 0x000035BF
		public void WriteIncident(string info)
		{
			this.Portal.Incidents.WriteIncident(info);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000045D4 File Offset: 0x000035D4
		protected virtual void HandleApplicationThreadException(object sender, ThreadExceptionEventArgs e)
		{
			try
			{
				this.Portal.Incidents.WriteExceptionIncident(e.Exception);
			}
			catch
			{
			}
			try
			{
				//MessageBox.Show(e.Exception.GetBaseException().Message, this.Portal.ModuleName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			catch
			{
			}
		}

		// Token: 0x0400003B RID: 59
		private SILASPortal _Portal;

		// Token: 0x0400003C RID: 60
		private BasicModuleSettings _Settings = new BasicModuleSettings();

		// Token: 0x0400003D RID: 61
		[SILASOutput("Keeper Info Changed Reply")]
		private Translation _KeeperInfoChangedReplyTrans;
	}
}
