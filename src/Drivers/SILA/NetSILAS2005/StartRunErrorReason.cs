using System;
using Sagian.Stable.Reflection;
namespace Sagian.SILAS2005
{
	// Token: 0x02000054 RID: 84
	public enum StartRunErrorReason
	{
		// Token: 0x040000F0 RID: 240
		Busy,
		// Token: 0x040000F1 RID: 241
		[EnumLabel("Fatal Error")]
		FatalError,
		// Token: 0x040000F2 RID: 242
		[EnumLabel("")]
		Unknown
	}
}
