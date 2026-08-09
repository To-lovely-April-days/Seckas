using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200006B RID: 107
	public class ActionConfigReply : DialogReplyMessage
	{
		// Token: 0x06000344 RID: 836 RVA: 0x0000ADF5 File Offset: 0x00009DF5
		public  static explicit operator ActionConfigReply(SILASMessage msg)
		{
			return (ActionConfigReply)StructuredMessage.LoadFrom(msg, typeof(ActionConfigReply));
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000AE0C File Offset: 0x00009E0C
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0000AE14 File Offset: 0x00009E14
		public virtual Command Command
		{
			get
			{
				return this._Command;
			}
			set
			{
				this._Command = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000AE1D File Offset: 0x00009E1D
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0000AE3E File Offset: 0x00009E3E
		public int Time
		{
			get
			{
				if (this._Time == "")
				{
					return 0;
				}
				return Convert.ToInt32(this._Time);
			}
			set
			{
				this._Time = value.ToString();
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000AE4D File Offset: 0x00009E4D
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000AE55 File Offset: 0x00009E55
		public string ActionDescription
		{
			get
			{
				return this._ActionDescription;
			}
			set
			{
				this._ActionDescription = value;
			}
		}

		// Token: 0x04000148 RID: 328
		public const string MessageType = "Action Config Reply";

		// Token: 0x04000149 RID: 329
		[StructuredMessage.KeyNameAttribute("Command")]
		private Command _Command = new Command();

		// Token: 0x0400014A RID: 330
		[StructuredMessage.KeyNameAttribute("Time")]
		protected string _Time = "";

		// Token: 0x0400014B RID: 331
		[StructuredMessage.KeyNameAttribute("Action Description")]
		private string _ActionDescription = "";
	}
}
