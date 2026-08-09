using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200007E RID: 126
	public class ClearModuleCache : AddressedMessage
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x0000B7CA File Offset: 0x0000A7CA
		public  static explicit operator ClearModuleCache(SILASMessage msg)
		{
			return (ClearModuleCache)StructuredMessage.LoadFrom(msg, typeof(ClearModuleCache));
		}

		// Token: 0x04000196 RID: 406
		public const string MessageType = "Clear Module Cache";
	}
}
