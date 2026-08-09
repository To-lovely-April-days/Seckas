using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200007C RID: 124
	public class SetModuleDataReply : AddressedMessage
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x0000B64E File Offset: 0x0000A64E
		public  static explicit operator SetModuleDataReply(SILASMessage msg)
		{
			return (SetModuleDataReply)StructuredMessage.LoadFrom(msg, typeof(SetModuleDataReply));
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000B665 File Offset: 0x0000A665
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000B677 File Offset: 0x0000A677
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

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000B68E File Offset: 0x0000A68E
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0000B696 File Offset: 0x0000A696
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000B69F File Offset: 0x0000A69F
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000B6A7 File Offset: 0x0000A6A7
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

		// Token: 0x04000190 RID: 400
		public const string MessageType = "Set Module Data Reply";

		// Token: 0x04000191 RID: 401
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x04000192 RID: 402
		[StructuredMessage.KeyNameAttribute("Path")]
		private string _Path = "";

		// Token: 0x04000193 RID: 403
		[StructuredMessage.KeyNameAttribute("Error Reason")]
		private string _ErrorReason = "";
	}
}
