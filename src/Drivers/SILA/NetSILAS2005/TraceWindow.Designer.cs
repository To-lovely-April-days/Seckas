namespace Sagian.SILAS2005
{
	// Token: 0x020000B4 RID: 180
	public partial class TraceWindow : global::System.Windows.Forms.Form
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x0000DCFB File Offset: 0x0000CCFB
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000DD1C File Offset: 0x0000CD1C
		private void InitializeComponent()
		{
			this.edtText = new global::System.Windows.Forms.RichTextBox();
			base.SuspendLayout();
			this.edtText.DetectUrls = false;
			this.edtText.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.edtText.Location = new global::System.Drawing.Point(0, 0);
			this.edtText.Name = "edtText";
			this.edtText.Size = new global::System.Drawing.Size(754, 361);
			this.edtText.TabIndex = 1;
			this.edtText.Text = "";
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.ClientSize = new global::System.Drawing.Size(754, 361);
			base.Controls.Add(this.edtText);
			base.Name = "TraceWindow";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Trace";
			base.Closing += new global::System.ComponentModel.CancelEventHandler(this.TraceWindow_Closing);
			base.Activated += new global::System.EventHandler(this.TraceWindow_Activated);
			base.ResumeLayout(false);
		}

		// Token: 0x04000203 RID: 515
		private global::System.ComponentModel.Container components;

		// Token: 0x04000204 RID: 516
		protected global::System.Windows.Forms.RichTextBox edtText;
	}
}
