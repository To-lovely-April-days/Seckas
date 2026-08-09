using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x02000076 RID: 118
	public class ModuleListReply : AddressedMessage
	{
		// Token: 0x06000399 RID: 921 RVA: 0x0000B3C8 File Offset: 0x0000A3C8
		public  static explicit operator ModuleListReply(SILASMessage msg)
		{
			return (ModuleListReply)StructuredMessage.LoadFrom(msg, typeof(ModuleListReply));
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000B3DF File Offset: 0x0000A3DF
		public IDictionary Modules
		{
			get
			{
				return ((IStructuredMessage)this).Values;
			}
		}

		// Token: 0x0400017E RID: 382
		public const string MessageType = "Module List Reply";
	}
}
