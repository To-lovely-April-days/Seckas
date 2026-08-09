
using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000057 RID: 87
	public enum EndRunErrorReason
	{
		// Token: 0x040000FB RID: 251
		[EnumLabel("Not Running")]
		NotRunning,
		// Token: 0x040000FC RID: 252
		[EnumLabel("Fatal Error")]
		FatalError,
		// Token: 0x040000FD RID: 253
		[EnumLabel("")]
		Unknown
	}
}
