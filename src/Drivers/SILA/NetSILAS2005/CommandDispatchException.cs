using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200000B RID: 11
	public class CommandDispatchException : Exception
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00003B71 File Offset: 0x00002B71
		public CommandDispatchException(string message) : base(message)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003B7A File Offset: 0x00002B7A
		public CommandDispatchException(string message, Exception inner) : base(message, inner)
		{
		}
	}
}
