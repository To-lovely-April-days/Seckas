namespace Sagian.SILAS2005
{
	// Token: 0x02000003 RID: 3
	public partial class ActionConfigDialogBase : global::Sagian.SILAS2005.StandardDialogBase
	{
		// Token: 0x0600000C RID: 12 RVA: 0x0000226C File Offset: 0x0000126C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
				this.PLActionConfigUserAction.UpdateTimeEstimateHandler -= new global::Sagian.SILAS2005.ProtocolList.UpdateTimeEstimateHandler(this.PLActionConfigUserAction_UpdateTimeEstimateHandler);
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022A4 File Offset: 0x000012A4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::Sagian.SILAS2005.ActionConfigDialogBase));
			this.edtTimeEstimate = new global::System.Windows.Forms.TextBox();
			this.lblTimeEstimateUnits = new global::System.Windows.Forms.Label();
			this.lblTimeEstimate = new global::System.Windows.Forms.Label();
			this.cmbCommands = new global::System.Windows.Forms.ComboBox();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnExecute = new global::System.Windows.Forms.Button();
			this.pbTimeEstimate = new global::System.Windows.Forms.PictureBox();
			this.xpnlConfiguration = new global::IntegratedSolutionsNet35.Controls.GradientHeaderXPPanel();
			this.lblNoOptionsToConfigure = new global::System.Windows.Forms.Label();
			this.lblSingleCommand = new global::System.Windows.Forms.Label();
			this.btnManualControlClose = new global::System.Windows.Forms.Button();
			this.lineDialogButtonDivider = new global::IntegratedSolutionsNet35.Controls.Line();
			((global::System.ComponentModel.ISupportInitialize)this.pbTimeEstimate).BeginInit();
			this.xpnlConfiguration.SuspendLayout();
			base.SuspendLayout();
			this.edtTimeEstimate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.edtTimeEstimate.Location = new global::System.Drawing.Point(167, 205);
			this.edtTimeEstimate.Name = "edtTimeEstimate";
			this.edtTimeEstimate.Size = new global::System.Drawing.Size(52, 21);
			this.edtTimeEstimate.TabIndex = 2;
			this.edtTimeEstimate.Text = "120";
			this.lblTimeEstimateUnits.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblTimeEstimateUnits.AutoSize = true;
			this.lblTimeEstimateUnits.Location = new global::System.Drawing.Point(225, 208);
			this.lblTimeEstimateUnits.Name = "lblTimeEstimateUnits";
			this.lblTimeEstimateUnits.Size = new global::System.Drawing.Size(50, 13);
			this.lblTimeEstimateUnits.TabIndex = 3;
			this.lblTimeEstimateUnits.Text = "seconds.";
			this.lblTimeEstimate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblTimeEstimate.AutoSize = true;
			this.lblTimeEstimate.Location = new global::System.Drawing.Point(24, 208);
			this.lblTimeEstimate.Name = "lblTimeEstimate";
			this.lblTimeEstimate.Size = new global::System.Drawing.Size(138, 13);
			this.lblTimeEstimate.TabIndex = 1;
			this.lblTimeEstimate.Text = "This will take approximately";
			this.cmbCommands.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbCommands.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCommands.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmbCommands.Items.AddRange(new object[]
			{
				"Read a plate",
				"Open the shuttle bay doors",
				"Close the shuttle bay doors",
				"Check communications with the device"
			});
			this.cmbCommands.Location = new global::System.Drawing.Point(58, 9);
			this.cmbCommands.Name = "cmbCommands";
			this.cmbCommands.Size = new global::System.Drawing.Size(305, 22);
			this.cmbCommands.TabIndex = 0;
			this.cmbCommands.SelectedIndexChanged += new global::System.EventHandler(this.cmbCommands_SelectedIndexChanged);
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(196, 252);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 8;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.Location = new global::System.Drawing.Point(112, 252);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(75, 23);
			this.btnOK.TabIndex = 6;
			this.btnOK.Text = "OK";
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.btnExecute.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnExecute.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnExecute.Image = global::Sagian.SILAS2005.Properties.Resources.media_play_green;
			this.btnExecute.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btnExecute.Location = new global::System.Drawing.Point(300, 205);
			this.btnExecute.Name = "btnExecute";
			this.btnExecute.Size = new global::System.Drawing.Size(75, 23);
			this.btnExecute.TabIndex = 4;
			this.btnExecute.Text = "Run Now ";
			this.btnExecute.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.btnExecute.Click += new global::System.EventHandler(this.btnExecute_Click);
			this.pbTimeEstimate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.pbTimeEstimate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pbTimeEstimate.Image");
			this.pbTimeEstimate.Location = new global::System.Drawing.Point(7, 207);
			this.pbTimeEstimate.Name = "pbTimeEstimate";
			this.pbTimeEstimate.Size = new global::System.Drawing.Size(16, 16);
			this.pbTimeEstimate.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.pbTimeEstimate.TabIndex = 27;
			this.pbTimeEstimate.TabStop = false;
			this.xpnlConfiguration.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.xpnlConfiguration.BackColor = global::System.Drawing.Color.FromArgb(245, 245, 240);
			this.xpnlConfiguration.BodyColor = global::System.Drawing.Color.FromArgb(245, 245, 240);
			this.xpnlConfiguration.BorderColor = global::System.Drawing.Color.LightSteelBlue;
			this.xpnlConfiguration.Collapsible = false;
			this.xpnlConfiguration.Controls.Add(this.lblNoOptionsToConfigure);
			this.xpnlConfiguration.Controls.Add(this.cmbCommands);
			this.xpnlConfiguration.Controls.Add(this.lblSingleCommand);
			this.xpnlConfiguration.HeaderColorAngle = 90f;
			this.xpnlConfiguration.HeaderColorRight = global::System.Drawing.Color.LightSteelBlue;
			this.xpnlConfiguration.HeaderFont = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold);
			this.xpnlConfiguration.HeaderHeight = 40;
			this.xpnlConfiguration.HeaderTextColor = global::System.Drawing.SystemColors.ControlText;
			this.xpnlConfiguration.HeaderTextHighlightColor = global::System.Drawing.SystemColors.ControlText;
			this.xpnlConfiguration.Location = new global::System.Drawing.Point(7, 8);
			this.xpnlConfiguration.Name = "xpnlConfiguration";
			this.xpnlConfiguration.Size = new global::System.Drawing.Size(370, 187);
			this.xpnlConfiguration.TabIndex = 0;
			this.xpnlConfiguration.Text = "Action:";
			this.lblNoOptionsToConfigure.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.lblNoOptionsToConfigure.AutoSize = true;
			this.lblNoOptionsToConfigure.Location = new global::System.Drawing.Point(61, 101);
			this.lblNoOptionsToConfigure.Name = "lblNoOptionsToConfigure";
			this.lblNoOptionsToConfigure.Size = new global::System.Drawing.Size(241, 13);
			this.lblNoOptionsToConfigure.TabIndex = 1;
			this.lblNoOptionsToConfigure.Text = "There are no options to configure for this action.";
			this.lblSingleCommand.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblSingleCommand.BackColor = global::System.Drawing.Color.Transparent;
			this.lblSingleCommand.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblSingleCommand.Location = new global::System.Drawing.Point(60, 12);
			this.lblSingleCommand.Name = "lblSingleCommand";
			this.lblSingleCommand.Size = new global::System.Drawing.Size(296, 18);
			this.lblSingleCommand.TabIndex = 25;
			this.lblSingleCommand.Text = "Run the single command";
			this.btnManualControlClose.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.btnManualControlClose.Location = new global::System.Drawing.Point(154, 252);
			this.btnManualControlClose.Name = "btnManualControlClose";
			this.btnManualControlClose.Size = new global::System.Drawing.Size(75, 23);
			this.btnManualControlClose.TabIndex = 7;
			this.btnManualControlClose.Text = "Close";
			this.btnManualControlClose.Visible = false;
			this.btnManualControlClose.Click += new global::System.EventHandler(this.btnManualControlClose_Click);
			this.lineDialogButtonDivider.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lineDialogButtonDivider.Location = new global::System.Drawing.Point(11, 234);
			this.lineDialogButtonDivider.Name = "lineDialogButtonDivider";
			this.lineDialogButtonDivider.Size = new global::System.Drawing.Size(363, 9);
			this.lineDialogButtonDivider.TabIndex = 5;
			base.AcceptButton = this.btnOK;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 14);
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(384, 281);
			base.ControlBox = false;
			base.Controls.Add(this.lblTimeEstimate);
			base.Controls.Add(this.lblTimeEstimateUnits);
			base.Controls.Add(this.lineDialogButtonDivider);
			base.Controls.Add(this.btnManualControlClose);
			base.Controls.Add(this.pbTimeEstimate);
			base.Controls.Add(this.btnExecute);
			base.Controls.Add(this.edtTimeEstimate);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			base.Controls.Add(this.xpnlConfiguration);
			this.Font = new global::System.Drawing.Font("Tahoma", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(280, 135);
			base.Name = "ActionConfigDialogBase";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			base.Load += new global::System.EventHandler(this.Dialog_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pbTimeEstimate).EndInit();
			this.xpnlConfiguration.ResumeLayout(false);
			this.xpnlConfiguration.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000006 RID: 6
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000007 RID: 7
		protected global::System.Windows.Forms.TextBox edtTimeEstimate;

		// Token: 0x04000008 RID: 8
		protected global::System.Windows.Forms.ComboBox cmbCommands;

		// Token: 0x04000009 RID: 9
		protected global::System.Windows.Forms.Button btnCancel;

		// Token: 0x0400000A RID: 10
		protected global::System.Windows.Forms.Button btnOK;

		// Token: 0x0400000B RID: 11
		protected global::System.Windows.Forms.Label lblTimeEstimateUnits;

		// Token: 0x0400000C RID: 12
		protected global::System.Windows.Forms.Button btnExecute;

		// Token: 0x0400000D RID: 13
		protected global::System.Windows.Forms.PictureBox pbTimeEstimate;

		// Token: 0x0400000E RID: 14
		protected global::IntegratedSolutionsNet35.Controls.GradientHeaderXPPanel xpnlConfiguration;

		// Token: 0x0400000F RID: 15
		protected global::System.Windows.Forms.Button btnManualControlClose;

		// Token: 0x04000010 RID: 16
		protected global::System.Windows.Forms.Label lblNoOptionsToConfigure;

		// Token: 0x04000011 RID: 17
		protected global::System.Windows.Forms.Label lblSingleCommand;

		// Token: 0x04000012 RID: 18
		protected global::IntegratedSolutionsNet35.Controls.Line lineDialogButtonDivider;

		// Token: 0x04000013 RID: 19
		protected global::System.Windows.Forms.Label lblTimeEstimate;
	}
}
