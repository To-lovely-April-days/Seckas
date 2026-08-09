
using Sagian.Stable.Reflection;
using System;


namespace Sagian.SILAS2005
{
	// Token: 0x0200006D RID: 109
	public enum ErrorType
	{
		// Token: 0x04000152 RID: 338
		Busy,
		// Token: 0x04000153 RID: 339
		[EnumLabel("Bad Command")]
		BadCommand,
		// Token: 0x04000154 RID: 340
		[EnumLabel("Hardware Failure")]
		HardwareFailure,
		// Token: 0x04000155 RID: 341
		[EnumLabel("Software Failure")]
		SoftwareFailure,
		// Token: 0x04000156 RID: 342
		[EnumLabel("Hardware Communication Failure")]
		HardwareCommunicationFailure,
		// Token: 0x04000157 RID: 343
		[EnumLabel("Software Communication Failure")]
		SoftwareCommunicationFailure
	}
}
