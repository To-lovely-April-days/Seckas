using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using Sagian.SILAS2005.ProtocolList;

namespace Sagian.SILAS2005
{
	// Token: 0x02000003 RID: 3
	public partial class ActionConfigDialogBase : StandardDialogBase
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000021A8 File Offset: 0x000011A8
		public ActionConfigDialogBase()
		{
			this.InitializeComponent();
			this.SetSystemDependentColors();
			this.DialogButtonManager = new DialogButtonManager();
			((ISupportInitialize)this.DialogButtonManager).BeginInit();
			this.DialogButtonManager.Alignment = StringAlignment.Center;
			this.DialogButtonManager.Margins = new Point(10, 6);
			this._UsageMode = ActionConfigUsageMode.Uncertain;
			this.UpdateDialogButtons();
			this.Saver.AddHandlers(this);
			this.Loader.AddHandlers(this);
			this._ProtocolListSupport = this.CreateProtocolListHandler();
			this.PLActionConfigUserAction.UpdateTimeEstimateHandler += this.PLActionConfigUserAction_UpdateTimeEstimateHandler;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002265 File Offset: 0x00001265
		protected virtual ISupportProtocolListHandling CreateProtocolListHandler()
		{
			return new StandardSupportProtocolListHandling();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002C8C File Offset: 0x00001C8C
		//protected override void OnSystemColorsChanged(EventArgs e)
		//{
		//	this.SetSystemDependentColors();
		//	//base.OnSystemColorsChanged(e);
		//}

		// Token: 0x0600000F RID: 15 RVA: 0x00002C9C File Offset: 0x00001C9C
		protected virtual void SetSystemDependentColors()
		{
			Color color = SystemColors.ActiveCaption;
			if (color.GetBrightness() <= 0.47f)
			{
				//color = ControlPaint.Light(color, 0.95f);
			}
			else
			{
				//color = ControlPaint.Dark(color, 0.2f);
			}
			Color white = Color.White;
			Color color2 = (color.GetBrightness() <= 0.25f) ? Color.White : Color.Black;
			Color borderColor = color;
			Color color3 = SystemColors.Control;
			//color3 = ControlPaint.Light(color3, 0.5f);
			this.xpnlConfiguration.BorderColor = borderColor;
			this.xpnlConfiguration.HeaderColorLeft = white;
			this.xpnlConfiguration.HeaderColorRight = color;
			this.xpnlConfiguration.HeaderTextColor = color2;
			this.xpnlConfiguration.HeaderTextHighlightColor = color2;
			//this.xpnlConfiguration.BodyColor = color3;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002D58 File Offset: 0x00001D58
		protected virtual void SetLocation(ActionConfig config)
		{
			//DialogLocationHelper.SetFormLocation(this, config.Location, config.UpperLeft);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002D6C File Offset: 0x00001D6C
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002D74 File Offset: 0x00001D74
		protected DialogButtonManager DialogButtonManager
		{
			get
			{
				return this._OKCancelManager;
			}
			set
			{
				this._OKCancelManager = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002D7D File Offset: 0x00001D7D
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002D85 File Offset: 0x00001D85
		public Translation ShowConfigurationDialog
		{
			get
			{
				return this._ShowConfigurationDialog;
			}
			set
			{
				this._ShowConfigurationDialog = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002D8E File Offset: 0x00001D8E
		private ActionConfigDialogBase.ActionConfigLoader Loader
		{
			get
			{
				return this._Loader;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002D96 File Offset: 0x00001D96
		private ActionConfigDialogBase.ActionConfigSaver Saver
		{
			get
			{
				return this._Saver;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002DA0 File Offset: 0x00001DA0
		protected virtual ArrayList FindCommandHandlers()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in DeviceModule.GetActiveParts())
			{
				if (obj is CommandHandler)
				{
					arrayList.Add(obj.GetType());
				}
			}
			return arrayList;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002E08 File Offset: 0x00001E08
		protected string CommandNameToActionConfigCommandText(string commandName)
		{
			string text = (string)this.CommandNameMap[commandName];
			if (text == null)
			{
				return "";
			}
			return text;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002E34 File Offset: 0x00001E34
		protected string ActionConfigCommandTextToCommandName(string actionConfigText)
		{
			int num = this.CommandNameMap.IndexOfValue(actionConfigText);
			if (num == -1)
			{
				return "";
			}
			return this.CommandNameMap.GetKey(num).ToString();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E6C File Offset: 0x00001E6C
		protected CommandAttribute[] GetCommandAttributes()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.FindCommandHandlers())
			{
				Type fromType = (Type)obj;
				arrayList.AddRange(CommandDispatch.GetCommands(fromType));
			}
			arrayList.Sort();
			return (CommandAttribute[])arrayList.ToArray(typeof(CommandAttribute));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002EEC File Offset: 0x00001EEC
		private string AddCommandsToCommandCombo(bool includeNonUICommands)
		{
			this.cmbCommands.Items.Clear();
			this.CommandNameMap.Clear();
			string result = "";
			foreach (CommandAttribute commandAttribute in this.GetCommandAttributes())
			{
				if (commandAttribute.ActionConfigCommand || includeNonUICommands)
				{
					if (this.CommandNameMap.ContainsValue(commandAttribute.ActionConfigCommandText) && !this.CommandNameMap.ContainsValue(commandAttribute.CommandName))
					{
						commandAttribute.ActionConfigCommandText = commandAttribute.CommandName;
					}
					this.CommandNameMap.Add(commandAttribute.CommandName, commandAttribute.ActionConfigCommandText);
					this.cmbCommands.Items.Add(commandAttribute.ActionConfigCommandText);
					if (commandAttribute.DefaultCommand)
					{
						result = commandAttribute.ActionConfigCommandText;
					}
				}
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002FB4 File Offset: 0x00001FB4
		protected virtual void PopulateCommandCombo(ActionConfig config)
		{
			string text = this.AddCommandsToCommandCombo(false);
			if (this.cmbCommands.Items.Count == 0)
			{
				text = this.AddCommandsToCommandCombo(true);
			}
			if (text == "")
			{
				if (this.cmbCommands.Items.Count > 0)
				{
					this.cmbCommands.SelectedIndex = 0;
					text = this.cmbCommands.Items[0].ToString();
				}
			}
			else
			{
				this.cmbCommands.SelectedIndex = this.cmbCommands.Items.IndexOf(text);
			}
			this.lblSingleCommand.Text = text;
			bool flag = this.cmbCommands.Items.Count > 1;
			this.cmbCommands.Visible = flag;
			this.lblSingleCommand.Visible = !flag;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000307F File Offset: 0x0000207F
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00003087 File Offset: 0x00002087
		public bool LoadingSettings
		{
			get
			{
				return this._LoadingSettings;
			}
			set
			{
				this._LoadingSettings = value;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003090 File Offset: 0x00002090
		protected virtual bool DoesActionConfigNeedDefaultCommand(ActionConfig config)
		{
			return config.Command == null || config.Command.CommandName == "";
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000030B8 File Offset: 0x000020B8
		protected virtual void LoadDefaultCommand(ActionConfig config)
		{
			config.Command = new Command();
			string text = "";
			foreach (CommandAttribute commandAttribute in this.GetCommandAttributes())
			{
				if (commandAttribute.DefaultCommand)
				{
					text = commandAttribute.CommandName;
					break;
				}
				if (text == "" && commandAttribute.ActionConfigCommand)
				{
					text = commandAttribute.CommandName;
				}
			}
			config.Command.CommandName = text;
			config.Command.Parameters.Time = (int)this.GetTimeEstimateOfCommand(text).TotalMilliseconds;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003149 File Offset: 0x00002149
		protected virtual void LoadSettings(ActionConfig config)
		{
			if (this.DoesActionConfigNeedDefaultCommand(config))
			{
				this.LoadDefaultCommand(config);
			}
			this.LoadStandardSettings(config);
			this.LoadCustomSettings(config);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003169 File Offset: 0x00002169
		protected virtual void ShowModuleOptions()
		{
			this.ShowConfigurationDialog.Send(new ConfigurationDialog());
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003180 File Offset: 0x00002180
		protected virtual void LoadStandardSettings(ActionConfig config)
		{
			this.LoadUsageMode(config);
			this.LoadControllerName(config);
			this.LoadCommandName(config);
			this.LoadTimeEstimate(config);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000319E File Offset: 0x0000219E
		protected virtual void LoadCustomSettings(ActionConfig config)
		{
			if (!this.Loader.LoadSettings(config))
			{
				this.NoLoadCommandFunctionFound(config);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000031B5 File Offset: 0x000021B5
		protected virtual void NoLoadCommandFunctionFound(ActionConfig config)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000031B7 File Offset: 0x000021B7
		protected virtual void LoadControllerName(ActionConfig config)
		{
			this.ControllerName = config.Controller;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000031C5 File Offset: 0x000021C5
		protected virtual void LoadUsageMode(ActionConfig config)
		{
			this.UsageMode = config.UsageMode;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000031D4 File Offset: 0x000021D4
		protected virtual void LoadCommandName(ActionConfig config)
		{
			string text = this.CommandNameToActionConfigCommandText(config.Command.CommandName);
			if (text != "" && this.cmbCommands.Items.Contains(text))
			{
				this.cmbCommands.SelectedIndex = this.cmbCommands.Items.IndexOf(text);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003230 File Offset: 0x00002230
		protected virtual void LoadTimeEstimate(ActionConfig config)
		{
			CommandParameters parameters = config.Command.Parameters;
			TimeSpan actualTime;
			if (parameters.TimeIsProvided)
			{
				actualTime = new TimeSpan(0, 0, 0, 0, parameters.Time);
			}
			else
			{
				actualTime = new TimeSpan(0, 0, 0);
			}
			this.UpdateTimeEstimate(actualTime);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003275 File Offset: 0x00002275
		protected virtual ActionConfigReply MakeReply()
		{
			return new ActionConfigReply();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000327C File Offset: 0x0000227C
		protected virtual ActionConfigReply SaveSettings(bool needTimeEstimate)
		{
			ActionConfigReply actionConfigReply = this.MakeReply();
			this.SaveStandardSettings(actionConfigReply, needTimeEstimate);
			this.SaveCustomSettings(actionConfigReply);
			return actionConfigReply;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000032A0 File Offset: 0x000022A0
		protected virtual void SaveStandardSettings(ActionConfigReply reply, bool needTimeEstimate)
		{
			this.SaveCommandName(reply);
			this.SaveTimeEstimate(reply, needTimeEstimate);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000032B1 File Offset: 0x000022B1
		protected virtual void SaveCustomSettings(ActionConfigReply reply)
		{
			if (!this.Saver.SaveSettings(reply))
			{
				this.NoSaveCommandFunctionFound();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000032C7 File Offset: 0x000022C7
		protected virtual void NoSaveCommandFunctionFound()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000032CC File Offset: 0x000022CC
		protected virtual void SaveCommandName(ActionConfigReply reply)
		{
			string text = this.ActionConfigCommandTextToCommandName(this.cmbCommands.Text);
			if (text == "")
			{
				reply.Command.CommandName = this.cmbCommands.Text;
				return;
			}
			reply.Command.CommandName = text;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000331C File Offset: 0x0000231C
		protected virtual int GetTimeEstimateFromEditBox(bool needTimeEstimate)
		{
			if (this.edtTimeEstimate.Text == "")
			{
				if (needTimeEstimate)
				{
					throw new UISettingException("You must provide a time estimate.", this.edtTimeEstimate);
				}
				return 0;
			}
			else
			{
				double num;
				if (!double.TryParse(this.edtTimeEstimate.Text, NumberStyles.Integer, null, out num))
				{
					throw new UISettingException(string.Format("The time estimate must be a positive whole number;  \"{0}\" is not a valid value.", this.edtTimeEstimate.Text), this.edtTimeEstimate);
				}
				int num2 = (int)num;
				if (num2 < 0 || (num2 == 0 && needTimeEstimate))
				{
					throw new UISettingException(string.Format("The time estimate must be greater than zero;  {0} is not a valid value.", num2), this.edtTimeEstimate);
				}
				return num2;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000033B7 File Offset: 0x000023B7
		protected virtual void SaveTimeEstimate(ActionConfigReply reply, bool needTimeEstimate)
		{
			reply.Time = this.GetTimeEstimateFromEditBox(needTimeEstimate);
			reply.Command.Parameters.Time = reply.Time * 1000;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000033E2 File Offset: 0x000023E2
		protected override void Configure()
		{
			TranslationBinder.PermanentBind(this, base.DialogEnvironment.Portal);
			this.Configure((ActionConfig)base.DialogEnvironment.DialogMessage);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000340C File Offset: 0x0000240C
		protected virtual void SetTitlebarText()
		{
			string moduleName = base.DialogEnvironment.Portal.ModuleName;
			string text = this.cmbCommands.Text;
			if (text == "")
			{
				//this.Text = moduleName;
				return;
			}
			//this.Text = string.Format("{0} - {1}", moduleName, text);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003460 File Offset: 0x00002460
		public virtual void Configure(ActionConfig config)
		{
			this.SetLocation(config);
			this.LoadingSettings = true;
			try
			{
				this.PopulateCommandCombo(config);
				this.SetupAutomaticProtocolListHandling();
				this.LoadSettings(config);
				this.SetTitlebarText();
			}
			finally
			{
				this.LoadingSettings = false;
			}
			//base.Show();
			this.PLActionConfigUserAction.HookTimingEvents();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000034C0 File Offset: 0x000024C0
		protected override void AfterExecuteQueryCommand(Command cmd, bool showDialog, CommandReply cr)
		{
			this.PLActionConfigUserAction.AfterExecuteQueryCommand(cmd, showDialog, cr);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000034D0 File Offset: 0x000024D0
		protected virtual void SetupAutomaticProtocolListHandling()
		{
			this.PLActionConfigUserAction.SetPortal(base.DialogEnvironment.Portal);
			this.RegisterProtocolLists(this.PLRegisterLists);
			this.PLActionConfigUserAction.UpdateAllLists();
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000034FF File Offset: 0x000024FF
		protected IProtocolListActionConfigUserAction PLActionConfigUserAction
		{
			get
			{
				return this._ProtocolListSupport as IProtocolListActionConfigUserAction;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000350C File Offset: 0x0000250C
		protected IRegisterLists PLRegisterLists
		{
			get
			{
				return this._ProtocolListSupport as IRegisterLists;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003519 File Offset: 0x00002519
		protected virtual void RegisterProtocolLists(IRegisterLists registerProtocolLists)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000351B File Offset: 0x0000251B
		private void PLActionConfigUserAction_UpdateTimeEstimateHandler(object sender, UpdateTimeEstimateArgs e)
		{
			this.UpdateTimeEstimate(e.Time);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003529 File Offset: 0x00002529
		protected void Dialog_Load(object sender, EventArgs e)
		{
			((ISupportInitialize)this.DialogButtonManager).EndInit();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003536 File Offset: 0x00002536
		protected void btnOK_Click(object sender, EventArgs e)
		{
			this.OnOKClick();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003540 File Offset: 0x00002540
		protected virtual bool OnOKClick()
		{
			ActionConfigReply reply;
			try
			{
				reply = this.SaveSettings(true);
				this.NeedTimeEstimate();
			}
			catch (Exception x)
			{
				this.ShowSaveError(x);
				return false;
			}
			this.PLActionConfigUserAction.OKClickSuccess(reply);
			//base.Hide();
			base.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(reply));
			return true;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000035A0 File Offset: 0x000025A0
		protected virtual void NeedTimeEstimate()
		{
			if (this.edtTimeEstimate.Text == "0" || this.edtTimeEstimate.Text == "")
			{
				throw new UISettingException("You must provide a time estimate.", this.edtTimeEstimate);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000035EC File Offset: 0x000025EC
		protected virtual void ShowSaveError(Exception x)
		{
			//MessageBox.Show(this, x.Message, base.DialogEnvironment.Portal.ModuleName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			UISettingException ex = x.GetBaseException() as UISettingException;
			if (ex != null && ex.ControlWithBadValue != null && ex.ControlWithBadValue.CanFocus)
			{
				ex.ControlWithBadValue.Focus();
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003649 File Offset: 0x00002649
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.CancelClick();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003651 File Offset: 0x00002651
		protected virtual void CancelClick()
		{
			//base.Hide();
			base.DialogEnvironment.CompleteDialog(this, new DialogCompleteArgs(null));
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000366B File Offset: 0x0000266B
		private void btnExecute_Click(object sender, EventArgs e)
		{
			this.ExecuteClick();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003674 File Offset: 0x00002674
		protected virtual bool ExecuteClick()
		{
			ActionConfigReply actionConfigReply;
			try
			{
				actionConfigReply = this.SaveSettings(false);
			}
			catch (Exception x)
			{
				this.ShowSaveError(x);
				return false;
			}
			CommandExecutor newCommandExecutor = this.GetNewCommandExecutor(actionConfigReply.Command);
			if (newCommandExecutor != null)
			{
				try
				{
					CommandReply commandReply = newCommandExecutor.Execute(true, true);
					if (commandReply == null)
					{
						throw new Exception("Command failed: unexpected error.");
					}
					if (commandReply.Success)
					{
						this.ShowCommandCompleted(commandReply);
						this.PLActionConfigUserAction.ExecuteCommandSuccess(commandReply, newCommandExecutor.ActualCommandTime);
						this.UpdateTimeEstimateFromCommandExecution(commandReply, newCommandExecutor.ActualCommandTime);
						return true;
					}
					this.ShowCommandFailed(commandReply);
				}
				catch (Exception ex)
				{
					//MessageBox.Show(this, ex.Message);
					return false;
				}
			}
			return false;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003730 File Offset: 0x00002730
		protected virtual void UpdateTimeEstimateFromCommandExecution(CommandReply reply, TimeSpan actualTime)
		{
			actualTime = ((actualTime.TotalMilliseconds >= 1000.0) ? actualTime : new TimeSpan(0, 0, 1));
			this.UpdateTimeEstimate(actualTime);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003758 File Offset: 0x00002758
		protected virtual void UpdateTimeEstimate(TimeSpan actualTime)
		{
			int val = (int)Math.Ceiling(actualTime.TotalSeconds);
			this.edtTimeEstimate.Text = Math.Max(0, val).ToString();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000378D File Offset: 0x0000278D
		protected virtual void ShowCommandCompleted(CommandReply reply)
		{
			//MessageBox.Show("Command complete.", base.DialogEnvironment.Portal.ModuleName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000037AD File Offset: 0x000027AD
		protected virtual void ShowCommandFailed(CommandReply reply)
		{
			//MessageBox.Show("Command failed: " + reply.Error.ErrorText, base.DialogEnvironment.Portal.ModuleName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000037DD File Offset: 0x000027DD
		protected virtual void SelectedCommandChanged()
		{
			this.SetTitlebarText();
			this.UpdateCommandTimeEstimate();
			this.PLActionConfigUserAction.SelectedCommandChanged(this.cmbCommands.Text);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003804 File Offset: 0x00002804
		protected TimeSpan GetTimeEstimateOfCommand(string commandName)
		{
			int val = 0;
			SILASMessage silasmessage = base.DialogEnvironment.ModuleSettings;
			SILASMessage message = silasmessage.GetMessage(new string[]
			{
				"Configuration",
				"TimeEstimates",
				"CommandDefaultsInMs"
			});
			if (message != null)
			{
				string text = this.cmbCommands.Text;
				if (message.ContainsValue(text))
				{
					string s = message[text, "0"];
					double num;
					if (!double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						num = 0.0;
					}
					val = (int)num;
				}
			}
			return new TimeSpan(0, 0, 0, 0, Math.Max(0, val));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000038A6 File Offset: 0x000028A6
		protected virtual void UpdateCommandTimeEstimate()
		{
			this.UpdateTimeEstimate(this.GetTimeEstimateOfCommand(this.cmbCommands.Text));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000038BF File Offset: 0x000028BF
		private void cmbCommands_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SelectedCommandChanged();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000038C7 File Offset: 0x000028C7
		private void btnManualControlClose_Click(object sender, EventArgs e)
		{
			this.ManualControlCloseClick();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000038CF File Offset: 0x000028CF
		protected virtual void ManualControlCloseClick()
		{
			this.CancelClick();
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000038D7 File Offset: 0x000028D7
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000038DF File Offset: 0x000028DF
		public string ControllerName
		{
			get
			{
				return this._ControllerName;
			}
			set
			{
				this._ControllerName = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000038E8 File Offset: 0x000028E8
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000038F0 File Offset: 0x000028F0
		public ActionConfigUsageMode UsageMode
		{
			get
			{
				return this._UsageMode;
			}
			set
			{
				if (this._UsageMode != value)
				{
					this._UsageMode = value;
					this.OnUsageModeChanged();
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003908 File Offset: 0x00002908
		protected virtual void OnUsageModeChanged()
		{
			this.UpdateDialogButtons();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003910 File Offset: 0x00002910
		protected void UpdateDialogButtons()
		{
			this.DialogButtonManager.Buttons.Clear();
			switch (this.UsageMode)
			{
			case ActionConfigUsageMode.ManualControlOnly:
				this.btnOK.Visible = false;
				this.btnCancel.Visible = false;
				this.btnManualControlClose.Visible = true;
				//base.AcceptButton = this.btnManualControlClose;
				//base.CancelButton = this.btnManualControlClose;
				this.DialogButtonManager.Buttons.Add(this.btnManualControlClose);
				goto IL_EA;
			}
			this.btnOK.Visible = true;
			this.btnCancel.Visible = true;
			this.btnManualControlClose.Visible = false;
			//base.AcceptButton = this.btnOK;
			//base.CancelButton = this.btnCancel;
			this.DialogButtonManager.Buttons.Add(this.btnOK);
			this.DialogButtonManager.Buttons.Add(this.btnCancel);
			IL_EA:
			this.DialogButtonManager.PerformLayout();
		}

		// Token: 0x04000003 RID: 3
		private const string ERR_TIME_ESTIMATE_TOO_LOW = "The time estimate must be greater than zero;  {0} is not a valid value.";

		// Token: 0x04000004 RID: 4
		private const string ERR_BAD_TIME_ESTIMATE = "The time estimate must be a positive whole number;  \"{0}\" is not a valid value.";

		// Token: 0x04000005 RID: 5
		private const string ERR_NO_TIME_ESTIMATE = "You must provide a time estimate.";

		// Token: 0x04000014 RID: 20
		private DialogButtonManager _OKCancelManager;

		// Token: 0x04000015 RID: 21
		[SILASOutput("Configuration Dialog")]
		private Translation _ShowConfigurationDialog;

		// Token: 0x04000016 RID: 22
		private ActionConfigDialogBase.ActionConfigLoader _Loader = new ActionConfigDialogBase.ActionConfigLoader();

		// Token: 0x04000017 RID: 23
		private ActionConfigDialogBase.ActionConfigSaver _Saver = new ActionConfigDialogBase.ActionConfigSaver();

		// Token: 0x04000018 RID: 24
		private SortedList CommandNameMap = new SortedList();

		// Token: 0x04000019 RID: 25
		protected bool _LoadingSettings;

		// Token: 0x0400001A RID: 26
		private ISupportProtocolListHandling _ProtocolListSupport;

		// Token: 0x0400001B RID: 27
		private string _ControllerName;

		// Token: 0x0400001C RID: 28
		private ActionConfigUsageMode _UsageMode;

		// Token: 0x02000004 RID: 4
		private class ActionConfigLoader
		{
			// Token: 0x06000054 RID: 84 RVA: 0x00003A12 File Offset: 0x00002A12
			public void AddHandlers(object on)
			{
				this.Dispatcher.AddHandlers(on);
			}

			// Token: 0x06000055 RID: 85 RVA: 0x00003A20 File Offset: 0x00002A20
			public bool LoadSettings(ActionConfig config)
			{
				bool result;
				MethodInfo methodInfo;
				object[] array;
				this.Dispatcher.Dispatch(config.Command, config.Command.CommandName, out result, out methodInfo, out array);
				return result;
			}

			// Token: 0x0400001D RID: 29
			private NamedDispatch Dispatcher = new NamedDispatch(typeof(ActionConfigDialogBase.LoadCommandAttribute));
		}

		// Token: 0x02000005 RID: 5
		private class ActionConfigSaver
		{
			// Token: 0x06000057 RID: 87 RVA: 0x00003A73 File Offset: 0x00002A73
			public void AddHandlers(object on)
			{
				this.Dispatcher.AddHandlers(on);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00003A84 File Offset: 0x00002A84
			public bool SaveSettings(ActionConfigReply reply)
			{
				bool flag;
				MethodInfo info;
				object[] parms;
				this.Dispatcher.Dispatch(reply.Command, reply.Command.CommandName, out flag, out info, out parms);
				if (flag)
				{
					SILASMessage silasmessage = reply.Command;
					MessageHandlerInvocation.MarshalParamsBack(info, parms, silasmessage);
					reply.Command = (Command)silasmessage;
					return true;
				}
				return false;
			}

			// Token: 0x0400001E RID: 30
			private NamedDispatch Dispatcher = new NamedDispatch(typeof(ActionConfigDialogBase.SaveCommandAttribute));
		}

		// Token: 0x02000007 RID: 7
		[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
		public class LoadCommandAttribute : NamedDispatchAttribute
		{
			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600005E RID: 94 RVA: 0x00003B35 File Offset: 0x00002B35
			// (set) Token: 0x0600005F RID: 95 RVA: 0x00003B3D File Offset: 0x00002B3D
			public string CommandName
			{
				get
				{
					return base.Key;
				}
				set
				{
					base.Key = value;
				}
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00003B46 File Offset: 0x00002B46
			public LoadCommandAttribute(string commandName) : base(commandName)
			{
			}
		}

		// Token: 0x02000008 RID: 8
		[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
		public class SaveCommandAttribute : NamedDispatchAttribute
		{
			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000061 RID: 97 RVA: 0x00003B4F File Offset: 0x00002B4F
			// (set) Token: 0x06000062 RID: 98 RVA: 0x00003B57 File Offset: 0x00002B57
			public string CommandName
			{
				get
				{
					return base.Key;
				}
				set
				{
					base.Key = value;
				}
			}

			// Token: 0x06000063 RID: 99 RVA: 0x00003B60 File Offset: 0x00002B60
			public SaveCommandAttribute(string commandName) : base(commandName)
			{
			}
		}
	}
}
