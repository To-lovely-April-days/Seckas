using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000086 RID: 134
	public class MessageHandlerException : Exception
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x0000BC3B File Offset: 0x0000AC3B
		public MessageHandlerException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
