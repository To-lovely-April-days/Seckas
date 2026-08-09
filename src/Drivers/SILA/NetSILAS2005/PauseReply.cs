using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000050 RID: 80
	public class PauseReply : AddressedMessage
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0000A296 File Offset: 0x00009296
		public  static explicit operator PauseReply(SILASMessage msg)
		{
			return (PauseReply)StructuredMessage.LoadFrom(msg, typeof(PauseReply));
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000A2AD File Offset: 0x000092AD
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000A2BF File Offset: 0x000092BF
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

		// Token: 0x040000E7 RID: 231
		public const string MessageType = "Pause Reply";

		// Token: 0x040000E8 RID: 232
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";
	}
}
