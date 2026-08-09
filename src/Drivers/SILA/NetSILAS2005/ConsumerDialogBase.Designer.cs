namespace Sagian.SILAS2005
{
	// Token: 0x02000027 RID: 39
	public partial class ConsumerDialogBase : global::Sagian.SILAS2005.StandardDialogBase
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00006D8D File Offset: 0x00005D8D
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00006DAC File Offset: 0x00005DAC
		private void InitializeComponent()
		{
			this.pnlOKCancel = new global::System.Windows.Forms.Panel();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.pnlConfigArea = new global::System.Windows.Forms.Panel();
			this.pnlOKCancel.SuspendLayout();
			base.SuspendLayout();
			this.pnlOKCancel.Controls.Add(this.btnCancel);
			this.pnlOKCancel.Controls.Add(this.btnOK);
			this.pnlOKCancel.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlOKCancel.Location = new global::System.Drawing.Point(0, 223);
			this.pnlOKCancel.Name = "pnlOKCancel";
			this.pnlOKCancel.Size = new global::System.Drawing.Size(296, 44);
			this.pnlOKCancel.TabIndex = 0;
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btnCancel.Location = new global::System.Drawing.Point(162, 11);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.TabIndex = 5;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnOK.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btnOK.Location = new global::System.Drawing.Point(59, 11);
			this.btnOK.Name = "btnOK";
			this.btnOK.TabIndex = 4;
			this.btnOK.Text = "OK";
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.pnlConfigArea.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlConfigArea.Location = new global::System.Drawing.Point(0, 0);
			this.pnlConfigArea.Name = "pnlConfigArea";
			this.pnlConfigArea.Size = new global::System.Drawing.Size(296, 223);
			this.pnlConfigArea.TabIndex = 1;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.ClientSize = new global::System.Drawing.Size(296, 267);
			base.ControlBox = false;
			base.Controls.Add(this.pnlConfigArea);
			base.Controls.Add(this.pnlOKCancel);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ConsumerDialogBase";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "_";
			base.TopMost = true;
			base.Load += new global::System.EventHandler(this.ConsumerDialog_Load);
			this.pnlOKCancel.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400007D RID: 125
		protected global::System.Windows.Forms.Panel pnlOKCancel;

		// Token: 0x0400007E RID: 126
		protected global::System.Windows.Forms.Button btnCancel;

		// Token: 0x0400007F RID: 127
		protected global::System.Windows.Forms.Button btnOK;

		// Token: 0x04000080 RID: 128
		protected global::System.Windows.Forms.Panel pnlConfigArea;

		// Token: 0x04000081 RID: 129
		private global::System.ComponentModel.IContainer components;
	}
}
