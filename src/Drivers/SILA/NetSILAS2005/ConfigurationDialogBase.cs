using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
namespace Sagian.SILAS2005
{
	// Token: 0x0200001F RID: 31
	public partial class ConfigurationDialogBase : StandardDialogBase
	{
		// Token: 0x06000133 RID: 307 RVA: 0x00006150 File Offset: 0x00005150
		public ConfigurationDialogBase()
		{
			this.InitializeComponent();
			this.OKCancelManager = new DialogButtonManager();
			((ISupportInitialize)this.OKCancelManager).BeginInit();
			this.OKCancelManager.Buttons.Add(this.btnOK);
			this.OKCancelManager.Buttons.Add(this.btnCancel);
			if (base.GetType() == typeof(ConfigurationDialogBase))
			{
				//this.lblNoOptions = new Label();
				//this.pnlConfigArea.Controls.Add(this.lblNoOptions);
				//this.lblNoOptions.Location = new Point(16, 20);
				//this.lblNoOptions.Name = "lblNoOptions";
				//this.lblNoOptions.Size = new Size(260, 27);
				//this.lblNoOptions.TabIndex = 0;
				//this.lblNoOptions.Text = "There are no options to configure for this module.";
			}
			this.Loader.AddHandlers(this);
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00006545 File Offset: 0x00005545
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0000654D File Offset: 0x0000554D
		private ConfigurationDialogBase.ConfigurationDialogLoader Loader
		{
			get
			{
				return this._Loader;
			}
			set
			{
				this._Loader = value;
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00006558 File Offset: 0x00005558
		protected virtual void SetTitlebarText(ConfigurationDialog config)
		{
			string moduleName = base.DialogEnvironment.Portal.ModuleName;
			//this.Text = string.Format("{0} Options Configuration", moduleName);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006587 File Offset: 0x00005587
		protected virtual void SetLocation(ConfigurationDialog config)
		{
			//DialogLocationHelper.SetFormLocation(this, config.Location, config.UpperLeft);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000659B File Offset: 0x0000559B
		protected virtual void LoadSettings(ConfigurationDialog config)
		{
			this.SettingsPriorToDialog = new StructuredMessage();
			KeeperData.LoadModuleData(base.DialogEnvironment.Portal, "", this.SettingsPriorToDialog);
			this.Loader.LoadSettings(this.SettingsPriorToDialog);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000065D8 File Offset: 0x000055D8
		protected virtual void SaveSettings()
		{
			StructuredMessage structuredMessage = new StructuredMessage();
			KeeperData.LoadModuleData(base.DialogEnvironment.Portal, "", structuredMessage);
			this.Loader.SaveSettings(structuredMessage);
			KeeperData.MergeModuleData(base.DialogEnvironment.Portal, "", structuredMessage);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006624 File Offset: 0x00005624
		protected override void Configure()
		{
			this.Configure((ConfigurationDialog)base.DialogEnvironment.DialogMessage);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000663C File Offset: 0x0000563C
		public virtual void Configure(ConfigurationDialog config)
		{
			this.SetTitlebarText(config);
			this.SetLocation(config);
			this.LoadSettings(config);
			//base.Show();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006659 File Offset: 0x00005659
		protected void Dialog_Load(object sender, EventArgs e)
		{
			((ISupportInitialize)this.OKCancelManager).EndInit();
			//if (base.DesignMode)
			//{
			//	base.Controls.Remove(this.lblNoOptions);
			//	this.lblNoOptions.Dispose();
			//	this.lblNoOptions = null;
			//}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00006691 File Offset: 0x00005691
		protected virtual void SendKeeperInfoChanged()
		{
			KeeperInfoChanged.SendKeeperInfoChanged(base.DialogEnvironment.Portal);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000066A4 File Offset: 0x000056A4
		protected virtual void ShowSaveError(Exception x)
		{
			//MessageBox.Show(this, x.Message, base.DialogEnvironment.Portal.ModuleName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			UISettingException ex = x.GetBaseException() as UISettingException;
			if (ex != null && ex.ControlWithBadValue != null && ex.ControlWithBadValue.CanFocus)
			{
				ex.ControlWithBadValue.Focus();
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006701 File Offset: 0x00005701
		protected void btnOK_Click(object sender, EventArgs e)
		{
			this.OKClick();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000670C File Offset: 0x0000570C
		protected virtual void OKClick()
		{
			try
			{
				this.SaveSettings();
			}
			catch (Exception x)
			{
				this.ShowSaveError(x);
				return;
			}
			this.SendKeeperInfoChanged();
			//base.Hide();
			base.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(new ConfigurationDialogReply()));
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006760 File Offset: 0x00005760
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			this.CancelClick();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006768 File Offset: 0x00005768
		protected virtual void CancelClick()
		{
			//base.Hide();
			base.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(null));
		}

		// Token: 0x0400006A RID: 106
		private ConfigurationDialogBase.ConfigurationDialogLoader _Loader = new ConfigurationDialogBase.ConfigurationDialogLoader();

		// Token: 0x0400006B RID: 107
		private DialogButtonManager OKCancelManager;

		// Token: 0x0400006C RID: 108
		//private Label lblNoOptions;

		// Token: 0x0400006D RID: 109
		protected StructuredMessage SettingsPriorToDialog;

		// Token: 0x02000020 RID: 32
		private class ConfigurationDialogLoader
		{
			// Token: 0x06000145 RID: 325 RVA: 0x00006782 File Offset: 0x00005782
			public void AddHandlers(object on)
			{
				this.Dispatcher.AddHandlers(on);
			}

			// Token: 0x06000146 RID: 326 RVA: 0x00006790 File Offset: 0x00005790
			public bool LoadSettings(StructuredMessage from)
			{
				bool result;
				MethodInfo methodInfo;
				object[] array;
				this.Dispatcher.Dispatch(from, "Load", out result, out methodInfo, out array);
				return result;
			}

			// Token: 0x06000147 RID: 327 RVA: 0x000067BC File Offset: 0x000057BC
			public bool SaveSettings(StructuredMessage to)
			{
				bool flag;
				MethodInfo info;
				object[] parms;
				this.Dispatcher.Dispatch(to, "Save", out flag, out info, out parms);
				if (flag)
				{
					SILASMessage silasmessage = to;
					MessageHandlerInvocation.MarshalParamsBack(info, parms, silasmessage);
					StructuredMessage.Load(to, silasmessage, null);
					return true;
				}
				return false;
			}

			// Token: 0x0400006E RID: 110
			private NamedDispatch Dispatcher = new NamedDispatch(typeof(ConfigurationDialogBase.LoadOrSaveAttribute));
		}

		// Token: 0x02000021 RID: 33
		[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
		public class LoadOrSaveAttribute : NamedDispatchAttribute
		{
			// Token: 0x06000149 RID: 329 RVA: 0x00006820 File Offset: 0x00005820
			internal LoadOrSaveAttribute(string type) : base(type)
			{
			}
		}

		// Token: 0x02000022 RID: 34
		[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
		public class LoadAttribute : ConfigurationDialogBase.LoadOrSaveAttribute
		{
			// Token: 0x0600014A RID: 330 RVA: 0x00006829 File Offset: 0x00005829
			public LoadAttribute() : base("Load")
			{
			}
		}

		// Token: 0x02000023 RID: 35
		[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
		public class SaveAttribute : ConfigurationDialogBase.LoadOrSaveAttribute
		{
			// Token: 0x0600014B RID: 331 RVA: 0x00006836 File Offset: 0x00005836
			public SaveAttribute() : base("Save")
			{
			}
		}
	}
}
