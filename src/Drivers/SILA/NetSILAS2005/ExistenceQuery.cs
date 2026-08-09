using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000047 RID: 71
	public class ExistenceQuery : AddressedMessage
	{
		// Token: 0x0600027D RID: 637 RVA: 0x00009F02 File Offset: 0x00008F02
		public  static explicit operator ExistenceQuery(SILASMessage msg)
		{
			return (ExistenceQuery)StructuredMessage.LoadFrom(msg, typeof(ExistenceQuery));
		}

		// Token: 0x040000CC RID: 204
		public const string MessageType = "Existence Query";
	}
}
