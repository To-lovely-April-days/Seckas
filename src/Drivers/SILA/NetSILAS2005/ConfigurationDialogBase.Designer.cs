namespace Sagian.SILAS2005
{
	// Token: 0x0200001F RID: 31
	public partial class ConfigurationDialogBase : global::Sagian.SILAS2005.StandardDialogBase
	{
		// Token: 0x06000134 RID: 308 RVA: 0x0000624E File Offset: 0x0000524E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006270 File Offset: 0x00005270
		private void InitializeComponent()
		{
			this.pnlConfigArea = new global::System.Windows.Forms.Panel();
			this.pnlOKCancel = new global::System.Windows.Forms.Panel();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.pnlConfigArea.SuspendLayout();
			this.pnlOKCancel.SuspendLayout();
			base.SuspendLayout();
			this.pnlConfigArea.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlConfigArea.Location = new global::System.Drawing.Point(0, 0);
			this.pnlConfigArea.Name = "pnlConfigArea";
			this.pnlConfigArea.Size = new global::System.Drawing.Size(292, 62);
			this.pnlConfigArea.TabIndex = 3;
			this.pnlOKCancel.Controls.Add(this.btnCancel);
			this.pnlOKCancel.Controls.Add(this.btnOK);
			this.pnlOKCancel.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlOKCancel.Location = new global::System.Drawing.Point(0, 62);
			this.pnlOKCancel.Name = "pnlOKCancel";
			this.pnlOKCancel.Size = new global::System.Drawing.Size(292, 44);
			this.pnlOKCancel.TabIndex = 2;
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btnCancel.Location = new global::System.Drawing.Point(160, 11);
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
			base.AcceptButton = this.btnOK;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 14);
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(292, 106);
			base.ControlBox = false;
			base.Controls.Add(this.pnlConfigArea);
			base.Controls.Add(this.pnlOKCancel);
			this.Font = new global::System.Drawing.Font("Tahoma", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ConfigurationDialogBase";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Module Options";
			base.Load += new global::System.EventHandler(this.Dialog_Load);
			this.pnlConfigArea.ResumeLayout(false);
			this.pnlOKCancel.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000065 RID: 101
		protected global::System.Windows.Forms.Panel pnlConfigArea;

		// Token: 0x04000066 RID: 102
		protected global::System.Windows.Forms.Panel pnlOKCancel;

		// Token: 0x04000067 RID: 103
		protected global::System.Windows.Forms.Button btnCancel;

		// Token: 0x04000068 RID: 104
		protected global::System.Windows.Forms.Button btnOK;

		// Token: 0x04000069 RID: 105
		private global::System.ComponentModel.Container components;
	}
}
