using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000056 RID: 86
	public class EndRun : StructuredMessage
	{
		// Token: 0x060002CA RID: 714 RVA: 0x0000A478 File Offset: 0x00009478
		public  static explicit operator EndRun(SILASMessage msg)
		{
			return (EndRun)StructuredMessage.LoadFrom(msg, typeof(EndRun));
		}

		// Token: 0x040000F9 RID: 249
		public const string MessageType = "End Run";
	}
}
