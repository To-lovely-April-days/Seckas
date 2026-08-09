using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200005A RID: 90
	public class RunConfigDialog : DialogMessage
	{
		// Token: 0x060002DD RID: 733 RVA: 0x0000A5F5 File Offset: 0x000095F5
		public  static explicit operator RunConfigDialog(SILASMessage msg)
		{
			return (RunConfigDialog)StructuredMessage.LoadFrom(msg, typeof(RunConfigDialog));
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000A60C File Offset: 0x0000960C
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000A614 File Offset: 0x00009614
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

		// Token: 0x04000106 RID: 262
		public const string MessageType = "Run Config Dialog";

		// Token: 0x04000107 RID: 263
		[StructuredMessage.KeyNameAttribute("Run Parameters")]
		private StructuredMessage _RunParameters = new StructuredMessage();
	}
}
