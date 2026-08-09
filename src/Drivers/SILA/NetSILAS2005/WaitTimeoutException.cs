using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200003F RID: 63
	public class WaitTimeoutException : Exception
	{
		// Token: 0x06000227 RID: 551 RVA: 0x00008F83 File Offset: 0x00007F83
		public WaitTimeoutException(string message) : base(message)
		{
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00008F8C File Offset: 0x00007F8C
		public WaitTimeoutException(string message, Exception inner) : base(message, inner)
		{
		}
	}
}
