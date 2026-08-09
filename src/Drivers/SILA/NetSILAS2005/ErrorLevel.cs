
using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200006C RID: 108
	public enum ErrorLevel
	{
		// Token: 0x0400014D RID: 333
		Fatal,
		// Token: 0x0400014E RID: 334
		[EnumLabel("Partially Fatal")]
		PartiallyFatal,
		// Token: 0x0400014F RID: 335
		Log,
		// Token: 0x04000150 RID: 336
		Unknown
	}
}
