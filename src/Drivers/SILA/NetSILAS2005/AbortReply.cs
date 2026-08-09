using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200004E RID: 78
	public class AbortReply : AddressedMessage
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x0000A208 File Offset: 0x00009208
		public  static explicit operator AbortReply(SILASMessage msg)
		{
			return (AbortReply)StructuredMessage.LoadFrom(msg, typeof(AbortReply));
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000A21F File Offset: 0x0000921F
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000A231 File Offset: 0x00009231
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

		// Token: 0x040000E3 RID: 227
		public const string MessageType = "Abort Reply";

		// Token: 0x040000E4 RID: 228
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";
	}
}
