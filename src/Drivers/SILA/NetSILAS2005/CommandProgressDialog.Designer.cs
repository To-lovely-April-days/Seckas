namespace Sagian.SILAS2005
{
	// Token: 0x02000014 RID: 20
	public partial class CommandProgressDialog : global::System.Windows.Forms.Form
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00004C4D File Offset: 0x00003C4D
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004C6C File Offset: 0x00003C6C
		private void InitializeComponent()
		{
			this.btnAbort = new global::System.Windows.Forms.Button();
			this.lblProgress = new global::System.Windows.Forms.Label();
			this.ProgressBar = new global::System.Windows.Forms.ProgressBar();
			base.SuspendLayout();
			this.btnAbort.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnAbort.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btnAbort.Location = new global::System.Drawing.Point(87, 71);
			this.btnAbort.Name = "btnAbort";
			this.btnAbort.Size = new global::System.Drawing.Size(97, 23);
			this.btnAbort.TabIndex = 0;
			this.btnAbort.Text = "Abort Command";
			this.btnAbort.Click += new global::System.EventHandler(this.btnAbort_Click);
			this.lblProgress.Location = new global::System.Drawing.Point(38, 10);
			this.lblProgress.Name = "lblProgress";
			this.lblProgress.Size = new global::System.Drawing.Size(194, 28);
			this.lblProgress.TabIndex = 1;
			this.lblProgress.Text = "The command has been executing for 0 seconds";
			this.lblProgress.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.ProgressBar.Location = new global::System.Drawing.Point(15, 44);
			this.ProgressBar.Name = "ProgressBar";
			this.ProgressBar.Size = new global::System.Drawing.Size(241, 20);
			this.ProgressBar.TabIndex = 2;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 14);
			base.CancelButton = this.btnAbort;
			base.ClientSize = new global::System.Drawing.Size(271, 102);
			base.ControlBox = false;
			base.Controls.Add(this.ProgressBar);
			base.Controls.Add(this.lblProgress);
			base.Controls.Add(this.btnAbort);
			this.Font = new global::System.Drawing.Font("Tahoma", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "CommandProgressDialog";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Executing Command";
			base.Load += new global::System.EventHandler(this.CommandProgressDialog_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000049 RID: 73
		protected global::System.Windows.Forms.Button btnAbort;

		// Token: 0x0400004A RID: 74
		protected global::System.Windows.Forms.Label lblProgress;

		// Token: 0x0400004B RID: 75
		protected global::System.Windows.Forms.ProgressBar ProgressBar;

		// Token: 0x0400004C RID: 76
		private global::System.ComponentModel.Container components;
	}
}
