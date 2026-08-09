using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000070 RID: 112
	public class ResumableErrorReply : AddressedMessage
	{
		// Token: 0x0600036B RID: 875 RVA: 0x0000B0DD File Offset: 0x0000A0DD
		public  static explicit operator ResumableErrorReply(SILASMessage msg)
		{
			return (ResumableErrorReply)StructuredMessage.LoadFrom(msg, typeof(ResumableErrorReply));
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000B0F4 File Offset: 0x0000A0F4
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000B0FC File Offset: 0x0000A0FC
		public string Response
		{
			get
			{
				return this._Response;
			}
			set
			{
				this._Response = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000B105 File Offset: 0x0000A105
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000B10D File Offset: 0x0000A10D
		public ResumableError Error
		{
			get
			{
				return this._Error;
			}
			set
			{
				this._Error = value;
			}
		}

		// Token: 0x04000167 RID: 359
		public const string MessageType = "Resumable Error Reply";

		// Token: 0x04000168 RID: 360
		[StructuredMessage.KeyNameAttribute("Response")]
		private string _Response = "";

		// Token: 0x04000169 RID: 361
		[StructuredMessage.KeyNameAttribute("Resumable Error")]
		private ResumableError _Error;
	}
}
