using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200003B RID: 59
	public class KeeperException : Exception
	{
		// Token: 0x06000210 RID: 528 RVA: 0x00008A66 File Offset: 0x00007A66
		public KeeperException(string message) : base(message)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00008A6F File Offset: 0x00007A6F
		public KeeperException(string message, Exception inner) : base(message, inner)
		{
		}
	}
}
