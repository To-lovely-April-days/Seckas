using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200005B RID: 91
	public enum RunConfigReplyErrorReason
	{
		// Token: 0x04000109 RID: 265
		Busy,
		// Token: 0x0400010A RID: 266
		[EnumLabel("Fatal Error")]
		FatalError,
		// Token: 0x0400010B RID: 267
		[EnumLabel("")]
		Unknown
	}
}
