using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000048 RID: 72
	public class ExistenceQueryReply : AddressedMessage
	{
		// Token: 0x0600027F RID: 639 RVA: 0x00009F21 File Offset: 0x00008F21
		public  static explicit operator ExistenceQueryReply(SILASMessage msg)
		{
			return (ExistenceQueryReply)StructuredMessage.LoadFrom(msg, typeof(ExistenceQueryReply));
		}

		// Token: 0x040000CD RID: 205
		public const string MessageType = "Existence Query Reply";
	}
}
