using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000053 RID: 83
	public class StartRun : AddressedMessage
	{
		// Token: 0x060002BA RID: 698 RVA: 0x0000A377 File Offset: 0x00009377
		public  static explicit operator StartRun(SILASMessage msg)
		{
			return (StartRun)StructuredMessage.LoadFrom(msg, typeof(StartRun));
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000A38E File Offset: 0x0000938E
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000A396 File Offset: 0x00009396
		public virtual StructuredMessage RunParameters
		{
			get
			{
				return this._RunParameters;
			}
			set
			{
				this._RunParameters = value;
			}
		}

		// Token: 0x040000ED RID: 237
		public const string MessageType = "Start Run";

		// Token: 0x040000EE RID: 238
		[StructuredMessage.KeyNameAttribute("Run Parameters")]
		private StructuredMessage _RunParameters;
	}
}
