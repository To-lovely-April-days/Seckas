using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000012 RID: 18
	public class CommandAbortedException : Exception
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00004C13 File Offset: 0x00003C13
		public CommandAbortedException(string message) : base(message)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004C1C File Offset: 0x00003C1C
		public CommandAbortedException()
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004C24 File Offset: 0x00003C24
		public CommandAbortedException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
