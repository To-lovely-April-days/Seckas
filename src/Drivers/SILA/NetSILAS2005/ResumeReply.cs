using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000052 RID: 82
	public class ResumeReply : AddressedMessage
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x0000A324 File Offset: 0x00009324
		public  static explicit operator ResumeReply(SILASMessage msg)
		{
			return (ResumeReply)StructuredMessage.LoadFrom(msg, typeof(ResumeReply));
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000A33B File Offset: 0x0000933B
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000A34D File Offset: 0x0000934D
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

		// Token: 0x040000EB RID: 235
		public const string MessageType = "Resume Reply";

		// Token: 0x040000EC RID: 236
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";
	}
}
