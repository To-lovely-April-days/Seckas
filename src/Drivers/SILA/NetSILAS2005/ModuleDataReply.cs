using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200007A RID: 122
	public class ModuleDataReply : AddressedMessage
	{
		// Token: 0x060003AB RID: 939 RVA: 0x0000B4D6 File Offset: 0x0000A4D6
		public  static explicit operator ModuleDataReply(SILASMessage msg)
		{
			return (ModuleDataReply)StructuredMessage.LoadFrom(msg, typeof(ModuleDataReply));
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000B4ED File Offset: 0x0000A4ED
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0000B4FF File Offset: 0x0000A4FF
		public bool Success
		{
			get
			{
				return this._Success == "True";
			}
			set
			{
				this._Success = (value ? "True" : "False");
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000B516 File Offset: 0x0000A516
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0000B51E File Offset: 0x0000A51E
		public string Path
		{
			get
			{
				return this._Path;
			}
			set
			{
				this._Path = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000B527 File Offset: 0x0000A527
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x0000B52F File Offset: 0x0000A52F
		public string StringData
		{
			get
			{
				return this._StringData;
			}
			set
			{
				this._StringData = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000B538 File Offset: 0x0000A538
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0000B540 File Offset: 0x0000A540
		public StructuredMessage MessageData
		{
			get
			{
				return this._MessageData;
			}
			set
			{
				this._MessageData = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000B549 File Offset: 0x0000A549
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0000B551 File Offset: 0x0000A551
		public string ErrorReason
		{
			get
			{
				return this._ErrorReason;
			}
			set
			{
				this._ErrorReason = value;
			}
		}

		// Token: 0x04000186 RID: 390
		public const string MessageType = "Module Data Reply";

		// Token: 0x04000187 RID: 391
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x04000188 RID: 392
		[StructuredMessage.KeyNameAttribute("Path")]
		private string _Path = "";

		// Token: 0x04000189 RID: 393
		[StructuredMessage.KeyNameAttribute("Data")]
		private string _StringData = "";

		// Token: 0x0400018A RID: 394
		[StructuredMessage.KeyNameAttribute("Data")]
		private StructuredMessage _MessageData;

		// Token: 0x0400018B RID: 395
		[StructuredMessage.KeyNameAttribute("Error Reason")]
		private string _ErrorReason = "";
	}
}
